using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Register patient: Patients table fields plus the optional patient profile (allergies, history, notes).</summary>
    public partial class frmPatientRegistration : Form
    {
        public frmPatientRegistration()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
            txtPatientNo.Text = "Generated on save";
            dtpBirthDate.MaxDate = DateTime.Today;
            dtpBirthDate.Value = DateTime.Today.AddYears(-30);
            dtpConsentDate.Value = DateTime.Today;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the patient's first and last name.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtContact.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the patient's contact number.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtEmergencyName.Text.Trim() == "" || txtEmergencyContact.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the emergency contact's name and number.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!chkConsent.Checked)
            {
                MessageBox.Show("Consent must be recorded before the patient's clinical record is created.", "Consent required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the patient was not saved because no database is connected yet.", "Save Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
