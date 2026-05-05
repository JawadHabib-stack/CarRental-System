namespace CarRentalSystem
{
    partial class AllReturnsForm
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
            this.dgvReturns = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).BeginInit();
            this.SuspendLayout();

            // dgvReturns
            this.dgvReturns.AllowUserToAddRows       = false;
            this.dgvReturns.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReturns.Dock                      = System.Windows.Forms.DockStyle.Fill;
            this.dgvReturns.Name                      = "dgvReturns";
            this.dgvReturns.ReadOnly                  = true;
            this.dgvReturns.RowHeadersVisible         = false;
            this.dgvReturns.TabIndex                  = 0;

            // AllReturnsForm
            this.ClientSize    = new System.Drawing.Size(950, 480);
            this.Controls.Add(this.dgvReturns);
            this.Name          = "AllReturnsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "All Returns History";
            this.Load         += new System.EventHandler(this.AllReturnsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvReturns;
    }
}
