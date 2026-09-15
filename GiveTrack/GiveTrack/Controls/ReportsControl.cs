using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GiveTrack.Data;

namespace GiveTrack.Controls
{
    public class ReportsControl : UserControl
    {
        private readonly DonationRepository _donationRepo = new DonationRepository();
        private readonly DistributionRepository _distributionRepo = new DistributionRepository();

        private ComboBox _periodCombo;
        private DataGridView _donationsGrid;
        private DataGridView _distributionsGrid;
        private List<KeyValuePair<string, int>> _donationTotals = new List<KeyValuePair<string, int>>();
        private List<KeyValuePair<string, int>> _distributionTotals = new List<KeyValuePair<string, int>>();

        public ReportsControl()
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
                Text = "Reports",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Donation and distribution totals by category",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            _periodCombo = new ComboBox
            {
                Location = new Point(30, 95),
                Size = new Size(200, 28),
                Font = Theme.Body,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _periodCombo.Items.Add("This Month");
            _periodCombo.Items.Add("All Time");
            _periodCombo.SelectedIndex = 0;
            _periodCombo.SelectedIndexChanged += (s, e) => LoadData();
            Controls.Add(_periodCombo);

            var donationsLabel = new Label
            {
                Text = "Donations Received by Category",
                Font = Theme.SubHeading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 145)
            };
            Controls.Add(donationsLabel);

            _donationsGrid = BuildGrid(new Point(30, 180), new Size(460, 220));
            _donationsGrid.Columns.Add("Category", "Category");
            _donationsGrid.Columns.Add("TotalDonated", "Total Donated");
            Controls.Add(_donationsGrid);

            var distributionsLabel = new Label
            {
                Text = "Distributions Made by Category",
                Font = Theme.SubHeading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(520, 145)
            };
            Controls.Add(distributionsLabel);

            _distributionsGrid = BuildGrid(new Point(520, 180), new Size(460, 220));
            _distributionsGrid.Columns.Add("Category", "Category");
            _distributionsGrid.Columns.Add("TotalDistributed", "Total Distributed");
            Controls.Add(_distributionsGrid);

            var exportButton = new Button
            {
                Text = "Export to CSV",
                Location = new Point(30, 420),
                Size = new Size(150, 36),
                BackColor = Theme.Background,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            exportButton.FlatAppearance.BorderColor = Theme.Border;
            exportButton.Click += (s, e) => ExportToCsv();
            Controls.Add(exportButton);
        }

        private DataGridView BuildGrid(Point location, Size size)
        {
            var grid = new DataGridView
            {
                Location = location,
                Size = size,
                ReadOnly = true
            };
            GridStyle.Apply(grid, stretchWidth: false);
            return grid;
        }

        private (DateTime? from, DateTime? to) SelectedRange()
        {
            if (_periodCombo.SelectedItem as string == "This Month")
            {
                var now = DateTime.UtcNow;
                var from = new DateTime(now.Year, now.Month, 1);
                return (from, from.AddMonths(1));
            }
            return (null, null); // All Time
        }

        private void LoadData()
        {
            try
            {
                var (from, to) = SelectedRange();
                var donationTotals = _donationRepo.GetTotalsByCategory(from, to);
                var distributionTotals = _distributionRepo.GetTotalsByCategory(from, to);

                _donationTotals = donationTotals.OrderBy(kv => kv.Key).ToList();
                _distributionTotals = distributionTotals.OrderBy(kv => kv.Key).ToList();

                _donationsGrid.Rows.Clear();
                foreach (var kv in _donationTotals)
                    _donationsGrid.Rows.Add(kv.Key, kv.Value);
                if (_donationTotals.Count == 0)
                    _donationsGrid.Rows.Add("No donations in this period", "");

                _distributionsGrid.Rows.Clear();
                foreach (var kv in _distributionTotals)
                    _distributionsGrid.Rows.Add(kv.Key, kv.Value);
                if (_distributionTotals.Count == 0)
                    _distributionsGrid.Rows.Add("No distributions in this period", "");
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportToCsv()
        {
            if (_donationTotals.Count == 0 && _distributionTotals.Count == 0)
            {
                MessageBox.Show(this, "Nothing to export for this period.", "No data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"GiveTrack_Report_{DateTime.Now:yyyyMMdd}.csv"
            })
            {
                if (saveDialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"GiveTrack Report,{_periodCombo.SelectedItem},Generated {DateTime.Now:yyyy-MM-dd HH:mm}");
                    sb.AppendLine();
                    sb.AppendLine("Donations Received by Category");
                    sb.AppendLine("Category,Total Donated");
                    foreach (var kv in _donationTotals)
                        sb.AppendLine($"{CsvEscape(kv.Key)},{kv.Value}");
                    sb.AppendLine();
                    sb.AppendLine("Distributions Made by Category");
                    sb.AppendLine("Category,Total Distributed");
                    foreach (var kv in _distributionTotals)
                        sb.AppendLine($"{CsvEscape(kv.Key)},{kv.Value}");

                    File.WriteAllText(saveDialog.FileName, sb.ToString());
                    MessageBox.Show(this, "Report exported.", "Export complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    MessageBox.Show(this, "Couldn't write the file — check the location and try again.",
                        "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static string CsvEscape(string value) =>
            value.Contains(",") ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }
}
