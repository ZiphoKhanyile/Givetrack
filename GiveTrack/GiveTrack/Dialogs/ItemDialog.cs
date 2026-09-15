using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GiveTrack.Models;

namespace GiveTrack.Dialogs
{
    /// <summary>
    /// Add/edit modal for an Item. Stock is only editable when adding a brand-new item —
    /// existing stock changes go through Log Donation / Log Distribution, not this form.
    /// </summary>
    public class ItemDialog : Form
    {
        private readonly TextBox _nameBox;
        private readonly ComboBox _categoryCombo;
        private readonly TextBox _unitBox;
        private readonly NumericUpDown _thresholdBox;
        private readonly NumericUpDown _stockBox;
        private readonly bool _isEdit;

        public string ItemName => _nameBox.Text.Trim();
        public int CategoryId => ((Category)_categoryCombo.SelectedItem).CategoryId;
        public string Unit => _unitBox.Text.Trim();
        public int Threshold => (int)_thresholdBox.Value;
        public int InitialStock => (int)_stockBox.Value;

        public ItemDialog(string title, List<Category> categories, Item existing = null)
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
            AddLabel("Item name", y); y += 24;
            _nameBox = AddTextBox(y, existing?.Name ?? ""); y += 40;

            AddLabel("Category", y); y += 24;
            _categoryCombo = new ComboBox
            {
                Location = new Point(20, y),
                Size = new Size(320, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name"
            };
            _categoryCombo.Items.AddRange(categories.Cast<object>().ToArray());
            if (_isEdit)
                _categoryCombo.SelectedItem = categories.FirstOrDefault(c => c.CategoryId == existing.CategoryId);
            else if (categories.Count > 0)
                _categoryCombo.SelectedIndex = 0;
            Controls.Add(_categoryCombo);
            y += 40;

            AddLabel("Unit (e.g. cans, packs, kg)", y); y += 24;
            _unitBox = AddTextBox(y, existing?.Unit ?? ""); y += 40;

            AddLabel("Low stock threshold", y); y += 24;
            _thresholdBox = new NumericUpDown
            {
                Location = new Point(20, y),
                Size = new Size(150, 26),
                Minimum = 0,
                Maximum = 100000,
                Value = existing?.LowStockThreshold ?? 5
            };
            Controls.Add(_thresholdBox);
            y += 40;

            if (!_isEdit)
            {
                AddLabel("Initial stock", y); y += 24;
                _stockBox = new NumericUpDown
                {
                    Location = new Point(20, y),
                    Size = new Size(150, 26),
                    Minimum = 0,
                    Maximum = 1000000,
                    Value = 0
                };
                Controls.Add(_stockBox);
                y += 40;
            }
            else
            {
                // Not shown for edits — current stock is changed via donations/distributions only.
                _stockBox = new NumericUpDown { Value = existing.CurrentStock };
            }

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
                if (string.IsNullOrWhiteSpace(_nameBox.Text) || string.IsNullOrWhiteSpace(_unitBox.Text)
                    || _categoryCombo.SelectedItem == null)
                {
                    MessageBox.Show(this, "Please fill in name, unit, and category.", "Missing details",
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

            ClientSize = new Size(380, y + 60);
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
                Size = new Size(320, 26),
                Text = value
            };
            Controls.Add(box);
            return box;
        }
    }
}
