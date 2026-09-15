using System.Drawing;

namespace GiveTrack
{
    /// <summary>
    /// Shared colour palette and fonts so every screen looks consistent.
    /// Muted blue/grey/green palette — no bright or loud colours.
    /// </summary>
    internal static class Theme
    {
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#2E3A46");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#3C4B59");
        public static readonly Color SidebarActive = ColorTranslator.FromHtml("#4A5A6A");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F6F8");
        public static readonly Color CardBackground = Color.White;
        public static readonly Color Primary = ColorTranslator.FromHtml("#4C7A8C");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#3A6273");
        public static readonly Color Accent = ColorTranslator.FromHtml("#7FA88E");
        public static readonly Color Warning = ColorTranslator.FromHtml("#C98A4B");
        public static readonly Color Danger = ColorTranslator.FromHtml("#B5615C");
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#2A2F33");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#6B7680");
        public static readonly Color Border = ColorTranslator.FromHtml("#DDE3E7");
        public static readonly Color LowStockRow = ColorTranslator.FromHtml("#F6E6E5");
        public static readonly Color HealthyStockRow = ColorTranslator.FromHtml("#E7F1E9");

        public static readonly Font Heading = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubHeading = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font Body = new Font("Segoe UI", 9.5F);
        public static readonly Font Small = new Font("Segoe UI", 8.5F);
        public static readonly Font CardNumber = new Font("Segoe UI", 22F, FontStyle.Bold);
    }
}
