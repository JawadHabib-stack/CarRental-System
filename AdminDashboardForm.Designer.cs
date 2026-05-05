namespace CarRentalSystem
{
    partial class AdminDashboardForm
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
            this.btnCarMgmt      = new System.Windows.Forms.Button();
            this.btnCustomerMgmt = new System.Windows.Forms.Button();
            this.btnAllBookings  = new System.Windows.Forms.Button();
            this.btnAllReturns   = new System.Windows.Forms.Button();
            this.btnReports      = new System.Windows.Forms.Button();
            this.btnLogout       = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnCarMgmt
            this.btnCarMgmt.Location = new System.Drawing.Point(50, 50);
            this.btnCarMgmt.Name     = "btnCarMgmt";
            this.btnCarMgmt.Size     = new System.Drawing.Size(280, 40);
            this.btnCarMgmt.TabIndex = 0;
            this.btnCarMgmt.Text     = "Car Management";
            this.btnCarMgmt.UseVisualStyleBackColor = true;
            this.btnCarMgmt.Click   += new System.EventHandler(this.btnCarMgmt_Click);

            // btnCustomerMgmt
            this.btnCustomerMgmt.Location = new System.Drawing.Point(50, 110);
            this.btnCustomerMgmt.Name     = "btnCustomerMgmt";
            this.btnCustomerMgmt.Size     = new System.Drawing.Size(280, 40);
            this.btnCustomerMgmt.TabIndex = 1;
            this.btnCustomerMgmt.Text     = "Customer Management";
            this.btnCustomerMgmt.UseVisualStyleBackColor = true;
            this.btnCustomerMgmt.Click   += new System.EventHandler(this.btnCustomerMgmt_Click);

            // btnAllBookings
            this.btnAllBookings.Location = new System.Drawing.Point(50, 170);
            this.btnAllBookings.Name     = "btnAllBookings";
            this.btnAllBookings.Size     = new System.Drawing.Size(280, 40);
            this.btnAllBookings.TabIndex = 2;
            this.btnAllBookings.Text     = "All Bookings";
            this.btnAllBookings.UseVisualStyleBackColor = true;
            this.btnAllBookings.Click   += new System.EventHandler(this.btnAllBookings_Click);

            // btnAllReturns
            this.btnAllReturns.Location = new System.Drawing.Point(50, 230);
            this.btnAllReturns.Name     = "btnAllReturns";
            this.btnAllReturns.Size     = new System.Drawing.Size(280, 40);
            this.btnAllReturns.TabIndex = 3;
            this.btnAllReturns.Text     = "All Returns";
            this.btnAllReturns.UseVisualStyleBackColor = true;
            this.btnAllReturns.Click   += new System.EventHandler(this.btnAllReturns_Click);

            // btnReports
            this.btnReports.Location = new System.Drawing.Point(50, 290);
            this.btnReports.Name     = "btnReports";
            this.btnReports.Size     = new System.Drawing.Size(280, 40);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text     = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click   += new System.EventHandler(this.btnReports_Click);

            // btnLogout
            this.btnLogout.Location = new System.Drawing.Point(280, 360);
            this.btnLogout.Name     = "btnLogout";
            this.btnLogout.Size     = new System.Drawing.Size(80, 30);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text     = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click   += new System.EventHandler(this.btnLogout_Click);

            // AdminDashboardForm
            this.ClientSize    = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.btnCarMgmt);
            this.Controls.Add(this.btnCustomerMgmt);
            this.Controls.Add(this.btnAllBookings);
            this.Controls.Add(this.btnAllReturns);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "AdminDashboardForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Car Rental - Admin Dashboard";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnCarMgmt;
        private System.Windows.Forms.Button btnCustomerMgmt;
        private System.Windows.Forms.Button btnAllBookings;
        private System.Windows.Forms.Button btnAllReturns;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
    }
}
