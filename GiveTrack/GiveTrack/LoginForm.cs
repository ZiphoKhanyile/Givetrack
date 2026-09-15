using System;
using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Data;

namespace GiveTrack
{
    public partial class LoginForm : Form
    {
        private Panel _rightPanel;
        private Panel _card;
        private TextBox _usernameBox;
        private TextBox _passwordBox;
        private Button _showPasswordButton;
        private Label _errorLabel;

        public LoginForm()
        {
            Text = "GiveTrack — Login";
            Size = new Size(1200, 720);
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            BuildLayout();
        }

        private void BuildLayout()
        {
            // --- Left brand panel — mirrors the sidebar colour used throughout the app ---
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 460,
                BackColor = Theme.Sidebar
            };
            Controls.Add(leftPanel);

            var logo = new Label
            {
                Text = "GiveTrack",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 80)
            };
            leftPanel.Controls.Add(logo);

            var accentBar = new Panel
            {
                Location = new Point(52, 140),
                Size = new Size(60, 5),
                BackColor = Theme.Accent
            };
            leftPanel.Controls.Add(accentBar);

            var tagline = new Label
            {
                Text = "Uniform Donation & Inventory Tracker",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                MaximumSize = new Size(340, 0),
                Location = new Point(50, 170)
            };
            leftPanel.Controls.Add(tagline);

            var description = new Label
            {
                Text = "Log donations, track stock, and get uniforms out to the schools that need them.",
                Font = Theme.Body,
                ForeColor = ColorTranslator.FromHtml("#AAB6BF"),
                AutoSize = true,
                MaximumSize = new Size(340, 0),
                Location = new Point(50, 210)
            };
            leftPanel.Controls.Add(description);

            // --- Right panel — centred login card, re-centred whenever the window resizes ---
            _rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background
            };
            Controls.Add(_rightPanel);
            _rightPanel.Resize += (s, e) => CenterCard();

            _card = new Panel
            {
                Size = new Size(360, 380),
                BackColor = Theme.CardBackground
            };
            _card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, _card.Width - 1, _card.Height - 1);
            };
            _rightPanel.Controls.Add(_card);

            var heading = new Label
            {
                Text = "Welcome back",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 30)
            };
            _card.Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Log in to your GiveTrack account",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 62)
            };
            _card.Controls.Add(subheading);

            int y = 115;
            _card.Controls.Add(new Label { Text = "Username", Font = Theme.Small, ForeColor = Theme.TextSecondary, Location = new Point(30, y), AutoSize = true });
            y += 24;
            _usernameBox = new TextBox { Location = new Point(30, y), Size = new Size(300, 30), Font = Theme.Body };
            _card.Controls.Add(_usernameBox);
            y += 50;

            _card.Controls.Add(new Label { Text = "Password", Font = Theme.Small, ForeColor = Theme.TextSecondary, Location = new Point(30, y), AutoSize = true });
            y += 24;
            _passwordBox = new TextBox
            {
                Location = new Point(30, y),
                Size = new Size(230, 30),
                Font = Theme.Body,
                UseSystemPasswordChar = true
            };
            _card.Controls.Add(_passwordBox);

            _showPasswordButton = new Button
            {
                Text = "Show",
                Location = new Point(268, y - 1),
                Size = new Size(62, 30),
                BackColor = Theme.Background,
                ForeColor = Theme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Small
            };
            _showPasswordButton.FlatAppearance.BorderColor = Theme.Border;
            _showPasswordButton.Click += (s, e) =>
            {
                _passwordBox.UseSystemPasswordChar = !_passwordBox.UseSystemPasswordChar;
                _showPasswordButton.Text = _passwordBox.UseSystemPasswordChar ? "Show" : "Hide";
            };
            _card.Controls.Add(_showPasswordButton);
            y += 50;

            _errorLabel = new Label
            {
                Text = "",
                Font = Theme.Small,
                ForeColor = Theme.Danger,
                AutoSize = true,
                MaximumSize = new Size(300, 0),
                Location = new Point(30, y)
            };
            _card.Controls.Add(_errorLabel);
            y += 24;

            var loginButton = new Button
            {
                Text = "Log In",
                Location = new Point(30, y),
                Size = new Size(300, 42),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;
            _card.Controls.Add(loginButton);

            AcceptButton = loginButton;

            CenterCard();
        }

        private void CenterCard()
        {
            _card.Location = new Point(
                Math.Max(0, (_rightPanel.Width - _card.Width) / 2),
                Math.Max(0, (_rightPanel.Height - _card.Height) / 2));
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            _errorLabel.Text = "";

            if (string.IsNullOrWhiteSpace(_usernameBox.Text) || string.IsNullOrWhiteSpace(_passwordBox.Text))
            {
                _errorLabel.Text = "Enter a username and password.";
                return;
            }

            Models.User user;
            try
            {
                user = new UserRepository().Authenticate(_usernameBox.Text.Trim(), _passwordBox.Text);
            }
            catch (System.Configuration.ConfigurationErrorsException)
            {
                _errorLabel.Text = "Database connection isn't configured. Check App.config.";
                return;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                _errorLabel.Text = "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.";
                return;
            }

            if (user == null)
            {
                // Deliberately the same message whether the username doesn't exist or the
                // password is wrong — telling them apart would let an attacker enumerate usernames.
                _errorLabel.Text = "Invalid username or password.";
                return;
            }

            var main = new MainForm(user.Username, user.Role);
            Session.CurrentUser = user;
            main.Show();
            Hide();
            main.FormClosed += (s, args) => Close();
        }
    }
}
