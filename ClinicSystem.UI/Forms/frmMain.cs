
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Data;
using ClinicSystem.UI.Pages;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    public partial class frmMain : Form
    {
        private readonly Dictionary<string, SidebarButton> _navButtons =
            new Dictionary<string, SidebarButton>();

        private readonly UserRole _role;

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

        private class SearchHit
        {
            public string Category;
            public string Title;
            public string Detail;
            public string NavKey;
        }

        private sealed class SearchClickFilter : IMessageFilter
        {
            private readonly frmMain _form;

            public SearchClickFilter(frmMain form)
            {
                _form = form;
            }

            public bool PreFilterMessage(ref Message m)
            {
                const int WM_LBUTTONDOWN = 0x0201;

                if (m.Msg == WM_LBUTTONDOWN &&
                    _form._pnlResults != null &&
                    _form._pnlResults.Visible)
                {
                    _form.HideResultsIfClickedOutside();
                }

                return false;
            }
        }

        private Panel _pnlResults;
        private ListBox _lstResults;
        private bool _suppressSearch;
        private SearchClickFilter _clickFilter;

        // ---------------------------------------------------------
        // GLOBAL SEARCH
        // ---------------------------------------------------------

        private void BuildGlobalSearch()
        {
            switch (_role)
            {
                case UserRole.Administrator:
                    txtGlobalSearch.PlaceholderText =
                        "Search users, providers...";
                    break;

                case UserRole.Provider:
                    txtGlobalSearch.PlaceholderText =
                        "Search visit history...";
                    break;

                default:
                    txtGlobalSearch.PlaceholderText =
                        "Search patients, appointments...";
                    break;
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

            _lstResults.MouseClick += delegate (object s, MouseEventArgs e)
            {
                int index = _lstResults.IndexFromPoint(e.Location);

                if (index >= 0)
                {
                    _lstResults.SelectedIndex = index;
                    OpenSelectedHit();
                }
            };

            _pnlResults = new Panel
            {
                Visible = false,
                BackColor = AppTheme.Border,
                Padding = new Padding(1)
            };

            _pnlResults.Controls.Add(_lstResults);
            pnlMain.Controls.Add(_pnlResults);
            _pnlResults.BringToFront();

            txtGlobalSearch.TextChanged += delegate
            {
                if (!_suppressSearch)
                    UpdateResults();
            };

            txtGlobalSearch.InnerKeyDown += TxtGlobalSearch_KeyDown;

            txtGlobalSearch.InnerLeave += delegate
            {
                BeginInvoke(new Action(HideResultsIfFocusLost));
            };

            _clickFilter = new SearchClickFilter(this);

            Application.AddMessageFilter(_clickFilter);

            FormClosed += delegate
            {
                Application.RemoveMessageFilter(_clickFilter);
            };

            Deactivate += delegate
            {
                HideResults();
            };
        }

        private static bool Has(string text, string query)
        {
            return (text ?? "").IndexOf(
                query,
                StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ---------------------------------------------------------
        // DATABASE SEARCH
        // ---------------------------------------------------------

        private List<SearchHit> FindHits(string query)
        {
            List<SearchHit> hits = new List<SearchHit>();

            if (string.IsNullOrWhiteSpace(query))
                return hits;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    if (_role == UserRole.Administrator)
                    {
                        SearchUsers(connection, query, hits);
                        SearchProviders(connection, query, hits);
                    }
                    else if (_role == UserRole.Receptionist)
                    {
                        SearchPatients(connection, query, hits);
                        SearchAppointments(connection, query, hits);
                        SearchInvoices(connection, query, hits);
                    }
                    else if (_role == UserRole.Provider)
                    {
                        SearchProviderVisits(connection, query, hits);
                    }
                }
            }
            catch (SqlException)
            {
                HideResults();

                MessageBox.Show(
                    "Search is temporarily unavailable because of a database error. Please check your connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                HideResults();

                MessageBox.Show(
                    "An unexpected error occurred while searching. Please try again.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return hits;
        }

        private void SearchUsers(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    u.FullName,
                    u.Username,
                    r.RoleName,
                    CASE WHEN u.IsActive = 1
                        THEN 'Active' ELSE 'Inactive' END AS UserStatus
                FROM dbo.Users u
                INNER JOIN dbo.Roles r
                    ON u.RoleId = r.RoleId
                WHERE
                    u.FullName LIKE @Query
                    OR u.Username LIKE @Query
                ORDER BY u.FullName;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(new SearchHit
                        {
                            Category = "User",
                            Title = reader["FullName"].ToString(),
                            Detail =
                                reader["Username"] + "  |  " +
                                reader["RoleName"] + "  |  " +
                                reader["UserStatus"],
                            NavKey = "Users"
                        });
                    }
                }
            }
        }

        private void SearchProviders(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    u.FullName,
                    p.Specialty,
                    p.ContactNumber
                FROM dbo.Providers p
                INNER JOIN dbo.Users u
                    ON p.UserId = u.UserId
                WHERE
                    u.FullName LIKE @Query
                    OR p.Specialty LIKE @Query
                    OR p.ContactNumber LIKE @Query
                ORDER BY u.FullName;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(new SearchHit
                        {
                            Category = "Provider",
                            Title = reader["FullName"].ToString(),
                            Detail =
                                reader["Specialty"] + "  |  " +
                                reader["ContactNumber"],
                            NavKey = "Providers"
                        });
                    }
                }
            }
        }

        private void SearchPatients(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    PatientNumber,
                    FullName,
                    ContactNumber
                FROM dbo.Patients
                WHERE
                    FullName LIKE @Query
                    OR PatientNumber LIKE @Query
                    OR ContactNumber LIKE @Query
                ORDER BY FullName;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(new SearchHit
                        {
                            Category = "Patient",
                            Title = reader["FullName"].ToString(),
                            Detail =
                                reader["PatientNumber"] + "  |  " +
                                reader["ContactNumber"],
                            NavKey = "Patients"
                        });
                    }
                }
            }
        }

        private void SearchAppointments(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    a.AppointmentId,
                    a.StartTime,
                    p.FullName AS PatientName,
                    p.PatientNumber,
                    u.FullName AS ProviderName,
                    s.StatusName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                INNER JOIN dbo.Users u
                    ON pr.UserId = u.UserId
                INNER JOIN dbo.AppointmentStatuses s
                    ON a.StatusId = s.StatusId
                WHERE
                    p.FullName LIKE @Query
                    OR p.PatientNumber LIKE @Query
                    OR u.FullName LIKE @Query
                    OR s.StatusName LIKE @Query
                ORDER BY a.StartTime DESC;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime startTime =
                            Convert.ToDateTime(reader["StartTime"]);

                        hits.Add(new SearchHit
                        {
                            Category = "Appointment",
                            Title = reader["PatientName"].ToString(),
                            Detail =
                                reader["PatientNumber"] + "  |  " +
                                startTime.ToString("MMM dd, yyyy hh:mm tt") +
                                "  |  " +
                                reader["ProviderName"] + "  |  " +
                                reader["StatusName"],
                            NavKey = "Appointments"
                        });
                    }
                }
            }
        }

        private void SearchInvoices(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    i.InvoiceNumber,
                    p.FullName,
                    i.InvoiceDate
                FROM dbo.Invoices i
                INNER JOIN dbo.Appointments a
                    ON i.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                WHERE
                    i.InvoiceNumber LIKE @Query
                    OR p.FullName LIKE @Query
                ORDER BY i.InvoiceDate DESC;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(new SearchHit
                        {
                            Category = "Invoice",
                            Title = reader["InvoiceNumber"].ToString(),
                            Detail =
                                reader["FullName"] + "  |  " +
                                Convert.ToDateTime(reader["InvoiceDate"])
                                    .ToString("MMM dd, yyyy"),
                            NavKey = "Billing"
                        });
                    }
                }
            }
        }

        private void SearchProviderVisits(
            SqlConnection connection,
            string query,
            List<SearchHit> hits)
        {
            string sql = @"
                SELECT TOP 8
                    v.VisitDate,
                    p.FullName AS PatientName,
                    p.PatientNumber,
                    a.AppointmentId,
                    v.IsComplete
                FROM dbo.Visits v
                INNER JOIN dbo.Appointments a
                    ON v.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patients p
                    ON a.PatientId = p.PatientId
                INNER JOIN dbo.Providers pr
                    ON a.ProviderId = pr.ProviderId
                WHERE pr.UserId = @UserId
                  AND (
                      p.FullName LIKE @Query
                      OR p.PatientNumber LIKE @Query
                      OR v.ChiefComplaint LIKE @Query
                  )
                ORDER BY v.VisitDate DESC;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value =
                    UiSession.UserId;

                command.Parameters.Add(
                    "@Query", SqlDbType.NVarChar, 102)
                    .Value = "%" + query + "%";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(new SearchHit
                        {
                            Category = "Visit",
                            Title = reader["PatientName"].ToString(),
                            Detail =
                                reader["PatientNumber"] + "  |  " +
                                Convert.ToDateTime(reader["VisitDate"])
                                    .ToString("MMM dd, yyyy") + "  |  " +
                                (Convert.ToBoolean(reader["IsComplete"])
                                    ? "Completed" : "Draft"),
                            NavKey = "History"
                        });
                    }
                }
            }
        }

        // ---------------------------------------------------------
        // SEARCH RESULTS
        // ---------------------------------------------------------

        private void UpdateResults()
        {
            string query = txtGlobalSearch.Text.Trim();

            if (query.Length == 0)
            {
                HideResults();
                return;
            }

            List<SearchHit> hits = FindHits(query);

            if (_pnlResults == null || !_pnlResults.Visible &&
                hits.Count == 0)
                return;

            if (hits.Count > 8)
                hits = hits.GetRange(0, 8);

            if (hits.Count == 0)
            {
                hits.Add(new SearchHit
                {
                    Category = "",
                    Title = "No results found",
                    Detail = "Try a different name or number",
                    NavKey = null
                });
            }

            _lstResults.BeginUpdate();
            _lstResults.Items.Clear();

            foreach (SearchHit hit in hits)
                _lstResults.Items.Add(hit);

            _lstResults.SelectedIndex =
                hits[0].NavKey != null ? 0 : -1;

            _lstResults.EndUpdate();

            Point point = pnlMain.PointToClient(
                txtGlobalSearch.Parent.PointToScreen(
                    new Point(
                        txtGlobalSearch.Left,
                        txtGlobalSearch.Bottom + 2)));

            int width = Math.Max(txtGlobalSearch.Width, 360);

            int left = Math.Min(
                point.X,
                pnlMain.ClientSize.Width - width - 8);

            _pnlResults.SetBounds(
                Math.Max(8, left),
                point.Y,
                width,
                hits.Count * _lstResults.ItemHeight + 2);

            _pnlResults.Visible = true;
            _pnlResults.BringToFront();
        }

        private void HideResults()
        {
            if (_pnlResults != null)
                _pnlResults.Visible = false;
        }

        private void HideResultsIfFocusLost()
        {
            if (IsDisposed || _pnlResults == null)
                return;

            if (!txtGlobalSearch.ContainsFocus &&
                !_lstResults.Focused)
            {
                HideResults();
            }
        }

        private void HideResultsIfClickedOutside()
        {
            Point position = Cursor.Position;

            bool inList =
                _pnlResults.RectangleToScreen(
                    _pnlResults.ClientRectangle).Contains(position);

            bool inBox =
                txtGlobalSearch.RectangleToScreen(
                    txtGlobalSearch.ClientRectangle).Contains(position);

            if (!inList && !inBox)
                HideResults();
        }

        private void LstResults_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            int index = _lstResults.IndexFromPoint(e.Location);

            if (index >= 0 &&
                index != _lstResults.SelectedIndex &&
                ((SearchHit)_lstResults.Items[index]).NavKey != null)
            {
                _lstResults.SelectedIndex = index;
            }
        }

        private void TxtGlobalSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (!_pnlResults.Visible)
            {
                if (e.KeyCode == Keys.Down &&
                    txtGlobalSearch.Text.Trim().Length > 0)
                {
                    UpdateResults();
                }

                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Down:
                    if (_lstResults.SelectedIndex <
                        _lstResults.Items.Count - 1 &&
                        _lstResults.Items.Count > 0 &&
                        ((SearchHit)_lstResults.Items[0]).NavKey != null)
                    {
                        _lstResults.SelectedIndex++;
                    }

                    e.Handled = e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                    if (_lstResults.SelectedIndex > 0)
                        _lstResults.SelectedIndex--;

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
            SearchHit hit = _lstResults.SelectedItem as SearchHit;

            if (hit == null || hit.NavKey == null)
                return;

            HideResults();

            _suppressSearch = true;
            txtGlobalSearch.Text = "";
            _suppressSearch = false;

            NavigateTo(hit.NavKey);

            if (pnlContent.Controls.Count > 0)
            {
                BasePage page =
                    pnlContent.Controls[0] as BasePage;

                if (page != null)
                    page.ApplySearch(hit.Title);
            }
        }

        private void LstResults_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            SearchHit hit =
                (SearchHit)_lstResults.Items[e.Index];

            bool selected =
                (e.State & DrawItemState.Selected) ==
                DrawItemState.Selected &&
                hit.NavKey != null;

            using (SolidBrush back = new SolidBrush(
                selected ? AppTheme.InfoLight : AppTheme.Card))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }

            using (Pen line = new Pen(AppTheme.Border))
            {
                e.Graphics.DrawLine(
                    line,
                    e.Bounds.Left,
                    e.Bounds.Bottom - 1,
                    e.Bounds.Right,
                    e.Bounds.Bottom - 1);
            }

            Rectangle bounds = e.Bounds;
            int x = bounds.Left + 14;

            if (!string.IsNullOrEmpty(hit.Category))
            {
                Size tag = TextRenderer.MeasureText(
                    hit.Category,
                    AppTheme.SmallBold);

                Rectangle tagRect = new Rectangle(
                    x,
                    bounds.Top + 14,
                    tag.Width + 6,
                    18);

                using (SolidBrush tagBrush =
                    new SolidBrush(AppTheme.InfoLight))
                {
                    e.Graphics.FillRectangle(tagBrush, tagRect);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    hit.Category,
                    AppTheme.SmallBold,
                    tagRect,
                    AppTheme.Secondary,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding);

                x = tagRect.Right + 12;
            }

            Rectangle titleRect = new Rectangle(
                x, bounds.Top + 5,
                bounds.Right - x - 8, 20);

            Rectangle detailRect = new Rectangle(
                x, bounds.Top + 25,
                bounds.Right - x - 8, 18);

            TextRenderer.DrawText(
                e.Graphics,
                hit.Title,
                AppTheme.BodyBold,
                titleRect,
                hit.NavKey == null
                    ? AppTheme.TextSecondary
                    : AppTheme.Primary,
                TextFormatFlags.Left |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding);

            TextRenderer.DrawText(
                e.Graphics,
                hit.Detail,
                AppTheme.Small,
                detailRect,
                AppTheme.TextSecondary,
                TextFormatFlags.Left |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding);
        }

        // ---------------------------------------------------------
        // ROLE-BASED NAVIGATION
        // ---------------------------------------------------------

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
                        new[] { "Settings", "Settings" }
                    };

                case UserRole.Provider:
                    return new[]
                    {
                        new[] { "Dashboard", "Dashboard" },
                        new[] { "Today", "My Schedule" },
                        new[] { "Visits", "Visit Records" },
                        new[] { "History", "Visit History" }
                    };

                default:
                    return new[]
                    {
                        new[] { "Dashboard", "Dashboard" },
                        new[] { "Patients", "Patients" },
                        new[] { "Appointments", "Appointments" },
                        new[] { "Today", "Today's Schedule" },
                        new[] { "Billing", "Billing" },
                        new[] { "Reports", "Reports" }
                    };
            }
        }

        private void StyleShell()
        {
            pnlSidebar.BackColor = AppTheme.SidebarBackground;
            pnlBrand.BackColor = AppTheme.SidebarBackground;
            pnlNav.BackColor = AppTheme.SidebarBackground;
            btnLogout.BackColor = AppTheme.SidebarBackground;

            lblClinicName.Font =
                new Font("Segoe UI Semibold", 12.5f);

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

            LoadClinicName();
        }

        private void LoadClinicName()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT SettingValue
                      FROM dbo.ClinicSettings
                      WHERE SettingKey = 'ClinicName';",
                    connection))
                {
                    connection.Open();

                    object value = command.ExecuteScalar();

                    if (value != null &&
                        value != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(value.ToString()))
                    {
                        lblClinicName.Text = value.ToString();
                    }
                }
            }
            catch (SqlException)
            {
                // Keep the default clinic name if the database is unavailable.
            }
            catch (Exception)
            {
                // Keep the default clinic name if an unexpected error occurs.
            }
        }

        private void BuildNavigation()
        {
            string[][] items = NavItemsFor(_role);

            pnlNav.SuspendLayout();

            for (int i = items.Length - 1; i >= 0; i--)
            {
                SidebarButton button = new SidebarButton();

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

        // ---------------------------------------------------------
        // PAGE NAVIGATION
        // ---------------------------------------------------------

        private void frmMain_Load(object sender, EventArgs e)
        {
            NavigateTo("Dashboard");
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            SidebarButton button = sender as SidebarButton;

            if (button != null)
                NavigateTo(button.NavKey);
        }

        private void NavigateTo(string key)
        {
            if (!_navButtons.ContainsKey(key))
                return;

            foreach (KeyValuePair<string, SidebarButton> pair
                in _navButtons)
            {
                pair.Value.Active = pair.Key == key;
            }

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

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            pnlContent.ResumeLayout();
        }

        private BasePage CreatePage(string key)
        {
            switch (key)
            {
                case "Users":
                    return new ucUsers();

                case "Providers":
                    return new ucProviders();

                case "Reports":
                    return new ucReports(_role);

                case "Settings":
                    return new ucSettings();

                case "Patients":
                    return new ucPatients();

                case "Appointments":
                    return new ucAppointments();

                case "Today":
                    return new ucTodaySchedule(_role);

                case "Billing":
                    return new ucBilling();

                case "Visits":
                    return new ucVisitRecords();

                case "History":
                    return new ucVisitHistory();

                default:
                    return new ucDashboard(_role);
            }
        }

        // ---------------------------------------------------------
        // LOGOUT
        // ---------------------------------------------------------

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Log out of the system?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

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
