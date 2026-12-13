using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Block provider time (Provider): start, end and reason (ProviderBlockedTime).</summary>
    public partial class frmBlockTime : Form
    {
        public frmBlockTime()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
            dtpStart.Value = DateTime.Today.AddHours(13);
            dtpEnd.Value = DateTime.Today.AddHours(15);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value <= dtpStart.Value)
            {
                MessageBox.Show("The end time must be after the start time.", "Block My Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the blocked time was not saved because no database is connected yet.", "Block My Time",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
