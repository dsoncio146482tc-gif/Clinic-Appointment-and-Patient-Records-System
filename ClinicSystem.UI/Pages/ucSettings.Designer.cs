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
            this.lblClinicTitle = new System.Windows.Forms.Label();
            this.lblClinicName = new System.Windows.Forms.Label();
            this.txtClinicName = new System.Windows.Forms.TextBox();
            this.lblClinicContact = new System.Windows.Forms.Label();
            this.txtClinicContact = new System.Windows.Forms.TextBox();
            this.lblClinicAddress = new System.Windows.Forms.Label();
            this.txtClinicAddress = new System.Windows.Forms.TextBox();
            this.lblClinicEmail = new System.Windows.Forms.Label();
            this.txtClinicEmail = new System.Windows.Forms.TextBox();
            this.cardReceipt = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblReceiptTitle = new System.Windows.Forms.Label();
            this.lblReceiptHeader = new System.Windows.Forms.Label();
            this.txtReceiptHeader = new System.Windows.Forms.TextBox();
            this.lblReceiptFooter = new System.Windows.Forms.Label();
            this.txtReceiptFooter = new System.Windows.Forms.TextBox();
            this.cardTypes = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblTypesTitle = new System.Windows.Forms.Label();
            this.dgvTypes = new System.Windows.Forms.DataGridView();
            this.colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeMinutes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddType = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRemoveType = new ClinicSystem.UI.Controls.ModernButton();
            this.lblStatuses = new System.Windows.Forms.Label();
            this.btnSaveSettings = new ClinicSystem.UI.Controls.ModernButton();
            this.cardClinic.SuspendLayout();
            this.cardReceipt.SuspendLayout();
            this.cardTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).BeginInit();
            this.SuspendLayout();
            // 
            // cardClinic
            // 
            this.cardClinic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardClinic.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardClinic.Controls.Add(this.lblClinicTitle);
            this.cardClinic.Controls.Add(this.lblClinicName);
            this.cardClinic.Controls.Add(this.txtClinicName);
            this.cardClinic.Controls.Add(this.lblClinicContact);
            this.cardClinic.Controls.Add(this.txtClinicContact);
            this.cardClinic.Controls.Add(this.lblClinicAddress);
            this.cardClinic.Controls.Add(this.txtClinicAddress);
            this.cardClinic.Controls.Add(this.lblClinicEmail);
            this.cardClinic.Controls.Add(this.txtClinicEmail);
            this.cardClinic.Location = new System.Drawing.Point(0, 0);
            this.cardClinic.Name = "cardClinic";
            this.cardClinic.Padding = new System.Windows.Forms.Padding(16);
            this.cardClinic.Size = new System.Drawing.Size(760, 262);
            this.cardClinic.TabIndex = 0;
            // 
            // lblClinicTitle
            // 
            this.lblClinicTitle.AutoSize = true;
            this.lblClinicTitle.Location = new System.Drawing.Point(16, 14);
            this.lblClinicTitle.Name = "lblClinicTitle";
            this.lblClinicTitle.Size = new System.Drawing.Size(146, 23);
            this.lblClinicTitle.TabIndex = 4;
            this.lblClinicTitle.Tag = "cardtitle";
            this.lblClinicTitle.Text = "Clinic Information";
            // 
            // lblClinicName
            // 
            this.lblClinicName.AutoSize = true;
            this.lblClinicName.Location = new System.Drawing.Point(16, 52);
            this.lblClinicName.Name = "lblClinicName";
            this.lblClinicName.Size = new System.Drawing.Size(99, 23);
            this.lblClinicName.TabIndex = 5;
            this.lblClinicName.Tag = "muted";
            this.lblClinicName.Text = "Clinic name";
            // 
            // txtClinicName
            // 
            this.txtClinicName.Location = new System.Drawing.Point(16, 72);
            this.txtClinicName.Name = "txtClinicName";
            this.txtClinicName.Size = new System.Drawing.Size(340, 30);
            this.txtClinicName.TabIndex = 6;
            // 
            // lblClinicContact
            // 
            this.lblClinicContact.AutoSize = true;
            this.lblClinicContact.Location = new System.Drawing.Point(380, 52);
            this.lblClinicContact.Name = "lblClinicContact";
            this.lblClinicContact.Size = new System.Drawing.Size(135, 23);
            this.lblClinicContact.TabIndex = 7;
            this.lblClinicContact.Tag = "muted";
            this.lblClinicContact.Text = "Contact number";
            // 
            // txtClinicContact
            // 
            this.txtClinicContact.Location = new System.Drawing.Point(380, 72);
            this.txtClinicContact.Name = "txtClinicContact";
            this.txtClinicContact.Size = new System.Drawing.Size(364, 30);
            this.txtClinicContact.TabIndex = 8;
            // 
            // lblClinicAddress
            // 
            this.lblClinicAddress.AutoSize = true;
            this.lblClinicAddress.Location = new System.Drawing.Point(16, 112);
            this.lblClinicAddress.Name = "lblClinicAddress";
            this.lblClinicAddress.Size = new System.Drawing.Size(70, 23);
            this.lblClinicAddress.TabIndex = 9;
            this.lblClinicAddress.Tag = "muted";
            this.lblClinicAddress.Text = "Address";
            // 
            // txtClinicAddress
            // 
            this.txtClinicAddress.Location = new System.Drawing.Point(16, 132);
            this.txtClinicAddress.Multiline = true;
            this.txtClinicAddress.Name = "txtClinicAddress";
            this.txtClinicAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtClinicAddress.Size = new System.Drawing.Size(728, 52);
            this.txtClinicAddress.TabIndex = 10;
            // 
            // lblClinicEmail
            // 
            this.lblClinicEmail.AutoSize = true;
            this.lblClinicEmail.Location = new System.Drawing.Point(16, 196);
            this.lblClinicEmail.Name = "lblClinicEmail";
            this.lblClinicEmail.Size = new System.Drawing.Size(51, 23);
            this.lblClinicEmail.TabIndex = 11;
            this.lblClinicEmail.Tag = "muted";
            this.lblClinicEmail.Text = "Email";
            // 
            // txtClinicEmail
            // 
            this.txtClinicEmail.Location = new System.Drawing.Point(16, 216);
            this.txtClinicEmail.Name = "txtClinicEmail";
            this.txtClinicEmail.Size = new System.Drawing.Size(340, 30);
            this.txtClinicEmail.TabIndex = 12;
            // 
            // cardReceipt
            // 
            this.cardReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardReceipt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardReceipt.Controls.Add(this.lblReceiptTitle);
            this.cardReceipt.Controls.Add(this.lblReceiptHeader);
            this.cardReceipt.Controls.Add(this.txtReceiptHeader);
            this.cardReceipt.Controls.Add(this.lblReceiptFooter);
            this.cardReceipt.Controls.Add(this.txtReceiptFooter);
            this.cardReceipt.Location = new System.Drawing.Point(0, 278);
            this.cardReceipt.Name = "cardReceipt";
            this.cardReceipt.Padding = new System.Windows.Forms.Padding(16);
            this.cardReceipt.Size = new System.Drawing.Size(760, 172);
            this.cardReceipt.TabIndex = 1;
            // 
            // lblReceiptTitle
            // 
            this.lblReceiptTitle.AutoSize = true;
            this.lblReceiptTitle.Location = new System.Drawing.Point(16, 14);
            this.lblReceiptTitle.Name = "lblReceiptTitle";
            this.lblReceiptTitle.Size = new System.Drawing.Size(132, 23);
            this.lblReceiptTitle.TabIndex = 13;
            this.lblReceiptTitle.Tag = "cardtitle";
            this.lblReceiptTitle.Text = "Receipt Settings";
            // 
            // lblReceiptHeader
            // 
            this.lblReceiptHeader.AutoSize = true;
            this.lblReceiptHeader.Location = new System.Drawing.Point(16, 52);
            this.lblReceiptHeader.Name = "lblReceiptHeader";
            this.lblReceiptHeader.Size = new System.Drawing.Size(124, 23);
            this.lblReceiptHeader.TabIndex = 14;
            this.lblReceiptHeader.Tag = "muted";
            this.lblReceiptHeader.Text = "Receipt header";
            // 
            // txtReceiptHeader
            // 
            this.txtReceiptHeader.Location = new System.Drawing.Point(16, 72);
            this.txtReceiptHeader.Name = "txtReceiptHeader";
            this.txtReceiptHeader.Size = new System.Drawing.Size(728, 30);
            this.txtReceiptHeader.TabIndex = 15;
            // 
            // lblReceiptFooter
            // 
            this.lblReceiptFooter.AutoSize = true;
            this.lblReceiptFooter.Location = new System.Drawing.Point(16, 112);
            this.lblReceiptFooter.Name = "lblReceiptFooter";
            this.lblReceiptFooter.Size = new System.Drawing.Size(188, 23);
            this.lblReceiptFooter.TabIndex = 16;
            this.lblReceiptFooter.Tag = "muted";
            this.lblReceiptFooter.Text = "Receipt footer message";
            // 
            // txtReceiptFooter
            // 
            this.txtReceiptFooter.Location = new System.Drawing.Point(16, 132);
            this.txtReceiptFooter.Name = "txtReceiptFooter";
            this.txtReceiptFooter.Size = new System.Drawing.Size(728, 30);
            this.txtReceiptFooter.TabIndex = 17;
            // 
            // cardTypes
            // 
            this.cardTypes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardTypes.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardTypes.Controls.Add(this.lblTypesTitle);
            this.cardTypes.Controls.Add(this.dgvTypes);
            this.cardTypes.Controls.Add(this.btnAddType);
            this.cardTypes.Controls.Add(this.btnRemoveType);
            this.cardTypes.Controls.Add(this.lblStatuses);
            this.cardTypes.Location = new System.Drawing.Point(0, 466);
            this.cardTypes.Name = "cardTypes";
            this.cardTypes.Padding = new System.Windows.Forms.Padding(16);
            this.cardTypes.Size = new System.Drawing.Size(760, 260);
            this.cardTypes.TabIndex = 2;
            // 
            // lblTypesTitle
            // 
            this.lblTypesTitle.AutoSize = true;
            this.lblTypesTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTypesTitle.Name = "lblTypesTitle";
            this.lblTypesTitle.Size = new System.Drawing.Size(290, 23);
            this.lblTypesTitle.TabIndex = 18;
            this.lblTypesTitle.Tag = "cardtitle";
            this.lblTypesTitle.Text = "Appointment Types and Default Fees";
            // 
            // dgvTypes
            // 
            this.dgvTypes.AllowUserToAddRows = false;
            this.dgvTypes.AllowUserToDeleteRows = false;
            this.dgvTypes.AllowUserToResizeRows = false;
            this.dgvTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTypes.ColumnHeadersHeight = 29;
            this.dgvTypes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTypeName,
            this.colTypeMinutes,
            this.colTypeFee});
            this.dgvTypes.Location = new System.Drawing.Point(16, 48);
            this.dgvTypes.MultiSelect = false;
            this.dgvTypes.Name = "dgvTypes";
            this.dgvTypes.ReadOnly = true;
            this.dgvTypes.RowHeadersWidth = 51;
            this.dgvTypes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvTypes.Size = new System.Drawing.Size(728, 130);
            this.dgvTypes.TabIndex = 19;
            // 
            // colTypeName
            // 
            this.colTypeName.FillWeight = 50F;
            this.colTypeName.HeaderText = "Type name";
            this.colTypeName.MinimumWidth = 6;
            this.colTypeName.Name = "colTypeName";
            this.colTypeName.ReadOnly = true;
            // 
            // colTypeMinutes
            // 
            this.colTypeMinutes.FillWeight = 25F;
            this.colTypeMinutes.HeaderText = "Duration (minutes)";
            this.colTypeMinutes.MinimumWidth = 6;
            this.colTypeMinutes.Name = "colTypeMinutes";
            this.colTypeMinutes.ReadOnly = true;
            // 
            // colTypeFee
            // 
            this.colTypeFee.FillWeight = 25F;
            this.colTypeFee.HeaderText = "Default fee";
            this.colTypeFee.MinimumWidth = 6;
            this.colTypeFee.Name = "colTypeFee";
            this.colTypeFee.ReadOnly = true;
            // 
            // btnAddType
            // 
            this.btnAddType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddType.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddType.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddType.Location = new System.Drawing.Point(16, 190);
            this.btnAddType.Name = "btnAddType";
            this.btnAddType.Size = new System.Drawing.Size(120, 32);
            this.btnAddType.TabIndex = 20;
            this.btnAddType.Text = "Add Type";
            this.btnAddType.UseVisualStyleBackColor = false;
            this.btnAddType.Click += new System.EventHandler(this.btnAddType_Click);
            // 
            // btnRemoveType
            // 
            this.btnRemoveType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveType.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRemoveType.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnRemoveType.Location = new System.Drawing.Point(144, 190);
            this.btnRemoveType.Name = "btnRemoveType";
            this.btnRemoveType.Size = new System.Drawing.Size(120, 32);
            this.btnRemoveType.TabIndex = 21;
            this.btnRemoveType.Text = "Remove";
            this.btnRemoveType.UseVisualStyleBackColor = false;
            this.btnRemoveType.Click += new System.EventHandler(this.btnRemoveType_Click);
            // 
            // lblStatuses
            // 
            this.lblStatuses.AutoSize = true;
            this.lblStatuses.Location = new System.Drawing.Point(16, 232);
            this.lblStatuses.Name = "lblStatuses";
            this.lblStatuses.Size = new System.Drawing.Size(797, 23);
            this.lblStatuses.TabIndex = 22;
            this.lblStatuses.Tag = "muted";
            this.lblStatuses.Text = "Appointment statuses: Requested, Confirmed, Checked In, In Progress, Completed, C" +
    "ancelled, No Show";
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSaveSettings.Location = new System.Drawing.Point(0, 742);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(150, 40);
            this.btnSaveSettings.TabIndex = 3;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // ucSettings
            // 
            this.AutoScrollMinSize = new System.Drawing.Size(0, 800);
            this.Controls.Add(this.cardClinic);
            this.Controls.Add(this.cardReceipt);
            this.Controls.Add(this.cardTypes);
            this.Controls.Add(this.btnSaveSettings);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucSettings";
            this.Size = new System.Drawing.Size(1407, 728);
            this.cardClinic.ResumeLayout(false);
            this.cardClinic.PerformLayout();
            this.cardReceipt.ResumeLayout(false);
            this.cardReceipt.PerformLayout();
            this.cardTypes.ResumeLayout(false);
            this.cardTypes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).EndInit();
            this.ResumeLayout(false);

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
