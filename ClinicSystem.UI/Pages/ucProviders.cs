
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI.Pages
{
    public partial class ucProviders : BasePage
    {
        public ucProviders()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Providers";
            PageBreadcrumb = "Home  /  Providers";

            dgvProviders.AutoGenerateColumns = false;
            dgvProviders.ReadOnly = true;
            dgvProviders.AllowUserToAddRows = false;
            dgvProviders.AllowUserToDeleteRows = false;
            dgvProviders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProviders.MultiSelect = false;

            cmbStatus.SelectedIndex = 0;

            txtSearch.TextChanged += delegate
            {
                ApplyFilters();
            };

            cmbStatus.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };

            dgvProviders.SelectionChanged += delegate
            {
                UpdateToggleText();
            };

            Load += delegate
            {
                LoadProviders();
            };
        }

        private void LoadProviders()
        {
            try
            {
                DataTable providersTable = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            p.ProviderId,
                            u.FullName,
                            p.Specialty,
                            p.ContactNumber,
                            p.IsActive AS ProviderActive,
                            u.IsActive AS UserActive
                        FROM dbo.Providers p
                        INNER JOIN dbo.Users u
                            ON p.UserId = u.UserId
                        WHERE u.RoleId = 3
                        ORDER BY u.FullName";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(providersTable);
                    }

                    dgvProviders.Rows.Clear();

                    foreach (DataRow provider in providersTable.Rows)
                    {
                        int providerId =
                            Convert.ToInt32(provider["ProviderId"]);

                        string name =
                            Convert.ToString(provider["FullName"]);

                        string specialty =
                            Convert.ToString(provider["Specialty"]);

                        string contact =
                            Convert.ToString(provider["ContactNumber"]);

                        bool providerActive =
                            Convert.ToBoolean(provider["ProviderActive"]);

                        bool userActive =
                            Convert.ToBoolean(provider["UserActive"]);

                        bool active = providerActive && userActive;

                        DataGridViewRow row = new DataGridViewRow();

                        row.CreateCells(
                            dgvProviders,
                            name,
                            specialty,
                            contact,
                            "Loading...",
                            "Loading...",
                            active ? "Active" : "Inactive");

                        row.Tag = providerId;

                        dgvProviders.Rows.Add(row);
                    }

                    LoadProviderAvailability(connection);
                }

                ApplyFilters();
                UpdateToggleText();

                ThemeHelper.EnableStatusColors(
                    dgvProviders, "colStatus");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to load provider records because of a database error.\n\n" +
                    "Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while loading provider records.\n\n" +
                    "Please try again. If the problem continues, contact your system administrator.",
                    "Provider Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadProviderAvailability(
            SqlConnection connection)
        {
            foreach (DataGridViewRow row in dgvProviders.Rows)
            {
                if (row.Tag == null)
                    continue;

                int providerId = Convert.ToInt32(row.Tag);

                List<int> days = new List<int>();
                List<int> slotMinutes = new List<int>();

                using (SqlCommand command = new SqlCommand(
                    @"SELECT DISTINCT DayOfWeek, SlotMinutes
                      FROM dbo.ProviderAvailability
                      WHERE ProviderId = @ProviderId
                      ORDER BY DayOfWeek",
                    connection))
                {
                    command.Parameters.Add(
                        "@ProviderId", SqlDbType.Int).Value = providerId;

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int day =
                                Convert.ToInt32(reader["DayOfWeek"]);

                            int minutes =
                                Convert.ToInt32(reader["SlotMinutes"]);

                            if (!days.Contains(day))
                                days.Add(day);

                            if (!slotMinutes.Contains(minutes))
                                slotMinutes.Add(minutes);
                        }
                    }
                }

                row.Cells["colDays"].Value =
                    FormatWorkingDays(days);

                row.Cells["colSlot"].Value =
                    slotMinutes.Count == 0
                        ? "Not set"
                        : string.Join(", ",
                            slotMinutes.OrderBy(x => x)
                                .Select(x => x + " min"));
            }
        }

        private string FormatWorkingDays(List<int> days)
        {
            if (days.Count == 0)
                return "Not set";

            string[] dayNames =
            {
                "Mon", "Tue", "Wed",
                "Thu", "Fri", "Sat", "Sun"
            };

            List<string> names = new List<string>();

            foreach (int day in days.OrderBy(x => x))
            {
                if (day >= 1 && day <= 7)
                    names.Add(dayNames[day - 1]);
            }

            return string.Join(", ", names);
        }

        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim();
            string status = cmbStatus.Text;

            int shown = 0;

            foreach (DataGridViewRow row in dgvProviders.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string name =
                    Convert.ToString(row.Cells["colProvider"].Value);

                string specialty =
                    Convert.ToString(row.Cells["colSpecialty"].Value);

                string providerStatus =
                    Convert.ToString(row.Cells["colStatus"].Value);

                bool matchesSearch =
                    string.IsNullOrWhiteSpace(search) ||
                    name.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    specialty.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchesStatus =
                    status == "All providers" ||
                    providerStatus == status;

                bool visible = matchesSearch && matchesStatus;

                row.Visible = visible;

                if (visible)
                    shown++;
            }

            lblCount.Text = shown + " provider(s)";
        }

        private void UpdateToggleText()
        {
            DataGridViewRow row = GridHelper.Selected(dgvProviders);

            btnDeactivate.Text =
                row != null &&
                Convert.ToString(
                    row.Cells["colStatus"].Value) == "Inactive"
                    ? "Activate"
                    : "Deactivate";
        }

        private void btnAddProvider_Click(
            object sender, EventArgs e)
        {
            using (frmProviderSetup form =
                new frmProviderSetup(null))
            {
                form.ShowDialog(FindForm());
            }

            LoadProviders();
        }

        private void btnSetup_Click(
            object sender, EventArgs e)
        {
            DataGridViewRow row =
                GridHelper.Selected(dgvProviders);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select a provider first.",
                    "Provider",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string[] providerData =
            {
                Convert.ToString(row.Cells["colProvider"].Value),
                Convert.ToString(row.Cells["colSpecialty"].Value),
                Convert.ToString(row.Cells["colContact"].Value),
                Convert.ToString(row.Cells["colStatus"].Value)
            };

            using (var form = new frmProviderSetup(
                Convert.ToInt32(row.Tag),
                providerData))
            {
                form.ShowDialog(FindForm());
            }

            LoadProviders();
        }

        private void btnDeactivate_Click(
            object sender, EventArgs e)
        {
            DataGridViewRow row =
                GridHelper.Selected(dgvProviders);

            if (row == null)
            {
                MessageBox.Show(
                    "Please select a provider first.",
                    "Provider",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int providerId = Convert.ToInt32(row.Tag);

            string providerName =
                Convert.ToString(row.Cells["colProvider"].Value);

            bool deactivate =
                Convert.ToString(row.Cells["colStatus"].Value)
                == "Active";

            string question = deactivate
                ? "Deactivate " + providerName +
                  "?\n\nNew appointments cannot be booked with an inactive provider."
                : "Activate " + providerName + " again?";

            if (MessageBox.Show(
                question,
                "Provider",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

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
                            int userId;

                            using (SqlCommand findUser =
                                new SqlCommand(
                                    @"SELECT UserId
                                      FROM dbo.Providers
                                      WHERE ProviderId = @ProviderId",
                                    connection,
                                    transaction))
                            {
                                findUser.Parameters.Add(
                                    "@ProviderId", SqlDbType.Int).Value =
                                    providerId;

                                object result = findUser.ExecuteScalar();

                                if (result == null ||
                                    result == DBNull.Value)
                                {
                                    throw new InvalidOperationException(
                                        "The provider record could not be found. " +
                                        "Please refresh the provider list.");
                                }

                                userId = Convert.ToInt32(result);
                            }

                            using (SqlCommand updateProvider =
                                new SqlCommand(
                                    @"UPDATE dbo.Providers
                                      SET IsActive = @IsActive
                                      WHERE ProviderId = @ProviderId",
                                    connection,
                                    transaction))
                            {
                                updateProvider.Parameters.Add(
                                    "@IsActive", SqlDbType.Bit).Value =
                                    !deactivate;

                                updateProvider.Parameters.Add(
                                    "@ProviderId", SqlDbType.Int).Value =
                                    providerId;

                                int affectedRows =
                                    updateProvider.ExecuteNonQuery();

                                if (affectedRows == 0)
                                {
                                    throw new InvalidOperationException(
                                        "The provider status could not be updated.");
                                }
                            }

                            using (SqlCommand updateUser =
                                new SqlCommand(
                                    @"UPDATE dbo.Users
                                      SET IsActive = @IsActive
                                      WHERE UserId = @UserId",
                                    connection,
                                    transaction))
                            {
                                updateUser.Parameters.Add(
                                    "@IsActive", SqlDbType.Bit).Value =
                                    !deactivate;

                                updateUser.Parameters.Add(
                                    "@UserId", SqlDbType.Int).Value =
                                    userId;

                                int affectedRows =
                                    updateUser.ExecuteNonQuery();

                                if (affectedRows == 0)
                                {
                                    throw new InvalidOperationException(
                                        "The provider's user account could not be updated.");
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

                LoadProviders();

                MessageBox.Show(
                    providerName +
                    (deactivate
                        ? " has been deactivated."
                        : " has been activated."),
                    "Provider",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to update provider status because of a database error.\n\n" +
                    "Please check your database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Provider Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while updating provider status.\n\n" +
                    "Please try again.",
                    "Provider Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SafeRollback(SqlTransaction transaction)
        {
            try
            {
                if (transaction != null)
                    transaction.Rollback();
            }
            catch
            {
                // Preserve the original exception.
            }
        }
    }
}
