using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Settings (Administrator): clinic information and receipt text.</summary>
    public partial class ucSettings : BasePage
    {
        public ucSettings()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Settings";
            PageBreadcrumb = "Home  /  Settings";

            txtClinicName.Text = "CareFirst Clinic";
            txtClinicContact.Text = "(082) 000 0000";
            txtClinicAddress.Text = "Sample Street, Davao City";
            txtClinicEmail.Text = "clinic@example.com";
            txtReceiptHeader.Text = "CareFirst Clinic - Official Receipt";
            txtReceiptFooter.Text = "Thank you. Please keep this receipt for your records.";
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (txtClinicName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the clinic name.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the settings were not saved because no database is connected yet.", "Settings",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
