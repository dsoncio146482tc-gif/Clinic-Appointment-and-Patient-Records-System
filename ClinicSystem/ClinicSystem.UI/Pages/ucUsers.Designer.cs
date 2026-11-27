namespace ClinicSystem.UI.Pages
{
    partial class ucUsers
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
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnEditUser = new ClinicSystem.UI.Controls.ModernButton();
            this.btnToggleActive = new ClinicSystem.UI.Controls.ModernButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.cardToolbar = new ClinicSystem.UI.Controls.RoundedPanel();
            this.txtSearch = new ClinicSystem.UI.Controls.ModernTextBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new ClinicSystem.UI.Controls.ModernButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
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
            this.cardGrid.Controls.Add(this.dgvUsers);
            this.cardGrid.Controls.Add(this.pnlActions);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFullName,
            this.colUsername,
            this.colRole,
            this.colStatus});
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.TabIndex = 1;
            // 
            // pnlActions
            // 
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(928, 52);
            this.pnlActions.TabIndex = 2;
            this.pnlActions.Controls.Add(this.btnEditUser);
            this.pnlActions.Controls.Add(this.btnToggleActive);
            this.pnlActions.Controls.Add(this.lblCount);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnEditUser.Location = new System.Drawing.Point(0, 8);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(120, 36);
            this.btnEditUser.TabIndex = 3;
            this.btnEditUser.Text = "Edit User";
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
            // 
            // btnToggleActive
            // 
            this.btnToggleActive.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnToggleActive.Location = new System.Drawing.Point(130, 8);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(140, 36);
            this.btnToggleActive.TabIndex = 4;
            this.btnToggleActive.Text = "Deactivate";
            this.btnToggleActive.Click += new System.EventHandler(this.btnToggleActive_Click);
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
            this.cardToolbar.Controls.Add(this.cmbRole);
            this.cardToolbar.Controls.Add(this.btnAddUser);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSearch.PlaceholderText = "Search by name or username";
            this.txtSearch.Location = new System.Drawing.Point(16, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 38);
            this.txtSearch.TabIndex = 8;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "All roles",
            "Administrator",
            "Receptionist",
            "Provider"});
            this.cmbRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbRole.Location = new System.Drawing.Point(330, 23);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(160, 25);
            this.cmbRole.TabIndex = 9;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddUser.Location = new System.Drawing.Point(804, 16);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(140, 40);
            this.btnAddUser.TabIndex = 10;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // colFullName
            // 
            this.colFullName.FillWeight = 140F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colUsername
            // 
            this.colUsername.FillWeight = 100F;
            this.colUsername.HeaderText = "Username";
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            // 
            // colRole
            // 
            this.colRole.FillWeight = 90F;
            this.colRole.HeaderText = "Role";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 60F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // ucUsers
            // 
            this.Name = "ucUsers";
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ClinicSystem.UI.Controls.RoundedPanel cardGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel pnlActions;
        private ClinicSystem.UI.Controls.ModernButton btnEditUser;
        private ClinicSystem.UI.Controls.ModernButton btnToggleActive;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel pnlGap;
        private ClinicSystem.UI.Controls.RoundedPanel cardToolbar;
        private ClinicSystem.UI.Controls.ModernTextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbRole;
        private ClinicSystem.UI.Controls.ModernButton btnAddUser;
    }
}
