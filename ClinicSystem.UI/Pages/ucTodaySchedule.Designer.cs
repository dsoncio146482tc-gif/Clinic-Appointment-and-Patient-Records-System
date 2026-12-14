namespace ClinicSystem.UI.Pages
{
    partial class ucTodaySchedule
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
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArrival = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnCheckIn = new ClinicSystem.UI.Controls.ModernButton();
            this.btnNoShow = new ClinicSystem.UI.Controls.ModernButton();
            this.btnStartVisit = new ClinicSystem.UI.Controls.ModernButton();
            this.btnBlockTime = new ClinicSystem.UI.Controls.ModernButton();
            this.lblScheduleTitle = new System.Windows.Forms.Label();
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardQueue = new ClinicSystem.UI.Controls.RoundedPanel();
            this.dgvQueue = new System.Windows.Forms.DataGridView();
            this.colOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQueuePatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaiting = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblQueueHint = new System.Windows.Forms.Label();
            this.lblQueueTitle = new System.Windows.Forms.Label();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.cardQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).BeginInit();
            this.SuspendLayout();
            // 
            // cardGrid
            // 
            this.cardGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardGrid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardGrid.Controls.Add(this.dgvSchedule);
            this.cardGrid.Controls.Add(this.pnlActions);
            this.cardGrid.Controls.Add(this.lblScheduleTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 0);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(16);
            this.cardGrid.Size = new System.Drawing.Size(1112, 728);
            this.cardGrid.TabIndex = 0;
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
            this.colType,
            this.colStatus,
            this.colArrival});
            this.dgvSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedule.Location = new System.Drawing.Point(16, 52);
            this.dgvSchedule.MultiSelect = false;
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersWidth = 51;
            this.dgvSchedule.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvSchedule.Size = new System.Drawing.Size(1080, 608);
            this.dgvSchedule.TabIndex = 3;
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
            // colType
            // 
            this.colType.FillWeight = 90F;
            this.colType.HeaderText = "Type";
            this.colType.MinimumWidth = 6;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colArrival
            // 
            this.colArrival.FillWeight = 80F;
            this.colArrival.HeaderText = "Check-in";
            this.colArrival.MinimumWidth = 6;
            this.colArrival.Name = "colArrival";
            this.colArrival.ReadOnly = true;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnCheckIn);
            this.pnlActions.Controls.Add(this.btnNoShow);
            this.pnlActions.Controls.Add(this.btnStartVisit);
            this.pnlActions.Controls.Add(this.btnBlockTime);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(16, 660);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1080, 52);
            this.pnlActions.TabIndex = 4;
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckIn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCheckIn.Location = new System.Drawing.Point(0, 8);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(120, 36);
            this.btnCheckIn.TabIndex = 6;
            this.btnCheckIn.Text = "Check In";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // btnNoShow
            // 
            this.btnNoShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNoShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNoShow.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNoShow.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnNoShow.Location = new System.Drawing.Point(130, 8);
            this.btnNoShow.Name = "btnNoShow";
            this.btnNoShow.Size = new System.Drawing.Size(140, 36);
            this.btnNoShow.TabIndex = 7;
            this.btnNoShow.Text = "Record No-show";
            this.btnNoShow.UseVisualStyleBackColor = false;
            this.btnNoShow.Click += new System.EventHandler(this.btnNoShow_Click);
            // 
            // btnStartVisit
            // 
            this.btnStartVisit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartVisit.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnStartVisit.Location = new System.Drawing.Point(0, 8);
            this.btnStartVisit.Name = "btnStartVisit";
            this.btnStartVisit.Size = new System.Drawing.Size(140, 36);
            this.btnStartVisit.TabIndex = 8;
            this.btnStartVisit.Text = "Start Visit";
            this.btnStartVisit.UseVisualStyleBackColor = false;
            this.btnStartVisit.Click += new System.EventHandler(this.btnStartVisit_Click);
            // 
            // btnBlockTime
            // 
            this.btnBlockTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBlockTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlockTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnBlockTime.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnBlockTime.Location = new System.Drawing.Point(150, 8);
            this.btnBlockTime.Name = "btnBlockTime";
            this.btnBlockTime.Size = new System.Drawing.Size(150, 36);
            this.btnBlockTime.TabIndex = 9;
            this.btnBlockTime.Text = "Block My Time";
            this.btnBlockTime.UseVisualStyleBackColor = false;
            this.btnBlockTime.Click += new System.EventHandler(this.btnBlockTime_Click);
            // 
            // lblScheduleTitle
            // 
            this.lblScheduleTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblScheduleTitle.Location = new System.Drawing.Point(16, 16);
            this.lblScheduleTitle.Name = "lblScheduleTitle";
            this.lblScheduleTitle.Size = new System.Drawing.Size(1080, 36);
            this.lblScheduleTitle.TabIndex = 5;
            this.lblScheduleTitle.Tag = "cardtitle";
            this.lblScheduleTitle.Text = "Today\'s Schedule";
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapV.Location = new System.Drawing.Point(1112, 0);
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 728);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardQueue
            // 
            this.cardQueue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardQueue.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardQueue.Controls.Add(this.dgvQueue);
            this.cardQueue.Controls.Add(this.lblQueueHint);
            this.cardQueue.Controls.Add(this.lblQueueTitle);
            this.cardQueue.Dock = System.Windows.Forms.DockStyle.Right;
            this.cardQueue.Location = new System.Drawing.Point(1128, 0);
            this.cardQueue.Name = "cardQueue";
            this.cardQueue.Padding = new System.Windows.Forms.Padding(16);
            this.cardQueue.Size = new System.Drawing.Size(300, 728);
            this.cardQueue.TabIndex = 2;
            // 
            // dgvQueue
            // 
            this.dgvQueue.AllowUserToAddRows = false;
            this.dgvQueue.AllowUserToDeleteRows = false;
            this.dgvQueue.AllowUserToResizeRows = false;
            this.dgvQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQueue.ColumnHeadersHeight = 29;
            this.dgvQueue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrder,
            this.colQueuePatient,
            this.colWaiting});
            this.dgvQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvQueue.Location = new System.Drawing.Point(16, 90);
            this.dgvQueue.MultiSelect = false;
            this.dgvQueue.Name = "dgvQueue";
            this.dgvQueue.ReadOnly = true;
            this.dgvQueue.RowHeadersWidth = 51;
            this.dgvQueue.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvQueue.Size = new System.Drawing.Size(268, 622);
            this.dgvQueue.TabIndex = 10;
            // 
            // colOrder
            // 
            this.colOrder.FillWeight = 20F;
            this.colOrder.HeaderText = "#";
            this.colOrder.MinimumWidth = 6;
            this.colOrder.Name = "colOrder";
            this.colOrder.ReadOnly = true;
            // 
            // colQueuePatient
            // 
            this.colQueuePatient.FillWeight = 70F;
            this.colQueuePatient.HeaderText = "Patient";
            this.colQueuePatient.MinimumWidth = 6;
            this.colQueuePatient.Name = "colQueuePatient";
            this.colQueuePatient.ReadOnly = true;
            // 
            // colWaiting
            // 
            this.colWaiting.FillWeight = 40F;
            this.colWaiting.HeaderText = "Waiting";
            this.colWaiting.MinimumWidth = 6;
            this.colWaiting.Name = "colWaiting";
            this.colWaiting.ReadOnly = true;
            // 
            // lblQueueHint
            // 
            this.lblQueueHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQueueHint.Location = new System.Drawing.Point(16, 52);
            this.lblQueueHint.Name = "lblQueueHint";
            this.lblQueueHint.Size = new System.Drawing.Size(268, 38);
            this.lblQueueHint.TabIndex = 11;
            this.lblQueueHint.Tag = "muted";
            this.lblQueueHint.Text = "Checked-in patients, in order of arrival.";
            // 
            // lblQueueTitle
            // 
            this.lblQueueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQueueTitle.Location = new System.Drawing.Point(16, 16);
            this.lblQueueTitle.Name = "lblQueueTitle";
            this.lblQueueTitle.Size = new System.Drawing.Size(268, 36);
            this.lblQueueTitle.TabIndex = 12;
            this.lblQueueTitle.Tag = "cardtitle";
            this.lblQueueTitle.Text = "Waiting Queue";
            // 
            // ucTodaySchedule
            // 
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardQueue);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucTodaySchedule";
            this.Size = new System.Drawing.Size(1428, 728);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.cardQueue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.Panel pnlGapV;
        private ClinicSystem.UI.Controls.RoundedPanel cardQueue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrival;
        private System.Windows.Forms.DataGridView dgvSchedule;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Label lblScheduleTitle;
        private ClinicSystem.UI.Controls.ModernButton btnCheckIn;
        private ClinicSystem.UI.Controls.ModernButton btnNoShow;
        private ClinicSystem.UI.Controls.ModernButton btnStartVisit;
        private ClinicSystem.UI.Controls.ModernButton btnBlockTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQueuePatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaiting;
        private System.Windows.Forms.DataGridView dgvQueue;
        private System.Windows.Forms.Label lblQueueHint;
        private System.Windows.Forms.Label lblQueueTitle;
    }
}
