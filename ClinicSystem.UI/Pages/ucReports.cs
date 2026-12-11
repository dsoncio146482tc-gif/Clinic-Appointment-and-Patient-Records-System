using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// View reports (Administrator and Receptionist): daily schedule, cancellations and no-shows,
    /// visit history, billing totals. Only the Administrator also sees the patient record access log.
    /// </summary>
    public partial class ucReports : BasePage
    {
        public ucReports() : this(UserRole.Administrator)
        {
        }

        public ucReports(UserRole role)
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Reports";
            PageBreadcrumb = "Home  /  Reports";

            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(DemoData.ReportTypes(role == UserRole.Administrator));
            cmbReportType.SelectedIndex = 0;
            cmbProvider.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;
            ThemeHelper.EnableStatusColors(dgvReport, null);
            ShowReport();
        }

        private void ShowReport()
        {
            string type = cmbReportType.Text;
            string[] headers = DemoData.ReportHeaders(type);
            for (int i = 0; i < headers.Length; i++)
                dgvReport.Columns[i].HeaderText = headers[i];

            GridHelper.Fill(dgvReport, DemoData.ReportRows(type));
            lblResultTitle.Text = type + "  (" + dtpFrom.Value.ToString("MM/dd/yyyy") + " - " + dtpTo.Value.ToString("MM/dd/yyyy") + ")";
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
