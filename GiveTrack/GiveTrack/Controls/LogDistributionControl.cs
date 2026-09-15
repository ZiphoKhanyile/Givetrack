using System;
using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class LogDistributionControl : UserControl
    {
        private ComboBox _itemCombo;
        private Label _currentStockLabel;
        private NumericUpDown _quantityUpDown;
        private ComboBox _schoolCombo;
        private Label _noSchoolsHint;
        private DateTimePicker _datePicker;
        private Label _statusLabel;

        public LogDistributionControl()
        {
            BackColor = Theme.Background;
            Dock = DockStyle.Fill;
            BuildLayout();
        }

        private void BuildLayout()
        {
            var heading = new Label
            {
                Text = "Log a Distribution",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Record items given out and update stock",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var card = new Panel
            {
                Location = new Point(30, 95),
                Size = new Size(560, 400),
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

            AddLabel(card, "Item", x, y);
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
            _itemCombo.SelectedIndexChanged += (s, e) => UpdateStockLabel();
            card.Controls.Add(_itemCombo);
            y += 34;

            _currentStockLabel = new Label
            {
                Text = "Current stock: —",
                Font = Theme.Small,
                ForeColor = Theme.TextSecondary,
                Location = new Point(x, y),
                AutoSize = true
            };
            card.Controls.Add(_currentStockLabel);
            y += 36;

            AddLabel(card, "Quantity to Give Out", x, y);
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
            y += 46;

            AddLabel(card, "School", x, y);
            y += 26;
            _schoolCombo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(fieldWidth, 28),
                Font = Theme.Body,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name",
                ValueMember = "SchoolId"
            };
            card.Controls.Add(_schoolCombo);
            y += 24;
            _noSchoolsHint = new Label
            {
                Text = "No schools yet — add one from the Schools page first.",
                Font = Theme.Small,
                ForeColor = Theme.Danger,
                AutoSize = true,
                Location = new Point(x, y),
                Visible = false
            };
            card.Controls.Add(_noSchoolsHint);
            y += 22;

            AddLabel(card, "Date Given", x, y);
            y += 26;
            _datePicker = new DateTimePicker
            {
                Location = new Point(x, y),
                Size = new Size(280, 28),
                Font = Theme.Body,
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };
            card.Controls.Add(_datePicker);
            y += 60;

            var saveButton = new Button
            {
                Text = "Save Distribution",
                Location = new Point(x, y),
                Size = new Size(170, 38),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;
            card.Controls.Add(saveButton);

            var cancelButton = new Button
            {
                Text = "Clear",
                Location = new Point(x + 182, y),
                Size = new Size(100, 38),
                BackColor = Theme.Background,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            cancelButton.FlatAppearance.BorderColor = Theme.Border;
            cancelButton.Click += (s, e) => { ClearForm(); _statusLabel.Text = ""; };
            card.Controls.Add(cancelButton);
            y += 46;

            _statusLabel = new Label
            {
                Text = "",
                Font = Theme.Small,
                Location = new Point(x, y),
                AutoSize = true
            };
            card.Controls.Add(_statusLabel);

            LoadItems();
            LoadSchools();
        }

        private void LoadItems()
        {
            _itemCombo.DataSource = new ItemRepository().GetAll();
            UpdateStockLabel();
        }

        private void LoadSchools()
        {
            var schools = new SchoolRepository().GetAll();
            _schoolCombo.DataSource = schools;
            _noSchoolsHint.Visible = schools.Count == 0;
        }

        private void UpdateStockLabel()
        {
            if (_itemCombo.SelectedItem is Item item)
            {
                _currentStockLabel.Text = item.CurrentStock > 0
                    ? $"Current stock: {item.CurrentStock} {item.Unit}"
                    : $"Current stock: 0 {item.Unit} — log a donation for this item first.";
                _currentStockLabel.ForeColor = item.CurrentStock > 0 ? Theme.TextSecondary : Theme.Danger;
            }
            else
            {
                _currentStockLabel.Text = "Current stock: —";
                _currentStockLabel.ForeColor = Theme.TextSecondary;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            _statusLabel.ForeColor = Theme.Danger;

            if (!(_itemCombo.SelectedItem is Item item))
            {
                _statusLabel.Text = "Select an item.";
                return;
            }
            if (!(_schoolCombo.SelectedItem is School school))
            {
                _statusLabel.Text = _schoolCombo.Items.Count == 0
                    ? "No schools yet — add one from the Schools page first."
                    : "Select a school.";
                return;
            }
            if (_quantityUpDown.Value < 1)
            {
                _statusLabel.Text = "Quantity must be at least 1.";
                return;
            }
            if (_datePicker.Value.Date > DateTime.Today)
            {
                _statusLabel.Text = "Date given can't be in the future.";
                return;
            }

            try
            {
                new DistributionRepository().LogDistribution(new Distribution
                {
                    ItemId = item.ItemId,
                    Quantity = (int)_quantityUpDown.Value,
                    SchoolId = school.SchoolId,
                    DistributionDate = _datePicker.Value,
                    LoggedByUserId = Session.CurrentUser.UserId
                });

                _statusLabel.ForeColor = Theme.Primary;
                _statusLabel.Text = $"Saved — {item.Name} sent to {school.Name}.";
                ClearForm();
                LoadItems();
            }
            catch (InsufficientStockException ex)
            {
                _statusLabel.Text = ex.Message;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                _statusLabel.Text = "Couldn't save — database connection problem.";
            }
        }

        private void ClearForm()
        {
            _quantityUpDown.Value = 1;
            _datePicker.Value = DateTime.Today;
            if (_itemCombo.Items.Count > 0) _itemCombo.SelectedIndex = 0;
            if (_schoolCombo.Items.Count > 0) _schoolCombo.SelectedIndex = 0;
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
