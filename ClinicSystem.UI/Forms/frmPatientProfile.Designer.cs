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
            this.lblPrivacy = new System.Windows.Forms.Label();
            this.btnClose = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSaveProfile = new ClinicSystem.UI.Controls.ModernButton();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblFirstNameCap = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastNameCap = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblBirthCap = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblContactCap = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblEmNameCap = new System.Windows.Forms.Label();
            this.txtEmName = new System.Windows.Forms.TextBox();
            this.lblEmNumberCap = new System.Windows.Forms.Label();
            this.txtEmNumber = new System.Windows.Forms.TextBox();
            this.chkConsent = new System.Windows.Forms.CheckBox();
            this.lblConsentDateCap = new System.Windows.Forms.Label();
            this.dtpConsentDate = new System.Windows.Forms.DateTimePicker();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblClinicalTitle = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).BeginInit();
            this.cardDetails.SuspendLayout();
            this.cardClinical.SuspendLayout();
            this.cardAppts.SuspendLayout();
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
            this.cardDetails.Location = new System.Drawing.Point(24, 76);
            this.cardDetails.Name = "cardDetails";
            this.cardDetails.Size = new System.Drawing.Size(430, 304);
            this.cardDetails.TabIndex = 2;
            this.cardDetails.Controls.Add(this.lblDetailsTitle);
            this.cardDetails.Controls.Add(this.lblFirstNameCap);
            this.cardDetails.Controls.Add(this.txtFirstName);
            this.cardDetails.Controls.Add(this.lblLastNameCap);
            this.cardDetails.Controls.Add(this.txtLastName);
            this.cardDetails.Controls.Add(this.lblBirthCap);
            this.cardDetails.Controls.Add(this.dtpBirthDate);
            this.cardDetails.Controls.Add(this.lblContactCap);
            this.cardDetails.Controls.Add(this.txtContact);
            this.cardDetails.Controls.Add(this.lblEmNameCap);
            this.cardDetails.Controls.Add(this.txtEmName);
            this.cardDetails.Controls.Add(this.lblEmNumberCap);
            this.cardDetails.Controls.Add(this.txtEmNumber);
            this.cardDetails.Controls.Add(this.chkConsent);
            this.cardDetails.Controls.Add(this.lblConsentDateCap);
            this.cardDetails.Controls.Add(this.dtpConsentDate);
            this.cardDetails.Controls.Add(this.chkActive);
            // 
            // cardClinical
            // 
            this.cardClinical.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardClinical.Location = new System.Drawing.Point(470, 76);
            this.cardClinical.Name = "cardClinical";
            this.cardClinical.Size = new System.Drawing.Size(406, 304);
            this.cardClinical.TabIndex = 3;
            this.cardClinical.Controls.Add(this.lblClinicalTitle);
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
            this.cardAppts.Size = new System.Drawing.Size(852, 176);
            this.cardAppts.TabIndex = 4;
            this.cardAppts.Controls.Add(this.lblApptsTitle);
            this.cardAppts.Controls.Add(this.dgvAppts);
            // 
            // lblPrivacy
            // 
            this.lblPrivacy.AutoSize = true;
            this.lblPrivacy.Location = new System.Drawing.Point(26, 596);
            this.lblPrivacy.Name = "lblPrivacy";
            this.lblPrivacy.TabIndex = 5;
            this.lblPrivacy.Text = "Visit notes are visible to Providers only.";
            this.lblPrivacy.Tag = "muted";
            // 
            // btnClose
            // 
            this.btnClose.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnClose.Location = new System.Drawing.Point(666, 586);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 38);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Location = new System.Drawing.Point(776, 586);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(100, 38);
            this.btnSaveProfile.TabIndex = 7;
            this.btnSaveProfile.Text = "Save";
            this.btnSaveProfile.Click += new System.EventHandler(this.btnSaveProfile_Click);
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.TabIndex = 8;
            this.lblDetailsTitle.Text = "Patient Details";
            this.lblDetailsTitle.Tag = "cardtitle";
            // 
            // lblFirstNameCap
            // 
            this.lblFirstNameCap.AutoSize = true;
            this.lblFirstNameCap.Location = new System.Drawing.Point(16, 46);
            this.lblFirstNameCap.Name = "lblFirstNameCap";
            this.lblFirstNameCap.TabIndex = 9;
            this.lblFirstNameCap.Text = "First name";
            this.lblFirstNameCap.Tag = "muted";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtFirstName.Location = new System.Drawing.Point(16, 66);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(191, 26);
            this.txtFirstName.TabIndex = 10;
            // 
            // lblLastNameCap
            // 
            this.lblLastNameCap.AutoSize = true;
            this.lblLastNameCap.Location = new System.Drawing.Point(223, 46);
            this.lblLastNameCap.Name = "lblLastNameCap";
            this.lblLastNameCap.TabIndex = 11;
            this.lblLastNameCap.Text = "Last name";
            this.lblLastNameCap.Tag = "muted";
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLastName.Location = new System.Drawing.Point(223, 66);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(191, 26);
            this.txtLastName.TabIndex = 12;
            // 
            // lblBirthCap
            // 
            this.lblBirthCap.AutoSize = true;
            this.lblBirthCap.Location = new System.Drawing.Point(16, 104);
            this.lblBirthCap.Name = "lblBirthCap";
            this.lblBirthCap.TabIndex = 13;
            this.lblBirthCap.Text = "Date of birth";
            this.lblBirthCap.Tag = "muted";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpBirthDate.Location = new System.Drawing.Point(16, 124);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(190, 25);
            this.dtpBirthDate.TabIndex = 14;
            // 
            // lblContactCap
            // 
            this.lblContactCap.AutoSize = true;
            this.lblContactCap.Location = new System.Drawing.Point(224, 104);
            this.lblContactCap.Name = "lblContactCap";
            this.lblContactCap.TabIndex = 15;
            this.lblContactCap.Text = "Contact number";
            this.lblContactCap.Tag = "muted";
            // 
            // txtContact
            // 
            this.txtContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtContact.Location = new System.Drawing.Point(224, 124);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(190, 26);
            this.txtContact.TabIndex = 16;
            // 
            // lblEmNameCap
            // 
            this.lblEmNameCap.AutoSize = true;
            this.lblEmNameCap.Location = new System.Drawing.Point(16, 162);
            this.lblEmNameCap.Name = "lblEmNameCap";
            this.lblEmNameCap.TabIndex = 17;
            this.lblEmNameCap.Text = "Emergency contact name";
            this.lblEmNameCap.Tag = "muted";
            // 
            // txtEmName
            // 
            this.txtEmName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtEmName.Location = new System.Drawing.Point(16, 182);
            this.txtEmName.Name = "txtEmName";
            this.txtEmName.Size = new System.Drawing.Size(190, 26);
            this.txtEmName.TabIndex = 18;
            // 
            // lblEmNumberCap
            // 
            this.lblEmNumberCap.AutoSize = true;
            this.lblEmNumberCap.Location = new System.Drawing.Point(224, 162);
            this.lblEmNumberCap.Name = "lblEmNumberCap";
            this.lblEmNumberCap.TabIndex = 19;
            this.lblEmNumberCap.Text = "Emergency contact number";
            this.lblEmNumberCap.Tag = "muted";
            // 
            // txtEmNumber
            // 
            this.txtEmNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtEmNumber.Location = new System.Drawing.Point(224, 182);
            this.txtEmNumber.Name = "txtEmNumber";
            this.txtEmNumber.Size = new System.Drawing.Size(190, 26);
            this.txtEmNumber.TabIndex = 20;
            // 
            // chkConsent
            // 
            this.chkConsent.AutoSize = true;
            this.chkConsent.Location = new System.Drawing.Point(16, 226);
            this.chkConsent.Name = "chkConsent";
            this.chkConsent.TabIndex = 21;
            this.chkConsent.Text = "Consent given";
            // 
            // lblConsentDateCap
            // 
            this.lblConsentDateCap.AutoSize = true;
            this.lblConsentDateCap.Location = new System.Drawing.Point(224, 228);
            this.lblConsentDateCap.Name = "lblConsentDateCap";
            this.lblConsentDateCap.TabIndex = 22;
            this.lblConsentDateCap.Text = "Consent date";
            this.lblConsentDateCap.Tag = "muted";
            // 
            // dtpConsentDate
            // 
            this.dtpConsentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpConsentDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpConsentDate.Location = new System.Drawing.Point(310, 224);
            this.dtpConsentDate.Name = "dtpConsentDate";
            this.dtpConsentDate.Size = new System.Drawing.Size(104, 25);
            this.dtpConsentDate.TabIndex = 23;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(16, 260);
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 24;
            this.chkActive.Text = "Patient record is active";
            // 
            // lblClinicalTitle
            // 
            this.lblClinicalTitle.AutoSize = true;
            this.lblClinicalTitle.Location = new System.Drawing.Point(16, 12);
            this.lblClinicalTitle.Name = "lblClinicalTitle";
            this.lblClinicalTitle.TabIndex = 25;
            this.lblClinicalTitle.Text = "Patient Profile";
            this.lblClinicalTitle.Tag = "cardtitle";
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Location = new System.Drawing.Point(16, 46);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.TabIndex = 26;
            this.lblAllergies.Text = "Allergies";
            this.lblAllergies.Tag = "muted";
            // 
            // txtAllergies
            // 
            this.txtAllergies.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtAllergies.Multiline = true;
            this.txtAllergies.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAllergies.Location = new System.Drawing.Point(16, 66);
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.Size = new System.Drawing.Size(374, 52);
            this.txtAllergies.TabIndex = 27;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(16, 126);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.TabIndex = 28;
            this.lblHistory.Text = "Medical history";
            this.lblHistory.Tag = "muted";
            // 
            // txtHistory
            // 
            this.txtHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtHistory.Multiline = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Location = new System.Drawing.Point(16, 146);
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.Size = new System.Drawing.Size(374, 58);
            this.txtHistory.TabIndex = 29;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(16, 212);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 30;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Tag = "muted";
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Location = new System.Drawing.Point(16, 232);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(374, 52);
            this.txtNotes.TabIndex = 31;
            // 
            // lblApptsTitle
            // 
            this.lblApptsTitle.AutoSize = true;
            this.lblApptsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblApptsTitle.Name = "lblApptsTitle";
            this.lblApptsTitle.TabIndex = 32;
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
            this.dgvAppts.Location = new System.Drawing.Point(16, 44);
            this.dgvAppts.Name = "dgvAppts";
            this.dgvAppts.Size = new System.Drawing.Size(820, 116);
            this.dgvAppts.TabIndex = 33;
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
            this.colApptProvider.FillWeight = 90F;
            this.colApptProvider.HeaderText = "Provider";
            this.colApptProvider.Name = "colApptProvider";
            this.colApptProvider.ReadOnly = true;
            // 
            // colApptType
            // 
            this.colApptType.FillWeight = 80F;
            this.colApptType.HeaderText = "Type";
            this.colApptType.Name = "colApptType";
            this.colApptType.ReadOnly = true;
            // 
            // colApptStatus
            // 
            this.colApptStatus.FillWeight = 70F;
            this.colApptStatus.HeaderText = "Status";
            this.colApptStatus.Name = "colApptStatus";
            this.colApptStatus.ReadOnly = true;
            // 
            // frmPatientProfile
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 640);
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
            this.Controls.Add(this.lblPrivacy);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveProfile);
            this.cardDetails.ResumeLayout(false);
            this.cardDetails.PerformLayout();
            this.cardClinical.ResumeLayout(false);
            this.cardClinical.PerformLayout();
            this.cardAppts.ResumeLayout(false);
            this.cardAppts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.Label lblPatientMeta;
        private ClinicSystem.UI.Controls.RoundedPanel cardDetails;
        private ClinicSystem.UI.Controls.RoundedPanel cardClinical;
        private ClinicSystem.UI.Controls.RoundedPanel cardAppts;
        private System.Windows.Forms.Label lblPrivacy;
        private ClinicSystem.UI.Controls.ModernButton btnClose;
        private ClinicSystem.UI.Controls.ModernButton btnSaveProfile;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblFirstNameCap;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastNameCap;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblBirthCap;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblContactCap;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblEmNameCap;
        private System.Windows.Forms.TextBox txtEmName;
        private System.Windows.Forms.Label lblEmNumberCap;
        private System.Windows.Forms.TextBox txtEmNumber;
        private System.Windows.Forms.CheckBox chkConsent;
        private System.Windows.Forms.Label lblConsentDateCap;
        private System.Windows.Forms.DateTimePicker dtpConsentDate;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblClinicalTitle;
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
    }
}
