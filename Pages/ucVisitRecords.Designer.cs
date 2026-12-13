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
            this.lblAllergy = new System.Windows.Forms.Label();
            this.btnTabNote = new ClinicSystem.UI.Controls.ModernButton();
            this.btnTabDiag = new ClinicSystem.UI.Controls.ModernButton();
            this.btnTabRx = new ClinicSystem.UI.Controls.ModernButton();
            this.pnlNote = new System.Windows.Forms.Panel();
            this.pnlDiag = new System.Windows.Forms.Panel();
            this.pnlRx = new System.Windows.Forms.Panel();
            this.btnSaveDraft = new ClinicSystem.UI.Controls.ModernButton();
            this.btnComplete = new ClinicSystem.UI.Controls.ModernButton();
            this.btnAddendum = new ClinicSystem.UI.Controls.ModernButton();
            this.lblComplaint = new System.Windows.Forms.Label();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.lblObservations = new System.Windows.Forms.Label();
            this.txtObservations = new System.Windows.Forms.TextBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.txtPlan = new System.Windows.Forms.TextBox();
            this.colDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDiagnoses = new System.Windows.Forms.DataGridView();
            this.txtNewDiagnosis = new System.Windows.Forms.TextBox();
            this.btnAddDiagnosis = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveDiagnosis = new ClinicSystem.UI.Controls.ModernButton();
            this.colMed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInstr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRx = new System.Windows.Forms.DataGridView();
            this.lblRxHint = new System.Windows.Forms.Label();
            this.btnAddRx = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveRx = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRx)).BeginInit();
            this.cardNote.SuspendLayout();
            this.cardList.SuspendLayout();
            this.pnlNote.SuspendLayout();
            this.pnlDiag.SuspendLayout();
            this.pnlRx.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardNote
            // 
            this.cardNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardNote.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardNote.Name = "cardNote";
            this.cardNote.Size = new System.Drawing.Size(600, 540);
            this.cardNote.TabIndex = 0;
            this.cardNote.Controls.Add(this.lblNoteTitle);
            this.cardNote.Controls.Add(this.lblNoteStatus);
            this.cardNote.Controls.Add(this.lblNotePatient);
            this.cardNote.Controls.Add(this.lblAllergy);
            this.cardNote.Controls.Add(this.btnTabNote);
            this.cardNote.Controls.Add(this.btnTabDiag);
            this.cardNote.Controls.Add(this.btnTabRx);
            this.cardNote.Controls.Add(this.pnlNote);
            this.cardNote.Controls.Add(this.pnlDiag);
            this.cardNote.Controls.Add(this.pnlRx);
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
            this.cardList.Size = new System.Drawing.Size(320, 540);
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
            this.lblListTitle.Size = new System.Drawing.Size(288, 36);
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
            this.lblNoteStatus.Location = new System.Drawing.Point(400, 18);
            this.lblNoteStatus.Name = "lblNoteStatus";
            this.lblNoteStatus.Size = new System.Drawing.Size(184, 22);
            this.lblNoteStatus.TabIndex = 6;
            this.lblNoteStatus.Text = "Draft - editable";
            this.lblNoteStatus.Tag = "muted";
            // 
            // lblNotePatient
            // 
            this.lblNotePatient.AutoSize = true;
            this.lblNotePatient.Location = new System.Drawing.Point(16, 42);
            this.lblNotePatient.Name = "lblNotePatient";
            this.lblNotePatient.TabIndex = 7;
            this.lblNotePatient.Text = "Patient  |  date  |  type";
            this.lblNotePatient.Tag = "muted";
            // 
            // lblAllergy
            // 
            this.lblAllergy.AutoSize = true;
            this.lblAllergy.Location = new System.Drawing.Point(16, 62);
            this.lblAllergy.Name = "lblAllergy";
            this.lblAllergy.TabIndex = 8;
            this.lblAllergy.Text = "Allergies: -";
            // 
            // btnTabNote
            // 
            this.btnTabNote.Location = new System.Drawing.Point(16, 90);
            this.btnTabNote.Name = "btnTabNote";
            this.btnTabNote.Size = new System.Drawing.Size(100, 32);
            this.btnTabNote.TabIndex = 9;
            this.btnTabNote.Text = "Note";
            this.btnTabNote.Click += new System.EventHandler(this.btnTabNote_Click);
            // 
            // btnTabDiag
            // 
            this.btnTabDiag.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnTabDiag.Location = new System.Drawing.Point(124, 90);
            this.btnTabDiag.Name = "btnTabDiag";
            this.btnTabDiag.Size = new System.Drawing.Size(120, 32);
            this.btnTabDiag.TabIndex = 10;
            this.btnTabDiag.Text = "Diagnoses";
            this.btnTabDiag.Click += new System.EventHandler(this.btnTabDiag_Click);
            // 
            // btnTabRx
            // 
            this.btnTabRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnTabRx.Location = new System.Drawing.Point(252, 90);
            this.btnTabRx.Name = "btnTabRx";
            this.btnTabRx.Size = new System.Drawing.Size(140, 32);
            this.btnTabRx.TabIndex = 11;
            this.btnTabRx.Text = "Prescriptions";
            this.btnTabRx.Click += new System.EventHandler(this.btnTabRx_Click);
            // 
            // pnlNote
            // 
            this.pnlNote.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlNote.Location = new System.Drawing.Point(16, 132);
            this.pnlNote.Name = "pnlNote";
            this.pnlNote.Size = new System.Drawing.Size(568, 330);
            this.pnlNote.TabIndex = 12;
            this.pnlNote.Controls.Add(this.lblComplaint);
            this.pnlNote.Controls.Add(this.txtComplaint);
            this.pnlNote.Controls.Add(this.lblObservations);
            this.pnlNote.Controls.Add(this.txtObservations);
            this.pnlNote.Controls.Add(this.lblPlan);
            this.pnlNote.Controls.Add(this.txtPlan);
            // 
            // pnlDiag
            // 
            this.pnlDiag.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDiag.Location = new System.Drawing.Point(16, 132);
            this.pnlDiag.Name = "pnlDiag";
            this.pnlDiag.Size = new System.Drawing.Size(568, 330);
            this.pnlDiag.TabIndex = 13;
            this.pnlDiag.Controls.Add(this.dgvDiagnoses);
            this.pnlDiag.Controls.Add(this.txtNewDiagnosis);
            this.pnlDiag.Controls.Add(this.btnAddDiagnosis);
            this.pnlDiag.Controls.Add(this.btnRemoveDiagnosis);
            // 
            // pnlRx
            // 
            this.pnlRx.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRx.Location = new System.Drawing.Point(16, 132);
            this.pnlRx.Name = "pnlRx";
            this.pnlRx.Size = new System.Drawing.Size(568, 330);
            this.pnlRx.TabIndex = 14;
            this.pnlRx.Controls.Add(this.dgvRx);
            this.pnlRx.Controls.Add(this.lblRxHint);
            this.pnlRx.Controls.Add(this.btnAddRx);
            this.pnlRx.Controls.Add(this.btnRemoveRx);
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnSaveDraft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveDraft.Location = new System.Drawing.Point(16, 474);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(110, 38);
            this.btnSaveDraft.TabIndex = 15;
            this.btnSaveDraft.Text = "Save Draft";
            this.btnSaveDraft.Click += new System.EventHandler(this.btnSaveDraft_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnComplete.Location = new System.Drawing.Point(134, 474);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(140, 38);
            this.btnComplete.TabIndex = 16;
            this.btnComplete.Text = "Mark Complete";
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnAddendum
            // 
            this.btnAddendum.Kind = ClinicSystem.UI.Controls.ButtonKind.Ghost;
            this.btnAddendum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddendum.Location = new System.Drawing.Point(282, 474);
            this.btnAddendum.Name = "btnAddendum";
            this.btnAddendum.Size = new System.Drawing.Size(130, 38);
            this.btnAddendum.TabIndex = 17;
            this.btnAddendum.Text = "Add Addendum";
            this.btnAddendum.Click += new System.EventHandler(this.btnAddendum_Click);
            // 
            // lblComplaint
            // 
            this.lblComplaint.AutoSize = true;
            this.lblComplaint.Location = new System.Drawing.Point(0, 0);
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.TabIndex = 18;
            this.lblComplaint.Text = "Chief complaint";
            this.lblComplaint.Tag = "muted";
            // 
            // txtComplaint
            // 
            this.txtComplaint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComplaint.Multiline = true;
            this.txtComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComplaint.Location = new System.Drawing.Point(0, 20);
            this.txtComplaint.Name = "txtComplaint";
            this.txtComplaint.Size = new System.Drawing.Size(568, 64);
            this.txtComplaint.TabIndex = 19;
            // 
            // lblObservations
            // 
            this.lblObservations.AutoSize = true;
            this.lblObservations.Location = new System.Drawing.Point(0, 94);
            this.lblObservations.Name = "lblObservations";
            this.lblObservations.TabIndex = 20;
            this.lblObservations.Text = "Observations";
            this.lblObservations.Tag = "muted";
            // 
            // txtObservations
            // 
            this.txtObservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservations.Multiline = true;
            this.txtObservations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservations.Location = new System.Drawing.Point(0, 114);
            this.txtObservations.Name = "txtObservations";
            this.txtObservations.Size = new System.Drawing.Size(568, 70);
            this.txtObservations.TabIndex = 21;
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(0, 188);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.TabIndex = 22;
            this.lblPlan.Text = "Treatment plan";
            this.lblPlan.Tag = "muted";
            // 
            // txtPlan
            // 
            this.txtPlan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlan.Multiline = true;
            this.txtPlan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPlan.Location = new System.Drawing.Point(0, 208);
            this.txtPlan.Name = "txtPlan";
            this.txtPlan.Size = new System.Drawing.Size(568, 84);
            this.txtPlan.TabIndex = 23;
            // 
            // dgvDiagnoses
            // 
            this.dgvDiagnoses.AllowUserToAddRows = false;
            this.dgvDiagnoses.AllowUserToDeleteRows = false;
            this.dgvDiagnoses.AllowUserToResizeRows = false;
            this.dgvDiagnoses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiagnoses.MultiSelect = false;
            this.dgvDiagnoses.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvDiagnoses.ReadOnly = true;
            this.dgvDiagnoses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDiagnosis});
            this.dgvDiagnoses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiagnoses.Location = new System.Drawing.Point(0, 0);
            this.dgvDiagnoses.Name = "dgvDiagnoses";
            this.dgvDiagnoses.Size = new System.Drawing.Size(568, 250);
            this.dgvDiagnoses.TabIndex = 24;
            // 
            // txtNewDiagnosis
            // 
            this.txtNewDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNewDiagnosis.Location = new System.Drawing.Point(0, 264);
            this.txtNewDiagnosis.Name = "txtNewDiagnosis";
            this.txtNewDiagnosis.Size = new System.Drawing.Size(390, 26);
            this.txtNewDiagnosis.TabIndex = 25;
            // 
            // btnAddDiagnosis
            // 
            this.btnAddDiagnosis.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddDiagnosis.Location = new System.Drawing.Point(400, 260);
            this.btnAddDiagnosis.Name = "btnAddDiagnosis";
            this.btnAddDiagnosis.Size = new System.Drawing.Size(70, 32);
            this.btnAddDiagnosis.TabIndex = 26;
            this.btnAddDiagnosis.Text = "Add";
            this.btnAddDiagnosis.Click += new System.EventHandler(this.btnAddDiagnosis_Click);
            // 
            // btnRemoveDiagnosis
            // 
            this.btnRemoveDiagnosis.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveDiagnosis.Location = new System.Drawing.Point(478, 260);
            this.btnRemoveDiagnosis.Name = "btnRemoveDiagnosis";
            this.btnRemoveDiagnosis.Size = new System.Drawing.Size(90, 32);
            this.btnRemoveDiagnosis.TabIndex = 27;
            this.btnRemoveDiagnosis.Text = "Remove";
            this.btnRemoveDiagnosis.Click += new System.EventHandler(this.btnRemoveDiagnosis_Click);
            // 
            // dgvRx
            // 
            this.dgvRx.AllowUserToAddRows = false;
            this.dgvRx.AllowUserToDeleteRows = false;
            this.dgvRx.AllowUserToResizeRows = false;
            this.dgvRx.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRx.MultiSelect = false;
            this.dgvRx.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvRx.ReadOnly = true;
            this.dgvRx.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMed,
            this.colDose,
            this.colFreq,
            this.colDur,
            this.colInstr});
            this.dgvRx.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRx.Location = new System.Drawing.Point(0, 0);
            this.dgvRx.Name = "dgvRx";
            this.dgvRx.Size = new System.Drawing.Size(568, 216);
            this.dgvRx.TabIndex = 28;
            // 
            // lblRxHint
            // 
            this.lblRxHint.AutoSize = true;
            this.lblRxHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRxHint.Location = new System.Drawing.Point(0, 228);
            this.lblRxHint.Name = "lblRxHint";
            this.lblRxHint.TabIndex = 29;
            this.lblRxHint.Text = "Prescriptions are optional. Edit a cell by double-clicking it.";
            this.lblRxHint.Tag = "muted";
            // 
            // btnAddRx
            // 
            this.btnAddRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddRx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddRx.Location = new System.Drawing.Point(0, 258);
            this.btnAddRx.Name = "btnAddRx";
            this.btnAddRx.Size = new System.Drawing.Size(150, 32);
            this.btnAddRx.TabIndex = 30;
            this.btnAddRx.Text = "Add Prescription";
            this.btnAddRx.Click += new System.EventHandler(this.btnAddRx_Click);
            // 
            // btnRemoveRx
            // 
            this.btnRemoveRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveRx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveRx.Location = new System.Drawing.Point(160, 258);
            this.btnRemoveRx.Name = "btnRemoveRx";
            this.btnRemoveRx.Size = new System.Drawing.Size(110, 32);
            this.btnRemoveRx.TabIndex = 31;
            this.btnRemoveRx.Text = "Remove";
            this.btnRemoveRx.Click += new System.EventHandler(this.btnRemoveRx_Click);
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
            // colDiagnosis
            // 
            this.colDiagnosis.FillWeight = 100F;
            this.colDiagnosis.HeaderText = "Diagnosis";
            this.colDiagnosis.Name = "colDiagnosis";
            this.colDiagnosis.ReadOnly = true;
            // 
            // colMed
            // 
            this.colMed.FillWeight = 38F;
            this.colMed.HeaderText = "Medication";
            this.colMed.Name = "colMed";
            this.colMed.ReadOnly = true;
            // 
            // colDose
            // 
            this.colDose.FillWeight = 22F;
            this.colDose.HeaderText = "Dosage";
            this.colDose.Name = "colDose";
            this.colDose.ReadOnly = true;
            // 
            // colFreq
            // 
            this.colFreq.FillWeight = 28F;
            this.colFreq.HeaderText = "Frequency";
            this.colFreq.Name = "colFreq";
            this.colFreq.ReadOnly = true;
            // 
            // colDur
            // 
            this.colDur.FillWeight = 22F;
            this.colDur.HeaderText = "Duration";
            this.colDur.Name = "colDur";
            this.colDur.ReadOnly = true;
            // 
            // colInstr
            // 
            this.colInstr.FillWeight = 40F;
            this.colInstr.HeaderText = "Instructions";
            this.colInstr.Name = "colInstr";
            this.colInstr.ReadOnly = true;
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
            this.pnlNote.ResumeLayout(false);
            this.pnlNote.PerformLayout();
            this.pnlDiag.ResumeLayout(false);
            this.pnlDiag.PerformLayout();
            this.pnlRx.ResumeLayout(false);
            this.pnlRx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRx)).EndInit();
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
        private System.Windows.Forms.Label lblAllergy;
        private ClinicSystem.UI.Controls.ModernButton btnTabNote;
        private ClinicSystem.UI.Controls.ModernButton btnTabDiag;
        private ClinicSystem.UI.Controls.ModernButton btnTabRx;
        private System.Windows.Forms.Panel pnlNote;
        private System.Windows.Forms.Panel pnlDiag;
        private System.Windows.Forms.Panel pnlRx;
        private ClinicSystem.UI.Controls.ModernButton btnSaveDraft;
        private ClinicSystem.UI.Controls.ModernButton btnComplete;
        private ClinicSystem.UI.Controls.ModernButton btnAddendum;
        private System.Windows.Forms.Label lblComplaint;
        private System.Windows.Forms.TextBox txtComplaint;
        private System.Windows.Forms.Label lblObservations;
        private System.Windows.Forms.TextBox txtObservations;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.TextBox txtPlan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiagnosis;
        private System.Windows.Forms.DataGridView dgvDiagnoses;
        private System.Windows.Forms.TextBox txtNewDiagnosis;
        private ClinicSystem.UI.Controls.ModernButton btnAddDiagnosis;
        private ClinicSystem.UI.Controls.ModernButton btnRemoveDiagnosis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreq;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDur;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstr;
        private System.Windows.Forms.DataGridView dgvRx;
        private System.Windows.Forms.Label lblRxHint;
        private ClinicSystem.UI.Controls.ModernButton btnAddRx;
        private ClinicSystem.UI.Controls.ModernButton btnRemoveRx;
    }
}
