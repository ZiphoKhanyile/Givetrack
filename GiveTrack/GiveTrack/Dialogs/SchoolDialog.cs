using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Models;

namespace GiveTrack.Dialogs
{
    /// <summary>Add/edit modal for a School — name, address, and contact info are all required.</summary>
    public class SchoolDialog : Form
    {
        private readonly TextBox _nameBox;
        private readonly TextBox _addressBox;
        private readonly TextBox _contactBox;

        public string SchoolName => _nameBox.Text.Trim();
        public string Address => _addressBox.Text.Trim();
        public string ContactInfo => _contactBox.Text.Trim();

        public SchoolDialog(string title, School existing = null)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 260);
            BackColor = Theme.Background;
            Font = Theme.Body;

            int y = 20;

            Controls.Add(new Label { Text = "School name", ForeColor = Theme.TextPrimary, AutoSize = true, Location = new Point(20, y) });
            y += 24;
            _nameBox = new TextBox { Location = new Point(20, y), Size = new Size(320, 26), Text = existing?.Name ?? "" };
            Controls.Add(_nameBox);
            y += 40;

            Controls.Add(new Label { Text = "Address", ForeColor = Theme.TextPrimary, AutoSize = true, Location = new Point(20, y) });
            y += 24;
            _addressBox = new TextBox { Location = new Point(20, y), Size = new Size(320, 26), Text = existing?.Address ?? "" };
            Controls.Add(_addressBox);
            y += 40;

            Controls.Add(new Label { Text = "Contact info", ForeColor = Theme.TextPrimary, AutoSize = true, Location = new Point(20, y) });
            y += 24;
            _contactBox = new TextBox { Location = new Point(20, y), Size = new Size(320, 26), Text = existing?.ContactInfo ?? "" };
            Controls.Add(_contactBox);
            y += 44;

            var saveButton = new Button
            {
                Text = "Save",
                DialogResult = DialogResult.OK,
                Location = new Point(180, y),
                Size = new Size(80, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_nameBox.Text) || string.IsNullOrWhiteSpace(_addressBox.Text)
                    || string.IsNullOrWhiteSpace(_contactBox.Text))
                {
                    MessageBox.Show(this, "School name, address and contact info are all required.", "Missing details",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };
            Controls.Add(saveButton);

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(270, y),
                Size = new Size(80, 32),
                BackColor = Theme.CardBackground,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.FlatAppearance.BorderSize = 1;
            cancelButton.FlatAppearance.BorderColor = Theme.Border;
            Controls.Add(cancelButton);

            ClientSize = new Size(360, y + 55);
            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }
    }
}
