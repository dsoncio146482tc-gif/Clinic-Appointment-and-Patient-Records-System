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
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.statTotal = new ClinicSystem.UI.Controls.StatCard();
            this.statMissed = new ClinicSystem.UI.Controls.StatCard();
            this.statBilling = new ClinicSystem.UI.Controls.StatCard();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.cardGrid.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.cardToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardGrid
            // 
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(960, 300);
            this.cardGrid.TabIndex = 0;
            this.cardGrid.Controls.Add(this.dgvReport);
            this.cardGrid.Controls.Add(this.lblResultTitle);
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(960, 16);
            this.pnlGap2.TabIndex = 1;
            // 
            // tlpStats
            // 
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.ColumnCount = 3;
            this.tlpStats.RowCount = 1;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.Size = new System.Drawing.Size(960, 126);
            this.tlpStats.TabIndex = 2;
            this.tlpStats.Controls.Add(this.statTotal, 0, 0);
            this.tlpStats.Controls.Add(this.statMissed, 1, 0);
            this.tlpStats.Controls.Add(this.statBilling, 2, 0);
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(960, 16);
            this.pnlGap1.TabIndex = 3;
            // 
            // cardToolbar
            // 
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Size = new System.Drawing.Size(960, 88);
            this.cardToolbar.TabIndex = 4;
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
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.MultiSelect = false;
            this.dgvReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colProvider,
            this.colStatus,
            this.colCount});
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.TabIndex = 5;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(928, 36);
            this.lblResultTitle.TabIndex = 6;
            this.lblResultTitle.Text = "Daily Appointments by Provider and Status";
            this.lblResultTitle.Tag = "cardtitle";
            // 
            // statTotal
            // 
            this.statTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTotal.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.statTotal.AccentColor = System.Drawing.Color.FromArgb(47, 128, 237);
            this.statTotal.Caption = "Sample data only";
            this.statTotal.Title = "Appointments in Range";
            this.statTotal.Value = "86";
            this.statTotal.Name = "statTotal";
            this.statTotal.TabIndex = 7;
            // 
            // statMissed
            // 
            this.statMissed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statMissed.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.statMissed.AccentColor = System.Drawing.Color.FromArgb(242, 153, 74);
            this.statMissed.Caption = "Sample data only";
            this.statMissed.Title = "Cancellations / No Shows";
            this.statMissed.Value = "9";
            this.statMissed.Name = "statMissed";
            this.statMissed.TabIndex = 8;
            // 
            // statBilling
            // 
            this.statBilling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statBilling.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.statBilling.AccentColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.statBilling.Caption = "Sample data only";
            this.statBilling.Title = "Billing Total";
            this.statBilling.Value = "PHP 48,500";
            this.statBilling.Name = "statBilling";
            this.statBilling.TabIndex = 9;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Location = new System.Drawing.Point(16, 10);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.TabIndex = 10;
            this.lblReportType.Text = "Report";
            this.lblReportType.Tag = "muted";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Items.AddRange(new object[] {
            "Daily appointments",
            "Cancellations and no-shows",
            "Visit counts",
            "Billing totals"});
            this.cmbReportType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbReportType.Location = new System.Drawing.Point(16, 32);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(180, 25);
            this.cmbReportType.TabIndex = 11;
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = true;
            this.lblProvider.Location = new System.Drawing.Point(206, 10);
            this.lblProvider.Name = "lblProvider";
            this.lblProvider.TabIndex = 12;
            this.lblProvider.Text = "Provider";
            this.lblProvider.Tag = "muted";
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
            this.cmbProvider.Location = new System.Drawing.Point(206, 32);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(140, 25);
            this.cmbProvider.TabIndex = 13;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(358, 10);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 14;
            this.lblFrom.Text = "From";
            this.lblFrom.Tag = "muted";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpFrom.Location = new System.Drawing.Point(358, 32);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(104, 25);
            this.dtpFrom.TabIndex = 15;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(472, 10);
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 16;
            this.lblTo.Text = "To";
            this.lblTo.Tag = "muted";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpTo.Location = new System.Drawing.Point(472, 32);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(104, 25);
            this.dtpTo.TabIndex = 17;
            // 
            // btnView
            // 
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.Location = new System.Drawing.Point(760, 24);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(96, 38);
            this.btnView.TabIndex = 18;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.Location = new System.Drawing.Point(864, 24);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(80, 38);
            this.btnPrint.TabIndex = 19;
            this.btnPrint.Text = "Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // colDate
            // 
            this.colDate.FillWeight = 60F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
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
            // colCount
            // 
            this.colCount.FillWeight = 40F;
            this.colCount.HeaderText = "Count";
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            // 
            // ucReports
            // 
            this.Name = "ucReports";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.cardToolbar);
            this.cardGrid.ResumeLayout(false);
            this.cardGrid.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.tlpStats.PerformLayout();
            this.cardToolbar.ResumeLayout(false);
            this.cardToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
