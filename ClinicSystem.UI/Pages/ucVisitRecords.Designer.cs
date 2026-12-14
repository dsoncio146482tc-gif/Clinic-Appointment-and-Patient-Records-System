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
            this.lblNoteTitle = new System.Windows.Forms.Label();
            this.lblNoteStatus = new System.Windows.Forms.Label();
            this.lblNotePatient = new System.Windows.Forms.Label();
            this.lblAllergy = new System.Windows.Forms.Label();
            this.btnTabNote = new ClinicSystem.UI.Controls.ModernButton();
            this.btnTabDiag = new ClinicSystem.UI.Controls.ModernButton();
            this.btnTabRx = new ClinicSystem.UI.Controls.ModernButton();
            this.pnlNote = new System.Windows.Forms.Panel();
            this.lblComplaint = new System.Windows.Forms.Label();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.lblObservations = new System.Windows.Forms.Label();
            this.txtObservations = new System.Windows.Forms.TextBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.txtPlan = new System.Windows.Forms.TextBox();
            this.pnlDiag = new System.Windows.Forms.Panel();
            this.dgvDiagnoses = new System.Windows.Forms.DataGridView();
            this.colDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNewDiagnosis = new System.Windows.Forms.TextBox();
            this.btnAddDiagnosis = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveDiagnosis = new ClinicSystem.UI.Controls.ModernButton();
            this.pnlRx = new System.Windows.Forms.Panel();
            this.dgvRx = new System.Windows.Forms.DataGridView();
            this.colMed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInstr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRxHint = new System.Windows.Forms.Label();
            this.btnAddRx = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveRx = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSaveDraft = new ClinicSystem.UI.Controls.ModernButton();
            this.btnComplete = new ClinicSystem.UI.Controls.ModernButton();
            this.btnAddendum = new ClinicSystem.UI.Controls.ModernButton();
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardList = new ClinicSystem.UI.Controls.RoundedPanel();
            this.dgvVisits = new System.Windows.Forms.DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.cardNote.SuspendLayout();
            this.pnlNote.SuspendLayout();
            this.pnlDiag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).BeginInit();
            this.pnlRx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRx)).BeginInit();
            this.cardList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            this.SuspendLayout();
            // 
            // cardNote
            // 
            this.cardNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardNote.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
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
            this.cardNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardNote.Location = new System.Drawing.Point(336, 0);
            this.cardNote.Name = "cardNote";
            this.cardNote.Padding = new System.Windows.Forms.Padding(16);
            this.cardNote.Size = new System.Drawing.Size(1092, 728);
            this.cardNote.TabIndex = 0;
            // 
            // lblNoteTitle
            // 
            this.lblNoteTitle.AutoSize = true;
            this.lblNoteTitle.Location = new System.Drawing.Point(16, 14);
            this.lblNoteTitle.Name = "lblNoteTitle";
            this.lblNoteTitle.Size = new System.Drawing.Size(85, 23);
            this.lblNoteTitle.TabIndex = 5;
            this.lblNoteTitle.Tag = "cardtitle";
            this.lblNoteTitle.Text = "Visit Note";
            // 
            // lblNoteStatus
            // 
            this.lblNoteStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNoteStatus.Location = new System.Drawing.Point(892, 18);
            this.lblNoteStatus.Name = "lblNoteStatus";
            this.lblNoteStatus.Size = new System.Drawing.Size(184, 22);
            this.lblNoteStatus.TabIndex = 6;
            this.lblNoteStatus.Tag = "muted";
            this.lblNoteStatus.Text = "Draft - editable";
            this.lblNoteStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNotePatient
            // 
            this.lblNotePatient.AutoSize = true;
            this.lblNotePatient.Location = new System.Drawing.Point(16, 42);
            this.lblNotePatient.Name = "lblNotePatient";
            this.lblNotePatient.Size = new System.Drawing.Size(178, 23);
            this.lblNotePatient.TabIndex = 7;
            this.lblNotePatient.Tag = "muted";
            this.lblNotePatient.Text = "Patient  |  date  |  type";
            // 
            // lblAllergy
            // 
            this.lblAllergy.AutoSize = true;
            this.lblAllergy.Location = new System.Drawing.Point(16, 62);
            this.lblAllergy.Name = "lblAllergy";
            this.lblAllergy.Size = new System.Drawing.Size(90, 23);
            this.lblAllergy.TabIndex = 8;
            this.lblAllergy.Text = "Allergies: -";
            // 
            // btnTabNote
            // 
            this.btnTabNote.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabNote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabNote.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTabNote.Location = new System.Drawing.Point(16, 90);
            this.btnTabNote.Name = "btnTabNote";
            this.btnTabNote.Size = new System.Drawing.Size(100, 32);
            this.btnTabNote.TabIndex = 9;
            this.btnTabNote.Text = "Note";
            this.btnTabNote.UseVisualStyleBackColor = false;
            this.btnTabNote.Click += new System.EventHandler(this.btnTabNote_Click);
            // 
            // btnTabDiag
            // 
            this.btnTabDiag.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabDiag.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabDiag.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTabDiag.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnTabDiag.Location = new System.Drawing.Point(124, 90);
            this.btnTabDiag.Name = "btnTabDiag";
            this.btnTabDiag.Size = new System.Drawing.Size(120, 32);
            this.btnTabDiag.TabIndex = 10;
            this.btnTabDiag.Text = "Diagnoses";
            this.btnTabDiag.UseVisualStyleBackColor = false;
            this.btnTabDiag.Click += new System.EventHandler(this.btnTabDiag_Click);
            // 
            // btnTabRx
            // 
            this.btnTabRx.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabRx.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabRx.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTabRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnTabRx.Location = new System.Drawing.Point(252, 90);
            this.btnTabRx.Name = "btnTabRx";
            this.btnTabRx.Size = new System.Drawing.Size(140, 32);
            this.btnTabRx.TabIndex = 11;
            this.btnTabRx.Text = "Prescriptions";
            this.btnTabRx.UseVisualStyleBackColor = false;
            this.btnTabRx.Click += new System.EventHandler(this.btnTabRx_Click);
            // 
            // pnlNote
            // 
            this.pnlNote.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlNote.Controls.Add(this.lblComplaint);
            this.pnlNote.Controls.Add(this.txtComplaint);
            this.pnlNote.Controls.Add(this.lblObservations);
            this.pnlNote.Controls.Add(this.txtObservations);
            this.pnlNote.Controls.Add(this.lblPlan);
            this.pnlNote.Controls.Add(this.txtPlan);
            this.pnlNote.Location = new System.Drawing.Point(16, 132);
            this.pnlNote.Name = "pnlNote";
            this.pnlNote.Size = new System.Drawing.Size(1060, 518);
            this.pnlNote.TabIndex = 12;
            // 
            // lblComplaint
            // 
            this.lblComplaint.AutoSize = true;
            this.lblComplaint.Location = new System.Drawing.Point(0, 0);
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.Size = new System.Drawing.Size(130, 23);
            this.lblComplaint.TabIndex = 18;
            this.lblComplaint.Tag = "muted";
            this.lblComplaint.Text = "Chief complaint";
            // 
            // txtComplaint
            // 
            this.txtComplaint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComplaint.Location = new System.Drawing.Point(0, 20);
            this.txtComplaint.Multiline = true;
            this.txtComplaint.Name = "txtComplaint";
            this.txtComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComplaint.Size = new System.Drawing.Size(1060, 64);
            this.txtComplaint.TabIndex = 19;
            // 
            // lblObservations
            // 
            this.lblObservations.AutoSize = true;
            this.lblObservations.Location = new System.Drawing.Point(0, 94);
            this.lblObservations.Name = "lblObservations";
            this.lblObservations.Size = new System.Drawing.Size(109, 23);
            this.lblObservations.TabIndex = 20;
            this.lblObservations.Tag = "muted";
            this.lblObservations.Text = "Observations";
            // 
            // txtObservations
            // 
            this.txtObservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservations.Location = new System.Drawing.Point(0, 114);
            this.txtObservations.Multiline = true;
            this.txtObservations.Name = "txtObservations";
            this.txtObservations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservations.Size = new System.Drawing.Size(1060, 70);
            this.txtObservations.TabIndex = 21;
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(0, 188);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(126, 23);
            this.lblPlan.TabIndex = 22;
            this.lblPlan.Tag = "muted";
            this.lblPlan.Text = "Treatment plan";
            // 
            // txtPlan
            // 
            this.txtPlan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlan.Location = new System.Drawing.Point(0, 208);
            this.txtPlan.Multiline = true;
            this.txtPlan.Name = "txtPlan";
            this.txtPlan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPlan.Size = new System.Drawing.Size(1060, 84);
            this.txtPlan.TabIndex = 23;
            // 
            // pnlDiag
            // 
            this.pnlDiag.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDiag.Controls.Add(this.dgvDiagnoses);
            this.pnlDiag.Controls.Add(this.txtNewDiagnosis);
            this.pnlDiag.Controls.Add(this.btnAddDiagnosis);
            this.pnlDiag.Controls.Add(this.btnRemoveDiagnosis);
            this.pnlDiag.Location = new System.Drawing.Point(16, 132);
            this.pnlDiag.Name = "pnlDiag";
            this.pnlDiag.Size = new System.Drawing.Size(1060, 518);
            this.pnlDiag.TabIndex = 13;
            // 
            // dgvDiagnoses
            // 
            this.dgvDiagnoses.AllowUserToAddRows = false;
            this.dgvDiagnoses.AllowUserToDeleteRows = false;
            this.dgvDiagnoses.AllowUserToResizeRows = false;
            this.dgvDiagnoses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiagnoses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiagnoses.ColumnHeadersHeight = 29;
            this.dgvDiagnoses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDiagnosis});
            this.dgvDiagnoses.Location = new System.Drawing.Point(0, 0);
            this.dgvDiagnoses.MultiSelect = false;
            this.dgvDiagnoses.Name = "dgvDiagnoses";
            this.dgvDiagnoses.ReadOnly = true;
            this.dgvDiagnoses.RowHeadersWidth = 51;
            this.dgvDiagnoses.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvDiagnoses.Size = new System.Drawing.Size(1060, 438);
            this.dgvDiagnoses.TabIndex = 24;
            // 
            // colDiagnosis
            // 
            this.colDiagnosis.HeaderText = "Diagnosis";
            this.colDiagnosis.MinimumWidth = 6;
            this.colDiagnosis.Name = "colDiagnosis";
            this.colDiagnosis.ReadOnly = true;
            // 
            // txtNewDiagnosis
            // 
            this.txtNewDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNewDiagnosis.Location = new System.Drawing.Point(0, 452);
            this.txtNewDiagnosis.Name = "txtNewDiagnosis";
            this.txtNewDiagnosis.Size = new System.Drawing.Size(390, 30);
            this.txtNewDiagnosis.TabIndex = 25;
            // 
            // btnAddDiagnosis
            // 
            this.btnAddDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddDiagnosis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddDiagnosis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDiagnosis.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddDiagnosis.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddDiagnosis.Location = new System.Drawing.Point(400, 448);
            this.btnAddDiagnosis.Name = "btnAddDiagnosis";
            this.btnAddDiagnosis.Size = new System.Drawing.Size(70, 32);
            this.btnAddDiagnosis.TabIndex = 26;
            this.btnAddDiagnosis.Text = "Add";
            this.btnAddDiagnosis.UseVisualStyleBackColor = false;
            this.btnAddDiagnosis.Click += new System.EventHandler(this.btnAddDiagnosis_Click);
            // 
            // btnRemoveDiagnosis
            // 
            this.btnRemoveDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveDiagnosis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveDiagnosis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveDiagnosis.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRemoveDiagnosis.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveDiagnosis.Location = new System.Drawing.Point(478, 448);
            this.btnRemoveDiagnosis.Name = "btnRemoveDiagnosis";
            this.btnRemoveDiagnosis.Size = new System.Drawing.Size(90, 32);
            this.btnRemoveDiagnosis.TabIndex = 27;
            this.btnRemoveDiagnosis.Text = "Remove";
            this.btnRemoveDiagnosis.UseVisualStyleBackColor = false;
            this.btnRemoveDiagnosis.Click += new System.EventHandler(this.btnRemoveDiagnosis_Click);
            // 
            // pnlRx
            // 
            this.pnlRx.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRx.Controls.Add(this.dgvRx);
            this.pnlRx.Controls.Add(this.lblRxHint);
            this.pnlRx.Controls.Add(this.btnAddRx);
            this.pnlRx.Controls.Add(this.btnRemoveRx);
            this.pnlRx.Location = new System.Drawing.Point(16, 132);
            this.pnlRx.Name = "pnlRx";
            this.pnlRx.Size = new System.Drawing.Size(1060, 518);
            this.pnlRx.TabIndex = 14;
            // 
            // dgvRx
            // 
            this.dgvRx.AllowUserToAddRows = false;
            this.dgvRx.AllowUserToDeleteRows = false;
            this.dgvRx.AllowUserToResizeRows = false;
            this.dgvRx.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRx.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRx.ColumnHeadersHeight = 29;
            this.dgvRx.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMed,
            this.colDose,
            this.colFreq,
            this.colDur,
            this.colInstr});
            this.dgvRx.Location = new System.Drawing.Point(0, 0);
            this.dgvRx.MultiSelect = false;
            this.dgvRx.Name = "dgvRx";
            this.dgvRx.ReadOnly = true;
            this.dgvRx.RowHeadersWidth = 51;
            this.dgvRx.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvRx.Size = new System.Drawing.Size(1060, 404);
            this.dgvRx.TabIndex = 28;
            // 
            // colMed
            // 
            this.colMed.FillWeight = 38F;
            this.colMed.HeaderText = "Medication";
            this.colMed.MinimumWidth = 6;
            this.colMed.Name = "colMed";
            this.colMed.ReadOnly = true;
            // 
            // colDose
            // 
            this.colDose.FillWeight = 22F;
            this.colDose.HeaderText = "Dosage";
            this.colDose.MinimumWidth = 6;
            this.colDose.Name = "colDose";
            this.colDose.ReadOnly = true;
            // 
            // colFreq
            // 
            this.colFreq.FillWeight = 28F;
            this.colFreq.HeaderText = "Frequency";
            this.colFreq.MinimumWidth = 6;
            this.colFreq.Name = "colFreq";
            this.colFreq.ReadOnly = true;
            // 
            // colDur
            // 
            this.colDur.FillWeight = 22F;
            this.colDur.HeaderText = "Duration";
            this.colDur.MinimumWidth = 6;
            this.colDur.Name = "colDur";
            this.colDur.ReadOnly = true;
            // 
            // colInstr
            // 
            this.colInstr.FillWeight = 40F;
            this.colInstr.HeaderText = "Instructions";
            this.colInstr.MinimumWidth = 6;
            this.colInstr.Name = "colInstr";
            this.colInstr.ReadOnly = true;
            // 
            // lblRxHint
            // 
            this.lblRxHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRxHint.AutoSize = true;
            this.lblRxHint.Location = new System.Drawing.Point(0, 416);
            this.lblRxHint.Name = "lblRxHint";
            this.lblRxHint.Size = new System.Drawing.Size(449, 23);
            this.lblRxHint.TabIndex = 29;
            this.lblRxHint.Tag = "muted";
            this.lblRxHint.Text = "Prescriptions are optional. Edit a cell by double-clicking it.";
            // 
            // btnAddRx
            // 
            this.btnAddRx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddRx.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRx.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRx.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddRx.Location = new System.Drawing.Point(0, 446);
            this.btnAddRx.Name = "btnAddRx";
            this.btnAddRx.Size = new System.Drawing.Size(150, 32);
            this.btnAddRx.TabIndex = 30;
            this.btnAddRx.Text = "Add Prescription";
            this.btnAddRx.UseVisualStyleBackColor = false;
            this.btnAddRx.Click += new System.EventHandler(this.btnAddRx_Click);
            // 
            // btnRemoveRx
            // 
            this.btnRemoveRx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveRx.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveRx.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveRx.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRemoveRx.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveRx.Location = new System.Drawing.Point(160, 446);
            this.btnRemoveRx.Name = "btnRemoveRx";
            this.btnRemoveRx.Size = new System.Drawing.Size(110, 32);
            this.btnRemoveRx.TabIndex = 31;
            this.btnRemoveRx.Text = "Remove";
            this.btnRemoveRx.UseVisualStyleBackColor = false;
            this.btnRemoveRx.Click += new System.EventHandler(this.btnRemoveRx_Click);
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveDraft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSaveDraft.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnSaveDraft.Location = new System.Drawing.Point(16, 662);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(110, 38);
            this.btnSaveDraft.TabIndex = 15;
            this.btnSaveDraft.Text = "Save Draft";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.btnSaveDraft_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnComplete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnComplete.Location = new System.Drawing.Point(134, 662);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(140, 38);
            this.btnComplete.TabIndex = 16;
            this.btnComplete.Text = "Mark Complete";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnAddendum
            // 
            this.btnAddendum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddendum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddendum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddendum.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddendum.Kind = ClinicSystem.UI.Controls.ButtonKind.Ghost;
            this.btnAddendum.Location = new System.Drawing.Point(282, 662);
            this.btnAddendum.Name = "btnAddendum";
            this.btnAddendum.Size = new System.Drawing.Size(130, 38);
            this.btnAddendum.TabIndex = 17;
            this.btnAddendum.Text = "Add Addendum";
            this.btnAddendum.UseVisualStyleBackColor = false;
            this.btnAddendum.Click += new System.EventHandler(this.btnAddendum_Click);
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGapV.Location = new System.Drawing.Point(320, 0);
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 728);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardList
            // 
            this.cardList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardList.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardList.Controls.Add(this.dgvVisits);
            this.cardList.Controls.Add(this.lblListTitle);
            this.cardList.Dock = System.Windows.Forms.DockStyle.Left;
            this.cardList.Location = new System.Drawing.Point(0, 0);
            this.cardList.Name = "cardList";
            this.cardList.Padding = new System.Windows.Forms.Padding(16);
            this.cardList.Size = new System.Drawing.Size(320, 728);
            this.cardList.TabIndex = 2;
            // 
            // dgvVisits
            // 
            this.dgvVisits.AllowUserToAddRows = false;
            this.dgvVisits.AllowUserToDeleteRows = false;
            this.dgvVisits.AllowUserToResizeRows = false;
            this.dgvVisits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVisits.ColumnHeadersHeight = 29;
            this.dgvVisits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colPatient,
            this.colNote});
            this.dgvVisits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVisits.Location = new System.Drawing.Point(16, 52);
            this.dgvVisits.MultiSelect = false;
            this.dgvVisits.Name = "dgvVisits";
            this.dgvVisits.ReadOnly = true;
            this.dgvVisits.RowHeadersWidth = 51;
            this.dgvVisits.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvVisits.Size = new System.Drawing.Size(288, 660);
            this.dgvVisits.TabIndex = 3;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 60F;
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 90F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colNote
            // 
            this.colNote.FillWeight = 50F;
            this.colNote.HeaderText = "Note";
            this.colNote.MinimumWidth = 6;
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Location = new System.Drawing.Point(16, 16);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(288, 36);
            this.lblListTitle.TabIndex = 4;
            this.lblListTitle.Tag = "cardtitle";
            this.lblListTitle.Text = "My Visits";
            // 
            // ucVisitRecords
            // 
            this.Controls.Add(this.cardNote);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardList);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucVisitRecords";
            this.Size = new System.Drawing.Size(1428, 728);
            this.cardNote.ResumeLayout(false);
            this.cardNote.PerformLayout();
            this.pnlNote.ResumeLayout(false);
            this.pnlNote.PerformLayout();
            this.pnlDiag.ResumeLayout(false);
            this.pnlDiag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).EndInit();
            this.pnlRx.ResumeLayout(false);
            this.pnlRx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRx)).EndInit();
            this.cardList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            this.ResumeLayout(false);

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
