
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Forms
{
    public partial class frmPatientProfile : Form
    {
        private readonly int patientId;

        public frmPatientProfile() : this(0)
        {
        }

        public frmPatientProfile(int id)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            patientId = id;

            dgvAppts.ReadOnly = true;
            dgvAppts.AllowUserToAddRows = false;
            dgvAppts.AllowUserToDeleteRows = false;
            dgvAppts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAppts.MultiSelect = false;
            dgvAppts.AutoGenerateColumns = false;

            ThemeHelper.EnableStatusColors(
                dgvAppts,
                "colApptStatus");

            if (patientId > 0)
                LoadPatientProfile();
        }

        // LOAD PATIENT INFORMATION
        private void LoadPatientProfile()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            p.PatientNumber,
                            p.FullName,
                            p.DateOfBirth,
                            p.ContactNumber,
                            p.EmergencyContactName,
                            p.EmergencyContactNumber,
                            p.ConsentGiven,
                            p.ConsentDate,
                            p.IsActive,
                            pp.Allergies,
                            pp.MedicalHistory,
                            pp.Notes
                        FROM dbo.Patients p
                        LEFT JOIN dbo.PatientProfiles pp
                            ON p.PatientId = pp.PatientId
                        WHERE p.PatientId = @PatientId;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value =
                            patientId;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Patient record was not found.",
                                    "Patient Profile",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                Close();
                                return;
                            }

                            string number =
                                Convert.ToString(reader["PatientNumber"]);

                            string name =
                                Convert.ToString(reader["FullName"]);

                            bool active =
                                Convert.ToBoolean(reader["IsActive"]);

                            lblPatientName.Text = name;

                            lblPatientMeta.Text =
                                number + "  |  " +
                                (active ? "Active" : "Inactive");

                            SplitName(
                                name,
                                out string first,
                                out string last);

                            txtFirstName.Text = first;
                            txtLastName.Text = last;

                            dtpBirthDate.Value =
                                Convert.ToDateTime(reader["DateOfBirth"]);

                            txtContact.Text =
                                Convert.ToString(reader["ContactNumber"]);

                            txtEmName.Text =
                                Convert.ToString(reader["EmergencyContactName"]);

                            txtEmNumber.Text =
                                Convert.ToString(reader["EmergencyContactNumber"]);

                            chkConsent.Checked =
                                Convert.ToBoolean(reader["ConsentGiven"]);

                            if (reader["ConsentDate"] != DBNull.Value)
                            {
                                dtpConsentDate.Value =
                                    Convert.ToDateTime(reader["ConsentDate"]);
                            }

                            chkActive.Checked = active;

                            txtAllergies.Text =
                                reader["Allergies"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["Allergies"]);

                            txtHistory.Text =
                                reader["MedicalHistory"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["MedicalHistory"]);

                            txtNotes.Text =
                                reader["Notes"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["Notes"]);
                        }
                    }
                }

                LoadAppointmentHistory();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load the patient profile because of a database error. Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading the patient profile.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // LOAD PATIENT APPOINTMENT HISTORY
        private void LoadAppointmentHistory()
        {
            try
            {
                dgvAppts.Rows.Clear();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            a.StartTime,
                            u.FullName AS ProviderName,
                            t.TypeName,
                            s.StatusName
                        FROM dbo.Appointments a
                        INNER JOIN dbo.Providers p
                            ON a.ProviderId = p.ProviderId
                        INNER JOIN dbo.Users u
                            ON p.UserId = u.UserId
                        INNER JOIN dbo.AppointmentTypes t
                            ON a.TypeId = t.TypeId
                        INNER JOIN dbo.AppointmentStatuses s
                            ON a.StatusId = s.StatusId
                        WHERE a.PatientId = @PatientId
                        ORDER BY a.StartTime DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value =
                            patientId;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime appointmentDate =
                                    Convert.ToDateTime(reader["StartTime"]);

                                int rowIndex = dgvAppts.Rows.Add(
                                    appointmentDate.ToString(
                                        "MMM dd, yyyy hh:mm tt"),
                                    Convert.ToString(reader["ProviderName"]),
                                    Convert.ToString(reader["TypeName"]),
                                    Convert.ToString(reader["StatusName"]));

                                dgvAppts.Rows[rowIndex].Tag =
                                    appointmentDate;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load appointment history because of a database error.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading appointment history.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SPLIT FULL NAME
        private static void SplitName(
            string fullName,
            out string first,
            out string last)
        {
            string name = (fullName ?? "").Trim();

            int space = name.LastIndexOf(' ');

            first = space < 0
                ? name
                : name.Substring(0, space).Trim();

            last = space < 0
                ? ""
                : name.Substring(space + 1).Trim();
        }

        // SAVE PATIENT PROFILE
        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string fullName = firstName + " " + lastName;

            string contact = txtContact.Text.Trim();
            string emergencyName = txtEmName.Text.Trim();
            string emergencyNumber = txtEmNumber.Text.Trim();

            string allergies = txtAllergies.Text.Trim();
            string history = txtHistory.Text.Trim();
            string notes = txtNotes.Text.Trim();

            if (patientId <= 0)
            {
                MessageBox.Show(
                    "Invalid patient record.",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (firstName == "" || lastName == "" || contact == "")
            {
                MessageBox.Show(
                    "Please enter the first name, last name and contact number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (emergencyName == "" || emergencyNumber == "")
            {
                MessageBox.Show(
                    "Please enter the emergency contact name and number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (fullName.Length > 100 ||
                contact.Length > 30 ||
                emergencyName.Length > 100 ||
                emergencyNumber.Length > 30 ||
                allergies.Length > 500 ||
                history.Length > 1000 ||
                notes.Length > 1000)
            {
                MessageBox.Show(
                    "One or more fields exceed the allowed character limit.",
                    "Invalid Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    transaction = connection.BeginTransaction();

                    string patientQuery = @"
                        UPDATE dbo.Patients
                        SET
                            FullName = @FullName,
                            DateOfBirth = @DateOfBirth,
                            ContactNumber = @ContactNumber,
                            EmergencyContactName = @EmergencyContactName,
                            EmergencyContactNumber = @EmergencyContactNumber,
                            ConsentGiven = @ConsentGiven,
                            ConsentDate = @ConsentDate,
                            IsActive = @IsActive
                        WHERE PatientId = @PatientId;";

                    using (SqlCommand command =
                        new SqlCommand(
                            patientQuery,
                            connection,
                            transaction))
                    {
                        command.Parameters.Add(
                            "@FullName", SqlDbType.NVarChar, 100).Value =
                            fullName;

                        command.Parameters.Add(
                            "@DateOfBirth", SqlDbType.Date).Value =
                            dtpBirthDate.Value.Date;

                        command.Parameters.Add(
                            "@ContactNumber", SqlDbType.NVarChar, 30).Value =
                            contact;

                        command.Parameters.Add(
                            "@EmergencyContactName",
                            SqlDbType.NVarChar, 100).Value =
                            emergencyName;

                        command.Parameters.Add(
                            "@EmergencyContactNumber",
                            SqlDbType.NVarChar, 30).Value =
                            emergencyNumber;

                        command.Parameters.Add(
                            "@ConsentGiven", SqlDbType.Bit).Value =
                            chkConsent.Checked;

                        command.Parameters.Add(
                            "@ConsentDate", SqlDbType.Date).Value =
                            chkConsent.Checked
                            ? (object)dtpConsentDate.Value.Date
                            : DBNull.Value;

                        command.Parameters.Add(
                            "@IsActive", SqlDbType.Bit).Value =
                            chkActive.Checked;

                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value =
                            patientId;

                        if (command.ExecuteNonQuery() == 0)
                        {
                            throw new InvalidOperationException(
                                "Patient record could not be found.");
                        }
                    }

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.PatientProfiles
                        WHERE PatientId = @PatientId;";

                    int profileExists;

                    using (SqlCommand command =
                        new SqlCommand(
                            checkQuery,
                            connection,
                            transaction))
                    {
                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value =
                            patientId;

                        profileExists =
                            Convert.ToInt32(command.ExecuteScalar());
                    }

                    string profileQuery;

                    if (profileExists > 0)
                    {
                        profileQuery = @"
                            UPDATE dbo.PatientProfiles
                            SET
                                Allergies = @Allergies,
                                MedicalHistory = @MedicalHistory,
                                Notes = @Notes
                            WHERE PatientId = @PatientId;";
                    }
                    else
                    {
                        profileQuery = @"
                            INSERT INTO dbo.PatientProfiles
                            (
                                PatientId,
                                Allergies,
                                MedicalHistory,
                                Notes
                            )
                            VALUES
                            (
                                @PatientId,
                                @Allergies,
                                @MedicalHistory,
                                @Notes
                            );";
                    }

                    using (SqlCommand command =
                        new SqlCommand(
                            profileQuery,
                            connection,
                            transaction))
                    {
                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value =
                            patientId;

                        command.Parameters.Add(
                            "@Allergies", SqlDbType.NVarChar, 500).Value =
                            string.IsNullOrWhiteSpace(allergies)
                            ? (object)DBNull.Value
                            : allergies;

                        command.Parameters.Add(
                            "@MedicalHistory", SqlDbType.NVarChar, 1000).Value =
                            string.IsNullOrWhiteSpace(history)
                            ? (object)DBNull.Value
                            : history;

                        command.Parameters.Add(
                            "@Notes", SqlDbType.NVarChar, 1000).Value =
                            string.IsNullOrWhiteSpace(notes)
                            ? (object)DBNull.Value
                            : notes;

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    transaction = null;
                }

                lblPatientName.Text = fullName;

                lblPatientMeta.Text =
                    lblPatientMeta.Text.Split('|')[0].Trim() +
                    "  |  " +
                    (chkActive.Checked ? "Active" : "Inactive");

                MessageBox.Show(
                    "Patient profile successfully updated!",
                    "Save Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAppointmentHistory();
            }
            catch (SqlException)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Unable to save the patient profile because of a database error. Please check your connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "An unexpected error occurred while saving the patient profile. Please try again.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
            }
        }

        private static void RollbackTransaction(
            SqlTransaction transaction)
        {
            if (transaction == null)
                return;

            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Do not replace the original error.
            }

            transaction.Dispose();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
