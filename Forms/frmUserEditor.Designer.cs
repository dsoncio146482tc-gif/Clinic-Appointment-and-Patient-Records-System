namespace ClinicSystem.UI.Forms
{
    partial class frmUserEditor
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRoleHint = new System.Windows.Forms.Label();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnSave = new ClinicSystem.UI.Controls.ModernButton();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "User Account";
            this.lblTitle.Tag = "title";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(24, 70);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 1;
            this.lblFirstName.Text = "First name *";
            this.lblFirstName.Tag = "muted";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtFirstName.Location = new System.Drawing.Point(24, 90);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(210, 38);
            this.txtFirstName.TabIndex = 2;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(246, 70);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 3;
            this.lblLastName.Text = "Last name *";
            this.lblLastName.Tag = "muted";
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLastName.Location = new System.Drawing.Point(246, 90);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(210, 38);
            this.txtLastName.TabIndex = 4;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(24, 138);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 5;
            this.lblUsername.Text = "Username *";
            this.lblUsername.Tag = "muted";
            // 
            // txtUsername
            // 
            this.txtUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtUsername.Location = new System.Drawing.Point(24, 158);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(432, 38);
            this.txtUsername.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(24, 206);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password *";
            this.lblPassword.Tag = "muted";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(24, 226);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(432, 38);
            this.txtPassword.TabIndex = 8;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(24, 274);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.TabIndex = 9;
            this.lblConfirm.Text = "Confirm password *";
            this.lblConfirm.Tag = "muted";
            // 
            // txtConfirm
            // 
            this.txtConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.Location = new System.Drawing.Point(24, 294);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(432, 38);
            this.txtConfirm.TabIndex = 10;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(24, 342);
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 11;
            this.lblRole.Text = "Role *";
            this.lblRole.Tag = "muted";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Administrator",
            "Receptionist",
            "Provider"});
            this.cmbRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbRole.Location = new System.Drawing.Point(24, 362);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(432, 25);
            this.cmbRole.TabIndex = 12;
            // 
            // lblRoleHint
            // 
            this.lblRoleHint.AutoSize = true;
            this.lblRoleHint.Location = new System.Drawing.Point(24, 392);
            this.lblRoleHint.Name = "lblRoleHint";
            this.lblRoleHint.TabIndex = 13;
            this.lblRoleHint.Text = "Provider accounts also need a profile under Providers.";
            this.lblRoleHint.Tag = "muted";
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(24, 420);
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 14;
            this.chkActive.Text = "Account is active";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(24, 450);
            this.lblNote.Name = "lblNote";
            this.lblNote.TabIndex = 15;
            this.lblNote.Text = "Passwords are stored as salted hashes.";
            this.lblNote.Tag = "muted";
            // 
            // btnCancel
            // 
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(236, 488);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 40);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(350, 488);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 40);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmUserEditor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(480, 548);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmUserEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "User Account";
            this.AcceptButton = this.btnSave;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRoleHint);
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFirstName;
        private ClinicSystem.UI.Controls.ModernTextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private ClinicSystem.UI.Controls.ModernTextBox txtLastName;
        private System.Windows.Forms.Label lblUsername;
        private ClinicSystem.UI.Controls.ModernTextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private ClinicSystem.UI.Controls.ModernTextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private ClinicSystem.UI.Controls.ModernTextBox txtConfirm;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblRoleHint;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblNote;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnSave;
    }
}
