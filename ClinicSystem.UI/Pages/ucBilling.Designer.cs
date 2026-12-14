namespace ClinicSystem.UI.Pages
{
    partial class ucBilling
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
            this.cardList = new ClinicSystem.UI.Controls.RoundedPanel();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.colInvoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardInvoice = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblInvTitle = new System.Windows.Forms.Label();
            this.lblInvMeta = new System.Windows.Forms.Label();
            this.lblTotalCap = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblPaidCap = new System.Windows.Forms.Label();
            this.lblPaidVal = new System.Windows.Forms.Label();
            this.lblBalanceCap = new System.Windows.Forms.Label();
            this.lblBalanceVal = new System.Windows.Forms.Label();
            this.lblStatusCap = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.pnlSep = new System.Windows.Forms.Panel();
            this.btnTabCharges = new ClinicSystem.UI.Controls.ModernButton();
            this.btnTabPayments = new ClinicSystem.UI.Controls.ModernButton();
            this.pnlCharges = new System.Windows.Forms.Panel();
            this.dgvCharges = new System.Windows.Forms.DataGridView();
            this.colDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtChargeDesc = new System.Windows.Forms.TextBox();
            this.txtChargeAmount = new System.Windows.Forms.TextBox();
            this.btnAddCharge = new ClinicSystem.UI.Controls.ModernButton();
            this.lblFeeHint = new System.Windows.Forms.Label();
            this.pnlPayments = new System.Windows.Forms.Panel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colPayDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAmountCap = new System.Windows.Forms.Label();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.lblMethodCap = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblPayDateCap = new System.Windows.Forms.Label();
            this.dtpPayDate = new System.Windows.Forms.DateTimePicker();
            this.btnRecordPayment = new ClinicSystem.UI.Controls.ModernButton();
            this.btnPrintReceipt = new ClinicSystem.UI.Controls.ModernButton();
            this.cardList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.cardInvoice.SuspendLayout();
            this.pnlCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCharges)).BeginInit();
            this.pnlPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.SuspendLayout();
            // 
            // cardList
            // 
            this.cardList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardList.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardList.Controls.Add(this.dgvInvoices);
            this.cardList.Controls.Add(this.lblListTitle);
            this.cardList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardList.Location = new System.Drawing.Point(0, 0);
            this.cardList.Name = "cardList";
            this.cardList.Padding = new System.Windows.Forms.Padding(16);
            this.cardList.Size = new System.Drawing.Size(1072, 728);
            this.cardList.TabIndex = 0;
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.AllowUserToDeleteRows = false;
            this.dgvInvoices.AllowUserToResizeRows = false;
            this.dgvInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoices.ColumnHeadersHeight = 29;
            this.dgvInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colInvoice,
            this.colPatient,
            this.colDate,
            this.colTotal,
            this.colPaid,
            this.colBalance,
            this.colStatus});
            this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInvoices.Location = new System.Drawing.Point(16, 52);
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.RowHeadersWidth = 51;
            this.dgvInvoices.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvInvoices.Size = new System.Drawing.Size(1040, 660);
            this.dgvInvoices.TabIndex = 3;
            // 
            // colInvoice
            // 
            this.colInvoice.FillWeight = 85F;
            this.colInvoice.HeaderText = "Invoice";
            this.colInvoice.MinimumWidth = 6;
            this.colInvoice.Name = "colInvoice";
            this.colInvoice.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 120F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 80F;
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.FillWeight = 90F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.MinimumWidth = 6;
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colPaid
            // 
            this.colPaid.FillWeight = 80F;
            this.colPaid.HeaderText = "Paid";
            this.colPaid.MinimumWidth = 6;
            this.colPaid.Name = "colPaid";
            this.colPaid.ReadOnly = true;
            // 
            // colBalance
            // 
            this.colBalance.FillWeight = 90F;
            this.colBalance.HeaderText = "Balance";
            this.colBalance.MinimumWidth = 6;
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 125F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Location = new System.Drawing.Point(16, 16);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(1040, 36);
            this.lblListTitle.TabIndex = 4;
            this.lblListTitle.Tag = "cardtitle";
            this.lblListTitle.Text = "Invoices";
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapV.Location = new System.Drawing.Point(1072, 0);
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 728);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardInvoice
            // 
            this.cardInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardInvoice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardInvoice.Controls.Add(this.lblInvTitle);
            this.cardInvoice.Controls.Add(this.lblInvMeta);
            this.cardInvoice.Controls.Add(this.lblTotalCap);
            this.cardInvoice.Controls.Add(this.lblTotalVal);
            this.cardInvoice.Controls.Add(this.lblPaidCap);
            this.cardInvoice.Controls.Add(this.lblPaidVal);
            this.cardInvoice.Controls.Add(this.lblBalanceCap);
            this.cardInvoice.Controls.Add(this.lblBalanceVal);
            this.cardInvoice.Controls.Add(this.lblStatusCap);
            this.cardInvoice.Controls.Add(this.lblStatusVal);
            this.cardInvoice.Controls.Add(this.pnlSep);
            this.cardInvoice.Controls.Add(this.btnTabCharges);
            this.cardInvoice.Controls.Add(this.btnTabPayments);
            this.cardInvoice.Controls.Add(this.pnlCharges);
            this.cardInvoice.Controls.Add(this.pnlPayments);
            this.cardInvoice.Controls.Add(this.btnPrintReceipt);
            this.cardInvoice.Dock = System.Windows.Forms.DockStyle.Right;
            this.cardInvoice.Location = new System.Drawing.Point(1088, 0);
            this.cardInvoice.Name = "cardInvoice";
            this.cardInvoice.Padding = new System.Windows.Forms.Padding(16);
            this.cardInvoice.Size = new System.Drawing.Size(340, 728);
            this.cardInvoice.TabIndex = 2;
            // 
            // lblInvTitle
            // 
            this.lblInvTitle.AutoSize = true;
            this.lblInvTitle.Location = new System.Drawing.Point(16, 14);
            this.lblInvTitle.Name = "lblInvTitle";
            this.lblInvTitle.Size = new System.Drawing.Size(82, 23);
            this.lblInvTitle.TabIndex = 5;
            this.lblInvTitle.Tag = "cardtitle";
            this.lblInvTitle.Text = "INV-0001";
            // 
            // lblInvMeta
            // 
            this.lblInvMeta.AutoSize = true;
            this.lblInvMeta.Location = new System.Drawing.Point(16, 42);
            this.lblInvMeta.Name = "lblInvMeta";
            this.lblInvMeta.Size = new System.Drawing.Size(121, 23);
            this.lblInvMeta.TabIndex = 6;
            this.lblInvMeta.Tag = "muted";
            this.lblInvMeta.Text = "Patient  |  date";
            // 
            // lblTotalCap
            // 
            this.lblTotalCap.AutoSize = true;
            this.lblTotalCap.Location = new System.Drawing.Point(16, 72);
            this.lblTotalCap.Name = "lblTotalCap";
            this.lblTotalCap.Size = new System.Drawing.Size(46, 23);
            this.lblTotalCap.TabIndex = 7;
            this.lblTotalCap.Tag = "muted";
            this.lblTotalCap.Text = "Total";
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalVal.Location = new System.Drawing.Point(164, 70);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Size = new System.Drawing.Size(160, 22);
            this.lblTotalVal.TabIndex = 8;
            this.lblTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPaidCap
            // 
            this.lblPaidCap.AutoSize = true;
            this.lblPaidCap.Location = new System.Drawing.Point(16, 96);
            this.lblPaidCap.Name = "lblPaidCap";
            this.lblPaidCap.Size = new System.Drawing.Size(42, 23);
            this.lblPaidCap.TabIndex = 9;
            this.lblPaidCap.Tag = "muted";
            this.lblPaidCap.Text = "Paid";
            // 
            // lblPaidVal
            // 
            this.lblPaidVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPaidVal.Location = new System.Drawing.Point(164, 94);
            this.lblPaidVal.Name = "lblPaidVal";
            this.lblPaidVal.Size = new System.Drawing.Size(160, 22);
            this.lblPaidVal.TabIndex = 10;
            this.lblPaidVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBalanceCap
            // 
            this.lblBalanceCap.AutoSize = true;
            this.lblBalanceCap.Location = new System.Drawing.Point(16, 120);
            this.lblBalanceCap.Name = "lblBalanceCap";
            this.lblBalanceCap.Size = new System.Drawing.Size(69, 23);
            this.lblBalanceCap.TabIndex = 11;
            this.lblBalanceCap.Tag = "muted";
            this.lblBalanceCap.Text = "Balance";
            // 
            // lblBalanceVal
            // 
            this.lblBalanceVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBalanceVal.Location = new System.Drawing.Point(164, 118);
            this.lblBalanceVal.Name = "lblBalanceVal";
            this.lblBalanceVal.Size = new System.Drawing.Size(160, 22);
            this.lblBalanceVal.TabIndex = 12;
            this.lblBalanceVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatusCap
            // 
            this.lblStatusCap.AutoSize = true;
            this.lblStatusCap.Location = new System.Drawing.Point(16, 144);
            this.lblStatusCap.Name = "lblStatusCap";
            this.lblStatusCap.Size = new System.Drawing.Size(56, 23);
            this.lblStatusCap.TabIndex = 13;
            this.lblStatusCap.Tag = "muted";
            this.lblStatusCap.Text = "Status";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusVal.Location = new System.Drawing.Point(164, 142);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.Size = new System.Drawing.Size(160, 22);
            this.lblStatusVal.TabIndex = 14;
            this.lblStatusVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlSep
            // 
            this.pnlSep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlSep.Location = new System.Drawing.Point(16, 176);
            this.pnlSep.Name = "pnlSep";
            this.pnlSep.Size = new System.Drawing.Size(308, 1);
            this.pnlSep.TabIndex = 15;
            // 
            // btnTabCharges
            // 
            this.btnTabCharges.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabCharges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabCharges.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTabCharges.Location = new System.Drawing.Point(16, 186);
            this.btnTabCharges.Name = "btnTabCharges";
            this.btnTabCharges.Size = new System.Drawing.Size(150, 32);
            this.btnTabCharges.TabIndex = 16;
            this.btnTabCharges.Text = "Charges";
            this.btnTabCharges.UseVisualStyleBackColor = false;
            this.btnTabCharges.Click += new System.EventHandler(this.btnTabCharges_Click);
            // 
            // btnTabPayments
            // 
            this.btnTabPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabPayments.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTabPayments.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnTabPayments.Location = new System.Drawing.Point(174, 186);
            this.btnTabPayments.Name = "btnTabPayments";
            this.btnTabPayments.Size = new System.Drawing.Size(150, 32);
            this.btnTabPayments.TabIndex = 17;
            this.btnTabPayments.Text = "Payments";
            this.btnTabPayments.UseVisualStyleBackColor = false;
            this.btnTabPayments.Click += new System.EventHandler(this.btnTabPayments_Click);
            // 
            // pnlCharges
            // 
            this.pnlCharges.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCharges.Controls.Add(this.dgvCharges);
            this.pnlCharges.Controls.Add(this.txtChargeDesc);
            this.pnlCharges.Controls.Add(this.txtChargeAmount);
            this.pnlCharges.Controls.Add(this.btnAddCharge);
            this.pnlCharges.Controls.Add(this.lblFeeHint);
            this.pnlCharges.Location = new System.Drawing.Point(16, 228);
            this.pnlCharges.Name = "pnlCharges";
            this.pnlCharges.Size = new System.Drawing.Size(308, 224);
            this.pnlCharges.TabIndex = 18;
            // 
            // dgvCharges
            // 
            this.dgvCharges.AllowUserToAddRows = false;
            this.dgvCharges.AllowUserToDeleteRows = false;
            this.dgvCharges.AllowUserToResizeRows = false;
            this.dgvCharges.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCharges.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCharges.ColumnHeadersHeight = 29;
            this.dgvCharges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDesc,
            this.colAmount});
            this.dgvCharges.Location = new System.Drawing.Point(0, 0);
            this.dgvCharges.MultiSelect = false;
            this.dgvCharges.Name = "dgvCharges";
            this.dgvCharges.ReadOnly = true;
            this.dgvCharges.RowHeadersWidth = 51;
            this.dgvCharges.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvCharges.Size = new System.Drawing.Size(308, 120);
            this.dgvCharges.TabIndex = 21;
            // 
            // colDesc
            // 
            this.colDesc.FillWeight = 70F;
            this.colDesc.HeaderText = "Description";
            this.colDesc.MinimumWidth = 6;
            this.colDesc.Name = "colDesc";
            this.colDesc.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.FillWeight = 30F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.MinimumWidth = 6;
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // txtChargeDesc
            // 
            this.txtChargeDesc.Location = new System.Drawing.Point(0, 132);
            this.txtChargeDesc.Name = "txtChargeDesc";
            this.txtChargeDesc.Size = new System.Drawing.Size(176, 30);
            this.txtChargeDesc.TabIndex = 22;
            // 
            // txtChargeAmount
            // 
            this.txtChargeAmount.Location = new System.Drawing.Point(184, 132);
            this.txtChargeAmount.Name = "txtChargeAmount";
            this.txtChargeAmount.Size = new System.Drawing.Size(68, 30);
            this.txtChargeAmount.TabIndex = 23;
            // 
            // btnAddCharge
            // 
            this.btnAddCharge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCharge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCharge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCharge.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddCharge.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddCharge.Location = new System.Drawing.Point(260, 130);
            this.btnAddCharge.Name = "btnAddCharge";
            this.btnAddCharge.Size = new System.Drawing.Size(48, 30);
            this.btnAddCharge.TabIndex = 24;
            this.btnAddCharge.Text = "Add";
            this.btnAddCharge.UseVisualStyleBackColor = false;
            this.btnAddCharge.Click += new System.EventHandler(this.btnAddCharge_Click);
            // 
            // lblFeeHint
            // 
            this.lblFeeHint.AutoSize = true;
            this.lblFeeHint.Location = new System.Drawing.Point(0, 170);
            this.lblFeeHint.Name = "lblFeeHint";
            this.lblFeeHint.Size = new System.Drawing.Size(307, 23);
            this.lblFeeHint.TabIndex = 25;
            this.lblFeeHint.Tag = "muted";
            this.lblFeeHint.Text = "Default fee for the appointment type: -";
            // 
            // pnlPayments
            // 
            this.pnlPayments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPayments.Controls.Add(this.dgvPayments);
            this.pnlPayments.Controls.Add(this.lblAmountCap);
            this.pnlPayments.Controls.Add(this.txtPayAmount);
            this.pnlPayments.Controls.Add(this.lblMethodCap);
            this.pnlPayments.Controls.Add(this.cmbMethod);
            this.pnlPayments.Controls.Add(this.lblPayDateCap);
            this.pnlPayments.Controls.Add(this.dtpPayDate);
            this.pnlPayments.Controls.Add(this.btnRecordPayment);
            this.pnlPayments.Location = new System.Drawing.Point(16, 228);
            this.pnlPayments.Name = "pnlPayments";
            this.pnlPayments.Size = new System.Drawing.Size(308, 224);
            this.pnlPayments.TabIndex = 19;
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.AllowUserToResizeRows = false;
            this.dgvPayments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.ColumnHeadersHeight = 29;
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPayDate,
            this.colPayAmount,
            this.colPayMethod,
            this.colPayBy});
            this.dgvPayments.Location = new System.Drawing.Point(0, 0);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersWidth = 51;
            this.dgvPayments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvPayments.Size = new System.Drawing.Size(308, 86);
            this.dgvPayments.TabIndex = 26;
            // 
            // colPayDate
            // 
            this.colPayDate.FillWeight = 34F;
            this.colPayDate.HeaderText = "Date";
            this.colPayDate.MinimumWidth = 6;
            this.colPayDate.Name = "colPayDate";
            this.colPayDate.ReadOnly = true;
            // 
            // colPayAmount
            // 
            this.colPayAmount.FillWeight = 32F;
            this.colPayAmount.HeaderText = "Amount";
            this.colPayAmount.MinimumWidth = 6;
            this.colPayAmount.Name = "colPayAmount";
            this.colPayAmount.ReadOnly = true;
            // 
            // colPayMethod
            // 
            this.colPayMethod.FillWeight = 22F;
            this.colPayMethod.HeaderText = "Method";
            this.colPayMethod.MinimumWidth = 6;
            this.colPayMethod.Name = "colPayMethod";
            this.colPayMethod.ReadOnly = true;
            // 
            // colPayBy
            // 
            this.colPayBy.FillWeight = 40F;
            this.colPayBy.HeaderText = "Received by";
            this.colPayBy.MinimumWidth = 6;
            this.colPayBy.Name = "colPayBy";
            this.colPayBy.ReadOnly = true;
            // 
            // lblAmountCap
            // 
            this.lblAmountCap.AutoSize = true;
            this.lblAmountCap.Location = new System.Drawing.Point(0, 98);
            this.lblAmountCap.Name = "lblAmountCap";
            this.lblAmountCap.Size = new System.Drawing.Size(72, 23);
            this.lblAmountCap.TabIndex = 27;
            this.lblAmountCap.Tag = "muted";
            this.lblAmountCap.Text = "Amount";
            // 
            // txtPayAmount
            // 
            this.txtPayAmount.Location = new System.Drawing.Point(0, 116);
            this.txtPayAmount.Name = "txtPayAmount";
            this.txtPayAmount.Size = new System.Drawing.Size(100, 30);
            this.txtPayAmount.TabIndex = 28;
            // 
            // lblMethodCap
            // 
            this.lblMethodCap.AutoSize = true;
            this.lblMethodCap.Location = new System.Drawing.Point(112, 98);
            this.lblMethodCap.Name = "lblMethodCap";
            this.lblMethodCap.Size = new System.Drawing.Size(70, 23);
            this.lblMethodCap.TabIndex = 29;
            this.lblMethodCap.Tag = "muted";
            this.lblMethodCap.Text = "Method";
            // 
            // cmbMethod
            // 
            this.cmbMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "E-wallet",
            "Bank transfer"});
            this.cmbMethod.Location = new System.Drawing.Point(112, 116);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(196, 31);
            this.cmbMethod.TabIndex = 30;
            // 
            // lblPayDateCap
            // 
            this.lblPayDateCap.AutoSize = true;
            this.lblPayDateCap.Location = new System.Drawing.Point(0, 152);
            this.lblPayDateCap.Name = "lblPayDateCap";
            this.lblPayDateCap.Size = new System.Drawing.Size(115, 23);
            this.lblPayDateCap.TabIndex = 31;
            this.lblPayDateCap.Tag = "muted";
            this.lblPayDateCap.Text = "Payment date";
            // 
            // dtpPayDate
            // 
            this.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPayDate.Location = new System.Drawing.Point(0, 170);
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.Size = new System.Drawing.Size(130, 30);
            this.dtpPayDate.TabIndex = 32;
            // 
            // btnRecordPayment
            // 
            this.btnRecordPayment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecordPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecordPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPayment.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRecordPayment.Location = new System.Drawing.Point(142, 162);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(166, 38);
            this.btnRecordPayment.TabIndex = 33;
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.UseVisualStyleBackColor = false;
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReceipt.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrintReceipt.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnPrintReceipt.Location = new System.Drawing.Point(16, 462);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(308, 38);
            this.btnPrintReceipt.TabIndex = 20;
            this.btnPrintReceipt.Text = "Print Receipt";
            this.btnPrintReceipt.UseVisualStyleBackColor = false;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            // 
            // ucBilling
            // 
            this.Controls.Add(this.cardList);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardInvoice);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucBilling";
            this.Size = new System.Drawing.Size(1428, 728);
            this.cardList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.cardInvoice.ResumeLayout(false);
            this.cardInvoice.PerformLayout();
            this.pnlCharges.ResumeLayout(false);
            this.pnlCharges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCharges)).EndInit();
            this.pnlPayments.ResumeLayout(false);
            this.pnlPayments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardList;
        private System.Windows.Forms.Panel pnlGapV;
        private ClinicSystem.UI.Controls.RoundedPanel cardInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblInvTitle;
        private System.Windows.Forms.Label lblInvMeta;
        private System.Windows.Forms.Label lblTotalCap;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblPaidCap;
        private System.Windows.Forms.Label lblPaidVal;
        private System.Windows.Forms.Label lblBalanceCap;
        private System.Windows.Forms.Label lblBalanceVal;
        private System.Windows.Forms.Label lblStatusCap;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Panel pnlSep;
        private ClinicSystem.UI.Controls.ModernButton btnTabCharges;
        private ClinicSystem.UI.Controls.ModernButton btnTabPayments;
        private System.Windows.Forms.Panel pnlCharges;
        private System.Windows.Forms.Panel pnlPayments;
        private ClinicSystem.UI.Controls.ModernButton btnPrintReceipt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridView dgvCharges;
        private System.Windows.Forms.TextBox txtChargeDesc;
        private System.Windows.Forms.TextBox txtChargeAmount;
        private ClinicSystem.UI.Controls.ModernButton btnAddCharge;
        private System.Windows.Forms.Label lblFeeHint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayBy;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.Label lblAmountCap;
        private System.Windows.Forms.TextBox txtPayAmount;
        private System.Windows.Forms.Label lblMethodCap;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblPayDateCap;
        private System.Windows.Forms.DateTimePicker dtpPayDate;
        private ClinicSystem.UI.Controls.ModernButton btnRecordPayment;
    }
}
