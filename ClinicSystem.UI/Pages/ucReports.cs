
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Pages
{
    public partial class ucReports : BasePage
    {
        private readonly UserRole _role;
        private readonly PrintDocument _printDocument = new PrintDocument();

        private bool _isLoading = true;
        private int _printRowIndex = 0;

        private sealed class ProviderOption
        {
            public int ProviderId { get; set; }
            public string Name { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }

        public ucReports() : this(UiSession.Role)
        {
        }

        public ucReports(UserRole role)
        {
            InitializeComponent();

            _role = role;

            PageTitle = "Reports";
            PageBreadcrumb = "Home  /  Reports";

            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.MultiSelect = false;
            dgvReport.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Daily Schedule");
            cmbReportType.Items.Add("Cancellations and No-Shows");
            cmbReportType.Items.Add("Visit History");
            cmbReportType.Items.Add("Billing Totals");

            if (_role == UserRole.Administrator)
                cmbReportType.Items.Add("Patient Record Access Log");

            cmbReportType.SelectedIndex = 0;

            LoadProviders();

            if (cmbProvider.Items.Count > 0)
                cmbProvider.SelectedIndex = 0;

            cmbReportType.SelectedIndexChanged -=
                cmbReportType_SelectedIndexChanged;

            cmbReportType.SelectedIndexChanged +=
                cmbReportType_SelectedIndexChanged;

            btnView.Click -= btnView_Click;
            btnView.Click += btnView_Click;

            btnPrint.Click -= btnPrint_Click;
            btnPrint.Click += btnPrint_Click;

            _printDocument.PrintPage -= PrintDocument_PrintPage;
            _printDocument.PrintPage += PrintDocument_PrintPage;

            _printDocument.BeginPrint -= PrintDocument_BeginPrint;
            _printDocument.BeginPrint += PrintDocument_BeginPrint;

            _isLoading = false;

            ShowReport();
        }

        // ---------------------------------------------------------
        // ERROR MESSAGES
        // ---------------------------------------------------------

        private void ShowDatabaseError(string action)
        {
            MessageBox.Show(
                "Unable to " + action + " because of a database error.\n\n" +
                "Please check your database connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowUnexpectedError(string action)
        {
            MessageBox.Show(
                "An unexpected error occurred while trying to " +
                action + ".\n\nPlease try again. If the problem continues, " +
                "contact your system administrator.",
                "Reports Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ---------------------------------------------------------
        // PROVIDERS
        // ---------------------------------------------------------

        private void LoadProviders()
        {
            cmbProvider.Items.Clear();

            cmbProvider.Items.Add(new ProviderOption
            {
                ProviderId = 0,
                Name = "All providers"
            });

            string sql = @"
                SELECT
                    p.ProviderId,
                    u.FullName
                FROM dbo.Providers p
                INNER JOIN dbo.Users u
                    ON p.UserId = u.UserId
                WHERE p.IsActive = 1
                  AND u.IsActive = 1
                ORDER BY u.FullName;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbProvider.Items.Add(new ProviderOption
                            {
                                ProviderId =
                                    Convert.ToInt32(reader["ProviderId"]),

                                Name = reader["FullName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("load the provider list");
            }
            catch (Exception)
            {
                ShowUnexpectedError("load the provider list");
            }
        }

        private int GetSelectedProviderId()
        {
            ProviderOption option =
                cmbProvider.SelectedItem as ProviderOption;

            return option == null ? 0 : option.ProviderId;
        }

        // ---------------------------------------------------------
        // REPORT SELECTION
        // ---------------------------------------------------------

        private void cmbReportType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoading)
                return;

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
                return;

            ShowReport();
        }

        // ---------------------------------------------------------
        // REPORT DISPLAY
        // ---------------------------------------------------------

        private void ShowReport()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The start date must not be after the end date.",
                    "Reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string type = cmbReportType.Text;

            dgvReport.Rows.Clear();

            switch (type)
            {
                case "Daily Schedule":
                    LoadDailySchedule();
                    break;

                case "Cancellations and No-Shows":
                    LoadMissedAppointments();
                    break;

                case "Visit History":
                    LoadVisitHistory();
                    break;

                case "Billing Totals":
                    LoadBillingTotals();
                    break;

                case "Patient Record Access Log":
                    if (_role == UserRole.Administrator)
                    {
                        LoadAccessLogs();
                    }
                    else
                    {
                        MessageBox.Show(
                            "You are not authorized to view patient access logs.",
                            "Access Denied",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    break;

                default:
                    return;
            }

            lblResultTitle.Text =
                type + " (" +
                dtpFrom.Value.ToString("MM/dd/yyyy") +
                " - " +
                dtpTo.Value.ToString("MM/dd/yyyy") +
                ")";

            LoadStatistics();
        }

        private void SetHeaders(
            string date,
            string provider,
            string status,
            string count)
        {
            colDate.HeaderText = date;
            colProvider.HeaderText = provider;
            colStatus.HeaderText = status;
            colCount.HeaderText = count;
        }

        private void AddReportRow(
            string date,
            string provider,
            string status,
            string count)
        {
            dgvReport.Rows.Add(date, provider, status, count);
        }

        // ---------------------------------------------------------
        // DAILY SCHEDULE
        // ---------------------------------------------------------

        private void LoadDailySchedule()
        {
            SetHeaders(
                "Date / Time",
                "Patient",
                "Provider / Status",
                "Appointment Type");

            string sql = @"
                SELECT
                    a.StartTime,
                    p.FullName AS PatientName,
                    u.FullName AS ProviderName,
                    s.StatusName,
                    t.TypeName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                INNER JOIN dbo.Users u
                    ON pr.UserId = u.UserId
                INNER JOIN dbo.AppointmentStatuses s
                    ON a.StatusId = s.StatusId
                INNER JOIN dbo.AppointmentTypes t
                    ON a.TypeId = t.TypeId
                WHERE a.StartTime >= @FromDate
                  AND a.StartTime < @ToDate
                  AND (@ProviderId = 0 OR a.ProviderId = @ProviderId)
                ORDER BY a.StartTime;";

            ExecuteReport(sql, command =>
            {
                AddDateParameters(command);

                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value =
                    GetSelectedProviderId();
            },
            reader =>
            {
                AddReportRow(
                    Convert.ToDateTime(reader["StartTime"])
                        .ToString("MMM dd, yyyy hh:mm tt"),
                    reader["PatientName"].ToString(),
                    reader["ProviderName"] + " / " +
                        reader["StatusName"],
                    reader["TypeName"].ToString());
            });
        }

        // ---------------------------------------------------------
        // CANCELLATIONS AND NO-SHOWS
        // ---------------------------------------------------------

        private void LoadMissedAppointments()
        {
            SetHeaders(
                "Date / Time",
                "Patient",
                "Status",
                "Provider");

            string sql = @"
                SELECT
                    a.StartTime,
                    p.FullName AS PatientName,
                    s.StatusName,
                    u.FullName AS ProviderName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                INNER JOIN dbo.Users u
                    ON pr.UserId = u.UserId
                INNER JOIN dbo.AppointmentStatuses s
                    ON a.StatusId = s.StatusId
                WHERE a.StartTime >= @FromDate
                  AND a.StartTime < @ToDate
                  AND a.StatusId IN (@Cancelled, @NoShow)
                  AND (@ProviderId = 0 OR a.ProviderId = @ProviderId)
                ORDER BY a.StartTime DESC;";

            ExecuteReport(sql, command =>
            {
                AddDateParameters(command);

                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value =
                    GetSelectedProviderId();

                command.Parameters.Add(
                    "@Cancelled", SqlDbType.Int).Value =
                    (int)AppointmentStatus.Cancelled;

                command.Parameters.Add(
                    "@NoShow", SqlDbType.Int).Value =
                    (int)AppointmentStatus.NoShow;
            },
            reader =>
            {
                AddReportRow(
                    Convert.ToDateTime(reader["StartTime"])
                        .ToString("MMM dd, yyyy hh:mm tt"),
                    reader["PatientName"].ToString(),
                    reader["StatusName"].ToString(),
                    reader["ProviderName"].ToString());
            });
        }

        // ---------------------------------------------------------
        // VISIT HISTORY
        // ---------------------------------------------------------

        private void LoadVisitHistory()
        {
            SetHeaders(
                "Visit Date",
                "Patient",
                "Diagnosis",
                "Status");

            string sql = @"
                SELECT
                    v.VisitDate,
                    p.FullName AS PatientName,
                    ISNULL(
                        STUFF((
                            SELECT '; ' + d.Description
                            FROM dbo.Diagnoses d
                            WHERE d.VisitId = v.VisitId
                            FOR XML PATH(''), TYPE
                        ).value('.', 'nvarchar(max)'), 1, 2, ''),
                        'No diagnosis recorded'
                    ) AS DiagnosisSummary,
                    CASE
                        WHEN v.IsComplete = 1 THEN 'Completed'
                        ELSE 'Draft'
                    END AS VisitStatus
                FROM dbo.Visits v
                INNER JOIN dbo.Appointments a
                    ON v.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                WHERE v.VisitDate >= @FromDate
                  AND v.VisitDate < @ToDate
                  AND (@ProviderId = 0 OR a.ProviderId = @ProviderId)
                ORDER BY v.VisitDate DESC;";

            ExecuteReport(sql, command =>
            {
                AddDateParameters(command);

                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value =
                    GetSelectedProviderId();
            },
            reader =>
            {
                AddReportRow(
                    Convert.ToDateTime(reader["VisitDate"])
                        .ToString("MMM dd, yyyy"),
                    reader["PatientName"].ToString(),
                    reader["DiagnosisSummary"].ToString(),
                    reader["VisitStatus"].ToString());
            });
        }

        // ---------------------------------------------------------
        // BILLING TOTALS
        // ---------------------------------------------------------

        private void LoadBillingTotals()
        {
            SetHeaders(
                "Payment Date",
                "Patient",
                "Payment Method",
                "Amount");

            string sql = @"
                SELECT
                    py.PaymentDate,
                    p.FullName AS PatientName,
                    py.Method,
                    py.Amount
                FROM dbo.Payments py
                INNER JOIN dbo.Invoices i
                    ON py.InvoiceId = i.InvoiceId
                INNER JOIN dbo.Appointments a
                    ON i.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                WHERE py.PaymentDate >= @FromDate
                  AND py.PaymentDate < @ToDate
                  AND (@ProviderId = 0 OR a.ProviderId = @ProviderId)
                ORDER BY py.PaymentDate DESC, py.PaymentId DESC;";

            ExecuteReport(sql, command =>
            {
                AddDateParameters(command);

                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value =
                    GetSelectedProviderId();
            },
            reader =>
            {
                AddReportRow(
                    Convert.ToDateTime(reader["PaymentDate"])
                        .ToString("MMM dd, yyyy"),
                    reader["PatientName"].ToString(),
                    reader["Method"].ToString(),
                    Convert.ToDecimal(reader["Amount"]).ToString("N2"));
            });
        }

        // ---------------------------------------------------------
        // PATIENT ACCESS LOGS
        // ---------------------------------------------------------

        private void LoadAccessLogs()
        {
            SetHeaders(
                "Access Time",
                "User",
                "Action",
                "Patient");

            string sql = @"
                SELECT
                    al.AccessTime,
                    u.FullName AS UserName,
                    al.Action,
                    p.FullName AS PatientName
                FROM dbo.AccessLogs al
                INNER JOIN dbo.Users u
                    ON al.UserId = u.UserId
                INNER JOIN dbo.Patients p
                    ON al.PatientId = p.PatientId
                WHERE al.AccessTime >= @FromDate
                  AND al.AccessTime < @ToDate
                ORDER BY al.AccessTime DESC;";

            ExecuteReport(sql, command =>
            {
                AddDateParameters(command);
            },
            reader =>
            {
                AddReportRow(
                    Convert.ToDateTime(reader["AccessTime"])
                        .ToString("MMM dd, yyyy hh:mm tt"),
                    reader["UserName"].ToString(),
                    reader["Action"].ToString(),
                    reader["PatientName"].ToString());
            });
        }

        // ---------------------------------------------------------
        // SHARED DATABASE EXECUTION
        // ---------------------------------------------------------

        private void AddDateParameters(SqlCommand command)
        {
            command.Parameters.Add(
                "@FromDate", SqlDbType.DateTime2).Value =
                dtpFrom.Value.Date;

            command.Parameters.Add(
                "@ToDate", SqlDbType.DateTime2).Value =
                dtpTo.Value.Date.AddDays(1);
        }

        private void ExecuteReport(
            string sql,
            Action<SqlCommand> addParameters,
            Action<SqlDataReader> processRow)
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    addParameters(command);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            processRow(reader);
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("generate the report");
            }
            catch (Exception)
            {
                ShowUnexpectedError("generate the report");
            }
        }

        // ---------------------------------------------------------
        // STATISTICS
        // ---------------------------------------------------------

        private void LoadStatistics()
        {
            try
            {
                int providerId = GetSelectedProviderId();

                string appointmentSql = @"
                    SELECT COUNT(*)
                    FROM dbo.Appointments
                    WHERE StartTime >= @FromDate
                      AND StartTime < @ToDate
                      AND (@ProviderId = 0 OR ProviderId = @ProviderId);";

                string missedSql = @"
                    SELECT COUNT(*)
                    FROM dbo.Appointments
                    WHERE StartTime >= @FromDate
                      AND StartTime < @ToDate
                      AND StatusId IN (@Cancelled, @NoShow)
                      AND (@ProviderId = 0 OR ProviderId = @ProviderId);";

                string billingSql = @"
                    SELECT ISNULL(SUM(py.Amount), 0)
                    FROM dbo.Payments py
                    INNER JOIN dbo.Invoices i
                        ON py.InvoiceId = i.InvoiceId
                    INNER JOIN dbo.Appointments a
                        ON i.AppointmentId = a.AppointmentId
                    WHERE py.PaymentDate >= @FromDate
                      AND py.PaymentDate < @ToDate
                      AND (@ProviderId = 0 OR a.ProviderId = @ProviderId);";

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command =
                        new SqlCommand(appointmentSql, connection))
                    {
                        AddDateParameters(command);

                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value =
                            providerId;

                        statTotal.Value =
                            Convert.ToInt32(
                                command.ExecuteScalar()).ToString();
                    }

                    using (SqlCommand command =
                        new SqlCommand(missedSql, connection))
                    {
                        AddDateParameters(command);

                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value =
                            providerId;

                        command.Parameters.Add(
                            "@Cancelled", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Cancelled;

                        command.Parameters.Add(
                            "@NoShow", SqlDbType.Int).Value =
                            (int)AppointmentStatus.NoShow;

                        statMissed.Value =
                            Convert.ToInt32(
                                command.ExecuteScalar()).ToString();
                    }

                    using (SqlCommand command =
                        new SqlCommand(billingSql, connection))
                    {
                        AddDateParameters(command);

                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value =
                            providerId;

                        decimal total =
                            Convert.ToDecimal(command.ExecuteScalar());

                        statBilling.Value =
                            "₱" + total.ToString("N2");
                    }
                }

                statTotal.Caption =
                    "Appointments in selected date range";

                statMissed.Caption =
                    "Cancelled and no-show appointments";

                statBilling.Caption =
                    "Payments received in selected date range";
            }
            catch (SqlException)
            {
                ShowDatabaseError("load report statistics");
            }
            catch (Exception)
            {
                ShowUnexpectedError("load report statistics");
            }
        }

        // ---------------------------------------------------------
        // VIEW BUTTON
        // ---------------------------------------------------------

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The start date must not be after the end date.",
                    "Reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            ShowReport();
        }

        // ---------------------------------------------------------
        // PRINT BUTTON
        // ---------------------------------------------------------

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There is no report data to print.",
                    "Reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.Document = _printDocument;
                dialog.UseEXDialog = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _printDocument.PrinterSettings =
                            dialog.PrinterSettings;

                        _printDocument.Print();
                    }
                    catch (Exception)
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
        // PRINT PAGINATION
        // ---------------------------------------------------------

        private void PrintDocument_BeginPrint(
            object sender,
            PrintEventArgs e)
        {
            _printRowIndex = 0;
        }

        private void PrintDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            using (Font titleFont =
                new Font("Arial", 14, FontStyle.Bold))
            using (Font headerFont =
                new Font("Arial", 9, FontStyle.Bold))
            using (Font rowFont =
                new Font("Arial", 8, FontStyle.Regular))
            using (Pen pen = new Pen(Color.Gray))
            {
                e.Graphics.DrawString(
                    "CareFirst Clinic - " + cmbReportType.Text,
                    titleFont,
                    Brushes.Black,
                    x,
                    y);

                y += 30;

                e.Graphics.DrawString(
                    lblResultTitle.Text,
                    rowFont,
                    Brushes.Black,
                    x,
                    y);

                y += 25;

                float columnWidth =
                    e.MarginBounds.Width / 4f;

                for (int i = 0; i < dgvReport.Columns.Count; i++)
                {
                    e.Graphics.DrawString(
                        dgvReport.Columns[i].HeaderText,
                        headerFont,
                        Brushes.Black,
                        x + i * columnWidth,
                        y);
                }

                y += 22;

                e.Graphics.DrawLine(
                    pen,
                    x,
                    y,
                    x + e.MarginBounds.Width,
                    y);

                y += 8;

                while (_printRowIndex < dgvReport.Rows.Count)
                {
                    DataGridViewRow row =
                        dgvReport.Rows[_printRowIndex];

                    if (y + 22 > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                    {
                        string value =
                            Convert.ToString(row.Cells[i].Value);

                        e.Graphics.DrawString(
                            value,
                            rowFont,
                            Brushes.Black,
                            new RectangleF(
                                x + i * columnWidth,
                                y,
                                columnWidth - 5,
                                40));
                    }

                    y += 24;
                    _printRowIndex++;
                }
            }

            e.HasMorePages = false;
            _printRowIndex = 0;
        }
    }
}
