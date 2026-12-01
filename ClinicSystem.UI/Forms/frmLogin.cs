using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Login screen (UI only). The "Sign in as" box is a demo helper so the group can show
    /// the menus of each role; real authentication is not part of this UI work.
    /// </summary>
    public partial class frmLogin : Form
    {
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

            cmbRole.SelectedIndex = 1;
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            // Optional actor "Patient": request an appointment without logging in.
            using (var form = new frmBookAppointment(BookingMode.Request, null))
                form.ShowDialog(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter your username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UiSession.SignInAs((UserRole)Enum.Parse(typeof(UserRole), cmbRole.Text));
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
