using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;

namespace ClinicSystem.UI.Theme
{
    /// <summary>
    /// Reusable styling for standard WinForms controls.
    /// Call ThemeHelper.Apply(this) in a Form, or ThemeHelper.ApplyTo(this) in a UserControl,
    /// right after InitializeComponent().
    ///
    /// Label tags:  "pagetitle", "title", "cardtitle", "muted"
    /// Button tags (classic buttons only): "primary", "danger"
    /// Our own custom controls (ModernButton, ModernTextBox...) style themselves.
    /// </summary>
    public static class ThemeHelper
    {
        public static void Apply(Form form)
        {
            form.BackColor = AppTheme.Background;
            form.Font = AppTheme.Body;
            ApplyToControls(form.Controls);
        }

        public static void ApplyTo(Control root)
        {
            ApplyToControls(root.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is ModernTextBox) continue;   // styles itself, do not touch its inner TextBox

                if (c is IThemedControl) { /* styles itself */ }
                else if (c is CheckBox)
                {
                    c.Font = AppTheme.Body;
                    c.ForeColor = AppTheme.TextMain;
                }
                else if (c is Button) StyleButton((Button)c);
                else if (c is GroupBox) StyleGroupBox((GroupBox)c);
                else if (c is DataGridView) StyleGrid((DataGridView)c);
                else if (c is Label) StyleLabel((Label)c);
                else if (c is TextBox)
                {
                    StyleTextBox((TextBox)c);
                }
                else if (c is ComboBox)
                {
                    StyleComboBox((ComboBox)c);
                }
                else if (c is DateTimePicker)
                {
                    c.Font = AppTheme.Body;
                    c.ForeColor = AppTheme.TextMain;
                }
                else if (c is NumericUpDown || c is ListBox)
                {
                    c.Font = AppTheme.Body;
                    c.BackColor = AppTheme.Card;
                    c.ForeColor = AppTheme.TextMain;
                }

                if (c.HasChildren && !(c is DataGridView))
                    ApplyToControls(c.Controls);
            }
        }

        private static void StyleLabel(Label l)
        {
            string tag = l.Tag as string;
            if (tag == "pagetitle") { l.Font = AppTheme.PageTitle; l.ForeColor = AppTheme.Primary; }
            else if (tag == "title") { l.Font = AppTheme.Heading; l.ForeColor = AppTheme.Primary; }
            else if (tag == "cardtitle") { l.Font = AppTheme.CardTitle; l.ForeColor = AppTheme.Primary; }
            else if (tag == "muted") { l.Font = AppTheme.Small; l.ForeColor = AppTheme.TextSecondary; }
            else { l.Font = AppTheme.Body; l.ForeColor = AppTheme.TextMain; }
        }

        private static void StyleGroupBox(GroupBox g)
        {
            g.Font = AppTheme.BodyBold;
            g.ForeColor = AppTheme.Primary;
            g.BackColor = AppTheme.Card;
        }

        private static void StyleButton(Button b)
        {
            string tag = b.Tag as string;
            b.Font = AppTheme.BodyBold;
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;

            if (tag == "primary")
            {
                b.BackColor = AppTheme.Secondary;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = AppTheme.SecondaryDark;
            }
            else if (tag == "danger")
            {
                b.BackColor = AppTheme.Danger;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = AppTheme.DangerDark;
            }
            else
            {
                b.BackColor = AppTheme.Card;
                b.ForeColor = AppTheme.Primary;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = AppTheme.Border;
                b.FlatAppearance.MouseOverBackColor = AppTheme.InfoLight;
            }
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.Font = AppTheme.Body;
            textBox.ForeColor = AppTheme.TextMain;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = textBox.ReadOnly ? AppTheme.RowAlt : AppTheme.Card;
            textBox.Enter += StandardInput_Enter;
            textBox.Leave += StandardInput_Leave;
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.Font = AppTheme.Body;
            comboBox.BackColor = AppTheme.Card;
            comboBox.ForeColor = AppTheme.TextMain;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Enter += StandardInput_Enter;
            comboBox.Leave += StandardInput_Leave;
        }

        private static void StandardInput_Enter(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Enabled && !(control is TextBox && ((TextBox)control).ReadOnly))
                control.BackColor = AppTheme.InfoLight;
        }

        private static void StandardInput_Leave(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control is TextBox && ((TextBox)control).ReadOnly)
                control.BackColor = AppTheme.RowAlt;
            else
                control.BackColor = AppTheme.Card;
        }

        /// <summary>Modern flat table: navy header, light row lines, soft selection.</summary>
        public static void StyleGrid(DataGridView d)
        {
            d.EnableHeadersVisualStyles = false;
            d.BorderStyle = BorderStyle.None;
            d.BackgroundColor = AppTheme.Card;
            d.GridColor = AppTheme.Border;
            d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            d.RowHeadersVisible = false;
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            d.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            d.ColumnHeadersHeight = AppTheme.GridHeaderHeight;
            d.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Primary;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = AppTheme.BodyBold;
            d.ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Primary;
            d.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            d.RowTemplate.Height = AppTheme.GridRowHeight;
            d.DefaultCellStyle.Font = AppTheme.Body;
            d.DefaultCellStyle.ForeColor = AppTheme.TextMain;
            d.DefaultCellStyle.BackColor = AppTheme.Card;
            d.DefaultCellStyle.SelectionBackColor = AppTheme.InfoLight;
            d.DefaultCellStyle.SelectionForeColor = AppTheme.TextMain;
            d.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            d.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.RowAlt;
        }

        /// <summary>Text color for status words used across the clinic screens.</summary>
        public static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Requested": return AppTheme.TextSecondary;
                case "Confirmed": return AppTheme.Secondary;
                case "Checked In": return AppTheme.Accent;
                case "In Progress": return AppTheme.Warning;
                case "Completed": return AppTheme.Success;
                case "Cancelled": return AppTheme.Danger;
                case "No Show": return AppTheme.DangerDark;
                case "Active": return AppTheme.Success;
                case "Inactive": return AppTheme.TextSecondary;
                case "Paid": return AppTheme.Success;
                case "Partially Paid": return AppTheme.Warning;
                case "Unpaid": return AppTheme.Danger;
                case "Draft": return AppTheme.Warning;
                case "Complete": return AppTheme.Success;
                default: return AppTheme.TextMain;
            }
        }

        /// <summary>Colors status words in one column (or in every column when columnName is null).</summary>
        public static void EnableStatusColors(DataGridView grid, string columnName)
        {
            grid.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex < 0 || e.Value == null) return;
                if (columnName != null && grid.Columns[e.ColumnIndex].Name != columnName) return;
                Color color = StatusColor(e.Value.ToString());
                if (columnName == null && color == AppTheme.TextMain) return;   // any column: only real status words
                e.CellStyle.ForeColor = color;
                e.CellStyle.Font = AppTheme.BodyBold;
            };
        }
    }
}
