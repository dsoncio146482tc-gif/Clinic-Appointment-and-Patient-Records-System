namespace ClinicSystem.UI.Forms
{
    partial class frmPatientProfile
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
            this.lblPatientName = new System.Windows.Forms.Label();
            this.lblPatientMeta = new System.Windows.Forms.Label();
            this.cardDetails = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardClinical = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardAppts = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardVisits = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnClose = new ClinicSystem.UI.Controls.ModernButton();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblBirthDateCap = new System.Windows.Forms.Label();
            this.lblBirthDateVal = new System.Windows.Forms.Label();
            this.lblContactCap = new System.Windows.Forms.Label();
            this.lblContactVal = new System.Windows.Forms.Label();
            this.lblEmergencyCap = new System.Windows.Forms.Label();
            this.lblEmergencyVal = new System.Windows.Forms.Label();
            this.lblConsentCap = new System.Windows.Forms.Label();
            this.lblConsentVal = new System.Windows.Forms.Label();
            this.lblStatusCap = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.lblClinicalTitle = new System.Windows.Forms.Label();
            this.btnSaveProfile = new ClinicSystem.UI.Controls.ModernButton();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblApptsTitle = new System.Windows.Forms.Label();
            this.colApptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApptProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApptType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApptStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAppts = new System.Windows.Forms.DataGridView();
            this.lblVisitsTitle = new System.Windows.Forms.Label();
            this.colVisitDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVisitProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVisitDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVisits = new System.Windows.Forms.DataGridView();
            this.lblVisitsLocked = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            this.cardDetails.SuspendLayout();
            this.cardClinical.SuspendLayout();
            this.cardAppts.SuspendLayout();
            this.cardVisits.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPatientName
            // 
            this.lblPatientName.AutoSize = true;
            this.lblPatientName.Location = new System.Drawing.Point(24, 14);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.TabIndex = 0;
            this.lblPatientName.Text = "Patient Name";
            this.lblPatientName.Tag = "title";
            // 
            // lblPatientMeta
            // 
            this.lblPatientMeta.AutoSize = true;
            this.lblPatientMeta.Location = new System.Drawing.Point(26, 48);
            this.lblPatientMeta.Name = "lblPatientMeta";
            this.lblPatientMeta.TabIndex = 1;
            this.lblPatientMeta.Text = "P-0000  |  Active";
            this.lblPatientMeta.Tag = "muted";
            // 
            // cardDetails
            // 
            this.cardDetails.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardDetails.Location = new System.Drawing.Point(24, 80);
            this.cardDetails.Name = "cardDetails";
            this.cardDetails.Size = new System.Drawing.Size(400, 300);
            this.cardDetails.TabIndex = 2;
            this.cardDetails.Controls.Add(this.lblDetailsTitle);
            this.cardDetails.Controls.Add(this.lblBirthDateCap);
            this.cardDetails.Controls.Add(this.lblBirthDateVal);
            this.cardDetails.Controls.Add(this.lblContactCap);
            this.cardDetails.Controls.Add(this.lblContactVal);
            this.cardDetails.Controls.Add(this.lblEmergencyCap);
            this.cardDetails.Controls.Add(this.lblEmergencyVal);
            this.cardDetails.Controls.Add(this.lblConsentCap);
            this.cardDetails.Controls.Add(this.lblConsentVal);
            this.cardDetails.Controls.Add(this.lblStatusCap);
            this.cardDetails.Controls.Add(this.lblStatusVal);
            // 
            // cardClinical
            // 
            this.cardClinical.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardClinical.Location = new System.Drawing.Point(440, 80);
            this.cardClinical.Name = "cardClinical";
            this.cardClinical.Size = new System.Drawing.Size(436, 300);
            this.cardClinical.TabIndex = 3;
            this.cardClinical.Controls.Add(this.lblClinicalTitle);
            this.cardClinical.Controls.Add(this.btnSaveProfile);
            this.cardClinical.Controls.Add(this.lblAllergies);
            this.cardClinical.Controls.Add(this.txtAllergies);
            this.cardClinical.Controls.Add(this.lblHistory);
            this.cardClinical.Controls.Add(this.txtHistory);
            this.cardClinical.Controls.Add(this.lblNotes);
            this.cardClinical.Controls.Add(this.txtNotes);
            // 
            // cardAppts
            // 
            this.cardAppts.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardAppts.Location = new System.Drawing.Point(24, 396);
            this.cardAppts.Name = "cardAppts";
            this.cardAppts.Size = new System.Drawing.Size(420, 212);
            this.cardAppts.TabIndex = 4;
            this.cardAppts.Controls.Add(this.lblApptsTitle);
            this.cardAppts.Controls.Add(this.dgvAppts);
            // 
            // cardVisits
            // 
            this.cardVisits.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardVisits.Location = new System.Drawing.Point(456, 396);
            this.cardVisits.Name = "cardVisits";
            this.cardVisits.Size = new System.Drawing.Size(420, 212);
            this.cardVisits.TabIndex = 5;
            this.cardVisits.Controls.Add(this.lblVisitsTitle);
            this.cardVisits.Controls.Add(this.dgvVisits);
            this.cardVisits.Controls.Add(this.lblVisitsLocked);
            // 
            // btnClose
            // 
            this.btnClose.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnClose.Location = new System.Drawing.Point(776, 622);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 36);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.TabIndex = 7;
            this.lblDetailsTitle.Text = "Personal Details";
            this.lblDetailsTitle.Tag = "cardtitle";
            // 
            // lblBirthDateCap
            // 
            this.lblBirthDateCap.AutoSize = true;
            this.lblBirthDateCap.Location = new System.Drawing.Point(16, 50);
            this.lblBirthDateCap.Name = "lblBirthDateCap";
            this.lblBirthDateCap.TabIndex = 8;
            this.lblBirthDateCap.Text = "Birth date";
            this.lblBirthDateCap.Tag = "muted";
            // 
            // lblBirthDateVal
            // 
            this.lblBirthDateVal.AutoSize = true;
            this.lblBirthDateVal.Location = new System.Drawing.Point(16, 68);
            this.lblBirthDateVal.Name = "lblBirthDateVal";
            this.lblBirthDateVal.TabIndex = 9;
            this.lblBirthDateVal.Text = "-";
            // 
            // lblContactCap
            // 
            this.lblContactCap.AutoSize = true;
            this.lblContactCap.Location = new System.Drawing.Point(16, 99);
            this.lblContactCap.Name = "lblContactCap";
            this.lblContactCap.TabIndex = 10;
            this.lblContactCap.Text = "Contact number";
            this.lblContactCap.Tag = "muted";
            // 
            // lblContactVal
            // 
            this.lblContactVal.AutoSize = true;
            this.lblContactVal.Location = new System.Drawing.Point(16, 117);
            this.lblContactVal.Name = "lblContactVal";
            this.lblContactVal.TabIndex = 11;
            this.lblContactVal.Text = "-";
            // 
            // lblEmergencyCap
            // 
            this.lblEmergencyCap.AutoSize = true;
            this.lblEmergencyCap.Location = new System.Drawing.Point(16, 148);
            this.lblEmergencyCap.Name = "lblEmergencyCap";
            this.lblEmergencyCap.TabIndex = 12;
            this.lblEmergencyCap.Text = "Emergency contact";
            this.lblEmergencyCap.Tag = "muted";
            // 
            // lblEmergencyVal
            // 
            this.lblEmergencyVal.AutoSize = true;
            this.lblEmergencyVal.Location = new System.Drawing.Point(16, 166);
            this.lblEmergencyVal.Name = "lblEmergencyVal";
            this.lblEmergencyVal.TabIndex = 13;
            this.lblEmergencyVal.Text = "-";
            // 
            // lblConsentCap
            // 
            this.lblConsentCap.AutoSize = true;
            this.lblConsentCap.Location = new System.Drawing.Point(16, 197);
            this.lblConsentCap.Name = "lblConsentCap";
            this.lblConsentCap.TabIndex = 14;
            this.lblConsentCap.Text = "Consent recorded";
            this.lblConsentCap.Tag = "muted";
            // 
            // lblConsentVal
            // 
            this.lblConsentVal.AutoSize = true;
            this.lblConsentVal.Location = new System.Drawing.Point(16, 215);
            this.lblConsentVal.Name = "lblConsentVal";
            this.lblConsentVal.TabIndex = 15;
            this.lblConsentVal.Text = "-";
            // 
            // lblStatusCap
            // 
            this.lblStatusCap.AutoSize = true;
            this.lblStatusCap.Location = new System.Drawing.Point(16, 246);
            this.lblStatusCap.Name = "lblStatusCap";
            this.lblStatusCap.TabIndex = 16;
            this.lblStatusCap.Text = "Record status";
            this.lblStatusCap.Tag = "muted";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.AutoSize = true;
            this.lblStatusVal.Location = new System.Drawing.Point(16, 264);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.TabIndex = 17;
            this.lblStatusVal.Text = "-";
            // 
            // lblClinicalTitle
            // 
            this.lblClinicalTitle.AutoSize = true;
            this.lblClinicalTitle.Location = new System.Drawing.Point(16, 14);
            this.lblClinicalTitle.Name = "lblClinicalTitle";
            this.lblClinicalTitle.TabIndex = 18;
            this.lblClinicalTitle.Text = "Allergies, History and Notes";
            this.lblClinicalTitle.Tag = "cardtitle";
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Location = new System.Drawing.Point(320, 8);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(100, 32);
            this.btnSaveProfile.TabIndex = 19;
            this.btnSaveProfile.Text = "Save";
            this.btnSaveProfile.Click += new System.EventHandler(this.btnSaveProfile_Click);
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Location = new System.Drawing.Point(16, 50);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.TabIndex = 20;
            this.lblAllergies.Text = "Allergies";
            this.lblAllergies.Tag = "muted";
            // 
            // txtAllergies
            // 
            this.txtAllergies.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtAllergies.Multiline = true;
            this.txtAllergies.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAllergies.Location = new System.Drawing.Point(16, 70);
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.Size = new System.Drawing.Size(404, 44);
            this.txtAllergies.TabIndex = 21;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(16, 122);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.TabIndex = 22;
            this.lblHistory.Text = "Medical history";
            this.lblHistory.Tag = "muted";
            // 
            // txtHistory
            // 
            this.txtHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtHistory.Multiline = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Location = new System.Drawing.Point(16, 142);
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.Size = new System.Drawing.Size(404, 56);
            this.txtHistory.TabIndex = 23;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(16, 206);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 24;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Tag = "muted";
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Location = new System.Drawing.Point(16, 226);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(404, 56);
            this.txtNotes.TabIndex = 25;
            // 
            // lblApptsTitle
            // 
            this.lblApptsTitle.AutoSize = true;
            this.lblApptsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblApptsTitle.Name = "lblApptsTitle";
            this.lblApptsTitle.TabIndex = 26;
            this.lblApptsTitle.Text = "Appointment History";
            this.lblApptsTitle.Tag = "cardtitle";
            // 
            // dgvAppts
            // 
            this.dgvAppts.AllowUserToAddRows = false;
            this.dgvAppts.AllowUserToDeleteRows = false;
            this.dgvAppts.AllowUserToResizeRows = false;
            this.dgvAppts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppts.MultiSelect = false;
            this.dgvAppts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvAppts.ReadOnly = true;
            this.dgvAppts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colApptDate,
            this.colApptProvider,
            this.colApptType,
            this.colApptStatus});
            this.dgvAppts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAppts.Location = new System.Drawing.Point(16, 46);
            this.dgvAppts.Name = "dgvAppts";
            this.dgvAppts.Size = new System.Drawing.Size(388, 150);
            this.dgvAppts.TabIndex = 27;
            // 
            // lblVisitsTitle
            // 
            this.lblVisitsTitle.AutoSize = true;
            this.lblVisitsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblVisitsTitle.Name = "lblVisitsTitle";
            this.lblVisitsTitle.TabIndex = 28;
            this.lblVisitsTitle.Text = "Visit History";
            this.lblVisitsTitle.Tag = "cardtitle";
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
            this.colVisitDate,
            this.colVisitProvider,
            this.colVisitDiagnosis});
            this.dgvVisits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVisits.Location = new System.Drawing.Point(16, 46);
            this.dgvVisits.Name = "dgvVisits";
            this.dgvVisits.Size = new System.Drawing.Size(388, 150);
            this.dgvVisits.TabIndex = 29;
            // 
            // lblVisitsLocked
            // 
            this.lblVisitsLocked.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblVisitsLocked.Location = new System.Drawing.Point(16, 46);
            this.lblVisitsLocked.Name = "lblVisitsLocked";
            this.lblVisitsLocked.Size = new System.Drawing.Size(388, 150);
            this.lblVisitsLocked.TabIndex = 30;
            this.lblVisitsLocked.Text = "Visit notes are visible to Providers only.";
            this.lblVisitsLocked.Tag = "muted";
            // 
            // colApptDate
            // 
            this.colApptDate.FillWeight = 60F;
            this.colApptDate.HeaderText = "Date";
            this.colApptDate.Name = "colApptDate";
            this.colApptDate.ReadOnly = true;
            // 
            // colApptProvider
            // 
            this.colApptProvider.FillWeight = 80F;
            this.colApptProvider.HeaderText = "Provider";
            this.colApptProvider.Name = "colApptProvider";
            this.colApptProvider.ReadOnly = true;
            // 
            // colApptType
            // 
            this.colApptType.FillWeight = 70F;
            this.colApptType.HeaderText = "Type";
            this.colApptType.Name = "colApptType";
            this.colApptType.ReadOnly = true;
            // 
            // colApptStatus
            // 
            this.colApptStatus.FillWeight = 60F;
            this.colApptStatus.HeaderText = "Status";
            this.colApptStatus.Name = "colApptStatus";
            this.colApptStatus.ReadOnly = true;
            // 
            // colVisitDate
            // 
            this.colVisitDate.FillWeight = 60F;
            this.colVisitDate.HeaderText = "Date";
            this.colVisitDate.Name = "colVisitDate";
            this.colVisitDate.ReadOnly = true;
            // 
            // colVisitProvider
            // 
            this.colVisitProvider.FillWeight = 80F;
            this.colVisitProvider.HeaderText = "Provider";
            this.colVisitProvider.Name = "colVisitProvider";
            this.colVisitProvider.ReadOnly = true;
            // 
            // colVisitDiagnosis
            // 
            this.colVisitDiagnosis.FillWeight = 110F;
            this.colVisitDiagnosis.HeaderText = "Diagnosis";
            this.colVisitDiagnosis.Name = "colVisitDiagnosis";
            this.colVisitDiagnosis.ReadOnly = true;
            // 
            // frmPatientProfile
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 670);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmPatientProfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Patient Profile";
            this.Controls.Add(this.lblPatientName);
            this.Controls.Add(this.lblPatientMeta);
            this.Controls.Add(this.cardDetails);
            this.Controls.Add(this.cardClinical);
            this.Controls.Add(this.cardAppts);
            this.Controls.Add(this.cardVisits);
            this.Controls.Add(this.btnClose);
            this.cardDetails.ResumeLayout(false);
            this.cardDetails.PerformLayout();
            this.cardClinical.ResumeLayout(false);
            this.cardClinical.PerformLayout();
            this.cardAppts.ResumeLayout(false);
            this.cardAppts.PerformLayout();
            this.cardVisits.ResumeLayout(false);
            this.cardVisits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.Label lblPatientMeta;
        private ClinicSystem.UI.Controls.RoundedPanel cardDetails;
        private ClinicSystem.UI.Controls.RoundedPanel cardClinical;
        private ClinicSystem.UI.Controls.RoundedPanel cardAppts;
        private ClinicSystem.UI.Controls.RoundedPanel cardVisits;
        private ClinicSystem.UI.Controls.ModernButton btnClose;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblBirthDateCap;
        private System.Windows.Forms.Label lblBirthDateVal;
        private System.Windows.Forms.Label lblContactCap;
        private System.Windows.Forms.Label lblContactVal;
        private System.Windows.Forms.Label lblEmergencyCap;
        private System.Windows.Forms.Label lblEmergencyVal;
        private System.Windows.Forms.Label lblConsentCap;
        private System.Windows.Forms.Label lblConsentVal;
        private System.Windows.Forms.Label lblStatusCap;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Label lblClinicalTitle;
        private ClinicSystem.UI.Controls.ModernButton btnSaveProfile;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.TextBox txtHistory;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblApptsTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApptProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApptType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApptStatus;
        private System.Windows.Forms.DataGridView dgvAppts;
        private System.Windows.Forms.Label lblVisitsTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVisitDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVisitProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVisitDiagnosis;
        private System.Windows.Forms.DataGridView dgvVisits;
        private System.Windows.Forms.Label lblVisitsLocked;
    }
}
