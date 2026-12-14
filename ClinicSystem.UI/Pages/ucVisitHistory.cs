
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Read-only visit history with actual clinical notes,
    /// diagnoses, and prescriptions from the database.
    /// </summary>
    public partial class ucVisitHistory : BasePage
    {
        private bool loading;

        public ucVisitHistory()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Visit History";
            PageBreadcrumb = "Home  /  Visit History";

            ConfigureGrid();

            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvHistory.SelectionChanged += dgvHistory_SelectionChanged;

            Load += ucVisitHistory_Load;
        }

        private void ucVisitHistory_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void ConfigureGrid()
        {
            dgvHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistory.MultiSelect = false;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;

            ThemeHelper.EnableStatusColors(dgvHistory, "colStatus");

            txtDComplaint.ReadOnly = true;
            txtDObservations.ReadOnly = true;
            txtDDiagnoses.ReadOnly = true;
            txtDPlan.ReadOnly = true;
            txtDRx.ReadOnly = true;
        }

        // ---------------------------------------------------------
        // LOAD VISIT HISTORY
        // ---------------------------------------------------------

        private void LoadHistory()
        {
            loading = true;
            dgvHistory.Rows.Clear();

            string query = @"
                SELECT
                    v.VisitId,
                    v.VisitDate,
                    p.FullName AS PatientName,
                    t.TypeName AS AppointmentType,
                    v.ChiefComplaint,
                    v.IsComplete
                FROM dbo.Visits v
                INNER JOIN dbo.Appointments a
                    ON v.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.AppointmentTypes t
                    ON a.TypeId = t.TypeId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                WHERE 1 = 1";

            if (UiSession.Role == UserRole.Provider)
            {
                query += " AND pr.UserId = @UserId";
            }

            query += @"
                ORDER BY v.VisitDate DESC, v.VisitId DESC";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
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
                            int visitId =
                                Convert.ToInt32(reader["VisitId"]);

                            string diagnosis =
                                GetDiagnosisSummary(visitId);

                            string status =
                                Convert.ToBoolean(reader["IsComplete"])
                                    ? "Completed"
                                    : "Draft";

                            int rowIndex = dgvHistory.Rows.Add(
                                Convert.ToDateTime(reader["VisitDate"])
                                    .ToString("MMM dd, yyyy"),
                                reader["PatientName"].ToString(),
                                reader["AppointmentType"].ToString(),
                                diagnosis,
                                status
                            );

                            dgvHistory.Rows[rowIndex].Tag = visitId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load visit history.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }

            ApplySearch();

            if (dgvHistory.Rows.Count > 0)
            {
                dgvHistory.ClearSelection();

                foreach (DataGridViewRow row in dgvHistory.Rows)
                {
                    if (row.Visible)
                    {
                        row.Selected = true;
                        dgvHistory.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            else
            {
                ClearDetails();
            }
        }

        private string GetDiagnosisSummary(int visitId)
        {
            StringBuilder result = new StringBuilder();

            string query = @"
                SELECT Description
                FROM dbo.Diagnoses
                WHERE VisitId = @VisitId
                ORDER BY DiagnosisId";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    visitId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (result.Length > 0)
                            result.Append(", ");

                        result.Append(reader["Description"].ToString());
                    }
                }
            }

            return result.Length == 0
                ? "No diagnosis recorded"
                : result.ToString();
        }

        // ---------------------------------------------------------
        // SEARCH
        // ---------------------------------------------------------

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvHistory.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string patient = Cell(row, "colPatient");
                string diagnosis = Cell(row, "colDiagnosis");
                string type = Cell(row, "colType");

                bool matches =
                    string.IsNullOrWhiteSpace(search) ||
                    patient.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    diagnosis.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    type.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                row.Visible = matches;
            }

            if (dgvHistory.Rows.Count > 0)
            {
                bool hasVisibleRow = false;

                foreach (DataGridViewRow row in dgvHistory.Rows)
                {
                    if (row.Visible)
                    {
                        hasVisibleRow = true;
                        break;
                    }
                }

                if (!hasVisibleRow)
                    ClearDetails();
            }
        }

        private string Cell(DataGridViewRow row, string columnName)
        {
            object value = row.Cells[columnName].Value;

            return value == null || value == DBNull.Value
                ? ""
                : value.ToString();
        }

        // ---------------------------------------------------------
        // SELECT VISIT AND SHOW DETAILS
        // ---------------------------------------------------------

        private void dgvHistory_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            if (dgvHistory.CurrentRow == null ||
                dgvHistory.CurrentRow.Tag == null ||
                !dgvHistory.CurrentRow.Visible)
            {
                ClearDetails();
                return;
            }

            int visitId;

            if (!int.TryParse(
                dgvHistory.CurrentRow.Tag.ToString(),
                out visitId))
            {
                ClearDetails();
                return;
            }

            ShowDetails(visitId);
        }

        private void ShowDetails(int visitId)
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            v.VisitDate,
                            v.ChiefComplaint,
                            v.Observations,
                            v.TreatmentPlan,
                            v.IsComplete,
                            p.FullName,
                            t.TypeName
                        FROM dbo.Visits v
                        INNER JOIN dbo.Appointments a
                            ON v.AppointmentId = a.AppointmentId
                        INNER JOIN dbo.Patients p
                            ON a.PatientId = p.PatientId
                        INNER JOIN dbo.AppointmentTypes t
                            ON a.TypeId = t.TypeId
                        INNER JOIN dbo.Providers pr
                            ON a.ProviderId = pr.ProviderId
                        WHERE v.VisitId = @VisitId";

                    if (UiSession.Role == UserRole.Provider)
                    {
                        query += " AND pr.UserId = @UserId";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                            visitId;

                        if (UiSession.Role == UserRole.Provider)
                        {
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                                UiSession.UserId;
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ClearDetails();
                                return;
                            }

                            string patient =
                                reader["FullName"].ToString();

                            string date =
                                Convert.ToDateTime(reader["VisitDate"])
                                    .ToString("MMM dd, yyyy");

                            string type =
                                reader["TypeName"].ToString();

                            string status =
                                Convert.ToBoolean(reader["IsComplete"])
                                    ? "Completed"
                                    : "Draft";

                            lblDetailMeta.Text =
                                patient + "  |  " + date +
                                "  |  " + type + "  |  " + status;

                            txtDComplaint.Text =
                                reader["ChiefComplaint"].ToString();

                            txtDObservations.Text =
                                reader["Observations"] == DBNull.Value
                                    ? ""
                                    : reader["Observations"].ToString();

                            txtDPlan.Text =
                                reader["TreatmentPlan"] == DBNull.Value
                                    ? ""
                                    : reader["TreatmentPlan"].ToString();
                        }
                    }

                    txtDDiagnoses.Text =
                        LoadDiagnoses(connection, visitId);

                    txtDRx.Text =
                        LoadPrescriptions(connection, visitId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to display visit details.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string LoadDiagnoses(
            SqlConnection connection,
            int visitId)
        {
            StringBuilder result = new StringBuilder();

            string query = @"
                SELECT Description
                FROM dbo.Diagnoses
                WHERE VisitId = @VisitId
                ORDER BY DiagnosisId";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    visitId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (result.Length > 0)
                            result.AppendLine();

                        result.Append("• ");
                        result.Append(reader["Description"].ToString());
                    }
                }
            }

            return result.Length == 0
                ? "No diagnoses recorded."
                : result.ToString();
        }

        private string LoadPrescriptions(
            SqlConnection connection,
            int visitId)
        {
            StringBuilder result = new StringBuilder();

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

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@VisitId", SqlDbType.Int).Value =
                    visitId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (result.Length > 0)
                            result.AppendLine().AppendLine();

                        result.Append(reader["MedicationName"].ToString());

                        AppendField(result, "Dosage", reader["Dosage"]);
                        AppendField(result, "Frequency", reader["Frequency"]);
                        AppendField(result, "Duration", reader["Duration"]);
                        AppendField(result, "Instructions", reader["Instructions"]);
                    }
                }
            }

            return result.Length == 0
                ? "No prescriptions recorded."
                : result.ToString();
        }

        private void AppendField(
            StringBuilder result,
            string label,
            object value)
        {
            if (value == null || value == DBNull.Value)
                return;

            string text = value.ToString().Trim();

            if (text.Length > 0)
            {
                result.AppendLine();
                result.Append(label + ": " + text);
            }
        }

        private void ClearDetails()
        {
            lblDetailMeta.Text = "Select a visit to see its record.";

            txtDComplaint.Clear();
            txtDObservations.Clear();
            txtDDiagnoses.Clear();
            txtDPlan.Clear();
            txtDRx.Clear();
        }
    }
}
