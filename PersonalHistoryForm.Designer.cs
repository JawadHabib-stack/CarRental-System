namespace CarRentalSystem
{
    partial class PersonalHistoryForm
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
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            // dgvHistory
            this.dgvHistory.AllowUserToAddRows       = false;
            this.dgvHistory.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.Dock                      = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Name                      = "dgvHistory";
            this.dgvHistory.ReadOnly                  = true;
            this.dgvHistory.RowHeadersVisible         = false;
            this.dgvHistory.TabIndex                  = 0;

            // PersonalHistoryForm
            this.ClientSize    = new System.Drawing.Size(950, 480);
            this.Controls.Add(this.dgvHistory);
            this.Name          = "PersonalHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "My Rental History";
            this.Load         += new System.EventHandler(this.PersonalHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvHistory;
    }
}
