namespace ClinicSystem.UI.Forms
{
    partial class frmProviderSetup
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
            this.cardProfile = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardWeekly = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardTypes = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardBlocked = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSave = new ClinicSystem.UI.Controls.ModernButton();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblSpecialty = new System.Windows.Forms.Label();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cmbDuration = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblWeeklyTitle = new System.Windows.Forms.Label();
            this.colWorking = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBreakStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBreakEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeekly = new System.Windows.Forms.DataGridView();
            this.lblTypesTitle = new System.Windows.Forms.Label();
            this.colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeMinutes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTypes = new System.Windows.Forms.DataGridView();
            this.lblBlockedTitle = new System.Windows.Forms.Label();
            this.colBlockFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBlockTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBlockReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBlocked = new System.Windows.Forms.DataGridView();
            this.btnAddBlock = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeekly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBlocked)).BeginInit();
            this.cardProfile.SuspendLayout();
            this.cardWeekly.SuspendLayout();
            this.cardTypes.SuspendLayout();
            this.cardBlocked.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Provider Profile and Schedule";
            this.lblTitle.Tag = "title";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Set working days, hours, breaks, appointment types and blocked time.";
            this.lblSubtitle.Tag = "muted";
            // 
            // cardProfile
            // 
            this.cardProfile.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardProfile.Location = new System.Drawing.Point(24, 80);
            this.cardProfile.Name = "cardProfile";
            this.cardProfile.Size = new System.Drawing.Size(872, 124);
            this.cardProfile.TabIndex = 2;
            this.cardProfile.Controls.Add(this.lblProfileTitle);
            this.cardProfile.Controls.Add(this.lblName);
            this.cardProfile.Controls.Add(this.txtName);
            this.cardProfile.Controls.Add(this.lblSpecialty);
            this.cardProfile.Controls.Add(this.txtSpecialty);
            this.cardProfile.Controls.Add(this.lblContact);
            this.cardProfile.Controls.Add(this.txtContact);
            this.cardProfile.Controls.Add(this.lblDuration);
            this.cardProfile.Controls.Add(this.cmbDuration);
            this.cardProfile.Controls.Add(this.chkActive);
            // 
            // cardWeekly
            // 
            this.cardWeekly.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardWeekly.Location = new System.Drawing.Point(24, 220);
            this.cardWeekly.Name = "cardWeekly";
            this.cardWeekly.Size = new System.Drawing.Size(540, 364);
            this.cardWeekly.TabIndex = 3;
            this.cardWeekly.Controls.Add(this.lblWeeklyTitle);
            this.cardWeekly.Controls.Add(this.dgvWeekly);
            // 
            // cardTypes
            // 
            this.cardTypes.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardTypes.Location = new System.Drawing.Point(580, 220);
            this.cardTypes.Name = "cardTypes";
            this.cardTypes.Size = new System.Drawing.Size(316, 170);
            this.cardTypes.TabIndex = 4;
            this.cardTypes.Controls.Add(this.lblTypesTitle);
            this.cardTypes.Controls.Add(this.dgvTypes);
            // 
            // cardBlocked
            // 
            this.cardBlocked.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardBlocked.Location = new System.Drawing.Point(580, 406);
            this.cardBlocked.Name = "cardBlocked";
            this.cardBlocked.Size = new System.Drawing.Size(316, 178);
            this.cardBlocked.TabIndex = 5;
            this.cardBlocked.Controls.Add(this.lblBlockedTitle);
            this.cardBlocked.Controls.Add(this.dgvBlocked);
            this.cardBlocked.Controls.Add(this.btnAddBlock);
            // 
            // btnCancel
            // 
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(676, 600);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 40);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(790, 600);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Location = new System.Drawing.Point(16, 12);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.TabIndex = 8;
            this.lblProfileTitle.Text = "Provider Profile";
            this.lblProfileTitle.Tag = "cardtitle";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 48);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 9;
            this.lblName.Text = "Full name *";
            this.lblName.Tag = "muted";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtName.Location = new System.Drawing.Point(16, 68);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 26);
            this.txtName.TabIndex = 10;
            // 
            // lblSpecialty
            // 
            this.lblSpecialty.AutoSize = true;
            this.lblSpecialty.Location = new System.Drawing.Point(232, 48);
            this.lblSpecialty.Name = "lblSpecialty";
            this.lblSpecialty.TabIndex = 11;
            this.lblSpecialty.Text = "Specialty *";
            this.lblSpecialty.Tag = "muted";
            // 
            // txtSpecialty
            // 
            this.txtSpecialty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSpecialty.Location = new System.Drawing.Point(232, 68);
            this.txtSpecialty.Name = "txtSpecialty";
            this.txtSpecialty.Size = new System.Drawing.Size(190, 26);
            this.txtSpecialty.TabIndex = 12;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(438, 48);
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 13;
            this.lblContact.Text = "Contact number";
            this.lblContact.Tag = "muted";
            // 
            // txtContact
            // 
            this.txtContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtContact.Location = new System.Drawing.Point(438, 68);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(170, 26);
            this.txtContact.TabIndex = 14;
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(624, 48);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.TabIndex = 15;
            this.lblDuration.Text = "Default duration";
            this.lblDuration.Tag = "muted";
            // 
            // cmbDuration
            // 
            this.cmbDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDuration.FormattingEnabled = true;
            this.cmbDuration.Items.AddRange(new object[] {
            "15 minutes",
            "30 minutes",
            "45 minutes",
            "60 minutes"});
            this.cmbDuration.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbDuration.Location = new System.Drawing.Point(624, 68);
            this.cmbDuration.Name = "cmbDuration";
            this.cmbDuration.Size = new System.Drawing.Size(110, 25);
            this.cmbDuration.TabIndex = 16;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(756, 71);
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 17;
            this.chkActive.Text = "Active";
            // 
            // lblWeeklyTitle
            // 
            this.lblWeeklyTitle.AutoSize = true;
            this.lblWeeklyTitle.Location = new System.Drawing.Point(16, 12);
            this.lblWeeklyTitle.Name = "lblWeeklyTitle";
            this.lblWeeklyTitle.TabIndex = 18;
            this.lblWeeklyTitle.Text = "Weekly Working Hours";
            this.lblWeeklyTitle.Tag = "cardtitle";
            // 
            // dgvWeekly
            // 
            this.dgvWeekly.AllowUserToAddRows = false;
            this.dgvWeekly.AllowUserToDeleteRows = false;
            this.dgvWeekly.AllowUserToResizeRows = false;
            this.dgvWeekly.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWeekly.MultiSelect = false;
            this.dgvWeekly.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvWeekly.ReadOnly = false;
            this.dgvWeekly.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWorking,
            this.colDay,
            this.colStart,
            this.colEnd,
            this.colBreakStart,
            this.colBreakEnd});
            this.dgvWeekly.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvWeekly.Location = new System.Drawing.Point(16, 44);
            this.dgvWeekly.Name = "dgvWeekly";
            this.dgvWeekly.Size = new System.Drawing.Size(508, 304);
            this.dgvWeekly.TabIndex = 19;
            // 
            // lblTypesTitle
            // 
            this.lblTypesTitle.AutoSize = true;
            this.lblTypesTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTypesTitle.Name = "lblTypesTitle";
            this.lblTypesTitle.TabIndex = 20;
            this.lblTypesTitle.Text = "Appointment Types";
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
            this.colTypeMinutes});
            this.dgvTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTypes.Location = new System.Drawing.Point(16, 44);
            this.dgvTypes.Name = "dgvTypes";
            this.dgvTypes.Size = new System.Drawing.Size(284, 112);
            this.dgvTypes.TabIndex = 21;
            // 
            // lblBlockedTitle
            // 
            this.lblBlockedTitle.AutoSize = true;
            this.lblBlockedTitle.Location = new System.Drawing.Point(16, 12);
            this.lblBlockedTitle.Name = "lblBlockedTitle";
            this.lblBlockedTitle.TabIndex = 22;
            this.lblBlockedTitle.Text = "Blocked Time";
            this.lblBlockedTitle.Tag = "cardtitle";
            // 
            // dgvBlocked
            // 
            this.dgvBlocked.AllowUserToAddRows = false;
            this.dgvBlocked.AllowUserToDeleteRows = false;
            this.dgvBlocked.AllowUserToResizeRows = false;
            this.dgvBlocked.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBlocked.MultiSelect = false;
            this.dgvBlocked.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvBlocked.ReadOnly = true;
            this.dgvBlocked.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBlockFrom,
            this.colBlockTo,
            this.colBlockReason});
            this.dgvBlocked.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBlocked.Location = new System.Drawing.Point(16, 44);
            this.dgvBlocked.Name = "dgvBlocked";
            this.dgvBlocked.Size = new System.Drawing.Size(284, 82);
            this.dgvBlocked.TabIndex = 23;
            // 
            // btnAddBlock
            // 
            this.btnAddBlock.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddBlock.Location = new System.Drawing.Point(16, 134);
            this.btnAddBlock.Name = "btnAddBlock";
            this.btnAddBlock.Size = new System.Drawing.Size(284, 32);
            this.btnAddBlock.TabIndex = 24;
            this.btnAddBlock.Text = "Add Blocked Time";
            this.btnAddBlock.Click += new System.EventHandler(this.btnAddBlock_Click);
            // 
            // colWorking
            // 
            this.colWorking.FillWeight = 40F;
            this.colWorking.HeaderText = "Working";
            this.colWorking.Name = "colWorking";
            // 
            // colDay
            // 
            this.colDay.FillWeight = 70F;
            this.colDay.HeaderText = "Day";
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            // 
            // colStart
            // 
            this.colStart.FillWeight = 55F;
            this.colStart.HeaderText = "Start";
            this.colStart.Name = "colStart";
            this.colStart.ReadOnly = true;
            // 
            // colEnd
            // 
            this.colEnd.FillWeight = 55F;
            this.colEnd.HeaderText = "End";
            this.colEnd.Name = "colEnd";
            this.colEnd.ReadOnly = true;
            // 
            // colBreakStart
            // 
            this.colBreakStart.FillWeight = 60F;
            this.colBreakStart.HeaderText = "Break Start";
            this.colBreakStart.Name = "colBreakStart";
            this.colBreakStart.ReadOnly = true;
            // 
            // colBreakEnd
            // 
            this.colBreakEnd.FillWeight = 60F;
            this.colBreakEnd.HeaderText = "Break End";
            this.colBreakEnd.Name = "colBreakEnd";
            this.colBreakEnd.ReadOnly = true;
            // 
            // colTypeName
            // 
            this.colTypeName.FillWeight = 60F;
            this.colTypeName.HeaderText = "Type";
            this.colTypeName.Name = "colTypeName";
            this.colTypeName.ReadOnly = true;
            // 
            // colTypeMinutes
            // 
            this.colTypeMinutes.FillWeight = 40F;
            this.colTypeMinutes.HeaderText = "Minutes";
            this.colTypeMinutes.Name = "colTypeMinutes";
            this.colTypeMinutes.ReadOnly = true;
            // 
            // colBlockFrom
            // 
            this.colBlockFrom.FillWeight = 40F;
            this.colBlockFrom.HeaderText = "From";
            this.colBlockFrom.Name = "colBlockFrom";
            this.colBlockFrom.ReadOnly = true;
            // 
            // colBlockTo
            // 
            this.colBlockTo.FillWeight = 40F;
            this.colBlockTo.HeaderText = "To";
            this.colBlockTo.Name = "colBlockTo";
            this.colBlockTo.ReadOnly = true;
            // 
            // colBlockReason
            // 
            this.colBlockReason.FillWeight = 50F;
            this.colBlockReason.HeaderText = "Reason";
            this.colBlockReason.Name = "colBlockReason";
            this.colBlockReason.ReadOnly = true;
            // 
            // frmProviderSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(920, 656);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmProviderSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Provider Profile and Schedule";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardProfile);
            this.Controls.Add(this.cardWeekly);
            this.Controls.Add(this.cardTypes);
            this.Controls.Add(this.cardBlocked);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.cardProfile.ResumeLayout(false);
            this.cardProfile.PerformLayout();
            this.cardWeekly.ResumeLayout(false);
            this.cardWeekly.PerformLayout();
            this.cardTypes.ResumeLayout(false);
            this.cardTypes.PerformLayout();
            this.cardBlocked.ResumeLayout(false);
            this.cardBlocked.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeekly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBlocked)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private ClinicSystem.UI.Controls.RoundedPanel cardProfile;
        private ClinicSystem.UI.Controls.RoundedPanel cardWeekly;
        private ClinicSystem.UI.Controls.RoundedPanel cardTypes;
        private ClinicSystem.UI.Controls.RoundedPanel cardBlocked;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnSave;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.ComboBox cmbDuration;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblWeeklyTitle;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colWorking;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBreakStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBreakEnd;
        private System.Windows.Forms.DataGridView dgvWeekly;
        private System.Windows.Forms.Label lblTypesTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeMinutes;
        private System.Windows.Forms.DataGridView dgvTypes;
        private System.Windows.Forms.Label lblBlockedTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockReason;
        private System.Windows.Forms.DataGridView dgvBlocked;
        private ClinicSystem.UI.Controls.ModernButton btnAddBlock;
    }
}
