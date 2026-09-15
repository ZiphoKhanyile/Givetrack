using System.Drawing;
using System.Windows.Forms;

namespace GiveTrack.Controls
{
    /// <summary>
    /// Small stat card used on the Dashboard (e.g. "Total Items in Stock: 240").
    /// </summary>
    public class StatCard : Panel
    {
        private readonly Label _valueLabel;
        private readonly Label _titleLabel;

        public string TitleText { set => _titleLabel.Text = value; }
        public string ValueText { set => _valueLabel.Text = value; }

        public StatCard(string title, string value, Color accent)
        {
            Size = new Size(220, 110);
            BackColor = Theme.CardBackground;
            Padding = new Padding(16);

            var accentBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accent
            };

            _titleLabel = new Label
            {
                Text = title,
                Font = Theme.Small,
                ForeColor = Theme.TextSecondary,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 24,
                Padding = new Padding(14, 12, 0, 0)
            };

            _valueLabel = new Label
            {
                Text = value,
                Font = Theme.CardNumber,
                ForeColor = Theme.TextPrimary,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 0, 0, 10),
                TextAlign = ContentAlignment.BottomLeft
            };

            Controls.Add(_valueLabel);
            Controls.Add(_titleLabel);
            Controls.Add(accentBar);

            Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }
            };
        }
    }
}
