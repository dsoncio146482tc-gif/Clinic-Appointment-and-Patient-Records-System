
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Administrator settings:
    /// clinic information, receipt text and appointment types.
    /// </summary>
    public partial class ucSettings : BasePage
    {
        public ucSettings()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Settings";
            PageBreadcrumb = "Home  /  Settings";

            ConfigureGrid();
            LoadSettings();
            LoadAppointmentTypes();
        }

        // ---------------------------------------------------------
        // ERROR HANDLING
        // ---------------------------------------------------------

        private void ShowDatabaseError(string action)
        {
            MessageBox.Show(
                action + "\n\nPlease check the database connection and try again.",
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowApplicationError(string action)
        {
            MessageBox.Show(
                action + "\n\nAn unexpected application error occurred.",
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void SafeRollback(SqlTransaction transaction)
        {
            if (transaction == null)
                return;

            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Preserve the original error if rollback also fails.
            }
        }

        // ---------------------------------------------------------
        // GRID CONFIGURATION
        // ---------------------------------------------------------

        private void ConfigureGrid()
        {
            dgvTypes.AllowUserToAddRows = false;
            dgvTypes.AllowUserToDeleteRows = false;
            dgvTypes.ReadOnly = false;
            dgvTypes.MultiSelect = false;
            dgvTypes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            colTypeName.ReadOnly = false;
            colTypeMinutes.ReadOnly = false;
            colTypeFee.ReadOnly = false;

            dgvTypes.Columns[0].ValueType = typeof(string);
            dgvTypes.Columns[1].ValueType = typeof(string);
            dgvTypes.Columns[2].ValueType = typeof(string);
        }

        // ---------------------------------------------------------
        // LOAD CLINIC SETTINGS
        // ---------------------------------------------------------

        private void LoadSettings()
        {
            string sql = @"
                SELECT SettingKey, SettingValue
                FROM dbo.ClinicSettings;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string key =
                                reader["SettingKey"].ToString();

                            string value =
                                reader["SettingValue"].ToString();

                            switch (key)
                            {
                                case "ClinicName":
                                    txtClinicName.Text = value;
                                    break;

                                case "ClinicContact":
                                    txtClinicContact.Text = value;
                                    break;

                                case "ClinicAddress":
                                    txtClinicAddress.Text = value;
                                    break;

                                case "ClinicEmail":
                                    txtClinicEmail.Text = value;
                                    break;

                                case "ReceiptHeader":
                                    txtReceiptHeader.Text = value;
                                    break;

                                case "ReceiptFooter":
                                    txtReceiptFooter.Text = value;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load clinic settings.");
            }
            catch (Exception)
            {
                ShowApplicationError("Unable to load clinic settings.");
            }
        }

        // ---------------------------------------------------------
        // SAVE ONE SETTING
        // ---------------------------------------------------------

        private void SaveSetting(
            SqlConnection connection,
            SqlTransaction transaction,
            string key,
            string value)
        {
            string sql = @"
                UPDATE dbo.ClinicSettings
                SET SettingValue = @Value
                WHERE SettingKey = @Key;

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO dbo.ClinicSettings
                        (SettingKey, SettingValue)
                    VALUES
                        (@Key, @Value);
                END;";

            using (SqlCommand command =
                new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add(
                    "@Key", SqlDbType.NVarChar, 100).Value = key;

                command.Parameters.Add(
                    "@Value", SqlDbType.NVarChar, 1000).Value = value;

                command.ExecuteNonQuery();
            }
        }

        // ---------------------------------------------------------
        // LOAD APPOINTMENT TYPES
        // ---------------------------------------------------------

        private void LoadAppointmentTypes()
        {
            dgvTypes.Rows.Clear();

            string sql = @"
                SELECT
                    TypeId,
                    TypeName,
                    DurationMinutes,
                    DefaultFee
                FROM dbo.AppointmentTypes
                ORDER BY TypeName;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int index = dgvTypes.Rows.Add(
                                reader["TypeName"].ToString(),
                                reader["DurationMinutes"].ToString(),
                                Convert.ToDecimal(
                                    reader["DefaultFee"]).ToString("0.00")
                            );

                            dgvTypes.Rows[index].Tag =
                                Convert.ToInt32(reader["TypeId"]);
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to load appointment types.");
            }
            catch (Exception)
            {
                ShowApplicationError("Unable to load appointment types.");
            }
        }

        // ---------------------------------------------------------
        // ADD APPOINTMENT TYPE
        // ---------------------------------------------------------

        private void btnAddType_Click(object sender, EventArgs e)
        {
            int index = dgvTypes.Rows.Add(
                "New type",
                "30",
                "0.00"
            );

            dgvTypes.CurrentCell =
                dgvTypes.Rows[index].Cells[0];

            dgvTypes.BeginEdit(true);
        }

        // ---------------------------------------------------------
        // REMOVE APPOINTMENT TYPE
        // ---------------------------------------------------------

        private void btnRemoveType_Click(object sender, EventArgs e)
        {
            if (dgvTypes.IsCurrentCellInEditMode)
                dgvTypes.EndEdit();

            DataGridViewRow row = GridHelper.Selected(dgvTypes);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select an appointment type first.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (row.Tag == null)
            {
                dgvTypes.Rows.Remove(row);
                return;
            }

            int typeId = Convert.ToInt32(row.Tag);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment type?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            string sql = @"
                IF EXISTS (
                    SELECT 1
                    FROM dbo.Appointments
                    WHERE TypeId = @TypeId
                )
                BEGIN
                    SELECT 1;
                END
                ELSE
                BEGIN
                    DELETE FROM dbo.AppointmentTypes
                    WHERE TypeId = @TypeId;

                    SELECT 0;
                END;";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@TypeId", SqlDbType.Int).Value = typeId;

                    connection.Open();

                    int inUse =
                        Convert.ToInt32(command.ExecuteScalar());

                    if (inUse == 1)
                    {
                        MessageBox.Show(
                            "This appointment type is already used by existing appointments. " +
                            "It cannot be deleted.",
                            "Cannot Delete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                LoadAppointmentTypes();

                MessageBox.Show(
                    "Appointment type deleted successfully.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to delete appointment type. It may be in use by existing appointments.");
            }
            catch (Exception)
            {
                ShowApplicationError("Unable to delete appointment type.");
            }
        }

        // ---------------------------------------------------------
        // VALIDATE APPOINTMENT TYPES
        // ---------------------------------------------------------

        private bool ValidateAppointmentTypes()
        {
            if (dgvTypes.IsCurrentCellInEditMode)
                dgvTypes.EndEdit();

            foreach (DataGridViewRow row in dgvTypes.Rows)
            {
                string name =
                    Convert.ToString(row.Cells[0].Value).Trim();

                string durationText =
                    Convert.ToString(row.Cells[1].Value).Trim();

                string feeText =
                    Convert.ToString(row.Cells[2].Value).Trim();

                int duration;
                decimal fee;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show(
                        "Appointment type name is required.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (name.Length > 100)
                {
                    MessageBox.Show(
                        "Appointment type name cannot exceed 100 characters.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (!int.TryParse(durationText, out duration) ||
                    duration <= 0)
                {
                    MessageBox.Show(
                        "Duration must be a positive whole number.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (!decimal.TryParse(
                    feeText,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out fee) || fee <= 0)
                {
                    MessageBox.Show(
                        "Default fee must be a valid amount greater than zero.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                foreach (DataGridViewRow other in dgvTypes.Rows)
                {
                    if (other.Index <= row.Index)
                        continue;

                    string otherName =
                        Convert.ToString(other.Cells[0].Value).Trim();

                    if (string.Equals(
                        name,
                        otherName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            "Duplicate appointment type names are not allowed.",
                            "Validation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return false;
                    }
                }
            }

            return true;
        }

        // ---------------------------------------------------------
        // SAVE APPOINTMENT TYPES
        // ---------------------------------------------------------

        private void SaveAppointmentTypes(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string insertSql = @"
                INSERT INTO dbo.AppointmentTypes
                    (TypeName, DurationMinutes, DefaultFee)
                VALUES
                    (@Name, @Duration, @Fee);";

            string updateSql = @"
                UPDATE dbo.AppointmentTypes
                SET
                    TypeName = @Name,
                    DurationMinutes = @Duration,
                    DefaultFee = @Fee
                WHERE TypeId = @TypeId;";

            foreach (DataGridViewRow row in dgvTypes.Rows)
            {
                string name =
                    Convert.ToString(row.Cells[0].Value).Trim();

                int duration =
                    Convert.ToInt32(row.Cells[1].Value);

                decimal fee =
                    Convert.ToDecimal(
                        Convert.ToString(row.Cells[2].Value),
                        System.Globalization.CultureInfo.CurrentCulture);

                string sql = row.Tag == null
                    ? insertSql
                    : updateSql;

                using (SqlCommand command =
                    new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add(
                        "@Name", SqlDbType.NVarChar, 100).Value = name;

                    command.Parameters.Add(
                        "@Duration", SqlDbType.Int).Value = duration;

                    SqlParameter feeParameter =
                        command.Parameters.Add(
                            "@Fee", SqlDbType.Decimal);

                    feeParameter.Precision = 10;
                    feeParameter.Scale = 2;
                    feeParameter.Value = fee;

                    if (row.Tag != null)
                    {
                        command.Parameters.Add(
                            "@TypeId", SqlDbType.Int).Value =
                            Convert.ToInt32(row.Tag);
                    }

                    command.ExecuteNonQuery();
                }
            }
        }

        // ---------------------------------------------------------
        // SAVE ALL SETTINGS
        // ---------------------------------------------------------

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClinicName.Text))
            {
                MessageBox.Show(
                    "Please enter the clinic name.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtClinicName.Text.Trim().Length > 100 ||
                txtClinicContact.Text.Trim().Length > 1000 ||
                txtClinicAddress.Text.Trim().Length > 1000 ||
                txtClinicEmail.Text.Trim().Length > 1000 ||
                txtReceiptHeader.Text.Trim().Length > 1000 ||
                txtReceiptFooter.Text.Trim().Length > 1000)
            {
                MessageBox.Show(
                    "One or more settings exceed the database's character limit.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string email = txtClinicEmail.Text.Trim();

            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    MailAddress address = new MailAddress(email);

                    if (address.Address != email)
                        throw new FormatException();
                }
                catch
                {
                    MessageBox.Show(
                        "Please enter a valid clinic email address.",
                        "Settings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            if (!ValidateAppointmentTypes())
                return;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        try
                        {
                            SaveSetting(connection, transaction,
                                "ClinicName", txtClinicName.Text.Trim());

                            SaveSetting(connection, transaction,
                                "ClinicContact", txtClinicContact.Text.Trim());

                            SaveSetting(connection, transaction,
                                "ClinicAddress", txtClinicAddress.Text.Trim());

                            SaveSetting(connection, transaction,
                                "ClinicEmail", txtClinicEmail.Text.Trim());

                            SaveSetting(connection, transaction,
                                "ReceiptHeader", txtReceiptHeader.Text.Trim());

                            SaveSetting(connection, transaction,
                                "ReceiptFooter", txtReceiptFooter.Text.Trim());

                            SaveAppointmentTypes(connection, transaction);

                            transaction.Commit();
                        }
                        catch
                        {
                            SafeRollback(transaction);
                            throw;
                        }
                    }
                }

                LoadAppointmentTypes();

                MessageBox.Show(
                    "Clinic settings and appointment types saved successfully.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError("Unable to save clinic settings and appointment types. Check for duplicate appointment type names or database constraints.");
            }
            catch (Exception)
            {
                ShowApplicationError("Unable to save clinic settings and appointment types.");
            }
        }
    }
}
