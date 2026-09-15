using System;
using System.Drawing;
using System.Windows.Forms;

namespace GiveTrack.Controls
{
    /// <summary>
    /// Common look-and-feel for every DataGridView in the app, applied in one place so
    /// all grids behave the same way:
    ///  - columns always stretch to fill the grid's width (and resizing is turned off,
    ///    so there's nothing to drag — it just fits)
    ///  - the harsh blue selection highlight is replaced with a light hover tint that
    ///    keeps text readable, and the highlight follows the mouse instead of "sticking"
    ///    to a clicked row
    ///  - the grid anchors to all four sides so it keeps fitting its panel as the window resizes
    /// </summary>
    internal static class GridStyle
    {
        public static readonly Color HoverRow = ColorTranslator.FromHtml("#EAF0F3");

        /// <param name="grid">The grid to style. Add columns before or after calling this.</param>
        /// <param name="rowBaseColor">
        /// Optional — for grids that colour specific rows (e.g. low-stock highlighting),
        /// return that row's resting colour here so hovering off a highlighted row restores
        /// the right colour instead of plain white. Defaults to the card background.
        /// </param>
        /// <param name="stretchWidth">
        /// True (default) for a grid that's the only thing in its row — it anchors left+right
        /// so it keeps filling the available width as the window resizes. Pass false for grids
        /// placed side-by-side with something else, where stretching both would make them overlap;
        /// those just anchor to top+left and keep their given width.
        /// </param>
        public static void Apply(DataGridView grid, Func<DataGridViewRow, Color> rowBaseColor = null, bool stretchWidth = true)
        {
            grid.BackgroundColor = Theme.CardBackground;
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowTemplate.Height = 34;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Theme.Border;
            grid.Anchor = stretchWidth
                ? AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
                : AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Small;
            grid.DefaultCellStyle.Font = Theme.Body;

            // Selection colour matches the hover tint — clicking a row doesn't make it
            // any harder to read than hovering does.
            grid.DefaultCellStyle.SelectionBackColor = HoverRow;
            grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary;

            Color BaseColor(DataGridViewRow row) => rowBaseColor?.Invoke(row) ?? Theme.CardBackground;

            int hoveredRow = -1;
            grid.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex == hoveredRow) return;
                if (hoveredRow >= 0 && hoveredRow < grid.Rows.Count)
                    grid.Rows[hoveredRow].DefaultCellStyle.BackColor = BaseColor(grid.Rows[hoveredRow]);
                hoveredRow = e.RowIndex;
                grid.Rows[hoveredRow].DefaultCellStyle.BackColor = HoverRow;
            };
            grid.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex != hoveredRow) return;
                grid.Rows[hoveredRow].DefaultCellStyle.BackColor = BaseColor(grid.Rows[hoveredRow]);
                hoveredRow = -1;
            };
            grid.MouseLeave += (s, e) =>
            {
                if (hoveredRow < 0 || hoveredRow >= grid.Rows.Count) return;
                grid.Rows[hoveredRow].DefaultCellStyle.BackColor = BaseColor(grid.Rows[hoveredRow]);
                hoveredRow = -1;
            };
        }
    }
}
