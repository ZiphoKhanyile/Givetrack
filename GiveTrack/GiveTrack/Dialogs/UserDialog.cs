using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Models;

namespace GiveTrack.Dialogs
{
    /// <summary>
    /// Add/edit modal for a User (employee). The password field only appears when adding a
    /// new user — editing here changes full name, role, email and phone. Username and the
    /// generated employee number are fixed once created.
    /// </summary>
    public class UserDialog : Form
    {
        private readonly TextBox _fullNameBox;
        private readonly TextBox _usernameBox;
        private readonly TextBox _passwordBox;
        private readonly TextBox _emailBox;
        private readonly TextBox _phoneBox;
        private readonly ComboBox _roleCombo;
        private readonly bool _isEdit;

        public string FullName => _fullNameBox.Text.Trim();
        public string Username => _usernameBox.Text.Trim();
        public string Password => _passwordBox?.Text ?? "";
        public string Email => _emailBox.Text.Trim();
        public string Phone => _phoneBox.Text.Trim();
        public string Role => _roleCombo.SelectedItem?.ToString() ?? "Staff";

        public UserDialog(string title, User existing = null)
        {
            _isEdit = existing != null;

            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.Background;
            Font = Theme.Body;

            int y = 20;

            if (_isEdit)
            {
                AddLabel("Employee #", y); y += 24;
                var empNumberBox = AddTextBox(y, existing.EmployeeNumber);
                empNumberBox.Enabled = false;
                y += 40;
            }

            AddLabel("Full name", y); y += 24;
            _fullNameBox = AddTextBox(y, existing?.FullName ?? ""); y += 40;

            AddLabel("Username", y); y += 24;
            _usernameBox = AddTextBox(y, existing?.Username ?? "");
            _usernameBox.Enabled = !_isEdit;
            y += 40;

            if (!_isEdit)
            {
                AddLabel("Password", y); y += 24;
                _passwordBox = AddTextBox(y, "");
                _passwordBox.UseSystemPasswordChar = true;
                y += 40;
            }

            AddLabel("Email", y); y += 24;
            _emailBox = AddTextBox(y, existing?.Email ?? ""); y += 40;

            AddLabel("Phone", y); y += 24;
            _phoneBox = AddTextBox(y, existing?.Phone ?? ""); y += 40;

            AddLabel("Role", y); y += 24;
            _roleCombo = new ComboBox
            {
                Location = new Point(20, y),
                Size = new Size(150, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _roleCombo.Items.AddRange(new object[] { "Admin", "Staff" });
            _roleCombo.SelectedItem = existing?.Role ?? "Staff";
            if (_roleCombo.SelectedItem == null) _roleCombo.SelectedIndex = 1;
            Controls.Add(_roleCombo);
            y += 40;

            var saveButton = new Button
            {
                Text = "Save",
                DialogResult = DialogResult.OK,
                Location = new Point(200, y + 10),
                Size = new Size(80, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_fullNameBox.Text) || string.IsNullOrWhiteSpace(_usernameBox.Text)
                    || string.IsNullOrWhiteSpace(_emailBox.Text) || string.IsNullOrWhiteSpace(_phoneBox.Text)
                    || (!_isEdit && string.IsNullOrWhiteSpace(_passwordBox.Text)))
                {
                    MessageBox.Show(this, "Please fill in all fields.", "Missing details",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }
                if (!_emailBox.Text.Contains("@") || !_emailBox.Text.Contains("."))
                {
                    MessageBox.Show(this, "Enter a valid email address.", "Invalid email",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };
            Controls.Add(saveButton);

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(290, y + 10),
                Size = new Size(80, 32),
                BackColor = Theme.CardBackground,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.FlatAppearance.BorderSize = 1;
            cancelButton.FlatAppearance.BorderColor = Theme.Border;
            Controls.Add(cancelButton);

            ClientSize = new Size(360, y + 60);
            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void AddLabel(string text, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, y)
            });
        }

        private TextBox AddTextBox(int y, string value)
        {
            var box = new TextBox
            {
                Location = new Point(20, y),
                Size = new Size(280, 26),
                Text = value
            };
            Controls.Add(box);
            return box;
        }
    }
}
