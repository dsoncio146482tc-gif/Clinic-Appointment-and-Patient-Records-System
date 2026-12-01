namespace ClinicSystem.UI.Pages
{
    partial class ucPatients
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
            this.cardGrid = new ClinicSystem.UI.Controls.RoundedPanel();
            this.colPatientNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBirthDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmergency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConsent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnViewProfile = new ClinicSystem.UI.Controls.ModernButton();
            this.btnMarkInactive = new ClinicSystem.UI.Controls.ModernButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnRegister = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.cardGrid.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.cardToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardGrid
            // 
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(960, 500);
            this.cardGrid.TabIndex = 0;
            this.cardGrid.Controls.Add(this.dgvPatients);
            this.cardGrid.Controls.Add(this.pnlActions);
            // 
            // dgvPatients
            // 
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.AllowUserToResizeRows = false;
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPatientNo,
            this.colFullName,
            this.colBirthDate,
            this.colContact,
            this.colEmergency,
            this.colConsent,
            this.colStatus});
            this.dgvPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.TabIndex = 1;
            // 
            // pnlActions
            // 
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(928, 52);
            this.pnlActions.TabIndex = 2;
            this.pnlActions.Controls.Add(this.btnViewProfile);
            this.pnlActions.Controls.Add(this.btnMarkInactive);
            this.pnlActions.Controls.Add(this.lblCount);
            // 
            // btnViewProfile
            // 
            this.btnViewProfile.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnViewProfile.Location = new System.Drawing.Point(0, 8);
            this.btnViewProfile.Name = "btnViewProfile";
            this.btnViewProfile.Size = new System.Drawing.Size(180, 36);
            this.btnViewProfile.TabIndex = 3;
            this.btnViewProfile.Text = "View / Update Profile";
            this.btnViewProfile.Click += new System.EventHandler(this.btnViewProfile_Click);
            // 
            // btnMarkInactive
            // 
            this.btnMarkInactive.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnMarkInactive.Location = new System.Drawing.Point(190, 8);
            this.btnMarkInactive.Name = "btnMarkInactive";
            this.btnMarkInactive.Size = new System.Drawing.Size(140, 36);
            this.btnMarkInactive.TabIndex = 4;
            this.btnMarkInactive.Text = "Mark Inactive";
            this.btnMarkInactive.Click += new System.EventHandler(this.btnMarkInactive_Click);
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCount.Location = new System.Drawing.Point(788, 12);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(140, 36);
            this.lblCount.TabIndex = 5;
            this.lblCount.Text = "0 record(s)";
            this.lblCount.Tag = "muted";
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(960, 16);
            this.pnlGap.TabIndex = 6;
            // 
            // cardToolbar
            // 
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Size = new System.Drawing.Size(960, 72);
            this.cardToolbar.TabIndex = 7;
            this.cardToolbar.Controls.Add(this.txtSearch);
            this.cardToolbar.Controls.Add(this.cmbStatus);
            this.cardToolbar.Controls.Add(this.btnRegister);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSearch.PlaceholderText = "Search by name or patient number";
            this.txtSearch.Location = new System.Drawing.Point(16, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 38);
            this.txtSearch.TabIndex = 8;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All patients",
            "Active",
            "Inactive"});
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbStatus.Location = new System.Drawing.Point(330, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(140, 25);
            this.cmbStatus.TabIndex = 9;
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegister.Location = new System.Drawing.Point(794, 16);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(150, 40);
            this.btnRegister.TabIndex = 10;
            this.btnRegister.Text = "Register Patient";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // colPatientNo
            // 
            this.colPatientNo.FillWeight = 70F;
            this.colPatientNo.HeaderText = "Patient No.";
            this.colPatientNo.Name = "colPatientNo";
            this.colPatientNo.ReadOnly = true;
            // 
            // colFullName
            // 
            this.colFullName.FillWeight = 125F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colBirthDate
            // 
            this.colBirthDate.FillWeight = 80F;
            this.colBirthDate.HeaderText = "Date of Birth";
            this.colBirthDate.Name = "colBirthDate";
            this.colBirthDate.ReadOnly = true;
            // 
            // colContact
            // 
            this.colContact.FillWeight = 95F;
            this.colContact.HeaderText = "Contact No.";
            this.colContact.Name = "colContact";
            this.colContact.ReadOnly = true;
            // 
            // colEmergency
            // 
            this.colEmergency.FillWeight = 140F;
            this.colEmergency.HeaderText = "Emergency Contact";
            this.colEmergency.Name = "colEmergency";
            this.colEmergency.ReadOnly = true;
            // 
            // colConsent
            // 
            this.colConsent.FillWeight = 55F;
            this.colConsent.HeaderText = "Consent";
            this.colConsent.Name = "colConsent";
            this.colConsent.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 60F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // ucPatients
            // 
            this.Name = "ucPatients";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.cardToolbar);
            this.cardGrid.ResumeLayout(false);
            this.cardGrid.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.cardToolbar.ResumeLayout(false);
            this.cardToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBirthDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContact;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmergency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConsent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.Panel pnlActions;
        private ClinicSystem.UI.Controls.ModernButton btnViewProfile;
        private ClinicSystem.UI.Controls.ModernButton btnMarkInactive;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel pnlGap;
        private ClinicSystem.UI.Controls.RoundedPanel cardToolbar;
        private ClinicSystem.UI.Controls.ModernTextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private ClinicSystem.UI.Controls.ModernButton btnRegister;
    }
}
