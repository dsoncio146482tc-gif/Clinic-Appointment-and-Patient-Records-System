
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Forms
{
    public enum BookingMode { Book, Reschedule, Request }

    public partial class frmBookAppointment : Form
    {
        private readonly BookingMode _mode;
        private readonly int _appointmentId;
        private ModernButton _selectedSlot;

        private readonly List<TimeRange> _blockedTimes = new List<TimeRange>();
        private readonly List<TimeRange> _bookedTimes = new List<TimeRange>();

        private class LookupItem
        {
            public int Id { get; set; }
            public string Display { get; set; }

            public override string ToString()
            {
                return Display;
            }
        }

        private class TimeRange
        {
            public DateTime Start { get; set; }
            public DateTime End { get; set; }
        }

        private class AvailabilityInfo
        {
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public TimeSpan? BreakStart { get; set; }
            public TimeSpan? BreakEnd { get; set; }
            public int SlotMinutes { get; set; }
        }

        public frmBookAppointment()
            : this(BookingMode.Book, 0, null)
        {
        }

        public frmBookAppointment(BookingMode mode, string currentSummary)
            : this(mode, 0, currentSummary)
        {
        }

        public frmBookAppointment(
            BookingMode mode,
            int appointmentId,
            string currentSummary)
        {
            _mode = mode;
            _appointmentId = appointmentId;

            InitializeComponent();
            ThemeHelper.Apply(this);

            flpSlots.AutoScroll = true;
            flpSlots.AutoSize = false;
            flpSlots.WrapContents = true;
            flpSlots.FlowDirection = FlowDirection.LeftToRight;

            dtpDate.MinDate = DateTime.Today;

            txtRequesterFirst.Visible = false;
            lblRequesterLast.Visible = false;
            txtRequesterLast.Visible = false;
            txtRequestContact.Visible = false;

            cmbPatient.Items.Clear();
            cmbProvider.Items.Clear();
            cmbType.Items.Clear();

            cmbPatient.Leave += delegate { ResolvePatient(); };
            cmbProvider.SelectedIndexChanged += delegate { BuildSlots(); };
            dtpDate.ValueChanged += delegate { BuildSlots(); };

            cmbType.SelectedIndexChanged += delegate
            {
                UpdateTypeInfo();
                BuildSlots();
            };

            LoadPatients();
            LoadProviders();
            LoadAppointmentTypes();

            if (cmbPatient.Items.Count > 0)
                cmbPatient.SelectedIndex = -1;

            if (cmbProvider.Items.Count > 0)
                cmbProvider.SelectedIndex = 0;

            if (cmbType.Items.Count > 0)
                cmbType.SelectedIndex = 0;

            UpdateTypeInfo();
            BuildSlots();

            if (mode == BookingMode.Reschedule)
            {
                Text = "Reschedule Appointment";
                lblTitle.Text = "Reschedule Appointment";
                lblSubtitle.Text = "Current: " + currentSummary;
                btnConfirm.Text = "Confirm Change";

                if (_appointmentId <= 0)
                {
                    MessageBox.Show(
                        "The appointment ID is missing. Please reopen rescheduling from the appointment list.",
                        "Reschedule",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    btnConfirm.Enabled = false;
                }
                else
                {
                    LoadAppointmentForReschedule();
                }
            }
            else if (mode == BookingMode.Request)
            {
                Text = "Request an Appointment";
                lblTitle.Text = "Request an Appointment";
                lblSubtitle.Text =
                    "Patient requests require an existing registered patient record.";

                lblPatient.Text = "Registered patient *";
                lblRequesterLast.Visible = false;
                txtRequesterFirst.Visible = false;
                txtRequesterLast.Visible = false;
                txtRequestContact.Visible = false;

                cmbPatient.Visible = true;
                lblDurationVal.Visible = true;
                btnConfirm.Text = "Send Request";
            }
        }

        // ---------------------------------------------------------
        // ERROR HANDLING
        // ---------------------------------------------------------

        private void ShowDatabaseError(string operation)
        {
            MessageBox.Show(
                operation + " because of a database error. Please check your connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowUnexpectedError(string operation)
        {
            MessageBox.Show(
                "An unexpected application error occurred while " +
                operation + ". Please try again.",
                "Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ---------------------------------------------------------
        // PATIENTS
        // ---------------------------------------------------------

        private void LoadPatients()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT PatientId, PatientNumber, FullName
                        FROM dbo.Patients
                        WHERE IsActive = 1
                        ORDER BY FullName;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbPatient.Items.Add(new LookupItem
                            {
                                Id = Convert.ToInt32(reader["PatientId"]),
                                Display =
                                    Convert.ToString(reader["PatientNumber"]) +
                                    "  " +
                                    Convert.ToString(reader["FullName"])
                            });
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load patients");
            }
            catch (Exception)
            {
                ShowUnexpectedError("loading patients");
            }
        }

        // ---------------------------------------------------------
        // PROVIDERS
        // ---------------------------------------------------------

        private void LoadProviders()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT p.ProviderId, u.FullName, p.Specialty
                        FROM dbo.Providers p
                        INNER JOIN dbo.Users u ON p.UserId = u.UserId
                        WHERE p.IsActive = 1
                          AND u.IsActive = 1
                        ORDER BY u.FullName;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbProvider.Items.Add(new LookupItem
                            {
                                Id = Convert.ToInt32(reader["ProviderId"]),
                                Display =
                                    Convert.ToString(reader["FullName"]) +
                                    " - " +
                                    Convert.ToString(reader["Specialty"])
                            });
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load providers");
            }
            catch (Exception)
            {
                ShowUnexpectedError("loading providers");
            }
        }

        // ---------------------------------------------------------
        // APPOINTMENT TYPES
        // ---------------------------------------------------------

        private void LoadAppointmentTypes()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT TypeId, TypeName, DurationMinutes, DefaultFee
                        FROM dbo.AppointmentTypes
                        ORDER BY TypeId;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbType.Items.Add(new LookupItem
                            {
                                Id = Convert.ToInt32(reader["TypeId"]),
                                Display = Convert.ToString(reader["TypeName"])
                            });
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load appointment types");
            }
            catch (Exception)
            {
                ShowUnexpectedError("loading appointment types");
            }
        }

        private void UpdateTypeInfo()
        {
            LookupItem selected = cmbType.SelectedItem as LookupItem;

            if (selected == null)
            {
                lblDurationVal.Text = "Select an appointment type.";
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT DurationMinutes, DefaultFee
                        FROM dbo.AppointmentTypes
                        WHERE TypeId = @TypeId;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@TypeId", SqlDbType.Int).Value = selected.Id;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblDurationVal.Text =
                                    Convert.ToInt32(reader["DurationMinutes"]) +
                                    " minutes  |  default fee ₱" +
                                    Convert.ToDecimal(reader["DefaultFee"])
                                        .ToString("N2");
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load appointment type details");
            }
            catch (Exception)
            {
                ShowUnexpectedError("loading appointment type details");
            }
        }

        private int GetSelectedDuration()
        {
            LookupItem selected = cmbType.SelectedItem as LookupItem;

            if (selected == null)
                return 0;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                const string query = @"
                    SELECT DurationMinutes
                    FROM dbo.AppointmentTypes
                    WHERE TypeId = @TypeId;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@TypeId", SqlDbType.Int).Value = selected.Id;

                    object result = command.ExecuteScalar();

                    return result == null || result == DBNull.Value
                        ? 0
                        : Convert.ToInt32(result);
                }
            }
        }

        private int GetDayOfWeekNumber(DateTime date)
        {
            // Monday = 1, Tuesday = 2, ..., Sunday = 7.
            return ((int)date.DayOfWeek + 6) % 7 + 1;
        }

        // ---------------------------------------------------------
        // AVAILABLE TIME SLOTS
        // ---------------------------------------------------------

        private void BuildSlots()
        {
            _selectedSlot = null;
            _blockedTimes.Clear();
            _bookedTimes.Clear();

            flpSlots.SuspendLayout();

            try
            {
                flpSlots.Controls.Clear();
                flpSlots.AutoScrollPosition =
                    new System.Drawing.Point(0, 0);

                LookupItem provider =
                    cmbProvider.SelectedItem as LookupItem;

                if (provider == null || cmbType.SelectedItem == null)
                    return;

                int duration = GetSelectedDuration();

                if (duration <= 0)
                    return;

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int dayNumber =
                        GetDayOfWeekNumber(dtpDate.Value.Date);

                    AvailabilityInfo availability = null;

                    const string availabilityQuery = @"
                        SELECT TOP 1
                            StartTime,
                            EndTime,
                            BreakStart,
                            BreakEnd,
                            SlotMinutes
                        FROM dbo.ProviderAvailability
                        WHERE ProviderId = @ProviderId
                          AND DayOfWeek = @DayOfWeek;";

                    using (SqlCommand command =
                        new SqlCommand(availabilityQuery, connection))
                    {
                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value = provider.Id;

                        command.Parameters.Add(
                            "@DayOfWeek", SqlDbType.TinyInt).Value =
                            dayNumber;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                availability = new AvailabilityInfo
                                {
                                    StartTime = (TimeSpan)reader["StartTime"],
                                    EndTime = (TimeSpan)reader["EndTime"],
                                    BreakStart =
                                        reader["BreakStart"] == DBNull.Value
                                            ? (TimeSpan?)null
                                            : (TimeSpan)reader["BreakStart"],
                                    BreakEnd =
                                        reader["BreakEnd"] == DBNull.Value
                                            ? (TimeSpan?)null
                                            : (TimeSpan)reader["BreakEnd"],
                                    SlotMinutes =
                                        Convert.ToInt32(reader["SlotMinutes"])
                                };
                            }
                        }
                    }

                    if (availability == null ||
                        availability.SlotMinutes <= 0)
                    {
                        AddUnavailableMessage(
                            "No working schedule for this day.");
                        return;
                    }

                    DateTime dayStart = dtpDate.Value.Date;
                    DateTime dayEnd = dayStart.AddDays(1);

                    LoadTimeRanges(
                        connection,
                        _blockedTimes,
                        @"
                        SELECT StartTime, EndTime
                        FROM dbo.ProviderBlockedTime
                        WHERE ProviderId = @ProviderId
                          AND StartTime < @DayEnd
                          AND EndTime > @DayStart;",
                        provider.Id,
                        dayStart,
                        dayEnd,
                        false);

                    LoadTimeRanges(
                        connection,
                        _bookedTimes,
                        @"
                        SELECT StartTime, EndTime
                        FROM dbo.Appointments
                        WHERE ProviderId = @ProviderId
                          AND StatusId IN (
                              @Requested,
                              @Confirmed,
                              @CheckedIn,
                              @InProgress
                          )
                          AND StartTime < @DayEnd
                          AND EndTime > @DayStart
                          AND AppointmentId <> @AppointmentId;",
                        provider.Id,
                        dayStart,
                        dayEnd,
                        true);

                    DateTime workStart =
                        dayStart.Add(availability.StartTime);

                    DateTime workEnd =
                        dayStart.Add(availability.EndTime);

                    for (DateTime slotStart = workStart;
                         slotStart.AddMinutes(duration) <= workEnd;
                         slotStart = slotStart.AddMinutes(
                             availability.SlotMinutes))
                    {
                        DateTime slotEnd =
                            slotStart.AddMinutes(duration);

                        bool available = true;

                        if (slotStart <= DateTime.Now)
                            available = false;

                        if (available &&
                            availability.BreakStart.HasValue &&
                            availability.BreakEnd.HasValue)
                        {
                            DateTime breakStart =
                                dayStart.Add(
                                    availability.BreakStart.Value);

                            DateTime breakEnd =
                                dayStart.Add(
                                    availability.BreakEnd.Value);

                            if (slotStart < breakEnd &&
                                slotEnd > breakStart)
                            {
                                available = false;
                            }
                        }

                        if (available &&
                            OverlapsAny(
                                slotStart, slotEnd, _blockedTimes))
                        {
                            available = false;
                        }

                        if (available &&
                            OverlapsAny(
                                slotStart, slotEnd, _bookedTimes))
                        {
                            available = false;
                        }

                        AddSlot(slotStart, available);
                    }

                    if (flpSlots.Controls.Count == 0)
                    {
                        AddUnavailableMessage(
                            "No available slots for this date.");
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load available time slots");
            }
            catch (Exception)
            {
                ShowUnexpectedError("loading available time slots");
            }
            finally
            {
                flpSlots.ResumeLayout(true);
            }
        }

        private void LoadTimeRanges(
            SqlConnection connection,
            List<TimeRange> destination,
            string query,
            int providerId,
            DateTime dayStart,
            DateTime dayEnd,
            bool excludeCurrentAppointment)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                command.Parameters.Add(
                    "@DayStart", SqlDbType.DateTime2).Value = dayStart;

                command.Parameters.Add(
                    "@DayEnd", SqlDbType.DateTime2).Value = dayEnd;

                if (excludeCurrentAppointment)
                {
                    command.Parameters.Add(
                        "@AppointmentId", SqlDbType.Int).Value =
                        _appointmentId;

                    command.Parameters.Add(
                        "@Requested", SqlDbType.Int).Value =
                        (int)AppointmentStatus.Requested;

                    command.Parameters.Add(
                        "@Confirmed", SqlDbType.Int).Value =
                        (int)AppointmentStatus.Confirmed;

                    command.Parameters.Add(
                        "@CheckedIn", SqlDbType.Int).Value =
                        (int)AppointmentStatus.CheckedIn;

                    command.Parameters.Add(
                        "@InProgress", SqlDbType.Int).Value =
                        (int)AppointmentStatus.InProgress;
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        destination.Add(new TimeRange
                        {
                            Start = Convert.ToDateTime(
                                reader["StartTime"]),
                            End = Convert.ToDateTime(
                                reader["EndTime"])
                        });
                    }
                }
            }
        }

        private bool OverlapsAny(
            DateTime start,
            DateTime end,
            List<TimeRange> ranges)
        {
            foreach (TimeRange range in ranges)
            {
                if (start < range.End && end > range.Start)
                    return true;
            }

            return false;
        }

        private void AddSlot(DateTime start, bool available)
        {
            ModernButton slot = new ModernButton();

            slot.Text = start.ToString("hh:mm tt");
            slot.Kind = ButtonKind.Secondary;
            slot.Size = new System.Drawing.Size(96, 34);
            slot.Margin = new Padding(0, 0, 8, 8);
            slot.Enabled = available;
            slot.Tag = start;

            slot.Click += Slot_Click;

            flpSlots.Controls.Add(slot);
        }

        private void AddUnavailableMessage(string message)
        {
            Label label = new Label();

            label.AutoSize = true;
            label.Text = message;
            label.ForeColor = System.Drawing.Color.Gray;
            label.Margin = new Padding(3, 8, 3, 3);

            flpSlots.Controls.Add(label);
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            if (_selectedSlot != null)
                _selectedSlot.Kind = ButtonKind.Secondary;

            _selectedSlot = (ModernButton)sender;
            _selectedSlot.Kind = ButtonKind.Primary;
        }

        // ---------------------------------------------------------
        // PATIENT SELECTION
        // ---------------------------------------------------------

        private bool ResolvePatient()
        {
            if (cmbPatient.SelectedItem is LookupItem)
                return true;

            string typed = cmbPatient.Text.Trim();

            if (typed.Length == 0)
                return false;

            foreach (LookupItem item in cmbPatient.Items)
            {
                if (item.Display.StartsWith(
                    typed,
                    StringComparison.OrdinalIgnoreCase))
                {
                    cmbPatient.SelectedItem = item;
                    return true;
                }
            }

            return false;
        }

        // ---------------------------------------------------------
        // RESCHEDULING
        // ---------------------------------------------------------

        private void LoadAppointmentForReschedule()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT
                            PatientId,
                            ProviderId,
                            TypeId,
                            StartTime,
                            ReasonForVisit
                        FROM dbo.Appointments
                        WHERE AppointmentId = @AppointmentId
                          AND StatusId IN (@Requested, @Confirmed);";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@AppointmentId", SqlDbType.Int).Value =
                            _appointmentId;

                        command.Parameters.Add(
                            "@Requested", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Requested;

                        command.Parameters.Add(
                            "@Confirmed", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Confirmed;

                        int patientId;
                        int providerId;
                        int typeId;
                        DateTime start;
                        string reason;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "This appointment cannot be rescheduled.",
                                    "Reschedule",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                btnConfirm.Enabled = false;
                                return;
                            }

                            patientId =
                                Convert.ToInt32(reader["PatientId"]);

                            providerId =
                                Convert.ToInt32(reader["ProviderId"]);

                            typeId =
                                Convert.ToInt32(reader["TypeId"]);

                            start =
                                Convert.ToDateTime(reader["StartTime"]);

                            reason =
                                reader["ReasonForVisit"] == DBNull.Value
                                    ? ""
                                    : Convert.ToString(
                                        reader["ReasonForVisit"]);
                        }

                        SelectLookupItem(cmbPatient, patientId);
                        SelectLookupItem(cmbProvider, providerId);
                        SelectLookupItem(cmbType, typeId);

                        if (start.Date >= dtpDate.MinDate.Date)
                            dtpDate.Value = start.Date;

                        txtReason.Text = reason;

                        UpdateTypeInfo();
                        BuildSlots();

                        foreach (Control control in flpSlots.Controls)
                        {
                            ModernButton slot =
                                control as ModernButton;

                            if (slot != null &&
                                slot.Tag is DateTime &&
                                ((DateTime)slot.Tag).TimeOfDay ==
                                start.TimeOfDay)
                            {
                                Slot_Click(slot, EventArgs.Empty);
                                break;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load the appointment for rescheduling");
            }
            catch (Exception)
            {
                ShowUnexpectedError(
                    "loading the appointment for rescheduling");
            }
        }

        private void SelectLookupItem(ComboBox combo, int id)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                LookupItem item =
                    combo.Items[i] as LookupItem;

                if (item != null && item.Id == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        // ---------------------------------------------------------
        // VALIDATION
        // ---------------------------------------------------------

        private bool ValidateSelection()
        {
            if (!ResolvePatient())
            {
                MessageBox.Show(
                    "Please select an active registered patient.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbPatient.Focus();
                return false;
            }

            if (!(cmbProvider.SelectedItem is LookupItem))
            {
                MessageBox.Show(
                    "Please select a provider.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!(cmbType.SelectedItem is LookupItem))
            {
                MessageBox.Show(
                    "Please select an appointment type.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (_selectedSlot == null)
            {
                MessageBox.Show(
                    "Please select an available time slot.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (txtReason.Text.Trim().Length > 300)
            {
                MessageBox.Show(
                    "Reason for visit cannot exceed 300 characters.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // RECHECK SLOT AVAILABILITY
        // ---------------------------------------------------------

        private bool ValidateSlotAgain(
            SqlConnection connection,
            SqlTransaction transaction,
            int providerId,
            DateTime start,
            DateTime end)
        {
            int dayNumber = GetDayOfWeekNumber(start.Date);

            const string scheduleQuery = @"
                SELECT StartTime, EndTime, BreakStart, BreakEnd
                FROM dbo.ProviderAvailability
                WHERE ProviderId = @ProviderId
                  AND DayOfWeek = @DayOfWeek;";

            using (SqlCommand command =
                new SqlCommand(scheduleQuery, connection, transaction))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                command.Parameters.Add(
                    "@DayOfWeek", SqlDbType.TinyInt).Value = dayNumber;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    DateTime workStart =
                        start.Date.Add((TimeSpan)reader["StartTime"]);

                    DateTime workEnd =
                        start.Date.Add((TimeSpan)reader["EndTime"]);

                    if (start < workStart || end > workEnd)
                        return false;

                    if (reader["BreakStart"] != DBNull.Value &&
                        reader["BreakEnd"] != DBNull.Value)
                    {
                        DateTime breakStart =
                            start.Date.Add((TimeSpan)reader["BreakStart"]);

                        DateTime breakEnd =
                            start.Date.Add((TimeSpan)reader["BreakEnd"]);

                        if (start < breakEnd && end > breakStart)
                            return false;
                    }
                }
            }

            const string blockedQuery = @"
                SELECT COUNT(*)
                FROM dbo.ProviderBlockedTime
                WHERE ProviderId = @ProviderId
                  AND StartTime < @EndTime
                  AND EndTime > @StartTime;";

            using (SqlCommand command =
                new SqlCommand(blockedQuery, connection, transaction))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                command.Parameters.Add(
                    "@StartTime", SqlDbType.DateTime2).Value = start;

                command.Parameters.Add(
                    "@EndTime", SqlDbType.DateTime2).Value = end;

                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    return false;
            }

            const string bookedQuery = @"
                SELECT COUNT(*)
                FROM dbo.Appointments
                WHERE ProviderId = @ProviderId
                  AND StatusId IN (
                      @Requested,
                      @Confirmed,
                      @CheckedIn,
                      @InProgress
                  )
                  AND StartTime < @EndTime
                  AND EndTime > @StartTime
                  AND AppointmentId <> @AppointmentId;";

            using (SqlCommand command =
                new SqlCommand(bookedQuery, connection, transaction))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                command.Parameters.Add(
                    "@StartTime", SqlDbType.DateTime2).Value = start;

                command.Parameters.Add(
                    "@EndTime", SqlDbType.DateTime2).Value = end;

                command.Parameters.Add(
                    "@AppointmentId", SqlDbType.Int).Value =
                    _appointmentId;

                command.Parameters.Add(
                    "@Requested", SqlDbType.Int).Value =
                    (int)AppointmentStatus.Requested;

                command.Parameters.Add(
                    "@Confirmed", SqlDbType.Int).Value =
                    (int)AppointmentStatus.Confirmed;

                command.Parameters.Add(
                    "@CheckedIn", SqlDbType.Int).Value =
                    (int)AppointmentStatus.CheckedIn;

                command.Parameters.Add(
                    "@InProgress", SqlDbType.Int).Value =
                    (int)AppointmentStatus.InProgress;

                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // SAVE APPOINTMENT
        // ---------------------------------------------------------

        private void SaveAppointment()
        {
            if (!ValidateSelection())
                return;

            LookupItem patient =
                (LookupItem)cmbPatient.SelectedItem;

            LookupItem provider =
                (LookupItem)cmbProvider.SelectedItem;

            LookupItem type =
                (LookupItem)cmbType.SelectedItem;

            DateTime start = (DateTime)_selectedSlot.Tag;

            int duration;

            try
            {
                duration = GetSelectedDuration();
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to retrieve the appointment duration");
                return;
            }
            catch (Exception)
            {
                ShowUnexpectedError(
                    "retrieving the appointment duration");
                return;
            }

            if (duration <= 0)
            {
                MessageBox.Show(
                    "The selected appointment type has an invalid duration.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime end = start.AddMinutes(duration);

            if (start <= DateTime.Now)
            {
                MessageBox.Show(
                    "Please select a future appointment time.",
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                BuildSlots();
                return;
            }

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
                            const string patientQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Patients
                                WHERE PatientId = @PatientId
                                  AND IsActive = 1;";

                            using (SqlCommand command =
                                new SqlCommand(
                                    patientQuery,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@PatientId", SqlDbType.Int).Value =
                                    patient.Id;

                                if (Convert.ToInt32(
                                    command.ExecuteScalar()) == 0)
                                {
                                    throw new InvalidOperationException(
                                        "The selected patient is no longer active.");
                                }
                            }

                            const string providerQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Providers p
                                INNER JOIN dbo.Users u
                                    ON p.UserId = u.UserId
                                WHERE p.ProviderId = @ProviderId
                                  AND p.IsActive = 1
                                  AND u.IsActive = 1;";

                            using (SqlCommand command =
                                new SqlCommand(
                                    providerQuery,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@ProviderId", SqlDbType.Int).Value =
                                    provider.Id;

                                if (Convert.ToInt32(
                                    command.ExecuteScalar()) == 0)
                                {
                                    throw new InvalidOperationException(
                                        "The selected provider is no longer active.");
                                }
                            }

                            if (!ValidateSlotAgain(
                                connection,
                                transaction,
                                provider.Id,
                                start,
                                end))
                            {
                                throw new InvalidOperationException(
                                    "This time slot is no longer available. Please choose another slot.");
                            }

                            if (_mode == BookingMode.Reschedule)
                            {
                                const string updateQuery = @"
                                    UPDATE dbo.Appointments
                                    SET PatientId = @PatientId,
                                        ProviderId = @ProviderId,
                                        TypeId = @TypeId,
                                        StartTime = @StartTime,
                                        EndTime = @EndTime,
                                        ReasonForVisit = @Reason
                                    WHERE AppointmentId = @AppointmentId
                                      AND StatusId IN (
                                          @Requested,
                                          @Confirmed
                                      );";

                                using (SqlCommand command =
                                    new SqlCommand(
                                        updateQuery,
                                        connection,
                                        transaction))
                                {
                                    AddAppointmentParameters(
                                        command,
                                        patient.Id,
                                        provider.Id,
                                        type.Id,
                                        start,
                                        end);

                                    command.Parameters.Add(
                                        "@AppointmentId", SqlDbType.Int).Value =
                                        _appointmentId;

                                    command.Parameters.Add(
                                        "@Requested", SqlDbType.Int).Value =
                                        (int)AppointmentStatus.Requested;

                                    command.Parameters.Add(
                                        "@Confirmed", SqlDbType.Int).Value =
                                        (int)AppointmentStatus.Confirmed;

                                    if (command.ExecuteNonQuery() == 0)
                                    {
                                        throw new InvalidOperationException(
                                            "The appointment could not be updated. It may no longer be eligible for rescheduling.");
                                    }
                                }
                            }
                            else
                            {
                                const string insertQuery = @"
                                    INSERT INTO dbo.Appointments
                                    (
                                        PatientId,
                                        ProviderId,
                                        TypeId,
                                        StatusId,
                                        StartTime,
                                        EndTime,
                                        ReasonForVisit,
                                        CreatedByUserId
                                    )
                                    VALUES
                                    (
                                        @PatientId,
                                        @ProviderId,
                                        @TypeId,
                                        @StatusId,
                                        @StartTime,
                                        @EndTime,
                                        @Reason,
                                        @CreatedByUserId
                                    );";

                                using (SqlCommand command =
                                    new SqlCommand(
                                        insertQuery,
                                        connection,
                                        transaction))
                                {
                                    AddAppointmentParameters(
                                        command,
                                        patient.Id,
                                        provider.Id,
                                        type.Id,
                                        start,
                                        end);

                                    command.Parameters.Add(
                                        "@StatusId", SqlDbType.Int).Value =
                                        (int)(_mode == BookingMode.Request
                                            ? AppointmentStatus.Requested
                                            : AppointmentStatus.Confirmed);

                                    SqlParameter createdBy =
                                        command.Parameters.Add(
                                            "@CreatedByUserId",
                                            SqlDbType.Int);

                                    createdBy.Value =
                                        UiSession.UserId > 0
                                            ? (object)UiSession.UserId
                                            : DBNull.Value;

                                    command.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            // Preserve the original exception if rollback fails.
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                                // The original operation error will be handled
                                // by the outer exception handler.
                            }

                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    _mode == BookingMode.Reschedule
                        ? "Appointment successfully rescheduled."
                        : _mode == BookingMode.Request
                            ? "Appointment request successfully submitted."
                            : "Appointment successfully booked and confirmed.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to save the appointment");
                BuildSlots();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                BuildSlots();
            }
            catch (Exception)
            {
                ShowUnexpectedError("saving the appointment");
                BuildSlots();
            }
        }

        private void AddAppointmentParameters(
            SqlCommand command,
            int patientId,
            int providerId,
            int typeId,
            DateTime start,
            DateTime end)
        {
            command.Parameters.Add(
                "@PatientId", SqlDbType.Int).Value = patientId;

            command.Parameters.Add(
                "@ProviderId", SqlDbType.Int).Value = providerId;

            command.Parameters.Add(
                "@TypeId", SqlDbType.Int).Value = typeId;

            command.Parameters.Add(
                "@StartTime", SqlDbType.DateTime2).Value = start;

            command.Parameters.Add(
                "@EndTime", SqlDbType.DateTime2).Value = end;

            command.Parameters.Add(
                "@Reason", SqlDbType.NVarChar, 300).Value =
                string.IsNullOrWhiteSpace(txtReason.Text)
                    ? (object)DBNull.Value
                    : txtReason.Text.Trim();
        }

        // ---------------------------------------------------------
        // BUTTON EVENTS
        // ---------------------------------------------------------

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            SaveAppointment();
        }
    }
}
