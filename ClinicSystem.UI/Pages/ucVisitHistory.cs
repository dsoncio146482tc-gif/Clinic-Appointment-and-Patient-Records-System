using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>View visit history (Provider): read-only list of past visits with their full record.</summary>
    public partial class ucVisitHistory : BasePage
    {
        public ucVisitHistory()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Visit History";
            PageBreadcrumb = "Home  /  Visit History";

            GridHelper.Fill(dgvHistory, DemoData.VisitHistory());
            ThemeHelper.EnableStatusColors(dgvHistory, "colStatus");

            txtSearch.TextChanged += delegate { GridHelper.Filter(dgvHistory, txtSearch.Text, null, null); };
            dgvHistory.SelectionChanged += delegate { ShowDetails(GridHelper.Selected(dgvHistory)); };
        }

        private void ShowDetails(DataGridViewRow row)
        {
            if (row == null) return;

            lblDetailMeta.Text = GridHelper.Cell(row, 1) + "  |  " + GridHelper.Cell(row, 0) + "  |  " + GridHelper.Cell(row, 2);
            txtDComplaint.Text = "Sample complaint text.";
            txtDObservations.Text = "Sample observations text.";
            txtDDiagnoses.Text = GridHelper.Cell(row, 3);
            txtDPlan.Text = "Sample treatment plan text.";
            txtDRx.Text = "Sample medicine, 500 mg, 3 times a day, 5 days";
        }
    }
}
