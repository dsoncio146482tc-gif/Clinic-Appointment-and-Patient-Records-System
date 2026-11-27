using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Patient list. Receptionists register patients; Providers only view their patients.</summary>
    public partial class ucPatients : BasePage
    {
        private readonly UserRole _role;

        public ucPatients() : this(UserRole.Receptionist)
        {
        }

        public ucPatients(UserRole role)
        {
            _role = role;
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            bool isProvider = role == UserRole.Provider;
            PageTitle = isProvider ? "My Patients" : "Patients";
            PageBreadcrumb = "Home  /  " + PageTitle;

            GridHelper.Fill(dgvPatients, DemoData.Patients());
            ThemeHelper.EnableStatusColors(dgvPatients, "colStatus");
            cmbStatus.SelectedIndex = 0;

            if (isProvider)
            {
                btnRegister.Visible = false;
                btnMarkInactive.Visible = false;
            }

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbStatus.SelectedIndexChanged += delegate { ApplyFilters(); };
            Load += delegate { ApplyFilters(); };
        }

        private void ApplyFilters()
        {
            int shown = GridHelper.Filter(dgvPatients, txtSearch.Text, "colStatus", cmbStatus.Text);
            lblCount.Text = shown + " patient(s)";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new frmPatientRegistration())
                form.ShowDialog(FindForm());
        }

        private void btnViewProfile_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvPatients);
            if (row == null)
            {
                MessageBox.Show("Please select a patient first.", "View Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmPatientProfile(_role, GridHelper.Cell(row, 0), GridHelper.Cell(row, 1), GridHelper.Cell(row, 2),
                       GridHelper.Cell(row, 3), GridHelper.Cell(row, 4), GridHelper.Cell(row, 5)))
                form.ShowDialog(FindForm());
        }

        private void btnMarkInactive_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvPatients);
            if (row == null)
            {
                MessageBox.Show("Please select a patient first.", "Mark Inactive", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (GridHelper.Cell(row, 5) == "Inactive")
            {
                MessageBox.Show("This patient is already inactive.", "Mark Inactive", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Mark " + GridHelper.Cell(row, 1) + " as inactive?\n\nThe patient will be hidden from new bookings. Past visits and invoices are kept.",
                "Mark Inactive", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                row.Cells[5].Value = "Inactive";
        }
    }
}
