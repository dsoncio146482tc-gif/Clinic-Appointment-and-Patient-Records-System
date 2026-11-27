namespace ClinicSystem.UI.Pages
{
    partial class ucVisitRecords
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cardNote = new ClinicSystem.UI.Controls.RoundedPanel();
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardList = new ClinicSystem.UI.Controls.RoundedPanel();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVisits = new System.Windows.Forms.DataGridView();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lblNoteTitle = new System.Windows.Forms.Label();
            this.lblNoteStatus = new System.Windows.Forms.Label();
            this.lblNotePatient = new System.Windows.Forms.Label();
            this.lblComplaint = new System.Windows.Forms.Label();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.lblObservations = new System.Windows.Forms.Label();
            this.txtObservations = new System.Windows.Forms.TextBox();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.txtPlan = new System.Windows.Forms.TextBox();
            this.btnSaveDraft = new ClinicSystem.UI.Controls.ModernButton();
            this.btnComplete = new ClinicSystem.UI.Controls.ModernButton();
            this.btnAddendum = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            this.cardNote.SuspendLayout();
            this.cardList.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardNote
            // 
            this.cardNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardNote.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardNote.Name = "cardNote";
            this.cardNote.Size = new System.Drawing.Size(584, 540);
            this.cardNote.TabIndex = 0;
            this.cardNote.Controls.Add(this.lblNoteTitle);
            this.cardNote.Controls.Add(this.lblNoteStatus);
            this.cardNote.Controls.Add(this.lblNotePatient);
            this.cardNote.Controls.Add(this.lblComplaint);
            this.cardNote.Controls.Add(this.txtComplaint);
            this.cardNote.Controls.Add(this.lblObservations);
            this.cardNote.Controls.Add(this.txtObservations);
            this.cardNote.Controls.Add(this.lblDiagnosis);
            this.cardNote.Controls.Add(this.txtDiagnosis);
            this.cardNote.Controls.Add(this.lblPlan);
            this.cardNote.Controls.Add(this.txtPlan);
            this.cardNote.Controls.Add(this.btnSaveDraft);
            this.cardNote.Controls.Add(this.btnComplete);
            this.cardNote.Controls.Add(this.btnAddendum);
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 540);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardList
            // 
            this.cardList.Dock = System.Windows.Forms.DockStyle.Left;
            this.cardList.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardList.Name = "cardList";
            this.cardList.Size = new System.Drawing.Size(360, 540);
            this.cardList.TabIndex = 2;
            this.cardList.Controls.Add(this.dgvVisits);
            this.cardList.Controls.Add(this.lblListTitle);
            // 
            // dgvVisits
            // 
            this.dgvVisits.AllowUserToAddRows = false;
            this.dgvVisits.AllowUserToDeleteRows = false;
            this.dgvVisits.AllowUserToResizeRows = false;
            this.dgvVisits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVisits.MultiSelect = false;
            this.dgvVisits.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvVisits.ReadOnly = true;
            this.dgvVisits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colPatient,
            this.colNote});
            this.dgvVisits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVisits.Name = "dgvVisits";
            this.dgvVisits.TabIndex = 3;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(328, 36);
            this.lblListTitle.TabIndex = 4;
            this.lblListTitle.Text = "My Visits";
            this.lblListTitle.Tag = "cardtitle";
            // 
            // lblNoteTitle
            // 
            this.lblNoteTitle.AutoSize = true;
            this.lblNoteTitle.Location = new System.Drawing.Point(16, 14);
            this.lblNoteTitle.Name = "lblNoteTitle";
            this.lblNoteTitle.TabIndex = 5;
            this.lblNoteTitle.Text = "Visit Note";
            this.lblNoteTitle.Tag = "cardtitle";
            // 
            // lblNoteStatus
            // 
            this.lblNoteStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNoteStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblNoteStatus.Location = new System.Drawing.Point(380, 18);
            this.lblNoteStatus.Name = "lblNoteStatus";
            this.lblNoteStatus.Size = new System.Drawing.Size(188, 22);
            this.lblNoteStatus.TabIndex = 6;
            this.lblNoteStatus.Text = "Draft - editable";
            this.lblNoteStatus.Tag = "muted";
            // 
            // lblNotePatient
            // 
            this.lblNotePatient.AutoSize = true;
            this.lblNotePatient.Location = new System.Drawing.Point(16, 44);
            this.lblNotePatient.Name = "lblNotePatient";
            this.lblNotePatient.TabIndex = 7;
            this.lblNotePatient.Text = "Maria Santos  |  P-0001  |  Consultation, 09:00 AM";
            this.lblNotePatient.Tag = "muted";
            // 
            // lblComplaint
            // 
            this.lblComplaint.AutoSize = true;
            this.lblComplaint.Location = new System.Drawing.Point(16, 76);
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.TabIndex = 8;
            this.lblComplaint.Text = "Chief complaint";
            this.lblComplaint.Tag = "muted";
            // 
            // txtComplaint
            // 
            this.txtComplaint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComplaint.Multiline = true;
            this.txtComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComplaint.Location = new System.Drawing.Point(16, 96);
            this.txtComplaint.Name = "txtComplaint";
            this.txtComplaint.Size = new System.Drawing.Size(552, 52);
            this.txtComplaint.TabIndex = 9;
            // 
            // lblObservations
            // 
            this.lblObservations.AutoSize = true;
            this.lblObservations.Location = new System.Drawing.Point(16, 160);
            this.lblObservations.Name = "lblObservations";
            this.lblObservations.TabIndex = 10;
            this.lblObservations.Text = "Observations";
            this.lblObservations.Tag = "muted";
            // 
            // txtObservations
            // 
            this.txtObservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservations.Multiline = true;
            this.txtObservations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservations.Location = new System.Drawing.Point(16, 180);
            this.txtObservations.Name = "txtObservations";
            this.txtObservations.Size = new System.Drawing.Size(552, 84);
            this.txtObservations.TabIndex = 11;
            // 
            // lblDiagnosis
            // 
            this.lblDiagnosis.AutoSize = true;
            this.lblDiagnosis.Location = new System.Drawing.Point(16, 272);
            this.lblDiagnosis.Name = "lblDiagnosis";
            this.lblDiagnosis.TabIndex = 12;
            this.lblDiagnosis.Text = "Diagnosis";
            this.lblDiagnosis.Tag = "muted";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiagnosis.Location = new System.Drawing.Point(16, 292);
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Size = new System.Drawing.Size(552, 52);
            this.txtDiagnosis.TabIndex = 13;
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(16, 356);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.TabIndex = 14;
            this.lblPlan.Text = "Treatment plan";
            this.lblPlan.Tag = "muted";
            // 
            // txtPlan
            // 
            this.txtPlan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlan.Multiline = true;
            this.txtPlan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPlan.Location = new System.Drawing.Point(16, 376);
            this.txtPlan.Name = "txtPlan";
            this.txtPlan.Size = new System.Drawing.Size(552, 84);
            this.txtPlan.TabIndex = 15;
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnSaveDraft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveDraft.Location = new System.Drawing.Point(16, 468);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(110, 38);
            this.btnSaveDraft.TabIndex = 16;
            this.btnSaveDraft.Text = "Save Draft";
            this.btnSaveDraft.Click += new System.EventHandler(this.btnSaveDraft_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnComplete.Location = new System.Drawing.Point(134, 468);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(140, 38);
            this.btnComplete.TabIndex = 17;
            this.btnComplete.Text = "Mark Complete";
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnAddendum
            // 
            this.btnAddendum.Kind = ClinicSystem.UI.Controls.ButtonKind.Ghost;
            this.btnAddendum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddendum.Location = new System.Drawing.Point(282, 468);
            this.btnAddendum.Name = "btnAddendum";
            this.btnAddendum.Size = new System.Drawing.Size(130, 38);
            this.btnAddendum.TabIndex = 18;
            this.btnAddendum.Text = "Add Addendum";
            this.btnAddendum.Click += new System.EventHandler(this.btnAddendum_Click);
            // 
            // colDate
            // 
            this.colDate.FillWeight = 60F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 90F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colNote
            // 
            this.colNote.FillWeight = 50F;
            this.colNote.HeaderText = "Note";
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            // 
            // ucVisitRecords
            // 
            this.Name = "ucVisitRecords";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardNote);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardList);
            this.cardNote.ResumeLayout(false);
            this.cardNote.PerformLayout();
            this.cardList.ResumeLayout(false);
            this.cardList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardNote;
        private System.Windows.Forms.Panel pnlGapV;
        private ClinicSystem.UI.Controls.RoundedPanel cardList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.DataGridView dgvVisits;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblNoteTitle;
        private System.Windows.Forms.Label lblNoteStatus;
        private System.Windows.Forms.Label lblNotePatient;
        private System.Windows.Forms.Label lblComplaint;
        private System.Windows.Forms.TextBox txtComplaint;
        private System.Windows.Forms.Label lblObservations;
        private System.Windows.Forms.TextBox txtObservations;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.TextBox txtPlan;
        private ClinicSystem.UI.Controls.ModernButton btnSaveDraft;
        private ClinicSystem.UI.Controls.ModernButton btnComplete;
        private ClinicSystem.UI.Controls.ModernButton btnAddendum;
    }
}
