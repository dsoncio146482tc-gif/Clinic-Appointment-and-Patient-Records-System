using System;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Create or edit a user account and assign a role (FR-01).</summary>
    public partial class frmUserEditor : Form
    {
        private readonly bool _isNew;

        public frmUserEditor() : this(null)
        {
        }

        /// <param name="row">Full name, username, role, status. Null when adding a new user.</param>
        public frmUserEditor(string[] row)
        {
            _isNew = row == null;
            InitializeComponent();
            ThemeHelper.Apply(this);

            cmbRole.SelectedIndex = 1;
            if (!_isNew)
            {
                lblTitle.Text = "Edit User";
                string first, last;
                SplitName(row[0], out first, out last);
                txtFirstName.Text = first;
                txtLastName.Text = last;
                txtUsername.Text = row[1];
                cmbRole.Text = row[2];
                chkActive.Checked = row[3] == "Active";
                lblNote.Text = "Leave the password blank to keep the current one.";
            }
            else
            {
                lblTitle.Text = "Add User";
            }
        }

        /// <summary>Splits a display name such as "Dr. Sample One" into first name "Sample" and last name "One".</summary>
        private static void SplitName(string fullName, out string first, out string last)
        {
            string name = (fullName ?? "").Trim();
            if (name.StartsWith("Dr. ", StringComparison.OrdinalIgnoreCase))
                name = name.Substring(4).Trim();

            int space = name.LastIndexOf(' ');
            first = space < 0 ? name : name.Substring(0, space).Trim();
            last = space < 0 ? "" : name.Substring(space + 1).Trim();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the user's first and last name.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a username.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_isNew && txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a password.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the user was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
