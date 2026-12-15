
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    public partial class frmProviderSetup : Form
    {
        private const string NoTime = "-";
        private const string TimeFormat = "hh:mm tt";
        private const int PasswordIterations = 100000;

        private const string DefaultProviderPassword = "demo123";

        private static readonly string[] DefaultTimes =
        {
            "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30"
        };

        private static readonly string[] Days =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday",
            "Friday", "Saturday", "Sunday"
        };

        private bool _updatingWeekly;
        private readonly int _providerId;

        public frmProviderSetup() : this(0, null)
        {
        }

        public frmProviderSetup(string[] row) : this(0, row)
        {
        }

        public frmProviderSetup(int providerId, string[] row)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            _providerId = providerId;

            string[] times = BuildTimeList();

            foreach (DataGridViewComboBoxColumn col in
                new DataGridViewComboBoxColumn[]
                {
                    colStart, colEnd, colBreakStart, colBreakEnd
                })
            {
                col.Items.Clear();
                col.Items.AddRange(times);
            }

            colSlot.ReadOnly = false;
            dgvWeekly.ReadOnly = false;
            dgvBlocked.ReadOnly = false;

            foreach (DataGridViewColumn col in new DataGridViewColumn[]
            {
                colStart, colEnd, colBreakStart, colBreakEnd,
                colSlot, colBlockFrom, colBlockTo, colBlockReason
            })
            {
                col.ReadOnly = false;
            }

            dgvWeekly.RowTemplate.Height = 30;
            dgvWeekly.AllowUserToAddRows = false;
            dgvWeekly.AllowUserToDeleteRows = false;

            dgvBlocked.AllowUserToAddRows = false;
            dgvBlocked.AllowUserToDeleteRows = false;

            InitializeWeeklyRows();

            if (_providerId > 0)
            {
                Text = "Provider Profile and Schedule";
                LoadProvider();
            }
            else
            {
                lblTitle.Text = "Add Provider";
                chkActive.Checked = true;
            }
        }

        private static string[] BuildTimeList()
        {
            var list = new string[97];
            list[0] = NoTime;

            DateTime time = new DateTime(2000, 1, 1);

            for (int i = 1; i < list.Length; i++)
            {
                list[i] = time.ToString(
                    TimeFormat, CultureInfo.InvariantCulture);

                time = time.AddMinutes(15);
            }

            return list;
        }

        private void InitializeWeeklyRows()
        {
            dgvWeekly.Rows.Clear();

            for (int i = 0; i < Days.Length; i++)
            {
                int index = dgvWeekly.Rows.Add(
                    false,
                    Days[i],
                    NoTime,
                    NoTime,
                    NoTime,
                    NoTime,
                    "30");

                dgvWeekly.Rows[index].Height = 30;
            }
        }

        private static bool TryTime(object value, out DateTime time)
        {
            return DateTime.TryParseExact(
                Convert.ToString(value),
                TimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out time);
        }

        private static void SplitName(
            string fullName, out string first, out string last)
        {
            string name = (fullName ?? "").Trim();

            if (name.StartsWith(
                "Dr. ", StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(4).Trim();
            }

            int space = name.LastIndexOf(' ');

            first = space < 0
                ? name
                : name.Substring(0, space).Trim();

            last = space < 0
                ? ""
                : name.Substring(space + 1).Trim();
        }

        private static void SafeRollback(SqlTransaction transaction)
        {
            if (transaction == null)
                return;

            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Preserve the original exception.
            }
        }

        // ---------- Weekly schedule ----------

        private void dgvWeekly_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (dgvWeekly.IsCurrentCellDirty &&
                dgvWeekly.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvWeekly.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvWeekly_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (_updatingWeekly || e.RowIndex < 0 ||
                e.ColumnIndex != colWorking.Index)
                return;

            DataGridViewRow row = dgvWeekly.Rows[e.RowIndex];

            bool working = Convert.ToBoolean(
                row.Cells[colWorking.Index].Value);

            DataGridViewColumn[] columns =
            {
                colStart, colEnd, colBreakStart, colBreakEnd, colSlot
            };

            _updatingWeekly = true;

            try
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    DataGridViewCell cell =
                        row.Cells[columns[i].Index];

                    string current = Convert.ToString(cell.Value);

                    if (!working)
                        cell.Value = NoTime;
                    else if (string.IsNullOrWhiteSpace(current) ||
                             current == NoTime)
                        cell.Value = DefaultTimes[i];
                }
            }
            finally
            {
                _updatingWeekly = false;
            }
        }

        private void dgvWeekly_CellBeginEdit(
            object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex == colWorking.Index ||
                e.ColumnIndex == colDay.Index)
                return;

            object value = dgvWeekly.Rows[e.RowIndex]
                .Cells[colWorking.Index].Value;

            if (value == null || !Convert.ToBoolean(value))
                e.Cancel = true;
        }

        private void dgvWeekly_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (!(dgvWeekly.Columns[e.ColumnIndex]
                is DataGridViewComboBoxColumn))
                return;

            ComboBox combo = dgvWeekly.EditingControl as ComboBox;

            if (combo != null)
                combo.DroppedDown = true;
        }

        private void dgvWeekly_DataError(
            object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private bool ValidateWeekly()
        {
            foreach (DataGridViewRow row in dgvWeekly.Rows)
            {
                if (!Convert.ToBoolean(
                    row.Cells[colWorking.Index].Value))
                    continue;

                string day = Convert.ToString(
                    row.Cells[colDay.Index].Value);

                DateTime start, end, breakStart, breakEnd;

                if (!TryTime(row.Cells[colStart.Index].Value, out start) ||
                    !TryTime(row.Cells[colEnd.Index].Value, out end))
                {
                    return Warn(
                        "Please choose a start and end time for " + day + ".",
                        row);
                }

                if (end <= start)
                {
                    return Warn(
                        "The end time must be later than the start time on " +
                        day + ".", row);
                }

                bool hasBreakStart =
                    TryTime(row.Cells[colBreakStart.Index].Value,
                        out breakStart);

                bool hasBreakEnd =
                    TryTime(row.Cells[colBreakEnd.Index].Value,
                        out breakEnd);

                if (hasBreakStart != hasBreakEnd)
                {
                    return Warn(
                        "Set both break times or leave both as '-'.",
                        row);
                }

                if (hasBreakStart &&
                    (breakEnd <= breakStart ||
                     breakStart < start ||
                     breakEnd > end))
                {
                    return Warn(
                        "The break on " + day +
                        " must be inside the working hours.",
                        row);
                }

                int slot;

                if (!int.TryParse(
                    Convert.ToString(row.Cells[colSlot.Index].Value),
                    out slot) || slot <= 0 || slot > 240)
                {
                    return Warn(
                        "Enter a valid slot length for " + day + ".",
                        row);
                }
            }

            return true;
        }

        private bool Warn(string message, DataGridViewRow row)
        {
            MessageBox.Show(
                message,
                "Working hours",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            dgvWeekly.CurrentCell = row.Cells[colWorking.Index];
            return false;
        }

        // ---------- Load existing provider ----------

        private void LoadProvider()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(@"
                        SELECT
                            u.FullName,
                            u.IsActive AS UserActive,
                            p.Specialty,
                            p.ContactNumber,
                            p.IsActive AS ProviderActive
                        FROM dbo.Providers p
                        INNER JOIN dbo.Users u ON p.UserId = u.UserId
                        WHERE p.ProviderId = @ProviderId;", connection))
                    {
                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value = _providerId;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "The selected provider could not be found.",
                                    "Provider",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                DialogResult = DialogResult.Cancel;
                                Close();
                                return;
                            }

                            string first, last;

                            SplitName(
                                Convert.ToString(reader["FullName"]),
                                out first, out last);

                            txtFirstName.Text = first;
                            txtLastName.Text = last;

                            txtSpecialty.Text =
                                Convert.ToString(reader["Specialty"]);

                            txtContact.Text =
                                reader["ContactNumber"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["ContactNumber"]);

                            chkActive.Checked =
                                Convert.ToBoolean(reader["ProviderActive"]) &&
                                Convert.ToBoolean(reader["UserActive"]);
                        }
                    }

                    LoadAvailability(connection);
                    LoadBlockedTimes(connection);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load provider information because the " +
                    "database could not be accessed. Please check your " +
                    "database connection and try again.",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading provider " +
                    "information.",
                    "Provider Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadAvailability(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(@"
                SELECT DayOfWeek, StartTime, EndTime,
                       BreakStart, BreakEnd, SlotMinutes
                FROM dbo.ProviderAvailability
                WHERE ProviderId = @ProviderId;", connection))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = _providerId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int day = Convert.ToInt32(reader["DayOfWeek"]);

                        if (day < 1 || day > 7)
                            continue;

                        DataGridViewRow row = dgvWeekly.Rows[day - 1];

                        row.Cells[colWorking.Index].Value = true;

                        TimeSpan start = (TimeSpan)reader["StartTime"];
                        TimeSpan end = (TimeSpan)reader["EndTime"];

                        row.Cells[colStart.Index].Value =
                            DateTime.Today.Add(start).ToString(
                                TimeFormat, CultureInfo.InvariantCulture);

                        row.Cells[colEnd.Index].Value =
                            DateTime.Today.Add(end).ToString(
                                TimeFormat, CultureInfo.InvariantCulture);

                        row.Cells[colBreakStart.Index].Value =
                            reader["BreakStart"] == DBNull.Value
                            ? NoTime
                            : DateTime.Today.Add(
                                (TimeSpan)reader["BreakStart"]).ToString(
                                    TimeFormat, CultureInfo.InvariantCulture);

                        row.Cells[colBreakEnd.Index].Value =
                            reader["BreakEnd"] == DBNull.Value
                            ? NoTime
                            : DateTime.Today.Add(
                                (TimeSpan)reader["BreakEnd"]).ToString(
                                    TimeFormat, CultureInfo.InvariantCulture);

                        row.Cells[colSlot.Index].Value =
                            Convert.ToString(reader["SlotMinutes"]);
                    }
                }
            }
        }

        private void LoadBlockedTimes(SqlConnection connection)
        {
            dgvBlocked.Rows.Clear();

            using (SqlCommand command = new SqlCommand(@"
                SELECT StartTime, EndTime, Reason
                FROM dbo.ProviderBlockedTime
                WHERE ProviderId = @ProviderId
                ORDER BY StartTime;", connection))
            {
                command.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = _providerId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int index = dgvBlocked.Rows.Add(
                            Convert.ToDateTime(reader["StartTime"])
                                .ToString("MM/dd/yyyy hh:mm tt"),
                            Convert.ToDateTime(reader["EndTime"])
                                .ToString("MM/dd/yyyy hh:mm tt"),
                            reader["Reason"] == DBNull.Value
                                ? ""
                                : Convert.ToString(reader["Reason"]));

                        dgvBlocked.Rows[index].Tag = true;
                    }
                }
            }
        }

        // ---------- Blocked time ----------

        private void btnAddBlock_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.Today.AddHours(9);
            DateTime end = DateTime.Today.AddHours(17);

            dgvBlocked.Rows.Add(
                start.ToString("MM/dd/yyyy hh:mm tt"),
                end.ToString("MM/dd/yyyy hh:mm tt"),
                "Reason");
        }

        private bool SaveBlockedTimes(
            SqlConnection connection,
            SqlTransaction transaction,
            int providerId)
        {
            using (SqlCommand delete = new SqlCommand(@"
                DELETE FROM dbo.ProviderBlockedTime
                WHERE ProviderId = @ProviderId;",
                connection, transaction))
            {
                delete.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                delete.ExecuteNonQuery();
            }

            foreach (DataGridViewRow row in dgvBlocked.Rows)
            {
                if (row.IsNewRow)
                    continue;

                DateTime start, end;

                string startText = Convert.ToString(
                    row.Cells[colBlockFrom.Index].Value);

                string endText = Convert.ToString(
                    row.Cells[colBlockTo.Index].Value);

                if (!DateTime.TryParseExact(
                    startText,
                    "MM/dd/yyyy hh:mm tt",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out start))
                {
                    MessageBox.Show(
                        "Invalid blocked-time start date. Use MM/dd/yyyy hh:mm AM/PM.",
                        "Blocked Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (!DateTime.TryParseExact(
                    endText,
                    "MM/dd/yyyy hh:mm tt",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out end))
                {
                    MessageBox.Show(
                        "Invalid blocked-time end date. Use MM/dd/yyyy hh:mm AM/PM.",
                        "Blocked Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                string reason = Convert.ToString(
                    row.Cells[colBlockReason.Index].Value).Trim();

                if (end <= start)
                {
                    MessageBox.Show(
                        "A blocked-time end must be later than its start.",
                        "Blocked Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (reason.Length > 200)
                {
                    MessageBox.Show(
                        "Blocked-time reason cannot exceed 200 characters.",
                        "Blocked Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                using (SqlCommand insert = new SqlCommand(@"
                    INSERT INTO dbo.ProviderBlockedTime
                        (ProviderId, StartTime, EndTime, Reason)
                    VALUES
                        (@ProviderId, @StartTime, @EndTime, @Reason);",
                    connection, transaction))
                {
                    insert.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value = providerId;

                    insert.Parameters.Add(
                        "@StartTime", SqlDbType.DateTime2).Value = start;

                    insert.Parameters.Add(
                        "@EndTime", SqlDbType.DateTime2).Value = end;

                    insert.Parameters.Add(
                        "@Reason", SqlDbType.NVarChar, 200).Value =
                        string.IsNullOrWhiteSpace(reason)
                            ? (object)DBNull.Value
                            : reason;

                    insert.ExecuteNonQuery();
                }
            }

            return true;
        }

        // ---------- Save weekly availability ----------

        private void SaveAvailability(
            SqlConnection connection,
            SqlTransaction transaction,
            int providerId)
        {
            using (SqlCommand delete = new SqlCommand(@"
                DELETE FROM dbo.ProviderAvailability
                WHERE ProviderId = @ProviderId;",
                connection, transaction))
            {
                delete.Parameters.Add(
                    "@ProviderId", SqlDbType.Int).Value = providerId;

                delete.ExecuteNonQuery();
            }

            foreach (DataGridViewRow row in dgvWeekly.Rows)
            {
                if (!Convert.ToBoolean(
                    row.Cells[colWorking.Index].Value))
                    continue;

                int day = row.Index + 1;

                DateTime start, end, breakStart, breakEnd;

                if (!TryTime(row.Cells[colStart.Index].Value, out start) ||
                    !TryTime(row.Cells[colEnd.Index].Value, out end))
                {
                    throw new InvalidOperationException(
                        "Invalid working hours for " +
                        Convert.ToString(row.Cells[colDay.Index].Value) + ".");
                }

                bool hasBreak =
                    TryTime(row.Cells[colBreakStart.Index].Value,
                        out breakStart);

                bool hasBreakEnd =
                    TryTime(row.Cells[colBreakEnd.Index].Value,
                        out breakEnd);

                if (hasBreak != hasBreakEnd)
                {
                    throw new InvalidOperationException(
                        "Both break times must be provided, or both left blank.");
                }

                int slot;

                if (!int.TryParse(
                    Convert.ToString(row.Cells[colSlot.Index].Value),
                    out slot) || slot <= 0 || slot > 240)
                {
                    throw new InvalidOperationException(
                        "Enter a valid slot length for " +
                        Convert.ToString(row.Cells[colDay.Index].Value) + ".");
                }

                using (SqlCommand insert = new SqlCommand(@"
                    INSERT INTO dbo.ProviderAvailability
                    (
                        ProviderId, DayOfWeek, StartTime, EndTime,
                        BreakStart, BreakEnd, SlotMinutes
                    )
                    VALUES
                    (
                        @ProviderId, @DayOfWeek, @StartTime, @EndTime,
                        @BreakStart, @BreakEnd, @SlotMinutes
                    );", connection, transaction))
                {
                    insert.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value = providerId;

                    insert.Parameters.Add(
                        "@DayOfWeek", SqlDbType.TinyInt).Value = day;

                    insert.Parameters.Add(
                        "@StartTime", SqlDbType.Time).Value = start.TimeOfDay;

                    insert.Parameters.Add(
                        "@EndTime", SqlDbType.Time).Value = end.TimeOfDay;

                    insert.Parameters.Add(
                        "@BreakStart", SqlDbType.Time).Value =
                        hasBreak
                            ? (object)breakStart.TimeOfDay
                            : DBNull.Value;

                    insert.Parameters.Add(
                        "@BreakEnd", SqlDbType.Time).Value =
                        hasBreak
                            ? (object)breakEnd.TimeOfDay
                            : DBNull.Value;

                    insert.Parameters.Add(
                        "@SlotMinutes", SqlDbType.Int).Value = slot;

                    insert.ExecuteNonQuery();
                }
            }
        }

        // ---------- New provider account ----------

        private static string CreateUsernameBase(
            string firstName, string lastName)
        {
            string source =
                (firstName + "." + lastName).ToLowerInvariant();

            StringBuilder result = new StringBuilder();

            foreach (char c in source)
            {
                if (char.IsLetterOrDigit(c) || c == '.')
                    result.Append(c);
            }

            string username = result.ToString().Trim('.');

            if (username.Length > 45)
                username = username.Substring(0, 45);

            return username;
        }

        private static string GetUniqueUsername(
            SqlConnection connection,
            SqlTransaction transaction,
            string firstName,
            string lastName)
        {
            string baseName = CreateUsernameBase(firstName, lastName);

            if (string.IsNullOrWhiteSpace(baseName))
                baseName = "provider";

            for (int i = 0; i < 10000; i++)
            {
                string username = i == 0
                    ? baseName
                    : baseName + i.ToString();

                if (username.Length > 50)
                    username = username.Substring(0, 50);

                using (SqlCommand command = new SqlCommand(@"
                    SELECT COUNT(*)
                    FROM dbo.Users
                    WHERE Username = @Username;",
                    connection, transaction))
                {
                    command.Parameters.Add(
                        "@Username", SqlDbType.NVarChar, 50).Value = username;

                    if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                        return username;
                }
            }

            throw new InvalidOperationException(
                "Could not generate a unique provider username.");
        }

        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            using (Rfc2898DeriveBytes derive =
                new Rfc2898DeriveBytes(
                    password,
                    salt,
                    PasswordIterations,
                    HashAlgorithmName.SHA256))
            {
                hash = derive.GetBytes(32);
            }

            return "PBKDF2-SHA256$" +
                PasswordIterations.ToString() + "$" +
                Convert.ToBase64String(salt) + "$" +
                Convert.ToBase64String(hash);
        }

        // ---------- Save button ----------

        private void btnSave_Click(object sender, EventArgs e)
        {
            dgvWeekly.EndEdit();
            dgvBlocked.EndEdit();

            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            string contact = txtContact.Text.Trim();

            if (first.Length == 0 || last.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the provider's first and last name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (specialty.Length == 0 || specialty.Length > 100)
            {
                MessageBox.Show(
                    "Please enter a specialty (maximum 100 characters).",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSpecialty.Focus();
                return;
            }

            if (contact.Length > 30)
            {
                MessageBox.Show(
                    "Contact number cannot exceed 30 characters.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtContact.Focus();
                return;
            }

            string fullName = "Dr. " + first + " " + last;

            if (fullName.Length > 100)
            {
                MessageBox.Show(
                    "The provider's full name cannot exceed 100 characters.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateWeekly())
                return;

            string newUsername = null;
            string temporaryPassword = null;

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
                            int providerId = _providerId;

                            if (providerId == 0)
                            {
                                newUsername = GetUniqueUsername(
                                    connection,
                                    transaction,
                                    first,
                                    last);

                                temporaryPassword =
                                    DefaultProviderPassword;

                                string passwordHash =
                                    HashPassword(temporaryPassword);

                                int userId;

                                using (SqlCommand command = new SqlCommand(@"
                                    INSERT INTO dbo.Users
                                        (RoleId, Username, PasswordHash,
                                         FullName, IsActive)
                                    OUTPUT INSERTED.UserId
                                    VALUES
                                        (3, @Username, @PasswordHash,
                                         @FullName, @IsActive);",
                                    connection, transaction))
                                {
                                    command.Parameters.Add(
                                        "@Username", SqlDbType.NVarChar, 50)
                                        .Value = newUsername;

                                    command.Parameters.Add(
                                        "@PasswordHash", SqlDbType.NVarChar, 256)
                                        .Value = passwordHash;

                                    command.Parameters.Add(
                                        "@FullName", SqlDbType.NVarChar, 100)
                                        .Value = fullName;

                                    command.Parameters.Add(
                                        "@IsActive", SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    userId = Convert.ToInt32(
                                        command.ExecuteScalar());
                                }

                                using (SqlCommand command = new SqlCommand(@"
                                    DECLARE @NewProvider TABLE
                                    (
                                        ProviderId INT
                                    );

                                    INSERT INTO dbo.Providers
                                        (UserId, Specialty, ContactNumber, IsActive)
                                    OUTPUT INSERTED.ProviderId
                                        INTO @NewProvider (ProviderId)
                                    VALUES
                                        (@UserId, @Specialty, @ContactNumber, @IsActive);

                                    SELECT ProviderId FROM @NewProvider;",
                                    connection, transaction))
                                {
                                    command.Parameters.Add(
                                        "@UserId", SqlDbType.Int).Value = userId;

                                    command.Parameters.Add(
                                        "@Specialty", SqlDbType.NVarChar, 100)
                                        .Value = specialty;

                                    command.Parameters.Add(
                                        "@ContactNumber", SqlDbType.NVarChar, 30)
                                        .Value = string.IsNullOrWhiteSpace(contact)
                                            ? (object)DBNull.Value
                                            : contact;

                                    command.Parameters.Add(
                                        "@IsActive", SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    providerId = Convert.ToInt32(
                                        command.ExecuteScalar());
                                }
                            }
                            else
                            {
                                using (SqlCommand command = new SqlCommand(@"
                                    UPDATE u
                                    SET u.FullName = @FullName,
                                        u.IsActive = @IsActive
                                    FROM dbo.Users u
                                    INNER JOIN dbo.Providers p
                                        ON p.UserId = u.UserId
                                    WHERE p.ProviderId = @ProviderId
                                      AND u.RoleId = 3;",
                                    connection, transaction))
                                {
                                    command.Parameters.Add(
                                        "@FullName", SqlDbType.NVarChar, 100)
                                        .Value = fullName;

                                    command.Parameters.Add(
                                        "@IsActive", SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    command.Parameters.Add(
                                        "@ProviderId", SqlDbType.Int)
                                        .Value = providerId;

                                    if (command.ExecuteNonQuery() == 0)
                                    {
                                        throw new InvalidOperationException(
                                            "The provider account could not be found.");
                                    }
                                }

                                using (SqlCommand command = new SqlCommand(@"
                                    UPDATE dbo.Providers
                                    SET Specialty = @Specialty,
                                        ContactNumber = @ContactNumber,
                                        IsActive = @IsActive
                                    WHERE ProviderId = @ProviderId;",
                                    connection, transaction))
                                {
                                    command.Parameters.Add(
                                        "@Specialty", SqlDbType.NVarChar, 100)
                                        .Value = specialty;

                                    command.Parameters.Add(
                                        "@ContactNumber", SqlDbType.NVarChar, 30)
                                        .Value = string.IsNullOrWhiteSpace(contact)
                                            ? (object)DBNull.Value
                                            : contact;

                                    command.Parameters.Add(
                                        "@IsActive", SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    command.Parameters.Add(
                                        "@ProviderId", SqlDbType.Int)
                                        .Value = providerId;

                                    command.ExecuteNonQuery();
                                }
                            }

                            SaveAvailability(
                                connection, transaction, providerId);

                            if (!SaveBlockedTimes(
                                connection, transaction, providerId))
                            {
                                SafeRollback(transaction);
                                return;
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            SafeRollback(transaction);
                            throw;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(newUsername))
                {
                    MessageBox.Show(
                        "Provider account created successfully!\n\n" +
                        "Username: " + newUsername + "\n" +
                        "Default password: " + temporaryPassword +
                        "\n\nPlease provide these credentials securely " +
                        "to the provider. The provider should change this " +
                        "password after the first login.",
                        "Provider Account Created",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Provider profile and schedule updated successfully.",
                        "Provider Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to save provider information because a " +
                    "database operation failed. Please check the database " +
                    "connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving provider " +
                    "information. Please review the entered details and try again.",
                    "Provider Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
