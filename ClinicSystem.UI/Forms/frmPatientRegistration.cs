
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Forms
{
    public partial class frmPatientRegistration : Form
    {
        public frmPatientRegistration()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            txtPatientNo.Text = "Generated on save";
            dtpBirthDate.MaxDate = DateTime.Today;
            dtpBirthDate.Value = DateTime.Today.AddYears(-30);
            dtpConsentDate.Value = DateTime.Today;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string fullName = firstName + " " + lastName;

            string contact = txtContact.Text.Trim();
            string emergencyName = txtEmergencyName.Text.Trim();
            string emergencyContact = txtEmergencyContact.Text.Trim();

            string allergies = txtAllergies.Text.Trim();
            string history = txtHistory.Text.Trim();
            string notes = txtNotes.Text.Trim();

            if (firstName == "" || lastName == "")
            {
                MessageBox.Show(
                    "Please enter the patient's first and last name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (fullName.Length > 100)
            {
                MessageBox.Show(
                    "Patient name must not exceed 100 characters.",
                    "Invalid Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (contact == "")
            {
                MessageBox.Show(
                    "Please enter the patient's contact number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (contact.Length > 30 ||
                emergencyContact.Length > 30 ||
                emergencyName.Length > 100)
            {
                MessageBox.Show(
                    "Please check the length of the contact information.",
                    "Invalid Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (emergencyName == "" || emergencyContact == "")
            {
                MessageBox.Show(
                    "Please enter the emergency contact's name and number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!chkConsent.Checked)
            {
                MessageBox.Show(
                    "Consent must be recorded before the patient's clinical record is created.",
                    "Consent Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (allergies.Length > 500 ||
                history.Length > 1000 ||
                notes.Length > 1000)
            {
                MessageBox.Show(
                    "Allergies must not exceed 500 characters. Medical history and notes must not exceed 1,000 characters.",
                    "Input Too Long",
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

                    int patientId;
                    string patientNumber;

                    string patientQuery = @"
                        INSERT INTO dbo.Patients
                        (
                            FullName,
                            DateOfBirth,
                            ContactNumber,
                            EmergencyContactName,
                            EmergencyContactNumber,
                            ConsentGiven,
                            ConsentDate,
                            IsActive
                        )
                        OUTPUT
                            INSERTED.PatientId,
                            INSERTED.PatientNumber
                        VALUES
                        (
                            @FullName,
                            @DateOfBirth,
                            @ContactNumber,
                            @EmergencyContactName,
                            @EmergencyContactNumber,
                            @ConsentGiven,
                            @ConsentDate,
                            @IsActive
                        );";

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
                            emergencyContact;

                        command.Parameters.Add(
                            "@ConsentGiven", SqlDbType.Bit).Value =
                            true;

                        command.Parameters.Add(
                            "@ConsentDate", SqlDbType.Date).Value =
                            dtpConsentDate.Value.Date;

                        command.Parameters.Add(
                            "@IsActive", SqlDbType.Bit).Value =
                            true;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException(
                                    "Unable to retrieve the generated patient information.");
                            }

                            patientId =
                                Convert.ToInt32(reader["PatientId"]);

                            patientNumber =
                                Convert.ToString(reader["PatientNumber"]);
                        }
                    }

                    string profileQuery = @"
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

                    txtPatientNo.Text = patientNumber;
                }

                MessageBox.Show(
                    "Patient successfully registered!\n\nPatient Number: " +
                    txtPatientNo.Text,
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Unable to register the patient because of a database error. Please check your connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "An unexpected error occurred while registering the patient. Please try again.",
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
                // Preserve the original error.
            }

            transaction.Dispose();
        }

        private void txtAllergies_TextChanged(object sender, EventArgs e) { }
        private void txtHistory_TextChanged(object sender, EventArgs e) { }
        private void txtNotes_TextChanged(object sender, EventArgs e) { }
        private void txtPatientNo_TextChanged(object sender, EventArgs e) { }
    }
}
