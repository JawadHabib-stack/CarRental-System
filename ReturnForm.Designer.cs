namespace CarRentalSystem
{
    partial class ReturnForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBooking    = new System.Windows.Forms.Label();
            this.cboBooking    = new System.Windows.Forms.ComboBox();
            this.lblLateFee    = new System.Windows.Forms.Label();
            this.txtLateFee    = new System.Windows.Forms.TextBox();
            this.lblAdditional = new System.Windows.Forms.Label();
            this.txtAdditional = new System.Windows.Forms.TextBox();
            this.lblTotal      = new System.Windows.Forms.Label();
            this.txtTotalPaid  = new System.Windows.Forms.TextBox();
            this.btnCalculate  = new System.Windows.Forms.Button();
            this.btnReturn     = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblBooking
            this.lblBooking.Location  = new System.Drawing.Point(30, 30);
            this.lblBooking.Name      = "lblBooking";
            this.lblBooking.Size      = new System.Drawing.Size(100, 25);
            this.lblBooking.TabIndex  = 0;
            this.lblBooking.Text      = "Select Booking:";
            this.lblBooking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboBooking
            this.cboBooking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBooking.Location      = new System.Drawing.Point(140, 30);
            this.cboBooking.Name          = "cboBooking";
            this.cboBooking.Size          = new System.Drawing.Size(250, 25);
            this.cboBooking.TabIndex      = 1;

            // lblLateFee
            this.lblLateFee.Location  = new System.Drawing.Point(30, 80);
            this.lblLateFee.Name      = "lblLateFee";
            this.lblLateFee.Size      = new System.Drawing.Size(100, 25);
            this.lblLateFee.TabIndex  = 2;
            this.lblLateFee.Text      = "Late Fee (Rs):";
            this.lblLateFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtLateFee
            this.txtLateFee.Location = new System.Drawing.Point(140, 80);
            this.txtLateFee.Name     = "txtLateFee";
            this.txtLateFee.Size     = new System.Drawing.Size(120, 25);
            this.txtLateFee.TabIndex = 3;
            this.txtLateFee.Text     = "0";

            // lblAdditional
            this.lblAdditional.Location  = new System.Drawing.Point(30, 120);
            this.lblAdditional.Name      = "lblAdditional";
            this.lblAdditional.Size      = new System.Drawing.Size(120, 25);
            this.lblAdditional.TabIndex  = 4;
            this.lblAdditional.Text      = "Additional Charges:";
            this.lblAdditional.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtAdditional
            this.txtAdditional.Location = new System.Drawing.Point(160, 120);
            this.txtAdditional.Name     = "txtAdditional";
            this.txtAdditional.Size     = new System.Drawing.Size(120, 25);
            this.txtAdditional.TabIndex = 5;
            this.txtAdditional.Text     = "0";

            // lblTotal
            this.lblTotal.Location  = new System.Drawing.Point(30, 160);
            this.lblTotal.Name      = "lblTotal";
            this.lblTotal.Size      = new System.Drawing.Size(100, 25);
            this.lblTotal.TabIndex  = 6;
            this.lblTotal.Text      = "Total Paid:";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtTotalPaid
            this.txtTotalPaid.Location = new System.Drawing.Point(140, 160);
            this.txtTotalPaid.Name     = "txtTotalPaid";
            this.txtTotalPaid.ReadOnly = true;
            this.txtTotalPaid.Size     = new System.Drawing.Size(120, 25);
            this.txtTotalPaid.TabIndex = 7;

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(280, 160);
            this.btnCalculate.Name     = "btnCalculate";
            this.btnCalculate.Size     = new System.Drawing.Size(120, 30);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text     = "Calculate Total";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click   += new System.EventHandler(this.btnCalculate_Click);

            // btnReturn
            this.btnReturn.Location = new System.Drawing.Point(140, 220);
            this.btnReturn.Name     = "btnReturn";
            this.btnReturn.Size     = new System.Drawing.Size(150, 40);
            this.btnReturn.TabIndex = 9;
            this.btnReturn.Text     = "Process Return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click   += new System.EventHandler(this.btnReturn_Click);

            // ReturnForm
            this.ClientSize    = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.lblBooking);
            this.Controls.Add(this.cboBooking);
            this.Controls.Add(this.lblLateFee);
            this.Controls.Add(this.txtLateFee);
            this.Controls.Add(this.lblAdditional);
            this.Controls.Add(this.txtAdditional);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.txtTotalPaid);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnReturn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "ReturnForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Return Car";
            this.Load           += new System.EventHandler(this.ReturnForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label    lblBooking;
        private System.Windows.Forms.ComboBox cboBooking;
        private System.Windows.Forms.Label    lblLateFee;
        private System.Windows.Forms.TextBox  txtLateFee;
        private System.Windows.Forms.Label    lblAdditional;
        private System.Windows.Forms.TextBox  txtAdditional;
        private System.Windows.Forms.Label    lblTotal;
        private System.Windows.Forms.TextBox  txtTotalPaid;
        private System.Windows.Forms.Button   btnCalculate;
        private System.Windows.Forms.Button   btnReturn;
    }
}
