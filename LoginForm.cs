using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic; // Added for List<string>
using System.Net.NetworkInformation;

namespace ProjectManagerDesigner
{
    public partial class LoginForm : BaseForm
    {
        private TextBox? emailTextBox;
        private TextBox? passwordTextBox;
        private CheckBox? rememberPasswordCheckBox;
        private Button? loginButton;
        private Label? messageLabel;
        private PictureBox? logoPictureBox;
        private Label? titleLabel;

        public LoginForm()
        {
            InitializeComponent();
            LoadSavedCredentials(); // Load saved credentials for autofill
        }



        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings - bigger and well-centered
            this.Text = "DME Projects";
            this.Size = new Size(600, 700); // Increased from 400x500 to 600x700
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 55, 109); // #19376d background color
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;


            // Ensure application exits when login form is closed
            this.FormClosed += (s, e) => Application.Exit();

            // Calculate center positions
            int formWidth = 600; // Use actual form width
            int formHeight = 700; // Use actual form height
            int contentWidth = 400; // Width of the main content area

            // Title Label
            titleLabel = new Label
            {
                Text = "DME Projects",
                Font = new Font("Arial", 28, FontStyle.Bold), // Increased font size
                ForeColor = Color.White, // White text for dark background
                Size = new Size(contentWidth, 80), // Increased size
                Location = new Point((formWidth - contentWidth) / 2, 60), // Centered horizontally
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false // Ensure fixed size to prevent text cutting
            };
            this.Controls.Add(titleLabel);

            // Logo PictureBox - enlarged and centered
            int logoSize = 250; // Increased by 25% from 270 to 338 (270 * 1.25 = 337.5, rounded to 338)
            logoPictureBox = new PictureBox
            {
                Size = new Size(logoSize, logoSize), // Increased by 25% from 270x270 to 338x338
                Location = new Point((formWidth - logoSize) / 2, 100), // Centered horizontally
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent // Make background transparent
            };
            LoadLogo();
            this.Controls.Add(logoPictureBox);

            // Email Label
            Label emailLabel = new Label
            {
                Text = "Email:",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(150, 30),
                Location = new Point((formWidth - contentWidth) / 2, 340),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(emailLabel);

            // Email TextBox
            emailTextBox = new TextBox
            {
                Size = new Size(contentWidth, 35), // Increased size
                Location = new Point((formWidth - contentWidth) / 2, 375), // Centered horizontally
                Font = new Font("Arial", 14), // Increased font size
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(emailTextBox);

            // Password Label
            Label passwordLabel = new Label
            {
                Text = "Password:",
                Font = new Font("Arial", 14, FontStyle.Bold), // Increased font size
                ForeColor = Color.White, // White text for dark background
                Size = new Size(200, 30), // Increased width to ensure "Password" is fully visible
                Location = new Point((formWidth - contentWidth) / 2, 425), // Centered horizontally
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false // Ensure fixed size to prevent text cutting
            };
            this.Controls.Add(passwordLabel);

            // Password TextBox
            passwordTextBox = new TextBox
            {
                Size = new Size(contentWidth, 35), // Increased size
                Location = new Point((formWidth - contentWidth) / 2, 460), // Centered horizontally
                Font = new Font("Arial", 14), // Increased font size
                PasswordChar = '*',
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(passwordTextBox);

            // Remember Password CheckBox
            rememberPasswordCheckBox = new CheckBox
            {
                Text = "Remember me",
                Font = new Font("Arial", 12), // Increased font size
                ForeColor = Color.White, // White text for dark background
                Size = new Size(180, 30), // Increased size
                Location = new Point((formWidth - contentWidth) / 2, 510) // Centered horizontally
            };
            this.Controls.Add(rememberPasswordCheckBox);

            // Login Button
            loginButton = new Button
            {
                Text = "Login",
                Size = new Size(contentWidth, 45),
                Location = new Point((formWidth - contentWidth) / 2, 560),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 55, 109),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 16, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            loginButton.FlatAppearance.BorderColor = Color.White;
            loginButton.MouseEnter += (s, e) => loginButton.BackColor = Color.FromArgb(240, 240, 240);
            loginButton.MouseLeave += (s, e) => loginButton.BackColor = Color.White;
            loginButton.Click += LoginButton_Click;
            this.Controls.Add(loginButton);

            // Message Label
            messageLabel = new Label
            {
                Text = "",
                Font = new Font("Arial", 12), // Increased font size
                Size = new Size(contentWidth, 35), // Increased size
                Location = new Point((formWidth - contentWidth) / 2, 620), // Centered horizontally
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(messageLabel);

            // Set default button
            this.AcceptButton = loginButton;

            // Handle Enter key in textboxes
            if (emailTextBox != null && passwordTextBox != null)
            {
                emailTextBox.KeyPress += (s, e) => { if (e.KeyChar == (char)13) passwordTextBox.Focus(); };
                passwordTextBox.KeyPress += (s, e) => { if (e.KeyChar == (char)13) LoginButton_Click(s, e); };
            }

            this.ResumeLayout(false);
        }

        private void LoadLogo()
        {
            try
            {
                string[] possiblePaths = {
                    Path.Combine(Application.StartupPath, "logo.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "logo.png")
                };

                string? logoPath = null;
                foreach (string path in possiblePaths)
                {
                    try
                    {
                        string fullPath = Path.GetFullPath(path);
                        if (File.Exists(fullPath))
                        {
                            logoPath = fullPath;
                            break;
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(logoPath))
                {
                    using (var fileStream = new FileStream(logoPath, FileMode.Open, FileAccess.Read))
                    {
                        Image originalImage = Image.FromStream(fileStream);
                        logoPictureBox.Image = new Bitmap(originalImage);
                    }
                }
                else
                {
                    CreateDefaultLogo();
                }
            }
            catch
            {
                CreateDefaultLogo();
            }
        }

        private void CreateDefaultLogo()
        {
            Bitmap logoBitmap = new Bitmap(270, 270); // Increased by 50% from 180x180 to 270x270
            using (Graphics g = Graphics.FromImage(logoBitmap))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Draw a circular background
                using (var bgBrush = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
                {
                    g.FillEllipse(bgBrush, 22, 22, 225, 225); // Increased by 50% from 15,15,150,150
                }

                // Draw the building (scaled up for larger logo)
                using (var brush = new SolidBrush(Color.FromArgb(255, 193, 7)))
                {
                    Point[] building = {
                        new Point(67, 202), // Increased by 50% from 45,135
                        new Point(67, 90),  // Increased by 50% from 45,60
                        new Point(135, 45), // Increased by 50% from 90,30
                        new Point(202, 90), // Increased by 50% from 135,60
                        new Point(202, 202) // Increased by 50% from 135,135
                    };
                    g.FillPolygon(brush, building);
                }

                // Draw windows
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(whiteBrush, 94, 112, 22, 22); // Increased by 50% from 63,75,15,15
                    g.FillRectangle(whiteBrush, 153, 112, 22, 22); // Increased by 50% from 102,75,15,15
                    g.FillRectangle(whiteBrush, 94, 157, 22, 22); // Increased by 50% from 63,105,15,15
                    g.FillRectangle(whiteBrush, 153, 157, 22, 22); // Increased by 50% from 102,105,15,15
                }
            }
            logoPictureBox.Image = logoBitmap;
        }

        private void LoadSavedCredentials()
        {
            try
            {
                // Load credentials from cookie for autofill
                var creds = CookieManager.GetRememberMeCookie();
                if (creds.Email != null && creds.Password != null && emailTextBox != null && passwordTextBox != null && rememberPasswordCheckBox != null)
                {
                    emailTextBox.Text = creds.Email;
                    passwordTextBox.Text = creds.Password;
                    rememberPasswordCheckBox.Checked = true; // Auto-check remember me
                }
            }
            catch (Exception)
            {
                // Silently fail if can't load credentials
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (emailTextBox == null || passwordTextBox == null) return;
            string email = emailTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Please enter both email and password.", false);
                return;
            }

            if (ValidateUser(email, password, out User? user) && user != null)
            {
                ShowMessage("Login successful!", true);

                // Save cookie if remember checked
                if (rememberPasswordCheckBox.Checked)
                {
                    // Save cookie with 30 days expiration
                    CookieManager.SaveRememberMeCookie(email, password, DateTime.Now.AddDays(30));
                }
                else
                {
                    // Clear cookie if not checked
                    CookieManager.DeleteRememberMeCookie();
                }

                // Check if first login
                if (user.IsFirstLogin)
                {
                    var changePasswordForm = new ChangePasswordForm(user);
                    if (changePasswordForm.ShowDialog() == DialogResult.OK)
                    {
                        // Password changed successfully, proceed to main form
                        OpenMainForm(user);
                    }
                }
                else
                {
                    OpenMainForm(user);
                }
            }
            else
            {
                ShowMessage("Incorrect email or password.", false);
            }
        }

        private bool ValidateUser(string email, string password, out User? user)
        {
            user = null;
            try
            {
                // Get user from database
                var found = DatabaseHelper.GetUserByEmail(email);
                if (found != null)
                {
                    // Trim stored password to remove any trailing spaces
                    string storedPassword = found.Password?.Trim() ?? "";

                    // Trim input password
                    string inputPassword = password?.Trim() ?? "";

                    if (storedPassword.StartsWith("$"))
                    {
                        if (DatabaseHelper.VerifyPassword(inputPassword, storedPassword))
                        {
                            user = found;
                            return true;
                        }
                    }
                    else
                    {
                        // Use case-sensitive comparison for plain text passwords
                        if (string.Equals(storedPassword, inputPassword, StringComparison.Ordinal))
                        {
                            // Hash the password and update
                            found.Password = DatabaseHelper.HashPassword(inputPassword);
                            DatabaseHelper.UpdateUser(found);
                            user = found;
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error validating user: {ex.Message}", false);
            }
            return false;
        }



        private void ShowMessage(string message, bool isSuccess)
        {
            if (messageLabel != null)
            {
                messageLabel.Text = message;
                messageLabel.ForeColor = isSuccess ? Color.Green : Color.Red;
            }
        }

        private void OpenMainForm(User user)
        {
            var mainForm = new Form1(user);
            this.Hide();
            mainForm.FormClosed += (s, e) => this.Close();
            mainForm.Show();
        }




    }

    public class User
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public string Region { get; set; } = "";
        public string AllowedProjects { get; set; } = "";
        public string AllowedItems { get; set; } = "";
        public string AllowedContracts { get; set; } = "";
        public string Photo { get; set; } = "";
        public bool IsFirstLogin { get; set; } = true;
        public bool IsAdmin => Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
    }
}
