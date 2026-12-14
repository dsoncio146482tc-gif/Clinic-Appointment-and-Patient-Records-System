namespace ClinicSystem.UI.Pages
{
    partial class ucVisitHistory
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
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSearchGap = new System.Windows.Forms.Panel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.pnlGapV = new System.Windows.Forms.Panel();
            this.cardDetail = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailMeta = new System.Windows.Forms.Label();
            this.lblDComplaint = new System.Windows.Forms.Label();
            this.txtDComplaint = new System.Windows.Forms.TextBox();
            this.lblDObservations = new System.Windows.Forms.Label();
            this.txtDObservations = new System.Windows.Forms.TextBox();
            this.lblDDiagnoses = new System.Windows.Forms.Label();
            this.txtDDiagnoses = new System.Windows.Forms.TextBox();
            this.lblDPlan = new System.Windows.Forms.Label();
            this.txtDPlan = new System.Windows.Forms.TextBox();
            this.lblDRx = new System.Windows.Forms.Label();
            this.txtDRx = new System.Windows.Forms.TextBox();
            this.cardList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.cardDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardList
            // 
            this.cardList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardList.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardList.Controls.Add(this.dgvHistory);
            this.cardList.Controls.Add(this.pnlSearchGap);
            this.cardList.Controls.Add(this.txtSearch);
            this.cardList.Controls.Add(this.lblListTitle);
            this.cardList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardList.Location = new System.Drawing.Point(0, 0);
            this.cardList.Name = "cardList";
            this.cardList.Padding = new System.Windows.Forms.Padding(16);
            this.cardList.Size = new System.Drawing.Size(1052, 728);
            this.cardList.TabIndex = 0;
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AllowUserToResizeRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.ColumnHeadersHeight = 29;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colPatient,
            this.colType,
            this.colDiagnosis,
            this.colStatus});
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Location = new System.Drawing.Point(16, 100);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersWidth = 51;
            this.dgvHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvHistory.Size = new System.Drawing.Size(1020, 612);
            this.dgvHistory.TabIndex = 3;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 70F;
            this.colDate.HeaderText = "Visit Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 105F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.FillWeight = 90F;
            this.colType.HeaderText = "Type";
            this.colType.MinimumWidth = 6;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colDiagnosis
            // 
            this.colDiagnosis.FillWeight = 110F;
            this.colDiagnosis.HeaderText = "Diagnosis";
            this.colDiagnosis.MinimumWidth = 6;
            this.colDiagnosis.Name = "colDiagnosis";
            this.colDiagnosis.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 60F;
            this.colStatus.HeaderText = "Note";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // pnlSearchGap
            // 
            this.pnlSearchGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchGap.Location = new System.Drawing.Point(16, 90);
            this.pnlSearchGap.Name = "pnlSearchGap";
            this.pnlSearchGap.Size = new System.Drawing.Size(1020, 10);
            this.pnlSearchGap.TabIndex = 4;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtSearch.Location = new System.Drawing.Point(16, 52);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search patient or diagnosis";
            this.txtSearch.Size = new System.Drawing.Size(1020, 38);
            this.txtSearch.TabIndex = 5;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Location = new System.Drawing.Point(16, 16);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(1020, 36);
            this.lblListTitle.TabIndex = 6;
            this.lblListTitle.Tag = "cardtitle";
            this.lblListTitle.Text = "Visit History";
            // 
            // pnlGapV
            // 
            this.pnlGapV.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapV.Location = new System.Drawing.Point(1052, 0);
            this.pnlGapV.Name = "pnlGapV";
            this.pnlGapV.Size = new System.Drawing.Size(16, 728);
            this.pnlGapV.TabIndex = 1;
            // 
            // cardDetail
            // 
            this.cardDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardDetail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardDetail.Controls.Add(this.lblDetailTitle);
            this.cardDetail.Controls.Add(this.lblDetailMeta);
            this.cardDetail.Controls.Add(this.lblDComplaint);
            this.cardDetail.Controls.Add(this.txtDComplaint);
            this.cardDetail.Controls.Add(this.lblDObservations);
            this.cardDetail.Controls.Add(this.txtDObservations);
            this.cardDetail.Controls.Add(this.lblDDiagnoses);
            this.cardDetail.Controls.Add(this.txtDDiagnoses);
            this.cardDetail.Controls.Add(this.lblDPlan);
            this.cardDetail.Controls.Add(this.txtDPlan);
            this.cardDetail.Controls.Add(this.lblDRx);
            this.cardDetail.Controls.Add(this.txtDRx);
            this.cardDetail.Dock = System.Windows.Forms.DockStyle.Right;
            this.cardDetail.Location = new System.Drawing.Point(1068, 0);
            this.cardDetail.Name = "cardDetail";
            this.cardDetail.Padding = new System.Windows.Forms.Padding(16);
            this.cardDetail.Size = new System.Drawing.Size(360, 728);
            this.cardDetail.TabIndex = 2;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.AutoSize = true;
            this.lblDetailTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(98, 23);
            this.lblDetailTitle.TabIndex = 7;
            this.lblDetailTitle.Tag = "cardtitle";
            this.lblDetailTitle.Text = "Visit Details";
            // 
            // lblDetailMeta
            // 
            this.lblDetailMeta.AutoSize = true;
            this.lblDetailMeta.Location = new System.Drawing.Point(16, 42);
            this.lblDetailMeta.Name = "lblDetailMeta";
            this.lblDetailMeta.Size = new System.Drawing.Size(234, 23);
            this.lblDetailMeta.TabIndex = 8;
            this.lblDetailMeta.Tag = "muted";
            this.lblDetailMeta.Text = "Select a visit to see its record.";
            // 
            // lblDComplaint
            // 
            this.lblDComplaint.AutoSize = true;
            this.lblDComplaint.Location = new System.Drawing.Point(16, 68);
            this.lblDComplaint.Name = "lblDComplaint";
            this.lblDComplaint.Size = new System.Drawing.Size(130, 23);
            this.lblDComplaint.TabIndex = 9;
            this.lblDComplaint.Tag = "muted";
            this.lblDComplaint.Text = "Chief complaint";
            // 
            // txtDComplaint
            // 
            this.txtDComplaint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDComplaint.Location = new System.Drawing.Point(16, 88);
            this.txtDComplaint.Multiline = true;
            this.txtDComplaint.Name = "txtDComplaint";
            this.txtDComplaint.ReadOnly = true;
            this.txtDComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDComplaint.Size = new System.Drawing.Size(328, 44);
            this.txtDComplaint.TabIndex = 10;
            // 
            // lblDObservations
            // 
            this.lblDObservations.AutoSize = true;
            this.lblDObservations.Location = new System.Drawing.Point(16, 142);
            this.lblDObservations.Name = "lblDObservations";
            this.lblDObservations.Size = new System.Drawing.Size(109, 23);
            this.lblDObservations.TabIndex = 11;
            this.lblDObservations.Tag = "muted";
            this.lblDObservations.Text = "Observations";
            // 
            // txtDObservations
            // 
            this.txtDObservations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDObservations.Location = new System.Drawing.Point(16, 162);
            this.txtDObservations.Multiline = true;
            this.txtDObservations.Name = "txtDObservations";
            this.txtDObservations.ReadOnly = true;
            this.txtDObservations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDObservations.Size = new System.Drawing.Size(328, 56);
            this.txtDObservations.TabIndex = 12;
            // 
            // lblDDiagnoses
            // 
            this.lblDDiagnoses.AutoSize = true;
            this.lblDDiagnoses.Location = new System.Drawing.Point(16, 228);
            this.lblDDiagnoses.Name = "lblDDiagnoses";
            this.lblDDiagnoses.Size = new System.Drawing.Size(88, 23);
            this.lblDDiagnoses.TabIndex = 13;
            this.lblDDiagnoses.Tag = "muted";
            this.lblDDiagnoses.Text = "Diagnoses";
            // 
            // txtDDiagnoses
            // 
            this.txtDDiagnoses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDDiagnoses.Location = new System.Drawing.Point(16, 248);
            this.txtDDiagnoses.Multiline = true;
            this.txtDDiagnoses.Name = "txtDDiagnoses";
            this.txtDDiagnoses.ReadOnly = true;
            this.txtDDiagnoses.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDDiagnoses.Size = new System.Drawing.Size(328, 44);
            this.txtDDiagnoses.TabIndex = 14;
            // 
            // lblDPlan
            // 
            this.lblDPlan.AutoSize = true;
            this.lblDPlan.Location = new System.Drawing.Point(16, 302);
            this.lblDPlan.Name = "lblDPlan";
            this.lblDPlan.Size = new System.Drawing.Size(126, 23);
            this.lblDPlan.TabIndex = 15;
            this.lblDPlan.Tag = "muted";
            this.lblDPlan.Text = "Treatment plan";
            // 
            // txtDPlan
            // 
            this.txtDPlan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDPlan.Location = new System.Drawing.Point(16, 322);
            this.txtDPlan.Multiline = true;
            this.txtDPlan.Name = "txtDPlan";
            this.txtDPlan.ReadOnly = true;
            this.txtDPlan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDPlan.Size = new System.Drawing.Size(328, 56);
            this.txtDPlan.TabIndex = 16;
            // 
            // lblDRx
            // 
            this.lblDRx.AutoSize = true;
            this.lblDRx.Location = new System.Drawing.Point(16, 388);
            this.lblDRx.Name = "lblDRx";
            this.lblDRx.Size = new System.Drawing.Size(107, 23);
            this.lblDRx.TabIndex = 17;
            this.lblDRx.Tag = "muted";
            this.lblDRx.Text = "Prescriptions";
            // 
            // txtDRx
            // 
            this.txtDRx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDRx.Location = new System.Drawing.Point(16, 408);
            this.txtDRx.Multiline = true;
            this.txtDRx.Name = "txtDRx";
            this.txtDRx.ReadOnly = true;
            this.txtDRx.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDRx.Size = new System.Drawing.Size(328, 56);
            this.txtDRx.TabIndex = 18;
            // 
            // ucVisitHistory
            // 
            this.Controls.Add(this.cardList);
            this.Controls.Add(this.pnlGapV);
            this.Controls.Add(this.cardDetail);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucVisitHistory";
            this.Size = new System.Drawing.Size(1428, 728);
            this.cardList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.cardDetail.ResumeLayout(false);
            this.cardDetail.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardList;
        private System.Windows.Forms.Panel pnlGapV;
        private ClinicSystem.UI.Controls.RoundedPanel cardDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiagnosis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Panel pnlSearchGap;
        private ClinicSystem.UI.Controls.ModernTextBox txtSearch;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailMeta;
        private System.Windows.Forms.Label lblDComplaint;
        private System.Windows.Forms.TextBox txtDComplaint;
        private System.Windows.Forms.Label lblDObservations;
        private System.Windows.Forms.TextBox txtDObservations;
        private System.Windows.Forms.Label lblDDiagnoses;
        private System.Windows.Forms.TextBox txtDDiagnoses;
        private System.Windows.Forms.Label lblDPlan;
        private System.Windows.Forms.TextBox txtDPlan;
        private System.Windows.Forms.Label lblDRx;
        private System.Windows.Forms.TextBox txtDRx;
    }
}
