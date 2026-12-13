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
            this.cardTypes = new ClinicSystem.UI.Controls.RoundedPanel();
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
            this.lblTypesTitle = new System.Windows.Forms.Label();
            this.colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeMinutes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTypes = new System.Windows.Forms.DataGridView();
            this.btnAddType = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveType = new ClinicSystem.UI.Controls.ModernButton();
            this.lblStatuses = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).BeginInit();
            this.cardClinic.SuspendLayout();
            this.cardReceipt.SuspendLayout();
            this.cardTypes.SuspendLayout();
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
            // cardTypes
            // 
            this.cardTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cardTypes.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardTypes.Location = new System.Drawing.Point(0, 466);
            this.cardTypes.Name = "cardTypes";
            this.cardTypes.Size = new System.Drawing.Size(760, 260);
            this.cardTypes.TabIndex = 2;
            this.cardTypes.Controls.Add(this.lblTypesTitle);
            this.cardTypes.Controls.Add(this.dgvTypes);
            this.cardTypes.Controls.Add(this.btnAddType);
            this.cardTypes.Controls.Add(this.btnRemoveType);
            this.cardTypes.Controls.Add(this.lblStatuses);
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveSettings.Location = new System.Drawing.Point(0, 742);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(150, 40);
            this.btnSaveSettings.TabIndex = 3;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // lblClinicTitle
            // 
            this.lblClinicTitle.AutoSize = true;
            this.lblClinicTitle.Location = new System.Drawing.Point(16, 14);
            this.lblClinicTitle.Name = "lblClinicTitle";
            this.lblClinicTitle.TabIndex = 4;
            this.lblClinicTitle.Text = "Clinic Information";
            this.lblClinicTitle.Tag = "cardtitle";
            // 
            // lblClinicName
            // 
            this.lblClinicName.AutoSize = true;
            this.lblClinicName.Location = new System.Drawing.Point(16, 52);
            this.lblClinicName.Name = "lblClinicName";
            this.lblClinicName.TabIndex = 5;
            this.lblClinicName.Text = "Clinic name";
            this.lblClinicName.Tag = "muted";
            // 
            // txtClinicName
            // 
            this.txtClinicName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicName.Location = new System.Drawing.Point(16, 72);
            this.txtClinicName.Name = "txtClinicName";
            this.txtClinicName.Size = new System.Drawing.Size(340, 26);
            this.txtClinicName.TabIndex = 6;
            // 
            // lblClinicContact
            // 
            this.lblClinicContact.AutoSize = true;
            this.lblClinicContact.Location = new System.Drawing.Point(380, 52);
            this.lblClinicContact.Name = "lblClinicContact";
            this.lblClinicContact.TabIndex = 7;
            this.lblClinicContact.Text = "Contact number";
            this.lblClinicContact.Tag = "muted";
            // 
            // txtClinicContact
            // 
            this.txtClinicContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicContact.Location = new System.Drawing.Point(380, 72);
            this.txtClinicContact.Name = "txtClinicContact";
            this.txtClinicContact.Size = new System.Drawing.Size(364, 26);
            this.txtClinicContact.TabIndex = 8;
            // 
            // lblClinicAddress
            // 
            this.lblClinicAddress.AutoSize = true;
            this.lblClinicAddress.Location = new System.Drawing.Point(16, 112);
            this.lblClinicAddress.Name = "lblClinicAddress";
            this.lblClinicAddress.TabIndex = 9;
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
            this.txtClinicAddress.TabIndex = 10;
            // 
            // lblClinicEmail
            // 
            this.lblClinicEmail.AutoSize = true;
            this.lblClinicEmail.Location = new System.Drawing.Point(16, 196);
            this.lblClinicEmail.Name = "lblClinicEmail";
            this.lblClinicEmail.TabIndex = 11;
            this.lblClinicEmail.Text = "Email";
            this.lblClinicEmail.Tag = "muted";
            // 
            // txtClinicEmail
            // 
            this.txtClinicEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtClinicEmail.Location = new System.Drawing.Point(16, 216);
            this.txtClinicEmail.Name = "txtClinicEmail";
            this.txtClinicEmail.Size = new System.Drawing.Size(340, 26);
            this.txtClinicEmail.TabIndex = 12;
            // 
            // lblReceiptTitle
            // 
            this.lblReceiptTitle.AutoSize = true;
            this.lblReceiptTitle.Location = new System.Drawing.Point(16, 14);
            this.lblReceiptTitle.Name = "lblReceiptTitle";
            this.lblReceiptTitle.TabIndex = 13;
            this.lblReceiptTitle.Text = "Receipt Settings";
            this.lblReceiptTitle.Tag = "cardtitle";
            // 
            // lblReceiptHeader
            // 
            this.lblReceiptHeader.AutoSize = true;
            this.lblReceiptHeader.Location = new System.Drawing.Point(16, 52);
            this.lblReceiptHeader.Name = "lblReceiptHeader";
            this.lblReceiptHeader.TabIndex = 14;
            this.lblReceiptHeader.Text = "Receipt header";
            this.lblReceiptHeader.Tag = "muted";
            // 
            // txtReceiptHeader
            // 
            this.txtReceiptHeader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtReceiptHeader.Location = new System.Drawing.Point(16, 72);
            this.txtReceiptHeader.Name = "txtReceiptHeader";
            this.txtReceiptHeader.Size = new System.Drawing.Size(728, 26);
            this.txtReceiptHeader.TabIndex = 15;
            // 
            // lblReceiptFooter
            // 
            this.lblReceiptFooter.AutoSize = true;
            this.lblReceiptFooter.Location = new System.Drawing.Point(16, 112);
            this.lblReceiptFooter.Name = "lblReceiptFooter";
            this.lblReceiptFooter.TabIndex = 16;
            this.lblReceiptFooter.Text = "Receipt footer message";
            this.lblReceiptFooter.Tag = "muted";
            // 
            // txtReceiptFooter
            // 
            this.txtReceiptFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtReceiptFooter.Location = new System.Drawing.Point(16, 132);
            this.txtReceiptFooter.Name = "txtReceiptFooter";
            this.txtReceiptFooter.Size = new System.Drawing.Size(728, 26);
            this.txtReceiptFooter.TabIndex = 17;
            // 
            // lblTypesTitle
            // 
            this.lblTypesTitle.AutoSize = true;
            this.lblTypesTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTypesTitle.Name = "lblTypesTitle";
            this.lblTypesTitle.TabIndex = 18;
            this.lblTypesTitle.Text = "Appointment Types and Default Fees";
            this.lblTypesTitle.Tag = "cardtitle";
            // 
            // dgvTypes
            // 
            this.dgvTypes.AllowUserToAddRows = false;
            this.dgvTypes.AllowUserToDeleteRows = false;
            this.dgvTypes.AllowUserToResizeRows = false;
            this.dgvTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTypes.MultiSelect = false;
            this.dgvTypes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvTypes.ReadOnly = true;
            this.dgvTypes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTypeName,
            this.colTypeMinutes,
            this.colTypeFee});
            this.dgvTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvTypes.Location = new System.Drawing.Point(16, 48);
            this.dgvTypes.Name = "dgvTypes";
            this.dgvTypes.Size = new System.Drawing.Size(728, 130);
            this.dgvTypes.TabIndex = 19;
            // 
            // btnAddType
            // 
            this.btnAddType.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddType.Location = new System.Drawing.Point(16, 190);
            this.btnAddType.Name = "btnAddType";
            this.btnAddType.Size = new System.Drawing.Size(120, 32);
            this.btnAddType.TabIndex = 20;
            this.btnAddType.Text = "Add Type";
            this.btnAddType.Click += new System.EventHandler(this.btnAddType_Click);
            // 
            // btnRemoveType
            // 
            this.btnRemoveType.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveType.Location = new System.Drawing.Point(144, 190);
            this.btnRemoveType.Name = "btnRemoveType";
            this.btnRemoveType.Size = new System.Drawing.Size(120, 32);
            this.btnRemoveType.TabIndex = 21;
            this.btnRemoveType.Text = "Remove";
            this.btnRemoveType.Click += new System.EventHandler(this.btnRemoveType_Click);
            // 
            // lblStatuses
            // 
            this.lblStatuses.AutoSize = true;
            this.lblStatuses.Location = new System.Drawing.Point(16, 232);
            this.lblStatuses.Name = "lblStatuses";
            this.lblStatuses.TabIndex = 22;
            this.lblStatuses.Text = "Appointment statuses: Requested, Confirmed, Checked In, In Progress, Completed, Cancelled, No Show";
            this.lblStatuses.Tag = "muted";
            // 
            // colTypeName
            // 
            this.colTypeName.FillWeight = 50F;
            this.colTypeName.HeaderText = "Type name";
            this.colTypeName.Name = "colTypeName";
            this.colTypeName.ReadOnly = true;
            // 
            // colTypeMinutes
            // 
            this.colTypeMinutes.FillWeight = 25F;
            this.colTypeMinutes.HeaderText = "Duration (minutes)";
            this.colTypeMinutes.Name = "colTypeMinutes";
            this.colTypeMinutes.ReadOnly = true;
            // 
            // colTypeFee
            // 
            this.colTypeFee.FillWeight = 25F;
            this.colTypeFee.HeaderText = "Default fee";
            this.colTypeFee.Name = "colTypeFee";
            this.colTypeFee.ReadOnly = true;
            // 
            // ucSettings
            // 
            this.Name = "ucSettings";
            this.Size = new System.Drawing.Size(960, 600);
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(0, 800);
            this.Controls.Add(this.cardClinic);
            this.Controls.Add(this.cardReceipt);
            this.Controls.Add(this.cardTypes);
            this.Controls.Add(this.btnSaveSettings);
            this.cardClinic.ResumeLayout(false);
            this.cardClinic.PerformLayout();
            this.cardReceipt.ResumeLayout(false);
            this.cardReceipt.PerformLayout();
            this.cardTypes.ResumeLayout(false);
            this.cardTypes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardClinic;
        private ClinicSystem.UI.Controls.RoundedPanel cardReceipt;
        private ClinicSystem.UI.Controls.RoundedPanel cardTypes;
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
        private System.Windows.Forms.Label lblTypesTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeMinutes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeFee;
        private System.Windows.Forms.DataGridView dgvTypes;
        private ClinicSystem.UI.Controls.ModernButton btnAddType;
        private ClinicSystem.UI.Controls.ModernButton btnRemoveType;
        private System.Windows.Forms.Label lblStatuses;
    }
}
