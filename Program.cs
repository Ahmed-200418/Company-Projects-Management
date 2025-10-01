using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProjectManagerDesigner;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Initialize database
        DatabaseHelper.InitializeDatabase();

        // Check for auto-login if remember me was previously checked
        if (TryAutoLogin(out User? autoLoginUser) && autoLoginUser != null)
        {
            // Auto-login successful, go directly to main form
            Application.Run(new Form1(autoLoginUser));
        }
        else
        {
            // Show login form for manual authentication
            Application.Run(new LoginForm());
        }
    }

    /// <summary>
    /// Attempts to auto-login using remember me cookie
    /// </summary>
    private static bool TryAutoLogin(out User? user)
    {
        user = null;
        try
        {
            // Try to get credentials from cookie
            var (email, password) = CookieManager.GetRememberMeCookie();
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return false;

            // Validate the credentials
            var foundUser = DatabaseHelper.GetUserByEmail(email);
            if (foundUser != null)
            {
                string storedPassword = foundUser.Password?.Trim() ?? "";
                string inputPassword = password?.Trim() ?? "";

                if (storedPassword.StartsWith("$"))
                {
                    if (DatabaseHelper.VerifyPassword(inputPassword, storedPassword))
                    {
                        user = foundUser;
                        return true;
                    }
                }
                else
                {
                    // Use case-sensitive comparison for plain text passwords
                    if (string.Equals(storedPassword, inputPassword, StringComparison.Ordinal))
                    {
                        user = foundUser;
                        return true;
                    }
                }
            }
        }
        catch (Exception)
        {
            // Silently fail auto-login
        }
        return false;
    }

    /// <summary>
    /// Gets the MAC address of the current network adapter
    /// </summary>
    private static string GetMacAddress()
    {
        try
        {
            var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
            foreach (var networkInterface in networkInterfaces)
            {
                if (networkInterface.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                    networkInterface.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                {
                    return networkInterface.GetPhysicalAddress().ToString();
                }
            }
        }
        catch
        {
            // Silently fail
        }
        return string.Empty;
    }
    

}