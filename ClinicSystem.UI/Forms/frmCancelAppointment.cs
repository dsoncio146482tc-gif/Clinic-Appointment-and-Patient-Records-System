
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Cancel an appointment and save the reason to the database.
    /// </summary>
    public partial class frmCancelAppointment : Form
    {
        private readonly int _appointmentId;

        public frmCancelAppointment()
            : this(0, "Patient  |  Provider  |  Date and time")
        {
        }

        public frmCancelAppointment(string summary)
            : this(0, summary)
        {
        }

        public frmCancelAppointment(int appointmentId, string summary)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            _appointmentId = appointmentId;
            lblSummary.Text = summary;
        }

        public string Reason
        {
            get { return txtReason.Text.Trim(); }
        }

        private void btnKeep_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (Reason == "")
            {
                MessageBox.Show(
                    "Cancellation reason required.",
                    "Cancel Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtReason.Focus();
                return;
            }

            if (_appointmentId <= 0)
            {
                MessageBox.Show(
                    "Invalid appointment. Please select an appointment from the list.",
                    "Cancel Appointment",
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

                    const string query = @"
                        UPDATE dbo.Appointments
                        SET StatusId = @Cancelled,
                            CancellationReason = @Reason
                        WHERE AppointmentId = @AppointmentId
                          AND StatusId IN (
                              @Requested,
                              @Confirmed,
                              @CheckedIn,
                              @InProgress
                          );";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@AppointmentId", SqlDbType.Int).Value =
                            _appointmentId;

                        command.Parameters.Add(
                            "@Reason", SqlDbType.NVarChar, 500).Value =
                            Reason;

                        command.Parameters.Add(
                            "@Cancelled", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Cancelled;

                        command.Parameters.Add(
                            "@Requested", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Requested;

                        command.Parameters.Add(
                            "@Confirmed", SqlDbType.Int).Value =
                            (int)AppointmentStatus.Confirmed;

                        command.Parameters.Add(
                            "@CheckedIn", SqlDbType.Int).Value =
                            (int)AppointmentStatus.CheckedIn;

                        command.Parameters.Add(
                            "@InProgress", SqlDbType.Int).Value =
                            (int)AppointmentStatus.InProgress;

                        int affected = command.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            MessageBox.Show(
                                "This appointment cannot be cancelled. It may already be completed, cancelled, or marked as no-show.",
                                "Cancel Appointment",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Appointment cancelled successfully.",
                    "Cancel Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to cancel the appointment because of a database error. Please check your connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while cancelling the appointment. Please try again.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
