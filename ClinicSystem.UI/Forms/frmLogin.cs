
using System;
using System.Drawing;
using System.Data.SqlClient;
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

            pnlBrand.BackColor = Color.White;
            lblBrandName.Font = new Font("Segoe UI Semibold", 20f);
            lblBrandName.ForeColor = AppTheme.Primary;

            lblBrandTag1.Font = AppTheme.Body;
            lblBrandTag1.ForeColor = AppTheme.TextMain;

            lblBrandTag2.Font = AppTheme.Body;
            lblBrandTag2.ForeColor = AppTheme.TextMain;

            foreach (Label l in new[] { lblFeat1, lblFeat2, lblFeat3 })
            {
                l.Font = AppTheme.BodyBold;
                l.ForeColor = AppTheme.Primary;
            }

            foreach (Label l in new[]
            {
                lblBrandName,
                lblBrandTag1,
                lblBrandTag2,
                lblFeat1,
                lblFeat2,
                lblFeat3
            })
            {
                l.BackColor = Color.Transparent;
            }

            lblRoleStatus.Font = AppTheme.BodyBold;
            lblRoleStatus.ForeColor = AppTheme.Success;
            lblRoleStatus.Visible = false;

            _redirectTimer.Tick += RedirectTimer_Tick;

            FormClosed += delegate
            {
                _redirectTimer.Dispose();
            };
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            using (var form = new frmBookAppointment(BookingMode.Request, null))
            {
                form.ShowDialog(this);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblRoleStatus.Visible = false;

            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text == "")
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DemoAccount account;

            try
            {
                account = UserAuthentication.Authenticate(
                    txtUsername.Text.Trim(),
                    txtPassword.Text);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to connect to the clinic database. Please check that SQL Server is running and try again.",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Text = "";
                txtPassword.Focus();

                return;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while signing in. Please try again. If the problem continues, contact the system administrator.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Text = "";
                txtPassword.Focus();

                return;
            }

            if (account == null)
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Text = "";
                txtPassword.Focus();

                return;
            }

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

        private void picLogo_Click(object sender, EventArgs e)
        {
        }

        private void txtPassword_Load(object sender, EventArgs e)
        {
        }
    }
}
