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
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblScheduleTitle = new System.Windows.Forms.Label();
            this.cardWaiting = new ClinicSystem.UI.Controls.RoundedPanel();
            this.dgvWaiting = new System.Windows.Forms.DataGridView();
            this.colWaitPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaitTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblWaitingTitle = new System.Windows.Forms.Label();
            this.tlpRoot.SuspendLayout();
            this.cardSchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.cardWaiting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaiting)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 4;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRoot.Controls.Add(this.statOne, 0, 0);
            this.tlpRoot.Controls.Add(this.statTwo, 1, 0);
            this.tlpRoot.Controls.Add(this.statThree, 2, 0);
            this.tlpRoot.Controls.Add(this.statFour, 3, 0);
            this.tlpRoot.Controls.Add(this.cardSchedule, 0, 1);
            this.tlpRoot.Controls.Add(this.cardWaiting, 3, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1428, 728);
            this.tlpRoot.TabIndex = 0;
            // 
            // statOne
            // 
            this.statOne.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(128)))), ((int)(((byte)(237)))));
            this.statOne.Caption = "Sample data only";
            this.statOne.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statOne.Location = new System.Drawing.Point(0, 0);
            this.statOne.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statOne.Name = "statOne";
            this.statOne.Size = new System.Drawing.Size(341, 110);
            this.statOne.TabIndex = 1;
            this.statOne.Title = "Today\'s Appointments";
            this.statOne.Value = "24";
            // 
            // statTwo
            // 
            this.statTwo.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(178)))), ((int)(((byte)(170)))));
            this.statTwo.Caption = "Sample data only";
            this.statTwo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTwo.Location = new System.Drawing.Point(357, 0);
            this.statTwo.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statTwo.Name = "statTwo";
            this.statTwo.Size = new System.Drawing.Size(341, 110);
            this.statTwo.TabIndex = 2;
            this.statTwo.Title = "Waiting Patients";
            this.statTwo.Value = "3";
            // 
            // statThree
            // 
            this.statThree.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.statThree.Caption = "Sample data only";
            this.statThree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statThree.Location = new System.Drawing.Point(714, 0);
            this.statThree.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.statThree.Name = "statThree";
            this.statThree.Size = new System.Drawing.Size(341, 110);
            this.statThree.TabIndex = 3;
            this.statThree.Title = "Completed Today";
            this.statThree.Value = "11";
            // 
            // statFour
            // 
            this.statFour.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(153)))), ((int)(((byte)(74)))));
            this.statFour.Caption = "Sample data only";
            this.statFour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statFour.Location = new System.Drawing.Point(1071, 0);
            this.statFour.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.statFour.Name = "statFour";
            this.statFour.Size = new System.Drawing.Size(357, 110);
            this.statFour.TabIndex = 4;
            this.statFour.Title = "Cancelled / No Show";
            this.statFour.Value = "2";
            // 
            // cardSchedule
            // 
            this.cardSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardSchedule.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.tlpRoot.SetColumnSpan(this.cardSchedule, 3);
            this.cardSchedule.Controls.Add(this.dgvSchedule);
            this.cardSchedule.Controls.Add(this.lblScheduleTitle);
            this.cardSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSchedule.Location = new System.Drawing.Point(0, 126);
            this.cardSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.cardSchedule.Name = "cardSchedule";
            this.cardSchedule.Padding = new System.Windows.Forms.Padding(20);
            this.cardSchedule.Size = new System.Drawing.Size(1055, 602);
            this.cardSchedule.TabIndex = 5;
            // 
            // dgvSchedule
            // 
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AllowUserToDeleteRows = false;
            this.dgvSchedule.AllowUserToResizeRows = false;
            this.dgvSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.ColumnHeadersHeight = 29;
            this.dgvSchedule.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colPatient,
            this.colProvider,
            this.colStatus});
            this.dgvSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedule.Location = new System.Drawing.Point(20, 52);
            this.dgvSchedule.MultiSelect = false;
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersWidth = 51;
            this.dgvSchedule.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvSchedule.Size = new System.Drawing.Size(1015, 530);
            this.dgvSchedule.TabIndex = 7;
            // 
            // colTime
            // 
            this.colTime.FillWeight = 60F;
            this.colTime.HeaderText = "Start";
            this.colTime.MinimumWidth = 6;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 110F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colProvider
            // 
            this.colProvider.HeaderText = "Provider";
            this.colProvider.MinimumWidth = 6;
            this.colProvider.Name = "colProvider";
            this.colProvider.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // lblScheduleTitle
            // 
            this.lblScheduleTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblScheduleTitle.Location = new System.Drawing.Point(20, 20);
            this.lblScheduleTitle.Name = "lblScheduleTitle";
            this.lblScheduleTitle.Size = new System.Drawing.Size(1015, 32);
            this.lblScheduleTitle.TabIndex = 8;
            this.lblScheduleTitle.Tag = "cardtitle";
            this.lblScheduleTitle.Text = "Today\'s Schedule";
            // 
            // cardWaiting
            // 
            this.cardWaiting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardWaiting.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardWaiting.Controls.Add(this.dgvWaiting);
            this.cardWaiting.Controls.Add(this.lblWaitingTitle);
            this.cardWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardWaiting.Location = new System.Drawing.Point(1071, 126);
            this.cardWaiting.Margin = new System.Windows.Forms.Padding(0);
            this.cardWaiting.Name = "cardWaiting";
            this.cardWaiting.Padding = new System.Windows.Forms.Padding(20);
            this.cardWaiting.Size = new System.Drawing.Size(357, 602);
            this.cardWaiting.TabIndex = 6;
            // 
            // dgvWaiting
            // 
            this.dgvWaiting.AllowUserToAddRows = false;
            this.dgvWaiting.AllowUserToDeleteRows = false;
            this.dgvWaiting.AllowUserToResizeRows = false;
            this.dgvWaiting.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWaiting.ColumnHeadersHeight = 29;
            this.dgvWaiting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWaitPatient,
            this.colWaitTime});
            this.dgvWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWaiting.Location = new System.Drawing.Point(20, 52);
            this.dgvWaiting.MultiSelect = false;
            this.dgvWaiting.Name = "dgvWaiting";
            this.dgvWaiting.ReadOnly = true;
            this.dgvWaiting.RowHeadersWidth = 51;
            this.dgvWaiting.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvWaiting.Size = new System.Drawing.Size(317, 530);
            this.dgvWaiting.TabIndex = 9;
            // 
            // colWaitPatient
            // 
            this.colWaitPatient.FillWeight = 60F;
            this.colWaitPatient.HeaderText = "Patient";
            this.colWaitPatient.MinimumWidth = 6;
            this.colWaitPatient.Name = "colWaitPatient";
            this.colWaitPatient.ReadOnly = true;
            // 
            // colWaitTime
            // 
            this.colWaitTime.FillWeight = 40F;
            this.colWaitTime.HeaderText = "Waiting";
            this.colWaitTime.MinimumWidth = 6;
            this.colWaitTime.Name = "colWaitTime";
            this.colWaitTime.ReadOnly = true;
            // 
            // lblWaitingTitle
            // 
            this.lblWaitingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWaitingTitle.Location = new System.Drawing.Point(20, 20);
            this.lblWaitingTitle.Name = "lblWaitingTitle";
            this.lblWaitingTitle.Size = new System.Drawing.Size(317, 32);
            this.lblWaitingTitle.TabIndex = 10;
            this.lblWaitingTitle.Tag = "cardtitle";
            this.lblWaitingTitle.Text = "Waiting Patients";
            // 
            // ucDashboard
            // 
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(1428, 728);
            this.tlpRoot.ResumeLayout(false);
            this.cardSchedule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.cardWaiting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaiting)).EndInit();
            this.ResumeLayout(false);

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
