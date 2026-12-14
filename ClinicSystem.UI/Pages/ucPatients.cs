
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
                dgvPatients.Rows.Clear();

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
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int index = dgvPatients.Rows.Add();

                                DataGridViewRow row =
                                    dgvPatients.Rows[index];

                                // Keep the database ID with the row.
                                row.Tag = Convert.ToInt32(reader["PatientId"]);

                                row.Cells["colPatientNo"].Value =
                                    Convert.ToString(reader["PatientNumber"]);

                                row.Cells["colFullName"].Value =
                                    Convert.ToString(reader["FullName"]);

                                row.Cells["colBirthDate"].Value =
                                    Convert.ToDateTime(reader["DateOfBirth"])
                                    .ToString("MM/dd/yyyy");

                                row.Cells["colContact"].Value =
                                    Convert.ToString(reader["ContactNumber"]);

                                row.Cells["colEmergency"].Value =
                                    Convert.ToString(reader["EmergencyContactName"])
                                    + ", " +
                                    Convert.ToString(reader["EmergencyContactNumber"]);

                                row.Cells["colConsent"].Value =
                                    Convert.ToBoolean(reader["ConsentGiven"])
                                    ? "Yes" : "No";

                                row.Cells["colStatus"].Value =
                                    Convert.ToBoolean(reader["IsActive"])
                                    ? "Active" : "Inactive";
                            }
                        }
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load patient records.\n\n" + ex.Message,
                    "Database Error",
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

            // Refresh the table after registration.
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
                        command.Parameters.Add("@PatientId",
                            SqlDbType.Int).Value = patientId;

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Patient successfully marked as inactive.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update patient status.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
