namespace ClinicSystem.UI.Forms
{
    partial class frmPatientRegistration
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.cardInfo = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.lblPatientNo = new System.Windows.Forms.Label();
            this.txtPatientNo = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.cardEmergency = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblEmergencyTitle = new System.Windows.Forms.Label();
            this.lblEmergencyName = new System.Windows.Forms.Label();
            this.txtEmergencyName = new System.Windows.Forms.TextBox();
            this.lblEmergencyContact = new System.Windows.Forms.Label();
            this.txtEmergencyContact = new System.Windows.Forms.TextBox();
            this.cardProfile = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.cardConsent = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblConsentTitle = new System.Windows.Forms.Label();
            this.chkConsent = new System.Windows.Forms.CheckBox();
            this.lblConsentDate = new System.Windows.Forms.Label();
            this.dtpConsentDate = new System.Windows.Forms.DateTimePicker();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSave = new ClinicSystem.UI.Controls.ModernButton();
            this.cardInfo.SuspendLayout();
            this.cardEmergency.SuspendLayout();
            this.cardProfile.SuspendLayout();
            this.cardConsent.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(102, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "title";
            this.lblTitle.Text = "Register Patient";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(514, 16);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Fields marked * are required. The patient number is created when the record is sa" +
    "ved.";
            // 
            // cardInfo
            // 
            this.cardInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardInfo.Controls.Add(this.lblInfoTitle);
            this.cardInfo.Controls.Add(this.lblPatientNo);
            this.cardInfo.Controls.Add(this.txtPatientNo);
            this.cardInfo.Controls.Add(this.lblFirstName);
            this.cardInfo.Controls.Add(this.txtFirstName);
            this.cardInfo.Controls.Add(this.lblLastName);
            this.cardInfo.Controls.Add(this.txtLastName);
            this.cardInfo.Controls.Add(this.lblBirthDate);
            this.cardInfo.Controls.Add(this.dtpBirthDate);
            this.cardInfo.Controls.Add(this.lblContact);
            this.cardInfo.Controls.Add(this.txtContact);
            this.cardInfo.Location = new System.Drawing.Point(24, 76);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.Padding = new System.Windows.Forms.Padding(16);
            this.cardInfo.Size = new System.Drawing.Size(652, 164);
            this.cardInfo.TabIndex = 2;
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.Location = new System.Drawing.Point(20, 12);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new System.Drawing.Size(116, 16);
            this.lblInfoTitle.TabIndex = 8;
            this.lblInfoTitle.Tag = "cardtitle";
            this.lblInfoTitle.Text = "Patient Information";
            // 
            // lblPatientNo
            // 
            this.lblPatientNo.AutoSize = true;
            this.lblPatientNo.Location = new System.Drawing.Point(20, 46);
            this.lblPatientNo.Name = "lblPatientNo";
            this.lblPatientNo.Size = new System.Drawing.Size(96, 16);
            this.lblPatientNo.TabIndex = 9;
            this.lblPatientNo.Tag = "muted";
            this.lblPatientNo.Text = "Patient number";
            // 
            // txtPatientNo
            // 
            this.txtPatientNo.Location = new System.Drawing.Point(20, 66);
            this.txtPatientNo.Name = "txtPatientNo";
            this.txtPatientNo.ReadOnly = true;
            this.txtPatientNo.Size = new System.Drawing.Size(196, 22);
            this.txtPatientNo.TabIndex = 10;
            this.txtPatientNo.TextChanged += new System.EventHandler(this.txtPatientNo_TextChanged);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(236, 46);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(77, 16);
            this.lblFirstName.TabIndex = 11;
            this.lblFirstName.Tag = "muted";
            this.lblFirstName.Text = "First name *";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(236, 66);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(190, 22);
            this.txtFirstName.TabIndex = 12;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(442, 46);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(77, 16);
            this.lblLastName.TabIndex = 13;
            this.lblLastName.Tag = "muted";
            this.lblLastName.Text = "Last name *";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(442, 66);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(190, 22);
            this.txtLastName.TabIndex = 14;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(20, 106);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(86, 16);
            this.lblBirthDate.TabIndex = 15;
            this.lblBirthDate.Tag = "muted";
            this.lblBirthDate.Text = "Date of birth *";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(20, 126);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(196, 22);
            this.dtpBirthDate.TabIndex = 16;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(236, 106);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(108, 16);
            this.lblContact.TabIndex = 17;
            this.lblContact.Tag = "muted";
            this.lblContact.Text = "Contact number *";
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(236, 126);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(196, 22);
            this.txtContact.TabIndex = 18;
            // 
            // cardEmergency
            // 
            this.cardEmergency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardEmergency.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardEmergency.Controls.Add(this.lblEmergencyTitle);
            this.cardEmergency.Controls.Add(this.lblEmergencyName);
            this.cardEmergency.Controls.Add(this.txtEmergencyName);
            this.cardEmergency.Controls.Add(this.lblEmergencyContact);
            this.cardEmergency.Controls.Add(this.txtEmergencyContact);
            this.cardEmergency.Location = new System.Drawing.Point(24, 252);
            this.cardEmergency.Name = "cardEmergency";
            this.cardEmergency.Padding = new System.Windows.Forms.Padding(16);
            this.cardEmergency.Size = new System.Drawing.Size(652, 104);
            this.cardEmergency.TabIndex = 3;
            // 
            // lblEmergencyTitle
            // 
            this.lblEmergencyTitle.AutoSize = true;
            this.lblEmergencyTitle.Location = new System.Drawing.Point(20, 12);
            this.lblEmergencyTitle.Name = "lblEmergencyTitle";
            this.lblEmergencyTitle.Size = new System.Drawing.Size(124, 16);
            this.lblEmergencyTitle.TabIndex = 19;
            this.lblEmergencyTitle.Tag = "cardtitle";
            this.lblEmergencyTitle.Text = "Emergency Contact";
            // 
            // lblEmergencyName
            // 
            this.lblEmergencyName.AutoSize = true;
            this.lblEmergencyName.Location = new System.Drawing.Point(20, 46);
            this.lblEmergencyName.Name = "lblEmergencyName";
            this.lblEmergencyName.Size = new System.Drawing.Size(97, 16);
            this.lblEmergencyName.TabIndex = 20;
            this.lblEmergencyName.Tag = "muted";
            this.lblEmergencyName.Text = "Contact name *";
            // 
            // txtEmergencyName
            // 
            this.txtEmergencyName.Location = new System.Drawing.Point(20, 66);
            this.txtEmergencyName.Name = "txtEmergencyName";
            this.txtEmergencyName.Size = new System.Drawing.Size(196, 22);
            this.txtEmergencyName.TabIndex = 21;
            // 
            // lblEmergencyContact
            // 
            this.lblEmergencyContact.AutoSize = true;
            this.lblEmergencyContact.Location = new System.Drawing.Point(236, 46);
            this.lblEmergencyContact.Name = "lblEmergencyContact";
            this.lblEmergencyContact.Size = new System.Drawing.Size(108, 16);
            this.lblEmergencyContact.TabIndex = 22;
            this.lblEmergencyContact.Tag = "muted";
            this.lblEmergencyContact.Text = "Contact number *";
            // 
            // txtEmergencyContact
            // 
            this.txtEmergencyContact.Location = new System.Drawing.Point(236, 66);
            this.txtEmergencyContact.Name = "txtEmergencyContact";
            this.txtEmergencyContact.Size = new System.Drawing.Size(196, 22);
            this.txtEmergencyContact.TabIndex = 23;
            // 
            // cardProfile
            // 
            this.cardProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardProfile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardProfile.Controls.Add(this.lblProfileTitle);
            this.cardProfile.Controls.Add(this.lblAllergies);
            this.cardProfile.Controls.Add(this.txtAllergies);
            this.cardProfile.Controls.Add(this.lblHistory);
            this.cardProfile.Controls.Add(this.txtHistory);
            this.cardProfile.Controls.Add(this.lblNotes);
            this.cardProfile.Controls.Add(this.txtNotes);
            this.cardProfile.Location = new System.Drawing.Point(24, 368);
            this.cardProfile.Name = "cardProfile";
            this.cardProfile.Padding = new System.Windows.Forms.Padding(16);
            this.cardProfile.Size = new System.Drawing.Size(652, 136);
            this.cardProfile.TabIndex = 4;
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Location = new System.Drawing.Point(20, 12);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.Size = new System.Drawing.Size(148, 16);
            this.lblProfileTitle.TabIndex = 24;
            this.lblProfileTitle.Tag = "cardtitle";
            this.lblProfileTitle.Text = "Patient Profile (optional)";
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Location = new System.Drawing.Point(20, 44);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.Size = new System.Drawing.Size(60, 16);
            this.lblAllergies.TabIndex = 25;
            this.lblAllergies.Tag = "muted";
            this.lblAllergies.Text = "Allergies";
            // 
            // txtAllergies
            // 
            this.txtAllergies.Location = new System.Drawing.Point(20, 64);
            this.txtAllergies.Multiline = true;
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAllergies.Size = new System.Drawing.Size(196, 56);
            this.txtAllergies.TabIndex = 26;
            this.txtAllergies.TextChanged += new System.EventHandler(this.txtAllergies_TextChanged);
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(236, 44);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(97, 16);
            this.lblHistory.TabIndex = 27;
            this.lblHistory.Tag = "muted";
            this.lblHistory.Text = "Medical history";
            // 
            // txtHistory
            // 
            this.txtHistory.Location = new System.Drawing.Point(236, 64);
            this.txtHistory.Multiline = true;
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Size = new System.Drawing.Size(196, 56);
            this.txtHistory.TabIndex = 28;
            this.txtHistory.TextChanged += new System.EventHandler(this.txtHistory_TextChanged);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(452, 44);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(43, 16);
            this.lblNotes.TabIndex = 29;
            this.lblNotes.Tag = "muted";
            this.lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(452, 64);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(180, 56);
            this.txtNotes.TabIndex = 30;
            this.txtNotes.TextChanged += new System.EventHandler(this.txtNotes_TextChanged);
            // 
            // cardConsent
            // 
            this.cardConsent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardConsent.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardConsent.Controls.Add(this.lblConsentTitle);
            this.cardConsent.Controls.Add(this.chkConsent);
            this.cardConsent.Controls.Add(this.lblConsentDate);
            this.cardConsent.Controls.Add(this.dtpConsentDate);
            this.cardConsent.Location = new System.Drawing.Point(24, 516);
            this.cardConsent.Name = "cardConsent";
            this.cardConsent.Padding = new System.Windows.Forms.Padding(16);
            this.cardConsent.Size = new System.Drawing.Size(652, 76);
            this.cardConsent.TabIndex = 5;
            // 
            // lblConsentTitle
            // 
            this.lblConsentTitle.AutoSize = true;
            this.lblConsentTitle.Location = new System.Drawing.Point(20, 10);
            this.lblConsentTitle.Name = "lblConsentTitle";
            this.lblConsentTitle.Size = new System.Drawing.Size(56, 16);
            this.lblConsentTitle.TabIndex = 31;
            this.lblConsentTitle.Tag = "cardtitle";
            this.lblConsentTitle.Text = "Consent";
            // 
            // chkConsent
            // 
            this.chkConsent.AutoSize = true;
            this.chkConsent.Location = new System.Drawing.Point(20, 40);
            this.chkConsent.Name = "chkConsent";
            this.chkConsent.Size = new System.Drawing.Size(272, 20);
            this.chkConsent.TabIndex = 32;
            this.chkConsent.Text = "The patient consents to a clinical record *";
            // 
            // lblConsentDate
            // 
            this.lblConsentDate.AutoSize = true;
            this.lblConsentDate.Location = new System.Drawing.Point(400, 42);
            this.lblConsentDate.Name = "lblConsentDate";
            this.lblConsentDate.Size = new System.Drawing.Size(86, 16);
            this.lblConsentDate.TabIndex = 33;
            this.lblConsentDate.Tag = "muted";
            this.lblConsentDate.Text = "Consent date";
            // 
            // dtpConsentDate
            // 
            this.dtpConsentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpConsentDate.Location = new System.Drawing.Point(490, 38);
            this.dtpConsentDate.Name = "dtpConsentDate";
            this.dtpConsentDate.Size = new System.Drawing.Size(140, 22);
            this.dtpConsentDate.TabIndex = 34;
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(426, 606);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSave.Location = new System.Drawing.Point(556, 606);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Patient";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmPatientRegistration
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(700, 662);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardInfo);
            this.Controls.Add(this.cardEmergency);
            this.Controls.Add(this.cardProfile);
            this.Controls.Add(this.cardConsent);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPatientRegistration";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Register Patient";
            this.cardInfo.ResumeLayout(false);
            this.cardInfo.PerformLayout();
            this.cardEmergency.ResumeLayout(false);
            this.cardEmergency.PerformLayout();
            this.cardProfile.ResumeLayout(false);
            this.cardProfile.PerformLayout();
            this.cardConsent.ResumeLayout(false);
            this.cardConsent.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private ClinicSystem.UI.Controls.RoundedPanel cardInfo;
        private ClinicSystem.UI.Controls.RoundedPanel cardEmergency;
        private ClinicSystem.UI.Controls.RoundedPanel cardProfile;
        private ClinicSystem.UI.Controls.RoundedPanel cardConsent;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnSave;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblPatientNo;
        private System.Windows.Forms.TextBox txtPatientNo;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblEmergencyTitle;
        private System.Windows.Forms.Label lblEmergencyName;
        private System.Windows.Forms.TextBox txtEmergencyName;
        private System.Windows.Forms.Label lblEmergencyContact;
        private System.Windows.Forms.TextBox txtEmergencyContact;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.TextBox txtHistory;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblConsentTitle;
        private System.Windows.Forms.CheckBox chkConsent;
        private System.Windows.Forms.Label lblConsentDate;
        private System.Windows.Forms.DateTimePicker dtpConsentDate;
    }
}
