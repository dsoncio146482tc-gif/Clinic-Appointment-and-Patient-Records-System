using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Appointments (Receptionist): book, reschedule, or cancel with a reason, and confirm
    /// patient requests. Check-in and no-show are on Today's Schedule.
    /// </summary>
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
            GridHelper.Filter(dgvAppointments, txtSearch.Text, "colStatus", cmbStatus.Text);

            int shown = 0;
            string provider = cmbProvider.SelectedIndex > 0 ? cmbProvider.Text : "";
            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                if (row.Visible && provider.Length > 0 && GridHelper.Cell(row, 4) != provider)
                    row.Visible = false;
                if (row.Visible) shown++;
            }
            lblCount.Text = shown + " appointment(s)";
        }

        private string Summary(DataGridViewRow row)
        {
            return GridHelper.Cell(row, 3) + "  |  " + GridHelper.Cell(row, 4) + "  |  " + GridHelper.Cell(row, 0) + " " + GridHelper.Cell(row, 1);
        }

        private DataGridViewRow NeedSelection(string title)
        {
            DataGridViewRow row = GridHelper.Selected(dgvAppointments);
            if (row == null)
                MessageBox.Show("Please select an appointment first.", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return row;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var form = new frmBookAppointment(BookingMode.Book, null))
                form.ShowDialog(FindForm());
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = NeedSelection("Confirm Request");
            if (row == null) return;

            if (GridHelper.Cell(row, 6) != "Requested")
            {
                MessageBox.Show("Only a Requested appointment can be confirmed.", "Confirm Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            row.Cells[6].Value = "Confirmed";
        }

        private void btnReschedule_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = NeedSelection("Reschedule");
            if (row == null) return;

            string status = GridHelper.Cell(row, 6);
            if (status != "Requested" && status != "Confirmed")
            {
                MessageBox.Show("An appointment with the status \"" + status + "\" cannot be rescheduled.", "Reschedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmBookAppointment(BookingMode.Reschedule, Summary(row)))
                form.ShowDialog(FindForm());
        }

        private void btnCancelAppt_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = NeedSelection("Cancel Appointment");
            if (row == null) return;

            string status = GridHelper.Cell(row, 6);
            if (status != "Requested" && status != "Confirmed" && status != "Checked In")
            {
                MessageBox.Show("An appointment with the status \"" + status + "\" cannot be cancelled.", "Cancel Appointment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmCancelAppointment(Summary(row)))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    row.Cells[6].Value = "Cancelled";
            }
        }
    }
}
