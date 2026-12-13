using System;
using System.Globalization;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>
    /// Manage provider profile and availability (Administrator): Providers, ProviderAvailability
    /// (working days, hours, breaks, slot minutes) and ProviderBlockedTime.
    /// </summary>
    public partial class frmProviderSetup : Form
    {
        private const string NoTime = "-";
        private const string TimeFormat = "hh:mm tt";

        // Used when a day is ticked as "Working" and has no times yet (Start, End, Break Start, Break End, Slot).
        private static readonly string[] DefaultTimes = { "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" };

        private bool _updatingWeekly;

        public frmProviderSetup() : this(null)
        {
        }

        /// <param name="row">Full name, specialty, contact, status. Null when adding a new provider.</param>
        public frmProviderSetup(string[] row)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            // Start, End, Break Start and Break End are drop-down lists of times (hour, minutes and AM/PM).
            string[] times = BuildTimeList();
            foreach (DataGridViewComboBoxColumn col in new DataGridViewComboBoxColumn[] { colStart, colEnd, colBreakStart, colBreakEnd })
                col.Items.AddRange(times);

            GridHelper.Fill(dgvWeekly, DemoData.WeeklyHours());
            GridHelper.Fill(dgvBlocked, DemoData.BlockedTime());
            dgvWeekly.RowTemplate.Height = 30;
            foreach (DataGridViewRow r in dgvWeekly.Rows) r.Height = 30;

            // Hours, breaks, slot length and blocked time can be edited in the grids.
            foreach (DataGridViewColumn col in new DataGridViewColumn[] { colStart, colEnd, colBreakStart, colBreakEnd, colSlot, colBlockFrom, colBlockTo, colBlockReason })
                col.ReadOnly = false;
            dgvBlocked.ReadOnly = false;

            if (row != null)
            {
                string first, last;
                SplitName(row[0], out first, out last);

                Text = "Provider Profile and Schedule";
                txtFirstName.Text = first;
                txtLastName.Text = last;
                txtSpecialty.Text = row[1];
                txtContact.Text = row[2];
                chkActive.Checked = row[3] == "Active";
            }
            else
            {
                lblTitle.Text = "Add Provider";
            }
        }

        /// <summary>"-" (no time) followed by every 15 minutes from 12:00 AM to 11:45 PM, e.g. "09:00 AM", "09:15 AM".</summary>
        private static string[] BuildTimeList()
        {
            var list = new string[1 + 24 * 4];
            list[0] = NoTime;
            DateTime t = new DateTime(2000, 1, 1);
            for (int i = 1; i < list.Length; i++)
            {
                list[i] = t.ToString(TimeFormat, CultureInfo.InvariantCulture);
                t = t.AddMinutes(15);
            }
            return list;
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

        private static bool TryTime(object value, out DateTime time)
        {
            return DateTime.TryParseExact(Convert.ToString(value), TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
        }

        // ---------- Weekly working hours ----------

        // The check box saves its value as soon as it is clicked (not when the cell is left).
        private void dgvWeekly_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvWeekly.IsCurrentCellDirty && dgvWeekly.CurrentCell is DataGridViewCheckBoxCell)
                dgvWeekly.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // Ticking "Working" fills in the default hours; unticking clears them.
        private void dgvWeekly_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_updatingWeekly || e.RowIndex < 0 || e.ColumnIndex != colWorking.Index) return;

            DataGridViewRow row = dgvWeekly.Rows[e.RowIndex];
            bool working = Convert.ToBoolean(row.Cells[colWorking.Index].Value);
            DataGridViewColumn[] timeColumns = { colStart, colEnd, colBreakStart, colBreakEnd, colSlot };

            _updatingWeekly = true;
            try
            {
                for (int i = 0; i < timeColumns.Length; i++)
                {
                    DataGridViewCell cell = row.Cells[timeColumns[i].Index];
                    string current = Convert.ToString(cell.Value);
                    if (!working)
                        cell.Value = NoTime;
                    else if (current == "" || current == NoTime)
                        cell.Value = DefaultTimes[i];
                }
            }
            finally
            {
                _updatingWeekly = false;
            }
        }

        // Times of a day that is not ticked as "Working" cannot be changed.
        private void dgvWeekly_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colWorking.Index || e.ColumnIndex == colDay.Index) return;
            if (!Convert.ToBoolean(dgvWeekly.Rows[e.RowIndex].Cells[colWorking.Index].Value))
                e.Cancel = true;
        }

        // One click opens the time list.
        private void dgvWeekly_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvWeekly.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)) return;

            ComboBox combo = dgvWeekly.EditingControl as ComboBox;
            if (combo != null) combo.DroppedDown = true;
        }

        private void dgvWeekly_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        /// <summary>Checks the working hours of every ticked day. Shows a message and returns false when something is wrong.</summary>
        private bool ValidateWeekly()
        {
            foreach (DataGridViewRow row in dgvWeekly.Rows)
            {
                if (!Convert.ToBoolean(row.Cells[colWorking.Index].Value)) continue;

                string day = Convert.ToString(row.Cells[colDay.Index].Value);
                DateTime start, end, breakStart, breakEnd;

                if (!TryTime(row.Cells[colStart.Index].Value, out start) || !TryTime(row.Cells[colEnd.Index].Value, out end))
                    return Warn("Please choose a start and end time for " + day + ".", row);
                if (end <= start)
                    return Warn("The end time must be later than the start time on " + day + ".", row);

                bool hasBreakStart = TryTime(row.Cells[colBreakStart.Index].Value, out breakStart);
                bool hasBreakEnd = TryTime(row.Cells[colBreakEnd.Index].Value, out breakEnd);
                if (hasBreakStart != hasBreakEnd)
                    return Warn("Please set both the break start and break end on " + day + ", or leave both as \"" + NoTime + "\" for no break.", row);
                if (hasBreakStart && (breakEnd <= breakStart || breakStart < start || breakEnd > end))
                    return Warn("The break on " + day + " must be inside the working hours and end after it starts.", row);
            }
            return true;
        }

        private bool Warn(string message, DataGridViewRow row)
        {
            MessageBox.Show(message, "Working hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dgvWeekly.CurrentCell = row.Cells[colWorking.Index];
            return false;
        }

        // ---------- Buttons ----------

        private void btnAddBlock_Click(object sender, EventArgs e)
        {
            string now = DateTime.Today.ToString("MM/dd") + " 09:00 AM";
            string later = DateTime.Today.ToString("MM/dd") + " 05:00 PM";
            int index = dgvBlocked.Rows.Add(now, later, "Reason");
            dgvBlocked.CurrentCell = dgvBlocked.Rows[index].Cells[2];
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dgvWeekly.EndEdit();

            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the provider's first and last name.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (txtFirstName.Text.Trim() == "" ? txtFirstName : txtLastName).Focus();
                return;
            }

            if (txtSpecialty.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the provider's specialty.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpecialty.Focus();
                return;
            }

            if (!ValidateWeekly()) return;

            MessageBox.Show("UI prototype: the provider was not saved because no database is connected yet.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
