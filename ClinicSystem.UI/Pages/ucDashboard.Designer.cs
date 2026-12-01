namespace ClinicSystem.UI.Pages
{
    partial class ucDashboard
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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.statOne = new ClinicSystem.UI.Controls.StatCard();
            this.statTwo = new ClinicSystem.UI.Controls.StatCard();
            this.statThree = new ClinicSystem.UI.Controls.StatCard();
            this.statFour = new ClinicSystem.UI.Controls.StatCard();
            this.cardSchedule = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardWaiting = new ClinicSystem.UI.Controls.RoundedPanel();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.lblScheduleTitle = new System.Windows.Forms.Label();
            this.colWaitPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaitTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWaiting = new System.Windows.Forms.DataGridView();
            this.lblWaitingTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaiting)).BeginInit();
            this.tlpRoot.SuspendLayout();
            this.cardSchedule.SuspendLayout();
            this.cardWaiting.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.ColumnCount = 4;
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Size = new System.Drawing.Size(960, 600);
            this.tlpRoot.TabIndex = 0;
            this.tlpRoot.Controls.Add(this.statOne, 0, 0);
            this.tlpRoot.Controls.Add(this.statTwo, 1, 0);
            this.tlpRoot.Controls.Add(this.statThree, 2, 0);
            this.tlpRoot.Controls.Add(this.statFour, 3, 0);
            this.tlpRoot.Controls.Add(this.cardSchedule, 0, 1);
            this.tlpRoot.Controls.Add(this.cardWaiting, 3, 1);
            // 
            // statOne
            // 
            this.statOne.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statOne.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statOne.AccentColor = System.Drawing.Color.FromArgb(47, 128, 237);
            this.statOne.Caption = "Sample data only";
            this.statOne.Title = "Today's Appointments";
            this.statOne.Value = "24";
            this.statOne.Name = "statOne";
            this.statOne.TabIndex = 1;
            // 
            // statTwo
            // 
            this.statTwo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTwo.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statTwo.AccentColor = System.Drawing.Color.FromArgb(32, 178, 170);
            this.statTwo.Caption = "Sample data only";
            this.statTwo.Title = "Waiting Patients";
            this.statTwo.Value = "3";
            this.statTwo.Name = "statTwo";
            this.statTwo.TabIndex = 2;
            // 
            // statThree
            // 
            this.statThree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statThree.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statThree.AccentColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.statThree.Caption = "Sample data only";
            this.statThree.Title = "Completed Today";
            this.statThree.Value = "11";
            this.statThree.Name = "statThree";
            this.statThree.TabIndex = 3;
            // 
            // statFour
            // 
            this.statFour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statFour.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.statFour.AccentColor = System.Drawing.Color.FromArgb(242, 153, 74);
            this.statFour.Caption = "Sample data only";
            this.statFour.Title = "Cancelled / No Show";
            this.statFour.Value = "2";
            this.statFour.Name = "statFour";
            this.statFour.TabIndex = 4;
            // 
            // cardSchedule
            // 
            this.cardSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.cardSchedule.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.cardSchedule.Name = "cardSchedule";
            this.cardSchedule.Size = new System.Drawing.Size(700, 420);
            this.cardSchedule.TabIndex = 5;
            this.cardSchedule.Controls.Add(this.dgvSchedule);
            this.cardSchedule.Controls.Add(this.lblScheduleTitle);
            this.tlpRoot.SetColumnSpan(this.cardSchedule, 3);
            // 
            // cardWaiting
            // 
            this.cardWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardWaiting.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cardWaiting.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.cardWaiting.Name = "cardWaiting";
            this.cardWaiting.Size = new System.Drawing.Size(240, 420);
            this.cardWaiting.TabIndex = 6;
            this.cardWaiting.Controls.Add(this.dgvWaiting);
            this.cardWaiting.Controls.Add(this.lblWaitingTitle);
            // 
            // dgvSchedule
            // 
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AllowUserToDeleteRows = false;
            this.dgvSchedule.AllowUserToResizeRows = false;
            this.dgvSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.MultiSelect = false;
            this.dgvSchedule.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colPatient,
            this.colProvider,
            this.colStatus});
            this.dgvSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.TabIndex = 7;
            // 
            // lblScheduleTitle
            // 
            this.lblScheduleTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblScheduleTitle.Name = "lblScheduleTitle";
            this.lblScheduleTitle.Size = new System.Drawing.Size(500, 32);
            this.lblScheduleTitle.TabIndex = 8;
            this.lblScheduleTitle.Text = "Today's Schedule";
            this.lblScheduleTitle.Tag = "cardtitle";
            // 
            // dgvWaiting
            // 
            this.dgvWaiting.AllowUserToAddRows = false;
            this.dgvWaiting.AllowUserToDeleteRows = false;
            this.dgvWaiting.AllowUserToResizeRows = false;
            this.dgvWaiting.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWaiting.MultiSelect = false;
            this.dgvWaiting.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvWaiting.ReadOnly = true;
            this.dgvWaiting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWaitPatient,
            this.colWaitTime});
            this.dgvWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWaiting.Name = "dgvWaiting";
            this.dgvWaiting.TabIndex = 9;
            // 
            // lblWaitingTitle
            // 
            this.lblWaitingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWaitingTitle.Name = "lblWaitingTitle";
            this.lblWaitingTitle.Size = new System.Drawing.Size(200, 32);
            this.lblWaitingTitle.TabIndex = 10;
            this.lblWaitingTitle.Text = "Waiting Patients";
            this.lblWaitingTitle.Tag = "cardtitle";
            // 
            // colTime
            // 
            this.colTime.FillWeight = 60F;
            this.colTime.HeaderText = "Start";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 110F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colProvider
            // 
            this.colProvider.FillWeight = 100F;
            this.colProvider.HeaderText = "Provider";
            this.colProvider.Name = "colProvider";
            this.colProvider.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colWaitPatient
            // 
            this.colWaitPatient.FillWeight = 60F;
            this.colWaitPatient.HeaderText = "Patient";
            this.colWaitPatient.Name = "colWaitPatient";
            this.colWaitPatient.ReadOnly = true;
            // 
            // colWaitTime
            // 
            this.colWaitTime.FillWeight = 40F;
            this.colWaitTime.HeaderText = "Waiting";
            this.colWaitTime.Name = "colWaitTime";
            this.colWaitTime.ReadOnly = true;
            // 
            // ucDashboard
            // 
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.tlpRoot);
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.cardSchedule.ResumeLayout(false);
            this.cardSchedule.PerformLayout();
            this.cardWaiting.ResumeLayout(false);
            this.cardWaiting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaiting)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private ClinicSystem.UI.Controls.StatCard statOne;
        private ClinicSystem.UI.Controls.StatCard statTwo;
        private ClinicSystem.UI.Controls.StatCard statThree;
        private ClinicSystem.UI.Controls.StatCard statFour;
        private ClinicSystem.UI.Controls.RoundedPanel cardSchedule;
        private ClinicSystem.UI.Controls.RoundedPanel cardWaiting;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvSchedule;
        private System.Windows.Forms.Label lblScheduleTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaitPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaitTime;
        private System.Windows.Forms.DataGridView dgvWaiting;
        private System.Windows.Forms.Label lblWaitingTitle;
    }
}
