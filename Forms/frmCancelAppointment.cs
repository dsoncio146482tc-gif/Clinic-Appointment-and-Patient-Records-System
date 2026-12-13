using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Cancel an appointment. A cancellation reason is required.</summary>
    public partial class frmCancelAppointment : Form
    {
        public frmCancelAppointment() : this("Patient  |  Provider  |  Date and time")
        {
        }

        public frmCancelAppointment(string summary)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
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
                MessageBox.Show("Cancellation reason required.", "Cancel Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReason.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
