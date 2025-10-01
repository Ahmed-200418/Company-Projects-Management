using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic; // Added missing import for List

namespace ProjectManagerDesigner
{
    public partial class ChangePasswordForm : BaseForm
    {
        private TextBox newPasswordTextBox;
        private TextBox confirmPasswordTextBox;
        private Button changePasswordButton;
        private Button cancelButton;
        private Label messageLabel;
        private User currentUser;

        public ChangePasswordForm(User user)
        {
            currentUser = user;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.Text = "Change Password";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 55, 109); // #19376d background
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title Label
            Label titleLabel = new Label
            {
                Text = "Change Password",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(300, 40),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            // Instructions Label
            Label instructionsLabel = new Label
            {
                Text = "Please change your password for security.",
                Font = new Font("Arial", 10),
                ForeColor = Color.White,
                Size = new Size(300, 25),
                Location = new Point(50, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(instructionsLabel);

            // New Password Label
            Label newPasswordLabel = new Label
            {
                Text = "New Password:",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(120, 25),
                Location = new Point(50, 100),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(newPasswordLabel);

            // New Password TextBox
            newPasswordTextBox = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(50, 130),
                Font = new Font("Arial", 12),
                PasswordChar = '*',
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };
            this.Controls.Add(newPasswordTextBox);

            // Confirm Password Label
            Label confirmPasswordLabel = new Label
            {
                Text = "Confirm Password:",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(140, 25),
                Location = new Point(50, 170),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(confirmPasswordLabel);

            // Confirm Password TextBox
            confirmPasswordTextBox = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(50, 200),
                Font = new Font("Arial", 12),
                PasswordChar = '*',
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };
            this.Controls.Add(confirmPasswordTextBox);

            // Change Password Button
            changePasswordButton = new Button
            {
                Text = "Change Password",
                Size = new Size(140, 35),
                Location = new Point(50, 250),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 55, 109),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            changePasswordButton.FlatAppearance.BorderColor = Color.White;
            changePasswordButton.MouseEnter += (s, e) => changePasswordButton.BackColor = Color.FromArgb(240, 240, 240);
            changePasswordButton.MouseLeave += (s, e) => changePasswordButton.BackColor = Color.White;
            changePasswordButton.Click += ChangePasswordButton_Click;
            this.Controls.Add(changePasswordButton);

            // Cancel Button
            cancelButton = new Button
            {
                Text = "Cancel",
                Size = new Size(140, 35),
                Location = new Point(210, 250),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 55, 109),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            cancelButton.FlatAppearance.BorderColor = Color.White;
            cancelButton.MouseEnter += (s, e) => cancelButton.BackColor = Color.FromArgb(240, 240, 240);
            cancelButton.MouseLeave += (s, e) => cancelButton.BackColor = Color.White;
            cancelButton.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancelButton);

            // Message Label
            messageLabel = new Label
            {
                Text = "",
                Font = new Font("Arial", 10),
                ForeColor = Color.White,
                Size = new Size(300, 30),
                Location = new Point(50, 300),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(messageLabel);

            // Set default button
            this.AcceptButton = changePasswordButton;
            this.CancelButton = cancelButton;

            // Handle Enter key in textboxes
            newPasswordTextBox.KeyPress += (s, e) => { if (e.KeyChar == (char)13) confirmPasswordTextBox.Focus(); };
            confirmPasswordTextBox.KeyPress += (s, e) => { if (e.KeyChar == (char)13) ChangePasswordButton_Click(s, e); };

            this.ResumeLayout(false);
        }

        private void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            string newPassword = newPasswordTextBox.Text;
            string confirmPassword = confirmPasswordTextBox.Text;

            // Validation
            if (string.IsNullOrEmpty(newPassword))
            {
                ShowMessage("Please enter a new password.", false);
                return;
            }

            if (newPassword.Length < 6)
            {
                ShowMessage("Password must be at least 6 characters long.", false);
                return;
            }

            if (newPassword.Equals("123456", StringComparison.OrdinalIgnoreCase))
            {
                ShowMessage("New password cannot be the default password (123456).", false);
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowMessage("Passwords do not match.", false);
                return;
            }

            // Update password in database
            if (UpdatePasswordInDatabase(newPassword))
            {
                ShowMessage("Password changed successfully!", true);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                ShowMessage("Failed to update password. Please try again.", false);
            }
        }

        private bool UpdatePasswordInDatabase(string newPassword)
        {
            try
            {
                // Update the current user object
                currentUser.Password = DatabaseHelper.HashPassword(newPassword);
                currentUser.IsFirstLogin = false;

                // Update in database
                DatabaseHelper.UpdateUser(currentUser);
                return true;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating password: {ex.Message}", false);
                return false;
            }
        }

        private List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(line)) return result;

            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '\"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                    {
                        sb.Append('\"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }

            result.Add(sb.ToString());
            return result;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            messageLabel.Text = message;
            messageLabel.ForeColor = isSuccess ? Color.Black : Color.Black;
        }
    }
}
