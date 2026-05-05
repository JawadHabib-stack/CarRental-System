namespace CarRentalSystem
{
    partial class BookingForm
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
            this.lblCustomer    = new System.Windows.Forms.Label();
            this.cboCustomer    = new System.Windows.Forms.ComboBox();
            this.lblCar         = new System.Windows.Forms.Label();
            this.cboCar         = new System.Windows.Forms.ComboBox();
            this.lblStart       = new System.Windows.Forms.Label();
            this.dtpStart       = new System.Windows.Forms.DateTimePicker();
            this.lblEnd         = new System.Windows.Forms.Label();
            this.dtpEnd         = new System.Windows.Forms.DateTimePicker();
            this.lblAmount      = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.btnCalculate   = new System.Windows.Forms.Button();
            this.btnBook        = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblCustomer
            this.lblCustomer.Location  = new System.Drawing.Point(30, 30);
            this.lblCustomer.Name      = "lblCustomer";
            this.lblCustomer.Size      = new System.Drawing.Size(100, 25);
            this.lblCustomer.TabIndex  = 0;
            this.lblCustomer.Text      = "Customer:";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboCustomer
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Location      = new System.Drawing.Point(140, 30);
            this.cboCustomer.Name          = "cboCustomer";
            this.cboCustomer.Size          = new System.Drawing.Size(250, 25);
            this.cboCustomer.TabIndex      = 1;

            // lblCar
            this.lblCar.Location  = new System.Drawing.Point(30, 70);
            this.lblCar.Name      = "lblCar";
            this.lblCar.Size      = new System.Drawing.Size(100, 25);
            this.lblCar.TabIndex  = 2;
            this.lblCar.Text      = "Car:";
            this.lblCar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboCar
            this.cboCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCar.Location      = new System.Drawing.Point(140, 70);
            this.cboCar.Name          = "cboCar";
            this.cboCar.Size          = new System.Drawing.Size(250, 25);
            this.cboCar.TabIndex      = 3;

            // lblStart
            this.lblStart.Location  = new System.Drawing.Point(30, 110);
            this.lblStart.Name      = "lblStart";
            this.lblStart.Size      = new System.Drawing.Size(100, 25);
            this.lblStart.TabIndex  = 4;
            this.lblStart.Text      = "Start Date:";
            this.lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dtpStart
            this.dtpStart.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(140, 110);
            this.dtpStart.Name     = "dtpStart";
            this.dtpStart.Size     = new System.Drawing.Size(150, 25);
            this.dtpStart.TabIndex = 5;

            // lblEnd
            this.lblEnd.Location  = new System.Drawing.Point(30, 150);
            this.lblEnd.Name      = "lblEnd";
            this.lblEnd.Size      = new System.Drawing.Size(100, 25);
            this.lblEnd.TabIndex  = 6;
            this.lblEnd.Text      = "End Date:";
            this.lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dtpEnd
            this.dtpEnd.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(140, 150);
            this.dtpEnd.Name     = "dtpEnd";
            this.dtpEnd.Size     = new System.Drawing.Size(150, 25);
            this.dtpEnd.TabIndex = 7;

            // lblAmount
            this.lblAmount.Location  = new System.Drawing.Point(30, 190);
            this.lblAmount.Name      = "lblAmount";
            this.lblAmount.Size      = new System.Drawing.Size(100, 25);
            this.lblAmount.TabIndex  = 8;
            this.lblAmount.Text      = "Total Amount:";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtTotalAmount
            this.txtTotalAmount.Location = new System.Drawing.Point(140, 190);
            this.txtTotalAmount.Name     = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size     = new System.Drawing.Size(120, 25);
            this.txtTotalAmount.TabIndex = 9;

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(280, 190);
            this.btnCalculate.Name     = "btnCalculate";
            this.btnCalculate.Size     = new System.Drawing.Size(100, 30);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text     = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click   += new System.EventHandler(this.btnCalculate_Click);

            // btnBook
            this.btnBook.Location = new System.Drawing.Point(140, 250);
            this.btnBook.Name     = "btnBook";
            this.btnBook.Size     = new System.Drawing.Size(150, 40);
            this.btnBook.TabIndex = 11;
            this.btnBook.Text     = "Book Now";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click   += new System.EventHandler(this.btnBook_Click);

            // BookingForm
            this.ClientSize    = new System.Drawing.Size(500, 340);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.cboCustomer);
            this.Controls.Add(this.lblCar);
            this.Controls.Add(this.cboCar);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnBook);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "BookingForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Book a Car";
            this.Load           += new System.EventHandler(this.BookingForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label           lblCustomer;
        private System.Windows.Forms.ComboBox        cboCustomer;
        private System.Windows.Forms.Label           lblCar;
        private System.Windows.Forms.ComboBox        cboCar;
        private System.Windows.Forms.Label           lblStart;
        private System.Windows.Forms.DateTimePicker  dtpStart;
        private System.Windows.Forms.Label           lblEnd;
        private System.Windows.Forms.DateTimePicker  dtpEnd;
        private System.Windows.Forms.Label           lblAmount;
        private System.Windows.Forms.TextBox         txtTotalAmount;
        private System.Windows.Forms.Button          btnCalculate;
        private System.Windows.Forms.Button          btnBook;
    }
}
