
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Displays actual invoice charges and payment information.
    /// Supports printing through the Windows print dialog.
    /// </summary>
    public partial class frmReceipt : Form
    {
        private readonly string _invoiceNumber;
        private readonly string _patient;
        private readonly string _date;
        private readonly string _total;
        private readonly string _paid;
        private readonly string _balance;
        private readonly string _status;

        private string _receiptNumber = "";
        private string _paymentMethod = "";
        private bool _hasPayment;
        private bool _paymentLoadFailed;

        private readonly PrintDocument printDocument = new PrintDocument();

        public frmReceipt()
            : this(
                "INV-0001",
                "Patient Name",
                DateTime.Today.ToString("MMM dd, yyyy"),
                "0.00",
                "0.00",
                "0.00",
                "Unpaid")
        {
        }

        public frmReceipt(
            string invoice,
            string patient,
            string date,
            string total,
            string paid,
            string balance,
            string status)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            _invoiceNumber = invoice ?? "";
            _patient = patient ?? "";
            _date = date ?? "";
            _total = total ?? "0.00";
            _paid = paid ?? "0.00";
            _balance = balance ?? "0.00";
            _status = status ?? "Unpaid";

            lblRcptFooter.Text =
                "Thank you. Please keep this receipt for your records.";

            lblRcptTitle.Font = AppTheme.BodyBold;
            lblRcptTitle.ForeColor = AppTheme.TextSecondary;

            lblRcptClinic.Text = "CareFirst Clinic";

            lblRTotalVal.Text = _total;
            lblRPaidVal.Text = _paid;
            lblRBalanceVal.Text = _balance;
            lblRStatusVal.Text = _status;

            lblRStatusVal.ForeColor =
                ThemeHelper.StatusColor(_status);

            lblRStatusVal.Font = AppTheme.BodyBold;

            lblRcptPatient.Text = "Patient: " + _patient;

            dgvItems.Rows.Clear();
            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoGenerateColumns = false;

            printDocument.PrintPage += PrintDocument_PrintPage;

            LoadInvoiceItems();
            LoadLatestPayment();

            btnPrint.Enabled = _hasPayment && !_paymentLoadFailed;
        }

        // ---------------------------------------------------------
        // LOAD INVOICE CHARGES
        // ---------------------------------------------------------

        private void LoadInvoiceItems()
        {
            const string sql = @"
                SELECT
                    ii.Description,
                    ii.Amount
                FROM dbo.InvoiceItems ii
                INNER JOIN dbo.Invoices i
                    ON ii.InvoiceId = i.InvoiceId
                WHERE i.InvoiceNumber = @InvoiceNumber
                ORDER BY ii.ItemId;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@InvoiceNumber",
                        SqlDbType.VarChar,
                        18).Value = _invoiceNumber;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string description =
                                reader["Description"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["Description"]);

                            decimal amount =
                                reader["Amount"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(reader["Amount"]);

                            dgvItems.Rows.Add(
                                description,
                                amount.ToString("N2"));
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowReceiptLoadError(
                    "Unable to load receipt charges because the database " +
                    "could not be accessed.");
            }
            catch (Exception)
            {
                ShowReceiptLoadError(
                    "An unexpected error occurred while loading receipt charges.");
            }
        }

        // ---------------------------------------------------------
        // LOAD LATEST PAYMENT
        // ---------------------------------------------------------

        private void LoadLatestPayment()
        {
            const string sql = @"
                SELECT TOP 1
                    p.ReceiptNumber,
                    p.PaymentDate,
                    p.Method
                FROM dbo.Payments p
                INNER JOIN dbo.Invoices i
                    ON p.InvoiceId = i.InvoiceId
                WHERE i.InvoiceNumber = @InvoiceNumber
                ORDER BY p.PaymentDate DESC, p.PaymentId DESC;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@InvoiceNumber",
                        SqlDbType.VarChar,
                        18).Value = _invoiceNumber;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            _hasPayment = true;

                            _receiptNumber =
                                reader["ReceiptNumber"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["ReceiptNumber"]);

                            _paymentMethod =
                                reader["Method"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["Method"]);

                            DateTime paymentDate =
                                Convert.ToDateTime(reader["PaymentDate"]);

                            lblRcptNo.Text =
                                "Receipt No: " + _receiptNumber;

                            lblRcptDate.Text =
                                "Payment Date: " +
                                paymentDate.ToString("MMM dd, yyyy");
                        }
                        else
                        {
                            _hasPayment = false;

                            lblRcptNo.Text =
                                "Receipt No: No payment recorded";

                            lblRcptDate.Text =
                                "Invoice Date: " + _date;

                            lblRcptFooter.Text =
                                "No payment has been recorded for this invoice.";

                            lblRcptTitle.Text = "INVOICE SUMMARY";
                        }
                    }
                }
            }
            catch (SqlException)
            {
                _hasPayment = false;
                _paymentLoadFailed = true;

                ShowReceiptLoadError(
                    "Unable to load payment information because the " +
                    "database could not be accessed.");

                lblRcptNo.Text = "Receipt No: Unavailable";
                lblRcptFooter.Text =
                    "Payment information could not be loaded.";
            }
            catch (Exception)
            {
                _hasPayment = false;
                _paymentLoadFailed = true;

                ShowReceiptLoadError(
                    "An unexpected error occurred while loading payment information.");

                lblRcptNo.Text = "Receipt No: Unavailable";
                lblRcptFooter.Text =
                    "Payment information could not be loaded.";
            }
        }

        // ---------------------------------------------------------
        // RECEIPT ERROR MESSAGE
        // ---------------------------------------------------------

        private void ShowReceiptLoadError(string message)
        {
            MessageBox.Show(
                message,
                "Receipt Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ---------------------------------------------------------
        // PRINT
        // ---------------------------------------------------------

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_paymentLoadFailed)
            {
                MessageBox.Show(
                    "Payment information could not be verified. " +
                    "Please reload the receipt before printing.",
                    "Payment Information Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!_hasPayment)
            {
                MessageBox.Show(
                    "A receipt cannot be printed because no payment " +
                    "has been recorded.",
                    "No Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.Document = printDocument;
                dialog.UseEXDialog = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        printDocument.PrinterSettings =
                            dialog.PrinterSettings;

                        printDocument.Print();
                    }
                    catch
                    {
                        MessageBox.Show(
                            "Printing failed. Please check your printer " +
                            "connection and printer settings.",
                            "Print Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ---------------------------------------------------------
        // PRINT DOCUMENT
        // ---------------------------------------------------------

        private void PrintDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;

            using (Font titleFont =
                new Font("Arial", 16, FontStyle.Bold))
            using (Font headingFont =
                new Font("Arial", 11, FontStyle.Bold))
            using (Font normalFont =
                new Font("Arial", 10, FontStyle.Regular))
            using (Font smallFont =
                new Font("Arial", 9, FontStyle.Regular))
            using (Pen linePen = new Pen(Color.Gray, 1))
            {
                float x = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float width = e.MarginBounds.Width;

                graphics.DrawString(
                    "CareFirst Clinic",
                    titleFont,
                    Brushes.Black,
                    x,
                    y);

                y += 35;

                graphics.DrawString(
                    "OFFICIAL RECEIPT",
                    headingFont,
                    Brushes.Black,
                    x,
                    y);

                y += 28;

                graphics.DrawLine(
                    linePen,
                    x,
                    y,
                    x + width,
                    y);

                y += 15;

                graphics.DrawString(
                    "Receipt No: " + _receiptNumber,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 22;

                graphics.DrawString(
                    "Invoice No: " + _invoiceNumber,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 22;

                string paymentDate = lblRcptDate.Text.Replace(
                    "Payment Date: ", "");

                graphics.DrawString(
                    "Payment Date: " + paymentDate,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 22;

                graphics.DrawString(
                    "Patient: " + _patient,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 30;

                graphics.DrawLine(
                    linePen,
                    x,
                    y,
                    x + width,
                    y);

                y += 12;

                graphics.DrawString(
                    "Description",
                    headingFont,
                    Brushes.Black,
                    x,
                    y);

                graphics.DrawString(
                    "Amount",
                    headingFont,
                    Brushes.Black,
                    x + width - 100,
                    y);

                y += 25;

                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    string description =
                        Convert.ToString(row.Cells["colItem"].Value);

                    string amount =
                        Convert.ToString(row.Cells["colItemAmount"].Value);

                    graphics.DrawString(
                        description,
                        normalFont,
                        Brushes.Black,
                        x,
                        y);

                    graphics.DrawString(
                        amount,
                        normalFont,
                        Brushes.Black,
                        x + width - 100,
                        y);

                    y += 22;
                }

                y += 10;

                graphics.DrawLine(
                    linePen,
                    x,
                    y,
                    x + width,
                    y);

                y += 15;

                graphics.DrawString(
                    "Total: " + _total,
                    headingFont,
                    Brushes.Black,
                    x,
                    y);

                y += 24;

                graphics.DrawString(
                    "Paid: " + _paid,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 22;

                graphics.DrawString(
                    "Balance: " + _balance,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 22;

                graphics.DrawString(
                    "Status: " + _status,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 35;

                graphics.DrawString(
                    "Payment Method: " + _paymentMethod,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 35;

                graphics.DrawString(
                    "Thank you. Please keep this receipt for your records.",
                    smallFont,
                    Brushes.Black,
                    x,
                    y);
            }

            e.HasMorePages = false;
        }

        // ---------------------------------------------------------
        // CLOSE
        // ---------------------------------------------------------

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            printDocument.PrintPage -= PrintDocument_PrintPage;
            printDocument.Dispose();

            base.OnFormClosed(e);
        }
    }
}
