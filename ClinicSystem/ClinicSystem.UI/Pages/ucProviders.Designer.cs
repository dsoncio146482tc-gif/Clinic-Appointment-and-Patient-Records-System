namespace ClinicSystem.UI.Pages
{
    partial class ucProviders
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
            this.colProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpecialty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProviders = new System.Windows.Forms.DataGridView();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnSetup = new ClinicSystem.UI.Controls.ModernButton();
            this.btnDeactivate = new ClinicSystem.UI.Controls.ModernButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAddProvider = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProviders)).BeginInit();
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
            this.cardGrid.Controls.Add(this.dgvProviders);
            this.cardGrid.Controls.Add(this.pnlActions);
            // 
            // dgvProviders
            // 
            this.dgvProviders.AllowUserToAddRows = false;
            this.dgvProviders.AllowUserToDeleteRows = false;
            this.dgvProviders.AllowUserToResizeRows = false;
            this.dgvProviders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProviders.MultiSelect = false;
            this.dgvProviders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvProviders.ReadOnly = true;
            this.dgvProviders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProvider,
            this.colSpecialty,
            this.colContact,
            this.colDuration,
            this.colHours,
            this.colStatus});
            this.dgvProviders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProviders.Name = "dgvProviders";
            this.dgvProviders.TabIndex = 1;
            // 
            // pnlActions
            // 
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(928, 52);
            this.pnlActions.TabIndex = 2;
            this.pnlActions.Controls.Add(this.btnSetup);
            this.pnlActions.Controls.Add(this.btnDeactivate);
            this.pnlActions.Controls.Add(this.lblCount);
            // 
            // btnSetup
            // 
            this.btnSetup.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnSetup.Location = new System.Drawing.Point(0, 8);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(190, 36);
            this.btnSetup.TabIndex = 3;
            this.btnSetup.Text = "Profile && Schedule Setup";
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnDeactivate.Location = new System.Drawing.Point(200, 8);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(140, 36);
            this.btnDeactivate.TabIndex = 4;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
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
            this.cardToolbar.Controls.Add(this.cmbStatus);
            this.cardToolbar.Controls.Add(this.btnAddProvider);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSearch.PlaceholderText = "Search by name or specialty";
            this.txtSearch.Location = new System.Drawing.Point(16, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 38);
            this.txtSearch.TabIndex = 8;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All providers",
            "Active",
            "Inactive"});
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbStatus.Location = new System.Drawing.Point(330, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(140, 25);
            this.cmbStatus.TabIndex = 9;
            // 
            // btnAddProvider
            // 
            this.btnAddProvider.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddProvider.Location = new System.Drawing.Point(794, 16);
            this.btnAddProvider.Name = "btnAddProvider";
            this.btnAddProvider.Size = new System.Drawing.Size(150, 40);
            this.btnAddProvider.TabIndex = 10;
            this.btnAddProvider.Text = "Add Provider";
            this.btnAddProvider.Click += new System.EventHandler(this.btnAddProvider_Click);
            // 
            // colProvider
            // 
            this.colProvider.FillWeight = 130F;
            this.colProvider.HeaderText = "Provider";
            this.colProvider.Name = "colProvider";
            this.colProvider.ReadOnly = true;
            // 
            // colSpecialty
            // 
            this.colSpecialty.FillWeight = 100F;
            this.colSpecialty.HeaderText = "Specialty";
            this.colSpecialty.Name = "colSpecialty";
            this.colSpecialty.ReadOnly = true;
            // 
            // colContact
            // 
            this.colContact.FillWeight = 90F;
            this.colContact.HeaderText = "Contact No.";
            this.colContact.Name = "colContact";
            this.colContact.ReadOnly = true;
            // 
            // colDuration
            // 
            this.colDuration.FillWeight = 80F;
            this.colDuration.HeaderText = "Appt. Duration";
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
            // 
            // colHours
            // 
            this.colHours.FillWeight = 130F;
            this.colHours.HeaderText = "Working Hours";
            this.colHours.Name = "colHours";
            this.colHours.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 60F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // ucProviders
            // 
            this.Name = "ucProviders";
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvProviders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpecialty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContact;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvProviders;
        private System.Windows.Forms.Panel pnlActions;
        private ClinicSystem.UI.Controls.ModernButton btnSetup;
        private ClinicSystem.UI.Controls.ModernButton btnDeactivate;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel pnlGap;
        private ClinicSystem.UI.Controls.RoundedPanel cardToolbar;
        private ClinicSystem.UI.Controls.ModernTextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private ClinicSystem.UI.Controls.ModernButton btnAddProvider;
    }
}
