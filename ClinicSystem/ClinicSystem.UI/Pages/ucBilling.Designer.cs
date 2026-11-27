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
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardInvoice = new ClinicSystem.UI.Controls.RoundedPanel();
            this.colInvoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lblInvTitle = new System.Windows.Forms.Label();
            this.lblInvPatient = new System.Windows.Forms.Label();
            this.colDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCharges = new System.Windows.Forms.DataGridView();
            this.txtChargeDesc = new System.Windows.Forms.TextBox();
            this.txtChargeAmount = new System.Windows.Forms.TextBox();
            this.btnAddCharge = new ClinicSystem.UI.Controls.ModernButton();
            this.lblTotalCap = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblPaidCap = new System.Windows.Forms.Label();
            this.lblPaidVal = new System.Windows.Forms.Label();
            this.lblBalanceCap = new System.Windows.Forms.Label();
            this.lblBalanceVal = new System.Windows.Forms.Label();
            this.lblStatusCap = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.pnlSep = new System.Windows.Forms.Panel();
            this.lblPayTitle = new System.Windows.Forms.Label();
            this.lblAmountCap = new System.Windows.Forms.Label();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.lblMethodCap = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblPayDateCap = new System.Windows.Forms.Label();
            this.dtpPayDate = new System.Windows.Forms.DateTimePicker();
            this.btnRecordPayment = new ClinicSystem.UI.Controls.ModernButton();
            this.btnPrintReceipt = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCharges)).BeginInit();
            this.cardList.SuspendLayout();
            this.cardInvoice.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardList
            // 
            this.cardList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardList.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardList.Name = "cardList";
            this.cardList.Size = new System.Drawing.Size(620, 540);
            this.cardList.TabIndex = 0;
            this.cardList.Controls.Add(this.dgvInvoices);
            this.cardList.Controls.Add(this.lblListTitle);
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 540);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardInvoice
            // 
            this.cardInvoice.Dock = System.Windows.Forms.DockStyle.Right;
            this.cardInvoice.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardInvoice.Name = "cardInvoice";
            this.cardInvoice.Size = new System.Drawing.Size(320, 540);
            this.cardInvoice.TabIndex = 2;
            this.cardInvoice.Controls.Add(this.lblInvTitle);
            this.cardInvoice.Controls.Add(this.lblInvPatient);
            this.cardInvoice.Controls.Add(this.dgvCharges);
            this.cardInvoice.Controls.Add(this.txtChargeDesc);
            this.cardInvoice.Controls.Add(this.txtChargeAmount);
            this.cardInvoice.Controls.Add(this.btnAddCharge);
            this.cardInvoice.Controls.Add(this.lblTotalCap);
            this.cardInvoice.Controls.Add(this.lblTotalVal);
            this.cardInvoice.Controls.Add(this.lblPaidCap);
            this.cardInvoice.Controls.Add(this.lblPaidVal);
            this.cardInvoice.Controls.Add(this.lblBalanceCap);
            this.cardInvoice.Controls.Add(this.lblBalanceVal);
            this.cardInvoice.Controls.Add(this.lblStatusCap);
            this.cardInvoice.Controls.Add(this.lblStatusVal);
            this.cardInvoice.Controls.Add(this.pnlSep);
            this.cardInvoice.Controls.Add(this.lblPayTitle);
            this.cardInvoice.Controls.Add(this.lblAmountCap);
            this.cardInvoice.Controls.Add(this.txtPayAmount);
            this.cardInvoice.Controls.Add(this.lblMethodCap);
            this.cardInvoice.Controls.Add(this.cmbMethod);
            this.cardInvoice.Controls.Add(this.lblPayDateCap);
            this.cardInvoice.Controls.Add(this.dtpPayDate);
            this.cardInvoice.Controls.Add(this.btnRecordPayment);
            this.cardInvoice.Controls.Add(this.btnPrintReceipt);
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.AllowUserToDeleteRows = false;
            this.dgvInvoices.AllowUserToResizeRows = false;
            this.dgvInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colInvoice,
            this.colPatient,
            this.colDate,
            this.colTotal,
            this.colPaid,
            this.colBalance,
            this.colStatus});
            this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.TabIndex = 3;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(588, 36);
            this.lblListTitle.TabIndex = 4;
            this.lblListTitle.Text = "Invoices";
            this.lblListTitle.Tag = "cardtitle";
            // 
            // lblInvTitle
            // 
            this.lblInvTitle.AutoSize = true;
            this.lblInvTitle.Location = new System.Drawing.Point(16, 14);
            this.lblInvTitle.Name = "lblInvTitle";
            this.lblInvTitle.TabIndex = 5;
            this.lblInvTitle.Text = "INV-0001";
            this.lblInvTitle.Tag = "cardtitle";
            // 
            // lblInvPatient
            // 
            this.lblInvPatient.AutoSize = true;
            this.lblInvPatient.Location = new System.Drawing.Point(16, 44);
            this.lblInvPatient.Name = "lblInvPatient";
            this.lblInvPatient.TabIndex = 6;
            this.lblInvPatient.Text = "Maria Santos  |  Consultation";
            this.lblInvPatient.Tag = "muted";
            // 
            // dgvCharges
            // 
            this.dgvCharges.AllowUserToAddRows = false;
            this.dgvCharges.AllowUserToDeleteRows = false;
            this.dgvCharges.AllowUserToResizeRows = false;
            this.dgvCharges.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCharges.MultiSelect = false;
            this.dgvCharges.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvCharges.ReadOnly = true;
            this.dgvCharges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDesc,
            this.colAmount});
            this.dgvCharges.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCharges.Location = new System.Drawing.Point(16, 74);
            this.dgvCharges.Name = "dgvCharges";
            this.dgvCharges.Size = new System.Drawing.Size(288, 100);
            this.dgvCharges.TabIndex = 7;
            // 
            // txtChargeDesc
            // 
            this.txtChargeDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtChargeDesc.Location = new System.Drawing.Point(16, 184);
            this.txtChargeDesc.Name = "txtChargeDesc";
            this.txtChargeDesc.Size = new System.Drawing.Size(150, 26);
            this.txtChargeDesc.TabIndex = 8;
            // 
            // txtChargeAmount
            // 
            this.txtChargeAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtChargeAmount.Location = new System.Drawing.Point(174, 184);
            this.txtChargeAmount.Name = "txtChargeAmount";
            this.txtChargeAmount.Size = new System.Drawing.Size(62, 26);
            this.txtChargeAmount.TabIndex = 9;
            // 
            // btnAddCharge
            // 
            this.btnAddCharge.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnAddCharge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCharge.Location = new System.Drawing.Point(244, 182);
            this.btnAddCharge.Name = "btnAddCharge";
            this.btnAddCharge.Size = new System.Drawing.Size(60, 30);
            this.btnAddCharge.TabIndex = 10;
            this.btnAddCharge.Text = "Add";
            this.btnAddCharge.Click += new System.EventHandler(this.btnAddCharge_Click);
            // 
            // lblTotalCap
            // 
            this.lblTotalCap.AutoSize = true;
            this.lblTotalCap.Location = new System.Drawing.Point(16, 226);
            this.lblTotalCap.Name = "lblTotalCap";
            this.lblTotalCap.TabIndex = 11;
            this.lblTotalCap.Text = "Total";
            this.lblTotalCap.Tag = "muted";
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalVal.Location = new System.Drawing.Point(144, 224);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Size = new System.Drawing.Size(160, 22);
            this.lblTotalVal.TabIndex = 12;
            this.lblTotalVal.Text = "";
            // 
            // lblPaidCap
            // 
            this.lblPaidCap.AutoSize = true;
            this.lblPaidCap.Location = new System.Drawing.Point(16, 250);
            this.lblPaidCap.Name = "lblPaidCap";
            this.lblPaidCap.TabIndex = 13;
            this.lblPaidCap.Text = "Paid";
            this.lblPaidCap.Tag = "muted";
            // 
            // lblPaidVal
            // 
            this.lblPaidVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPaidVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPaidVal.Location = new System.Drawing.Point(144, 248);
            this.lblPaidVal.Name = "lblPaidVal";
            this.lblPaidVal.Size = new System.Drawing.Size(160, 22);
            this.lblPaidVal.TabIndex = 14;
            this.lblPaidVal.Text = "";
            // 
            // lblBalanceCap
            // 
            this.lblBalanceCap.AutoSize = true;
            this.lblBalanceCap.Location = new System.Drawing.Point(16, 274);
            this.lblBalanceCap.Name = "lblBalanceCap";
            this.lblBalanceCap.TabIndex = 15;
            this.lblBalanceCap.Text = "Balance";
            this.lblBalanceCap.Tag = "muted";
            // 
            // lblBalanceVal
            // 
            this.lblBalanceVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBalanceVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblBalanceVal.Location = new System.Drawing.Point(144, 272);
            this.lblBalanceVal.Name = "lblBalanceVal";
            this.lblBalanceVal.Size = new System.Drawing.Size(160, 22);
            this.lblBalanceVal.TabIndex = 16;
            this.lblBalanceVal.Text = "";
            // 
            // lblStatusCap
            // 
            this.lblStatusCap.AutoSize = true;
            this.lblStatusCap.Location = new System.Drawing.Point(16, 298);
            this.lblStatusCap.Name = "lblStatusCap";
            this.lblStatusCap.TabIndex = 17;
            this.lblStatusCap.Text = "Status";
            this.lblStatusCap.Tag = "muted";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStatusVal.Location = new System.Drawing.Point(144, 296);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.Size = new System.Drawing.Size(160, 22);
            this.lblStatusVal.TabIndex = 18;
            this.lblStatusVal.Text = "";
            // 
            // pnlSep
            // 
            this.pnlSep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSep.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlSep.Location = new System.Drawing.Point(16, 328);
            this.pnlSep.Name = "pnlSep";
            this.pnlSep.Size = new System.Drawing.Size(288, 1);
            this.pnlSep.TabIndex = 19;
            // 
            // lblPayTitle
            // 
            this.lblPayTitle.AutoSize = true;
            this.lblPayTitle.Location = new System.Drawing.Point(16, 338);
            this.lblPayTitle.Name = "lblPayTitle";
            this.lblPayTitle.TabIndex = 20;
            this.lblPayTitle.Text = "Record Payment";
            this.lblPayTitle.Tag = "cardtitle";
            // 
            // lblAmountCap
            // 
            this.lblAmountCap.AutoSize = true;
            this.lblAmountCap.Location = new System.Drawing.Point(16, 370);
            this.lblAmountCap.Name = "lblAmountCap";
            this.lblAmountCap.TabIndex = 21;
            this.lblAmountCap.Text = "Amount";
            this.lblAmountCap.Tag = "muted";
            // 
            // txtPayAmount
            // 
            this.txtPayAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPayAmount.Location = new System.Drawing.Point(16, 388);
            this.txtPayAmount.Name = "txtPayAmount";
            this.txtPayAmount.Size = new System.Drawing.Size(124, 26);
            this.txtPayAmount.TabIndex = 22;
            // 
            // lblMethodCap
            // 
            this.lblMethodCap.AutoSize = true;
            this.lblMethodCap.Location = new System.Drawing.Point(152, 370);
            this.lblMethodCap.Name = "lblMethodCap";
            this.lblMethodCap.TabIndex = 23;
            this.lblMethodCap.Text = "Method";
            this.lblMethodCap.Tag = "muted";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "E-wallet",
            "Bank transfer"});
            this.cmbMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMethod.Location = new System.Drawing.Point(152, 388);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(152, 25);
            this.cmbMethod.TabIndex = 24;
            // 
            // lblPayDateCap
            // 
            this.lblPayDateCap.AutoSize = true;
            this.lblPayDateCap.Location = new System.Drawing.Point(16, 424);
            this.lblPayDateCap.Name = "lblPayDateCap";
            this.lblPayDateCap.TabIndex = 25;
            this.lblPayDateCap.Text = "Payment date";
            this.lblPayDateCap.Tag = "muted";
            // 
            // dtpPayDate
            // 
            this.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPayDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpPayDate.Location = new System.Drawing.Point(16, 442);
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.Size = new System.Drawing.Size(124, 25);
            this.dtpPayDate.TabIndex = 26;
            // 
            // btnRecordPayment
            // 
            this.btnRecordPayment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecordPayment.Location = new System.Drawing.Point(152, 436);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(152, 38);
            this.btnRecordPayment.TabIndex = 27;
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnPrintReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReceipt.Location = new System.Drawing.Point(16, 488);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(288, 38);
            this.btnPrintReceipt.TabIndex = 28;
            this.btnPrintReceipt.Text = "Print Receipt";
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            // 
            // colInvoice
            // 
            this.colInvoice.FillWeight = 85F;
            this.colInvoice.HeaderText = "Invoice";
            this.colInvoice.Name = "colInvoice";
            this.colInvoice.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 120F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 80F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.FillWeight = 90F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colPaid
            // 
            this.colPaid.FillWeight = 80F;
            this.colPaid.HeaderText = "Paid";
            this.colPaid.Name = "colPaid";
            this.colPaid.ReadOnly = true;
            // 
            // colBalance
            // 
            this.colBalance.FillWeight = 90F;
            this.colBalance.HeaderText = "Balance";
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 125F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colDesc
            // 
            this.colDesc.FillWeight = 70F;
            this.colDesc.HeaderText = "Description";
            this.colDesc.Name = "colDesc";
            this.colDesc.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.FillWeight = 30F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // ucBilling
            // 
            this.Name = "ucBilling";
            this.Size = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardList);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardInvoice);
            this.cardList.ResumeLayout(false);
            this.cardList.PerformLayout();
            this.cardInvoice.ResumeLayout(false);
            this.cardInvoice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCharges)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.Label lblInvPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridView dgvCharges;
        private System.Windows.Forms.TextBox txtChargeDesc;
        private System.Windows.Forms.TextBox txtChargeAmount;
        private ClinicSystem.UI.Controls.ModernButton btnAddCharge;
        private System.Windows.Forms.Label lblTotalCap;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblPaidCap;
        private System.Windows.Forms.Label lblPaidVal;
        private System.Windows.Forms.Label lblBalanceCap;
        private System.Windows.Forms.Label lblBalanceVal;
        private System.Windows.Forms.Label lblStatusCap;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Panel pnlSep;
        private System.Windows.Forms.Label lblPayTitle;
        private System.Windows.Forms.Label lblAmountCap;
        private System.Windows.Forms.TextBox txtPayAmount;
        private System.Windows.Forms.Label lblMethodCap;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblPayDateCap;
        private System.Windows.Forms.DateTimePicker dtpPayDate;
        private ClinicSystem.UI.Controls.ModernButton btnRecordPayment;
        private ClinicSystem.UI.Controls.ModernButton btnPrintReceipt;
    }
}
