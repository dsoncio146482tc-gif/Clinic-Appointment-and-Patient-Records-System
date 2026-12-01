namespace ClinicSystem.UI.Forms
{
    partial class frmBookAppointment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.cardDetails = new ClinicSystem.UI.Controls.RoundedPanel();
            this.cardSlots = new ClinicSystem.UI.Controls.RoundedPanel();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnConfirm = new ClinicSystem.UI.Controls.ModernButton();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.txtRequester = new System.Windows.Forms.TextBox();
            this.lblProvider = new System.Windows.Forms.Label();
            this.cmbProvider = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDurationCap = new System.Windows.Forms.Label();
            this.lblDurationVal = new System.Windows.Forms.Label();
            this.txtRequestContact = new System.Windows.Forms.TextBox();
            this.lblSlotsTitle = new System.Windows.Forms.Label();
            this.lblSlotHint = new System.Windows.Forms.Label();
            this.flpSlots = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.cardDetails.SuspendLayout();
            this.cardSlots.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "New Appointment";
            this.lblTitle.Tag = "title";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Choose the patient, provider and date, then pick a free slot.";
            this.lblSubtitle.Tag = "muted";
            // 
            // cardDetails
            // 
            this.cardDetails.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardDetails.Location = new System.Drawing.Point(24, 84);
            this.cardDetails.Name = "cardDetails";
            this.cardDetails.Size = new System.Drawing.Size(360, 380);
            this.cardDetails.TabIndex = 2;
            this.cardDetails.Controls.Add(this.lblDetailsTitle);
            this.cardDetails.Controls.Add(this.lblPatient);
            this.cardDetails.Controls.Add(this.cmbPatient);
            this.cardDetails.Controls.Add(this.txtRequester);
            this.cardDetails.Controls.Add(this.lblProvider);
            this.cardDetails.Controls.Add(this.cmbProvider);
            this.cardDetails.Controls.Add(this.lblType);
            this.cardDetails.Controls.Add(this.cmbType);
            this.cardDetails.Controls.Add(this.lblDate);
            this.cardDetails.Controls.Add(this.dtpDate);
            this.cardDetails.Controls.Add(this.lblDurationCap);
            this.cardDetails.Controls.Add(this.lblDurationVal);
            this.cardDetails.Controls.Add(this.txtRequestContact);
            // 
            // cardSlots
            // 
            this.cardSlots.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.cardSlots.Location = new System.Drawing.Point(400, 84);
            this.cardSlots.Name = "cardSlots";
            this.cardSlots.Size = new System.Drawing.Size(356, 380);
            this.cardSlots.TabIndex = 3;
            this.cardSlots.Controls.Add(this.lblSlotsTitle);
            this.cardSlots.Controls.Add(this.lblSlotHint);
            this.cardSlots.Controls.Add(this.flpSlots);
            this.cardSlots.Controls.Add(this.lblReason);
            this.cardSlots.Controls.Add(this.txtReason);
            // 
            // btnCancel
            // 
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(496, 484);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(626, 484);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(130, 40);
            this.btnConfirm.TabIndex = 5;
            this.btnConfirm.Text = "Confirm Booking";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.TabIndex = 6;
            this.lblDetailsTitle.Text = "Appointment Details";
            this.lblDetailsTitle.Tag = "cardtitle";
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(16, 50);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.TabIndex = 7;
            this.lblPatient.Text = "Patient *";
            this.lblPatient.Tag = "muted";
            // 
            // cmbPatient
            // 
            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.FormattingEnabled = true;
            this.cmbPatient.Items.AddRange(new object[] {
            "P-0001  Maria Santos",
            "P-0002  Juan Dela Cruz",
            "P-0003  Ana Reyes",
            "P-0004  Carlo Mendoza"});
            this.cmbPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbPatient.Location = new System.Drawing.Point(16, 70);
            this.cmbPatient.Name = "cmbPatient";
            this.cmbPatient.Size = new System.Drawing.Size(328, 25);
            this.cmbPatient.TabIndex = 8;
            // 
            // txtRequester
            // 
            this.txtRequester.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtRequester.Location = new System.Drawing.Point(16, 70);
            this.txtRequester.Name = "txtRequester";
            this.txtRequester.Size = new System.Drawing.Size(328, 26);
            this.txtRequester.TabIndex = 9;
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = true;
            this.lblProvider.Location = new System.Drawing.Point(16, 114);
            this.lblProvider.Name = "lblProvider";
            this.lblProvider.TabIndex = 10;
            this.lblProvider.Text = "Provider *";
            this.lblProvider.Tag = "muted";
            // 
            // cmbProvider
            // 
            this.cmbProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvider.FormattingEnabled = true;
            this.cmbProvider.Items.AddRange(new object[] {
            "Dr. Sample One",
            "Dr. Sample Two"});
            this.cmbProvider.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbProvider.Location = new System.Drawing.Point(16, 134);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(328, 25);
            this.cmbProvider.TabIndex = 11;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(16, 178);
            this.lblType.Name = "lblType";
            this.lblType.TabIndex = 12;
            this.lblType.Text = "Appointment type *";
            this.lblType.Tag = "muted";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "Consultation",
            "Follow-up",
            "Check-up"});
            this.cmbType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbType.Location = new System.Drawing.Point(16, 198);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(328, 25);
            this.cmbType.TabIndex = 13;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(16, 242);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 14;
            this.lblDate.Text = "Date *";
            this.lblDate.Tag = "muted";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpDate.Location = new System.Drawing.Point(16, 262);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(328, 25);
            this.dtpDate.TabIndex = 15;
            // 
            // lblDurationCap
            // 
            this.lblDurationCap.AutoSize = true;
            this.lblDurationCap.Location = new System.Drawing.Point(16, 306);
            this.lblDurationCap.Name = "lblDurationCap";
            this.lblDurationCap.TabIndex = 16;
            this.lblDurationCap.Text = "Duration and default fee";
            this.lblDurationCap.Tag = "muted";
            // 
            // lblDurationVal
            // 
            this.lblDurationVal.AutoSize = true;
            this.lblDurationVal.Location = new System.Drawing.Point(16, 326);
            this.lblDurationVal.Name = "lblDurationVal";
            this.lblDurationVal.TabIndex = 17;
            this.lblDurationVal.Text = "30 minutes  |  default fee";
            // 
            // txtRequestContact
            // 
            this.txtRequestContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtRequestContact.Location = new System.Drawing.Point(16, 326);
            this.txtRequestContact.Name = "txtRequestContact";
            this.txtRequestContact.Size = new System.Drawing.Size(328, 26);
            this.txtRequestContact.TabIndex = 18;
            // 
            // lblSlotsTitle
            // 
            this.lblSlotsTitle.AutoSize = true;
            this.lblSlotsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblSlotsTitle.Name = "lblSlotsTitle";
            this.lblSlotsTitle.TabIndex = 19;
            this.lblSlotsTitle.Text = "Available Slots";
            this.lblSlotsTitle.Tag = "cardtitle";
            // 
            // lblSlotHint
            // 
            this.lblSlotHint.AutoSize = true;
            this.lblSlotHint.Location = new System.Drawing.Point(16, 44);
            this.lblSlotHint.Name = "lblSlotHint";
            this.lblSlotHint.TabIndex = 20;
            this.lblSlotHint.Text = "Grey slots are already booked or blocked.";
            this.lblSlotHint.Tag = "muted";
            // 
            // flpSlots
            // 
            this.flpSlots.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.flpSlots.Location = new System.Drawing.Point(16, 72);
            this.flpSlots.Name = "flpSlots";
            this.flpSlots.Size = new System.Drawing.Size(324, 172);
            this.flpSlots.TabIndex = 21;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(16, 262);
            this.lblReason.Name = "lblReason";
            this.lblReason.TabIndex = 22;
            this.lblReason.Text = "Reason for visit";
            this.lblReason.Tag = "muted";
            // 
            // txtReason
            // 
            this.txtReason.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtReason.Multiline = true;
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Location = new System.Drawing.Point(16, 282);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(324, 62);
            this.txtReason.TabIndex = 23;
            // 
            // frmBookAppointment
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "frmBookAppointment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Appointment";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardDetails);
            this.Controls.Add(this.cardSlots);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.cardDetails.ResumeLayout(false);
            this.cardDetails.PerformLayout();
            this.cardSlots.ResumeLayout(false);
            this.cardSlots.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private ClinicSystem.UI.Controls.RoundedPanel cardDetails;
        private ClinicSystem.UI.Controls.RoundedPanel cardSlots;
        private ClinicSystem.UI.Controls.ModernButton btnCancel;
        private ClinicSystem.UI.Controls.ModernButton btnConfirm;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.TextBox txtRequester;
        private System.Windows.Forms.Label lblProvider;
        private System.Windows.Forms.ComboBox cmbProvider;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDurationCap;
        private System.Windows.Forms.Label lblDurationVal;
        private System.Windows.Forms.TextBox txtRequestContact;
        private System.Windows.Forms.Label lblSlotsTitle;
        private System.Windows.Forms.Label lblSlotHint;
        private System.Windows.Forms.FlowLayoutPanel flpSlots;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
    }
}
