
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Allows a logged-in provider to block their own schedule.
    /// </summary>
    public partial class frmBlockTime : Form
    {
        public frmBlockTime()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            dtpStart.Value = DateTime.Today.AddHours(13);
            dtpEnd.Value = DateTime.Today.AddHours(15);

            txtReason.MaxLength = 200;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStart.Value;
            DateTime end = dtpEnd.Value;
            string reason = txtReason.Text.Trim();

            // Validate the selected time range.
            if (end <= start)
            {
                MessageBox.Show(
                    "The end time must be after the start time.",
                    "Block My Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate the reason.
            if (reason.Length > 200)
            {
                MessageBox.Show(
                    "Reason cannot exceed 200 characters.",
                    "Block My Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtReason.Focus();
                return;
            }

            // Verify the logged-in user.
            if (UiSession.UserId <= 0 ||
                UiSession.Role != UserRole.Provider)
            {
                MessageBox.Show(
                    "Only a logged-in provider can block their own time.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int providerId;

                    // Find the active provider profile.
                    using (SqlCommand command = new SqlCommand(@"
                        SELECT ProviderId
                        FROM dbo.Providers
                        WHERE UserId = @UserId
                          AND IsActive = 1;",
                        connection))
                    {
                        command.Parameters.Add(
                            "@UserId", SqlDbType.Int).Value =
                            UiSession.UserId;

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show(
                                "No active provider profile was found for your account.",
                                "Provider Not Found",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        providerId = Convert.ToInt32(result);
                    }

                    // Save the blocked schedule.
                    using (SqlCommand command = new SqlCommand(@"
                        INSERT INTO dbo.ProviderBlockedTime
                        (
                            ProviderId,
                            StartTime,
                            EndTime,
                            Reason
                        )
                        VALUES
                        (
                            @ProviderId,
                            @StartTime,
                            @EndTime,
                            @Reason
                        );",
                        connection))
                    {
                        command.Parameters.Add(
                            "@ProviderId", SqlDbType.Int).Value =
                            providerId;

                        command.Parameters.Add(
                            "@StartTime", SqlDbType.DateTime2).Value =
                            start;

                        command.Parameters.Add(
                            "@EndTime", SqlDbType.DateTime2).Value =
                            end;

                        command.Parameters.Add(
                            "@Reason", SqlDbType.NVarChar, 200).Value =
                            string.IsNullOrWhiteSpace(reason)
                                ? (object)DBNull.Value
                                : reason;

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Your blocked time was saved successfully.",
                    "Block My Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Could not save your blocked time because of a database error. " +
                    "Please check your connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving your blocked time.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
