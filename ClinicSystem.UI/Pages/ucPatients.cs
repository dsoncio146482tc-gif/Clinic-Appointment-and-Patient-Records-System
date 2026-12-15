
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Patient records: search, register, view and deactivate patients.
    /// </summary>
    public partial class ucPatients : BasePage
    {
        public ucPatients()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Patients";
            PageBreadcrumb = "Home  /  Patients";

            ThemeHelper.EnableStatusColors(dgvPatients, "colStatus");

            cmbStatus.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbStatus.SelectedIndexChanged += delegate { ApplyFilters(); };

            Load += delegate { LoadPatients(); };
        }

        // LOAD PATIENTS FROM DATABASE
        private void LoadPatients()
        {
            try
            {
                DataTable patientsTable = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            PatientId,
                            PatientNumber,
                            FullName,
                            DateOfBirth,
                            ContactNumber,
                            EmergencyContactName,
                            EmergencyContactNumber,
                            ConsentGiven,
                            IsActive
                        FROM dbo.Patients
                        ORDER BY PatientId DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(patientsTable);
                    }
                }

                dgvPatients.Rows.Clear();

                foreach (DataRow patient in patientsTable.Rows)
                {
                    int index = dgvPatients.Rows.Add();

                    DataGridViewRow row = dgvPatients.Rows[index];

                    row.Tag = Convert.ToInt32(patient["PatientId"]);

                    row.Cells["colPatientNo"].Value =
                        Convert.ToString(patient["PatientNumber"]);

                    row.Cells["colFullName"].Value =
                        Convert.ToString(patient["FullName"]);

                    row.Cells["colBirthDate"].Value =
                        Convert.ToDateTime(patient["DateOfBirth"])
                        .ToString("MM/dd/yyyy");

                    row.Cells["colContact"].Value =
                        Convert.ToString(patient["ContactNumber"]);

                    row.Cells["colEmergency"].Value =
                        Convert.ToString(patient["EmergencyContactName"])
                        + ", " +
                        Convert.ToString(patient["EmergencyContactNumber"]);

                    row.Cells["colConsent"].Value =
                        Convert.ToBoolean(patient["ConsentGiven"])
                        ? "Yes" : "No";

                    row.Cells["colStatus"].Value =
                        Convert.ToBoolean(patient["IsActive"])
                        ? "Active" : "Inactive";
                }

                ApplyFilters();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load patient records because of a database error.\n\n" +
                    "Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading patient records.\n\n" +
                    "Please try again. If the problem continues, contact your system administrator.",
                    "Patient Records Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SEARCH AND STATUS FILTER
        private void ApplyFilters()
        {
            int shown = GridHelper.Filter(
                dgvPatients,
                txtSearch.Text,
                "colStatus",
                cmbStatus.Text);

            lblCount.Text = shown + " patient(s)";
        }

        // REGISTER PATIENT
        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new frmPatientRegistration())
            {
                form.ShowDialog(FindForm());
            }

            LoadPatients();
        }

        // VIEW PATIENT PROFILE
        private void btnViewProfile_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvPatients);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select a patient first.",
                    "Patient Profile",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int patientId = Convert.ToInt32(row.Tag);

            using (var form = new frmPatientProfile(patientId))
            {
                form.ShowDialog(FindForm());
            }
        }

        // MARK PATIENT AS INACTIVE
        private void btnMarkInactive_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvPatients);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select a patient first.",
                    "Mark Inactive",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (GridHelper.Cell(row, 6) == "Inactive")
            {
                MessageBox.Show(
                    "This patient is already inactive.",
                    "Mark Inactive",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Mark " + GridHelper.Cell(row, 1) +
                " as inactive?\n\n" +
                "The patient will be hidden from new bookings. " +
                "Past visits and invoices are kept.",
                "Mark Inactive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                int patientId = Convert.ToInt32(row.Tag);

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE dbo.Patients
                        SET IsActive = 0
                        WHERE PatientId = @PatientId;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@PatientId", SqlDbType.Int).Value = patientId;

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "The patient record could not be found. " +
                                "Please refresh the patient list.",
                                "Update Unsuccessful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            LoadPatients();
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Patient successfully marked as inactive.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPatients();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to update the patient's status because of a database error.\n\n" +
                    "Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while updating the patient status.\n\n" +
                    "Please try again.",
                    "Patient Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
