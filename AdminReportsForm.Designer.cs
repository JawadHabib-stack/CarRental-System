namespace CarRentalSystem
{
    partial class AdminReportsForm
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
            this.btnAllCars       = new System.Windows.Forms.Button();
            this.btnAvailableCars = new System.Windows.Forms.Button();
            this.btnAllBookings   = new System.Windows.Forms.Button();
            this.dgvReport        = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // btnAllCars
            this.btnAllCars.Location = new System.Drawing.Point(20, 20);
            this.btnAllCars.Name     = "btnAllCars";
            this.btnAllCars.Size     = new System.Drawing.Size(150, 35);
            this.btnAllCars.TabIndex = 0;
            this.btnAllCars.Text     = "All Cars";
            this.btnAllCars.UseVisualStyleBackColor = true;
            this.btnAllCars.Click   += new System.EventHandler(this.btnAllCars_Click);

            // btnAvailableCars
            this.btnAvailableCars.Location = new System.Drawing.Point(190, 20);
            this.btnAvailableCars.Name     = "btnAvailableCars";
            this.btnAvailableCars.Size     = new System.Drawing.Size(150, 35);
            this.btnAvailableCars.TabIndex = 1;
            this.btnAvailableCars.Text     = "Available Cars";
            this.btnAvailableCars.UseVisualStyleBackColor = true;
            this.btnAvailableCars.Click   += new System.EventHandler(this.btnAvailableCars_Click);

            // btnAllBookings
            this.btnAllBookings.Location = new System.Drawing.Point(360, 20);
            this.btnAllBookings.Name     = "btnAllBookings";
            this.btnAllBookings.Size     = new System.Drawing.Size(150, 35);
            this.btnAllBookings.TabIndex = 2;
            this.btnAllBookings.Text     = "All Bookings";
            this.btnAllBookings.UseVisualStyleBackColor = true;
            this.btnAllBookings.Click   += new System.EventHandler(this.btnAllBookings_Click);

            // dgvReport
            this.dgvReport.AllowUserToAddRows       = false;
            this.dgvReport.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.Location                  = new System.Drawing.Point(20, 70);
            this.dgvReport.Name                      = "dgvReport";
            this.dgvReport.ReadOnly                  = true;
            this.dgvReport.RowHeadersVisible         = false;
            this.dgvReport.Size                      = new System.Drawing.Size(900, 430);
            this.dgvReport.TabIndex                  = 3;

            // AdminReportsForm
            this.ClientSize    = new System.Drawing.Size(950, 520);
            this.Controls.Add(this.btnAllCars);
            this.Controls.Add(this.btnAvailableCars);
            this.Controls.Add(this.btnAllBookings);
            this.Controls.Add(this.dgvReport);
            this.Name          = "AdminReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "System Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button       btnAllCars;
        private System.Windows.Forms.Button       btnAvailableCars;
        private System.Windows.Forms.Button       btnAllBookings;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}
