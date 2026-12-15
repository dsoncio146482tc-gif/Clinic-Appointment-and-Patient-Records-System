
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Receptionist: Today's Schedule, check-in and no-show.
    /// Provider: My Schedule, upcoming appointments and block time.
    /// </summary>
    public partial class ucTodaySchedule : BasePage
    {
        private readonly bool _isProvider;

        public ucTodaySchedule() : this(UserRole.Receptionist)
        {
        }

        public ucTodaySchedule(UserRole role)
        {
            _isProvider = role == UserRole.Provider;

            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = _isProvider ? "My Schedule" : "Today's Schedule";
            PageBreadcrumb = "Home  /  " + PageTitle;

            lblScheduleTitle.Text = _isProvider
                ? "My Upcoming Schedule"
                : "Today's Schedule - " +
                  DateTime.Today.ToString("MMMM d, yyyy");

            dgvSchedule.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;

            dgvQueue.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvQueue.MultiSelect = false;
            dgvQueue.ReadOnly = true;
            dgvQueue.AllowUserToAddRows = false;

            ThemeHelper.EnableStatusColors(
                dgvSchedule, "colStatus");

            if (_isProvider)
            {
                colProvider.Visible = false;
                btnCheckIn.Visible = false;
                btnNoShow.Visible = false;
            }
            else
            {
                btnStartVisit.Visible = false;
                btnBlockTime.Visible = false;
            }

            Load += ucTodaySchedule_Load;
        }

        private void ucTodaySchedule_Load(object sender, EventArgs e)
        {
            LoadSchedule();
            LoadWaitingQueue();
        }

        // ==========================================
        // ERROR HANDLING
        // ==========================================

        private void ShowDatabaseError(string message, string title)
        {
            MessageBox.Show(
                message + "\n\nPlease check the database connection and try again.",
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowApplicationError(string message, string title)
        {
            MessageBox.Show(
                message + "\n\nAn unexpected application error occurred.",
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ==========================================
        // LOAD MY SCHEDULE / TODAY'S SCHEDULE
        // ==========================================

        private void LoadSchedule()
        {
            try
            {
                dgvSchedule.Rows.Clear();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            a.AppointmentId,
                            a.StartTime,
                            p.FullName AS PatientName,
                            u.FullName AS ProviderName,
                            t.TypeName,
                            s.StatusName,
                            a.CheckInTime
                        FROM dbo.Appointments a
                        INNER JOIN dbo.Patients p
                            ON a.PatientId = p.PatientId
                        INNER JOIN dbo.Providers pr
                            ON a.ProviderId = pr.ProviderId
                        INNER JOIN dbo.Users u
                            ON pr.UserId = u.UserId
                        INNER JOIN dbo.AppointmentTypes t
                            ON a.TypeId = t.TypeId
                        INNER JOIN dbo.AppointmentStatuses s
                            ON a.StatusId = s.StatusId
                        WHERE a.StatusId NOT IN
                        (
                            @Cancelled,
                            @NoShow
                        )
                        AND
                        (
                            (
                                @IsProvider = 0
                                AND a.StartTime >= @Today
                                AND a.StartTime < @Tomorrow
                            )
                            OR
                            (
                                @IsProvider = 1
                                AND a.StartTime >= @Now
                                AND pr.UserId = @UserId
                                AND pr.IsActive = 1
                                AND u.IsActive = 1
                            )
                        )
                        ORDER BY a.StartTime ASC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Cancelled", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Cancelled;

                        command.Parameters.Add(
                            "@NoShow", SqlDbType.Int).Value =
                            (int)AppointmentStatus.NoShow;

                        command.Parameters.Add(
                            "@IsProvider", SqlDbType.Bit).Value =
                            _isProvider;

                        command.Parameters.Add(
                            "@Today", SqlDbType.DateTime).Value =
                            DateTime.Today;

                        command.Parameters.Add(
                            "@Tomorrow", SqlDbType.DateTime).Value =
                            DateTime.Today.AddDays(1);

                        command.Parameters.Add(
                            "@Now", SqlDbType.DateTime).Value =
                            DateTime.Now;

                        command.Parameters.Add(
                            "@UserId", SqlDbType.Int).Value =
                            UiSession.UserId;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int appointmentId =
                                    Convert.ToInt32(reader["AppointmentId"]);

                                DateTime start =
                                    Convert.ToDateTime(reader["StartTime"]);

                                string patient =
                                    Convert.ToString(reader["PatientName"]);

                                string provider =
                                    Convert.ToString(reader["ProviderName"]);

                                string type =
                                    Convert.ToString(reader["TypeName"]);

                                string status =
                                    Convert.ToString(reader["StatusName"]);

                                string arrival = "";

                                if (reader["CheckInTime"] != DBNull.Value)
                                {
                                    arrival = Convert.ToDateTime(
                                        reader["CheckInTime"])
                                        .ToString("hh:mm tt");
                                }

                                int index = dgvSchedule.Rows.Add(
                                    start.ToString("MMM dd, yyyy hh:mm tt"),
                                    patient,
                                    provider,
                                    type,
                                    status,
                                    arrival
                                );

                                dgvSchedule.Rows[index].Tag =
                                    appointmentId;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not load the schedule.",
                    "Schedule Error");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not load the schedule.",
                    "Schedule Error");
            }
        }

        // ==========================================
        // WAITING QUEUE
        // ==========================================

        private void LoadWaitingQueue()
        {
            try
            {
                dgvQueue.Rows.Clear();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            p.FullName AS PatientName,
                            a.CheckInTime
                        FROM dbo.Appointments a
                        INNER JOIN dbo.Patients p
                            ON a.PatientId = p.PatientId
                        INNER JOIN dbo.Providers pr
                            ON a.ProviderId = pr.ProviderId
                        WHERE a.StatusId = @CheckedIn
                          AND a.CheckInTime IS NOT NULL
                          AND a.StartTime >= @Today
                          AND a.StartTime < @Tomorrow
                          AND
                          (
                              @IsProvider = 0
                              OR pr.UserId = @UserId
                          )
                        ORDER BY a.CheckInTime ASC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@CheckedIn", SqlDbType.Int).Value =
                            (int)AppointmentStatus.CheckedIn;

                        command.Parameters.Add(
                            "@Today", SqlDbType.DateTime).Value =
                            DateTime.Today;

                        command.Parameters.Add(
                            "@Tomorrow", SqlDbType.DateTime).Value =
                            DateTime.Today.AddDays(1);

                        command.Parameters.Add(
                            "@IsProvider", SqlDbType.Bit).Value =
                            _isProvider;

                        command.Parameters.Add(
                            "@UserId", SqlDbType.Int).Value =
                            UiSession.UserId;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            int order = 1;

                            while (reader.Read())
                            {
                                string patient =
                                    Convert.ToString(reader["PatientName"]);

                                DateTime checkIn =
                                    Convert.ToDateTime(reader["CheckInTime"]);

                                int minutes = Math.Max(
                                    0,
                                    (int)(DateTime.Now - checkIn).TotalMinutes);

                                dgvQueue.Rows.Add(
                                    order.ToString(),
                                    patient,
                                    minutes + " min"
                                );

                                order++;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not load the waiting queue.",
                    "Queue Error");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not load the waiting queue.",
                    "Queue Error");
            }
        }

        // ==========================================
        // SELECT APPOINTMENT
        // ==========================================

        private bool NeedSelection(out DataGridViewRow row)
        {
            row = GridHelper.Selected(dgvSchedule);

            if (row == null || row.Tag == null)
            {
                MessageBox.Show(
                    "Please select an appointment first.",
                    PageTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            return true;
        }

        // ==========================================
        // UPDATE APPOINTMENT STATUS
        // ==========================================

        private void UpdateAppointmentStatus(
            int appointmentId,
            AppointmentStatus newStatus,
            AppointmentStatus? requiredStatus,
            bool setCheckInTime)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE dbo.Appointments
                    SET StatusId = @NewStatus";

                if (setCheckInTime)
                {
                    query += ", CheckInTime = SYSDATETIME()";
                }

                query += @"
                    WHERE AppointmentId = @AppointmentId";

                if (requiredStatus.HasValue)
                {
                    query += " AND StatusId = @RequiredStatus";
                }

                if (_isProvider)
                {
                    query += @"
                        AND ProviderId IN
                        (
                            SELECT ProviderId
                            FROM dbo.Providers
                            WHERE UserId = @UserId
                              AND IsActive = 1
                        )";
                }

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@NewStatus", SqlDbType.Int).Value =
                        (int)newStatus;

                    command.Parameters.Add(
                        "@AppointmentId", SqlDbType.Int).Value =
                        appointmentId;

                    if (requiredStatus.HasValue)
                    {
                        command.Parameters.Add(
                            "@RequiredStatus", SqlDbType.Int).Value =
                            (int)requiredStatus.Value;
                    }

                    if (_isProvider)
                    {
                        command.Parameters.Add(
                            "@UserId", SqlDbType.Int).Value =
                            UiSession.UserId;
                    }

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                    {
                        throw new InvalidOperationException(
                            "The appointment could not be updated. " +
                            "Its status may have changed, or you may " +
                            "not have permission to update it.");
                    }
                }
            }
        }

        // ==========================================
        // RECEPTIONIST: CHECK IN
        // ==========================================

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;

            if (!NeedSelection(out row))
                return;

            if (GridHelper.Cell(row, 4) != "Confirmed")
            {
                MessageBox.Show(
                    "Only a Confirmed appointment can be checked in.",
                    "Check In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                int appointmentId = Convert.ToInt32(row.Tag);

                UpdateAppointmentStatus(
                    appointmentId,
                    AppointmentStatus.CheckedIn,
                    AppointmentStatus.Confirmed,
                    true);

                LoadSchedule();
                LoadWaitingQueue();

                MessageBox.Show(
                    "Patient checked in successfully.",
                    "Check In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not check in the patient.",
                    "Check In Error");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Check In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not check in the patient.",
                    "Check In Error");
            }
        }

        // ==========================================
        // RECEPTIONIST: NO SHOW
        // ==========================================

        private void btnNoShow_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;

            if (!NeedSelection(out row))
                return;

            if (GridHelper.Cell(row, 4) != "Confirmed")
            {
                MessageBox.Show(
                    "Only a Confirmed appointment can be marked as No Show.",
                    "No Show",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string patientName = GridHelper.Cell(row, 1);

            if (MessageBox.Show(
                "Mark " + patientName + " as No Show?",
                "No Show",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int appointmentId = Convert.ToInt32(row.Tag);

                UpdateAppointmentStatus(
                    appointmentId,
                    AppointmentStatus.NoShow,
                    AppointmentStatus.Confirmed,
                    false);

                LoadSchedule();
                LoadWaitingQueue();

                MessageBox.Show(
                    "Appointment marked as No Show.",
                    "No Show",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not update the appointment.",
                    "No Show Error");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No Show",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not update the appointment.",
                    "No Show Error");
            }
        }

        // ==========================================
        // PROVIDER: BLOCK TIME
        // ==========================================

        private void btnBlockTime_Click(object sender, EventArgs e)
        {
            using (frmBlockTime form = new frmBlockTime())
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    LoadSchedule();
                }
            }
        }

        // ==========================================
        // PROVIDER: START VISIT
        // ==========================================

        private void btnStartVisit_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;

            if (!NeedSelection(out row))
                return;

            if (GridHelper.Cell(row, 4) != "Checked In")
            {
                MessageBox.Show(
                    "A visit can only be started for a patient who is Checked In.",
                    "Start Visit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                int appointmentId = Convert.ToInt32(row.Tag);

                UpdateAppointmentStatus(
                    appointmentId,
                    AppointmentStatus.InProgress,
                    AppointmentStatus.CheckedIn,
                    false);

                LoadSchedule();
                LoadWaitingQueue();

                MessageBox.Show(
                    "Visit started. Continue the note under Visit Records.",
                    "Start Visit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not start the visit.",
                    "Start Visit Error");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Start Visit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not start the visit.",
                    "Start Visit Error");
            }
        }
    }
}
