using System.Drawing;
using System.Windows.Forms;

namespace GiveTrack.Dialogs
{
    /// <summary>Add/rename modal for a Category — just a name field.</summary>
    public class CategoryDialog : Form
    {
        private readonly TextBox _nameBox;

        public string CategoryName => _nameBox.Text.Trim();

        public CategoryDialog(string title, string initialName = "")
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 140);
            BackColor = Theme.Background;
            Font = Theme.Body;

            Controls.Add(new Label
            {
                Text = "Category name",
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 20)
            });

            _nameBox = new TextBox
            {
                Location = new Point(20, 44),
                Size = new Size(320, 26),
                Text = initialName
            };
            Controls.Add(_nameBox);

            var saveButton = new Button
            {
                Text = "Save",
                DialogResult = DialogResult.OK,
                Location = new Point(180, 90),
                Size = new Size(80, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_nameBox.Text))
                {
                    MessageBox.Show(this, "Category name can't be empty.", "Missing name",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };
            Controls.Add(saveButton);

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(270, 90),
                Size = new Size(80, 32),
                BackColor = Theme.CardBackground,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.FlatAppearance.BorderSize = 1;
            cancelButton.FlatAppearance.BorderColor = Theme.Border;
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }
    }
}
