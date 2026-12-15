
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Administrator user management:
    /// view, search, add, edit, activate and deactivate users.
    /// </summary>
    public partial class ucUsers : BasePage
    {
        public ucUsers()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "User Management";
            PageBreadcrumb = "Home  /  User Management";

            dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;

            cmbRole.SelectedIndex = 0;

            ThemeHelper.EnableStatusColors(dgvUsers, "colStatus");

            txtSearch.TextChanged += delegate
            {
                ApplyFilters();
            };

            cmbRole.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };

            dgvUsers.SelectionChanged += delegate
            {
                UpdateToggleText();
            };

            Load += delegate
            {
                LoadUsers();
            };
        }

        // ---------------------------------------------------------
        // ERROR HANDLING
        // ---------------------------------------------------------

        private void ShowDatabaseError(string message)
        {
            MessageBox.Show(
                message + "\n\nPlease check the database connection and try again.",
                "User Management Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ShowApplicationError(string message)
        {
            MessageBox.Show(
                message + "\n\nAn unexpected application error occurred.",
                "User Management Error",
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
                // Preserve the original exception.
            }
        }

        // ---------------------------------------------------------
        // LOAD USERS
        // ---------------------------------------------------------

        private void LoadUsers()
        {
            try
            {
                dgvUsers.Rows.Clear();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    bool hasCreatedAt;

                    using (SqlCommand checkCommand =
                        new SqlCommand(
                            "SELECT CASE WHEN COL_LENGTH('dbo.Users', 'CreatedAt') IS NULL " +
                            "THEN 0 ELSE 1 END;",
                            connection))
                    {
                        hasCreatedAt =
                            Convert.ToInt32(checkCommand.ExecuteScalar()) == 1;
                    }

                    string createdExpression = hasCreatedAt
                        ? "CONVERT(varchar(20), u.CreatedAt, 101)"
                        : "CAST('' AS varchar(20))";

                    string query = @"
                        SELECT
                            u.UserId,
                            u.FullName,
                            u.Username,
                            r.RoleName,
                            u.IsActive,
                            " + createdExpression + @" AS CreatedDate
                        FROM dbo.Users u
                        INNER JOIN dbo.Roles r
                            ON u.RoleId = r.RoleId
                        ORDER BY u.FullName;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int userId =
                                Convert.ToInt32(reader["UserId"]);

                            string fullName =
                                Convert.ToString(reader["FullName"]);

                            string username =
                                Convert.ToString(reader["Username"]);

                            string role =
                                Convert.ToString(reader["RoleName"]);

                            string status =
                                Convert.ToBoolean(reader["IsActive"])
                                    ? "Active"
                                    : "Inactive";

                            string created =
                                reader["CreatedDate"] == DBNull.Value
                                    ? ""
                                    : Convert.ToString(reader["CreatedDate"]);

                            int index = dgvUsers.Rows.Add(
                                fullName,
                                username,
                                role,
                                status,
                                created
                            );

                            dgvUsers.Rows[index].Tag = userId;
                        }
                    }
                }

                ApplyFilters();
                UpdateToggleText();
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not load users from the database.");
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not load users.");
            }
        }

        // ---------------------------------------------------------
        // SEARCH AND ROLE FILTERS
        // ---------------------------------------------------------

        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim();
            string selectedRole = cmbRole.Text;

            int shown = 0;

            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string fullName = GridHelper.Cell(row, 0);
                string username = GridHelper.Cell(row, 1);
                string role = GridHelper.Cell(row, 2);

                bool matchesSearch =
                    fullName.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    username.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchesRole =
                    selectedRole == "All roles" ||
                    string.Equals(
                        role,
                        selectedRole,
                        StringComparison.OrdinalIgnoreCase);

                row.Visible = matchesSearch && matchesRole;

                if (row.Visible)
                    shown++;
            }

            lblCount.Text = shown + " user(s)";
        }

        // ---------------------------------------------------------
        // UPDATE ACTIVATE / DEACTIVATE BUTTON
        // ---------------------------------------------------------

        private void UpdateToggleText()
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);

            btnToggleActive.Text =
                row != null && GridHelper.Cell(row, 3) == "Inactive"
                    ? "Activate"
                    : "Deactivate";
        }

        // ---------------------------------------------------------
        // ADD USER
        // ---------------------------------------------------------

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new frmUserEditor(null))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        // ---------------------------------------------------------
        // EDIT USER
        // ---------------------------------------------------------

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "Edit User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int userId = Convert.ToInt32(row.Tag);

            using (var form = new frmUserEditor(
                new[]
                {
                    GridHelper.Cell(row, 0),
                    GridHelper.Cell(row, 1),
                    GridHelper.Cell(row, 2),
                    GridHelper.Cell(row, 3),
                    userId.ToString()
                }))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        // ---------------------------------------------------------
        // ACTIVATE / DEACTIVATE USER
        // ---------------------------------------------------------

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);

            if (row == null || row.Tag == null)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int userId = Convert.ToInt32(row.Tag);

            bool deactivate = GridHelper.Cell(row, 3) == "Active";

            // Prevent the current administrator from disabling their own login.
            if (deactivate && userId == UiSession.UserId)
            {
                MessageBox.Show(
                    "You cannot deactivate your own account while logged in.",
                    "User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string fullName = GridHelper.Cell(row, 0);

            string question = deactivate
                ? "Deactivate " + fullName +
                  "? They will no longer be able to log in."
                : "Activate " + fullName + " again?";

            if (MessageBox.Show(
                question,
                "User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            bool newActiveStatus = !deactivate;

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
                            string role = GridHelper.Cell(row, 2);

                            using (SqlCommand command =
                                new SqlCommand(@"
                                    UPDATE dbo.Users
                                    SET IsActive = @IsActive
                                    WHERE UserId = @UserId;",
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@IsActive", SqlDbType.Bit).Value =
                                    newActiveStatus;

                                command.Parameters.Add(
                                    "@UserId", SqlDbType.Int).Value =
                                    userId;

                                int affected = command.ExecuteNonQuery();

                                if (affected == 0)
                                {
                                    throw new InvalidOperationException(
                                        "The selected user was not found.");
                                }
                            }

                            // Keep the provider profile status synchronized.
                            if (string.Equals(
                                role,
                                "Provider",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                using (SqlCommand command =
                                    new SqlCommand(@"
                                        UPDATE dbo.Providers
                                        SET IsActive = @IsActive
                                        WHERE UserId = @UserId;",
                                        connection,
                                        transaction))
                                {
                                    command.Parameters.Add(
                                        "@IsActive", SqlDbType.Bit).Value =
                                        newActiveStatus;

                                    command.Parameters.Add(
                                        "@UserId", SqlDbType.Int).Value =
                                        userId;

                                    command.ExecuteNonQuery();
                                }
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

                LoadUsers();

                MessageBox.Show(
                    newActiveStatus
                        ? "User activated successfully."
                        : "User deactivated successfully.",
                    "User Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                ShowDatabaseError(
                    "Could not update the user's status.");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "User Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                ShowApplicationError(
                    "Could not update the user's status.");
            }
        }
    }
}
