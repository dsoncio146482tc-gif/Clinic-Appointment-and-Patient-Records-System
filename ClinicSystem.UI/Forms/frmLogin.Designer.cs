namespace ClinicSystem.UI.Forms
{
    partial class frmLogin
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
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.cardLogin = new ClinicSystem.UI.Controls.RoundedPanel();
            this.picLogo = new ClinicSystem.UI.Controls.LogoPlaceholder();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblBrandTag1 = new System.Windows.Forms.Label();
            this.lblBrandTag2 = new System.Windows.Forms.Label();
            this.lblFeat1 = new System.Windows.Forms.Label();
            this.lblFeat2 = new System.Windows.Forms.Label();
            this.lblFeat3 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSignIn = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnLogin = new ClinicSystem.UI.Controls.ModernButton();
            this.btnRequest = new ClinicSystem.UI.Controls.ModernButton();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlRight.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.cardLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRight
            // 
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(520, 560);
            this.pnlRight.TabIndex = 0;
            this.pnlRight.Controls.Add(this.cardLogin);
            // 
            // pnlBrand
            // 
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(380, 560);
            this.pnlBrand.TabIndex = 1;
            this.pnlBrand.Controls.Add(this.picLogo);
            this.pnlBrand.Controls.Add(this.lblBrandName);
            this.pnlBrand.Controls.Add(this.lblBrandTag1);
            this.pnlBrand.Controls.Add(this.lblBrandTag2);
            this.pnlBrand.Controls.Add(this.lblFeat1);
            this.pnlBrand.Controls.Add(this.lblFeat2);
            this.pnlBrand.Controls.Add(this.lblFeat3);
            // 
            // cardLogin
            // 
            this.cardLogin.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.cardLogin.Location = new System.Drawing.Point(60, 60);
            this.cardLogin.Name = "cardLogin";
            this.cardLogin.Size = new System.Drawing.Size(400, 440);
            this.cardLogin.TabIndex = 2;
            this.cardLogin.Controls.Add(this.lblWelcome);
            this.cardLogin.Controls.Add(this.lblSignIn);
            this.cardLogin.Controls.Add(this.lblUsername);
            this.cardLogin.Controls.Add(this.txtUsername);
            this.cardLogin.Controls.Add(this.lblPassword);
            this.cardLogin.Controls.Add(this.txtPassword);
            this.cardLogin.Controls.Add(this.lblRole);
            this.cardLogin.Controls.Add(this.cmbRole);
            this.cardLogin.Controls.Add(this.btnLogin);
            this.cardLogin.Controls.Add(this.btnRequest);
            this.cardLogin.Controls.Add(this.lblNote);
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(40, 56);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(52, 52);
            this.picLogo.TabIndex = 3;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Location = new System.Drawing.Point(40, 124);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.TabIndex = 4;
            this.lblBrandName.Text = "CareFirst Clinic";
            // 
            // lblBrandTag1
            // 
            this.lblBrandTag1.AutoSize = true;
            this.lblBrandTag1.Location = new System.Drawing.Point(42, 166);
            this.lblBrandTag1.Name = "lblBrandTag1";
            this.lblBrandTag1.TabIndex = 5;
            this.lblBrandTag1.Text = "Clinic Appointment and";
            // 
            // lblBrandTag2
            // 
            this.lblBrandTag2.AutoSize = true;
            this.lblBrandTag2.Location = new System.Drawing.Point(42, 188);
            this.lblBrandTag2.Name = "lblBrandTag2";
            this.lblBrandTag2.TabIndex = 6;
            this.lblBrandTag2.Text = "Patient Records System";
            // 
            // lblFeat1
            // 
            this.lblFeat1.AutoSize = true;
            this.lblFeat1.Location = new System.Drawing.Point(42, 420);
            this.lblFeat1.Name = "lblFeat1";
            this.lblFeat1.TabIndex = 7;
            this.lblFeat1.Text = "Appointment scheduling";
            // 
            // lblFeat2
            // 
            this.lblFeat2.AutoSize = true;
            this.lblFeat2.Location = new System.Drawing.Point(42, 448);
            this.lblFeat2.Name = "lblFeat2";
            this.lblFeat2.TabIndex = 8;
            this.lblFeat2.Text = "Patient and visit records";
            // 
            // lblFeat3
            // 
            this.lblFeat3.AutoSize = true;
            this.lblFeat3.Location = new System.Drawing.Point(42, 476);
            this.lblFeat3.Name = "lblFeat3";
            this.lblFeat3.TabIndex = 9;
            this.lblFeat3.Text = "Billing and receipts";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(28, 26);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Text = "Welcome back";
            this.lblWelcome.Tag = "title";
            // 
            // lblSignIn
            // 
            this.lblSignIn.AutoSize = true;
            this.lblSignIn.Location = new System.Drawing.Point(30, 62);
            this.lblSignIn.Name = "lblSignIn";
            this.lblSignIn.TabIndex = 11;
            this.lblSignIn.Text = "Sign in to your account";
            this.lblSignIn.Tag = "muted";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(28, 106);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 12;
            this.lblUsername.Text = "Username";
            this.lblUsername.Tag = "muted";
            // 
            // txtUsername
            // 
            this.txtUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtUsername.Location = new System.Drawing.Point(28, 126);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(344, 38);
            this.txtUsername.TabIndex = 13;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(28, 176);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 14;
            this.lblPassword.Text = "Password";
            this.lblPassword.Tag = "muted";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(28, 196);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(344, 38);
            this.txtPassword.TabIndex = 15;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(28, 246);
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 16;
            this.lblRole.Text = "Sign in as (demo only)";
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
            this.cmbRole.Location = new System.Drawing.Point(28, 266);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(344, 25);
            this.cmbRole.TabIndex = 17;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(28, 316);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(344, 44);
            this.btnLogin.TabIndex = 18;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnRequest
            // 
            this.btnRequest.Kind = ClinicSystem.UI.Controls.ButtonKind.Ghost;
            this.btnRequest.Location = new System.Drawing.Point(28, 368);
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Size = new System.Drawing.Size(344, 34);
            this.btnRequest.TabIndex = 19;
            this.btnRequest.Text = "Patient? Request an appointment";
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(28, 410);
            this.lblNote.Name = "lblNote";
            this.lblNote.TabIndex = 20;
            this.lblNote.Text = "UI prototype: no real authentication.";
            this.lblNote.Tag = "muted";
            // 
            // frmLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login - Clinic Appointment and Patient Records System";
            this.AcceptButton = this.btnLogin;
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.cardLogin.ResumeLayout(false);
            this.cardLogin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlBrand;
        private ClinicSystem.UI.Controls.RoundedPanel cardLogin;
        private ClinicSystem.UI.Controls.LogoPlaceholder picLogo;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandTag1;
        private System.Windows.Forms.Label lblBrandTag2;
        private System.Windows.Forms.Label lblFeat1;
        private System.Windows.Forms.Label lblFeat2;
        private System.Windows.Forms.Label lblFeat3;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblUsername;
        private ClinicSystem.UI.Controls.ModernTextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private ClinicSystem.UI.Controls.ModernTextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private ClinicSystem.UI.Controls.ModernButton btnLogin;
        private ClinicSystem.UI.Controls.ModernButton btnRequest;
        private System.Windows.Forms.Label lblNote;
    }
}
