namespace CarRentalSystem
{
    partial class UserDashboardForm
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
            this.btnBrowseCars  = new System.Windows.Forms.Button();
            this.btnBookCar     = new System.Windows.Forms.Button();
            this.btnMyBookings  = new System.Windows.Forms.Button();
            this.btnReturnCar   = new System.Windows.Forms.Button();
            this.btnHistory     = new System.Windows.Forms.Button();
            this.btnLogout      = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnBrowseCars
            this.btnBrowseCars.Location = new System.Drawing.Point(50, 50);
            this.btnBrowseCars.Name     = "btnBrowseCars";
            this.btnBrowseCars.Size     = new System.Drawing.Size(280, 40);
            this.btnBrowseCars.TabIndex = 0;
            this.btnBrowseCars.Text     = "Browse Cars";
            this.btnBrowseCars.UseVisualStyleBackColor = true;
            this.btnBrowseCars.Click   += new System.EventHandler(this.btnBrowseCars_Click);

            // btnBookCar
            this.btnBookCar.Location = new System.Drawing.Point(50, 110);
            this.btnBookCar.Name     = "btnBookCar";
            this.btnBookCar.Size     = new System.Drawing.Size(280, 40);
            this.btnBookCar.TabIndex = 1;
            this.btnBookCar.Text     = "Book a Car";
            this.btnBookCar.UseVisualStyleBackColor = true;
            this.btnBookCar.Click   += new System.EventHandler(this.btnBookCar_Click);

            // btnMyBookings
            this.btnMyBookings.Location = new System.Drawing.Point(50, 170);
            this.btnMyBookings.Name     = "btnMyBookings";
            this.btnMyBookings.Size     = new System.Drawing.Size(280, 40);
            this.btnMyBookings.TabIndex = 2;
            this.btnMyBookings.Text     = "My Bookings";
            this.btnMyBookings.UseVisualStyleBackColor = true;
            this.btnMyBookings.Click   += new System.EventHandler(this.btnMyBookings_Click);

            // btnReturnCar
            this.btnReturnCar.Location = new System.Drawing.Point(50, 230);
            this.btnReturnCar.Name     = "btnReturnCar";
            this.btnReturnCar.Size     = new System.Drawing.Size(280, 40);
            this.btnReturnCar.TabIndex = 3;
            this.btnReturnCar.Text     = "Return Car";
            this.btnReturnCar.UseVisualStyleBackColor = true;
            this.btnReturnCar.Click   += new System.EventHandler(this.btnReturnCar_Click);

            // btnHistory
            this.btnHistory.Location = new System.Drawing.Point(50, 290);
            this.btnHistory.Name     = "btnHistory";
            this.btnHistory.Size     = new System.Drawing.Size(280, 40);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text     = "Personal History";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click   += new System.EventHandler(this.btnHistory_Click);

            // btnLogout
            this.btnLogout.Location = new System.Drawing.Point(280, 360);
            this.btnLogout.Name     = "btnLogout";
            this.btnLogout.Size     = new System.Drawing.Size(80, 30);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text     = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click   += new System.EventHandler(this.btnLogout_Click);

            // UserDashboardForm
            this.ClientSize    = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.btnBrowseCars);
            this.Controls.Add(this.btnBookCar);
            this.Controls.Add(this.btnMyBookings);
            this.Controls.Add(this.btnReturnCar);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "UserDashboardForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Car Rental - User Dashboard";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnBrowseCars;
        private System.Windows.Forms.Button btnBookCar;
        private System.Windows.Forms.Button btnMyBookings;
        private System.Windows.Forms.Button btnReturnCar;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;
    }
}
