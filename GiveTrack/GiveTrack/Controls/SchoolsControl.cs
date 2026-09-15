using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GiveTrack.Data;
using GiveTrack.Dialogs;
using GiveTrack.Models;

namespace GiveTrack.Controls
{
    public class SchoolsControl : UserControl
    {
        private readonly SchoolRepository _schoolRepo = new SchoolRepository();
        private DataGridView _schoolGrid;
        private List<School> _schools = new List<School>();

        public SchoolsControl()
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
                Text = "Schools",
                Font = Theme.Heading,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            var subheading = new Label
            {
                Text = "Admin only — manage which schools receive uniform distributions",
                Font = Theme.Body,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            Controls.Add(subheading);

            var addButton = new Button
            {
                Text = "+ Add School",
                Location = new Point(30, 95),
                Size = new Size(140, 32),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += (s, e) => AddSchool();
            Controls.Add(addButton);

            _schoolGrid = new DataGridView
            {
                Location = new Point(30, 140),
                Size = new Size(920, 400)
            };
            GridStyle.Apply(_schoolGrid);
            _schoolGrid.Columns.Add("Name", "School Name");
            _schoolGrid.Columns.Add("Address", "Address");
            _schoolGrid.Columns.Add("ContactInfo", "Contact Info");
            _schoolGrid.Columns.Add("DistCount", "Distributions Made");
            _schoolGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Edit", Text = "Edit", UseColumnTextForButtonValue = true, HeaderText = "" });
            _schoolGrid.Columns.Add(new DataGridViewButtonColumn
            { Name = "Delete", Text = "Delete", UseColumnTextForButtonValue = true, HeaderText = "" });
            _schoolGrid.CellClick += SchoolGrid_CellClick;
            Controls.Add(_schoolGrid);
        }

        private void LoadData()
        {
            try
            {
                _schools = _schoolRepo.GetAll();
                var counts = _schoolRepo.GetDistributionCounts();

                _schoolGrid.Rows.Clear();
                foreach (var school in _schools)
                {
                    int count = counts.TryGetValue(school.SchoolId, out var c) ? c : 0;
                    int rowIndex = _schoolGrid.Rows.Add(school.Name, school.Address, school.ContactInfo, count, "Edit", "Delete");
                    _schoolGrid.Rows[rowIndex].Tag = school;
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Can't reach the database. Is LocalDB set up? See Database\\Schema.sql.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddSchool()
        {
            using (var dialog = new SchoolDialog("Add School"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    _schoolRepo.Add(dialog.SchoolName, dialog.Address, dialog.ContactInfo);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't add the school. It may already exist.",
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SchoolGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _schoolGrid.Rows[e.RowIndex];
            var school = (School)row.Tag;
            var columnName = _schoolGrid.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
                using (var dialog = new SchoolDialog("Edit School", school))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        _schoolRepo.Update(school.SchoolId, dialog.SchoolName, dialog.Address, dialog.ContactInfo);
                        LoadData();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(this, "Couldn't update the school.", "Database error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else if (columnName == "Delete")
            {
                var confirm = MessageBox.Show(this, $"Delete \"{school.Name}\"? This can't be undone.",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    _schoolRepo.Delete(school.SchoolId);
                    LoadData();
                }
                catch (SqlException)
                {
                    MessageBox.Show(this, "Couldn't delete this school — it still has distribution " +
                        "history attached to it.", "School in use",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
