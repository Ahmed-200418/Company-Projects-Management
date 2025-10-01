using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using BCrypt.Net;

namespace ProjectManagerDesigner
{
    public static class DatabaseHelper
    {
        public static readonly string MasterConnectionString = @"Server=AHMED\SQLEXPRESS;Database=master;Trusted_Connection=True;";
        public static readonly string ProjectConnectionString = @"Server=AHMED\SQLEXPRESS;Database=ProjectManagerDB;Trusted_Connection=True;";

        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public static void InitializeDatabase()
        {
            try
            {
                using var connection = new SqlConnection(MasterConnectionString);
                connection.Open();

                // Create database if not exists
                string createDbQuery = @"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ProjectManagerDB')
                    BEGIN
                        CREATE DATABASE ProjectManagerDB;
                    END";
                using var createDbCmd = new SqlCommand(createDbQuery, connection);
                createDbCmd.ExecuteNonQuery();

                // Switch to the database
                connection.ChangeDatabase("ProjectManagerDB");

                // Create tables
                string createUsersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                    CREATE TABLE Users (
                        Email NVARCHAR(255) PRIMARY KEY,
                        Password NVARCHAR(255) NOT NULL,
                        Role NVARCHAR(50) NOT NULL,
                        Region NVARCHAR(100) NOT NULL,
                        AllowedProjects NVARCHAR(MAX) NOT NULL,
                        AllowedItems NVARCHAR(MAX) NOT NULL,
                        AllowedContracts NVARCHAR(MAX) NOT NULL,
                        Photo NVARCHAR(MAX) NOT NULL DEFAULT '',
                        IsFirstLogin BIT NOT NULL
                    );";

                string createProjectsTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Projects' AND xtype='U')
                    CREATE TABLE Projects (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Region NVARCHAR(100) NOT NULL,
                        ProjectName NVARCHAR(255) NOT NULL,
                        ProjectPath NVARCHAR(MAX) NOT NULL
                    );";

                string createContractsTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Contracts' AND xtype='U')
                    CREATE TABLE Contracts (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ProjectName NVARCHAR(255) NOT NULL,
                        ContractName NVARCHAR(255) NOT NULL
                    );";

                string createFavoritesTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Favorites' AND xtype='U')
                    CREATE TABLE Favorites (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        UserEmail NVARCHAR(255) NOT NULL,
                        Type NVARCHAR(50) NOT NULL,
                        ItemName NVARCHAR(255) NOT NULL,
                        UNIQUE(UserEmail, Type, ItemName)
                    );";

                using var cmd = new SqlCommand(createUsersTable, connection);
                cmd.ExecuteNonQuery();

                cmd.CommandText = createProjectsTable;
                cmd.ExecuteNonQuery();

                cmd.CommandText = createContractsTable;
                cmd.ExecuteNonQuery();

                cmd.CommandText = createFavoritesTable;
                cmd.ExecuteNonQuery();

                // Insert default admin user if not exists
                string checkAdminQuery = "SELECT COUNT(*) FROM Users WHERE Email = 'admin@example.com'";
                using var checkCmd = new SqlCommand(checkAdminQuery, connection);
                int adminCount = (int)checkCmd.ExecuteScalar();

                if (adminCount == 0)
                {
                    string defaultPassword = HashPassword("admin123"); // Default password
                    string insertDefaultUser = @"
                        INSERT INTO Users (Email, Password, Role, Region, AllowedProjects, AllowedItems, AllowedContracts, Photo, IsFirstLogin)
                        VALUES ('admin@example.com', @Password, 'Admin', 'All', 'All', 'All', 'All', '', 1)";

                    using var insertCmd = new SqlCommand(insertDefaultUser, connection);
                    insertCmd.Parameters.AddWithValue("@Password", defaultPassword);
                    insertCmd.ExecuteNonQuery();
                }

                // Run database migration for existing databases
                RunDatabaseMigrations(connection);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Database Init Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RunDatabaseMigrations(SqlConnection connection)
        {
            try
            {
                // Add Photo column to Users table if it doesn't exist
                string addPhotoColumn = @"
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Photo')
                    BEGIN
                        ALTER TABLE Users ADD Photo NVARCHAR(MAX) NOT NULL DEFAULT '';
                    END";

                using var cmd = new SqlCommand(addPhotoColumn, connection);
                cmd.ExecuteNonQuery();

                // Update existing users to have empty photo path if NULL
                string updateExistingUsers = @"
                    UPDATE Users SET Photo = '' WHERE Photo IS NULL";

                cmd.CommandText = updateExistingUsers;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error running database migrations: {ex.Message}", "Database Migration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void DropSettingsTable()
        {
            try
            {
                using var connection = new SqlConnection(ProjectConnectionString);
                connection.Open();

                string dropSettingsTable = @"
                    IF EXISTS (SELECT * FROM sysobjects WHERE name='Settings' AND xtype='U')
                    DROP TABLE Settings;";

                using var cmd = new SqlCommand(dropSettingsTable, connection);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Settings table dropped successfully.", "Database Cleanup", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error dropping Settings table: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // User Operations

        public static User GetUserByEmail(string email)
        {
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT * FROM Users WHERE Email = @Email", connection);
            cmd.Parameters.AddWithValue("@Email", email);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Email = reader.GetString(0),
                    Password = reader.GetString(1),
                    Role = reader.GetString(2),
                    Region = reader.GetString(3),
                    AllowedProjects = reader.GetString(4),
                    AllowedItems = reader.GetString(5),
                    AllowedContracts = reader.GetString(6),
                    Photo = reader.GetString(7),
                    IsFirstLogin = reader.GetBoolean(8)
                };
            }

            return null;
        }

        public static List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT * FROM Users ORDER BY Email", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Email = reader.GetString(0),
                    Password = reader.GetString(1),
                    Role = reader.GetString(2),
                    Region = reader.GetString(3),
                    AllowedProjects = reader.GetString(4),
                    AllowedItems = reader.GetString(5),
                    AllowedContracts = reader.GetString(6),
                    Photo = reader.GetString(7),
                    IsFirstLogin = reader.GetBoolean(8)
                });
            }

            return users;
        }

        public static void AddUser(User user)
        {
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand(@"
                INSERT INTO Users (Email, Password, Role, Region, AllowedProjects, AllowedItems, AllowedContracts, Photo, IsFirstLogin)
                VALUES (@Email, @Password, @Role, @Region, @AllowedProjects, @AllowedItems, @AllowedContracts, @Photo, @IsFirstLogin)", connection);

            cmd.Parameters.AddWithValue("@Email", user.Email);
            // Assume password is already hashed before calling AddUser
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Region", user.Region);
            cmd.Parameters.AddWithValue("@AllowedProjects", user.AllowedProjects);
            cmd.Parameters.AddWithValue("@AllowedItems", user.AllowedItems);
            cmd.Parameters.AddWithValue("@AllowedContracts", user.AllowedContracts);
            cmd.Parameters.AddWithValue("@Photo", user.Photo);
            cmd.Parameters.AddWithValue("@IsFirstLogin", user.IsFirstLogin);

            cmd.ExecuteNonQuery();
        }

        public static void UpdateUser(User user)
        {
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand(@"
                UPDATE Users SET
                    Password = @Password,
                    Role = @Role,
                    Region = @Region,
                    AllowedProjects = @AllowedProjects,
                    AllowedItems = @AllowedItems,
                    AllowedContracts = @AllowedContracts,
                    Photo = @Photo,
                    IsFirstLogin = @IsFirstLogin
                WHERE Email = @Email", connection);

            cmd.Parameters.AddWithValue("@Email", user.Email);
            // Assume password is already hashed before calling UpdateUser
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Region", user.Region);
            cmd.Parameters.AddWithValue("@AllowedProjects", user.AllowedProjects);
            cmd.Parameters.AddWithValue("@AllowedItems", user.AllowedItems);
            cmd.Parameters.AddWithValue("@AllowedContracts", user.AllowedContracts);
            cmd.Parameters.AddWithValue("@Photo", user.Photo);
            cmd.Parameters.AddWithValue("@IsFirstLogin", user.IsFirstLogin);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(string email)
        {
            // Delete photo file if exists
            var user = GetUserByEmail(email);
            if (user != null && !string.IsNullOrEmpty(user.Photo))
            {
                DeletePhoto(user.Photo);
            }

            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("DELETE FROM Users WHERE Email = @Email", connection);
            cmd.Parameters.AddWithValue("@Email", email);

            cmd.ExecuteNonQuery();
        }

        // Photo Management Helpers

        public static void EnsureUserPhotosFolder()
        {
            string photosFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "user_photos");
            if (!Directory.Exists(photosFolder))
            {
                Directory.CreateDirectory(photosFolder);
            }
        }

        public static string SavePhoto(string sourcePath, string email)
        {
            EnsureUserPhotosFolder();
            string photosFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "user_photos");

            string extension = Path.GetExtension(sourcePath);
            string fileName = $"{email}_{Guid.NewGuid()}{extension}";
            string destPath = Path.Combine(photosFolder, fileName);

            File.Copy(sourcePath, destPath, true);
            return $"user_photos/{fileName}";
        }

        public static void DeletePhoto(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        // Project Operations

        public static Dictionary<string, Dictionary<string, string>> GetProjectsByRegion()
        {
            var projectsByRegion = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT Region, ProjectName, ProjectPath FROM Projects ORDER BY Region, ProjectName", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string region = reader.GetString(0);
                string projectName = reader.GetString(1);
                string projectPath = reader.GetString(2);

                if (!projectsByRegion.ContainsKey(region))
                {
                    projectsByRegion[region] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                }
                projectsByRegion[region][projectName] = projectPath;
            }

            return projectsByRegion;
        }

        public static List<string> GetAvailableRegions()
        {
            var regions = new List<string> { "All" };
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT DISTINCT Region FROM Projects ORDER BY Region", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                regions.Add(reader.GetString(0));
            }

            return regions;
        }

        public static List<string> GetAvailableProjects()
        {
            var projects = new List<string> { "All" };
            using var connection = new SqlConnection(ProjectConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT DISTINCT ProjectName FROM Projects ORDER BY ProjectName", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                projects.Add(reader.GetString(0));
            }

            return projects;
        }



        // Favorites Operations

        public static Dictionary<string, HashSet<string>> LoadUserFavorites(string userEmail)
        {
            var favorites = new Dictionary<string, HashSet<string>>
            {
                ["region"] = new HashSet<string>(),
                ["project"] = new HashSet<string>(),
                ["contract"] = new HashSet<string>()
            };

            try
            {
                using var connection = new SqlConnection(ProjectConnectionString);
                connection.Open();

                using var cmd = new SqlCommand("SELECT Type, ItemName FROM Favorites WHERE UserEmail = @UserEmail", connection);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string type = reader.GetString(0).ToLower();
                    string itemName = reader.GetString(1);

                    if (favorites.ContainsKey(type))
                    {
                        favorites[type].Add(itemName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading favorites from database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return favorites;
        }

        public static void SaveUserFavorites(string userEmail, Dictionary<string, HashSet<string>> favorites)
        {
            try
            {
                using var connection = new SqlConnection(ProjectConnectionString);
                connection.Open();

                using var transaction = connection.BeginTransaction();

                try
                {
                    // Clear existing favorites for this user
                    using var deleteCmd = new SqlCommand("DELETE FROM Favorites WHERE UserEmail = @UserEmail", connection, transaction);
                    deleteCmd.Parameters.AddWithValue("@UserEmail", userEmail);
                    deleteCmd.ExecuteNonQuery();

                    // Insert new favorites
                    using var insertCmd = new SqlCommand(@"
                        INSERT INTO Favorites (UserEmail, Type, ItemName)
                        VALUES (@UserEmail, @Type, @ItemName)", connection, transaction);

                    insertCmd.Parameters.Add("@UserEmail", System.Data.SqlDbType.NVarChar, 255);
                    insertCmd.Parameters.Add("@Type", System.Data.SqlDbType.NVarChar, 50);
                    insertCmd.Parameters.Add("@ItemName", System.Data.SqlDbType.NVarChar, 255);

                    foreach (var typeEntry in favorites)
                    {
                        string type = typeEntry.Key;
                        foreach (string itemName in typeEntry.Value)
                        {
                            insertCmd.Parameters["@UserEmail"].Value = userEmail;
                            insertCmd.Parameters["@Type"].Value = type;
                            insertCmd.Parameters["@ItemName"].Value = itemName;
                            insertCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Error saving favorites to database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
