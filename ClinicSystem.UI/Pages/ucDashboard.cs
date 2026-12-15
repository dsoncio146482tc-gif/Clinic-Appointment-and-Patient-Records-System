
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Pages
{
    public partial class ucDashboard : BasePage
    {
        private readonly UserRole _role;
        private readonly int _userId;
        private int _providerId;

        private enum DashboardStatusFilter
        {
            ActiveAppointments,
            CheckedIn,
            Completed,
            CancelledOrNoShow
        }

        public ucDashboard() : this(UiSession.Role)
        {
        }

        public ucDashboard(UserRole role)
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            _role = role;
            _userId = UiSession.UserId;

            PageTitle = "Dashboard";
            PageBreadcrumb = "Home  /  Dashboard";

            ConfigureGrids();
            LoadDashboard();
        }

        private void ConfigureGrids()
        {
            dgvSchedule.Rows.Clear();
            dgvSchedule.AutoGenerateColumns = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;

            dgvWaiting.Rows.Clear();
            dgvWaiting.AutoGenerateColumns = false;
            dgvWaiting.ReadOnly = true;
            dgvWaiting.AllowUserToAddRows = false;
        }

        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    if (_role == UserRole.Provider)
                    {
                        _providerId = GetProviderId(connection);
                    }

                    LoadStatistics(connection);
                    LoadTodaySchedule(connection);
                    LoadWaitingPatients(connection);
                }

                ThemeHelper.EnableStatusColors(
                    dgvSchedule, "colStatus");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load dashboard data because of a database error.\n\n" +
                    "Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Dashboard Configuration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading the dashboard.\n\n" +
                    "Please try again. If the problem continues, contact your system administrator.",
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetProviderId(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                @"SELECT ProviderId
                  FROM dbo.Providers
                  WHERE UserId = @UserId
                  AND IsActive = 1",
                connection))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = _userId;

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "The logged-in provider does not have an active provider record.\n\n" +
                        "Please contact the administrator.");
                }

                return Convert.ToInt32(result);
            }
        }

        private void LoadStatistics(SqlConnection connection)
        {
            int todayAppointments;
            int waitingPatients;
            int completedToday;
            int cancelledNoShow;

            if (_role == UserRole.Provider)
            {
                todayAppointments =
                    GetProviderUpcomingCount(connection);
            }
            else
            {
                todayAppointments = GetAppointmentCount(
                    connection,
                    DashboardStatusFilter.ActiveAppointments);
            }

            waitingPatients = GetAppointmentCount(
                connection,
                DashboardStatusFilter.CheckedIn);

            completedToday = GetAppointmentCount(
                connection,
                DashboardStatusFilter.Completed);

            cancelledNoShow = GetAppointmentCount(
                connection,
                DashboardStatusFilter.CancelledOrNoShow);

            if (_role == UserRole.Administrator)
            {
                int activeProviders = GetScalarCount(
                    connection,
                    @"SELECT COUNT(*)
                      FROM dbo.Providers p
                      INNER JOIN dbo.Users u
                        ON p.UserId = u.UserId
                      WHERE p.IsActive = 1
                      AND u.IsActive = 1");

                int activeUsers = GetScalarCount(
                    connection,
                    @"SELECT COUNT(*)
                      FROM dbo.Users
                      WHERE IsActive = 1");

                decimal billingToday = GetBillingToday(connection);

                SetCards(
                    "Active Providers", activeProviders.ToString(),
                    "Active Users", activeUsers.ToString(),
                    "Today's Appointments", todayAppointments.ToString(),
                    "Billing Today", billingToday.ToString("C2"));
            }
            else if (_role == UserRole.Provider)
            {
                SetCards(
                    "Upcoming Appointments", todayAppointments.ToString(),
                    "Waiting for Me", waitingPatients.ToString(),
                    "Completed Today", completedToday.ToString(),
                    "Cancelled / No Show", cancelledNoShow.ToString());
            }
            else
            {
                SetCards(
                    "Today's Appointments", todayAppointments.ToString(),
                    "Waiting Patients", waitingPatients.ToString(),
                    "Completed Today", completedToday.ToString(),
                    "Cancelled / No Show", cancelledNoShow.ToString());
            }
        }

        private int GetProviderUpcomingCount(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                @"SELECT COUNT(*)
                  FROM dbo.Appointments
                  WHERE ProviderId = @ProviderId
                  AND StartTime >= @Now
                  AND StatusId NOT IN (@Cancelled, @NoShow)",
                connection))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = _providerId;

                command.Parameters.Add(
                    "@Now", SqlDbType.DateTime).Value = DateTime.Now;

                AddCancelledStatusParameters(command);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private int GetAppointmentCount(
            SqlConnection connection,
            DashboardStatusFilter filter)
        {
            string query = @"
                SELECT COUNT(*)
                FROM dbo.Appointments
                WHERE StartTime >= @StartOfDay
                AND StartTime < @StartOfNextDay";

            switch (filter)
            {
                case DashboardStatusFilter.ActiveAppointments:
                    query += @"
                        AND StatusId NOT IN (@Cancelled, @NoShow)";
                    break;

                case DashboardStatusFilter.CheckedIn:
                    query += @"
                        AND StatusId = @CheckedIn
                        AND CheckInTime IS NOT NULL";
                    break;

                case DashboardStatusFilter.Completed:
                    query += @"
                        AND StatusId = @Completed";
                    break;

                case DashboardStatusFilter.CancelledOrNoShow:
                    query += @"
                        AND StatusId IN (@Cancelled, @NoShow)";
                    break;
            }

            if (_role == UserRole.Provider)
            {
                query += " AND ProviderId = @ProviderId";
            }

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                AddDateParameters(command);

                switch (filter)
                {
                    case DashboardStatusFilter.ActiveAppointments:
                    case DashboardStatusFilter.CancelledOrNoShow:
                        AddCancelledStatusParameters(command);
                        break;

                    case DashboardStatusFilter.CheckedIn:
                        command.Parameters.Add(
                            "@CheckedIn", SqlDbType.Int).Value =
                            (int)AppointmentStatus.CheckedIn;
                        break;

                    case DashboardStatusFilter.Completed:
                        command.Parameters.Add(
                            "@Completed", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Completed;
                        break;
                }

                if (_role == UserRole.Provider)
                {
                    command.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value =
                        _providerId;
                }

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void AddCancelledStatusParameters(SqlCommand command)
        {
            command.Parameters.Add(
                "@Cancelled", SqlDbType.Int).Value =
                (int)AppointmentStatus.Cancelled;

            command.Parameters.Add(
                "@NoShow", SqlDbType.Int).Value =
                (int)AppointmentStatus.NoShow;
        }

        private int GetScalarCount(
            SqlConnection connection,
            string query)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private decimal GetBillingToday(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                @"SELECT ISNULL(SUM(Amount), 0)
                  FROM dbo.Payments
                  WHERE PaymentDate = @Today",
                connection))
            {
                command.Parameters.Add(
                    "@Today", SqlDbType.Date).Value = DateTime.Today;

                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        private void LoadTodaySchedule(SqlConnection connection)
        {
            dgvSchedule.Rows.Clear();

            string query = @"
                SELECT
                    a.StartTime,
                    p.FullName AS PatientName,
                    u.FullName AS ProviderName,
                    s.StatusName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                INNER JOIN dbo.Users u
                    ON pr.UserId = u.UserId
                INNER JOIN dbo.AppointmentStatuses s
                    ON a.StatusId = s.StatusId
                WHERE a.StatusId NOT IN (@Cancelled, @NoShow)";

            if (_role == UserRole.Provider)
            {
                query += @"
                    AND a.ProviderId = @ProviderId
                    AND a.StartTime >= @Now";
            }
            else
            {
                query += @"
                    AND a.StartTime >= @StartOfDay
                    AND a.StartTime < @StartOfNextDay";
            }

            query += " ORDER BY a.StartTime ASC";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                AddCancelledStatusParameters(command);

                if (_role == UserRole.Provider)
                {
                    command.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value =
                        _providerId;

                    command.Parameters.Add(
                        "@Now", SqlDbType.DateTime).Value =
                        DateTime.Now;
                }
                else
                {
                    AddDateParameters(command);
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgvSchedule.Rows.Add(
                            Convert.ToDateTime(reader["StartTime"])
                                .ToString("MMM dd, yyyy hh:mm tt"),
                            reader["PatientName"].ToString(),
                            reader["ProviderName"].ToString(),
                            reader["StatusName"].ToString());
                    }
                }
            }
        }

        private void LoadWaitingPatients(SqlConnection connection)
        {
            dgvWaiting.Rows.Clear();

            string query = @"
                SELECT
                    p.FullName,
                    a.CheckInTime
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                WHERE a.StartTime >= @StartOfDay
                AND a.StartTime < @StartOfNextDay
                AND a.StatusId = @CheckedIn
                AND a.CheckInTime IS NOT NULL";

            if (_role == UserRole.Provider)
            {
                query += " AND a.ProviderId = @ProviderId";
            }

            query += " ORDER BY a.CheckInTime ASC";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                AddDateParameters(command);

                command.Parameters.Add(
                    "@CheckedIn", SqlDbType.Int).Value =
                    (int)AppointmentStatus.CheckedIn;

                if (_role == UserRole.Provider)
                {
                    command.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value =
                        _providerId;
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime checkInTime =
                            Convert.ToDateTime(reader["CheckInTime"]);

                        int minutes = Math.Max(
                            0,
                            (int)(DateTime.Now - checkInTime)
                                .TotalMinutes);

                        dgvWaiting.Rows.Add(
                            reader["FullName"].ToString(),
                            minutes + " min");
                    }
                }
            }
        }

        private void AddDateParameters(SqlCommand command)
        {
            DateTime today = DateTime.Today;

            command.Parameters.Add(
                "@StartOfDay", SqlDbType.DateTime).Value = today;

            command.Parameters.Add(
                "@StartOfNextDay", SqlDbType.DateTime).Value =
                today.AddDays(1);
        }

        private void SetCards(
            string title1, string value1,
            string title2, string value2,
            string title3, string value3,
            string title4, string value4)
        {
            statOne.Title = title1;
            statOne.Value = value1;
            statOne.Caption = "Live database data";

            statTwo.Title = title2;
            statTwo.Value = value2;
            statTwo.Caption = "Live database data";

            statThree.Title = title3;
            statThree.Value = value3;
            statThree.Caption = "Live database data";

            statFour.Title = title4;
            statFour.Value = value4;
            statFour.Caption = "Live database data";
        }
    }
}
