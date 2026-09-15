using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Dialogs;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class UserManagementControl : UserControl
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private DataGridView _grid;
        private List<User> _users = new List<User>();

        public UserManagementControl()
        {
            BackColor = Theme.Background;
            Dock = DockStyle.Fill;
            BuildLayout();
            LoadData();
        }

        private void BuildLayout()
        {
            var heading = new Label
            {
                Text = "User Management",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Admin only — manage staff accounts",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var addButton = new Button
            {
                Text = "+ Add User",
                Location = new Point(30, 95),
                Size = new Size(130, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += (s, e) => AddUser();
            Controls.Add(addButton);

            _grid = new DataGridView
            {
                Location = new Point(30, 140),
                Size = new Size(820, 380)
            };
            GridStyle.Apply(_grid);

            _grid.Columns.Add("EmployeeNumber", "Employee #");
            _grid.Columns.Add("FullName", "Full Name");
            _grid.Columns.Add("Username", "Username");
            _grid.Columns.Add("Email", "Email");
            _grid.Columns.Add("Role", "Role");
            _grid.Columns.Add("Status", "Status");
            _grid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Edit", Text = "Edit", UseColumnTextForButtonValue = true, HeaderText = "" });
            _grid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Toggle", Text = "Toggle", UseColumnTextForButtonValue = true, HeaderText = "" });
            _grid.CellClick += Grid_CellClick;

            Controls.Add(_grid);
        }

        private void LoadData()
        {
            try
            {
                _users = _userRepo.GetAll();
                _grid.Rows.Clear();
                foreach (var user in _users)
                {
                    string status = user.IsActive ? "Active" : "Disabled";
                    string toggleLabel = user.IsActive ? "Disable" : "Enable";
                    int rowIndex = _grid.Rows.Add(user.EmployeeNumber, user.FullName, user.Username, user.Email, user.Role, status, "Edit", toggleLabel);
                    _grid.Rows[rowIndex].Tag = user;
                    if (!user.IsActive)
                        _grid.Rows[rowIndex].DefaultCellStyle.ForeColor = Theme.TextSecondary;
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddUser()
        {
            using (var dialog = new UserDialog("Add User"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    if (_userRepo.UsernameExists(dialog.Username))
                    {
                        MessageBox.Show(this, "That username is already taken.", "Username in use",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _userRepo.Add(new User
                    {
                        FullName = dialog.FullName,
                        Username = dialog.Username,
                        Role = dialog.Role,
                        Email = dialog.Email,
                        Phone = dialog.Phone
                    }, dialog.Password);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't add the user.", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            var user = (User)row.Tag;
            var columnName = _grid.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
                using (var dialog = new UserDialog("Edit User", user))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        _userRepo.Update(user.UserId, dialog.FullName, dialog.Role, dialog.Email, dialog.Phone);
                        LoadData();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(this, "Couldn't update the user.", "Database error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else if (columnName == "Toggle")
            {
                bool newStatus = !user.IsActive;
                string verb = newStatus ? "enable" : "disable";
                var confirm = MessageBox.Show(this, $"Are you sure you want to {verb} \"{user.Username}\"?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    _userRepo.SetActive(user.UserId, newStatus);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't update this user's status.", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
