
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Pages
{
    public partial class ucAppointments : BasePage
    {
        private DataTable appointmentsTable;

        public ucAppointments()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Appointments";
            PageBreadcrumb = "Home  /  Appointments";

            dgvAppointments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.MultiSelect = false;

            cmbProvider.Items.Clear();
            cmbProvider.Items.Add("All providers");
            cmbProvider.SelectedIndex = 0;

            cmbStatus.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbProvider.SelectedIndexChanged += delegate { ApplyFilters(); };
            cmbStatus.SelectedIndexChanged += delegate { ApplyFilters(); };

            Load += delegate
            {
                LoadProviders();
                LoadAppointments();
            };

            ThemeHelper.EnableStatusColors(dgvAppointments, "colStatus");
        }

        // ---------------------------------------------------------
        // LOAD PROVIDERS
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
                        SELECT u.FullName
                        FROM dbo.Providers p
                        INNER JOIN dbo.Users u
                            ON p.UserId = u.UserId
                        WHERE p.IsActive = 1
                          AND u.IsActive = 1
                        ORDER BY u.FullName;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbProvider.Items.Add(
                                Convert.ToString(reader["FullName"]));
                        }
                    }
                }

                cmbProvider.SelectedIndex = 0;
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load providers because the database could not be accessed.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while loading providers.");
            }
        }

        // ---------------------------------------------------------
        // LOAD APPOINTMENTS
        // ---------------------------------------------------------

        private void LoadAppointments()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        SELECT
                            a.AppointmentId,
                            a.PatientId,
                            a.ProviderId,
                            a.TypeId,
                            a.StatusId,
                            a.StartTime,
                            a.EndTime,
                            a.ReasonForVisit,
                            p.PatientNumber,
                            p.FullName AS PatientName,
                            u.FullName AS ProviderName,
                            t.TypeName,
                            s.StatusName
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
                        ORDER BY a.StartTime DESC;";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable newTable = new DataTable();
                        adapter.Fill(newTable);

                        appointmentsTable = newTable;
                    }
                }

                ApplyFilters();
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to load appointments because the database could not be accessed.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while loading appointments.");
            }
        }

        // ---------------------------------------------------------
        // FILTER APPOINTMENTS
        // ---------------------------------------------------------

        private void ApplyFilters()
        {
            if (appointmentsTable == null)
                return;

            dgvAppointments.Rows.Clear();

            string search =
                txtSearch.Text.Trim().ToLowerInvariant();

            string provider = cmbProvider.SelectedIndex > 0
                ? cmbProvider.Text
                : "";

            string status = cmbStatus.SelectedIndex > 0
                ? cmbStatus.Text
                : "";

            int shown = 0;

            foreach (DataRow record in appointmentsTable.Rows)
            {
                string patientName =
                    Convert.ToString(record["PatientName"]);

                string patientNumber =
                    Convert.ToString(record["PatientNumber"]);

                string providerName =
                    Convert.ToString(record["ProviderName"]);

                string statusName =
                    Convert.ToString(record["StatusName"]);

                if (search.Length > 0 &&
                    !patientName.ToLowerInvariant().Contains(search) &&
                    !patientNumber.ToLowerInvariant().Contains(search) &&
                    !providerName.ToLowerInvariant().Contains(search))
                {
                    continue;
                }

                if (provider.Length > 0 &&
                    providerName != provider)
                    continue;

                if (status.Length > 0 &&
                    statusName != status)
                    continue;

                DateTime start =
                    Convert.ToDateTime(record["StartTime"]);

                DateTime end =
                    Convert.ToDateTime(record["EndTime"]);

                int rowIndex = dgvAppointments.Rows.Add(
                    start.ToString("MMM dd, yyyy"),
                    start.ToString("hh:mm tt"),
                    end.ToString("hh:mm tt"),
                    patientNumber + " - " + patientName,
                    providerName,
                    Convert.ToString(record["TypeName"]),
                    statusName);

                dgvAppointments.Rows[rowIndex].Tag =
                    Convert.ToInt32(record["AppointmentId"]);

                shown++;
            }

            lblCount.Text = shown + " appointment(s)";
        }

        // ---------------------------------------------------------
        // SELECTION HELPERS
        // ---------------------------------------------------------

        private DataGridViewRow NeedSelection(string title)
        {
            DataGridViewRow row = dgvAppointments.CurrentRow;

            if (row == null || row.IsNewRow)
            {
                MessageBox.Show(
                    "Please select an appointment first.",
                    title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return row;
        }

        private int GetSelectedAppointmentId(DataGridViewRow row)
        {
            if (row == null || row.Tag == null)
                return 0;

            return Convert.ToInt32(row.Tag);
        }

        private string GetSelectedStatus(DataGridViewRow row)
        {
            return Convert.ToString(
                row.Cells["colStatus"].Value);
        }

        // ---------------------------------------------------------
        // NEW APPOINTMENT
        // ---------------------------------------------------------

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var form =
                new frmBookAppointment(BookingMode.Book, null))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadAppointments();
            }
        }

        // ---------------------------------------------------------
        // CONFIRM APPOINTMENT
        // ---------------------------------------------------------

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DataGridViewRow row =
                NeedSelection("Confirm Request");

            if (row == null)
                return;

            if (GetSelectedStatus(row) != "Requested")
            {
                MessageBox.Show(
                    "Only a Requested appointment can be confirmed.",
                    "Confirm Request",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int appointmentId =
                GetSelectedAppointmentId(row);

            if (appointmentId <= 0)
            {
                MessageBox.Show(
                    "The selected appointment ID is invalid. Please refresh the page.",
                    "Invalid Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        UPDATE dbo.Appointments
                        SET StatusId = @Confirmed
                        WHERE AppointmentId = @AppointmentId
                          AND StatusId = @Requested;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Confirmed",
                            SqlDbType.Int).Value =
                            (int)AppointmentStatus.Confirmed;

                        command.Parameters.Add(
                            "@Requested",
                            SqlDbType.Int).Value =
                            (int)AppointmentStatus.Requested;

                        command.Parameters.Add(
                            "@AppointmentId",
                            SqlDbType.Int).Value = appointmentId;

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "The appointment could not be confirmed. Refresh and check its current status.",
                                "Confirm Request",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            LoadAppointments();
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Appointment request successfully confirmed.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAppointments();
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Unable to confirm the appointment because of a database error.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "An unexpected error occurred while confirming the appointment.");
            }
        }

        // ---------------------------------------------------------
        // RESCHEDULE APPOINTMENT
        // ---------------------------------------------------------

        private void btnReschedule_Click(object sender, EventArgs e)
        {
            DataGridViewRow row =
                NeedSelection("Reschedule");

            if (row == null)
                return;

            string status = GetSelectedStatus(row);

            if (status != "Requested" &&
                status != "Confirmed")
            {
                MessageBox.Show(
                    "An appointment with the status \"" + status +
                    "\" cannot be rescheduled.",
                    "Reschedule",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int appointmentId =
                GetSelectedAppointmentId(row);

            if (appointmentId <= 0)
            {
                MessageBox.Show(
                    "The selected appointment ID is invalid.",
                    "Reschedule",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (var form = new frmBookAppointment(
                BookingMode.Reschedule,
                appointmentId,
                Convert.ToString(row.Cells["colPatient"].Value) +
                " | " +
                Convert.ToString(row.Cells["colProvider"].Value) +
                " | " +
                Convert.ToString(row.Cells["colDate"].Value) +
                " " +
                Convert.ToString(row.Cells["colStart"].Value)))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadAppointments();
            }
        }

        // ---------------------------------------------------------
        // CANCEL APPOINTMENT
        // ---------------------------------------------------------

        private void btnCancelAppt_Click(object sender, EventArgs e)
        {
            DataGridViewRow row =
                NeedSelection("Cancel Appointment");

            if (row == null)
                return;

            string status = GetSelectedStatus(row);

            if (status != "Requested" &&
                status != "Confirmed" &&
                status != "Checked In")
            {
                MessageBox.Show(
                    "An appointment with the status \"" + status +
                    "\" cannot be cancelled.",
                    "Cancel Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string summary =
                Convert.ToString(row.Cells["colPatient"].Value) +
                " | " +
                Convert.ToString(row.Cells["colProvider"].Value) +
                " | " +
                Convert.ToString(row.Cells["colDate"].Value) +
                " " +
                Convert.ToString(row.Cells["colStart"].Value);

            int appointmentId =
                GetSelectedAppointmentId(row);

            if (appointmentId <= 0)
            {
                MessageBox.Show(
                    "The selected appointment ID is invalid.",
                    "Cancel Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (frmCancelAppointment form =
                new frmCancelAppointment(appointmentId, summary))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadAppointments();
            }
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
    }
}
