using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Dialogs;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class InventoryControl : UserControl
    {
        private readonly ItemRepository _itemRepo = new ItemRepository();
        private readonly CategoryRepository _categoryRepo = new CategoryRepository();

        private DataGridView _grid;
        private System.Collections.Generic.List<Item> _allItems = new System.Collections.Generic.List<Item>();
        private System.Collections.Generic.List<Category> _categories = new System.Collections.Generic.List<Category>();

        public InventoryControl()
        {
            BackColor = Theme.Background;
            Dock = DockStyle.Fill;
            BuildLayout();
        }

        private void BuildLayout()
        {
            var heading = new Label
            {
                Text = "Inventory",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Current stock across all items",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var searchBox = new TextBox
            {
                Location = new Point(30, 95),
                Size = new Size(280, 28),
                Font = Theme.Body
            };
            searchBox.SetPlaceholder("Search items...");
            searchBox.TextChanged += (s, e) => Filter(searchBox.Text);
            Controls.Add(searchBox);

            var addButton = new Button
            {
                Text = "+ Add Item",
                Location = new Point(880, 93),
                Size = new Size(130, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += (s, e) => AddItem();
            Controls.Add(addButton);

            var legend = new Label
            {
                Text = "🟩 Healthy stock      🟥 At or below threshold",
                Font = Theme.Small,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(320, 100)
            };
            Controls.Add(legend);

            var grid = new DataGridView
            {
                Location = new Point(30, 135),
                Size = new Size(980, 420)
            };
            _grid = grid;
            GridStyle.Apply(grid, row => row.Tag is Item it
                ? (it.CurrentStock <= it.LowStockThreshold ? Theme.LowStockRow : Theme.HealthyStockRow)
                : Theme.CardBackground);

            grid.Columns.Add("Name", "Item Name");
            grid.Columns.Add("Category", "Category");
            grid.Columns.Add("CurrentStock", "Current Stock");
            grid.Columns.Add("Threshold", "Low Stock Threshold");
            grid.Columns.Add("Unit", "Unit");

            var editCol = new DataGridViewButtonColumn
            {
                Name = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                HeaderText = ""
            };
            grid.Columns.Add(editCol);
            grid.CellClick += Grid_CellClick;

            Controls.Add(grid);
            grid.BringToFront();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allItems = _itemRepo.GetAll();
                _categories = _categoryRepo.GetAll();
                Filter("");
            }
            catch (System.Data.SqlClient.SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _allItems = new System.Collections.Generic.List<Item>();
                _categories = new System.Collections.Generic.List<Category>();
            }
        }

        private void Filter(string search)
        {
            _grid.Rows.Clear();
            var matching = string.IsNullOrWhiteSpace(search)
                ? _allItems
                : _allItems.Where(i => i.Name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            foreach (var item in matching)
            {
                int rowIndex = _grid.Rows.Add(item.Name, item.CategoryName, item.CurrentStock, item.LowStockThreshold, item.Unit, "Edit");
                _grid.Rows[rowIndex].Tag = item;
                _grid.Rows[rowIndex].DefaultCellStyle.BackColor =
                    item.CurrentStock <= item.LowStockThreshold ? Theme.LowStockRow : Theme.HealthyStockRow;
            }
        }

        private void AddItem()
        {
            if (_categories.Count == 0)
            {
                MessageBox.Show(this, "Add a category first (Categories & Items screen) before adding items.",
                    "No categories yet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new ItemDialog("Add Item", _categories))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    _itemRepo.Add(new Item
                    {
                        Name = dialog.ItemName,
                        CategoryId = dialog.CategoryId,
                        Unit = dialog.Unit,
                        LowStockThreshold = dialog.Threshold,
                        CurrentStock = dialog.InitialStock
                    });
                    LoadData();
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    MessageBox.Show(this, "Couldn't add the item.", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "Edit") return;
            var item = (Item)_grid.Rows[e.RowIndex].Tag;

            using (var dialog = new ItemDialog("Edit Item", _categories, item))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    _itemRepo.Update(new Item
                    {
                        ItemId = item.ItemId,
                        Name = dialog.ItemName,
                        CategoryId = dialog.CategoryId,
                        Unit = dialog.Unit,
                        LowStockThreshold = dialog.Threshold
                    });
                    LoadData();
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    MessageBox.Show(this, "Couldn't update the item.", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
