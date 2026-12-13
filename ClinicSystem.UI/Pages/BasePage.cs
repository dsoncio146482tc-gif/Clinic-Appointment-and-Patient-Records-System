using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Base class for every screen shown inside the main window's content area.
    /// Later phases (Patients, Appointments, ...) will inherit from this.
    /// </summary>
    public class BasePage : UserControl
    {
        /// <summary>Shown in the top bar.</summary>
        public string PageTitle { get; set; }

        /// <summary>Shown under the title, e.g. "Home / Patients".</summary>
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
        /// Called by the top-bar search: puts the text in this page's own search box (txtSearch)
        /// so the table is filtered to the chosen result. Pages without a txtSearch ignore it.
        /// </summary>
        public void ApplySearch(string text)
        {
            Control[] found = Controls.Find("txtSearch", true);
            if (found.Length > 0) found[0].Text = text ?? "";
        }

        /// <summary>Start every page with no highlighted table row.</summary>
        protected override void OnLoad(EventArgs e)
        {
            BackColor = AppTheme.Background;
            Font = AppTheme.Body;
            ClearGridSelections(this);
            base.OnLoad(e);
        }

        private static void ClearGridSelections(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                DataGridView grid = c as DataGridView;
                if (grid != null)
                {
                    grid.CurrentCell = null;
                    grid.ClearSelection();
                }
                else if (c.HasChildren)
                {
                    ClearGridSelections(c);
                }
            }
        }
    }
}
