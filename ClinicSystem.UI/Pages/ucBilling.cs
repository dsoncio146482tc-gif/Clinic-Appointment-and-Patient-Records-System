
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Forms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace ClinicSystem.UI.Pages
{
    public partial class ucBilling : BasePage
    {
        private int selectedInvoiceId = 0;

        public ucBilling()
        {
            InitializeComponent();

            PageTitle = "Billing";
            PageBreadcrumb = "Home  /  Billing";

            ConfigureGrids();
            LoadInvoices();

            dgvInvoices.SelectionChanged -= dgvInvoices_SelectionChanged;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;

            btnAddCharge.Click -= btnAddCharge_Click;
            btnAddCharge.Click += btnAddCharge_Click;

            btnRecordPayment.Click -= btnRecordPayment_Click;
            btnRecordPayment.Click += btnRecordPayment_Click;

            btnPrintReceipt.Click -= btnPrintReceipt_Click;
            btnPrintReceipt.Click += btnPrintReceipt_Click;

            btnTabCharges.Click -= btnTabCharges_Click;
            btnTabCharges.Click += btnTabCharges_Click;

            btnTabPayments.Click -= btnTabPayments_Click;
            btnTabPayments.Click += btnTabPayments_Click;

            ShowChargesTab();
        }

        // ---------------------------------------------------------
        // GRID CONFIGURATION
        // ---------------------------------------------------------

        private void ConfigureGrids()
        {
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.AutoGenerateColumns = false;

            dgvCharges.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCharges.MultiSelect = false;
            dgvCharges.ReadOnly = true;
            dgvCharges.AllowUserToAddRows = false;

            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.MultiSelect = false;
            dgvPayments.ReadOnly = true;
            dgvPayments.AllowUserToAddRows = false;

            if (cmbMethod.Items.Count == 0)
            {
                cmbMethod.Items.AddRange(new object[]
                {
                    "Cash",
                    "Card",
                    "E-wallet",
                    "Bank transfer"
                });
            }

            if (cmbMethod.SelectedIndex < 0 && cmbMethod.Items.Count > 0)
                cmbMethod.SelectedIndex = 0;

            txtChargeDesc.MaxLength = 200;
        }

        // ---------------------------------------------------------
        // INVOICE LIST
        // ---------------------------------------------------------

        private void LoadInvoices()
        {
            int previousInvoiceId = selectedInvoiceId;

            dgvInvoices.Rows.Clear();
            selectedInvoiceId = 0;

            string sql = @"
                SELECT
                    i.InvoiceId,
                    i.InvoiceNumber,
                    p.FullName,
                    i.InvoiceDate,
                    ISNULL(ch.TotalAmount, 0) AS TotalAmount,
                    ISNULL(py.PaidAmount, 0) AS PaidAmount
                FROM dbo.Invoices i
                INNER JOIN dbo.Appointments a
                    ON i.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                OUTER APPLY
                (
                    SELECT SUM(Amount) AS TotalAmount
                    FROM dbo.InvoiceItems
                    WHERE InvoiceId = i.InvoiceId
                ) ch
                OUTER APPLY
                (
                    SELECT SUM(Amount) AS PaidAmount
                    FROM dbo.Payments
                    WHERE InvoiceId = i.InvoiceId
                ) py
                ORDER BY i.InvoiceDate DESC, i.InvoiceId DESC;";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int invoiceId = Convert.ToInt32(reader["InvoiceId"]);

                            decimal total = Convert.ToDecimal(reader["TotalAmount"]);
                            decimal paid = Convert.ToDecimal(reader["PaidAmount"]);
                            decimal balance = total - paid;

                            string status = GetInvoiceStatus(total, paid);

                            int rowIndex = dgvInvoices.Rows.Add(
                                reader["InvoiceNumber"].ToString(),
                                reader["FullName"].ToString(),
                                Convert.ToDateTime(reader["InvoiceDate"]).ToString("MMM dd, yyyy"),
                                total.ToString("N2"),
                                paid.ToString("N2"),
                                balance.ToString("N2"),
                                status
                            );

                            dgvInvoices.Rows[rowIndex].Tag = invoiceId;

                            if (invoiceId == previousInvoiceId)
                                dgvInvoices.Rows[rowIndex].Selected = true;
                        }
                    }
                }

                if (dgvInvoices.Rows.Count > 0)
                {
                    if (dgvInvoices.SelectedRows.Count == 0)
                        dgvInvoices.Rows[0].Selected = true;

                    LoadSelectedInvoice();
                }
                else
                {
                    ClearInvoiceDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load invoices.\n\n" + ex.Message,
                    "Billing Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string GetInvoiceStatus(decimal total, decimal paid)
        {
            if (total <= 0)
                return "No Charges";

            if (paid <= 0)
                return "Unpaid";

            if (paid >= total)
                return "Paid";

            return "Partially Paid";
        }

        // ---------------------------------------------------------
        // SELECTED INVOICE
        // ---------------------------------------------------------

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedInvoice();
        }

        private void LoadSelectedInvoice()
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ClearInvoiceDetails();
                return;
            }

            DataGridViewRow row = dgvInvoices.SelectedRows[0];

            if (row.Tag == null)
                return;

            selectedInvoiceId = Convert.ToInt32(row.Tag);

            lblInvTitle.Text = "Invoice " + row.Cells["colInvoice"].Value;

            lblInvMeta.Text =
                row.Cells["colPatient"].Value + "  |  " +
                row.Cells["colDate"].Value;

            lblTotalVal.Text = row.Cells["colTotal"].Value.ToString();
            lblPaidVal.Text = row.Cells["colPaid"].Value.ToString();
            lblBalanceVal.Text = row.Cells["colBalance"].Value.ToString();
            lblStatusVal.Text = row.Cells["colStatus"].Value.ToString();

            LoadInvoiceCharges();
            LoadInvoicePayments();
        }

        private void ClearInvoiceDetails()
        {
            selectedInvoiceId = 0;

            lblInvTitle.Text = "Select an invoice";
            lblInvMeta.Text = "";
            lblTotalVal.Text = "0.00";
            lblPaidVal.Text = "0.00";
            lblBalanceVal.Text = "0.00";
            lblStatusVal.Text = "No Invoice";

            dgvCharges.Rows.Clear();
            dgvPayments.Rows.Clear();
        }

        // ---------------------------------------------------------
        // INVOICE CHARGES
        // ---------------------------------------------------------

        private void LoadInvoiceCharges()
        {
            dgvCharges.Rows.Clear();

            if (selectedInvoiceId <= 0)
                return;

            string sql = @"
                SELECT ItemId, Description, Amount
                FROM dbo.InvoiceItems
                WHERE InvoiceId = @InvoiceId
                ORDER BY ItemId;";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value =
                        selectedInvoiceId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int index = dgvCharges.Rows.Add(
                                reader["Description"].ToString(),
                                Convert.ToDecimal(reader["Amount"]).ToString("N2")
                            );

                            dgvCharges.Rows[index].Tag =
                                Convert.ToInt32(reader["ItemId"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load invoice charges.\n\n" + ex.Message,
                    "Billing Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnAddCharge_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId <= 0)
            {
                MessageBox.Show("Please select an invoice first.");
                return;
            }

            string description = txtChargeDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Enter a charge description.");
                txtChargeDesc.Focus();
                return;
            }

            if (description.Length > 200)
            {
                MessageBox.Show("The description cannot exceed 200 characters.");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(
                txtChargeAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid amount greater than zero.");
                txtChargeAmount.Focus();
                return;
            }

            string sql = @"
                INSERT INTO dbo.InvoiceItems
                    (InvoiceId, Description, Amount)
                VALUES
                    (@InvoiceId, @Description, @Amount);";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value =
                        selectedInvoiceId;

                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 200).Value =
                        description;

                    SqlParameter amountParameter =
                        command.Parameters.Add("@Amount", SqlDbType.Decimal);

                    amountParameter.Precision = 10;
                    amountParameter.Scale = 2;
                    amountParameter.Value = amount;

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                txtChargeDesc.Clear();
                txtChargeAmount.Clear();

                LoadInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add charge.\n\n" + ex.Message,
                    "Billing Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ---------------------------------------------------------
        // PAYMENTS LIST
        // ---------------------------------------------------------

        private void LoadInvoicePayments()
        {
            dgvPayments.Rows.Clear();

            if (selectedInvoiceId <= 0)
                return;

            string sql = @"
                SELECT
                    p.PaymentId,
                    p.PaymentDate,
                    p.Amount,
                    p.Method,
                    u.FullName
                FROM dbo.Payments p
                INNER JOIN dbo.Users u
                    ON p.ReceivedByUserId = u.UserId
                WHERE p.InvoiceId = @InvoiceId
                ORDER BY p.PaymentDate DESC, p.PaymentId DESC;";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value =
                        selectedInvoiceId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int index = dgvPayments.Rows.Add(
                                Convert.ToDateTime(reader["PaymentDate"]).ToString("MMM dd, yyyy"),
                                Convert.ToDecimal(reader["Amount"]).ToString("N2"),
                                reader["Method"].ToString(),
                                reader["FullName"].ToString()
                            );

                            dgvPayments.Rows[index].Tag =
                                Convert.ToInt32(reader["PaymentId"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load payments.\n\n" + ex.Message,
                    "Billing Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ---------------------------------------------------------
        // RECORD PAYMENT - FIXED
        // ---------------------------------------------------------

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId <= 0)
            {
                MessageBox.Show("Please select an invoice first.");
                return;
            }

            if (UiSession.UserId <= 0)
            {
                MessageBox.Show("No logged-in user was found.");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(
                txtPayAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Enter a valid payment amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPayAmount.Focus();
                return;
            }

            if (cmbMethod.SelectedItem == null)
            {
                MessageBox.Show("Select a payment method.");
                return;
            }

            string method = cmbMethod.SelectedItem.ToString();

            if (method != "Cash" &&
                method != "Card" &&
                method != "E-wallet" &&
                method != "Bank transfer")
            {
                MessageBox.Show("Invalid payment method.");
                return;
            }

            int invoiceId = selectedInvoiceId;
            string receiptNumber = "";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            // Calculate the remaining invoice balance.
                            string balanceSql = @"
                                SELECT
                                    ISNULL((
                                        SELECT SUM(Amount)
                                        FROM dbo.InvoiceItems
                                        WHERE InvoiceId = @InvoiceId
                                    ), 0)
                                    -
                                    ISNULL((
                                        SELECT SUM(Amount)
                                        FROM dbo.Payments
                                        WHERE InvoiceId = @InvoiceId
                                    ), 0);";

                            decimal balance;

                            using (SqlCommand command =
                                new SqlCommand(balanceSql, connection, transaction))
                            {
                                command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value =
                                    invoiceId;

                                balance = Convert.ToDecimal(command.ExecuteScalar());
                            }

                            if (balance <= 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "This invoice has already been fully paid or has no charges.",
                                    "Payment",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );

                                LoadInvoices();
                                return;
                            }

                            if (amount > balance)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "Payment cannot exceed the remaining balance of " +
                                    balance.ToString("N2") + ".",
                                    "Invalid Payment",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // IMPORTANT:
                            // ReceiptNumber is a computed column.
                            // Do not include it in the INSERT statement.

                            string insertSql = @"
                                INSERT INTO dbo.Payments
                                (
                                    InvoiceId,
                                    Amount,
                                    PaymentDate,
                                    Method,
                                    ReceivedByUserId
                                )
                                VALUES
                                (
                                    @InvoiceId,
                                    @Amount,
                                    @PaymentDate,
                                    @Method,
                                    @ReceivedByUserId
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int paymentId;

                            using (SqlCommand command =
                                new SqlCommand(insertSql, connection, transaction))
                            {
                                command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value =
                                    invoiceId;

                                SqlParameter amountParameter =
                                    command.Parameters.Add("@Amount", SqlDbType.Decimal);

                                amountParameter.Precision = 10;
                                amountParameter.Scale = 2;
                                amountParameter.Value = amount;

                                command.Parameters.Add("@PaymentDate", SqlDbType.Date).Value =
                                    dtpPayDate.Value.Date;

                                command.Parameters.Add("@Method", SqlDbType.NVarChar, 40).Value =
                                    method;

                                command.Parameters.Add("@ReceivedByUserId", SqlDbType.Int).Value =
                                    UiSession.UserId;

                                paymentId = Convert.ToInt32(command.ExecuteScalar());
                            }

                            // Retrieve the automatically generated receipt number.
                            string receiptSql = @"
                                SELECT ReceiptNumber
                                FROM dbo.Payments
                                WHERE PaymentId = @PaymentId;";

                            using (SqlCommand command =
                                new SqlCommand(receiptSql, connection, transaction))
                            {
                                command.Parameters.Add("@PaymentId", SqlDbType.Int).Value =
                                    paymentId;

                                object result = command.ExecuteScalar();

                                receiptNumber =
                                    result == null || result == DBNull.Value
                                    ? ""
                                    : result.ToString();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                txtPayAmount.Clear();

                LoadInvoices();

                MessageBox.Show(
                    "Payment recorded successfully.\n\n" +
                    "Receipt Number: " + receiptNumber +
                    "\nAmount: " + amount.ToString("N2"),
                    "Payment Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to record payment.\n\n" + ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ---------------------------------------------------------
        // PRINT RECEIPT
        // ---------------------------------------------------------

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId <= 0 ||
                dgvInvoices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an invoice first.");
                return;
            }

            DataGridViewRow row = dgvInvoices.SelectedRows[0];

            string invoiceNo = Convert.ToString(
                row.Cells["colInvoice"].Value);

            string patient = Convert.ToString(
                row.Cells["colPatient"].Value);

            string date = Convert.ToString(
                row.Cells["colDate"].Value);

            string total = Convert.ToString(
                row.Cells["colTotal"].Value);

            string paid = Convert.ToString(
                row.Cells["colPaid"].Value);

            string balance = Convert.ToString(
                row.Cells["colBalance"].Value);

            string status = Convert.ToString(
                row.Cells["colStatus"].Value);

            using (frmReceipt receipt = new frmReceipt(
                invoiceNo,
                patient,
                date,
                total,
                paid,
                balance,
                status))
            {
                receipt.ShowDialog();
            }
        }

        // ---------------------------------------------------------
        // TABS
        // ---------------------------------------------------------

        private void btnTabCharges_Click(object sender, EventArgs e)
        {
            ShowChargesTab();
        }

        private void btnTabPayments_Click(object sender, EventArgs e)
        {
            ShowPaymentsTab();
        }

        private void ShowChargesTab()
        {
            pnlCharges.Visible = true;
            pnlPayments.Visible = false;

            pnlCharges.BringToFront();

            btnTabCharges.Enabled = false;
            btnTabPayments.Enabled = true;
        }

        private void ShowPaymentsTab()
        {
            pnlCharges.Visible = false;
            pnlPayments.Visible = true;

            pnlPayments.BringToFront();

            btnTabCharges.Enabled = true;
            btnTabPayments.Enabled = false;
        }
    }
}
