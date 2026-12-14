using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Update patient profile and consent (Receptionist). Shows the patient's details, profile
    /// (allergies, medical history, notes) and appointment history. Visit notes are not shown here.
    /// </summary>
    public partial class frmPatientProfile : Form
    {
        public frmPatientProfile() : this("P-0000", "Patient Name", "01/01/2000", "-", "-", "Yes", "Active")
        {
        }

        public frmPatientProfile(string number, string name, string birth, string contact, string emergency, string consent, string status)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            lblPatientName.Text = name;
            lblPatientMeta.Text = number + "  |  " + status;

            string first, last;
            SplitName(name, out first, out last);
            txtFirstName.Text = first;
            txtLastName.Text = last;

            DateTime parsed;
            if (DateTime.TryParse(birth, out parsed)) dtpBirthDate.Value = parsed;
            txtContact.Text = contact;

            // The grid shows "Name, number"; the profile keeps them in two fields.
            int comma = emergency.IndexOf(',');
            txtEmName.Text = comma > 0 ? emergency.Substring(0, comma).Trim() : emergency;
            txtEmNumber.Text = comma > 0 ? emergency.Substring(comma + 1).Trim() : "";

            chkConsent.Checked = consent == "Yes";
            dtpConsentDate.Value = DateTime.Today.AddYears(-1);
            chkActive.Checked = status == "Active";

            txtAllergies.Text = "Sample: no known drug allergies.";
            txtHistory.Text = "Sample medical history text.";
            txtNotes.Text = "Sample notes text.";

            GridHelper.Fill(dgvAppts, DemoData.AppointmentHistory());
            ThemeHelper.EnableStatusColors(dgvAppts, "colApptStatus");
        }

        /// <summary>Splits a display name such as "Sample Patient One" into first name "Sample Patient" and last name "One".</summary>
        private static void SplitName(string fullName, out string first, out string last)
        {
            string name = (fullName ?? "").Trim();
            int space = name.LastIndexOf(' ');
            first = space < 0 ? name : name.Substring(0, space).Trim();
            last = space < 0 ? "" : name.Substring(space + 1).Trim();
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" || txtContact.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the first name, last name and the contact number.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the profile was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
