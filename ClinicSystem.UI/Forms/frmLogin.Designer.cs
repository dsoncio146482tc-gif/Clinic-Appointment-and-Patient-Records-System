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
            this.lblFeat3 = new System.Windows.Forms.Label();
            this.lblFeat2 = new System.Windows.Forms.Label();
            this.lblFeat1 = new System.Windows.Forms.Label();
            this.lblBrandTag2 = new System.Windows.Forms.Label();
            this.lblBrandTag1 = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.picLogo = new ClinicSystem.UI.Controls.LogoPlaceholder();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.cardLogin = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnRequest = new ClinicSystem.UI.Controls.ModernButton();
            this.btnLogin = new ClinicSystem.UI.Controls.ModernButton();
            this.txtPassword = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new ClinicSystem.UI.Controls.ModernTextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSignIn = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblRoleStatus = new System.Windows.Forms.Label();
            this.pnlBrand.SuspendLayout();
            this.cardLogin.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFeat3
            // 
            this.lblFeat3.AutoSize = true;
            this.lblFeat3.Location = new System.Drawing.Point(42, 476);
            this.lblFeat3.Name = "lblFeat3";
            this.lblFeat3.Size = new System.Drawing.Size(120, 16);
            this.lblFeat3.TabIndex = 9;
            this.lblFeat3.Text = "Billing and receipts";
            // 
            // lblFeat2
            // 
            this.lblFeat2.AutoSize = true;
            this.lblFeat2.Location = new System.Drawing.Point(42, 448);
            this.lblFeat2.Name = "lblFeat2";
            this.lblFeat2.Size = new System.Drawing.Size(149, 16);
            this.lblFeat2.TabIndex = 8;
            this.lblFeat2.Text = "Patient and visit records";
            // 
            // lblFeat1
            // 
            this.lblFeat1.AutoSize = true;
            this.lblFeat1.Location = new System.Drawing.Point(42, 420);
            this.lblFeat1.Name = "lblFeat1";
            this.lblFeat1.Size = new System.Drawing.Size(150, 16);
            this.lblFeat1.TabIndex = 7;
            this.lblFeat1.Text = "Appointment scheduling";
            // 
            // lblBrandTag2
            // 
            this.lblBrandTag2.AutoSize = true;
            this.lblBrandTag2.Location = new System.Drawing.Point(42, 188);
            this.lblBrandTag2.Name = "lblBrandTag2";
            this.lblBrandTag2.Size = new System.Drawing.Size(151, 16);
            this.lblBrandTag2.TabIndex = 6;
            this.lblBrandTag2.Text = "Patient Records System";
            // 
            // lblBrandTag1
            // 
            this.lblBrandTag1.AutoSize = true;
            this.lblBrandTag1.Location = new System.Drawing.Point(42, 166);
            this.lblBrandTag1.Name = "lblBrandTag1";
            this.lblBrandTag1.Size = new System.Drawing.Size(143, 16);
            this.lblBrandTag1.TabIndex = 5;
            this.lblBrandTag1.Text = "Clinic Appointment and";
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Location = new System.Drawing.Point(40, 124);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(96, 16);
            this.lblBrandName.TabIndex = 4;
            this.lblBrandName.Text = "CareFirst Clinic";
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(40, 56);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(52, 52);
            this.picLogo.TabIndex = 3;
            // 
            // pnlBrand
            // 
            this.pnlBrand.Controls.Add(this.picLogo);
            this.pnlBrand.Controls.Add(this.lblBrandName);
            this.pnlBrand.Controls.Add(this.lblBrandTag1);
            this.pnlBrand.Controls.Add(this.lblBrandTag2);
            this.pnlBrand.Controls.Add(this.lblFeat1);
            this.pnlBrand.Controls.Add(this.lblFeat2);
            this.pnlBrand.Controls.Add(this.lblFeat3);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(380, 560);
            this.pnlBrand.TabIndex = 1;
            // 
            // cardLogin
            // 
            this.cardLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardLogin.Controls.Add(this.lblRoleStatus);
            this.cardLogin.Controls.Add(this.lblWelcome);
            this.cardLogin.Controls.Add(this.lblSignIn);
            this.cardLogin.Controls.Add(this.lblUsername);
            this.cardLogin.Controls.Add(this.txtUsername);
            this.cardLogin.Controls.Add(this.lblPassword);
            this.cardLogin.Controls.Add(this.txtPassword);
            this.cardLogin.Controls.Add(this.btnLogin);
            this.cardLogin.Controls.Add(this.btnRequest);
            this.cardLogin.Controls.Add(this.lblNote);
            this.cardLogin.Location = new System.Drawing.Point(60, 60);
            this.cardLogin.Name = "cardLogin";
            this.cardLogin.Padding = new System.Windows.Forms.Padding(24);
            this.cardLogin.Size = new System.Drawing.Size(400, 440);
            this.cardLogin.TabIndex = 2;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(28, 410);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(215, 16);
            this.lblNote.TabIndex = 20;
            this.lblNote.Tag = "muted";
            this.lblNote.Text = "UI prototype: no real authentication.";
            // 
            // btnRequest
            // 
            this.btnRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRequest.Kind = ClinicSystem.UI.Controls.ButtonKind.Ghost;
            this.btnRequest.Location = new System.Drawing.Point(27, 360);
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Size = new System.Drawing.Size(344, 34);
            this.btnRequest.TabIndex = 19;
            this.btnRequest.Text = "Patient? Request an appointment";
            this.btnRequest.UseVisualStyleBackColor = false;
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLogin.Location = new System.Drawing.Point(27, 308);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(344, 44);
            this.btnLogin.TabIndex = 18;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtPassword.Location = new System.Drawing.Point(28, 196);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(344, 38);
            this.txtPassword.TabIndex = 15;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(28, 176);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(67, 16);
            this.lblPassword.TabIndex = 14;
            this.lblPassword.Tag = "muted";
            this.lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtUsername.Location = new System.Drawing.Point(28, 126);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(344, 38);
            this.txtUsername.TabIndex = 13;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(28, 106);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(70, 16);
            this.lblUsername.TabIndex = 12;
            this.lblUsername.Tag = "muted";
            this.lblUsername.Text = "Username";
            // 
            // lblSignIn
            // 
            this.lblSignIn.AutoSize = true;
            this.lblSignIn.Location = new System.Drawing.Point(30, 62);
            this.lblSignIn.Name = "lblSignIn";
            this.lblSignIn.Size = new System.Drawing.Size(140, 16);
            this.lblSignIn.TabIndex = 11;
            this.lblSignIn.Tag = "muted";
            this.lblSignIn.Text = "Sign in to your account";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(28, 26);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(98, 16);
            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Tag = "title";
            this.lblWelcome.Text = "Welcome back";
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.cardLogin);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(380, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(520, 560);
            this.pnlRight.TabIndex = 0;
            // 
            // lblRoleStatus
            // 
            this.lblRoleStatus.AutoSize = true;
            this.lblRoleStatus.Location = new System.Drawing.Point(35, 248);
            this.lblRoleStatus.Name = "lblRoleStatus";
            this.lblRoleStatus.Size = new System.Drawing.Size(60, 16);
            this.lblRoleStatus.TabIndex = 21;
            this.lblRoleStatus.Text = "fsfsffsfsfs";
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login - Clinic Appointment and Patient Records System";
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.cardLogin.ResumeLayout(false);
            this.cardLogin.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblFeat3;
        private System.Windows.Forms.Label lblFeat2;
        private System.Windows.Forms.Label lblFeat1;
        private System.Windows.Forms.Label lblBrandTag2;
        private System.Windows.Forms.Label lblBrandTag1;
        private System.Windows.Forms.Label lblBrandName;
        private Controls.LogoPlaceholder picLogo;
        private System.Windows.Forms.Panel pnlBrand;
        private Controls.RoundedPanel cardLogin;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblUsername;
        private Controls.ModernTextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private Controls.ModernTextBox txtPassword;
        private Controls.ModernButton btnLogin;
        private Controls.ModernButton btnRequest;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblRoleStatus;
    }
}
