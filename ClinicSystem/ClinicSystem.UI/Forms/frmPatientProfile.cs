using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Patient profile: details, allergies/history/notes, appointment history and visit history.
    /// Visit notes are shown to Providers only (access control in the documentation).
    /// </summary>
    public partial class frmPatientProfile : Form
    {
        public frmPatientProfile() : this(UserRole.Receptionist, "P-0000", "Patient Name", "01/01/2000", "-", "-", "Active")
        {
        }

        public frmPatientProfile(UserRole role, string number, string name, string birth, string contact, string emergency, string status)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            lblPatientName.Text = name;
            lblPatientMeta.Text = number + "  |  " + status;
            lblBirthDateVal.Text = birth;
            lblContactVal.Text = contact;
            lblEmergencyVal.Text = emergency;
            lblConsentVal.Text = "Yes, recorded " + DateTime.Today.AddYears(-1).ToString("MM/dd/yyyy");
            lblStatusVal.Text = status;
            lblStatusVal.ForeColor = ThemeHelper.StatusColor(status);
            lblStatusVal.Font = AppTheme.BodyBold;

            txtAllergies.Text = "Sample: no known drug allergies.";
            txtHistory.Text = "Sample medical history text.";
            txtNotes.Text = "Sample notes text.";

            GridHelper.Fill(dgvAppts, DemoData.AppointmentHistory());
            ThemeHelper.EnableStatusColors(dgvAppts, "colApptStatus");

            bool canReadVisits = role == UserRole.Provider;
            dgvVisits.Visible = canReadVisits;
            lblVisitsLocked.Visible = !canReadVisits;
            if (canReadVisits)
                GridHelper.Fill(dgvVisits, DemoData.VisitHistory());

            // Administrators cannot edit clinical information.
            bool canEditClinical = role != UserRole.Administrator;
            txtAllergies.ReadOnly = !canEditClinical;
            txtHistory.ReadOnly = !canEditClinical;
            txtNotes.ReadOnly = !canEditClinical;
            btnSaveProfile.Visible = canEditClinical;
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("UI prototype: the profile was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
