using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Pages;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Main dashboard shell: dark sidebar + top bar + content area.
    /// The sidebar shows only the menus allowed for the logged-in role (see the project documentation):
    ///   Administrator: Dashboard, Providers, User Management, Reports, Settings
    ///   Receptionist : Dashboard, Patients, Appointments, Today's Schedule, Billing, Reports
    ///   Provider     : Dashboard, My Schedule, Visit Records, Visit History
    /// (Taken from the use case diagram.)
    /// </summary>
    public partial class frmMain : Form
    {
        private readonly Dictionary<string, SidebarButton> _navButtons = new Dictionary<string, SidebarButton>();
        private readonly UserRole _role;

        /// <summary>True when the user chose Logout (so the login screen is shown again).</summary>
        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            _role = UiSession.Role;
            InitializeComponent();
            ThemeHelper.Apply(this);
            StyleShell();
            BuildNavigation();
        }

        /// <summary>Key, text for each role. Order = order shown in the sidebar.</summary>
        private static string[][] NavItemsFor(UserRole role)
        {
            switch (role)
            {
                case UserRole.Administrator:
                    return new[]
                    {
                        new[] { "Dashboard", "Dashboard" },
                        new[] { "Providers", "Providers" },
                        new[] { "Users", "User Management" },
                        new[] { "Reports", "Reports" },
                        new[] { "Settings", "Settings" },
                    };
                case UserRole.Provider:
                    return new[]
                    {
                        new[] { "Dashboard", "Dashboard" },
                        new[] { "Today", "My Schedule" },
                        new[] { "Visits", "Visit Records" },
                        new[] { "History", "Visit History" },
                    };
                default:
                    return new[]
                    {
                        new[] { "Dashboard", "Dashboard" },
                        new[] { "Patients", "Patients" },
                        new[] { "Appointments", "Appointments" },
                        new[] { "Today", "Today's Schedule" },
                        new[] { "Billing", "Billing" },
                        new[] { "Reports", "Reports" },
                    };
            }
        }

        private void StyleShell()
        {
            pnlSidebar.BackColor = AppTheme.SidebarBackground;
            pnlBrand.BackColor = AppTheme.SidebarBackground;
            pnlNav.BackColor = AppTheme.SidebarBackground;
            btnLogout.BackColor = AppTheme.SidebarBackground;

            lblClinicName.Font = new Font("Segoe UI Semibold", 12.5f);
            lblClinicName.ForeColor = Color.White;
            lblClinicTagline.Font = AppTheme.Small;
            lblClinicTagline.ForeColor = AppTheme.SidebarMuted;

            lblPageTitle.Font = AppTheme.PageTitle;
            lblPageTitle.ForeColor = AppTheme.Primary;
            lblBreadcrumb.Font = AppTheme.Small;
            lblBreadcrumb.ForeColor = AppTheme.TextSecondary;

            lblUserName.Font = AppTheme.BodyBold;
            lblUserName.ForeColor = AppTheme.TextMain;
            lblUserRole.Font = AppTheme.SmallBold;
            lblUserRole.ForeColor = AppTheme.Accent;

            lblUserName.Text = UiSession.UserName;
            lblUserRole.Text = _role.ToString();
            picAvatar.Initials = UiSession.Initials;

            pnlContent.BackColor = AppTheme.Background;
        }

        private void BuildNavigation()
        {
            // Docked-top controls stack in reverse add order, so add from last to first.
            string[][] items = NavItemsFor(_role);
            pnlNav.SuspendLayout();
            for (int i = items.Length - 1; i >= 0; i--)
            {
                var button = new SidebarButton();
                button.NavKey = items[i][0];
                button.Text = items[i][1];
                button.Dock = DockStyle.Top;
                button.Height = 46;
                button.Name = "nav" + items[i][0];
                button.Click += NavButton_Click;
                pnlNav.Controls.Add(button);
                _navButtons[button.NavKey] = button;
            }
            pnlNav.ResumeLayout();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            NavigateTo("Dashboard");
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            NavigateTo(((SidebarButton)sender).NavKey);
        }

        /// <summary>Highlights the sidebar button and swaps the page in the content area.</summary>
        private void NavigateTo(string key)
        {
            foreach (KeyValuePair<string, SidebarButton> pair in _navButtons)
                pair.Value.Active = pair.Key == key;

            BasePage page = CreatePage(key);
            lblPageTitle.Text = page.PageTitle;
            lblBreadcrumb.Text = page.PageBreadcrumb;

            pnlContent.SuspendLayout();
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }
            pnlContent.Controls.Add(page);
            pnlContent.ResumeLayout();
        }

        private BasePage CreatePage(string key)
        {
            switch (key)
            {
                case "Users": return new ucUsers();
                case "Providers": return new ucProviders();
                case "Reports": return new ucReports(_role);
                case "Settings": return new ucSettings();
                case "Patients": return new ucPatients();
                case "Appointments": return new ucAppointments();
                case "Today": return new ucTodaySchedule(_role);
                case "Billing": return new ucBilling();
                case "Visits": return new ucVisitRecords();
                case "History": return new ucVisitHistory();
                default: return new ucDashboard(_role);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Log out of the system?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }
    }
}
