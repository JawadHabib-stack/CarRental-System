namespace CarRentalSystem
{
    partial class MyBookingsForm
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
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();

            // dgvBookings
            this.dgvBookings.AllowUserToAddRows       = false;
            this.dgvBookings.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.Dock                      = System.Windows.Forms.DockStyle.Fill;
            this.dgvBookings.Name                      = "dgvBookings";
            this.dgvBookings.ReadOnly                  = true;
            this.dgvBookings.RowHeadersVisible         = false;
            this.dgvBookings.TabIndex                  = 0;

            // MyBookingsForm
            this.ClientSize    = new System.Drawing.Size(900, 480);
            this.Controls.Add(this.dgvBookings);
            this.Name          = "MyBookingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "My Bookings";
            this.Load         += new System.EventHandler(this.MyBookingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvBookings;
    }
}
