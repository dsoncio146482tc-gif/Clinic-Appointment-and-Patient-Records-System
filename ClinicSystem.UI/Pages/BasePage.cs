
using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Base class for every screen displayed inside frmMain.
    /// </summary>
    public class BasePage : UserControl
    {
        public string PageTitle { get; set; }

        public string PageBreadcrumb { get; set; }

        public BasePage()
        {
            AutoScaleMode = AutoScaleMode.None;
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            AutoScroll = true;
            DoubleBuffered = true;

            PageTitle = "";
            PageBreadcrumb = "";
        }

        /// <summary>
        /// Applies global search text to the page's txtSearch control,
        /// if that control exists.
        /// </summary>
        public void ApplySearch(string text)
        {
            Control[] found = Controls.Find("txtSearch", true);

            if (found.Length == 0)
                return;

            Control searchBox = found[0];

            if (searchBox == null ||
                searchBox.IsDisposed ||
                !searchBox.Enabled ||
                !searchBox.Visible)
            {
                return;
            }

            searchBox.Text = text ?? "";

            if (searchBox.CanFocus)
                searchBox.Focus();
        }

        /// <summary>
        /// Initializes the page appearance and clears grid selections.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            BackColor = AppTheme.Background;
            Font = AppTheme.Body;

            ClearGridSelections(this);

            base.OnLoad(e);
        }

        private static void ClearGridSelections(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                DataGridView grid = control as DataGridView;

                if (grid != null)
                {
                    grid.CurrentCell = null;
                    grid.ClearSelection();
                }
                else if (control.HasChildren)
                {
                    ClearGridSelections(control);
                }
            }
        }
    }
}
