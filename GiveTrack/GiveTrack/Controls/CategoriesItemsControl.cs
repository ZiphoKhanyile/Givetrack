using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Dialogs;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class CategoriesItemsControl : UserControl
    {
        private readonly CategoryRepository _categoryRepo = new CategoryRepository();
        private readonly ItemRepository _itemRepo = new ItemRepository();

        private DataGridView _categoryGrid;
        private DataGridView _itemGrid;
        private List<Category> _categories = new List<Category>();
        private List<Item> _items = new List<Item>();

        public CategoriesItemsControl()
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
                Text = "Categories & Items",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Admin only — manage what can be donated and tracked",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var tabs = new TabControl
            {
                Location = new Point(30, 95),
                Size = new Size(980, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Font = Theme.Body
            };
            Controls.Add(tabs);

            var categoriesTab = new TabPage("Categories") { BackColor = Theme.CardBackground };
            var itemsTab = new TabPage("Items") { BackColor = Theme.CardBackground };
            tabs.TabPages.Add(categoriesTab);
            tabs.TabPages.Add(itemsTab);

            // --- Categories tab ---
            var addCategoryButton = new Button
            {
                Text = "+ Add Category",
                Location = new Point(20, 16),
                Size = new Size(150, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            addCategoryButton.FlatAppearance.BorderSize = 0;
            addCategoryButton.Click += (s, e) => AddCategory();
            categoriesTab.Controls.Add(addCategoryButton);

            _categoryGrid = BuildGrid();
            _categoryGrid.Location = new Point(20, 60);
            _categoryGrid.Size = new Size(920, 360);
            _categoryGrid.Columns.Add("Name", "Category Name");
            _categoryGrid.Columns.Add("ItemCount", "Items in Category");
            _categoryGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Rename", Text = "Rename", UseColumnTextForButtonValue = true, HeaderText = "" });
            _categoryGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Delete", Text = "Delete", UseColumnTextForButtonValue = true, HeaderText = "" });
            _categoryGrid.CellClick += CategoryGrid_CellClick;
            categoriesTab.Controls.Add(_categoryGrid);

            // --- Items tab ---
            var addItemButton = new Button
            {
                Text = "+ Add Item",
                Location = new Point(20, 16),
                Size = new Size(130, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            addItemButton.FlatAppearance.BorderSize = 0;
            addItemButton.Click += (s, e) => AddItem();
            itemsTab.Controls.Add(addItemButton);

            _itemGrid = BuildGrid();
            _itemGrid.Location = new Point(20, 60);
            _itemGrid.Size = new Size(920, 360);
            _itemGrid.Columns.Add("Name", "Item Name");
            _itemGrid.Columns.Add("Category", "Category");
            _itemGrid.Columns.Add("Threshold", "Low Stock Threshold");
            _itemGrid.Columns.Add("Unit", "Unit");
            _itemGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Edit", Text = "Edit", UseColumnTextForButtonValue = true, HeaderText = "" });
            _itemGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Delete", Text = "Delete", UseColumnTextForButtonValue = true, HeaderText = "" });
            _itemGrid.CellClick += ItemGrid_CellClick;
            itemsTab.Controls.Add(_itemGrid);
        }

        private DataGridView BuildGrid()
        {
            var grid = new DataGridView();
            GridStyle.Apply(grid);
            return grid;
        }

        private void LoadData()
        {
            try
            {
                _categories = _categoryRepo.GetAll();
                _items = _itemRepo.GetAll();
                var counts = _categoryRepo.GetItemCounts();

                _categoryGrid.Rows.Clear();
                foreach (var category in _categories)
                {
                    int count = counts.TryGetValue(category.CategoryId, out var c) ? c : 0;
                    int rowIndex = _categoryGrid.Rows.Add(category.Name, count, "Rename", "Delete");
                    _categoryGrid.Rows[rowIndex].Tag = category;
                }

                _itemGrid.Rows.Clear();
                foreach (var item in _items)
                {
                    int rowIndex = _itemGrid.Rows.Add(item.Name, item.CategoryName, item.LowStockThreshold, item.Unit, "Edit", "Delete");
                    _itemGrid.Rows[rowIndex].Tag = item;
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddCategory()
        {
            using (var dialog = new CategoryDialog("Add Category"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    _categoryRepo.Add(dialog.CategoryName);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't add the category. It may already exist.",
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void CategoryGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _categoryGrid.Rows[e.RowIndex];
            var category = (Category)row.Tag;
            var columnName = _categoryGrid.Columns[e.ColumnIndex].Name;

            if (columnName == "Rename")
            {
                using (var dialog = new CategoryDialog("Rename Category", category.Name))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        _categoryRepo.Rename(category.CategoryId, dialog.CategoryName);
                        LoadData();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(this, "Couldn't rename the category.", "Database error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else if (columnName == "Delete")
            {
                var confirm = MessageBox.Show(this, $"Delete category \"{category.Name}\"? This can't be undone.",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    _categoryRepo.Delete(category.CategoryId);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't delete this category — it still has items assigned to it. " +
                        "Move or delete those items first.", "Category in use",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void AddItem()
        {
            if (_categories.Count == 0)
            {
                MessageBox.Show(this, "Add a category first before adding items.", "No categories yet",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't add the item.", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ItemGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _itemGrid.Rows[e.RowIndex];
            var item = (Item)row.Tag;
            var columnName = _itemGrid.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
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
                    catch (SqlException)
                    {
                        MessageBox.Show(this, "Couldn't update the item.", "Database error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else if (columnName == "Delete")
            {
                var confirm = MessageBox.Show(this, $"Delete \"{item.Name}\"? This can't be undone.",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    _itemRepo.Delete(item.ItemId);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't delete this item — it has donation or distribution " +
                        "history attached to it.", "Item in use",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
