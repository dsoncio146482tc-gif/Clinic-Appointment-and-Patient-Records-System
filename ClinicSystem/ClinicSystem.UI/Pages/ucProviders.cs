using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Pages
{
    /// <summary>Provider list (Administrator): profile, working hours, breaks, blocked time, appointment types.</summary>
    public partial class ucProviders : BasePage
    {
        public ucProviders()
        {
            InitializeComponent();
            ThemeHelper.ApplyTo(this);

            PageTitle = "Providers";
            PageBreadcrumb = "Home  /  Providers";

            GridHelper.Fill(dgvProviders, DemoData.Providers());
            ThemeHelper.EnableStatusColors(dgvProviders, "colStatus");
            cmbStatus.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbStatus.SelectedIndexChanged += delegate { ApplyFilters(); };
            dgvProviders.SelectionChanged += delegate { UpdateToggleText(); };
            Load += delegate { ApplyFilters(); };
        }

        private void ApplyFilters()
        {
            int shown = GridHelper.Filter(dgvProviders, txtSearch.Text, "colStatus", cmbStatus.Text);
            lblCount.Text = shown + " provider(s)";
        }

        private void UpdateToggleText()
        {
            DataGridViewRow row = GridHelper.Selected(dgvProviders);
            btnDeactivate.Text = (row != null && GridHelper.Cell(row, 5) == "Inactive") ? "Activate" : "Deactivate";
        }

        private void btnAddProvider_Click(object sender, EventArgs e)
        {
            using (var form = new frmProviderSetup(null))
                form.ShowDialog(FindForm());
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvProviders);
            if (row == null)
            {
                MessageBox.Show("Please select a provider first.", "Provider", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new frmProviderSetup(new[] { GridHelper.Cell(row, 0), GridHelper.Cell(row, 1), GridHelper.Cell(row, 2), GridHelper.Cell(row, 3), GridHelper.Cell(row, 5) }))
                form.ShowDialog(FindForm());
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GridHelper.Selected(dgvProviders);
            if (row == null)
            {
                MessageBox.Show("Please select a provider first.", "Provider", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool deactivate = GridHelper.Cell(row, 5) == "Active";
            string question = deactivate
                ? "Deactivate " + GridHelper.Cell(row, 0) + "? New appointments cannot be booked with an inactive provider."
                : "Activate " + GridHelper.Cell(row, 0) + " again?";
            if (MessageBox.Show(question, "Provider", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                row.Cells[5].Value = deactivate ? "Inactive" : "Active";
                UpdateToggleText();
            }
        }
    }
}
