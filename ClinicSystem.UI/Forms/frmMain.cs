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
            BuildGlobalSearch();
        }

        // ------------------------------------------------------------------
        // Top-bar search: results drop down automatically while typing.
        // ------------------------------------------------------------------
        private class SearchHit
        {
            public string Category;   // e.g. "Patient"
            public string Title;      // e.g. "Maria Santos"
            public string Detail;     // e.g. "P-0001  |  0917 000 0001"
            public string NavKey;     // page to open (null = "no results" row)
        }

        private sealed class SearchClickFilter : IMessageFilter
        {
            private readonly frmMain _form;
            public SearchClickFilter(frmMain form) { _form = form; }
            public bool PreFilterMessage(ref Message m)
            {
                const int WM_LBUTTONDOWN = 0x0201;
                if (m.Msg == WM_LBUTTONDOWN && _form._pnlResults.Visible)
                    _form.HideResultsIfClickedOutside();
                return false;
            }
        }

        private Panel _pnlResults;
        private ListBox _lstResults;
        private bool _suppressSearch;
        private SearchClickFilter _clickFilter;

        private void BuildGlobalSearch()
        {
            switch (_role)
            {
                case UserRole.Administrator: txtGlobalSearch.PlaceholderText = "Search users, providers..."; break;
                case UserRole.Provider: txtGlobalSearch.PlaceholderText = "Search visit history..."; break;
                default: txtGlobalSearch.PlaceholderText = "Search patients, appointments..."; break;
            }

            _lstResults = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 46,
                IntegralHeight = false,
                BackColor = AppTheme.Card
            };
            _lstResults.DrawItem += LstResults_DrawItem;
            _lstResults.MouseMove += LstResults_MouseMove;
            _lstResults.MouseClick += delegate(object s, MouseEventArgs e)
            {
                int i = _lstResults.IndexFromPoint(e.Location);
                if (i >= 0) { _lstResults.SelectedIndex = i; OpenSelectedHit(); }
            };

            _pnlResults = new Panel
            {
                Visible = false,
                BackColor = AppTheme.Border,
                Padding = new Padding(1)       // 1px border around the list
            };
            _pnlResults.Controls.Add(_lstResults);
            pnlMain.Controls.Add(_pnlResults);
            _pnlResults.BringToFront();

            txtGlobalSearch.TextChanged += delegate { if (!_suppressSearch) UpdateResults(); };
            txtGlobalSearch.InnerKeyDown += TxtGlobalSearch_KeyDown;
            txtGlobalSearch.InnerLeave += delegate { BeginInvoke(new Action(HideResultsIfFocusLost)); };

            _clickFilter = new SearchClickFilter(this);
            Application.AddMessageFilter(_clickFilter);
            FormClosed += delegate { Application.RemoveMessageFilter(_clickFilter); };
            Deactivate += delegate { HideResults(); };
        }

        private static bool Has(string text, string query)
        {
            return (text ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool AnyCell(object[] row, string query)
        {
            foreach (object cell in row)
                if (Has(Convert.ToString(cell), query)) return true;
            return false;
        }

        /// <summary>Looks through the sample data the current role is allowed to see.</summary>
        private List<SearchHit> FindHits(string query)
        {
            var hits = new List<SearchHit>();

            if (_role == UserRole.Administrator)
            {
                foreach (object[] r in DemoData.Users())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "User", Title = (string)r[0], Detail = r[1] + "  |  " + r[2] + "  |  " + r[3], NavKey = "Users" });
                foreach (object[] r in DemoData.Providers())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "Provider", Title = (string)r[0], Detail = r[1] + "  |  " + r[3] + "  |  " + r[5], NavKey = "Providers" });
            }
            else if (_role == UserRole.Receptionist)
            {
                foreach (object[] r in DemoData.Patients())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "Patient", Title = (string)r[1], Detail = r[0] + "  |  " + r[3] + "  |  " + r[6], NavKey = "Patients" });
                foreach (object[] r in DemoData.Appointments())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "Appointment", Title = (string)r[3], Detail = r[0] + " " + r[1] + "  |  " + r[4] + "  |  " + r[5] + "  |  " + r[6], NavKey = "Appointments" });
                foreach (object[] r in DemoData.Invoices())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "Invoice", Title = (string)r[1], Detail = r[0] + "  |  " + r[3] + "  |  " + r[6], NavKey = "Billing" });
            }
            else
            {
                foreach (object[] r in DemoData.VisitHistory())
                    if (AnyCell(r, query))
                        hits.Add(new SearchHit { Category = "Visit", Title = (string)r[1], Detail = r[0] + "  |  " + r[2] + "  |  " + r[3], NavKey = "History" });
            }
            return hits;
        }

        private void UpdateResults()
        {
            string query = txtGlobalSearch.Text.Trim();
            if (query.Length == 0) { HideResults(); return; }

            List<SearchHit> hits = FindHits(query);
            if (hits.Count > 8) hits = hits.GetRange(0, 8);
            if (hits.Count == 0)
                hits.Add(new SearchHit { Category = "", Title = "No results found", Detail = "Try a different name or number", NavKey = null });

            _lstResults.BeginUpdate();
            _lstResults.Items.Clear();
            foreach (SearchHit h in hits) _lstResults.Items.Add(h);
            _lstResults.SelectedIndex = hits[0].NavKey != null ? 0 : -1;
            _lstResults.EndUpdate();

            // Place the list right under the search box (coordinates relative to pnlMain).
            Point p = pnlMain.PointToClient(txtGlobalSearch.Parent.PointToScreen(
                new Point(txtGlobalSearch.Left, txtGlobalSearch.Bottom + 2)));
            int width = Math.Max(txtGlobalSearch.Width, 360);
            int left = Math.Min(p.X, pnlMain.ClientSize.Width - width - 8);
            _pnlResults.SetBounds(Math.Max(8, left), p.Y, width, hits.Count * _lstResults.ItemHeight + 2);
            _pnlResults.Visible = true;
            _pnlResults.BringToFront();
        }

        private void HideResults()
        {
            if (_pnlResults != null) _pnlResults.Visible = false;
        }

        private void HideResultsIfFocusLost()
        {
            if (IsDisposed || _pnlResults == null) return;
            if (!txtGlobalSearch.ContainsFocus && !_lstResults.Focused) HideResults();
        }

        private void HideResultsIfClickedOutside()
        {
            Point pos = Cursor.Position;
            bool inList = _pnlResults.RectangleToScreen(_pnlResults.ClientRectangle).Contains(pos);
            bool inBox = txtGlobalSearch.RectangleToScreen(txtGlobalSearch.ClientRectangle).Contains(pos);
            if (!inList && !inBox) HideResults();
        }

        private void LstResults_MouseMove(object sender, MouseEventArgs e)
        {
            int i = _lstResults.IndexFromPoint(e.Location);
            if (i >= 0 && i != _lstResults.SelectedIndex && ((SearchHit)_lstResults.Items[i]).NavKey != null)
                _lstResults.SelectedIndex = i;
        }

        private void TxtGlobalSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_pnlResults.Visible)
            {
                if (e.KeyCode == Keys.Down && txtGlobalSearch.Text.Trim().Length > 0) UpdateResults();
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Down:
                    if (_lstResults.SelectedIndex < _lstResults.Items.Count - 1 && ((SearchHit)_lstResults.Items[0]).NavKey != null)
                        _lstResults.SelectedIndex++;
                    e.Handled = e.SuppressKeyPress = true;
                    break;
                case Keys.Up:
                    if (_lstResults.SelectedIndex > 0) _lstResults.SelectedIndex--;
                    e.Handled = e.SuppressKeyPress = true;
                    break;
                case Keys.Enter:
                    OpenSelectedHit();
                    e.Handled = e.SuppressKeyPress = true;
                    break;
                case Keys.Escape:
                    HideResults();
                    e.Handled = e.SuppressKeyPress = true;
                    break;
            }
        }

        private void OpenSelectedHit()
        {
            var hit = _lstResults.SelectedItem as SearchHit;
            if (hit == null || hit.NavKey == null) return;

            HideResults();
            _suppressSearch = true;
            txtGlobalSearch.Text = "";
            _suppressSearch = false;

            NavigateTo(hit.NavKey);
            // Filter the opened page to the chosen result.
            if (pnlContent.Controls.Count > 0)
            {
                var page = pnlContent.Controls[0] as BasePage;
                if (page != null) page.ApplySearch(hit.Title);
            }
        }

        private void LstResults_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var hit = (SearchHit)_lstResults.Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected && hit.NavKey != null;

            using (var back = new SolidBrush(selected ? AppTheme.InfoLight : AppTheme.Card))
                e.Graphics.FillRectangle(back, e.Bounds);
            using (var line = new Pen(AppTheme.Border))
                e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle b = e.Bounds;
            int x = b.Left + 14;
            if (hit.Category.Length > 0)
            {
                Size tag = TextRenderer.MeasureText(hit.Category, AppTheme.SmallBold);
                var tagRect = new Rectangle(x, b.Top + 14, tag.Width + 6, 18);
                using (var tagBrush = new SolidBrush(AppTheme.InfoLight))
                    e.Graphics.FillRectangle(tagBrush, tagRect);
                TextRenderer.DrawText(e.Graphics, hit.Category, AppTheme.SmallBold, tagRect, AppTheme.Secondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                x = tagRect.Right + 12;
            }

            var titleRect = new Rectangle(x, b.Top + 5, b.Right - x - 8, 20);
            var detailRect = new Rectangle(x, b.Top + 25, b.Right - x - 8, 18);
            TextRenderer.DrawText(e.Graphics, hit.Title, AppTheme.BodyBold, titleRect,
                hit.NavKey == null ? AppTheme.TextSecondary : AppTheme.Primary,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(e.Graphics, hit.Detail, AppTheme.Small, detailRect, AppTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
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

            HideResults();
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

        private void txtGlobalSearch_Load(object sender, EventArgs e)
        {

        }
    }
}
