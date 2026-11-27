namespace ClinicSystem.UI.Pages
{
    partial class ucAppointments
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
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnReschedule = new ClinicSystem.UI.Controls.ModernButton();
            this.btnCancelAppt = new ClinicSystem.UI.Controls.ModernButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.cmbProvider = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnNew = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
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
            this.cardGrid.Controls.Add(this.dgvAppointments);
            this.cardGrid.Controls.Add(this.pnlActions);
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AllowUserToResizeRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colTime,
            this.colPatient,
            this.colProvider,
            this.colType,
            this.colStatus});
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.TabIndex = 1;
            // 
            // pnlActions
            // 
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(928, 52);
            this.pnlActions.TabIndex = 2;
            this.pnlActions.Controls.Add(this.btnReschedule);
            this.pnlActions.Controls.Add(this.btnCancelAppt);
            this.pnlActions.Controls.Add(this.lblCount);
            // 
            // btnReschedule
            // 
            this.btnReschedule.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnReschedule.Location = new System.Drawing.Point(0, 8);
            this.btnReschedule.Name = "btnReschedule";
            this.btnReschedule.Size = new System.Drawing.Size(120, 36);
            this.btnReschedule.TabIndex = 3;
            this.btnReschedule.Text = "Reschedule";
            this.btnReschedule.Click += new System.EventHandler(this.btnReschedule_Click);
            // 
            // btnCancelAppt
            // 
            this.btnCancelAppt.Kind = ClinicSystem.UI.Controls.ButtonKind.Danger;
            this.btnCancelAppt.Location = new System.Drawing.Point(130, 8);
            this.btnCancelAppt.Name = "btnCancelAppt";
            this.btnCancelAppt.Size = new System.Drawing.Size(170, 36);
            this.btnCancelAppt.TabIndex = 4;
            this.btnCancelAppt.Text = "Cancel Appointment";
            this.btnCancelAppt.Click += new System.EventHandler(this.btnCancelAppt_Click);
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
            this.cardToolbar.Controls.Add(this.cmbProvider);
            this.cardToolbar.Controls.Add(this.cmbStatus);
            this.cardToolbar.Controls.Add(this.btnNew);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSearch.PlaceholderText = "Search patient or provider";
            this.txtSearch.Location = new System.Drawing.Point(16, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 38);
            this.txtSearch.TabIndex = 8;
            // 
            // cmbProvider
            // 
            this.cmbProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvider.FormattingEnabled = true;
            this.cmbProvider.Items.AddRange(new object[] {
            "All providers",
            "Dr. Sample One",
            "Dr. Sample Two",
            "Dr. Sample Three"});
            this.cmbProvider.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbProvider.Location = new System.Drawing.Point(276, 23);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(150, 25);
            this.cmbProvider.TabIndex = 9;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All statuses",
            "Requested",
            "Confirmed",
            "Checked In",
            "In Progress",
            "Completed",
            "Cancelled",
            "No Show"});
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbStatus.Location = new System.Drawing.Point(436, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(140, 25);
            this.cmbStatus.TabIndex = 10;
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.Location = new System.Drawing.Point(774, 16);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(170, 40);
            this.btnNew.TabIndex = 11;
            this.btnNew.Text = "New Appointment";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // colDate
            // 
            this.colDate.FillWeight = 70F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTime
            // 
            this.colTime.FillWeight = 60F;
            this.colTime.HeaderText = "Time";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 120F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colProvider
            // 
            this.colProvider.FillWeight = 110F;
            this.colProvider.HeaderText = "Provider";
            this.colProvider.Name = "colProvider";
            this.colProvider.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.FillWeight = 110F;
            this.colType.HeaderText = "Appointment Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // ucAppointments
            // 
            this.Name = "ucAppointments";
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel pnlActions;
        private ClinicSystem.UI.Controls.ModernButton btnReschedule;
        private ClinicSystem.UI.Controls.ModernButton btnCancelAppt;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel pnlGap;
        private ClinicSystem.UI.Controls.RoundedPanel cardToolbar;
        private ClinicSystem.UI.Controls.ModernTextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbProvider;
        private System.Windows.Forms.ComboBox cmbStatus;
        private ClinicSystem.UI.Controls.ModernButton btnNew;
    }
}
