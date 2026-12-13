using System;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Billing (Receptionist): record charges and payment, balance status, and print a statement or receipt.
    /// Display only: totals are sample values and are not calculated here.
    /// </summary>
    public partial class ucBilling : BasePage
    {
        public ucBilling()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Billing";
            PageBreadcrumb = "Home  /  Billing";

            GridHelper.Fill(dgvInvoices, DemoData.Invoices());
            ThemeHelper.EnableStatusColors(dgvInvoices, "colStatus");
            colPaid.Visible = false;   // the Paid amount is shown in the invoice details
            colDate.Visible = false;   // the date is shown under the invoice number
            cmbMethod.SelectedIndex = 0;
            dtpPayDate.Value = DateTime.Today;
            ShowTab(0);

            dgvInvoices.SelectionChanged += delegate { ShowInvoice(GridHelper.Selected(dgvInvoices)); };
            Load += delegate
            {
                if (dgvInvoices.Rows.Count > 0) dgvInvoices.Rows[0].Selected = true;
                ShowInvoice(dgvInvoices.Rows.Count > 0 ? dgvInvoices.Rows[0] : null);
            };
        }

        private void ShowTab(int index)
        {
            pnlCharges.Visible = index == 0;
            pnlPayments.Visible = index == 1;
            btnTabCharges.Kind = index == 0 ? ButtonKind.Primary : ButtonKind.Secondary;
            btnTabPayments.Kind = index == 1 ? ButtonKind.Primary : ButtonKind.Secondary;
        }

        private void btnTabCharges_Click(object sender, EventArgs e) { ShowTab(0); }
        private void btnTabPayments_Click(object sender, EventArgs e) { ShowTab(1); }

        private void ShowInvoice(DataGridViewRow row)
        {
            if (row == null) return;

            string invoice = GridHelper.Cell(row, 0);
            lblInvTitle.Text = invoice;
            lblInvMeta.Text = GridHelper.Cell(row, 1) + "  |  " + GridHelper.Cell(row, 2);
            lblTotalVal.Text = GridHelper.Cell(row, 3);
            lblPaidVal.Text = GridHelper.Cell(row, 4);
            lblBalanceVal.Text = GridHelper.Cell(row, 5);
            lblStatusVal.Text = GridHelper.Cell(row, 6);
            lblStatusVal.ForeColor = ThemeHelper.StatusColor(GridHelper.Cell(row, 6));
            lblStatusVal.Font = AppTheme.BodyBold;
            lblBalanceVal.Font = AppTheme.BodyBold;

            GridHelper.Fill(dgvCharges, DemoData.Charges(invoice));
            GridHelper.Fill(dgvPayments, DemoData.Payments(invoice));
            lblFeeHint.Text = "Default fee for the appointment type: \u20B1800.00";
        }

        private void btnAddCharge_Click(object sender, EventArgs e)
        {
            if (txtChargeDesc.Text.Trim() == "" || txtChargeAmount.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a description and an amount.", "Add Charge", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvCharges.Rows.Add(txtChargeDesc.Text.Trim(), txtChargeAmount.Text.Trim());
            txtChargeDesc.Clear();
            txtChargeAmount.Clear();
            MessageBox.Show("UI prototype: the charge was added to the list. Totals are not recalculated until billing is built.",
                "Add Charge", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (txtPayAmount.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the payment amount.", "Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the payment was not recorded because no database is connected yet.", "Record Payment",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvInvoices);
            if (row == null)
            {
                MessageBox.Show("Please select an invoice first.", "Print Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmReceipt(GridHelper.Cell(row, 0), GridHelper.Cell(row, 1), GridHelper.Cell(row, 2),
                       GridHelper.Cell(row, 3), GridHelper.Cell(row, 4), GridHelper.Cell(row, 5), GridHelper.Cell(row, 6)))
                form.ShowDialog(FindForm());
        }
    }
}
