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
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.colPatientNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBirthDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmergency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConsent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnViewProfile = new ClinicSystem.UI.Controls.ModernButton();
            this.btnMarkInactive = new ClinicSystem.UI.Controls.ModernButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnRegister = new ClinicSystem.UI.Controls.ModernButton();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.cardToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardGrid
            // 
            this.cardGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardGrid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardGrid.Controls.Add(this.dgvPatients);
            this.cardGrid.Controls.Add(this.pnlActions);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 88);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(16);
            this.cardGrid.Size = new System.Drawing.Size(1396, 640);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvPatients
            // 
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.AllowUserToResizeRows = false;
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.ColumnHeadersHeight = 29;
            this.dgvPatients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPatientNo,
            this.colFullName,
            this.colBirthDate,
            this.colContact,
            this.colEmergency,
            this.colConsent,
            this.colStatus});
            this.dgvPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatients.Location = new System.Drawing.Point(16, 16);
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.RowHeadersWidth = 51;
            this.dgvPatients.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvPatients.Size = new System.Drawing.Size(1364, 556);
            this.dgvPatients.TabIndex = 1;
            // 
            // colPatientNo
            // 
            this.colPatientNo.FillWeight = 70F;
            this.colPatientNo.HeaderText = "Patient No.";
            this.colPatientNo.MinimumWidth = 6;
            this.colPatientNo.Name = "colPatientNo";
            this.colPatientNo.ReadOnly = true;
            // 
            // colFullName
            // 
            this.colFullName.FillWeight = 125F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.MinimumWidth = 6;
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colBirthDate
            // 
            this.colBirthDate.FillWeight = 80F;
            this.colBirthDate.HeaderText = "Date of Birth";
            this.colBirthDate.MinimumWidth = 6;
            this.colBirthDate.Name = "colBirthDate";
            this.colBirthDate.ReadOnly = true;
            // 
            // colContact
            // 
            this.colContact.FillWeight = 95F;
            this.colContact.HeaderText = "Contact No.";
            this.colContact.MinimumWidth = 6;
            this.colContact.Name = "colContact";
            this.colContact.ReadOnly = true;
            // 
            // colEmergency
            // 
            this.colEmergency.FillWeight = 140F;
            this.colEmergency.HeaderText = "Emergency Contact";
            this.colEmergency.MinimumWidth = 6;
            this.colEmergency.Name = "colEmergency";
            this.colEmergency.ReadOnly = true;
            // 
            // colConsent
            // 
            this.colConsent.FillWeight = 55F;
            this.colConsent.HeaderText = "Consent";
            this.colConsent.MinimumWidth = 6;
            this.colConsent.Name = "colConsent";
            this.colConsent.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 60F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnViewProfile);
            this.pnlActions.Controls.Add(this.btnMarkInactive);
            this.pnlActions.Controls.Add(this.lblCount);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(16, 572);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1364, 52);
            this.pnlActions.TabIndex = 2;
            // 
            // btnViewProfile
            // 
            this.btnViewProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnViewProfile.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnViewProfile.Location = new System.Drawing.Point(0, 8);
            this.btnViewProfile.Name = "btnViewProfile";
            this.btnViewProfile.Size = new System.Drawing.Size(180, 36);
            this.btnViewProfile.TabIndex = 3;
            this.btnViewProfile.Text = "View / Update Profile";
            this.btnViewProfile.UseVisualStyleBackColor = false;
            this.btnViewProfile.Click += new System.EventHandler(this.btnViewProfile_Click);
            // 
            // btnMarkInactive
            // 
            this.btnMarkInactive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkInactive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkInactive.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnMarkInactive.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnMarkInactive.Location = new System.Drawing.Point(190, 8);
            this.btnMarkInactive.Name = "btnMarkInactive";
            this.btnMarkInactive.Size = new System.Drawing.Size(140, 36);
            this.btnMarkInactive.TabIndex = 4;
            this.btnMarkInactive.Text = "Mark Inactive";
            this.btnMarkInactive.UseVisualStyleBackColor = false;
            this.btnMarkInactive.Click += new System.EventHandler(this.btnMarkInactive_Click);
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Location = new System.Drawing.Point(1224, 12);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(140, 36);
            this.lblCount.TabIndex = 5;
            this.lblCount.Tag = "muted";
            this.lblCount.Text = "0 record(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Location = new System.Drawing.Point(0, 72);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(1396, 16);
            this.pnlGap.TabIndex = 6;
            // 
            // cardToolbar
            // 
            this.cardToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardToolbar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardToolbar.Controls.Add(this.txtSearch);
            this.cardToolbar.Controls.Add(this.cmbStatus);
            this.cardToolbar.Controls.Add(this.btnRegister);
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Location = new System.Drawing.Point(0, 0);
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Padding = new System.Windows.Forms.Padding(16);
            this.cardToolbar.Size = new System.Drawing.Size(1396, 72);
            this.cardToolbar.TabIndex = 7;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtSearch.Location = new System.Drawing.Point(16, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search by name or patient number";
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
            this.cmbStatus.Location = new System.Drawing.Point(330, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(140, 31);
            this.cmbStatus.TabIndex = 9;
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRegister.Location = new System.Drawing.Point(1230, 16);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(150, 40);
            this.btnRegister.TabIndex = 10;
            this.btnRegister.Text = "Register Patient";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // ucPatients
            // 
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.cardToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucPatients";
            this.Size = new System.Drawing.Size(1396, 728);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.cardToolbar.ResumeLayout(false);
            this.ResumeLayout(false);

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
