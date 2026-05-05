namespace CarRentalSystem
{
    partial class AllBookingsForm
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
            this.dgvBookings      = new System.Windows.Forms.DataGridView();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();

            // dgvBookings
            this.dgvBookings.AllowUserToAddRows       = false;
            this.dgvBookings.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.Location                  = new System.Drawing.Point(20, 20);
            this.dgvBookings.Name                      = "dgvBookings";
            this.dgvBookings.ReadOnly                  = true;
            this.dgvBookings.RowHeadersVisible         = false;
            this.dgvBookings.SelectionMode             = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvBookings.Size                      = new System.Drawing.Size(900, 400);
            this.dgvBookings.TabIndex                  = 0;
            this.dgvBookings.CellClick                += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBookings_CellClick);

            // btnCancelBooking
            this.btnCancelBooking.Location = new System.Drawing.Point(350, 440);
            this.btnCancelBooking.Name     = "btnCancelBooking";
            this.btnCancelBooking.Size     = new System.Drawing.Size(200, 40);
            this.btnCancelBooking.TabIndex = 1;
            this.btnCancelBooking.Text     = "Cancel Selected Booking";
            this.btnCancelBooking.UseVisualStyleBackColor = true;
            this.btnCancelBooking.Click   += new System.EventHandler(this.btnCancelBooking_Click);

            // AllBookingsForm
            this.ClientSize    = new System.Drawing.Size(950, 510);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.btnCancelBooking);
            this.Name          = "AllBookingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "All Bookings";
            this.Load         += new System.EventHandler(this.AllBookingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Button       btnCancelBooking;
    }
}
