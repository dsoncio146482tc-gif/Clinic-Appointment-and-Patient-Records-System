using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Configure clinic settings (Administrator): clinic information, receipt text, appointment types and default fees.</summary>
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

            GridHelper.Fill(dgvTypes, DemoData.AppointmentTypes());
            dgvTypes.ReadOnly = false;
            foreach (DataGridViewColumn col in dgvTypes.Columns) col.ReadOnly = false;
        }

        private void btnAddType_Click(object sender, EventArgs e)
        {
            int index = dgvTypes.Rows.Add("New type", "30", "\u20B10.00");
            dgvTypes.CurrentCell = dgvTypes.Rows[index].Cells[0];
            dgvTypes.BeginEdit(true);
        }

        private void btnRemoveType_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvTypes);
            if (row == null)
            {
                MessageBox.Show("Please select an appointment type first.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            dgvTypes.Rows.Remove(row);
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
