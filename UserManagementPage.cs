using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ProjectManagerDesigner
{
    public partial class UserManagementPage : UserControl
    {
        private DataGridView usersDataGridView;
        private Button addUserButton;
        private Button editUserButton;
        private Button deleteUserButton;
        private Button refreshButton;
        private Button resetPasswordButton;
        private Label titleLabel;
        private List<User> usersList;
        private User currentUser;

        public UserManagementPage(User user)
        {
            currentUser = user;
            usersList = new List<User>();
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // UserControl settings
            this.BackColor = Color.White;
            this.AutoSize = false;

            // Title Label
            titleLabel = new Label
            {
                Text = "User Management",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 109),
                Size = new Size(300, 40),
                Location = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(titleLabel);

            // Buttons Panel
            Panel buttonsPanel = new Panel
            {
                Size = new Size(1160, 50),
                Location = new Point(20, 70),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(buttonsPanel);

            // Add User Button
            addUserButton = new Button
            {
                Text = "Add User",
                Size = new Size(100, 35),
                Location = new Point(10, 8),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            addUserButton.MouseEnter += (s, e) => addUserButton.BackColor = Color.FromArgb(41, 128, 185);
            addUserButton.MouseLeave += (s, e) => addUserButton.BackColor = Color.FromArgb(52, 152, 219);
            addUserButton.Click += AddUserButton_Click;
            buttonsPanel.Controls.Add(addUserButton);

            // Edit User Button
            editUserButton = new Button
            {
                Text = "Edit User",
                Size = new Size(100, 35),
                Location = new Point(120, 8),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            editUserButton.MouseEnter += (s, e) => editUserButton.BackColor = Color.FromArgb(41, 128, 185);
            editUserButton.MouseLeave += (s, e) => editUserButton.BackColor = Color.FromArgb(52, 152, 219);
            editUserButton.Click += EditUserButton_Click;
            buttonsPanel.Controls.Add(editUserButton);

            // Delete User Button
            deleteUserButton = new Button
            {
                Text = "Delete User",
                Size = new Size(100, 35),
                Location = new Point(230, 8),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            deleteUserButton.MouseEnter += (s, e) => deleteUserButton.BackColor = Color.FromArgb(200, 35, 51);
            deleteUserButton.MouseLeave += (s, e) => deleteUserButton.BackColor = Color.FromArgb(220, 53, 69);
            deleteUserButton.Click += DeleteUserButton_Click;
            buttonsPanel.Controls.Add(deleteUserButton);

            // Refresh Button
            refreshButton = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 35),
                Location = new Point(340, 8),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            refreshButton.MouseEnter += (s, e) => refreshButton.BackColor = Color.FromArgb(90, 98, 104);
            refreshButton.MouseLeave += (s, e) => refreshButton.BackColor = Color.FromArgb(108, 117, 125);
            refreshButton.Click += RefreshButton_Click;
            buttonsPanel.Controls.Add(refreshButton);

            // Reset Password Button
            resetPasswordButton = new Button
            {
                Text = "Reset",
                Size = new Size(120, 35),
                Location = new Point(450, 8),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            resetPasswordButton.MouseEnter += (s, e) => resetPasswordButton.BackColor = Color.FromArgb(255, 235, 59);
            resetPasswordButton.MouseLeave += (s, e) => resetPasswordButton.BackColor = Color.FromArgb(255, 193, 7);
            resetPasswordButton.Click += ResetPasswordButton_Click;
            buttonsPanel.Controls.Add(resetPasswordButton);

            // DataGridView
            usersDataGridView = new DataGridView
            {
                Location = new Point(20, 140),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = true,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ScrollBars = ScrollBars.Both,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                GridColor = Color.FromArgb(224, 224, 224),
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Configure DataGridView appearance
            usersDataGridView.DefaultCellStyle.Font = new Font("Arial", 9);
            usersDataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            usersDataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
            usersDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            usersDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            usersDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            usersDataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.Controls.Add(usersDataGridView);

            // Set initial size for DataGridView with margins
            usersDataGridView.Size = new Size(this.Width - 40, this.Height - 160);

            // Handle resize to maintain margins
            this.Resize += (s, e) =>
            {
                usersDataGridView.Size = new Size(this.Width - 40, this.Height - 160);
            };

            // Set up admin permissions
            UpdateAdminPermissions();

            this.ResumeLayout(false);
        }

        private void UpdateAdminPermissions()
        {
            bool isAdmin = currentUser.IsAdmin;
            addUserButton.Enabled = isAdmin;
            editUserButton.Enabled = isAdmin;
            deleteUserButton.Enabled = isAdmin;
            resetPasswordButton.Enabled = isAdmin;

            if (!isAdmin)
            {
                addUserButton.BackColor = Color.FromArgb(200, 200, 200);
                editUserButton.BackColor = Color.FromArgb(200, 200, 200);
                deleteUserButton.BackColor = Color.FromArgb(200, 200, 200);
                resetPasswordButton.BackColor = Color.FromArgb(200, 200, 200);
            }
        }

        private void LoadUsers()
        {
            try
            {
                usersList.Clear();
                usersList = DatabaseHelper.GetAllUsers();

                PopulateDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateDataGridView()
        {
            usersDataGridView.DataSource = null;
            usersDataGridView.Columns.Clear();

            // Add columns
            usersDataGridView.Columns.Add("Email", "Email");
            usersDataGridView.Columns.Add("Password", "Password");
            usersDataGridView.Columns.Add("Role", "Role");
            usersDataGridView.Columns.Add("Region", "Region");
            usersDataGridView.Columns.Add("Photo", "Photo");
            usersDataGridView.Columns.Add("AllowedProjects", "Allowed Projects");
            usersDataGridView.Columns.Add("AllowedItems", "Allowed Items");
            usersDataGridView.Columns.Add("AllowedContracts", "Allowed Contracts");
            usersDataGridView.Columns.Add("IsFirstLogin", "First Login");

            // Add rows
            foreach (var user in usersList)
            {
                usersDataGridView.Rows.Add(
                    user.Email,
                    "********", // Mask password for security
                    user.Role,
                    user.Region,
                    user.Photo,
                    user.AllowedProjects,
                    user.AllowedItems,
                    user.AllowedContracts,
                    user.IsFirstLogin ? "Yes" : "No"
                );
            }

            // Auto-size columns
            usersDataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private Dictionary<string, List<string>> BuildRegionToProjectsMap()
        {
            var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var projectsByRegion = DatabaseHelper.GetProjectsByRegion();
                foreach (var regionEntry in projectsByRegion)
                {
                    string region = regionEntry.Key;
                    var projectNames = regionEntry.Value.Keys.ToList();

                    if (!map.ContainsKey(region))
                        map[region] = new List<string>();

                    foreach (var projectName in projectNames)
                    {
                        if (!map[region].Contains(projectName))
                            map[region].Add(projectName);
                    }
                }
            }
            catch { }

            return map;
        }

        private Dictionary<string, List<string>> BuildProjectToContractsMap()
        {
            var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var projectsByRegion = DatabaseHelper.GetProjectsByRegion();
                foreach (var regionEntry in projectsByRegion)
                {
                    foreach (var projectEntry in regionEntry.Value)
                    {
                        string projectName = projectEntry.Key;
                        string projectPath = projectEntry.Value;

                        if (Directory.Exists(projectPath))
                        {
                            var projectContracts = new List<string>();

                            string dmcPath = Path.Combine(projectPath, "DMC");
                            string curvePath = Path.Combine(projectPath, "CURVE");

                            if (Directory.Exists(dmcPath))
                            {
                                foreach (var contractDir in Directory.EnumerateDirectories(dmcPath))
                                {
                                    var contractName = Path.GetFileName(contractDir);
                                    if (!string.IsNullOrWhiteSpace(contractName))
                                        projectContracts.Add(contractName);
                                }
                            }

                            if (Directory.Exists(curvePath))
                            {
                                foreach (var contractDir in Directory.EnumerateDirectories(curvePath))
                                {
                                    var contractName = Path.GetFileName(contractDir);
                                    if (!string.IsNullOrWhiteSpace(contractName) && !projectContracts.Contains(contractName))
                                        projectContracts.Add(contractName);
                                }
                            }

                            map[projectName] = projectContracts;
                        }
                    }
                }
            }
            catch { }

            return map;
        }

        private Dictionary<string, List<string>> BuildContractToItemsMap(List<string> contracts, List<string> items)
        {
            var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in contracts)
            {
                map[c] = new List<string>(items);
            }
            return map;
        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only administrators can add users.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var regions = GetAvailableRegions();
            var projects = GetAvailableProjects();
            var items = GetAvailableItems();
            var contracts = GetAvailableContracts();

            // Build mappings
            var regionToProjects = BuildRegionToProjectsMap();
            var projectToContracts = BuildProjectToContractsMap();
            var contractToItems = BuildContractToItemsMap(contracts, items);

            var addUserForm = new AddEditUserForm(null, regions, projects, items, contracts, regionToProjects, projectToContracts, contractToItems);
            if (addUserForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void EditUserButton_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only administrators can edit users.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = usersDataGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < usersList.Count)
            {
                var userToEdit = usersList[selectedIndex];

                var regions = GetAvailableRegions();
                var projects = GetAvailableProjects();
                var items = GetAvailableItems();
                var contracts = GetAvailableContracts();

                // Build mappings
                var regionToProjects = BuildRegionToProjectsMap();
                var projectToContracts = BuildProjectToContractsMap();
                var contractToItems = BuildContractToItemsMap(contracts, items);

                var editUserForm = new AddEditUserForm(userToEdit, regions, projects, items, contracts, regionToProjects, projectToContracts, contractToItems);
                if (editUserForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only administrators can delete users.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = usersDataGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < usersList.Count)
            {
                var userToDelete = usersList[selectedIndex];
                
                if (userToDelete.Email.Equals(currentUser.Email, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("You cannot delete your own account.", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show($"Are you sure you want to delete user '{userToDelete.Email}'?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                if (DeleteUserFromDatabase(userToDelete.Email))
                {
                    LoadUsers();
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void ResetPasswordButton_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only administrators can reset passwords.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to reset password.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = usersDataGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < usersList.Count)
            {
                var userToReset = usersList[selectedIndex];

                var result = MessageBox.Show($"Are you sure you want to reset the password for '{userToReset.Email}' to default?",
                    "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    userToReset.Password = DatabaseHelper.HashPassword("123456");
                    try
                    {
                        DatabaseHelper.UpdateUser(userToReset);
                        LoadUsers();
                        MessageBox.Show("Password reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error resetting password: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private bool DeleteUserFromDatabase(string email)
        {
            try
            {
                DatabaseHelper.DeleteUser(email);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<string> GetAvailableRegions()
        {
            var regions = new List<string> { "All" };
            try
            {
                var projectsByRegion = DatabaseHelper.GetProjectsByRegion();
                foreach (var region in projectsByRegion.Keys)
                {
                    if (!regions.Contains(region))
                        regions.Add(region);
                }
            }
            catch { }
            return regions;
        }

        private List<string> GetAvailableProjects()
        {
            var projects = new List<string> { "All" };
            try
            {
                var projectsByRegion = DatabaseHelper.GetProjectsByRegion();
                foreach (var regionProjects in projectsByRegion.Values)
                {
                    foreach (var project in regionProjects.Keys)
                    {
                        if (!projects.Contains(project))
                            projects.Add(project);
                    }
                }
            }
            catch { }
            return projects;
        }

        private List<string> GetAvailableItems()
        {
            return new List<string> { "All", "1-Shop dwg", "2-As Built", "3-Transmittal", "4-Letters", "5-Quantity Survey", 
                "6-RFI", "7-RFA", "8-Material Submittal", "9-Document Submittal", "10-MOM", "11-CVI", "12-Variation Order", 
                "13-Variation Instruction", "14-Inspection Request", "15-MIR", "16-NCR", "17-CPR", "18-Start New Activity", 
                "19-Site Instruction", "20-SWI", "21-Safety Violation", "22-Daily Report" };
        }

        private List<string> GetAvailableContracts()
        {
            var contracts = new List<string> { "All" };
            try
            {
                var projectsByRegion = DatabaseHelper.GetProjectsByRegion();
                var contractSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var regionProjects in projectsByRegion.Values)
                {
                    foreach (var projectPath in regionProjects.Values)
                    {
                        if (Directory.Exists(projectPath))
                        {
                            // Look for DMC and CURVE folders
                            string dmcPath = Path.Combine(projectPath, "DMC");
                            string curvePath = Path.Combine(projectPath, "CURVE");

                            // Get contracts from DMC folder
                            if (Directory.Exists(dmcPath))
                            {
                                foreach (var contractDir in Directory.EnumerateDirectories(dmcPath))
                                {
                                    var contractName = Path.GetFileName(contractDir);
                                    if (!string.IsNullOrWhiteSpace(contractName))
                                        contractSet.Add(contractName);
                                }
                            }

                            // Get contracts from CURVE folder
                            if (Directory.Exists(curvePath))
                            {
                                foreach (var contractDir in Directory.EnumerateDirectories(curvePath))
                                {
                                    var contractName = Path.GetFileName(contractDir);
                                    if (!string.IsNullOrWhiteSpace(contractName))
                                        contractSet.Add(contractName);
                                }
                            }
                        }
                    }
                }

                // Add unique contracts to the list
                foreach (var contract in contractSet)
                {
                    if (!contracts.Contains(contract))
                        contracts.Add(contract);
                }
            }
            catch { }
            return contracts;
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
    }
}
