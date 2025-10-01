using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ProjectManagerDesigner
{
    public static class CookieManager
    {
        private static readonly string CookieFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ProjectManagerDesigner",
            "remember_me.cookie"
        );

        private static readonly string EntropyFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ProjectManagerDesigner",
            "entropy.dat"
        );

        static CookieManager()
        {
            // Ensure directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(CookieFilePath));
        }

        public static void SaveRememberMeCookie(string email, string password, DateTime expiration)
        {
            try
            {
                string cookieData = $"{email}|{password}|{expiration:O}";
                byte[] data = Encoding.UTF8.GetBytes(cookieData);

                // Generate entropy for encryption
                byte[] entropy = new byte[16];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(entropy);
                }

                // Save entropy
                File.WriteAllBytes(EntropyFilePath, entropy);

                // Encrypt and save cookie
                byte[] encryptedData = ProtectedData.Protect(data, entropy, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(CookieFilePath, encryptedData);
            }
            catch (Exception)
            {
                // Silently fail
            }
        }

        public static (string Email, string Password) GetRememberMeCookie()
        {
            try
            {
                if (!File.Exists(CookieFilePath) || !File.Exists(EntropyFilePath))
                    return (null, null);

                byte[] entropy = File.ReadAllBytes(EntropyFilePath);
                byte[] encryptedData = File.ReadAllBytes(CookieFilePath);

                byte[] decryptedData = ProtectedData.Unprotect(encryptedData, entropy, DataProtectionScope.CurrentUser);
                string cookieData = Encoding.UTF8.GetString(decryptedData);

                string[] parts = cookieData.Split('|');
                if (parts.Length != 3)
                    return (null, null);

                string email = parts[0];
                string password = parts[1];
                DateTime expiration = DateTime.Parse(parts[2]);

                if (DateTime.Now > expiration)
                {
                    // Cookie expired, delete it
                    DeleteRememberMeCookie();
                    return (null, null);
                }

                return (email, password);
            }
            catch (Exception)
            {
                // Invalid cookie, delete it
                DeleteRememberMeCookie();
                return (null, null);
            }
        }

        public static void DeleteRememberMeCookie()
        {
            try
            {
                if (File.Exists(CookieFilePath))
                    File.Delete(CookieFilePath);
                if (File.Exists(EntropyFilePath))
                    File.Delete(EntropyFilePath);
            }
            catch (Exception)
            {
                // Silently fail
            }
        }

        public static bool HasValidCookie()
        {
            var (email, password) = GetRememberMeCookie();
            return !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password);
        }

        public static void ClearCredentials()
        {
            DeleteRememberMeCookie();
        }
    }
}
