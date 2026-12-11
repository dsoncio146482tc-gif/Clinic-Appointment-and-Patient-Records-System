namespace ClinicSystem.UI.Forms
{
    partial class frmCancelAppointment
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
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblReasonCap = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnKeep = new ClinicSystem.UI.Controls.ModernButton();
            this.btnConfirm = new ClinicSystem.UI.Controls.ModernButton();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(127, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "title";
            this.lblTitle.Text = "Cancel Appointment";
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(26, 50);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(212, 16);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Tag = "muted";
            this.lblSummary.Text = "Patient  |  Provider  |  Date and time";
            // 
            // lblReasonCap
            // 
            this.lblReasonCap.AutoSize = true;
            this.lblReasonCap.Location = new System.Drawing.Point(24, 94);
            this.lblReasonCap.Name = "lblReasonCap";
            this.lblReasonCap.Size = new System.Drawing.Size(134, 16);
            this.lblReasonCap.TabIndex = 2;
            this.lblReasonCap.Tag = "muted";
            this.lblReasonCap.Text = "Cancellation reason *";
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(24, 116);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Size = new System.Drawing.Size(432, 100);
            this.txtReason.TabIndex = 3;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(24, 226);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(370, 16);
            this.lblNote.TabIndex = 4;
            this.lblNote.Tag = "muted";
            this.lblNote.Text = "The appointment stays in the record with the status Cancelled.";
            // 
            // btnKeep
            // 
            this.btnKeep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeep.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKeep.Kind = ClinicSystem.UI.Controls.ButtonKind.Secondary;
            this.btnKeep.Location = new System.Drawing.Point(24, 276);
            this.btnKeep.Name = "btnKeep";
            this.btnKeep.Size = new System.Drawing.Size(198, 40);
            this.btnKeep.TabIndex = 5;
            this.btnKeep.Text = "Keep Appointment";
            this.btnKeep.UseVisualStyleBackColor = false;
            this.btnKeep.Click += new System.EventHandler(this.btnKeep_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnConfirm.Kind = ClinicSystem.UI.Controls.ButtonKind.Danger;
            this.btnConfirm.Location = new System.Drawing.Point(245, 276);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(200, 40);
            this.btnConfirm.TabIndex = 6;
            this.btnConfirm.Text = "Confirm Cancellation";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // frmCancelAppointment
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(480, 336);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.lblReasonCap);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnKeep);
            this.Controls.Add(this.btnConfirm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCancelAppointment";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cancel Appointment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblReasonCap;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblNote;
        private ClinicSystem.UI.Controls.ModernButton btnKeep;
        private ClinicSystem.UI.Controls.ModernButton btnConfirm;
    }
}
