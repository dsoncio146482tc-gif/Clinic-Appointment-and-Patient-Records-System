
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Create or edit a database user account.
    /// </summary>
    public partial class frmUserEditor : Form
    {
        private const int PasswordIterations = 100000;

        private readonly bool _isNew;
        private readonly int _userId;
        private bool _isProvider;

        public frmUserEditor() : this(null)
        {
        }

        public frmUserEditor(string[] row)
        {
            _isNew = row == null;
            _userId = 0;

            InitializeComponent();
            ThemeHelper.Apply(this);

            cmbRole.SelectedIndex = 1;
            chkActive.Checked = true;

            txtFirstName.MaxLength = 100;
            txtLastName.MaxLength = 100;
            txtUsername.MaxLength = 50;

            if (!_isNew)
            {
                int parsedUserId;

                if (row.Length < 5 ||
                    !int.TryParse(row[4], out parsedUserId))
                {
                    MessageBox.Show(
                        "The selected user's ID is missing. Please reopen the user record.",
                        "User record",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Load += (s, e) => Close();
                    return;
                }

                // Assign the ID after successful validation.
                _userId = parsedUserId;

                lblTitle.Text = "Edit User";

                string first;
                string last;

                SplitName(row[0], out first, out last);

                txtFirstName.Text = first;
                txtLastName.Text = last;
                txtUsername.Text = row[1];
                cmbRole.Text = row[2];

                chkActive.Checked =
                    string.Equals(
                        row[3],
                        "Active",
                        StringComparison.OrdinalIgnoreCase);

                txtPassword.Text = "";
                txtConfirm.Text = "";

                lblNote.Text =
                    "Leave both password fields blank to keep the current password.";

                LoadProviderStatus();
            }
            else
            {
                lblTitle.Text = "Add User";
                lblNote.Text =
                    "Passwords are stored as salted PBKDF2-SHA256 hashes.";
            }
        }

        private static void SplitName(
            string fullName,
            out string first,
            out string last)
        {
            string name = (fullName ?? "").Trim();

            int space = name.LastIndexOf(' ');

            if (space < 0)
            {
                first = name;
                last = "";
            }
            else
            {
                first = name.Substring(0, space).Trim();
                last = name.Substring(space + 1).Trim();
            }
        }

        private void LoadProviderStatus()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT COUNT(1)
                      FROM dbo.Providers
                      WHERE UserId = @UserId;",
                    connection))
                {
                    command.Parameters.Add("@UserId", SqlDbType.Int)
                        .Value = _userId;

                    connection.Open();

                    _isProvider =
                        Convert.ToInt32(command.ExecuteScalar()) > 0;
                }

                if (_isProvider)
                {
                    cmbRole.Enabled = false;
                    lblRoleHint.Text =
                        "Provider role is managed through the Providers page.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not check the provider profile.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Load += (s, e) => Close();
            }
        }

        private static int GetRoleId(string roleName)
        {
            if (string.Equals(
                roleName, "Administrator",
                StringComparison.OrdinalIgnoreCase))
                return 1;

            if (string.Equals(
                roleName, "Receptionist",
                StringComparison.OrdinalIgnoreCase))
                return 2;

            if (string.Equals(
                roleName, "Provider",
                StringComparison.OrdinalIgnoreCase))
                return 3;

            return 0;
        }

        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator generator =
                RandomNumberGenerator.Create())
            {
                generator.GetBytes(salt);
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
                   PasswordIterations + "$" +
                   Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(hash);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirm.Text;

            if (firstName.Length == 0 || lastName.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the user's first and last name.",
                    "Missing information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (firstName.Length + lastName.Length + 1 > 100)
            {
                MessageBox.Show(
                    "The full name cannot exceed 100 characters.",
                    "Invalid name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (username.Length == 0)
            {
                MessageBox.Show(
                    "Please enter a username.",
                    "Missing information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (username.Length > 50)
            {
                MessageBox.Show(
                    "The username cannot exceed 50 characters.",
                    "Invalid username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int roleId = GetRoleId(cmbRole.Text);

            if (roleId == 0)
            {
                MessageBox.Show(
                    "Please select a valid role.",
                    "Invalid role",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_isNew && roleId == 3)
            {
                MessageBox.Show(
                    "Create Provider accounts through the Providers page. " +
                    "A provider account also requires a provider profile.",
                    "Provider account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (_isProvider && roleId != 3)
            {
                MessageBox.Show(
                    "A linked provider account must keep the Provider role.",
                    "Role cannot be changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_isNew && password.Length == 0)
            {
                MessageBox.Show(
                    "Please enter a password.",
                    "Missing password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password.Length > 0 && password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_isNew && confirmPassword.Length == 0)
            {
                MessageBox.Show(
                    "Please confirm the password.",
                    "Missing confirmation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SaveUser(
                firstName + " " + lastName,
                username,
                roleId,
                password);
        }

        private void SaveUser(
            string fullName,
            string username,
            int roleId,
            string password)
        {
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
                            if (_isNew)
                            {
                                string passwordHash =
                                    HashPassword(password);

                                using (SqlCommand command =
                                    new SqlCommand(
                                        @"INSERT INTO dbo.Users
                                          (Username, PasswordHash, FullName,
                                           RoleId, IsActive)
                                          VALUES
                                          (@Username, @PasswordHash, @FullName,
                                           @RoleId, @IsActive);",
                                        connection,
                                        transaction))
                                {
                                    command.Parameters.Add(
                                        "@Username",
                                        SqlDbType.VarChar, 50)
                                        .Value = username;

                                    command.Parameters.Add(
                                        "@PasswordHash",
                                        SqlDbType.VarChar, 256)
                                        .Value = passwordHash;

                                    command.Parameters.Add(
                                        "@FullName",
                                        SqlDbType.NVarChar, 100)
                                        .Value = fullName;

                                    command.Parameters.Add(
                                        "@RoleId",
                                        SqlDbType.Int)
                                        .Value = roleId;

                                    command.Parameters.Add(
                                        "@IsActive",
                                        SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    command.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string sql;

                                if (password.Length > 0)
                                {
                                    sql =
                                        @"UPDATE dbo.Users
                                          SET Username = @Username,
                                              FullName = @FullName,
                                              RoleId = @RoleId,
                                              IsActive = @IsActive,
                                              PasswordHash = @PasswordHash
                                          WHERE UserId = @UserId;";
                                }
                                else
                                {
                                    sql =
                                        @"UPDATE dbo.Users
                                          SET Username = @Username,
                                              FullName = @FullName,
                                              RoleId = @RoleId,
                                              IsActive = @IsActive
                                          WHERE UserId = @UserId;";
                                }

                                using (SqlCommand command =
                                    new SqlCommand(
                                        sql,
                                        connection,
                                        transaction))
                                {
                                    command.Parameters.Add(
                                        "@Username",
                                        SqlDbType.VarChar, 50)
                                        .Value = username;

                                    command.Parameters.Add(
                                        "@FullName",
                                        SqlDbType.NVarChar, 100)
                                        .Value = fullName;

                                    command.Parameters.Add(
                                        "@RoleId",
                                        SqlDbType.Int)
                                        .Value = roleId;

                                    command.Parameters.Add(
                                        "@IsActive",
                                        SqlDbType.Bit)
                                        .Value = chkActive.Checked;

                                    command.Parameters.Add(
                                        "@UserId",
                                        SqlDbType.Int)
                                        .Value = _userId;

                                    if (password.Length > 0)
                                    {
                                        command.Parameters.Add(
                                            "@PasswordHash",
                                            SqlDbType.VarChar, 256)
                                            .Value = HashPassword(password);
                                    }

                                    if (command.ExecuteNonQuery() == 0)
                                    {
                                        throw new Exception(
                                            "The user record could not be found.");
                                    }
                                }

                                if (_isProvider)
                                {
                                    using (SqlCommand command =
                                        new SqlCommand(
                                            @"UPDATE dbo.Providers
                                              SET IsActive = @IsActive
                                              WHERE UserId = @UserId;",
                                            connection,
                                            transaction))
                                    {
                                        command.Parameters.Add(
                                            "@IsActive",
                                            SqlDbType.Bit)
                                            .Value = chkActive.Checked;

                                        command.Parameters.Add(
                                            "@UserId",
                                            SqlDbType.Int)
                                            .Value = _userId;

                                        command.ExecuteNonQuery();
                                    }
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

                MessageBox.Show(
                    _isNew
                        ? "User account created successfully."
                        : "User account updated successfully.",
                    "Save successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "That username is already in use. Please choose another username.",
                        "Duplicate username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Could not save the user account.\n\n" + ex.Message,
                        "Database error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the user account.\n\n" + ex.Message,
                    "Save error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
