
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    public partial class ucVisitRecords : BasePage
    {
        private sealed class VisitItem
        {
            public int AppointmentId { get; set; }
            public int VisitId { get; set; }
            public bool IsComplete { get; set; }
        }

        private int currentVisitId;
        private int currentAppointmentId;
        private bool currentVisitComplete;
        private bool loadingRecord;

        public ucVisitRecords()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Visit Records";
            PageBreadcrumb = "Home  /  Visit Records";

            ConfigureGrids();

            dgvVisits.SelectionChanged += dgvVisits_SelectionChanged;

            Load += ucVisitRecords_Load;
        }

        private void ucVisitRecords_Load(object sender, EventArgs e)
        {
            ShowTab("Note");
            LoadVisits();
        }

        private void ConfigureGrids()
        {
            dgvVisits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVisits.MultiSelect = false;
            dgvVisits.ReadOnly = true;
            dgvVisits.AllowUserToAddRows = false;

            dgvDiagnoses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiagnoses.MultiSelect = false;
            dgvDiagnoses.AllowUserToAddRows = false;

            dgvRx.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRx.MultiSelect = false;
            dgvRx.AllowUserToAddRows = false;
        }

        // ---------------------------------------------------------
        // VISIT LIST
        // ---------------------------------------------------------

        private void LoadVisits()
        {
            loadingRecord = true;

            dgvVisits.Rows.Clear();

            string query = @"
                SELECT
                    a.AppointmentId,
                    ISNULL(v.VisitId, 0) AS VisitId,
                    ISNULL(v.VisitDate, CAST(a.StartTime AS date)) AS VisitDate,
                    p.FullName AS PatientName,
                    ISNULL(v.ChiefComplaint, '') AS ChiefComplaint,
                    ISNULL(v.IsComplete, 0) AS IsComplete
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                INNER JOIN dbo.Users u
                    ON pr.UserId = u.UserId
                LEFT JOIN dbo.Visits v
                    ON a.AppointmentId = v.AppointmentId
                WHERE
                    (
                        v.VisitId IS NOT NULL
                        OR a.StatusId IN (4, 5)
                    )";

            if (UiSession.Role == UserRole.Provider)
            {
                query += " AND pr.UserId = @UserId";
            }

            query += " ORDER BY ISNULL(v.VisitDate, CAST(a.StartTime AS date)) DESC, a.StartTime DESC";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (UiSession.Role == UserRole.Provider)
                    {
                        command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                            UiSession.UserId;
                    }

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int appointmentId = Convert.ToInt32(reader["AppointmentId"]);
                            int visitId = Convert.ToInt32(reader["VisitId"]);
                            bool isComplete = Convert.ToBoolean(reader["IsComplete"]);

                            int rowIndex = dgvVisits.Rows.Add(
                                Convert.ToDateTime(reader["VisitDate"]).ToString("MMM dd, yyyy"),
                                reader["PatientName"].ToString(),
                                string.IsNullOrWhiteSpace(reader["ChiefComplaint"].ToString())
                                    ? "No note yet"
                                    : reader["ChiefComplaint"].ToString()
                            );

                            dgvVisits.Rows[rowIndex].Tag = new VisitItem
                            {
                                AppointmentId = appointmentId,
                                VisitId = visitId,
                                IsComplete = isComplete
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load visit records.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                loadingRecord = false;
            }

            if (dgvVisits.Rows.Count > 0)
            {
                dgvVisits.ClearSelection();
                dgvVisits.Rows[0].Selected = true;
                LoadSelectedVisit();
            }
            else
            {
                ClearRecord();
            }
        }

        private void dgvVisits_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadingRecord)
            {
                LoadSelectedVisit();
            }
        }

        private void LoadSelectedVisit()
        {
            if (dgvVisits.CurrentRow == null ||
                dgvVisits.CurrentRow.Tag == null)
            {
                ClearRecord();
                return;
            }

            VisitItem item = dgvVisits.CurrentRow.Tag as VisitItem;

            if (item == null)
            {
                ClearRecord();
                return;
            }

            currentAppointmentId = item.AppointmentId;
            currentVisitId = item.VisitId;
            currentVisitComplete = item.IsComplete;

            LoadVisitDetails();
        }

        // ---------------------------------------------------------
        // LOAD VISIT DETAILS
        // ---------------------------------------------------------

        private void LoadVisitDetails()
        {
            if (currentAppointmentId <= 0)
            {
                ClearRecord();
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            v.VisitId,
                            v.ChiefComplaint,
                            v.Observations,
                            v.TreatmentPlan,
                            v.IsComplete,
                            p.FullName,
                            ISNULL(pp.Allergies, '') AS Allergies
                        FROM dbo.Appointments a
                        INNER JOIN dbo.Patients p
                            ON a.PatientId = p.PatientId
                        LEFT JOIN dbo.PatientProfiles pp
                            ON p.PatientId = pp.PatientId
                        LEFT JOIN dbo.Visits v
                            ON a.AppointmentId = v.AppointmentId
                        WHERE a.AppointmentId = @AppointmentId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@AppointmentId", SqlDbType.Int).Value =
                            currentAppointmentId;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ClearRecord();
                                return;
                            }

                            currentVisitId = reader["VisitId"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["VisitId"]);

                            txtComplaint.Text =
                                reader["ChiefComplaint"] == DBNull.Value
                                    ? ""
                                    : reader["ChiefComplaint"].ToString();

                            txtObservations.Text =
                                reader["Observations"] == DBNull.Value
                                    ? ""
                                    : reader["Observations"].ToString();

                            txtPlan.Text =
                                reader["TreatmentPlan"] == DBNull.Value
                                    ? ""
                                    : reader["TreatmentPlan"].ToString();

                            currentVisitComplete =
                                reader["IsComplete"] != DBNull.Value &&
                                Convert.ToBoolean(reader["IsComplete"]);

                            lblNotePatient.Text =
                                reader["FullName"].ToString();

                            string allergies = reader["Allergies"].ToString();

                            lblAllergy.Text =
                                string.IsNullOrWhiteSpace(allergies)
                                    ? "No allergies recorded"
                                    : "Allergies: " + allergies;
                        }
                    }

                    if (currentVisitId > 0)
                    {
                        LoadDiagnoses(connection);
                        LoadPrescriptions(connection);
                    }
                    else
                    {
                        dgvDiagnoses.Rows.Clear();
                        dgvRx.Rows.Clear();
                    }
                }

                lblNoteTitle.Text = "Clinical Notes";
                lblNoteStatus.Text = currentVisitComplete
                    ? "Completed"
                    : "Draft";

                ApplyRecordPermissions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load visit details.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadDiagnoses(SqlConnection connection)
        {
            dgvDiagnoses.Rows.Clear();

            string query = @"
                SELECT Description
                FROM dbo.Diagnoses
                WHERE VisitId = @VisitId
                ORDER BY DiagnosisId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    currentVisitId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgvDiagnoses.Rows.Add(reader["Description"].ToString());
                    }
                }
            }
        }

        private void LoadPrescriptions(SqlConnection connection)
        {
            dgvRx.Rows.Clear();

            string query = @"
                SELECT
                    MedicationName,
                    Dosage,
                    Frequency,
                    Duration,
                    Instructions
                FROM dbo.Prescriptions
                WHERE VisitId = @VisitId
                ORDER BY PrescriptionId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    currentVisitId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgvRx.Rows.Add(
                            reader["MedicationName"].ToString(),
                            reader["Dosage"] == DBNull.Value ? "" : reader["Dosage"].ToString(),
                            reader["Frequency"] == DBNull.Value ? "" : reader["Frequency"].ToString(),
                            reader["Duration"] == DBNull.Value ? "" : reader["Duration"].ToString(),
                            reader["Instructions"] == DBNull.Value ? "" : reader["Instructions"].ToString()
                        );
                    }
                }
            }
        }

        // ---------------------------------------------------------
        // SAVE VISIT
        // ---------------------------------------------------------

        private bool SaveVisit(bool complete)
        {
            if (currentAppointmentId <= 0)
            {
                MessageBox.Show(
                    "Select a visit record first.",
                    "No Visit Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (currentVisitComplete)
            {
                MessageBox.Show(
                    "This visit has already been completed and cannot be edited.",
                    "Completed Visit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtComplaint.Text))
            {
                MessageBox.Show(
                    "Please enter the chief complaint.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtComplaint.Focus();
                return false;
            }

            if (txtComplaint.Text.Trim().Length > 1000)
            {
                MessageBox.Show("Chief complaint cannot exceed 1000 characters.");
                return false;
            }

            if (txtObservations.Text.Length > 4000)
            {
                MessageBox.Show("Observations cannot exceed 4000 characters.");
                return false;
            }

            if (txtPlan.Text.Length > 4000)
            {
                MessageBox.Show("Treatment plan cannot exceed 4000 characters.");
                return false;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        try
                        {
                            if (currentVisitId == 0)
                            {
                                string insertVisit = @"
                                    INSERT INTO dbo.Visits
                                    (
                                        AppointmentId,
                                        VisitDate,
                                        ChiefComplaint,
                                        Observations,
                                        TreatmentPlan,
                                        IsComplete,
                                        CompletedAt
                                    )
                                    VALUES
                                    (
                                        @AppointmentId,
                                        CAST(GETDATE() AS date),
                                        @Complaint,
                                        @Observations,
                                        @Plan,
                                        @IsComplete,
                                        @CompletedAt
                                    );

                                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                                using (SqlCommand command =
                                    new SqlCommand(insertVisit, connection, transaction))
                                {
                                    AddVisitParameters(command, complete);

                                    currentVisitId =
                                        Convert.ToInt32(command.ExecuteScalar());
                                }
                            }
                            else
                            {
                                string updateVisit = @"
                                    UPDATE dbo.Visits
                                    SET
                                        ChiefComplaint = @Complaint,
                                        Observations = @Observations,
                                        TreatmentPlan = @Plan,
                                        IsComplete = @IsComplete,
                                        CompletedAt = @CompletedAt
                                    WHERE VisitId = @VisitId
                                      AND IsComplete = 0";

                                using (SqlCommand command =
                                    new SqlCommand(updateVisit, connection, transaction))
                                {
                                    AddVisitParameters(command, complete);

                                    command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                                        currentVisitId;

                                    if (command.ExecuteNonQuery() != 1)
                                    {
                                        throw new Exception(
                                            "The visit could not be updated. It may already be completed.");
                                    }
                                }
                            }

                            SaveDiagnoses(connection, transaction);
                            SavePrescriptions(connection, transaction);

                            if (complete)
                            {
                                string updateAppointment = @"
                                    UPDATE dbo.Appointments
                                    SET StatusId = 5
                                    WHERE AppointmentId = @AppointmentId
                                      AND StatusId = 4";

                                using (SqlCommand command =
                                    new SqlCommand(updateAppointment, connection, transaction))
                                {
                                    command.Parameters.Add("@AppointmentId", SqlDbType.Int).Value =
                                        currentAppointmentId;

                                    command.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                currentVisitComplete = complete;

                MessageBox.Show(
                    complete
                        ? "Visit record completed successfully."
                        : "Visit record saved successfully.",
                    "Visit Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVisits();
                SelectAppointment(currentAppointmentId);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save visit record.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void AddVisitParameters(SqlCommand command, bool complete)
        {
            command.Parameters.Add("@AppointmentId", SqlDbType.Int).Value =
                currentAppointmentId;

            command.Parameters.Add("@Complaint", SqlDbType.NVarChar, 1000).Value =
                txtComplaint.Text.Trim();

            command.Parameters.Add("@Observations", SqlDbType.NVarChar, 4000).Value =
                string.IsNullOrWhiteSpace(txtObservations.Text)
                    ? (object)DBNull.Value
                    : txtObservations.Text.Trim();

            command.Parameters.Add("@Plan", SqlDbType.NVarChar, 4000).Value =
                string.IsNullOrWhiteSpace(txtPlan.Text)
                    ? (object)DBNull.Value
                    : txtPlan.Text.Trim();

            command.Parameters.Add("@IsComplete", SqlDbType.Bit).Value =
                complete;

            command.Parameters.Add("@CompletedAt", SqlDbType.DateTime2).Value =
                complete ? (object)DateTime.Now : DBNull.Value;
        }

        private void SaveDiagnoses(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            using (SqlCommand delete = new SqlCommand(
                "DELETE FROM dbo.Diagnoses WHERE VisitId = @VisitId",
                connection,
                transaction))
            {
                delete.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    currentVisitId;
                delete.ExecuteNonQuery();
            }

            foreach (DataGridViewRow row in dgvDiagnoses.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string description =
                    Convert.ToString(row.Cells["colDiagnosis"].Value).Trim();

                if (string.IsNullOrWhiteSpace(description))
                    continue;

                if (description.Length > 300)
                    throw new Exception("A diagnosis cannot exceed 300 characters.");

                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Diagnoses (VisitId, Description)
                      VALUES (@VisitId, @Description)",
                    connection,
                    transaction))
                {
                    command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                        currentVisitId;

                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 300).Value =
                        description;

                    command.ExecuteNonQuery();
                }
            }
        }

        private void SavePrescriptions(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            using (SqlCommand delete = new SqlCommand(
                "DELETE FROM dbo.Prescriptions WHERE VisitId = @VisitId",
                connection,
                transaction))
            {
                delete.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    currentVisitId;
                delete.ExecuteNonQuery();
            }

            foreach (DataGridViewRow row in dgvRx.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string medication = CellText(row, "colMed");
                string dosage = CellText(row, "colDose");
                string frequency = CellText(row, "colFreq");
                string duration = CellText(row, "colDur");
                string instructions = CellText(row, "colInstr");

                if (string.IsNullOrWhiteSpace(medication) &&
                    string.IsNullOrWhiteSpace(dosage) &&
                    string.IsNullOrWhiteSpace(frequency) &&
                    string.IsNullOrWhiteSpace(duration) &&
                    string.IsNullOrWhiteSpace(instructions))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(medication))
                    throw new Exception("Enter a medication name for each prescription.");

                if (medication.Length > 200 ||
                    dosage.Length > 100 ||
                    frequency.Length > 100 ||
                    duration.Length > 100 ||
                    instructions.Length > 600)
                {
                    throw new Exception(
                        "One or more prescription fields exceed the database length limit.");
                }

                using (SqlCommand command = new SqlCommand(@"
                    INSERT INTO dbo.Prescriptions
                    (
                        VisitId,
                        MedicationName,
                        Dosage,
                        Frequency,
                        Duration,
                        Instructions
                    )
                    VALUES
                    (
                        @VisitId,
                        @Medication,
                        @Dosage,
                        @Frequency,
                        @Duration,
                        @Instructions
                    )", connection, transaction))
                {
                    command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                        currentVisitId;

                    command.Parameters.Add("@Medication", SqlDbType.NVarChar, 200).Value =
                        medication;

                    command.Parameters.Add("@Dosage", SqlDbType.NVarChar, 100).Value =
                        DbValue(dosage);

                    command.Parameters.Add("@Frequency", SqlDbType.NVarChar, 100).Value =
                        DbValue(frequency);

                    command.Parameters.Add("@Duration", SqlDbType.NVarChar, 100).Value =
                        DbValue(duration);

                    command.Parameters.Add("@Instructions", SqlDbType.NVarChar, 600).Value =
                        DbValue(instructions);

                    command.ExecuteNonQuery();
                }
            }
        }

        private string CellText(DataGridViewRow row, string columnName)
        {
            object value = row.Cells[columnName].Value;
            return value == null || value == DBNull.Value
                ? ""
                : value.ToString().Trim();
        }

        private object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value;
        }

        // ---------------------------------------------------------
        // DIAGNOSES
        // ---------------------------------------------------------

        private void btnAddDiagnosis_Click(object sender, EventArgs e)
        {
            if (!CanEditRecord())
                return;

            string diagnosis = txtNewDiagnosis.Text.Trim();

            if (string.IsNullOrWhiteSpace(diagnosis))
            {
                MessageBox.Show("Enter a diagnosis first.");
                txtNewDiagnosis.Focus();
                return;
            }

            if (diagnosis.Length > 300)
            {
                MessageBox.Show("Diagnosis cannot exceed 300 characters.");
                return;
            }

            dgvDiagnoses.Rows.Add(diagnosis);
            txtNewDiagnosis.Clear();
            txtNewDiagnosis.Focus();
        }

        private void btnRemoveDiagnosis_Click(object sender, EventArgs e)
        {
            if (!CanEditRecord())
                return;

            if (dgvDiagnoses.CurrentRow != null &&
                !dgvDiagnoses.CurrentRow.IsNewRow)
            {
                dgvDiagnoses.Rows.Remove(dgvDiagnoses.CurrentRow);
            }
        }

        // ---------------------------------------------------------
        // PRESCRIPTIONS
        // ---------------------------------------------------------

        private void btnAddRx_Click(object sender, EventArgs e)
        {
            if (!CanEditRecord())
                return;

            int rowIndex = dgvRx.Rows.Add("", "", "", "", "");

            dgvRx.CurrentCell = dgvRx.Rows[rowIndex].Cells["colMed"];
            dgvRx.BeginEdit(true);
        }

        private void btnRemoveRx_Click(object sender, EventArgs e)
        {
            if (!CanEditRecord())
                return;

            if (dgvRx.CurrentRow != null &&
                !dgvRx.CurrentRow.IsNewRow)
            {
                dgvRx.Rows.Remove(dgvRx.CurrentRow);
            }
        }

        // ---------------------------------------------------------
        // SAVE / COMPLETE / ADDENDUM
        // ---------------------------------------------------------

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveVisit(false);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (currentVisitComplete)
            {
                MessageBox.Show("This visit is already completed.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Complete this visit record?\n\nAfter completion, the clinical note cannot be edited.",
                "Complete Visit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveVisit(true);
            }
        }

        private void btnAddendum_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Addendums cannot currently be saved because the database does not contain an addendum table or addendum field.\n\nThe completed clinical note has not been changed.",
                "Addendum Not Available",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ---------------------------------------------------------
        // TABS
        // ---------------------------------------------------------

        private void btnTabNote_Click(object sender, EventArgs e)
        {
            ShowTab("Note");
        }

        private void btnTabDiag_Click(object sender, EventArgs e)
        {
            ShowTab("Diagnosis");
        }

        private void btnTabRx_Click(object sender, EventArgs e)
        {
            ShowTab("Prescription");
        }

        private void ShowTab(string tab)
        {
            pnlNote.Visible = tab == "Note";
            pnlDiag.Visible = tab == "Diagnosis";
            pnlRx.Visible = tab == "Prescription";

            btnTabNote.Enabled = tab != "Note";
            btnTabDiag.Enabled = tab != "Diagnosis";
            btnTabRx.Enabled = tab != "Prescription";
        }

        // ---------------------------------------------------------
        // PERMISSIONS AND HELPERS
        // ---------------------------------------------------------

        private bool CanEditRecord()
        {
            if (currentAppointmentId <= 0)
            {
                MessageBox.Show("Select a visit record first.");
                return false;
            }

            if (currentVisitComplete)
            {
                MessageBox.Show(
                    "Completed visit records cannot be edited.",
                    "Read Only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ApplyRecordPermissions()
        {
            bool canEdit = !currentVisitComplete;

            txtComplaint.ReadOnly = !canEdit;
            txtObservations.ReadOnly = !canEdit;
            txtPlan.ReadOnly = !canEdit;

            dgvDiagnoses.ReadOnly = !canEdit;
            dgvRx.ReadOnly = !canEdit;

            txtNewDiagnosis.Enabled = canEdit;
            btnAddDiagnosis.Enabled = canEdit;
            btnRemoveDiagnosis.Enabled = canEdit;
            btnAddRx.Enabled = canEdit;
            btnRemoveRx.Enabled = canEdit;
            btnSaveDraft.Enabled = canEdit;
            btnComplete.Enabled = canEdit;

            btnAddendum.Enabled = currentVisitComplete;
        }

        private void SelectAppointment(int appointmentId)
        {
            foreach (DataGridViewRow row in dgvVisits.Rows)
            {
                VisitItem item = row.Tag as VisitItem;

                if (item != null && item.AppointmentId == appointmentId)
                {
                    row.Selected = true;
                    dgvVisits.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void ClearRecord()
        {
            currentVisitId = 0;
            currentAppointmentId = 0;
            currentVisitComplete = false;

            txtComplaint.Clear();
            txtObservations.Clear();
            txtPlan.Clear();
            txtNewDiagnosis.Clear();

            lblNotePatient.Text = "";
            lblNoteStatus.Text = "";
            lblAllergy.Text = "";

            dgvDiagnoses.Rows.Clear();
            dgvRx.Rows.Clear();

            ApplyRecordPermissions();
        }
    }
}
