using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Appointment list (Receptionist): book, reschedule and cancel with a reason.</summary>
    public partial class ucAppointments : BasePage
    {
        public ucAppointments()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Appointments";
            PageBreadcrumb = "Home  /  Appointments";

            GridHelper.Fill(dgvAppointments, DemoData.Appointments());
            ThemeHelper.EnableStatusColors(dgvAppointments, "colStatus");
            cmbProvider.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbProvider.SelectedIndexChanged += delegate { ApplyFilters(); };
            cmbStatus.SelectedIndexChanged += delegate { ApplyFilters(); };
            Load += delegate { ApplyFilters(); };
        }

        private void ApplyFilters()
        {
            string provider = cmbProvider.SelectedIndex > 0 ? cmbProvider.Text : "";
            int shown = GridHelper.Filter(dgvAppointments, txtSearch.Text, "colStatus", cmbStatus.Text);
            if (provider.Length > 0)
            {
                shown = 0;
                foreach (DataGridViewRow row in dgvAppointments.Rows)
                {
                    if (row.Visible && GridHelper.Cell(row, 3) != provider) row.Visible = false;
                    if (row.Visible) shown++;
                }
            }
            lblCount.Text = shown + " appointment(s)";
        }

        private string Summary(DataGridViewRow row)
        {
            return GridHelper.Cell(row, 2) + "  |  " + GridHelper.Cell(row, 3) + "  |  " + GridHelper.Cell(row, 0) + " " + GridHelper.Cell(row, 1);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var form = new frmBookAppointment(false, null))
                form.ShowDialog(FindForm());
        }

        private void btnReschedule_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvAppointments);
            if (row == null)
            {
                MessageBox.Show("Please select an appointment first.", "Reschedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string status = GridHelper.Cell(row, 5);
            if (status != "Requested" && status != "Confirmed")
            {
                MessageBox.Show("An appointment with the status \"" + status + "\" cannot be rescheduled.", "Reschedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmBookAppointment(true, Summary(row)))
                form.ShowDialog(FindForm());
        }

        private void btnCancelAppt_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvAppointments);
            if (row == null)
            {
                MessageBox.Show("Please select an appointment first.", "Cancel Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string status = GridHelper.Cell(row, 5);
            if (status != "Requested" && status != "Confirmed" && status != "Checked In")
            {
                MessageBox.Show("An appointment with the status \"" + status + "\" cannot be cancelled.", "Cancel Appointment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmCancelAppointment(Summary(row)))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    row.Cells[5].Value = "Cancelled";
            }
        }
    }
}
