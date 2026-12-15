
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
            dgvInvoices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.AutoGenerateColumns = false;

            dgvCharges.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCharges.MultiSelect = false;
            dgvCharges.ReadOnly = true;
            dgvCharges.AllowUserToAddRows = false;

            dgvPayments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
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

            if (cmbMethod.SelectedIndex < 0 &&
                cmbMethod.Items.Count > 0)
            {
                cmbMethod.SelectedIndex = 0;
            }

            txtChargeDesc.MaxLength = 200;
        }

        // ---------------------------------------------------------
        // ERROR HANDLING
        // ---------------------------------------------------------

        private void ShowDatabaseError(string message)
        {
            MessageBox.Show(
                message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowApplicationError(string message)
        {
            MessageBox.Show(
                message,
                "Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void SafeRollback(SqlTransaction transaction)
        {
            if (transaction == null)
                return;

            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Preserve the original transaction error.
            }
        }

        // ---------------------------------------------------------
        // INVOICE LIST
        // ---------------------------------------------------------

        private void LoadInvoices()
        {
            int previousInvoiceId = selectedInvoiceId;

            const string sql = @"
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
                DataTable invoiceData = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    connection.Open();
                    adapter.Fill(invoiceData);
                }

                // Update the grid only after a successful database load.
                dgvInvoices.Rows.Clear();
                selectedInvoiceId = 0;

                foreach (DataRow record in invoiceData.Rows)
                {
                    int invoiceId =
                        Convert.ToInt32(record["InvoiceId"]);

                    decimal total =
                        Convert.ToDecimal(record["TotalAmount"]);

                    decimal paid =
                        Convert.ToDecimal(record["PaidAmount"]);

                    decimal balance = total - paid;

                    string status =
                        GetInvoiceStatus(total, paid);

                    int rowIndex = dgvInvoices.Rows.Add(
                        Convert.ToString(record["InvoiceNumber"]),
                        Convert.ToString(record["FullName"]),
                        Convert.ToDateTime(record["InvoiceDate"])
                            .ToString("MMM dd, yyyy"),
                        total.ToString("N2"),
                        paid.ToString("N2"),
                        balance.ToString("N2"),
                        status);

                    dgvInvoices.Rows[rowIndex].Tag = invoiceId;

                    if (invoiceId == previousInvoiceId)
                    {
                        dgvInvoices.Rows[rowIndex].Selected = true;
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
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load invoices because the database could not be accessed.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while loading invoices.");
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

        private void dgvInvoices_SelectionChanged(
            object sender,
            EventArgs e)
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

            lblInvTitle.Text =
                "Invoice " + row.Cells["colInvoice"].Value;

            lblInvMeta.Text =
                row.Cells["colPatient"].Value + "  |  " +
                row.Cells["colDate"].Value;

            lblTotalVal.Text =
                Convert.ToString(row.Cells["colTotal"].Value);

            lblPaidVal.Text =
                Convert.ToString(row.Cells["colPaid"].Value);

            lblBalanceVal.Text =
                Convert.ToString(row.Cells["colBalance"].Value);

            lblStatusVal.Text =
                Convert.ToString(row.Cells["colStatus"].Value);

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
            if (selectedInvoiceId <= 0)
                return;

            const string sql = @"
                SELECT ItemId, Description, Amount
                FROM dbo.InvoiceItems
                WHERE InvoiceId = @InvoiceId
                ORDER BY ItemId;";

            try
            {
                DataTable chargeData = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@InvoiceId",
                        SqlDbType.Int).Value = selectedInvoiceId;

                    connection.Open();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(chargeData);
                    }
                }

                dgvCharges.Rows.Clear();

                foreach (DataRow record in chargeData.Rows)
                {
                    int index = dgvCharges.Rows.Add(
                        Convert.ToString(record["Description"]),
                        Convert.ToDecimal(record["Amount"]).ToString("N2"));

                    dgvCharges.Rows[index].Tag =
                        Convert.ToInt32(record["ItemId"]);
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load invoice charges because the database could not be accessed.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while loading invoice charges.");
            }
        }

        // ---------------------------------------------------------
        // ADD CHARGE
        // ---------------------------------------------------------

        private void btnAddCharge_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId <= 0)
            {
                MessageBox.Show(
                    "Please select an invoice first.",
                    "Billing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string description = txtChargeDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Enter a charge description.",
                    "Missing Description",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtChargeDesc.Focus();
                return;
            }

            if (description.Length > 200)
            {
                MessageBox.Show(
                    "The description cannot exceed 200 characters.",
                    "Invalid Description",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal amount;

            if (!decimal.TryParse(
                txtChargeAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Enter a valid amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtChargeAmount.Focus();
                return;
            }

            const string sql = @"
                INSERT INTO dbo.InvoiceItems
                    (InvoiceId, Description, Amount)
                VALUES
                    (@InvoiceId, @Description, @Amount);";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@InvoiceId",
                        SqlDbType.Int).Value = selectedInvoiceId;

                    command.Parameters.Add(
                        "@Description",
                        SqlDbType.NVarChar,
                        200).Value = description;

                    SqlParameter amountParameter =
                        command.Parameters.Add(
                            "@Amount",
                            SqlDbType.Decimal);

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
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to add the charge. Please check the database and try again.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while adding the charge.");
            }
        }

        // ---------------------------------------------------------
        // PAYMENTS LIST
        // ---------------------------------------------------------

        private void LoadInvoicePayments()
        {
            if (selectedInvoiceId <= 0)
                return;

            const string sql = @"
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
                DataTable paymentData = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@InvoiceId",
                        SqlDbType.Int).Value = selectedInvoiceId;

                    connection.Open();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(paymentData);
                    }
                }

                dgvPayments.Rows.Clear();

                foreach (DataRow record in paymentData.Rows)
                {
                    int index = dgvPayments.Rows.Add(
                        Convert.ToDateTime(record["PaymentDate"])
                            .ToString("MMM dd, yyyy"),
                        Convert.ToDecimal(record["Amount"]).ToString("N2"),
                        Convert.ToString(record["Method"]),
                        Convert.ToString(record["FullName"]));

                    dgvPayments.Rows[index].Tag =
                        Convert.ToInt32(record["PaymentId"]);
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load payment records because the database could not be accessed.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while loading payment records.");
            }
        }

        // ---------------------------------------------------------
        // RECORD PAYMENT
        // ---------------------------------------------------------

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId <= 0)
            {
                MessageBox.Show(
                    "Please select an invoice first.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (UiSession.UserId <= 0)
            {
                MessageBox.Show(
                    "No logged-in user was found. Please log in again.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
                    MessageBoxIcon.Warning);

                txtPayAmount.Focus();
                return;
            }

            if (cmbMethod.SelectedItem == null)
            {
                MessageBox.Show(
                    "Select a payment method.",
                    "Payment Method",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string method = cmbMethod.SelectedItem.ToString();

            if (method != "Cash" &&
                method != "Card" &&
                method != "E-wallet" &&
                method != "Bank transfer")
            {
                MessageBox.Show(
                    "Invalid payment method.",
                    "Payment Method",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int invoiceId = selectedInvoiceId;
            int receivedByUserId = UiSession.UserId;

            string receiptNumber = "";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string balanceSql = @"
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
                                new SqlCommand(
                                    balanceSql,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@InvoiceId",
                                    SqlDbType.Int).Value = invoiceId;

                                balance = Convert.ToDecimal(
                                    command.ExecuteScalar());
                            }

                            if (balance <= 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "This invoice has already been fully paid or has no charges.",
                                    "Payment",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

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
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            // ReceiptNumber is a computed column.
                            // Do not include it in the INSERT statement.

                            const string insertSql = @"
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
                                new SqlCommand(
                                    insertSql,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@InvoiceId",
                                    SqlDbType.Int).Value = invoiceId;

                                SqlParameter amountParameter =
                                    command.Parameters.Add(
                                        "@Amount",
                                        SqlDbType.Decimal);

                                amountParameter.Precision = 10;
                                amountParameter.Scale = 2;
                                amountParameter.Value = amount;

                                command.Parameters.Add(
                                    "@PaymentDate",
                                    SqlDbType.Date).Value =
                                    dtpPayDate.Value.Date;

                                command.Parameters.Add(
                                    "@Method",
                                    SqlDbType.NVarChar,
                                    40).Value = method;

                                command.Parameters.Add(
                                    "@ReceivedByUserId",
                                    SqlDbType.Int).Value =
                                    receivedByUserId;

                                paymentId = Convert.ToInt32(
                                    command.ExecuteScalar());
                            }

                            const string receiptSql = @"
                                SELECT ReceiptNumber
                                FROM dbo.Payments
                                WHERE PaymentId = @PaymentId;";

                            using (SqlCommand command =
                                new SqlCommand(
                                    receiptSql,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@PaymentId",
                                    SqlDbType.Int).Value = paymentId;

                                object result =
                                    command.ExecuteScalar();

                                receiptNumber =
                                    result == null ||
                                    result == DBNull.Value
                                    ? ""
                                    : result.ToString();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            SafeRollback(transaction);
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
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to record the payment because of a database error. " +
                    "Please check the invoice and database connection.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while recording the payment.");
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
                MessageBox.Show(
                    "Please select an invoice first.",
                    "Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row =
                dgvInvoices.SelectedRows[0];

            string invoiceNo =
                Convert.ToString(row.Cells["colInvoice"].Value);

            string patient =
                Convert.ToString(row.Cells["colPatient"].Value);

            string date =
                Convert.ToString(row.Cells["colDate"].Value);

            string total =
                Convert.ToString(row.Cells["colTotal"].Value);

            string paid =
                Convert.ToString(row.Cells["colPaid"].Value);

            string balance =
                Convert.ToString(row.Cells["colBalance"].Value);

            string status =
                Convert.ToString(row.Cells["colStatus"].Value);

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
