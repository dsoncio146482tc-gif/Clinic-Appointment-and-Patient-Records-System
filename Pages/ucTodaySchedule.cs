using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Receptionist: "Today's Schedule" - check in a patient, record a no-show, waiting queue.
    /// Provider: "My Schedule" - view assigned appointments, start a visit, block provider time.
    /// </summary>
    public partial class ucTodaySchedule : BasePage
    {
        private readonly bool _isProvider;

        public ucTodaySchedule() : this(UserRole.Receptionist)
        {
        }

        public ucTodaySchedule(UserRole role)
        {
            _isProvider = role == UserRole.Provider;
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = _isProvider ? "My Schedule" : "Today's Schedule";
            PageBreadcrumb = "Home  /  " + PageTitle;
            lblScheduleTitle.Text = PageTitle + "  -  " + DateTime.Today.ToString("MMMM d, yyyy");

            GridHelper.Fill(dgvSchedule, DemoData.TodaySchedule());
            GridHelper.Fill(dgvQueue, DemoData.WaitingQueue());
            ThemeHelper.EnableStatusColors(dgvSchedule, "colStatus");

            if (_isProvider)
            {
                colProvider.Visible = false;
                btnCheckIn.Visible = false;
                btnNoShow.Visible = false;
                Load += delegate
                {
                    foreach (DataGridViewRow row in dgvSchedule.Rows)
                        row.Visible = GridHelper.Cell(row, 2) == "Dr. Sample One";
                };
            }
            else
            {
                btnStartVisit.Visible = false;
                btnBlockTime.Visible = false;
            }
        }

        private bool NeedSelection(out DataGridViewRow row)
        {
            row = GridHelper.Selected(dgvSchedule);
            if (row == null)
                MessageBox.Show("Please select an appointment first.", PageTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return row != null;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;
            if (!NeedSelection(out row)) return;

            if (GridHelper.Cell(row, 4) != "Confirmed")
            {
                MessageBox.Show("Only a Confirmed appointment can be checked in.", "Check In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            row.Cells[4].Value = "Checked In";
            row.Cells[5].Value = DateTime.Now.ToString("hh:mm tt");
            dgvQueue.Rows.Add((dgvQueue.Rows.Count + 1).ToString(), GridHelper.Cell(row, 1), "0 min");
        }

        private void btnNoShow_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;
            if (!NeedSelection(out row)) return;

            if (GridHelper.Cell(row, 4) != "Confirmed")
            {
                MessageBox.Show("Only a Confirmed appointment can be marked as No Show.", "No Show", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Mark " + GridHelper.Cell(row, 1) + " as No Show?", "No Show", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                row.Cells[4].Value = "No Show";
        }

        private void btnBlockTime_Click(object sender, EventArgs e)
        {
            using (var form = new frmBlockTime())
                form.ShowDialog(FindForm());
        }

        private void btnStartVisit_Click(object sender, EventArgs e)
        {
            DataGridViewRow row;
            if (!NeedSelection(out row)) return;

            if (GridHelper.Cell(row, 4) != "Checked In")
            {
                MessageBox.Show("A visit can only be started for a patient who is Checked In.", "Start Visit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            row.Cells[4].Value = "In Progress";
            MessageBox.Show("Visit started. Continue the note under Visit Records.", "Start Visit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
