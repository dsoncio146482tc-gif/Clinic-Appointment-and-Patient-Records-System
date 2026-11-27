namespace ClinicSystem.UI.Forms
{
    partial class frmReceipt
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
            this.cardReceipt = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnClose = new ClinicSystem.UI.Controls.ModernButton();
            this.btnPrint = new ClinicSystem.UI.Controls.ModernButton();
            this.lblRcptClinic = new System.Windows.Forms.Label();
            this.lblRcptAddress = new System.Windows.Forms.Label();
            this.lblRcptTitle = new System.Windows.Forms.Label();
            this.pnlLine1 = new System.Windows.Forms.Panel();
            this.lblRcptNo = new System.Windows.Forms.Label();
            this.lblRcptDate = new System.Windows.Forms.Label();
            this.lblRcptPatient = new System.Windows.Forms.Label();
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblRTotalCap = new System.Windows.Forms.Label();
            this.lblRTotalVal = new System.Windows.Forms.Label();
            this.lblRPaidCap = new System.Windows.Forms.Label();
            this.lblRPaidVal = new System.Windows.Forms.Label();
            this.lblRBalanceCap = new System.Windows.Forms.Label();
            this.lblRBalanceVal = new System.Windows.Forms.Label();
            this.lblRStatusCap = new System.Windows.Forms.Label();
            this.lblRStatusVal = new System.Windows.Forms.Label();
            this.pnlLine2 = new System.Windows.Forms.Panel();
            this.lblRcptFooter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.cardReceipt.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardReceipt
            // 
            this.cardReceipt.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardReceipt.Location = new System.Drawing.Point(24, 24);
            this.cardReceipt.Name = "cardReceipt";
            this.cardReceipt.Size = new System.Drawing.Size(392, 526);
            this.cardReceipt.TabIndex = 0;
            this.cardReceipt.Controls.Add(this.lblRcptClinic);
            this.cardReceipt.Controls.Add(this.lblRcptAddress);
            this.cardReceipt.Controls.Add(this.lblRcptTitle);
            this.cardReceipt.Controls.Add(this.pnlLine1);
            this.cardReceipt.Controls.Add(this.lblRcptNo);
            this.cardReceipt.Controls.Add(this.lblRcptDate);
            this.cardReceipt.Controls.Add(this.lblRcptPatient);
            this.cardReceipt.Controls.Add(this.dgvItems);
            this.cardReceipt.Controls.Add(this.lblRTotalCap);
            this.cardReceipt.Controls.Add(this.lblRTotalVal);
            this.cardReceipt.Controls.Add(this.lblRPaidCap);
            this.cardReceipt.Controls.Add(this.lblRPaidVal);
            this.cardReceipt.Controls.Add(this.lblRBalanceCap);
            this.cardReceipt.Controls.Add(this.lblRBalanceVal);
            this.cardReceipt.Controls.Add(this.lblRStatusCap);
            this.cardReceipt.Controls.Add(this.lblRStatusVal);
            this.cardReceipt.Controls.Add(this.pnlLine2);
            this.cardReceipt.Controls.Add(this.lblRcptFooter);
            // 
            // btnClose
            // 
            this.btnClose.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnClose.Location = new System.Drawing.Point(176, 566);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(296, 566);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(120, 40);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.Text = "Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblRcptClinic
            // 
            this.lblRcptClinic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRcptClinic.Location = new System.Drawing.Point(16, 22);
            this.lblRcptClinic.Name = "lblRcptClinic";
            this.lblRcptClinic.Size = new System.Drawing.Size(360, 26);
            this.lblRcptClinic.TabIndex = 3;
            this.lblRcptClinic.Text = "CareFirst Clinic";
            this.lblRcptClinic.Tag = "cardtitle";
            // 
            // lblRcptAddress
            // 
            this.lblRcptAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRcptAddress.Location = new System.Drawing.Point(16, 50);
            this.lblRcptAddress.Name = "lblRcptAddress";
            this.lblRcptAddress.Size = new System.Drawing.Size(360, 20);
            this.lblRcptAddress.TabIndex = 4;
            this.lblRcptAddress.Text = "Sample address, Davao City";
            this.lblRcptAddress.Tag = "muted";
            // 
            // lblRcptTitle
            // 
            this.lblRcptTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRcptTitle.Location = new System.Drawing.Point(16, 74);
            this.lblRcptTitle.Name = "lblRcptTitle";
            this.lblRcptTitle.Size = new System.Drawing.Size(360, 22);
            this.lblRcptTitle.TabIndex = 5;
            this.lblRcptTitle.Text = "OFFICIAL RECEIPT";
            // 
            // pnlLine1
            // 
            this.pnlLine1.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlLine1.Location = new System.Drawing.Point(16, 106);
            this.pnlLine1.Name = "pnlLine1";
            this.pnlLine1.Size = new System.Drawing.Size(360, 1);
            this.pnlLine1.TabIndex = 6;
            // 
            // lblRcptNo
            // 
            this.lblRcptNo.AutoSize = true;
            this.lblRcptNo.Location = new System.Drawing.Point(16, 118);
            this.lblRcptNo.Name = "lblRcptNo";
            this.lblRcptNo.TabIndex = 7;
            this.lblRcptNo.Text = "Receipt No: RCT-0001";
            // 
            // lblRcptDate
            // 
            this.lblRcptDate.AutoSize = true;
            this.lblRcptDate.Location = new System.Drawing.Point(16, 142);
            this.lblRcptDate.Name = "lblRcptDate";
            this.lblRcptDate.TabIndex = 8;
            this.lblRcptDate.Text = "Date: -";
            // 
            // lblRcptPatient
            // 
            this.lblRcptPatient.AutoSize = true;
            this.lblRcptPatient.Location = new System.Drawing.Point(16, 166);
            this.lblRcptPatient.Name = "lblRcptPatient";
            this.lblRcptPatient.TabIndex = 9;
            this.lblRcptPatient.Text = "Patient: -";
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToResizeRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItem,
            this.colItemAmount});
            this.dgvItems.Location = new System.Drawing.Point(16, 200);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(360, 120);
            this.dgvItems.TabIndex = 10;
            // 
            // lblRTotalCap
            // 
            this.lblRTotalCap.AutoSize = true;
            this.lblRTotalCap.Location = new System.Drawing.Point(16, 336);
            this.lblRTotalCap.Name = "lblRTotalCap";
            this.lblRTotalCap.TabIndex = 11;
            this.lblRTotalCap.Text = "Total";
            this.lblRTotalCap.Tag = "muted";
            // 
            // lblRTotalVal
            // 
            this.lblRTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRTotalVal.Location = new System.Drawing.Point(196, 334);
            this.lblRTotalVal.Name = "lblRTotalVal";
            this.lblRTotalVal.Size = new System.Drawing.Size(180, 22);
            this.lblRTotalVal.TabIndex = 12;
            this.lblRTotalVal.Text = "";
            // 
            // lblRPaidCap
            // 
            this.lblRPaidCap.AutoSize = true;
            this.lblRPaidCap.Location = new System.Drawing.Point(16, 362);
            this.lblRPaidCap.Name = "lblRPaidCap";
            this.lblRPaidCap.TabIndex = 13;
            this.lblRPaidCap.Text = "Paid";
            this.lblRPaidCap.Tag = "muted";
            // 
            // lblRPaidVal
            // 
            this.lblRPaidVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRPaidVal.Location = new System.Drawing.Point(196, 360);
            this.lblRPaidVal.Name = "lblRPaidVal";
            this.lblRPaidVal.Size = new System.Drawing.Size(180, 22);
            this.lblRPaidVal.TabIndex = 14;
            this.lblRPaidVal.Text = "";
            // 
            // lblRBalanceCap
            // 
            this.lblRBalanceCap.AutoSize = true;
            this.lblRBalanceCap.Location = new System.Drawing.Point(16, 388);
            this.lblRBalanceCap.Name = "lblRBalanceCap";
            this.lblRBalanceCap.TabIndex = 15;
            this.lblRBalanceCap.Text = "Balance";
            this.lblRBalanceCap.Tag = "muted";
            // 
            // lblRBalanceVal
            // 
            this.lblRBalanceVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRBalanceVal.Location = new System.Drawing.Point(196, 386);
            this.lblRBalanceVal.Name = "lblRBalanceVal";
            this.lblRBalanceVal.Size = new System.Drawing.Size(180, 22);
            this.lblRBalanceVal.TabIndex = 16;
            this.lblRBalanceVal.Text = "";
            // 
            // lblRStatusCap
            // 
            this.lblRStatusCap.AutoSize = true;
            this.lblRStatusCap.Location = new System.Drawing.Point(16, 414);
            this.lblRStatusCap.Name = "lblRStatusCap";
            this.lblRStatusCap.TabIndex = 17;
            this.lblRStatusCap.Text = "Status";
            this.lblRStatusCap.Tag = "muted";
            // 
            // lblRStatusVal
            // 
            this.lblRStatusVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRStatusVal.Location = new System.Drawing.Point(196, 412);
            this.lblRStatusVal.Name = "lblRStatusVal";
            this.lblRStatusVal.Size = new System.Drawing.Size(180, 22);
            this.lblRStatusVal.TabIndex = 18;
            this.lblRStatusVal.Text = "";
            // 
            // pnlLine2
            // 
            this.pnlLine2.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlLine2.Location = new System.Drawing.Point(16, 446);
            this.pnlLine2.Name = "pnlLine2";
            this.pnlLine2.Size = new System.Drawing.Size(360, 1);
            this.pnlLine2.TabIndex = 19;
            // 
            // lblRcptFooter
            // 
            this.lblRcptFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRcptFooter.Location = new System.Drawing.Point(16, 458);
            this.lblRcptFooter.Name = "lblRcptFooter";
            this.lblRcptFooter.Size = new System.Drawing.Size(360, 44);
            this.lblRcptFooter.TabIndex = 20;
            this.lblRcptFooter.Text = "Thank you. This is a sample receipt for the UI prototype.";
            this.lblRcptFooter.Tag = "muted";
            // 
            // colItem
            // 
            this.colItem.FillWeight = 70F;
            this.colItem.HeaderText = "Description";
            this.colItem.Name = "colItem";
            this.colItem.ReadOnly = true;
            // 
            // colItemAmount
            // 
            this.colItemAmount.FillWeight = 30F;
            this.colItemAmount.HeaderText = "Amount";
            this.colItemAmount.Name = "colItemAmount";
            this.colItemAmount.ReadOnly = true;
            // 
            // frmReceipt
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(440, 622);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmReceipt";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receipt";
            this.Controls.Add(this.cardReceipt);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrint);
            this.cardReceipt.ResumeLayout(false);
            this.cardReceipt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardReceipt;
        private ClinicSystem.UI.Controls.ModernButton btnClose;
        private ClinicSystem.UI.Controls.ModernButton btnPrint;
        private System.Windows.Forms.Label lblRcptClinic;
        private System.Windows.Forms.Label lblRcptAddress;
        private System.Windows.Forms.Label lblRcptTitle;
        private System.Windows.Forms.Panel pnlLine1;
        private System.Windows.Forms.Label lblRcptNo;
        private System.Windows.Forms.Label lblRcptDate;
        private System.Windows.Forms.Label lblRcptPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemAmount;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Label lblRTotalCap;
        private System.Windows.Forms.Label lblRTotalVal;
        private System.Windows.Forms.Label lblRPaidCap;
        private System.Windows.Forms.Label lblRPaidVal;
        private System.Windows.Forms.Label lblRBalanceCap;
        private System.Windows.Forms.Label lblRBalanceVal;
        private System.Windows.Forms.Label lblRStatusCap;
        private System.Windows.Forms.Label lblRStatusVal;
        private System.Windows.Forms.Panel pnlLine2;
        private System.Windows.Forms.Label lblRcptFooter;
    }
}
