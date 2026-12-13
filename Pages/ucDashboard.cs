using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Dashboard: today's schedule and waiting patients as alerts, with cards that fit the role.</summary>
    public partial class ucDashboard : BasePage
    {
        public ucDashboard() : this(UserRole.Receptionist)
        {
        }

        public ucDashboard(UserRole role)
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Dashboard";
            PageBreadcrumb = "Home  /  Dashboard";

            switch (role)
            {
                case UserRole.Administrator:
                    SetCards("Today's Appointments", "24", "Active Providers", "2", "Active Users", "4", "Billing Today", "\u20B118,400");
                    break;
                case UserRole.Provider:
                    SetCards("My Appointments Today", "9", "Waiting for Me", "1", "Completed Today", "4", "Notes to Complete", "2");
                    break;
                default:
                    SetCards("Today's Appointments", "24", "Waiting Patients", "2", "Checked In", "5", "Unpaid Invoices", "7");
                    break;
            }

            GridHelper.Fill(dgvSchedule, ScheduleFor(role));
            GridHelper.Fill(dgvWaiting, DemoData.Waiting());
            ThemeHelper.EnableStatusColors(dgvSchedule, "colStatus");
        }

        private static object[][] ScheduleFor(UserRole role)
        {
            // Time, Patient, Provider, Status
            var rows = new System.Collections.Generic.List<object[]>();
            foreach (object[] r in DemoData.TodaySchedule())
            {
                if (role == UserRole.Provider && (string)r[2] != "Dr. Sample One") continue;
                rows.Add(new object[] { r[0], r[1], r[2], r[4] });
            }
            return rows.ToArray();
        }

        private void SetCards(string t1, string v1, string t2, string v2, string t3, string v3, string t4, string v4)
        {
            statOne.Title = t1; statOne.Value = v1;
            statTwo.Title = t2; statTwo.Value = v2;
            statThree.Title = t3; statThree.Value = v3;
            statFour.Title = t4; statFour.Value = v4;
        }
    }
}
