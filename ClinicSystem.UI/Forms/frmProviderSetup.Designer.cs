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
            this.cardBlocked = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSave = new ClinicSystem.UI.Controls.ModernButton();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblSpecialty = new System.Windows.Forms.Label();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblWeeklyTitle = new System.Windows.Forms.Label();
            this.colWorking = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStart = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colEnd = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colBreakStart = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colBreakEnd = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSlot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeekly = new System.Windows.Forms.DataGridView();
            this.lblBlockedTitle = new System.Windows.Forms.Label();
            this.colBlockFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBlockTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBlockReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBlocked = new System.Windows.Forms.DataGridView();
            this.btnAddBlock = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeekly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBlocked)).BeginInit();
            this.cardProfile.SuspendLayout();
            this.cardWeekly.SuspendLayout();
            this.cardBlocked.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Provider Profile and Availability";
            this.lblTitle.Tag = "title";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Set working days, hours, breaks and slot length.";
            this.lblSubtitle.Tag = "muted";
            // 
            // cardProfile
            // 
            this.cardProfile.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardProfile.Location = new System.Drawing.Point(24, 76);
            this.cardProfile.Name = "cardProfile";
            this.cardProfile.Size = new System.Drawing.Size(952, 112);
            this.cardProfile.TabIndex = 2;
            this.cardProfile.Controls.Add(this.lblProfileTitle);
            this.cardProfile.Controls.Add(this.lblFirstName);
            this.cardProfile.Controls.Add(this.txtFirstName);
            this.cardProfile.Controls.Add(this.lblLastName);
            this.cardProfile.Controls.Add(this.txtLastName);
            this.cardProfile.Controls.Add(this.lblSpecialty);
            this.cardProfile.Controls.Add(this.txtSpecialty);
            this.cardProfile.Controls.Add(this.lblContact);
            this.cardProfile.Controls.Add(this.txtContact);
            this.cardProfile.Controls.Add(this.chkActive);
            // 
            // cardWeekly
            // 
            this.cardWeekly.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardWeekly.Location = new System.Drawing.Point(24, 204);
            this.cardWeekly.Name = "cardWeekly";
            this.cardWeekly.Size = new System.Drawing.Size(560, 368);
            this.cardWeekly.TabIndex = 3;
            this.cardWeekly.Controls.Add(this.lblWeeklyTitle);
            this.cardWeekly.Controls.Add(this.dgvWeekly);
            // 
            // cardBlocked
            // 
            this.cardBlocked.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardBlocked.Location = new System.Drawing.Point(600, 204);
            this.cardBlocked.Name = "cardBlocked";
            this.cardBlocked.Size = new System.Drawing.Size(376, 368);
            this.cardBlocked.TabIndex = 4;
            this.cardBlocked.Controls.Add(this.lblBlockedTitle);
            this.cardBlocked.Controls.Add(this.dgvBlocked);
            this.cardBlocked.Controls.Add(this.btnAddBlock);
            // 
            // btnCancel
            // 
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(756, 588);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 40);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(870, 588);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 40);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Location = new System.Drawing.Point(16, 10);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.TabIndex = 7;
            this.lblProfileTitle.Text = "Provider Profile";
            this.lblProfileTitle.Tag = "cardtitle";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(16, 44);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 8;
            this.lblFirstName.Text = "First name *";
            this.lblFirstName.Tag = "muted";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtFirstName.Location = new System.Drawing.Point(16, 64);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(200, 26);
            this.txtFirstName.TabIndex = 9;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(232, 44);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 10;
            this.lblLastName.Text = "Last name *";
            this.lblLastName.Tag = "muted";
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLastName.Location = new System.Drawing.Point(232, 64);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(200, 26);
            this.txtLastName.TabIndex = 11;
            // 
            // lblSpecialty
            // 
            this.lblSpecialty.AutoSize = true;
            this.lblSpecialty.Location = new System.Drawing.Point(448, 44);
            this.lblSpecialty.Name = "lblSpecialty";
            this.lblSpecialty.TabIndex = 12;
            this.lblSpecialty.Text = "Specialty *";
            this.lblSpecialty.Tag = "muted";
            // 
            // txtSpecialty
            // 
            this.txtSpecialty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSpecialty.Location = new System.Drawing.Point(448, 64);
            this.txtSpecialty.Name = "txtSpecialty";
            this.txtSpecialty.Size = new System.Drawing.Size(200, 26);
            this.txtSpecialty.TabIndex = 13;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(664, 44);
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 14;
            this.lblContact.Text = "Contact number";
            this.lblContact.Tag = "muted";
            // 
            // txtContact
            // 
            this.txtContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtContact.Location = new System.Drawing.Point(664, 64);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(170, 26);
            this.txtContact.TabIndex = 15;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(854, 67);
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 16;
            this.chkActive.Text = "Active";
            // 
            // lblWeeklyTitle
            // 
            this.lblWeeklyTitle.AutoSize = true;
            this.lblWeeklyTitle.Location = new System.Drawing.Point(16, 12);
            this.lblWeeklyTitle.Name = "lblWeeklyTitle";
            this.lblWeeklyTitle.TabIndex = 15;
            this.lblWeeklyTitle.Text = "Working Days and Hours";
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
            this.dgvWeekly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvWeekly.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvWeekly_CellBeginEdit);
            this.dgvWeekly.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvWeekly_CellClick);
            this.dgvWeekly.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvWeekly_CellValueChanged);
            this.dgvWeekly.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvWeekly_CurrentCellDirtyStateChanged);
            this.dgvWeekly.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvWeekly_DataError);
            this.dgvWeekly.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWorking,
            this.colDay,
            this.colStart,
            this.colEnd,
            this.colBreakStart,
            this.colBreakEnd,
            this.colSlot});
            this.dgvWeekly.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvWeekly.Location = new System.Drawing.Point(16, 44);
            this.dgvWeekly.Name = "dgvWeekly";
            this.dgvWeekly.Size = new System.Drawing.Size(528, 308);
            this.dgvWeekly.TabIndex = 16;
            // 
            // lblBlockedTitle
            // 
            this.lblBlockedTitle.AutoSize = true;
            this.lblBlockedTitle.Location = new System.Drawing.Point(16, 12);
            this.lblBlockedTitle.Name = "lblBlockedTitle";
            this.lblBlockedTitle.TabIndex = 17;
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
            this.dgvBlocked.Size = new System.Drawing.Size(344, 262);
            this.dgvBlocked.TabIndex = 18;
            // 
            // btnAddBlock
            // 
            this.btnAddBlock.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddBlock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddBlock.Location = new System.Drawing.Point(16, 320);
            this.btnAddBlock.Name = "btnAddBlock";
            this.btnAddBlock.Size = new System.Drawing.Size(344, 32);
            this.btnAddBlock.TabIndex = 19;
            this.btnAddBlock.Text = "Add Blocked Time";
            this.btnAddBlock.Click += new System.EventHandler(this.btnAddBlock_Click);
            // 
            // colWorking
            // 
            this.colWorking.FillWeight = 44F;
            this.colWorking.HeaderText = "Working";
            this.colWorking.Name = "colWorking";
            // 
            // colDay
            // 
            this.colDay.FillWeight = 62F;
            this.colDay.HeaderText = "Day";
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            // 
            // colStart
            // 
            this.colStart.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colStart.DisplayStyleForCurrentCellOnly = true;
            this.colStart.FillWeight = 55F;
            this.colStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colStart.HeaderText = "Start";
            this.colStart.MaxDropDownItems = 8;
            this.colStart.Name = "colStart";
            this.colStart.Sorted = false;
            // 
            // colEnd
            // 
            this.colEnd.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colEnd.DisplayStyleForCurrentCellOnly = true;
            this.colEnd.FillWeight = 55F;
            this.colEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEnd.HeaderText = "End";
            this.colEnd.MaxDropDownItems = 8;
            this.colEnd.Name = "colEnd";
            this.colEnd.Sorted = false;
            // 
            // colBreakStart
            // 
            this.colBreakStart.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colBreakStart.DisplayStyleForCurrentCellOnly = true;
            this.colBreakStart.FillWeight = 58F;
            this.colBreakStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colBreakStart.HeaderText = "Break Start";
            this.colBreakStart.MaxDropDownItems = 8;
            this.colBreakStart.Name = "colBreakStart";
            this.colBreakStart.Sorted = false;
            // 
            // colBreakEnd
            // 
            this.colBreakEnd.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colBreakEnd.DisplayStyleForCurrentCellOnly = true;
            this.colBreakEnd.FillWeight = 58F;
            this.colBreakEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colBreakEnd.HeaderText = "Break End";
            this.colBreakEnd.MaxDropDownItems = 8;
            this.colBreakEnd.Name = "colBreakEnd";
            this.colBreakEnd.Sorted = false;
            // 
            // colSlot
            // 
            this.colSlot.FillWeight = 44F;
            this.colSlot.HeaderText = "Slot (min)";
            this.colSlot.Name = "colSlot";
            this.colSlot.ReadOnly = true;
            // 
            // colBlockFrom
            // 
            this.colBlockFrom.FillWeight = 38F;
            this.colBlockFrom.HeaderText = "Start";
            this.colBlockFrom.Name = "colBlockFrom";
            this.colBlockFrom.ReadOnly = true;
            // 
            // colBlockTo
            // 
            this.colBlockTo.FillWeight = 38F;
            this.colBlockTo.HeaderText = "End";
            this.colBlockTo.Name = "colBlockTo";
            this.colBlockTo.ReadOnly = true;
            // 
            // colBlockReason
            // 
            this.colBlockReason.FillWeight = 30F;
            this.colBlockReason.HeaderText = "Reason";
            this.colBlockReason.Name = "colBlockReason";
            this.colBlockReason.ReadOnly = true;
            // 
            // frmProviderSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 644);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmProviderSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Provider Profile and Availability";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardProfile);
            this.Controls.Add(this.cardWeekly);
            this.Controls.Add(this.cardBlocked);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.cardProfile.ResumeLayout(false);
            this.cardProfile.PerformLayout();
            this.cardWeekly.ResumeLayout(false);
            this.cardWeekly.PerformLayout();
            this.cardBlocked.ResumeLayout(false);
            this.cardBlocked.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeekly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBlocked)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private ClinicSystem.UI.Controls.RoundedPanel cardProfile;
        private ClinicSystem.UI.Controls.RoundedPanel cardWeekly;
        private ClinicSystem.UI.Controls.RoundedPanel cardBlocked;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnSave;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblWeeklyTitle;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colWorking;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewComboBoxColumn colStart;
        private System.Windows.Forms.DataGridViewComboBoxColumn colEnd;
        private System.Windows.Forms.DataGridViewComboBoxColumn colBreakStart;
        private System.Windows.Forms.DataGridViewComboBoxColumn colBreakEnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlot;
        private System.Windows.Forms.DataGridView dgvWeekly;
        private System.Windows.Forms.Label lblBlockedTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBlockReason;
        private System.Windows.Forms.DataGridView dgvBlocked;
        private ClinicSystem.UI.Controls.ModernButton btnAddBlock;
    }
}
