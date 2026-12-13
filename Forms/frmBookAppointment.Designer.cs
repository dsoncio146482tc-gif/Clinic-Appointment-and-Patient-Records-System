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
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.txtRequesterFirst = new System.Windows.Forms.TextBox();
            this.lblRequesterLast = new System.Windows.Forms.Label();
            this.txtRequesterLast = new System.Windows.Forms.TextBox();
            this.lblProvider = new System.Windows.Forms.Label();
            this.cmbProvider = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDurationCap = new System.Windows.Forms.Label();
            this.lblDurationVal = new System.Windows.Forms.Label();
            this.txtRequestContact = new System.Windows.Forms.TextBox();
            this.cardSlots = new ClinicSystem.UI.Controls.RoundedPanel();
            this.lblSlotsTitle = new System.Windows.Forms.Label();
            this.lblSlotHint = new System.Windows.Forms.Label();
            this.flpSlots = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnCancel = new ClinicSystem.UI.Controls.ModernButton();
            this.btnConfirm = new ClinicSystem.UI.Controls.ModernButton();
            this.cardDetails.SuspendLayout();
            this.cardSlots.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(112, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "title";
            this.lblTitle.Text = "New Appointment";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(353, 16);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Choose the patient, provider and date, then pick a free slot.";
            // 
            // cardDetails
            // 
            this.cardDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardDetails.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardDetails.Controls.Add(this.lblDetailsTitle);
            this.cardDetails.Controls.Add(this.lblPatient);
            this.cardDetails.Controls.Add(this.cmbPatient);
            this.cardDetails.Controls.Add(this.txtRequesterFirst);
            this.cardDetails.Controls.Add(this.lblRequesterLast);
            this.cardDetails.Controls.Add(this.txtRequesterLast);
            this.cardDetails.Controls.Add(this.lblProvider);
            this.cardDetails.Controls.Add(this.cmbProvider);
            this.cardDetails.Controls.Add(this.lblType);
            this.cardDetails.Controls.Add(this.cmbType);
            this.cardDetails.Controls.Add(this.lblDate);
            this.cardDetails.Controls.Add(this.dtpDate);
            this.cardDetails.Controls.Add(this.lblDurationCap);
            this.cardDetails.Controls.Add(this.lblDurationVal);
            this.cardDetails.Controls.Add(this.txtRequestContact);
            this.cardDetails.Location = new System.Drawing.Point(24, 84);
            this.cardDetails.Name = "cardDetails";
            this.cardDetails.Padding = new System.Windows.Forms.Padding(16);
            this.cardDetails.Size = new System.Drawing.Size(360, 380);
            this.cardDetails.TabIndex = 2;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(127, 16);
            this.lblDetailsTitle.TabIndex = 6;
            this.lblDetailsTitle.Tag = "cardtitle";
            this.lblDetailsTitle.Text = "Appointment Details";
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(16, 50);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(173, 16);
            this.lblPatient.TabIndex = 7;
            this.lblPatient.Tag = "muted";
            this.lblPatient.Text = "Patient * (type the patient ID)";
            // 
            // cmbPatient
            // 
            this.cmbPatient.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPatient.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPatient.FormattingEnabled = true;
            this.cmbPatient.Location = new System.Drawing.Point(16, 70);
            this.cmbPatient.Name = "cmbPatient";
            this.cmbPatient.Size = new System.Drawing.Size(328, 24);
            this.cmbPatient.TabIndex = 8;
            // 
            // txtRequesterFirst
            // 
            this.txtRequesterFirst.Location = new System.Drawing.Point(16, 70);
            this.txtRequesterFirst.Name = "txtRequesterFirst";
            this.txtRequesterFirst.Size = new System.Drawing.Size(156, 22);
            this.txtRequesterFirst.TabIndex = 9;
            // 
            // lblRequesterLast
            // 
            this.lblRequesterLast.AutoSize = true;
            this.lblRequesterLast.Location = new System.Drawing.Point(188, 50);
            this.lblRequesterLast.Name = "lblRequesterLast";
            this.lblRequesterLast.Size = new System.Drawing.Size(0, 16);
            this.lblRequesterLast.TabIndex = 10;
            this.lblRequesterLast.Tag = "muted";
            // 
            // txtRequesterLast
            // 
            this.txtRequesterLast.Location = new System.Drawing.Point(188, 70);
            this.txtRequesterLast.Name = "txtRequesterLast";
            this.txtRequesterLast.Size = new System.Drawing.Size(156, 22);
            this.txtRequesterLast.TabIndex = 11;
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = true;
            this.lblProvider.Location = new System.Drawing.Point(16, 114);
            this.lblProvider.Name = "lblProvider";
            this.lblProvider.Size = new System.Drawing.Size(66, 16);
            this.lblProvider.TabIndex = 12;
            this.lblProvider.Tag = "muted";
            this.lblProvider.Text = "Provider *";
            // 
            // cmbProvider
            // 
            this.cmbProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvider.FormattingEnabled = true;
            this.cmbProvider.Items.AddRange(new object[] {
            "Dr. Sample One",
            "Dr. Sample Two"});
            this.cmbProvider.Location = new System.Drawing.Point(16, 134);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(328, 24);
            this.cmbProvider.TabIndex = 13;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(16, 178);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(119, 16);
            this.lblType.TabIndex = 14;
            this.lblType.Tag = "muted";
            this.lblType.Text = "Appointment type *";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "Consultation",
            "Follow-up",
            "Check-up"});
            this.cmbType.Location = new System.Drawing.Point(16, 198);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(328, 24);
            this.cmbType.TabIndex = 15;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(16, 242);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(44, 16);
            this.lblDate.TabIndex = 16;
            this.lblDate.Tag = "muted";
            this.lblDate.Text = "Date *";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(16, 262);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(328, 22);
            this.dtpDate.TabIndex = 17;
            // 
            // lblDurationCap
            // 
            this.lblDurationCap.AutoSize = true;
            this.lblDurationCap.Location = new System.Drawing.Point(16, 306);
            this.lblDurationCap.Name = "lblDurationCap";
            this.lblDurationCap.Size = new System.Drawing.Size(148, 16);
            this.lblDurationCap.TabIndex = 18;
            this.lblDurationCap.Tag = "muted";
            this.lblDurationCap.Text = "Duration and default fee";
            // 
            // lblDurationVal
            // 
            this.lblDurationVal.AutoSize = true;
            this.lblDurationVal.Location = new System.Drawing.Point(16, 326);
            this.lblDurationVal.Name = "lblDurationVal";
            this.lblDurationVal.Size = new System.Drawing.Size(147, 16);
            this.lblDurationVal.TabIndex = 19;
            this.lblDurationVal.Text = "30 minutes  |  default fee";
            // 
            // txtRequestContact
            // 
            this.txtRequestContact.Location = new System.Drawing.Point(16, 326);
            this.txtRequestContact.Name = "txtRequestContact";
            this.txtRequestContact.Size = new System.Drawing.Size(328, 22);
            this.txtRequestContact.TabIndex = 20;
            // 
            // cardSlots
            // 
            this.cardSlots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardSlots.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardSlots.Controls.Add(this.lblSlotsTitle);
            this.cardSlots.Controls.Add(this.lblSlotHint);
            this.cardSlots.Controls.Add(this.flpSlots);
            this.cardSlots.Controls.Add(this.lblReason);
            this.cardSlots.Controls.Add(this.txtReason);
            this.cardSlots.Location = new System.Drawing.Point(400, 84);
            this.cardSlots.Name = "cardSlots";
            this.cardSlots.Padding = new System.Windows.Forms.Padding(16);
            this.cardSlots.Size = new System.Drawing.Size(356, 380);
            this.cardSlots.TabIndex = 3;
            // 
            // lblSlotsTitle
            // 
            this.lblSlotsTitle.AutoSize = true;
            this.lblSlotsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblSlotsTitle.Name = "lblSlotsTitle";
            this.lblSlotsTitle.Size = new System.Drawing.Size(97, 16);
            this.lblSlotsTitle.TabIndex = 21;
            this.lblSlotsTitle.Tag = "cardtitle";
            this.lblSlotsTitle.Text = "Available Slots";
            // 
            // lblSlotHint
            // 
            this.lblSlotHint.AutoSize = true;
            this.lblSlotHint.Location = new System.Drawing.Point(16, 44);
            this.lblSlotHint.Name = "lblSlotHint";
            this.lblSlotHint.Size = new System.Drawing.Size(259, 16);
            this.lblSlotHint.TabIndex = 22;
            this.lblSlotHint.Tag = "muted";
            this.lblSlotHint.Text = "Grey slots are already booked or blocked.";
            // 
            // flpSlots
            // 
            this.flpSlots.Location = new System.Drawing.Point(16, 72);
            this.flpSlots.Name = "flpSlots";
            this.flpSlots.Size = new System.Drawing.Size(324, 172);
            this.flpSlots.TabIndex = 23;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(16, 262);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(99, 16);
            this.lblReason.TabIndex = 24;
            this.lblReason.Tag = "muted";
            this.lblReason.Text = "Reason for visit";
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(16, 282);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Size = new System.Drawing.Size(324, 62);
            this.txtReason.TabIndex = 25;
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCancel.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(455, 484);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnConfirm.Location = new System.Drawing.Point(594, 484);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(162, 40);
            this.btnConfirm.TabIndex = 5;
            this.btnConfirm.Text = "Confirm Booking";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // frmBookAppointment
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardDetails);
            this.Controls.Add(this.cardSlots);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBookAppointment";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Appointment";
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
        private System.Windows.Forms.TextBox txtRequesterFirst;
        private System.Windows.Forms.Label lblRequesterLast;
        private System.Windows.Forms.TextBox txtRequesterLast;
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
