using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>
    /// Write visit note (Provider): chief complaint, observations, treatment plan, diagnoses and
    /// optional prescriptions. "Mark note complete" locks the note (extends "Write visit note").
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
            lblAllergy.ForeColor = AppTheme.Danger;
            lblAllergy.Font = AppTheme.SmallBold;

            dgvRx.ReadOnly = false;
            foreach (DataGridViewColumn col in dgvRx.Columns) col.ReadOnly = false;

            ShowTab(0);
            dgvVisits.SelectionChanged += delegate { ShowNote(GridHelper.Selected(dgvVisits)); };
            Load += delegate
            {
                if (dgvVisits.Rows.Count > 0) dgvVisits.Rows[0].Selected = true;
                ShowNote(dgvVisits.Rows.Count > 0 ? dgvVisits.Rows[0] : null);
            };
        }

        private void ShowTab(int index)
        {
            pnlNote.Visible = index == 0;
            pnlDiag.Visible = index == 1;
            pnlRx.Visible = index == 2;
            btnTabNote.Kind = index == 0 ? ButtonKind.Primary : ButtonKind.Secondary;
            btnTabDiag.Kind = index == 1 ? ButtonKind.Primary : ButtonKind.Secondary;
            btnTabRx.Kind = index == 2 ? ButtonKind.Primary : ButtonKind.Secondary;
        }

        private void btnTabNote_Click(object sender, EventArgs e) { ShowTab(0); }
        private void btnTabDiag_Click(object sender, EventArgs e) { ShowTab(1); }
        private void btnTabRx_Click(object sender, EventArgs e) { ShowTab(2); }

        private void SetLocked(bool locked)
        {
            foreach (TextBox box in new[] { txtComplaint, txtObservations, txtPlan, txtNewDiagnosis })
            {
                box.ReadOnly = locked;
                box.BackColor = locked ? AppTheme.RowAlt : AppTheme.Card;
            }
            dgvRx.ReadOnly = locked;
            btnAddDiagnosis.Enabled = !locked;
            btnRemoveDiagnosis.Enabled = !locked;
            btnAddRx.Enabled = !locked;
            btnRemoveRx.Enabled = !locked;

            lblNoteStatus.Text = locked ? "Complete - locked" : "Draft - editable";
            lblNoteStatus.ForeColor = ThemeHelper.StatusColor(locked ? "Complete" : "Draft");
            btnSaveDraft.Enabled = !locked;
            btnComplete.Enabled = !locked;
            btnAddendum.Enabled = locked;
        }

        private void ShowNote(DataGridViewRow row)
        {
            if (row == null) return;

            bool complete = GridHelper.Cell(row, 2) == "Complete";
            lblNotePatient.Text = GridHelper.Cell(row, 1) + "  |  " + GridHelper.Cell(row, 0) + "  |  Consultation";
            lblAllergy.Text = "Allergies: Sample - no known drug allergies";

            if (complete)
            {
                txtComplaint.Text = "Sample complaint text.";
                txtObservations.Text = "Sample observations text.";
                txtPlan.Text = "Sample treatment plan text.";
                GridHelper.Fill(dgvDiagnoses, DemoData.Diagnoses());
                GridHelper.Fill(dgvRx, DemoData.Prescriptions());
            }
            else
            {
                txtComplaint.Clear(); txtObservations.Clear(); txtPlan.Clear();
                dgvDiagnoses.Rows.Clear();
                dgvRx.Rows.Clear();
            }
            SetLocked(complete);
        }

        private void btnAddDiagnosis_Click(object sender, EventArgs e)
        {
            if (txtNewDiagnosis.Text.Trim() == "")
            {
                MessageBox.Show("Please type a diagnosis first.", "Diagnosis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            dgvDiagnoses.Rows.Add(txtNewDiagnosis.Text.Trim());
            txtNewDiagnosis.Clear();
        }

        private void btnRemoveDiagnosis_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvDiagnoses);
            if (row != null) dgvDiagnoses.Rows.Remove(row);
        }

        private void btnAddRx_Click(object sender, EventArgs e)
        {
            int index = dgvRx.Rows.Add("", "", "", "", "");
            dgvRx.CurrentCell = dgvRx.Rows[index].Cells[0];
            dgvRx.BeginEdit(true);
        }

        private void btnRemoveRx_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvRx);
            if (row != null) dgvRx.Rows.Remove(row);
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            MessageBox.Show("UI prototype: the draft was not saved because no database is connected yet.", "Save Draft",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (txtComplaint.Text.Trim() == "" || dgvDiagnoses.Rows.Count == 0)
            {
                MessageBox.Show("Please enter the chief complaint and at least one diagnosis before completing the note.", "Mark Note Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Mark this note as complete? A completed note is locked.", "Mark Note Complete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataGridViewRow row = GridHelper.Selected(dgvVisits);
                if (row != null) row.Cells[2].Value = "Complete";
                SetLocked(true);
            }
        }

        private void btnAddendum_Click(object sender, EventArgs e)
        {
            MessageBox.Show("An addendum entry form will be added in a later phase. The original note stays locked.", "Add Addendum",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
