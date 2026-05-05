namespace CarRentalSystem
{
    partial class BrowseCarsForm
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
            this.lblFilter  = new System.Windows.Forms.Label();
            this.cboFilter  = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvCars    = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.SuspendLayout();

            // lblFilter
            this.lblFilter.Location  = new System.Drawing.Point(20, 22);
            this.lblFilter.Name      = "lblFilter";
            this.lblFilter.Size      = new System.Drawing.Size(50, 25);
            this.lblFilter.TabIndex  = 0;
            this.lblFilter.Text      = "Show:";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboFilter
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.Items.AddRange(new object[] { "All Cars", "Available Only" });
            this.cboFilter.Location      = new System.Drawing.Point(80, 20);
            this.cboFilter.Name          = "cboFilter";
            this.cboFilter.Size          = new System.Drawing.Size(130, 25);
            this.cboFilter.TabIndex      = 1;
            this.cboFilter.SelectedIndex = 0;

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(225, 20);
            this.btnRefresh.Name     = "btnRefresh";
            this.btnRefresh.Size     = new System.Drawing.Size(80, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text     = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click   += new System.EventHandler(this.btnRefresh_Click);

            // dgvCars
            this.dgvCars.AllowUserToAddRows          = false;
            this.dgvCars.AutoSizeColumnsMode          = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCars.Location                     = new System.Drawing.Point(20, 60);
            this.dgvCars.Name                         = "dgvCars";
            this.dgvCars.ReadOnly                     = true;
            this.dgvCars.RowHeadersVisible            = false;
            this.dgvCars.Size                         = new System.Drawing.Size(850, 400);
            this.dgvCars.TabIndex                     = 3;

            // BrowseCarsForm
            this.ClientSize    = new System.Drawing.Size(900, 480);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.cboFilter);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvCars);
            this.Name          = "BrowseCarsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Browse Cars";
            this.Load         += new System.EventHandler(this.BrowseCarsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label           lblFilter;
        private System.Windows.Forms.ComboBox        cboFilter;
        private System.Windows.Forms.Button          btnRefresh;
        private System.Windows.Forms.DataGridView    dgvCars;
    }
}
