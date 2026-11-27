namespace ClinicSystem.UI.Pages
{
    partial class ucSettings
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
            this.cardClinic = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardReceipt = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnSaveSettings = new ClinicSystem.UI.Controls.ModernButton();
            this.lblClinicTitle = new System.Windows.Forms.Label();
            this.lblClinicName = new System.Windows.Forms.Label();
            this.txtClinicName = new System.Windows.Forms.TextBox();
            this.lblClinicContact = new System.Windows.Forms.Label();
            this.txtClinicContact = new System.Windows.Forms.TextBox();
            this.lblClinicAddress = new System.Windows.Forms.Label();
            this.txtClinicAddress = new System.Windows.Forms.TextBox();
            this.lblClinicEmail = new System.Windows.Forms.Label();
            this.txtClinicEmail = new System.Windows.Forms.TextBox();
            this.lblReceiptTitle = new System.Windows.Forms.Label();
            this.lblReceiptHeader = new System.Windows.Forms.Label();
            this.txtReceiptHeader = new System.Windows.Forms.TextBox();
            this.lblReceiptFooter = new System.Windows.Forms.Label();
            this.txtReceiptFooter = new System.Windows.Forms.TextBox();
            this.cardClinic.SuspendLayout();
            this.cardReceipt.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardClinic
            // 
            this.cardClinic.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cardClinic.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardClinic.Location = new System.Drawing.Point(0, 0);
            this.cardClinic.Name = "cardClinic";
            this.cardClinic.Size = new System.Drawing.Size(760, 262);
            this.cardClinic.TabIndex = 0;
            this.cardClinic.Controls.Add(this.lblClinicTitle);
            this.cardClinic.Controls.Add(this.lblClinicName);
            this.cardClinic.Controls.Add(this.txtClinicName);
            this.cardClinic.Controls.Add(this.lblClinicContact);
            this.cardClinic.Controls.Add(this.txtClinicContact);
            this.cardClinic.Controls.Add(this.lblClinicAddress);
            this.cardClinic.Controls.Add(this.txtClinicAddress);
            this.cardClinic.Controls.Add(this.lblClinicEmail);
            this.cardClinic.Controls.Add(this.txtClinicEmail);
            // 
            // cardReceipt
            // 
            this.cardReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cardReceipt.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardReceipt.Location = new System.Drawing.Point(0, 278);
            this.cardReceipt.Name = "cardReceipt";
            this.cardReceipt.Size = new System.Drawing.Size(760, 172);
            this.cardReceipt.TabIndex = 1;
            this.cardReceipt.Controls.Add(this.lblReceiptTitle);
            this.cardReceipt.Controls.Add(this.lblReceiptHeader);
            this.cardReceipt.Controls.Add(this.txtReceiptHeader);
            this.cardReceipt.Controls.Add(this.lblReceiptFooter);
            this.cardReceipt.Controls.Add(this.txtReceiptFooter);
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveSettings.Location = new System.Drawing.Point(0, 466);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(150, 40);
            this.btnSaveSettings.TabIndex = 2;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // lblClinicTitle
            // 
            this.lblClinicTitle.AutoSize = true;
            this.lblClinicTitle.Location = new System.Drawing.Point(16, 14);
            this.lblClinicTitle.Name = "lblClinicTitle";
            this.lblClinicTitle.TabIndex = 3;
            this.lblClinicTitle.Text = "Clinic Information";
            this.lblClinicTitle.Tag = "cardtitle";
            // 
            // lblClinicName
            // 
            this.lblClinicName.AutoSize = true;
            this.lblClinicName.Location = new System.Drawing.Point(16, 52);
            this.lblClinicName.Name = "lblClinicName";
            this.lblClinicName.TabIndex = 4;
            this.lblClinicName.Text = "Clinic name";
            this.lblClinicName.Tag = "muted";
            // 
            // txtClinicName
            // 
            this.txtClinicName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicName.Location = new System.Drawing.Point(16, 72);
            this.txtClinicName.Name = "txtClinicName";
            this.txtClinicName.Size = new System.Drawing.Size(340, 26);
            this.txtClinicName.TabIndex = 5;
            // 
            // lblClinicContact
            // 
            this.lblClinicContact.AutoSize = true;
            this.lblClinicContact.Location = new System.Drawing.Point(380, 52);
            this.lblClinicContact.Name = "lblClinicContact";
            this.lblClinicContact.TabIndex = 6;
            this.lblClinicContact.Text = "Contact number";
            this.lblClinicContact.Tag = "muted";
            // 
            // txtClinicContact
            // 
            this.txtClinicContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicContact.Location = new System.Drawing.Point(380, 72);
            this.txtClinicContact.Name = "txtClinicContact";
            this.txtClinicContact.Size = new System.Drawing.Size(364, 26);
            this.txtClinicContact.TabIndex = 7;
            // 
            // lblClinicAddress
            // 
            this.lblClinicAddress.AutoSize = true;
            this.lblClinicAddress.Location = new System.Drawing.Point(16, 112);
            this.lblClinicAddress.Name = "lblClinicAddress";
            this.lblClinicAddress.TabIndex = 8;
            this.lblClinicAddress.Text = "Address";
            this.lblClinicAddress.Tag = "muted";
            // 
            // txtClinicAddress
            // 
            this.txtClinicAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicAddress.Multiline = true;
            this.txtClinicAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtClinicAddress.Location = new System.Drawing.Point(16, 132);
            this.txtClinicAddress.Name = "txtClinicAddress";
            this.txtClinicAddress.Size = new System.Drawing.Size(728, 52);
            this.txtClinicAddress.TabIndex = 9;
            // 
            // lblClinicEmail
            // 
            this.lblClinicEmail.AutoSize = true;
            this.lblClinicEmail.Location = new System.Drawing.Point(16, 196);
            this.lblClinicEmail.Name = "lblClinicEmail";
            this.lblClinicEmail.TabIndex = 10;
            this.lblClinicEmail.Text = "Email";
            this.lblClinicEmail.Tag = "muted";
            // 
            // txtClinicEmail
            // 
            this.txtClinicEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicEmail.Location = new System.Drawing.Point(16, 216);
            this.txtClinicEmail.Name = "txtClinicEmail";
            this.txtClinicEmail.Size = new System.Drawing.Size(340, 26);
            this.txtClinicEmail.TabIndex = 11;
            // 
            // lblReceiptTitle
            // 
            this.lblReceiptTitle.AutoSize = true;
            this.lblReceiptTitle.Location = new System.Drawing.Point(16, 14);
            this.lblReceiptTitle.Name = "lblReceiptTitle";
            this.lblReceiptTitle.TabIndex = 12;
            this.lblReceiptTitle.Text = "Receipt Settings";
            this.lblReceiptTitle.Tag = "cardtitle";
            // 
            // lblReceiptHeader
            // 
            this.lblReceiptHeader.AutoSize = true;
            this.lblReceiptHeader.Location = new System.Drawing.Point(16, 52);
            this.lblReceiptHeader.Name = "lblReceiptHeader";
            this.lblReceiptHeader.TabIndex = 13;
            this.lblReceiptHeader.Text = "Receipt header";
            this.lblReceiptHeader.Tag = "muted";
            // 
            // txtReceiptHeader
            // 
            this.txtReceiptHeader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtReceiptHeader.Location = new System.Drawing.Point(16, 72);
            this.txtReceiptHeader.Name = "txtReceiptHeader";
            this.txtReceiptHeader.Size = new System.Drawing.Size(728, 26);
            this.txtReceiptHeader.TabIndex = 14;
            // 
            // lblReceiptFooter
            // 
            this.lblReceiptFooter.AutoSize = true;
            this.lblReceiptFooter.Location = new System.Drawing.Point(16, 112);
            this.lblReceiptFooter.Name = "lblReceiptFooter";
            this.lblReceiptFooter.TabIndex = 15;
            this.lblReceiptFooter.Text = "Receipt footer message";
            this.lblReceiptFooter.Tag = "muted";
            // 
            // txtReceiptFooter
            // 
            this.txtReceiptFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtReceiptFooter.Location = new System.Drawing.Point(16, 132);
            this.txtReceiptFooter.Name = "txtReceiptFooter";
            this.txtReceiptFooter.Size = new System.Drawing.Size(728, 26);
            this.txtReceiptFooter.TabIndex = 16;
            // 
            // ucSettings
            // 
            this.Name = "ucSettings";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardClinic);
            this.Controls.Add(this.cardReceipt);
            this.Controls.Add(this.btnSaveSettings);
            this.cardClinic.ResumeLayout(false);
            this.cardClinic.PerformLayout();
            this.cardReceipt.ResumeLayout(false);
            this.cardReceipt.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardClinic;
        private ClinicSystem.UI.Controls.RoundedPanel cardReceipt;
        private ClinicSystem.UI.Controls.ModernButton btnSaveSettings;
        private System.Windows.Forms.Label lblClinicTitle;
        private System.Windows.Forms.Label lblClinicName;
        private System.Windows.Forms.TextBox txtClinicName;
        private System.Windows.Forms.Label lblClinicContact;
        private System.Windows.Forms.TextBox txtClinicContact;
        private System.Windows.Forms.Label lblClinicAddress;
        private System.Windows.Forms.TextBox txtClinicAddress;
        private System.Windows.Forms.Label lblClinicEmail;
        private System.Windows.Forms.TextBox txtClinicEmail;
        private System.Windows.Forms.Label lblReceiptTitle;
        private System.Windows.Forms.Label lblReceiptHeader;
        private System.Windows.Forms.TextBox txtReceiptHeader;
        private System.Windows.Forms.Label lblReceiptFooter;
        private System.Windows.Forms.TextBox txtReceiptFooter;
    }
}
