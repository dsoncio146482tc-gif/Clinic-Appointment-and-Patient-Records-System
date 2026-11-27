using System;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    /// <summary>Book or reschedule an appointment: pick patient, provider, type, date and a free slot.</summary>
    public partial class frmBookAppointment : Form
    {
        private static readonly string[] SlotTimes =
        {
            "09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM",
            "01:00 PM", "01:30 PM", "02:00 PM", "02:30 PM", "03:00 PM", "03:30 PM"
        };

        private ModernButton _selectedSlot;
        private readonly bool _reschedule;

        public frmBookAppointment() : this(false, null)
        {
        }

        public frmBookAppointment(bool reschedule, string currentSummary)
        {
            _reschedule = reschedule;
            InitializeComponent();
            ThemeHelper.Apply(this);

            cmbPatient.SelectedIndex = 0;
            cmbProvider.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            dtpDate.MinDate = DateTime.Today;
            BuildSlots();

            if (reschedule)
            {
                Text = "Reschedule Appointment";
                lblTitle.Text = "Reschedule Appointment";
                lblSubtitle.Text = "Current: " + currentSummary;
                btnConfirm.Text = "Confirm Change";
            }
        }

        private void BuildSlots()
        {
            flpSlots.SuspendLayout();
            foreach (string time in SlotTimes)
            {
                var slot = new ModernButton();
                slot.Text = time;
                slot.Kind = ButtonKind.Secondary;
                slot.Size = new System.Drawing.Size(96, 34);
                slot.Margin = new Padding(0, 0, 8, 8);
                slot.Click += Slot_Click;
                flpSlots.Controls.Add(slot);
            }
            flpSlots.ResumeLayout();
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            if (_selectedSlot != null) _selectedSlot.Kind = ButtonKind.Secondary;
            _selectedSlot = (ModernButton)sender;
            _selectedSlot.Kind = ButtonKind.Primary;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_selectedSlot == null)
            {
                MessageBox.Show("Please pick a time slot.", "Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("UI prototype: the appointment was not saved because no database is connected yet.",
                _reschedule ? "Reschedule" : "Book Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
