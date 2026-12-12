using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ClinicSystem.UI.Controls;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Forms
{
    public enum BookingMode { Book, Reschedule, Request }

    /// <summary>
    /// Book appointment / Reschedule appointment (Receptionist) and Request appointment (optional Patient).
    /// All three first "check available time slots"; grey slots are booked or blocked.
    /// </summary>
    public partial class frmBookAppointment : Form
    {
        private static readonly string[] SlotTimes =
        {
            "09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM",
            "01:00 PM", "01:30 PM", "02:00 PM", "02:30 PM", "03:00 PM", "03:30 PM"
        };

        // Appointment types: name -> duration and default fee (AppointmentTypes table).
        private static readonly string[] TypeInfo =
        {
            "30 minutes  |  default fee \u20B1800.00",
            "30 minutes  |  default fee \u20B1500.00",
            "60 minutes  |  default fee \u20B11,200.00"
        };

        // Active patients: typing the ID (for example "P-0002") suggests the matching patient name.
        // Inactive patients are hidden from new bookings.
        private static readonly string[] PatientChoices =
        {
            "P-0001  Maria Santos", "P-0002  Juan Dela Cruz", "P-0003  Ana Reyes", "P-0004  Carlo Mendoza",
            "P-0005  Liza Fernandez", "P-0006  Mark Villanueva", "P-0008  Paolo Garcia"
        };

        private ModernButton _selectedSlot;
        private readonly BookingMode _mode;

        public frmBookAppointment() : this(BookingMode.Book, null)
        {
        }

        public frmBookAppointment(BookingMode mode, string currentSummary)
        {
            _mode = mode;
            InitializeComponent();
            ThemeHelper.Apply(this);

            cmbPatient.Items.AddRange(PatientChoices);
            cmbPatient.Leave += delegate { ResolvePatient(); };
            // Rescheduling keeps the booked patient; a new booking starts empty so the ID can be typed.
            if (mode == BookingMode.Reschedule) cmbPatient.SelectedIndex = 0;
            cmbProvider.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            dtpDate.MinDate = DateTime.Today;
            txtRequesterFirst.Visible = false;
            lblRequesterLast.Visible = false;
            txtRequesterLast.Visible = false;
            txtRequestContact.Visible = false;

            cmbProvider.SelectedIndexChanged += delegate { BuildSlots(); };
            dtpDate.ValueChanged += delegate { BuildSlots(); };
            cmbType.SelectedIndexChanged += delegate { UpdateTypeInfo(); };
            UpdateTypeInfo();
            BuildSlots();

            if (mode == BookingMode.Reschedule)
            {
                Text = "Reschedule Appointment";
                lblTitle.Text = "Reschedule Appointment";
                lblSubtitle.Text = "Current: " + currentSummary;
                btnConfirm.Text = "Confirm Change";
            }
            else if (mode == BookingMode.Request)
            {
                Text = "Request an Appointment";
                lblTitle.Text = "Request an Appointment";
                lblSubtitle.Text = "The clinic will confirm your request. Pick a free slot you prefer.";
                lblPatient.Text = "First name *";
                cmbPatient.Visible = false;
                txtRequesterFirst.Visible = true;
                lblRequesterLast.Visible = true;
                txtRequesterLast.Visible = true;
                lblDurationCap.Text = "Contact number *";
                lblDurationVal.Visible = false;
                txtRequestContact.Visible = true;
                btnConfirm.Text = "Send Request";
            }
        }

        private void UpdateTypeInfo()
        {
            lblDurationVal.Text = TypeInfo[Math.Max(0, cmbType.SelectedIndex)];
        }

        /// <summary>Shows every slot; booked or blocked ones are grey and cannot be chosen.</summary>
        private void BuildSlots()
        {
            _selectedSlot = null;
            flpSlots.SuspendLayout();
            while (flpSlots.Controls.Count > 0)
            {
                Control old = flpSlots.Controls[0];
                flpSlots.Controls.Remove(old);
                old.Dispose();
            }

            // Sample pattern only: which slots are taken depends on the provider and the weekday.
            int seed = cmbProvider.SelectedIndex + (int)dtpDate.Value.DayOfWeek;
            for (int i = 0; i < SlotTimes.Length; i++)
            {
                var slot = new ModernButton();
                slot.Text = SlotTimes[i];
                slot.Kind = ButtonKind.Secondary;
                slot.Size = new System.Drawing.Size(96, 34);
                slot.Margin = new Padding(0, 0, 8, 8);
                slot.Enabled = (i + seed) % 4 != 1;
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

        /// <summary>Selects the patient whose ID was typed (for example "P-0002"). Returns false when no patient matches.</summary>
        private bool ResolvePatient()
        {
            if (cmbPatient.SelectedIndex >= 0) return true;

            string typed = cmbPatient.Text.Trim();
            if (typed.Length == 0) return false;

            for (int i = 0; i < cmbPatient.Items.Count; i++)
            {
                string item = (string)cmbPatient.Items[i];
                if (item.Equals(typed, StringComparison.OrdinalIgnoreCase) || item.StartsWith(typed + " ", StringComparison.OrdinalIgnoreCase))
                {
                    cmbPatient.SelectedIndex = i;
                    return true;
                }
            }
            return false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_mode == BookingMode.Request && (txtRequesterFirst.Text.Trim() == "" || txtRequesterLast.Text.Trim() == "" || txtRequestContact.Text.Trim() == ""))
            {
                MessageBox.Show("Please enter your first name, last name and contact number.", "Request an Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_mode != BookingMode.Request && !ResolvePatient())
            {
                MessageBox.Show("Please type a patient ID such as P-0001 and pick the patient from the list.", "Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPatient.Focus();
                return;
            }
            if (_selectedSlot == null)
            {
                MessageBox.Show("Please pick a time slot.", "Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message = _mode == BookingMode.Request
                ? "UI prototype: the request was not sent. In the real system it is saved with the status Requested."
                : "UI prototype: the appointment was not saved because no database is connected yet.";
            MessageBox.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
