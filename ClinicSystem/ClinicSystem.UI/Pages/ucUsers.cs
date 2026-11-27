using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>User management (Administrator): create, edit, deactivate users and assign roles.</summary>
    public partial class ucUsers : BasePage
    {
        public ucUsers()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "User Management";
            PageBreadcrumb = "Home  /  User Management";

            GridHelper.Fill(dgvUsers, DemoData.Users());
            ThemeHelper.EnableStatusColors(dgvUsers, "colStatus");
            cmbRole.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbRole.SelectedIndexChanged += delegate { ApplyFilters(); };
            dgvUsers.SelectionChanged += delegate { UpdateToggleText(); };
            Load += delegate { ApplyFilters(); };
        }

        private void ApplyFilters()
        {
            int shown = GridHelper.Filter(dgvUsers, txtSearch.Text, "colRole", cmbRole.Text);
            lblCount.Text = shown + " user(s)";
        }

        private void UpdateToggleText()
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);
            btnToggleActive.Text = (row != null && GridHelper.Cell(row, 3) == "Inactive") ? "Activate" : "Deactivate";
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new frmUserEditor(null))
                form.ShowDialog(FindForm());
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);
            if (row == null)
            {
                MessageBox.Show("Please select a user first.", "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmUserEditor(new[] { GridHelper.Cell(row, 0), GridHelper.Cell(row, 1), GridHelper.Cell(row, 2), GridHelper.Cell(row, 3) }))
                form.ShowDialog(FindForm());
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvUsers);
            if (row == null)
            {
                MessageBox.Show("Please select a user first.", "User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool deactivate = GridHelper.Cell(row, 3) == "Active";
            string question = deactivate
                ? "Deactivate " + GridHelper.Cell(row, 0) + "? They will no longer be able to log in."
                : "Activate " + GridHelper.Cell(row, 0) + " again?";
            if (MessageBox.Show(question, "User", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                row.Cells[3].Value = deactivate ? "Inactive" : "Active";
                UpdateToggleText();
            }
        }
    }
}
