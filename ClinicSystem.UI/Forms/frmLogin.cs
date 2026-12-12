using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    public partial class frmLogin : Form
    {
        private DemoAccount _signedInAccount;
        private readonly Timer _redirectTimer = new Timer { Interval = 900 };

        public frmLogin()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            pnlBrand.BackColor = AppTheme.Primary;
            lblBrandName.Font = new Font("Segoe UI Semibold", 20f);
            lblBrandName.ForeColor = Color.White;
            lblBrandTag1.Font = AppTheme.Body;
            lblBrandTag1.ForeColor = AppTheme.SidebarMuted;
            lblBrandTag2.Font = AppTheme.Body;
            lblBrandTag2.ForeColor = AppTheme.SidebarMuted;
            foreach (Label l in new[] { lblFeat1, lblFeat2, lblFeat3 })
            {
                l.Font = AppTheme.Body;
                l.ForeColor = AppTheme.SidebarText;
            }

            // Role status label: hidden until valid credentials are verified
            lblRoleStatus.Font = AppTheme.BodyBold;
            lblRoleStatus.ForeColor = AppTheme.Success;
            lblRoleStatus.Visible = false;

            _redirectTimer.Tick += RedirectTimer_Tick;
            FormClosed += delegate { _redirectTimer.Dispose(); };
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            using (var form = new frmBookAppointment(BookingMode.Request, null))
                form.ShowDialog(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblRoleStatus.Visible = false;

            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DemoAccount account = DemoAuth.Authenticate(txtUsername.Text.Trim(), txtPassword.Text);
            if (account == null)
            {
                // Generic message: do not reveal whether the username or the password was wrong
                MessageBox.Show("Invalid username or password.", "Login",
    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtPassword.Focus();
                return;
            }

            // Valid credentials: show the detected role, lock the form, then redirect
            _signedInAccount = account;
            lblRoleStatus.Text = "Logging in as " + account.Role + "...";
            lblRoleStatus.Visible = true;

            btnLogin.Enabled = false;
            btnRequest.Enabled = false;
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;

            _redirectTimer.Start();
        }

        private void RedirectTimer_Tick(object sender, EventArgs e)
        {
            _redirectTimer.Stop();
            UiSession.SignIn(_signedInAccount);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}