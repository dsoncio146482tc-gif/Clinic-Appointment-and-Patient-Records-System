using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Provider profile plus working days, hours, breaks, appointment types and blocked time (FR-07 to FR-09).</summary>
    public partial class frmProviderSetup : Form
    {
        public frmProviderSetup() : this(null)
        {
        }

        /// <param name="row">Name, specialty, contact, duration, status. Null when adding a new provider.</param>
        public frmProviderSetup(string[] row)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            cmbDuration.SelectedIndex = 1;
            GridHelper.Fill(dgvWeekly, DemoData.WeeklyHours());
            GridHelper.Fill(dgvTypes, DemoData.AppointmentTypes());
            GridHelper.Fill(dgvBlocked, DemoData.BlockedTime());

            // Times, types and blocked time can be edited in the grids.
            foreach (DataGridViewColumn col in new DataGridViewColumn[] { colStart, colEnd, colBreakStart, colBreakEnd, colTypeName, colTypeMinutes, colBlockFrom, colBlockTo, colBlockReason })
                col.ReadOnly = false;
            dgvTypes.ReadOnly = false;
            dgvBlocked.ReadOnly = false;

            if (row != null)
            {
                Text = "Provider Profile and Schedule";
                txtName.Text = row[0];
                txtSpecialty.Text = row[1];
                txtContact.Text = row[2];
                cmbDuration.Text = row[3];
                chkActive.Checked = row[4] == "Active";
            }
            else
            {
                lblTitle.Text = "Add Provider";
            }
        }

        private void btnAddBlock_Click(object sender, EventArgs e)
        {
            int index = dgvBlocked.Rows.Add(DateTime.Today.ToString("MM/dd/yyyy"), DateTime.Today.ToString("MM/dd/yyyy"), "Meeting");
            dgvBlocked.CurrentCell = dgvBlocked.Rows[index].Cells[0];
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtSpecialty.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the provider's name and specialty.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the provider was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
