using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Printable-looking receipt (FR-16). Sample text only; printing is not implemented.</summary>
    public partial class frmReceipt : Form
    {
        public frmReceipt() : this("INV-0001", "Patient Name", "01/01/2026", "\u20B10.00", "\u20B10.00", "\u20B10.00", "Paid")
        {
        }

        public frmReceipt(string invoice, string patient, string date, string total, string paid, string balance, string status)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            lblRcptFooter.Text = "Thank you. Please keep this receipt for your records.";
            lblRcptTitle.Font = AppTheme.BodyBold;
            lblRcptTitle.ForeColor = AppTheme.TextSecondary;
            lblRcptNo.Text = "Receipt No: RCT-" + invoice.Replace("INV-", "");
            lblRcptDate.Text = "Date: " + date;
            lblRcptPatient.Text = "Patient: " + patient;

            GridHelper.Fill(dgvItems, DemoData.Charges(invoice));
            dgvItems.ClearSelection();

            lblRTotalVal.Text = total;
            lblRPaidVal.Text = paid;
            lblRBalanceVal.Text = balance;
            lblRStatusVal.Text = status;
            lblRStatusVal.ForeColor = ThemeHelper.StatusColor(status);
            lblRStatusVal.Font = AppTheme.BodyBold;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing is not implemented in the UI prototype.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
