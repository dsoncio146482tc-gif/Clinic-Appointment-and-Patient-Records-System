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
            this.cardEmergency = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardConsent = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSave = new ClinicSystem.UI.Controls.ModernButton();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.lblPatientNo = new System.Windows.Forms.Label();
            this.txtPatientNo = new System.Windows.Forms.TextBox();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblEmergencyTitle = new System.Windows.Forms.Label();
            this.lblEmergencyName = new System.Windows.Forms.Label();
            this.txtEmergencyName = new System.Windows.Forms.TextBox();
            this.lblRelationship = new System.Windows.Forms.Label();
            this.txtRelationship = new System.Windows.Forms.TextBox();
            this.lblEmergencyContact = new System.Windows.Forms.Label();
            this.txtEmergencyContact = new System.Windows.Forms.TextBox();
            this.lblConsentTitle = new System.Windows.Forms.Label();
            this.chkConsent = new System.Windows.Forms.CheckBox();
            this.lblConsentDate = new System.Windows.Forms.Label();
            this.dtpConsentDate = new System.Windows.Forms.DateTimePicker();
            this.cardInfo.SuspendLayout();
            this.cardEmergency.SuspendLayout();
            this.cardConsent.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Register Patient";
            this.lblTitle.Tag = "title";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Fill in the details below. Fields marked * are required.";
            this.lblSubtitle.Tag = "muted";
            // 
            // cardInfo
            // 
            this.cardInfo.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardInfo.Location = new System.Drawing.Point(24, 80);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.Size = new System.Drawing.Size(652, 180);
            this.cardInfo.TabIndex = 2;
            this.cardInfo.Controls.Add(this.lblInfoTitle);
            this.cardInfo.Controls.Add(this.lblPatientNo);
            this.cardInfo.Controls.Add(this.txtPatientNo);
            this.cardInfo.Controls.Add(this.lblBirthDate);
            this.cardInfo.Controls.Add(this.dtpBirthDate);
            this.cardInfo.Controls.Add(this.lblContact);
            this.cardInfo.Controls.Add(this.txtContact);
            this.cardInfo.Controls.Add(this.lblFirstName);
            this.cardInfo.Controls.Add(this.txtFirstName);
            this.cardInfo.Controls.Add(this.lblMiddleName);
            this.cardInfo.Controls.Add(this.txtMiddleName);
            this.cardInfo.Controls.Add(this.lblLastName);
            this.cardInfo.Controls.Add(this.txtLastName);
            // 
            // cardEmergency
            // 
            this.cardEmergency.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardEmergency.Location = new System.Drawing.Point(24, 276);
            this.cardEmergency.Name = "cardEmergency";
            this.cardEmergency.Size = new System.Drawing.Size(652, 124);
            this.cardEmergency.TabIndex = 3;
            this.cardEmergency.Controls.Add(this.lblEmergencyTitle);
            this.cardEmergency.Controls.Add(this.lblEmergencyName);
            this.cardEmergency.Controls.Add(this.txtEmergencyName);
            this.cardEmergency.Controls.Add(this.lblRelationship);
            this.cardEmergency.Controls.Add(this.txtRelationship);
            this.cardEmergency.Controls.Add(this.lblEmergencyContact);
            this.cardEmergency.Controls.Add(this.txtEmergencyContact);
            // 
            // cardConsent
            // 
            this.cardConsent.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardConsent.Location = new System.Drawing.Point(24, 416);
            this.cardConsent.Name = "cardConsent";
            this.cardConsent.Size = new System.Drawing.Size(652, 116);
            this.cardConsent.TabIndex = 4;
            this.cardConsent.Controls.Add(this.lblConsentTitle);
            this.cardConsent.Controls.Add(this.chkConsent);
            this.cardConsent.Controls.Add(this.lblConsentDate);
            this.cardConsent.Controls.Add(this.dtpConsentDate);
            // 
            // btnCancel
            // 
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(426, 548);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(556, 548);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save Patient";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.Location = new System.Drawing.Point(20, 14);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.TabIndex = 7;
            this.lblInfoTitle.Text = "Patient Information";
            this.lblInfoTitle.Tag = "cardtitle";
            // 
            // lblPatientNo
            // 
            this.lblPatientNo.AutoSize = true;
            this.lblPatientNo.Location = new System.Drawing.Point(20, 50);
            this.lblPatientNo.Name = "lblPatientNo";
            this.lblPatientNo.TabIndex = 8;
            this.lblPatientNo.Text = "Patient number";
            this.lblPatientNo.Tag = "muted";
            // 
            // txtPatientNo
            // 
            this.txtPatientNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPatientNo.ReadOnly = true;
            this.txtPatientNo.Location = new System.Drawing.Point(20, 70);
            this.txtPatientNo.Name = "txtPatientNo";
            this.txtPatientNo.Size = new System.Drawing.Size(196, 26);
            this.txtPatientNo.TabIndex = 9;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(236, 50);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.TabIndex = 10;
            this.lblBirthDate.Text = "Birth date *";
            this.lblBirthDate.Tag = "muted";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpBirthDate.Location = new System.Drawing.Point(236, 70);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(196, 25);
            this.dtpBirthDate.TabIndex = 11;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(452, 50);
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 12;
            this.lblContact.Text = "Contact number *";
            this.lblContact.Tag = "muted";
            // 
            // txtContact
            // 
            this.txtContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtContact.Location = new System.Drawing.Point(452, 70);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(180, 26);
            this.txtContact.TabIndex = 13;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(20, 112);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 14;
            this.lblFirstName.Text = "First name *";
            this.lblFirstName.Tag = "muted";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtFirstName.Location = new System.Drawing.Point(20, 132);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(196, 26);
            this.txtFirstName.TabIndex = 15;
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Location = new System.Drawing.Point(236, 112);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.TabIndex = 16;
            this.lblMiddleName.Text = "Middle name";
            this.lblMiddleName.Tag = "muted";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtMiddleName.Location = new System.Drawing.Point(236, 132);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(196, 26);
            this.txtMiddleName.TabIndex = 17;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(452, 112);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 18;
            this.lblLastName.Text = "Last name *";
            this.lblLastName.Tag = "muted";
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLastName.Location = new System.Drawing.Point(452, 132);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(180, 26);
            this.txtLastName.TabIndex = 19;
            // 
            // lblEmergencyTitle
            // 
            this.lblEmergencyTitle.AutoSize = true;
            this.lblEmergencyTitle.Location = new System.Drawing.Point(20, 14);
            this.lblEmergencyTitle.Name = "lblEmergencyTitle";
            this.lblEmergencyTitle.TabIndex = 20;
            this.lblEmergencyTitle.Text = "Emergency Contact";
            this.lblEmergencyTitle.Tag = "cardtitle";
            // 
            // lblEmergencyName
            // 
            this.lblEmergencyName.AutoSize = true;
            this.lblEmergencyName.Location = new System.Drawing.Point(20, 50);
            this.lblEmergencyName.Name = "lblEmergencyName";
            this.lblEmergencyName.TabIndex = 21;
            this.lblEmergencyName.Text = "Contact name *";
            this.lblEmergencyName.Tag = "muted";
            // 
            // txtEmergencyName
            // 
            this.txtEmergencyName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtEmergencyName.Location = new System.Drawing.Point(20, 70);
            this.txtEmergencyName.Name = "txtEmergencyName";
            this.txtEmergencyName.Size = new System.Drawing.Size(196, 26);
            this.txtEmergencyName.TabIndex = 22;
            // 
            // lblRelationship
            // 
            this.lblRelationship.AutoSize = true;
            this.lblRelationship.Location = new System.Drawing.Point(236, 50);
            this.lblRelationship.Name = "lblRelationship";
            this.lblRelationship.TabIndex = 23;
            this.lblRelationship.Text = "Relationship";
            this.lblRelationship.Tag = "muted";
            // 
            // txtRelationship
            // 
            this.txtRelationship.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtRelationship.Location = new System.Drawing.Point(236, 70);
            this.txtRelationship.Name = "txtRelationship";
            this.txtRelationship.Size = new System.Drawing.Size(196, 26);
            this.txtRelationship.TabIndex = 24;
            // 
            // lblEmergencyContact
            // 
            this.lblEmergencyContact.AutoSize = true;
            this.lblEmergencyContact.Location = new System.Drawing.Point(452, 50);
            this.lblEmergencyContact.Name = "lblEmergencyContact";
            this.lblEmergencyContact.TabIndex = 25;
            this.lblEmergencyContact.Text = "Contact number *";
            this.lblEmergencyContact.Tag = "muted";
            // 
            // txtEmergencyContact
            // 
            this.txtEmergencyContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtEmergencyContact.Location = new System.Drawing.Point(452, 70);
            this.txtEmergencyContact.Name = "txtEmergencyContact";
            this.txtEmergencyContact.Size = new System.Drawing.Size(180, 26);
            this.txtEmergencyContact.TabIndex = 26;
            // 
            // lblConsentTitle
            // 
            this.lblConsentTitle.AutoSize = true;
            this.lblConsentTitle.Location = new System.Drawing.Point(20, 14);
            this.lblConsentTitle.Name = "lblConsentTitle";
            this.lblConsentTitle.TabIndex = 27;
            this.lblConsentTitle.Text = "Consent";
            this.lblConsentTitle.Tag = "cardtitle";
            // 
            // chkConsent
            // 
            this.chkConsent.AutoSize = true;
            this.chkConsent.Location = new System.Drawing.Point(20, 48);
            this.chkConsent.Name = "chkConsent";
            this.chkConsent.TabIndex = 28;
            this.chkConsent.Text = "The patient agrees to keep a clinical record at this clinic *";
            // 
            // lblConsentDate
            // 
            this.lblConsentDate.AutoSize = true;
            this.lblConsentDate.Location = new System.Drawing.Point(20, 82);
            this.lblConsentDate.Name = "lblConsentDate";
            this.lblConsentDate.TabIndex = 29;
            this.lblConsentDate.Text = "Consent date";
            this.lblConsentDate.Tag = "muted";
            // 
            // dtpConsentDate
            // 
            this.dtpConsentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpConsentDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpConsentDate.Location = new System.Drawing.Point(120, 78);
            this.dtpConsentDate.Name = "dtpConsentDate";
            this.dtpConsentDate.Size = new System.Drawing.Size(160, 25);
            this.dtpConsentDate.TabIndex = 30;
            // 
            // frmPatientRegistration
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(700, 604);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmPatientRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Register Patient";
            this.AcceptButton = this.btnSave;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardInfo);
            this.Controls.Add(this.cardEmergency);
            this.Controls.Add(this.cardConsent);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.cardInfo.ResumeLayout(false);
            this.cardInfo.PerformLayout();
            this.cardEmergency.ResumeLayout(false);
            this.cardEmergency.PerformLayout();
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
        private ClinicSystem.UI.Controls.RoundedPanel cardConsent;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnSave;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblPatientNo;
        private System.Windows.Forms.TextBox txtPatientNo;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblEmergencyTitle;
        private System.Windows.Forms.Label lblEmergencyName;
        private System.Windows.Forms.TextBox txtEmergencyName;
        private System.Windows.Forms.Label lblRelationship;
        private System.Windows.Forms.TextBox txtRelationship;
        private System.Windows.Forms.Label lblEmergencyContact;
        private System.Windows.Forms.TextBox txtEmergencyContact;
        private System.Windows.Forms.Label lblConsentTitle;
        private System.Windows.Forms.CheckBox chkConsent;
        private System.Windows.Forms.Label lblConsentDate;
        private System.Windows.Forms.DateTimePicker dtpConsentDate;
    }
}
