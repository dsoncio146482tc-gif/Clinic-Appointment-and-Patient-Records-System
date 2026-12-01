using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Manage provider profile and availability (Administrator): Providers, ProviderAvailability
    /// (working days, hours, breaks, slot minutes) and ProviderBlockedTime.
    /// </summary>
    public partial class frmProviderSetup : Form
    {
        public frmProviderSetup() : this(null)
        {
        }

        /// <param name="row">User account, specialty, contact, status. Null when adding a new provider.</param>
        public frmProviderSetup(string[] row)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            GridHelper.Fill(dgvWeekly, DemoData.WeeklyHours());
            GridHelper.Fill(dgvBlocked, DemoData.BlockedTime());
            dgvWeekly.RowTemplate.Height = 30;
            foreach (DataGridViewRow r in dgvWeekly.Rows) r.Height = 30;

            // Hours, breaks, slot length and blocked time can be edited in the grids.
            foreach (DataGridViewColumn col in new DataGridViewColumn[] { colStart, colEnd, colBreakStart, colBreakEnd, colSlot, colBlockFrom, colBlockTo, colBlockReason })
                col.ReadOnly = false;
            dgvBlocked.ReadOnly = false;

            cmbUser.SelectedIndex = 0;
            if (row != null)
            {
                cmbUser.Text = row[0];
                txtSpecialty.Text = row[1];
                txtContact.Text = row[2];
                chkActive.Checked = row[3] == "Active";
            }
            else
            {
                lblTitle.Text = "Add Provider";
            }
        }

        private void btnAddBlock_Click(object sender, EventArgs e)
        {
            string now = DateTime.Today.ToString("MM/dd") + " 09:00 AM";
            string later = DateTime.Today.ToString("MM/dd") + " 05:00 PM";
            int index = dgvBlocked.Rows.Add(now, later, "Reason");
            dgvBlocked.CurrentCell = dgvBlocked.Rows[index].Cells[2];
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtSpecialty.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the provider's specialty.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the provider was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
