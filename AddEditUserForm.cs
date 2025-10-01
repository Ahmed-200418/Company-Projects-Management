using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ProjectManagerDesigner
{
    public partial class AddEditUserForm : BaseForm
    {
		private TextBox? emailTextBox;
		private TextBox? passwordTextBox;
		private ComboBox? roleComboBox;
		private ComboBox? regionComboBox;
		private CheckedListBox? projectsCheckedListBox;
		private CheckedListBox? itemsCheckedListBox;
		private CheckedListBox? contractsCheckedListBox;
		private PictureBox? photoPictureBox;
		private Button? selectPhotoButton;
		private Button? clearPhotoButton;
		private Button? saveButton;
		private Button? cancelButton;
		private Label? messageLabel;
		private CheckBox? showPasswordCheckBox;
		private string selectedPhotoPath = "";

		private ProjectManagerDesigner.User userToEdit;

		private List<string> availableRegions;
		private List<string> availableProjects;
		private List<string> availableItems;
		private List<string> availableContracts;

		private List<string> masterRegions;
		private List<string> masterProjects;
		private List<string> masterItems;
		private List<string> masterContracts;

		private readonly Dictionary<string, List<string>> regionToProjects;
		private readonly Dictionary<string, List<string>> projectToContracts;
		private readonly Dictionary<string, List<string>> contractToItems;

		private bool suppressItemCheckEvents;

		public AddEditUserForm(
			ProjectManagerDesigner.User user,
			List<string> regions,
			List<string> projects,
			List<string> items,
			List<string> contracts)
			: this(
				user,
				regions,
				projects,
				items,
				contracts,
				new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase),
				new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase),
				new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase))
		{
		}

		public AddEditUserForm(
			ProjectManagerDesigner.User user,
			List<string> regions,
			List<string> projects,
			List<string> items,
			List<string> contracts,
			Dictionary<string, List<string>> regionToProjects,
			Dictionary<string, List<string>> projectToContracts,
			Dictionary<string, List<string>> contractToItems)
		{
			userToEdit = user;

			availableRegions = regions ?? new List<string>();
			availableProjects = projects ?? new List<string>();
			availableItems = items ?? new List<string>();
			availableContracts = contracts ?? new List<string>();

			masterRegions = new List<string>(availableRegions);
			masterProjects = new List<string>(availableProjects);
			masterItems = new List<string>(availableItems);
			masterContracts = new List<string>(availableContracts);

			this.regionToProjects = (regionToProjects != null && regionToProjects.Count > 0)
				? regionToProjects
				: BuildDefaultRegionToProjectsMap(masterRegions, masterProjects);

			this.projectToContracts = (projectToContracts != null && projectToContracts.Count > 0)
				? projectToContracts
				: BuildDefaultProjectToContractsMap(masterProjects, masterContracts);

			this.contractToItems = (contractToItems != null && contractToItems.Count > 0)
				? contractToItems
				: BuildDefaultContractToItemsMap(masterContracts, masterItems);

			// If we have empty mappings, use fallback mappings
			if (this.projectToContracts.Count == 0 || this.projectToContracts.All(kv => kv.Value.Count == 0))
			{
				// Use fallback: assign all contracts to all projects
				foreach (var p in masterProjects)
				{
					if (!this.projectToContracts.ContainsKey(p))
						this.projectToContracts[p] = new List<string>(masterContracts);
				}
			}

			InitializeComponent();
			this.Load += (s, e) => LoadUserData();
		}

		private void InitializeComponent()
		{
			this.SuspendLayout();

			// Form settings - Larger form size
			this.Text = userToEdit == null ? "Add New User" : "Edit User";
			this.Size = new Size(1200, 1000);
			this.StartPosition = FormStartPosition.CenterParent;
			this.BackColor = Color.White;
			this.FormBorderStyle = FormBorderStyle.Sizable;
			this.MaximizeBox = true;
			this.MinimizeBox = true;

			Label titleLabel = new Label
			{
				Text = userToEdit == null ? "Add New User" : "Edit User",
				Font = new Font("Arial", 18, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(400, 30),
				Location = new Point(20, 20),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(titleLabel);

			int currentY = 60;

			Label emailLabel = new Label
			{
				Text = "Email:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(20, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(emailLabel);

			emailTextBox = new TextBox
			{
				Size = new Size(250, 25),
				Location = new Point(20, currentY + 25),
				Font = new Font("Arial", 10),
				BorderStyle = BorderStyle.FixedSingle
			};
			this.Controls.Add(emailTextBox);

			currentY += 60;

			Label passwordLabel = new Label
			{
				Text = "Password:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(20, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(passwordLabel);

			passwordTextBox = new TextBox
			{
				Size = new Size(250, 25),
				Location = new Point(20, currentY + 25),
				Font = new Font("Arial", 10),
				PasswordChar = '*',
				BorderStyle = BorderStyle.FixedSingle
			};
			this.Controls.Add(passwordTextBox);

			showPasswordCheckBox = new CheckBox
			{
				Size = new Size(140, 25),
				Location = new Point(280, currentY + 25),
				Font = new Font("Arial", 9),
				Text = "Show password",
				Checked = false,
				AutoSize = true
			};
			showPasswordCheckBox.CheckedChanged += (s, e) =>
			{
				passwordTextBox.PasswordChar = showPasswordCheckBox.Checked ? '\0' : '*';
			};
			this.Controls.Add(showPasswordCheckBox);

			currentY += 60;

			Label roleLabel = new Label
			{
				Text = "Role:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(20, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(roleLabel);

			roleComboBox = new ComboBox
			{
				Size = new Size(250, 25),
				Location = new Point(20, currentY + 25),
				Font = new Font("Arial", 10),
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			roleComboBox.Items.AddRange(new object[] { "Admin", "Member" });
			this.Controls.Add(roleComboBox);

			currentY += 60;

			// Add photo label and controls here

			Label photoLabel = new Label
			{
				Text = "Photo:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(20, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(photoLabel);

			photoPictureBox = new PictureBox
			{
				Size = new Size(150, 150),
				Location = new Point(20, currentY + 25),
				BorderStyle = BorderStyle.FixedSingle,
				SizeMode = PictureBoxSizeMode.Zoom,
				Image = null
			};
			this.Controls.Add(photoPictureBox);

			selectPhotoButton = new Button
			{
				Text = "Select Photo",
				Size = new Size(120, 30),
				Location = new Point(180, currentY + 25),
				BackColor = Color.FromArgb(52, 152, 219),
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Arial", 10, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			selectPhotoButton.MouseEnter += (s, e) => selectPhotoButton.BackColor = Color.FromArgb(41, 128, 185);
			selectPhotoButton.MouseLeave += (s, e) => selectPhotoButton.BackColor = Color.FromArgb(52, 152, 219);
			selectPhotoButton.Click += SelectPhotoButton_Click;
			this.Controls.Add(selectPhotoButton);

			clearPhotoButton = new Button
			{
				Text = "Clear Photo",
				Size = new Size(120, 30),
				Location = new Point(180, currentY + 65),
				BackColor = Color.FromArgb(220, 53, 69),
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Arial", 10, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			clearPhotoButton.MouseEnter += (s, e) => clearPhotoButton.BackColor = Color.FromArgb(200, 35, 51);
			clearPhotoButton.MouseLeave += (s, e) => clearPhotoButton.BackColor = Color.FromArgb(220, 53, 69);
			clearPhotoButton.Click += ClearPhotoButton_Click;
			this.Controls.Add(clearPhotoButton);

			currentY += 180;

			// Horizontal layout for Projects, Contracts, Items (Region above)
			int leftMargin = 20;
			int controlWidth = 250;
			int spacing = 30;
			int labelHeight = 20;
			int listHeight = 200;

			// Region on its own row
			Label regionLabel = new Label
			{
				Text = "Region:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(leftMargin, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(regionLabel);

			regionComboBox = new ComboBox
			{
				Size = new Size(controlWidth, 25),
				Location = new Point(leftMargin, currentY + labelHeight + 5),
				Font = new Font("Arial", 10),
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			regionComboBox.Items.Add("All");
			regionComboBox.Items.AddRange(availableRegions.ToArray());
			regionComboBox.SelectedIndexChanged += RegionComboBox_SelectedIndexChanged;
			this.Controls.Add(regionComboBox);

			currentY += labelHeight + 5 + 25 + 20; // Move Y down after region combo box

			// Projects
			int projectsX = leftMargin;
			Label projectsLabel = new Label
			{
				Text = "Projects:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(projectsX, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(projectsLabel);

			projectsCheckedListBox = new CheckedListBox
			{
				Size = new Size(controlWidth, listHeight),
				Location = new Point(projectsX, currentY + labelHeight + 5),
				Font = new Font("Arial", 9)
			};
			projectsCheckedListBox.ItemCheck += ProjectsCheckedListBox_ItemCheck;
			projectsCheckedListBox.ItemCheck += SelectAllItemCheckRouter;
			projectsCheckedListBox.Items.Add("All");
			projectsCheckedListBox.Items.AddRange(masterProjects.ToArray());
			this.Controls.Add(projectsCheckedListBox);

			// Contracts
			int contractsX = projectsX + controlWidth + spacing;
			Label contractsLabel = new Label
			{
				Text = "Contracts:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(contractsX, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(contractsLabel);

			contractsCheckedListBox = new CheckedListBox
			{
				Size = new Size(controlWidth, listHeight),
				Location = new Point(contractsX, currentY + labelHeight + 5),
				Font = new Font("Arial", 9)
			};
			contractsCheckedListBox.ItemCheck += ContractsCheckedListBox_ItemCheck;
			contractsCheckedListBox.ItemCheck += SelectAllItemCheckRouter;
			contractsCheckedListBox.Items.Add("All");
			contractsCheckedListBox.Items.AddRange(masterContracts.ToArray());
			this.Controls.Add(contractsCheckedListBox);

			// Items
			int itemsX = contractsX + controlWidth + spacing;
			Label itemsLabel = new Label
			{
				Text = "Items:",
				Font = new Font("Arial", 10, FontStyle.Bold),
				ForeColor = Color.FromArgb(25, 55, 109),
				Size = new Size(100, 20),
				Location = new Point(itemsX, currentY),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(itemsLabel);

			itemsCheckedListBox = new CheckedListBox
			{
				Size = new Size(controlWidth, listHeight),
				Location = new Point(itemsX, currentY + labelHeight + 5),
				Font = new Font("Arial", 9)
			};
			itemsCheckedListBox.ItemCheck += ItemsCheckedListBox_ItemCheck;
			itemsCheckedListBox.ItemCheck += SelectAllItemCheckRouter;
			itemsCheckedListBox.Items.Add("All");
			itemsCheckedListBox.Items.AddRange(masterItems.ToArray());
			this.Controls.Add(itemsCheckedListBox);

			// Move buttons to bottom of form
			int buttonsY = this.ClientSize.Height - 60;

			saveButton = new Button
			{
				Text = "Save",
				Size = new Size(100, 35),
				Location = new Point(20, buttonsY),
				BackColor = Color.FromArgb(46, 204, 113),
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Arial", 10, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			saveButton.MouseEnter += (s, e) => saveButton.BackColor = Color.FromArgb(39, 174, 96);
			saveButton.MouseLeave += (s, e) => saveButton.BackColor = Color.FromArgb(46, 204, 113);
			saveButton.Click += SaveButton_Click;
			this.Controls.Add(saveButton);

			cancelButton = new Button
			{
				Text = "Cancel",
				Size = new Size(100, 35),
				Location = new Point(140, buttonsY),
				BackColor = Color.FromArgb(149, 165, 166),
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Arial", 10, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			cancelButton.MouseEnter += (s, e) => cancelButton.BackColor = Color.FromArgb(127, 140, 141);
			cancelButton.MouseLeave += (s, e) => cancelButton.BackColor = Color.FromArgb(149, 165, 166);
			cancelButton.Click += (s, e) => this.Close();
			this.Controls.Add(cancelButton);

			messageLabel = new Label
			{
				Text = "",
				Font = new Font("Arial", 10),
				ForeColor = Color.Red,
				Size = new Size(400, 20),
				Location = new Point(260, buttonsY + 10),
				TextAlign = ContentAlignment.MiddleLeft
			};
			this.Controls.Add(messageLabel);

			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void LoadUserData()
		{
			if (userToEdit != null)
			{
				emailTextBox.Text = userToEdit.Email ?? string.Empty;
				passwordTextBox.Text = string.Empty; // Don't show hashed password
				passwordTextBox.ReadOnly = false;
				showPasswordCheckBox.Enabled = true;

				string role = string.IsNullOrWhiteSpace(userToEdit.Role) ? "Member" : userToEdit.Role;
				int roleIdx = roleComboBox.Items.IndexOf(role);
				roleComboBox.SelectedIndex = roleIdx >= 0 ? roleIdx : 1;

				string region = string.IsNullOrWhiteSpace(userToEdit.Region) ? "All" : userToEdit.Region;
				int regionIdx = regionComboBox.Items.IndexOf(region);
				regionComboBox.SelectedIndex = regionIdx >= 0 ? regionIdx : 0;

				RegionComboBox_SelectedIndexChanged(this, EventArgs.Empty);

				SetCheckedItems(projectsCheckedListBox, userToEdit.AllowedProjects, masterProjects);

				PopulateContractsFromSelectedProjects();
				SetCheckedItems(contractsCheckedListBox, userToEdit.AllowedContracts, masterContracts);

				PopulateItemsFromSelectedContracts();
				SetCheckedItems(itemsCheckedListBox, userToEdit.AllowedItems, masterItems);

				// Load photo if exists
				if (!string.IsNullOrEmpty(userToEdit.Photo))
				{
					string photoFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, userToEdit.Photo);
					if (File.Exists(photoFullPath))
					{
						try
						{
							using (var fs = new FileStream(photoFullPath, FileMode.Open, FileAccess.Read))
							{
								photoPictureBox.Image = Image.FromStream(fs);
							}
							selectedPhotoPath = photoFullPath;
						}
						catch
						{
							photoPictureBox.Image = null;
							selectedPhotoPath = "";
						}
					}
					else
					{
						photoPictureBox.Image = null;
						selectedPhotoPath = "";
					}
				}
				else
				{
					photoPictureBox.Image = null;
					selectedPhotoPath = "";
				}
			}
			else
			{
				emailTextBox.Text = string.Empty;
				passwordTextBox.Text = "123456";
				passwordTextBox.ReadOnly = true;
				showPasswordCheckBox.Enabled = false;

				roleComboBox.SelectedIndex = 1;
				regionComboBox.SelectedIndex = 0;
				RegionComboBox_SelectedIndexChanged(this, EventArgs.Empty);

				CheckAllItems(projectsCheckedListBox);
				CheckAllItems(contractsCheckedListBox);
				CheckAllItems(itemsCheckedListBox);

				photoPictureBox.Image = null;
				selectedPhotoPath = "";
			}
		}

		private void SetCheckedItems(CheckedListBox clb, string allowedItems, List<string> allItems)
		{
			if (string.IsNullOrWhiteSpace(allowedItems) || allowedItems.Equals("All", StringComparison.OrdinalIgnoreCase))
			{
				CheckAllItems(clb);
				return;
			}

			var allowSet = new HashSet<string>(
				allowedItems.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)),
				StringComparer.OrdinalIgnoreCase
			);

			UncheckAllItems(clb);

			for (int i = 1; i < clb.Items.Count; i++)
			{
				object obj = clb.Items[i];
				string value = obj != null ? obj.ToString() ?? string.Empty : string.Empty;
				clb.SetItemChecked(i, allowSet.Contains(value));
			}

			SyncAllState(clb);
		}

		private void SaveButton_Click(object sender, EventArgs e)
		{
			string email = (emailTextBox.Text ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(email))
			{
				ShowMessage("Please enter an email address.", false);
				return;
			}
			if (!IsValidEmail(email))
			{
				ShowMessage("Please enter a valid email address.", false);
				return;
			}

			string password = passwordTextBox.Text ?? string.Empty;
			if (string.IsNullOrEmpty(password))
			{
				if (userToEdit != null)
				{
					password = userToEdit.Password; // Keep existing hashed password
				}
				else
				{
					password = "123456"; // Default for new user
				}
			}
			else if (password.Length < 6)
			{
				ShowMessage("Password must be at least 6 characters long.", false);
				return;
			}

			string role = roleComboBox.SelectedItem as string ?? "Member";
			string region = regionComboBox.SelectedItem as string ?? "All";

			string allowedProjects = GetSelectedItems(projectsCheckedListBox);
			string allowedItems = GetSelectedItems(itemsCheckedListBox);
			string allowedContracts = GetSelectedItems(contractsCheckedListBox);

			var user = new ProjectManagerDesigner.User
			{
				Email = email,
				Password = DatabaseHelper.HashPassword(password),
				Role = role,
				Region = region,
				AllowedProjects = allowedProjects,
				AllowedItems = allowedItems,
				AllowedContracts = allowedContracts,
				IsFirstLogin = userToEdit != null ? userToEdit.IsFirstLogin : true
			};

			// Handle photo
			string oldPhoto = userToEdit?.Photo ?? "";
			if (!string.IsNullOrEmpty(selectedPhotoPath))
			{
				string relativePath = DatabaseHelper.SavePhoto(selectedPhotoPath, user.Email);
				user.Photo = relativePath;
			}
			else
			{
				user.Photo = "";
			}

			// If editing and photo changed, delete old photo
			if (userToEdit != null && !string.IsNullOrEmpty(oldPhoto) && oldPhoto != user.Photo)
			{
				DatabaseHelper.DeletePhoto(oldPhoto);
			}

			if (SaveUserToDatabase(user))
			{
				ShowMessage("User saved successfully!", true);
				this.DialogResult = DialogResult.OK;
			}
		}

		private string GetSelectedItems(CheckedListBox clb)
		{
			if (IsAllChecked(clb)) return "All";

			var selectedItems = new List<string>();
			for (int i = 1; i < clb.Items.Count; i++)
			{
				if (clb.GetItemChecked(i))
				{
					object obj = clb.Items[i];
					string value = obj != null ? obj.ToString() ?? string.Empty : string.Empty;
					if (!string.IsNullOrEmpty(value))
					{
						selectedItems.Add(value);
					}
				}
			}

			if (clb.Items.Count > 1 && selectedItems.Count == clb.Items.Count - 1)
			{
				return "All";
			}

			return string.Join(",", selectedItems);
		}

		private bool SaveUserToDatabase(ProjectManagerDesigner.User user)
		{
			try
			{
				bool isEdit = userToEdit != null;

				if (!isEdit)
				{
					// Check if user already exists in database
					if (DatabaseHelper.GetUserByEmail(user.Email) != null)
					{
						ShowMessage("Email already exists. Please use a different email.", false);
						return false;
					}

					// Add new user to database
					DatabaseHelper.AddUser(user);
				}
				else
				{
					// Check if email changed and if new email already exists
					if (!user.Email.Equals(userToEdit.Email ?? string.Empty, StringComparison.OrdinalIgnoreCase)
						&& DatabaseHelper.GetUserByEmail(user.Email) != null)
					{
						ShowMessage("Email already exists. Please use a different email.", false);
						return false;
					}

					// Update existing user in database
					DatabaseHelper.UpdateUser(user);
				}

				return true;
			}
			catch (Exception ex)
			{
				ShowMessage($"Error saving user: {ex.Message}", false);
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

		private string CsvEscape(string value)
		{
			if (value == null) return string.Empty;
			bool mustQuote = value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
			string escaped = value.Replace("\"", "\"\"");
			return mustQuote ? $"\"{escaped}\"" : escaped;
		}

		private bool EmailExists(string email, IEnumerable<string> lines)
		{
			foreach (var line in lines.Skip(1))
			{
				if (string.IsNullOrWhiteSpace(line)) continue;
				var parts = ParseCsvLine(line);
				if (parts.Count >= 1)
				{
					var existing = parts[0].Trim();
					if (existing.Equals(email ?? string.Empty, StringComparison.OrdinalIgnoreCase))
						return true;
				}
			}
			return false;
		}

		private bool IsValidEmail(string email)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(email)) return false;
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
			}
			catch
			{
				return false;
			}
		}

		private void ShowMessage(string message, bool isSuccess)
		{
			messageLabel.Text = message ?? string.Empty;
			messageLabel.ForeColor = isSuccess ? Color.Green : Color.Red;
		}

		private void RegionComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			string region = regionComboBox.SelectedItem as string ?? "All";
			
			// Get projects for the selected region
			IEnumerable<string> projects = region.Equals("All", StringComparison.OrdinalIgnoreCase)
				? masterProjects
				: (regionToProjects.TryGetValue(region, out var rp) ? rp : Enumerable.Empty<string>());

			// Clear and repopulate projects list
			suppressItemCheckEvents = true;
			try
			{
				projectsCheckedListBox.Items.Clear();
				projectsCheckedListBox.Items.Add("All");
				foreach (var project in projects)
				{
					if (!string.IsNullOrEmpty(project) && !project.Equals("All", StringComparison.OrdinalIgnoreCase))
						projectsCheckedListBox.Items.Add(project);
				}
				
				// Check "All" by default for new region selection
				if (projectsCheckedListBox.Items.Count > 0)
				{
					projectsCheckedListBox.SetItemChecked(0, true);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}

			// Update contracts based on the new projects
			PopulateContractsFromSelectedProjects();
			
			// Update items based on the new contracts
			PopulateItemsFromSelectedContracts();
		}

		private void ProjectsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (suppressItemCheckEvents) return;

			Action work = () =>
			{
				PopulateContractsFromSelectedProjects();
				PopulateItemsFromSelectedContracts();
			};

			var clb = (CheckedListBox)sender;
			if (!clb.IsHandleCreated) work();
			else clb.BeginInvoke(work);
		}

		private void ContractsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (suppressItemCheckEvents) return;

			Action work = () =>
			{
				PopulateItemsFromSelectedContracts();
			};

			var clb = (CheckedListBox)sender;
			if (!clb.IsHandleCreated) work();
			else clb.BeginInvoke(work);
		}

		private void ItemsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			// No additional filtering needed for items
		}

		private void PopulateContractsFromSelectedProjects()
		{
			// Get all visible projects (excluding "All")
			var visibleProjects = new List<string>();
			for (int i = 1; i < projectsCheckedListBox.Items.Count; i++)
			{
				var project = projectsCheckedListBox.Items[i]?.ToString();
				if (!string.IsNullOrEmpty(project))
					visibleProjects.Add(project);
			}

			// If "All" is checked, show contracts from all visible projects
			if (IsAllChecked(projectsCheckedListBox))
			{
				var union = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (var p in visibleProjects)
				{
					if (projectToContracts.TryGetValue(p, out var cs) && cs != null)
					{
						foreach (var c in cs) union.Add(c);
					}
				}

				RepopulateContractsList(union);
				return;
			}

			// If specific projects are checked, show only their contracts
			var selectedProjects = GetCheckedItemsIgnoringAll(projectsCheckedListBox);
			if (selectedProjects.Count == 0)
			{
				RepopulateContractsList(Enumerable.Empty<string>());
				return;
			}

			var unionSelected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var p in selectedProjects)
			{
				if (projectToContracts.TryGetValue(p, out var cs) && cs != null)
				{
					foreach (var c in cs) unionSelected.Add(c);
				}
			}
			RepopulateContractsList(unionSelected);
		}

		private void PopulateItemsFromSelectedContracts()
		{
			// Get all visible contracts (excluding "All")
			var visibleContracts = new List<string>();
			for (int i = 1; i < contractsCheckedListBox.Items.Count; i++)
			{
				var contract = contractsCheckedListBox.Items[i]?.ToString();
				if (!string.IsNullOrEmpty(contract))
					visibleContracts.Add(contract);
			}

			// If "All" is checked, show items from all visible contracts
			if (IsAllChecked(contractsCheckedListBox))
			{
				var union = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (var c in visibleContracts)
				{
					if (contractToItems.TryGetValue(c, out var ists) && ists != null)
					{
						foreach (var it in ists) union.Add(it);
					}
				}

				RepopulateItemsList(union);
				return;
			}

			// If specific contracts are checked, show only their items
			var selectedContracts = GetCheckedItemsIgnoringAll(contractsCheckedListBox);
			if (selectedContracts.Count == 0)
			{
				RepopulateItemsList(Enumerable.Empty<string>());
				return;
			}

			var unionSelected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var c in selectedContracts)
			{
				if (contractToItems.TryGetValue(c, out var ists) && ists != null)
				{
					foreach (var it in ists) unionSelected.Add(it);
				}
			}
			RepopulateItemsList(unionSelected);
		}

		private void RepopulateContractsList(IEnumerable<string> contracts)
		{
			suppressItemCheckEvents = true;
			try
			{
				contractsCheckedListBox.Items.Clear();
				contractsCheckedListBox.Items.Add("All");
				foreach (var contract in contracts)
				{
					if (!string.IsNullOrEmpty(contract) && !contract.Equals("All", StringComparison.OrdinalIgnoreCase))
						contractsCheckedListBox.Items.Add(contract);
				}

				// Check "All" by default
				if (contractsCheckedListBox.Items.Count > 0)
				{
					contractsCheckedListBox.SetItemChecked(0, true);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}
		}

		private void RepopulateItemsList(IEnumerable<string> items)
		{
			suppressItemCheckEvents = true;
			try
			{
				itemsCheckedListBox.Items.Clear();
				itemsCheckedListBox.Items.Add("All");
				foreach (var item in items)
				{
					if (!string.IsNullOrEmpty(item) && !item.Equals("All", StringComparison.OrdinalIgnoreCase))
						itemsCheckedListBox.Items.Add(item);
				}

				// Check "All" by default
				if (itemsCheckedListBox.Items.Count > 0)
				{
					itemsCheckedListBox.SetItemChecked(0, true);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}
		}

		private void RepopulateWithAll(CheckedListBox clb, IEnumerable<string> data, IEnumerable<string> toCheck = null)
		{
			bool previousAllChecked = clb.Items.Count > 0 && clb.GetItemChecked(0);
			var previousChecked = new HashSet<string>(toCheck ?? GetCheckedItemsIgnoringAll(clb), StringComparer.OrdinalIgnoreCase);

			suppressItemCheckEvents = true;
			try
			{
				clb.Items.Clear();
				clb.Items.Add("All");
				if (data != null)
				{
					foreach (var s in data)
					{
						if (!string.IsNullOrEmpty(s))
							clb.Items.Add(s);
					}
				}

				if (previousAllChecked || previousChecked.Count == 0)
				{
					for (int i = 0; i < clb.Items.Count; i++)
						clb.SetItemChecked(i, true);
				}
				else
				{
					for (int i = 1; i < clb.Items.Count; i++)
					{
						var val = clb.Items[i]?.ToString() ?? string.Empty;
						clb.SetItemChecked(i, previousChecked.Contains(val));
					}
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}

			SyncAllState(clb);
		}

		private void CheckAllItems(CheckedListBox clb)
		{
			suppressItemCheckEvents = true;
			try
			{
				for (int i = 0; i < clb.Items.Count; i++)
				{
					clb.SetItemChecked(i, true);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}
			SyncAllState(clb);
		}

		private void UncheckAllItems(CheckedListBox clb)
		{
			suppressItemCheckEvents = true;
			try
			{
				for (int i = 0; i < clb.Items.Count; i++)
				{
					clb.SetItemChecked(i, false);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}
			SyncAllState(clb);
		}

		private void SyncAllState(CheckedListBox clb)
		{
			if (clb.Items.Count == 0) return;

			bool allChecked = true;
			for (int i = 1; i < clb.Items.Count; i++)
			{
				if (!clb.GetItemChecked(i))
				{
					allChecked = false;
					break;
				}
			}

			suppressItemCheckEvents = true;
			try
			{
				if (clb.Items.Count > 0)
				{
					clb.SetItemChecked(0, allChecked && clb.Items.Count > 1);
				}
			}
			finally
			{
				suppressItemCheckEvents = false;
			}
		}

		private List<string> GetCheckedItemsIgnoringAll(CheckedListBox clb)
		{
			var selected = new List<string>();
			for (int i = 1; i < clb.Items.Count; i++)
			{
				if (clb.GetItemChecked(i))
				{
					object obj = clb.Items[i];
					string value = obj != null ? obj.ToString() ?? string.Empty : string.Empty;
					if (!string.IsNullOrEmpty(value))
					{
						selected.Add(value);
					}
				}
			}
			return selected;
		}

		private bool IsAllChecked(CheckedListBox clb)
		{
			return clb.Items.Count > 0 && clb.GetItemChecked(0);
		}

		private void SelectAllItemCheckRouter(object sender, ItemCheckEventArgs e)
		{
			if (suppressItemCheckEvents) return;

			var clb = (CheckedListBox)sender;

			if (e.Index == 0)
			{
				bool checkAll = e.NewValue == CheckState.Checked;

				Action apply = () =>
				{
					suppressItemCheckEvents = true;
					try
					{
						for (int i = 1; i < clb.Items.Count; i++)
							clb.SetItemChecked(i, checkAll);
					}
					finally
					{
						suppressItemCheckEvents = false;
					}
					SyncAllState(clb);
				};

				if (!clb.IsHandleCreated) apply();
				else clb.BeginInvoke(apply);
				return;
			}

			Action applyNonAll = () =>
			{
				if (e.NewValue == CheckState.Unchecked)
				{
					if (clb.Items.Count > 0 && clb.GetItemChecked(0))
					{
						suppressItemCheckEvents = true;
						try
						{
							clb.SetItemChecked(0, false);
						}
						finally
						{
							suppressItemCheckEvents = false;
						}
					}
				}
				else
				{
					SyncAllState(clb);
				}
			};

			if (!clb.IsHandleCreated) applyNonAll();
			else clb.BeginInvoke(applyNonAll);
		}

		private Dictionary<string, List<string>> BuildDefaultRegionToProjectsMap(List<string> regions, List<string> projects)
		{
			var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

			// Build from database first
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
			catch (Exception ex)
			{
				// If database fails, use fallback mapping
				// Fallback: assign all projects to all regions
				foreach (var r in regions)
				{
					if (!map.ContainsKey(r))
						map[r] = new List<string>(projects);
				}
			}

			// Fallback: assign all projects to all regions
			foreach (var r in regions)
			{
				if (!map.ContainsKey(r))
					map[r] = new List<string>(projects);
			}

			return map;
		}

		private Dictionary<string, List<string>> BuildDefaultProjectToContractsMap(List<string> projects, List<string> contracts)
		{
			var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

			// Build from database and filesystem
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
										projectContracts.Add(contractName);
								}
							}

							// Get contracts from CURVE folder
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
			catch (Exception ex)
			{
				// If database fails, use fallback mapping
				// Fallback: assign all contracts to all projects
				foreach (var p in projects)
				{
					if (!map.ContainsKey(p))
						map[p] = new List<string>(contracts);
				}
			}

			// Fallback: assign all contracts to all projects
			foreach (var p in projects)
			{
				if (!map.ContainsKey(p))
					map[p] = new List<string>(contracts);
			}

			return map;
		}

		private Dictionary<string, List<string>> BuildDefaultContractToItemsMap(List<string> contracts, List<string> items)
		{
			var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			foreach (var c in contracts)
			{
				map[c] = new List<string>(items);
			}
			return map;
		}



		// Filesystem-driven mapping

		public void RebuildMappingsFromFilesystem(string baseRootPath)
		{
			try
			{
				var newMasterRegions = new List<string>();
				var newMasterProjects = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				var newMasterContracts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				var newMasterItems = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

				regionToProjects.Clear();
				projectToContracts.Clear();
				contractToItems.Clear();

				if (!Directory.Exists(baseRootPath))
				{
					ShowMessage($"Base path not found: {baseRootPath}", false);
					return;
				}

				foreach (var regionDir in Directory.EnumerateDirectories(baseRootPath))
				{
					var regionName = Path.GetFileName(regionDir);
					if (string.IsNullOrWhiteSpace(regionName)) continue;
					newMasterRegions.Add(regionName);

					var regionProjects = new List<string>();
					foreach (var projectDir in Directory.EnumerateDirectories(regionDir))
					{
						var projectName = Path.GetFileName(projectDir);
						if (string.IsNullOrWhiteSpace(projectName)) continue;
						regionProjects.Add(projectName);
						newMasterProjects.Add(projectName);

						var projectContracts = new List<string>();
						foreach (var contractDir in Directory.EnumerateDirectories(projectDir))
						{
							var contractName = Path.GetFileName(contractDir);
							if (string.IsNullOrWhiteSpace(contractName)) continue;
							projectContracts.Add(contractName);
							newMasterContracts.Add(contractName);

							var items = Directory.EnumerateDirectories(contractDir)
								.Select(Path.GetFileName)
								.Where(n => !string.IsNullOrWhiteSpace(n))
								.ToList();

							if (items.Count == 0)
							{
								items = Directory.EnumerateFiles(contractDir)
									.Select(Path.GetFileNameWithoutExtension)
									.Where(n => !string.IsNullOrWhiteSpace(n))
									.ToList();
							}

							if (items.Count > 0)
							{
								contractToItems[contractName] = items;
								foreach (var it in items) newMasterItems.Add(it);
							}
						}

						projectToContracts[projectName] = projectContracts;
					}

					regionToProjects[regionName] = regionProjects;
				}

				masterRegions = new List<string>(newMasterRegions);
				masterProjects = new List<string>(newMasterProjects);
				masterContracts = new List<string>(newMasterContracts);
				masterItems = new List<string>(newMasterItems);

				string prevRegion = regionComboBox.SelectedItem as string ?? "All";

				regionComboBox.BeginUpdate();
				try
				{
					regionComboBox.Items.Clear();
					regionComboBox.Items.Add("All");
					regionComboBox.Items.AddRange(masterRegions.ToArray());

					int idx = regionComboBox.Items.IndexOf(prevRegion);
					regionComboBox.SelectedIndex = idx >= 0 ? idx : 0;
				}
				finally
				{
					regionComboBox.EndUpdate();
				}

				RegionComboBox_SelectedIndexChanged(this, EventArgs.Empty);
				ShowMessage("Data loaded from folders.", true);
			}
			catch (Exception ex)
			{
				ShowMessage($"Error reading folders: {ex.Message}", false);
			}
		}

		public void BindProjectContractsFromFolder(string projectName, string projectFolderPath)
		{
			if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(projectFolderPath)) return;
			if (!Directory.Exists(projectFolderPath)) return;

			var contracts = Directory.EnumerateDirectories(projectFolderPath)
				.Select(Path.GetFileName)
				.Where(n => !string.IsNullOrWhiteSpace(n))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList();

			projectToContracts[projectName] = contracts;

			foreach (var contractName in contracts)
			{
				var contractPath = Path.Combine(projectFolderPath, contractName);
				var items = Directory.EnumerateDirectories(contractPath)
					.Select(Path.GetFileName)
					.Where(n => !string.IsNullOrWhiteSpace(n))
					.ToList();

				if (items.Count == 0)
				{
					items = Directory.EnumerateFiles(contractPath)
						.Select(Path.GetFileNameWithoutExtension)
						.Where(n => !string.IsNullOrWhiteSpace(n))
						.ToList();
				}

				if (items.Count > 0)
				{
					contractToItems[contractName] = items;
				}
			}

			if (IsAllChecked(projectsCheckedListBox) || IsProjectSelected(projectName))
			{
				PopulateContractsFromSelectedProjects();
				PopulateItemsFromSelectedContracts();
			}
		}

		private bool IsProjectSelected(string projectName)
		{
			for (int i = 1; i < projectsCheckedListBox.Items.Count; i++)
			{
				var name = projectsCheckedListBox.Items[i]?.ToString() ?? string.Empty;
				if (name.Equals(projectName ?? string.Empty, StringComparison.OrdinalIgnoreCase)
					&& projectsCheckedListBox.GetItemChecked(i))
				{
					return true;
				}
			}
			return false;
		}

		private void SelectPhotoButton_Click(object sender, EventArgs e)
		{
			using (var openFileDialog = new OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
				openFileDialog.Title = "Select a Photo";
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						using (var fs = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read))
						{
							photoPictureBox.Image = Image.FromStream(fs);
						}
						selectedPhotoPath = openFileDialog.FileName;
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}

		private void ClearPhotoButton_Click(object sender, EventArgs e)
		{
			photoPictureBox.Image = null;
			selectedPhotoPath = "";
		}
	}
}