using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class LogDonationControl : UserControl
    {
        private CheckBox _anonymousCheck;
        private TextBox _donorNameBox;
        private ComboBox _categoryCombo;

        // Shown when the selected category already has items to pick from
        private ComboBox _itemCombo;

        // Shown when the selected category has no items yet — nothing to pick, so type it instead
        private TextBox _newItemNameBox;
        private Label _newItemHint;

        private NumericUpDown _quantityUpDown;
        private DateTimePicker _datePicker;
        private Label _statusLabel;

        private List<Category> _categories = new List<Category>();

        public LogDonationControl()
        {
            BackColor = Theme.Background;
            Dock = DockStyle.Fill;
            BuildLayout();
        }

        private void BuildLayout()
        {
            var heading = new Label
            {
                Text = "Log a Donation",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Record an incoming donation and update stock",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var card = new Panel
            {
                Location = new Point(30, 95),
                Size = new Size(560, 440),
                BackColor = Theme.CardBackground
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            Controls.Add(card);

            int y = 30;
            int x = 30;
            int fieldWidth = 480;

            AddLabel(card, "Donor *", x, y);
            y += 26;
            _anonymousCheck = new CheckBox
            {
                Text = "Anonymous donor",
                Location = new Point(x, y),
                AutoSize = true,
                Font = Theme.Body
            };
            _anonymousCheck.CheckedChanged += (s, e) => _donorNameBox.Enabled = !_anonymousCheck.Checked;
            card.Controls.Add(_anonymousCheck);
            y += 32;

            _donorNameBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(fieldWidth, 28),
                Font = Theme.Body
            };
            _donorNameBox.SetPlaceholder("Donor name (required unless anonymous)");
            card.Controls.Add(_donorNameBox);
            y += 46;

            AddLabel(card, "Category *", x, y);
            y += 26;
            _categoryCombo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(fieldWidth, 28),
                Font = Theme.Body,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name",
                ValueMember = "CategoryId"
            };
            _categoryCombo.SelectedIndexChanged += (s, e) => OnCategoryChanged();
            card.Controls.Add(_categoryCombo);
            y += 46;

            // Only one of these two is ever visible at a time, in the same spot:
            // an item picker when the category already has items, or a plain text
            // box when it doesn't (nothing to pick, so type the name instead).
            AddLabel(card, "Item *", x, y);
            y += 26;
            _itemCombo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(fieldWidth, 28),
                Font = Theme.Body,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name",
                ValueMember = "ItemId"
            };
            card.Controls.Add(_itemCombo);

            _newItemNameBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(fieldWidth, 28),
                Font = Theme.Body,
                Visible = false
            };
            _newItemNameBox.SetPlaceholder("Item name, e.g. Blazer");
            card.Controls.Add(_newItemNameBox);
            y += 30;

            _newItemHint = new Label
            {
                Text = "No items in this category yet — type the item name and it'll be added as you save.",
                Font = Theme.Small,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                MaximumSize = new Size(fieldWidth, 0),
                Location = new Point(x, y),
                Visible = false
            };
            card.Controls.Add(_newItemHint);
            y += 34;

            AddLabel(card, "Quantity *", x, y);
            y += 26;
            _quantityUpDown = new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(150, 28),
                Font = Theme.Body,
                Minimum = 1,
                Maximum = 100000,
                Value = 1
            };
            card.Controls.Add(_quantityUpDown);

            AddLabel(card, "Date Received *", x + 200, y - 26);
            _datePicker = new DateTimePicker
            {
                Location = new Point(x + 200, y),
                Size = new Size(280, 28),
                Font = Theme.Body,
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };
            card.Controls.Add(_datePicker);
            y += 60;

            var saveButton = new Button
            {
                Text = "Save Donation",
                Location = new Point(x, y),
                Size = new Size(160, 38),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;
            card.Controls.Add(saveButton);

            var clearButton = new Button
            {
                Text = "Clear",
                Location = new Point(x + 172, y),
                Size = new Size(100, 38),
                BackColor = Theme.Background,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            clearButton.FlatAppearance.BorderColor = Theme.Border;
            clearButton.Click += (s, e) => { ClearForm(); _statusLabel.Text = ""; };
            card.Controls.Add(clearButton);
            y += 46;

            _statusLabel = new Label
            {
                Text = "",
                Font = Theme.Small,
                Location = new Point(x, y),
                AutoSize = true,
                MaximumSize = new Size(fieldWidth, 0)
            };
            card.Controls.Add(_statusLabel);

            LoadCategories();
        }

        private void LoadCategories()
        {
            _categories = new CategoryRepository().GetAll();
            _categoryCombo.DataSource = null;
            _categoryCombo.DataSource = _categories;
            _categoryCombo.DisplayMember = "Name";
            _categoryCombo.ValueMember = "CategoryId";

            if (_categories.Count > 0) _categoryCombo.SelectedIndex = 0;
            else OnCategoryChanged();
        }

        private void OnCategoryChanged()
        {
            if (!(_categoryCombo.SelectedItem is Category category))
            {
                _itemCombo.Visible = false;
                _newItemNameBox.Visible = false;
                _newItemHint.Visible = false;
                return;
            }

            var itemsInCategory = new ItemRepository().GetAll()
                .Where(i => i.CategoryId == category.CategoryId)
                .ToList();

            bool hasItems = itemsInCategory.Count > 0;
            _itemCombo.Visible = hasItems;
            _newItemNameBox.Visible = !hasItems;
            _newItemHint.Visible = !hasItems;

            if (hasItems)
            {
                _itemCombo.DataSource = null;
                _itemCombo.DataSource = itemsInCategory;
                _itemCombo.DisplayMember = "Name";
                _itemCombo.ValueMember = "ItemId";
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            _statusLabel.ForeColor = Theme.Danger;

            if (!_anonymousCheck.Checked && string.IsNullOrWhiteSpace(_donorNameBox.Text))
            {
                _statusLabel.Text = "Enter a donor name, or check Anonymous donor.";
                return;
            }
            if (!(_categoryCombo.SelectedItem is Category category))
            {
                _statusLabel.Text = "Select a category.";
                return;
            }
            if (_quantityUpDown.Value < 1)
            {
                _statusLabel.Text = "Quantity must be at least 1.";
                return;
            }
            if (_datePicker.Value.Date > DateTime.Today)
            {
                _statusLabel.Text = "Date received can't be in the future.";
                return;
            }

            bool creatingNewItem = _newItemNameBox.Visible;
            int itemId;
            string itemName;

            try
            {
                if (creatingNewItem)
                {
                    if (string.IsNullOrWhiteSpace(_newItemNameBox.Text))
                    {
                        _statusLabel.Text = "Enter a name for the item.";
                        return;
                    }

                    itemName = _newItemNameBox.Text.Trim();
                    itemId = new ItemRepository().Add(new Item
                    {
                        Name = itemName,
                        CategoryId = category.CategoryId,
                        Unit = "piece",
                        CurrentStock = 0,
                        LowStockThreshold = 5
                    });
                }
                else
                {
                    if (!(_itemCombo.SelectedItem is Item item))
                    {
                        _statusLabel.Text = "Select an item.";
                        return;
                    }
                    itemId = item.ItemId;
                    itemName = item.Name;
                }

                int? donorId = null;
                if (!_anonymousCheck.Checked)
                {
                    donorId = new DonorRepository().Add(_donorNameBox.Text.Trim(), null);
                }

                new DonationRepository().LogDonation(new Donation
                {
                    DonorId = donorId,
                    ItemId = itemId,
                    Quantity = (int)_quantityUpDown.Value,
                    DonationDate = _datePicker.Value,
                    LoggedByUserId = Session.CurrentUser.UserId
                });

                _statusLabel.ForeColor = Theme.Primary;
                _statusLabel.Text = $"Saved — {itemName} stock updated.";
                ClearForm();
                LoadCategories();
            }
            catch (System.Data.SqlClient.SqlException)
            {
                _statusLabel.Text = "Couldn't save — database connection problem.";
            }
        }

        private void ClearForm()
        {
            _anonymousCheck.Checked = false;
            _donorNameBox.Clear();
            _newItemNameBox.Clear();
            _quantityUpDown.Value = 1;
            _datePicker.Value = DateTime.Today;
            if (_categoryCombo.Items.Count > 0) _categoryCombo.SelectedIndex = 0;
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Font = Theme.Small,
                ForeColor = Theme.TextSecondary,
                Location = new Point(x, y),
                AutoSize = true
            });
        }
    }
}
