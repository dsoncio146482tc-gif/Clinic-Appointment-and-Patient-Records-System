namespace ClinicSystem.UI.Pages
{
    partial class ucReports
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
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.statTotal = new ClinicSystem.UI.Controls.StatCard();
            this.statMissed = new ClinicSystem.UI.Controls.StatCard();
            this.statBilling = new ClinicSystem.UI.Controls.StatCard();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblProvider = new System.Windows.Forms.Label();
            this.cmbProvider = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnView = new ClinicSystem.UI.Controls.ModernButton();
            this.btnPrint = new ClinicSystem.UI.Controls.ModernButton();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.tlpStats.SuspendLayout();
            this.cardToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardGrid
            // 
            this.cardGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardGrid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardGrid.Controls.Add(this.dgvReport);
            this.cardGrid.Controls.Add(this.lblResultTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 246);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(16);
            this.cardGrid.Size = new System.Drawing.Size(1428, 383);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.ColumnHeadersHeight = 29;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colProvider,
            this.colStatus,
            this.colCount});
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(16, 52);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersWidth = 51;
            this.dgvReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReport.Size = new System.Drawing.Size(1396, 315);
            this.dgvReport.TabIndex = 5;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 60F;
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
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
            // colCount
            // 
            this.colCount.FillWeight = 40F;
            this.colCount.HeaderText = "Count";
            this.colCount.MinimumWidth = 6;
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResultTitle.Location = new System.Drawing.Point(16, 16);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(1396, 36);
            this.lblResultTitle.TabIndex = 6;
            this.lblResultTitle.Tag = "cardtitle";
            this.lblResultTitle.Text = "Daily schedule";
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 230);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(1428, 16);
            this.pnlGap2.TabIndex = 1;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 3;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpStats.Controls.Add(this.statTotal, 0, 0);
            this.tlpStats.Controls.Add(this.statMissed, 1, 0);
            this.tlpStats.Controls.Add(this.statBilling, 2, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(0, 104);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1428, 126);
            this.tlpStats.TabIndex = 2;
            // 
            // statTotal
            // 
            this.statTotal.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(128)))), ((int)(((byte)(237)))));
            this.statTotal.Caption = "Sample data only";
            this.statTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTotal.Location = new System.Drawing.Point(0, 0);
            this.statTotal.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.statTotal.Name = "statTotal";
            this.statTotal.Size = new System.Drawing.Size(459, 126);
            this.statTotal.TabIndex = 7;
            this.statTotal.Title = "Appointments in Range";
            this.statTotal.Value = "86";
            // 
            // statMissed
            // 
            this.statMissed.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(153)))), ((int)(((byte)(74)))));
            this.statMissed.Caption = "Sample data only";
            this.statMissed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statMissed.Location = new System.Drawing.Point(475, 0);
            this.statMissed.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.statMissed.Name = "statMissed";
            this.statMissed.Size = new System.Drawing.Size(459, 126);
            this.statMissed.TabIndex = 8;
            this.statMissed.Title = "Cancellations / No Shows";
            this.statMissed.Value = "9";
            // 
            // statBilling
            // 
            this.statBilling.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.statBilling.Caption = "Sample data only";
            this.statBilling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statBilling.Location = new System.Drawing.Point(950, 0);
            this.statBilling.Margin = new System.Windows.Forms.Padding(0);
            this.statBilling.Name = "statBilling";
            this.statBilling.Size = new System.Drawing.Size(478, 126);
            this.statBilling.TabIndex = 9;
            this.statBilling.Title = "Billing Total";
            this.statBilling.Value = "₱48,500";
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 88);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(1428, 16);
            this.pnlGap1.TabIndex = 3;
            // 
            // cardToolbar
            // 
            this.cardToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardToolbar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardToolbar.Controls.Add(this.lblReportType);
            this.cardToolbar.Controls.Add(this.cmbReportType);
            this.cardToolbar.Controls.Add(this.lblProvider);
            this.cardToolbar.Controls.Add(this.cmbProvider);
            this.cardToolbar.Controls.Add(this.lblFrom);
            this.cardToolbar.Controls.Add(this.dtpFrom);
            this.cardToolbar.Controls.Add(this.lblTo);
            this.cardToolbar.Controls.Add(this.dtpTo);
            this.cardToolbar.Controls.Add(this.btnView);
            this.cardToolbar.Controls.Add(this.btnPrint);
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Location = new System.Drawing.Point(0, 0);
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Padding = new System.Windows.Forms.Padding(16);
            this.cardToolbar.Size = new System.Drawing.Size(1428, 88);
            this.cardToolbar.TabIndex = 4;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Location = new System.Drawing.Point(16, 10);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(61, 23);
            this.lblReportType.TabIndex = 10;
            this.lblReportType.Tag = "muted";
            this.lblReportType.Text = "Report";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Items.AddRange(new object[] {
            "Daily schedule"});
            this.cmbReportType.Location = new System.Drawing.Point(16, 32);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(180, 31);
            this.cmbReportType.TabIndex = 11;
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = true;
            this.lblProvider.Location = new System.Drawing.Point(206, 10);
            this.lblProvider.Name = "lblProvider";
            this.lblProvider.Size = new System.Drawing.Size(73, 23);
            this.lblProvider.TabIndex = 12;
            this.lblProvider.Tag = "muted";
            this.lblProvider.Text = "Provider";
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
            this.cmbProvider.Location = new System.Drawing.Point(206, 32);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(140, 31);
            this.cmbProvider.TabIndex = 13;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(358, 10);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(49, 23);
            this.lblFrom.TabIndex = 14;
            this.lblFrom.Tag = "muted";
            this.lblFrom.Text = "From";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(358, 32);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(104, 30);
            this.dtpFrom.TabIndex = 15;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(472, 10);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(27, 23);
            this.lblTo.TabIndex = 16;
            this.lblTo.Tag = "muted";
            this.lblTo.Text = "To";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(472, 32);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(104, 30);
            this.dtpTo.TabIndex = 17;
            // 
            // btnView
            // 
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnView.Location = new System.Drawing.Point(1228, 24);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(96, 38);
            this.btnView.TabIndex = 18;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrint.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnPrint.Location = new System.Drawing.Point(1332, 24);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(80, 38);
            this.btnPrint.TabIndex = 19;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // ucReports
            // 
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.cardToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucReports";
            this.Size = new System.Drawing.Size(1428, 629);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.tlpStats.ResumeLayout(false);
            this.cardToolbar.ResumeLayout(false);
            this.cardToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlGap1;
        private ClinicSystem.UI.Controls.RoundedPanel cardToolbar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblResultTitle;
        private ClinicSystem.UI.Controls.StatCard statTotal;
        private ClinicSystem.UI.Controls.StatCard statMissed;
        private ClinicSystem.UI.Controls.StatCard statBilling;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblProvider;
        private System.Windows.Forms.ComboBox cmbProvider;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private ClinicSystem.UI.Controls.ModernButton btnView;
        private ClinicSystem.UI.Controls.ModernButton btnPrint;
    }
}
