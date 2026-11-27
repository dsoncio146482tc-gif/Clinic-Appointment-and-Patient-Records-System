using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Visit notes (Provider): chief complaint, observations, diagnosis, treatment plan.
    /// A completed note is locked; changes need an addendum.
    /// </summary>
    public partial class ucVisitRecords : BasePage
    {
        public ucVisitRecords()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Visit Records";
            PageBreadcrumb = "Home  /  Visit Records";

            GridHelper.Fill(dgvVisits, DemoData.Visits());
            ThemeHelper.EnableStatusColors(dgvVisits, "colNote");
            dgvVisits.SelectionChanged += dgvVisits_SelectionChanged;
            Load += delegate
            {
                if (dgvVisits.Rows.Count > 0) dgvVisits.Rows[0].Selected = true;
                ShowNote(dgvVisits.Rows.Count > 0 ? dgvVisits.Rows[0] : null);
            };
        }

        private void dgvVisits_SelectionChanged(object sender, EventArgs e)
        {
            ShowNote(GridHelper.Selected(dgvVisits));
        }

        private void ShowNote(DataGridViewRow row)
        {
            if (row == null) return;

            string patient = GridHelper.Cell(row, 1);
            bool complete = GridHelper.Cell(row, 2) == "Complete";
            lblNotePatient.Text = patient + "  |  " + GridHelper.Cell(row, 0) + "  |  Consultation";

            if (complete)
            {
                txtComplaint.Text = "Sample complaint text.";
                txtObservations.Text = "Sample observations text.";
                txtDiagnosis.Text = "Sample diagnosis text.";
                txtPlan.Text = "Sample treatment plan text.";
            }
            else
            {
                txtComplaint.Clear(); txtObservations.Clear(); txtDiagnosis.Clear(); txtPlan.Clear();
            }

            foreach (TextBox box in new[] { txtComplaint, txtObservations, txtDiagnosis, txtPlan })
            {
                box.ReadOnly = complete;
                box.BackColor = complete ? AppTheme.RowAlt : AppTheme.Card;
            }

            lblNoteStatus.Text = complete ? "Complete - locked" : "Draft - editable";
            lblNoteStatus.ForeColor = ThemeHelper.StatusColor(complete ? "Complete" : "Draft");
            btnSaveDraft.Enabled = !complete;
            btnComplete.Enabled = !complete;
            btnAddendum.Enabled = complete;
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            MessageBox.Show("UI prototype: the draft was not saved because no database is connected yet.", "Save Draft",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (txtComplaint.Text.Trim() == "" || txtDiagnosis.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the chief complaint and the diagnosis before completing the note.", "Mark Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Mark this note as complete? A completed note is locked.", "Mark Complete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataGridViewRow row = GridHelper.Selected(dgvVisits);
                if (row != null) row.Cells[2].Value = "Complete";
                ShowNoteKeepText(row);
            }
        }

        private void ShowNoteKeepText(DataGridViewRow row)
        {
            foreach (TextBox box in new[] { txtComplaint, txtObservations, txtDiagnosis, txtPlan })
            {
                box.ReadOnly = true;
                box.BackColor = AppTheme.RowAlt;
            }
            lblNoteStatus.Text = "Complete - locked";
            lblNoteStatus.ForeColor = ThemeHelper.StatusColor("Complete");
            btnSaveDraft.Enabled = false;
            btnComplete.Enabled = false;
            btnAddendum.Enabled = true;
        }

        private void btnAddendum_Click(object sender, EventArgs e)
        {
            MessageBox.Show("An addendum entry form will be added in a later phase. The original note stays locked.", "Add Addendum",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
