using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Controls;

namespace GiveTrack
{
    public partial class MainForm : Form
    {
        private readonly string _username;
        private readonly string _role;
        private Panel _sidebar;
        private Panel _contentPanel;
        private readonly List<Button> _navButtons = new List<Button>();

        public MainForm(string username, string role)
        {
            _username = username;
            _role = role;

            Text = "GiveTrack";
            Size = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            MinimumSize = new Size(1000, 600);

            BuildLayout();
            ShowScreen("Dashboard");
        }

        private void BuildLayout()
        {
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Theme.Sidebar
            };
            Controls.Add(_sidebar);

            var logo = new Label
            {
                Text = "GiveTrack",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 24)
            };
            _sidebar.Controls.Add(logo);

            var userLabel = new Label
            {
                Text = $"{_username} · {_role}",
                Font = Theme.Small,
                ForeColor = ColorTranslator.FromHtml("#AAB6BF"),
                AutoSize = true,
                Location = new Point(24, 56)
            };
            _sidebar.Controls.Add(userLabel);

            int y = 100;
            AddNavButton("Dashboard", y); y += 46;
            AddNavButton("Log Donation", y); y += 46;
            AddNavButton("Log Distribution", y); y += 46;
            AddNavButton("Inventory", y); y += 46;

            if (_role == "Admin")
            {
                AddNavButton("Categories & Items", y); y += 46;
                AddNavButton("Schools", y); y += 46;
                AddNavButton("Users", y); y += 46;
            }

            AddNavButton("Reports", y); y += 46;

            var logoutButton = new Button
            {
                Text = "Log Out",
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Sidebar,
                ForeColor = ColorTranslator.FromHtml("#AAB6BF"),
                Font = Theme.Body,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, 640),
                Size = new Size(220, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.Click += (s, e) =>
            {
                Session.CurrentUser = null;
                var login = new LoginForm();
                login.Show();
                Close();
            };
            _sidebar.Controls.Add(logoutButton);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background
            };
            Controls.Add(_contentPanel);
            _contentPanel.BringToFront();
        }

        private void AddNavButton(string label, int y)
        {
            var button = new Button
            {
                Text = "   " + label,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Sidebar,
                ForeColor = Color.White,
                Font = Theme.Body,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, y),
                Size = new Size(220, 40),
                Tag = label
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            button.Click += (s, e) => ShowScreen(label);
            _sidebar.Controls.Add(button);
            _navButtons.Add(button);
        }

        private void ShowScreen(string screenName)
        {
            foreach (var b in _navButtons)
                b.BackColor = (string)b.Tag == screenName ? Theme.SidebarActive : Theme.Sidebar;

            _contentPanel.Controls.Clear();

            UserControl screen;
            switch (screenName)
            {
                case "Log Donation":
                    screen = new LogDonationControl();
                    break;
                case "Log Distribution":
                    screen = new LogDistributionControl();
                    break;
                case "Inventory":
                    screen = new InventoryControl();
                    break;
                case "Categories & Items":
                    screen = new CategoriesItemsControl();
                    break;
                case "Schools":
                    screen = new SchoolsControl();
                    break;
                case "Users":
                    screen = new UserManagementControl();
                    break;
                case "Reports":
                    screen = new ReportsControl();
                    break;
                default:
                    screen = new DashboardControl();
                    break;
            }

            _contentPanel.Controls.Add(screen);
        }
    }
}
