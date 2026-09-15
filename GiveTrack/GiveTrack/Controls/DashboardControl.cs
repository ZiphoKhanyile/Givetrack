using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GiveTrack.Data;

namespace GiveTrack.Controls
{
    public class DashboardControl : UserControl
    {
        private Panel _lowStockBanner;
        private Label _lowStockBannerLabel;
        private StatCard _stockCard;
        private StatCard _donationsCard;
        private StatCard _distributionsCard;
        private StatCard _lowStockCard;

        public DashboardControl()
        {
            BackColor = Theme.Background;
            Dock = DockStyle.Fill;
            Padding = new Padding(30);
            BuildLayout();
        }

        private void BuildLayout()
        {
            var heading = new Label
            {
                Text = "Dashboard",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Overview of stock and activity",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            // Stat cards row
            var cardsPanel = new FlowLayoutPanel
            {
                Location = new Point(30, 90),
                Size = new Size(900, 130),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            _stockCard = new StatCard("TOTAL ITEMS IN STOCK", "0", Theme.Primary) { Margin = new Padding(0, 0, 16, 0) };
            _donationsCard = new StatCard("DONATIONS THIS MONTH", "0", Theme.Accent) { Margin = new Padding(0, 0, 16, 0) };
            _distributionsCard = new StatCard("DISTRIBUTIONS THIS MONTH", "0", Theme.PrimaryDark) { Margin = new Padding(0, 0, 16, 0) };
            _lowStockCard = new StatCard("LOW STOCK ITEMS", "0", Theme.Warning);
            cardsPanel.Controls.Add(_stockCard);
            cardsPanel.Controls.Add(_donationsCard);
            cardsPanel.Controls.Add(_distributionsCard);
            cardsPanel.Controls.Add(_lowStockCard);
            Controls.Add(cardsPanel);

            // A single notifier banner instead of a full alert table — the count is already
            // on the stat card above; this just names what's low so it's actionable at a glance.
            _lowStockBanner = new Panel
            {
                Location = new Point(30, 245),
                Size = new Size(900, 56),
                BackColor = Theme.LowStockRow,
                Visible = false
            };
            _lowStockBannerLabel = new Label
            {
                Text = "",
                Font = Theme.Body,
                ForeColor = Theme.TextPrimary,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 0)
            };
            _lowStockBanner.Controls.Add(_lowStockBannerLabel);
            Controls.Add(_lowStockBanner);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var items = new ItemRepository();
                var donations = new DonationRepository();
                var distributions = new DistributionRepository();

                var allItems = items.GetAll();
                var lowStock = items.GetLowStock();

                _stockCard.ValueText = allItems.Sum(i => i.CurrentStock).ToString();
                _donationsCard.ValueText = donations.CountThisMonth().ToString();
                _distributionsCard.ValueText = distributions.CountThisMonth().ToString();
                _lowStockCard.ValueText = lowStock.Count.ToString();

                if (lowStock.Count == 0)
                {
                    _lowStockBanner.Visible = false;
                }
                else
                {
                    _lowStockBanner.Visible = true;
                    var names = lowStock.Take(5).Select(i => $"{i.Name} ({i.CurrentStock} {i.Unit})");
                    string suffix = lowStock.Count > 5 ? $", and {lowStock.Count - 5} more" : "";
                    _lowStockBannerLabel.Text = $"⚠ Low on stock: {string.Join(", ", names)}{suffix}. See Inventory for details.";
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
