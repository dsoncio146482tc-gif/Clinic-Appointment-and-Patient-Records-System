using System;
using System.Windows.Forms;

namespace ClinicSystem.UI.Theme
{
    /// <summary>Small helpers shared by all screens that show a DataGridView.</summary>
    public static class GridHelper
    {
        public static void Fill(DataGridView grid, object[][] rows)
        {
            grid.Rows.Clear();
            foreach (object[] row in rows)
                grid.Rows.Add(row);
            grid.CurrentCell = null;
            grid.ClearSelection();
        }

        /// <summary>Currently selected row, or null.</summary>
        public static DataGridViewRow Selected(DataGridView grid)
        {
            return grid.SelectedRows.Count > 0 ? grid.SelectedRows[0] : null;
        }

        public static string Cell(DataGridViewRow row, int index)
        {
            return Convert.ToString(row.Cells[index].Value);
        }

        /// <summary>
        /// Shows only the rows that contain the search text and match the status filter.
        /// Returns the number of visible rows. (Display filtering of sample rows only.)
        /// </summary>
        public static int Filter(DataGridView grid, string text, string statusColumn, string statusValue)
        {
            text = (text ?? "").Trim().ToLower();
            grid.CurrentCell = null;
            int visible = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                bool ok = true;
                if (text.Length > 0)
                {
                    ok = false;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (Convert.ToString(cell.Value).ToLower().Contains(text)) { ok = true; break; }
                    }
                }
                if (ok && statusColumn != null && !string.IsNullOrEmpty(statusValue) && !statusValue.StartsWith("All"))
                    ok = Convert.ToString(row.Cells[statusColumn].Value) == statusValue;

                row.Visible = ok;
                if (ok) visible++;
            }
            return visible;
        }
    }
}
