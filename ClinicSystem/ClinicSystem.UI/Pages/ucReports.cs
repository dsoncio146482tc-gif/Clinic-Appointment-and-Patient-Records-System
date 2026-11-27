using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Reports (Administrator): choose a report, provider and date range. Sample rows only.</summary>
    public partial class ucReports : BasePage
    {
        public ucReports()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Reports";
            PageBreadcrumb = "Home  /  Reports";

            cmbReportType.SelectedIndex = 0;
            cmbProvider.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;
            ThemeHelper.EnableStatusColors(dgvReport, "colStatus");
            ShowReport();
        }

        private void ShowReport()
        {
            string type = cmbReportType.Text;
            string[] headers = DemoData.ReportHeaders(type);
            for (int i = 0; i < headers.Length; i++)
                dgvReport.Columns[i].HeaderText = headers[i];

            GridHelper.Fill(dgvReport, DemoData.ReportRows(type));
            lblResultTitle.Text = cmbReportType.Text + "  (" + dtpFrom.Value.ToString("MM/dd/yyyy") + " - " + dtpTo.Value.ToString("MM/dd/yyyy") + ")";
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The start date must not be after the end date.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ShowReport();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing and export are optional features and are not part of the UI prototype.", "Print",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
