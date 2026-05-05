namespace CarRentalSystem
{
    partial class CarManagementForm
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
            this.dgvCars      = new System.Windows.Forms.DataGridView();
            this.lblCarNumber = new System.Windows.Forms.Label();
            this.txtCarNumber = new System.Windows.Forms.TextBox();
            this.lblModel     = new System.Windows.Forms.Label();
            this.txtModel     = new System.Windows.Forms.TextBox();
            this.lblBrand     = new System.Windows.Forms.Label();
            this.txtBrand     = new System.Windows.Forms.TextBox();
            this.lblYear      = new System.Windows.Forms.Label();
            this.txtYear      = new System.Windows.Forms.TextBox();
            this.lblColor     = new System.Windows.Forms.Label();
            this.txtColor     = new System.Windows.Forms.TextBox();
            this.lblDailyRate = new System.Windows.Forms.Label();
            this.txtDailyRate = new System.Windows.Forms.TextBox();
            this.lblStatus    = new System.Windows.Forms.Label();
            this.cboStatus    = new System.Windows.Forms.ComboBox();
            this.btnAdd       = new System.Windows.Forms.Button();
            this.btnUpdate    = new System.Windows.Forms.Button();
            this.btnDelete    = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.SuspendLayout();

            int x = 540;

            // dgvCars
            this.dgvCars.AllowUserToAddRows       = false;
            this.dgvCars.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCars.Location                  = new System.Drawing.Point(20, 20);
            this.dgvCars.Name                      = "dgvCars";
            this.dgvCars.ReadOnly                  = true;
            this.dgvCars.RowHeadersVisible         = false;
            this.dgvCars.SelectionMode             = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvCars.Size                      = new System.Drawing.Size(500, 450);
            this.dgvCars.TabIndex                  = 0;
            this.dgvCars.CellClick                += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCars_CellClick);

            // lblCarNumber
            this.lblCarNumber.Location  = new System.Drawing.Point(x, 30);
            this.lblCarNumber.Name      = "lblCarNumber";
            this.lblCarNumber.Size      = new System.Drawing.Size(100, 25);
            this.lblCarNumber.TabIndex  = 1;
            this.lblCarNumber.Text      = "Car Number:";

            // txtCarNumber
            this.txtCarNumber.Location = new System.Drawing.Point(x + 110, 30);
            this.txtCarNumber.Name     = "txtCarNumber";
            this.txtCarNumber.Size     = new System.Drawing.Size(200, 25);
            this.txtCarNumber.TabIndex = 2;

            // lblModel
            this.lblModel.Location  = new System.Drawing.Point(x, 70);
            this.lblModel.Name      = "lblModel";
            this.lblModel.Size      = new System.Drawing.Size(100, 25);
            this.lblModel.TabIndex  = 3;
            this.lblModel.Text      = "Model:";

            // txtModel
            this.txtModel.Location = new System.Drawing.Point(x + 110, 70);
            this.txtModel.Name     = "txtModel";
            this.txtModel.Size     = new System.Drawing.Size(200, 25);
            this.txtModel.TabIndex = 4;

            // lblBrand
            this.lblBrand.Location  = new System.Drawing.Point(x, 110);
            this.lblBrand.Name      = "lblBrand";
            this.lblBrand.Size      = new System.Drawing.Size(100, 25);
            this.lblBrand.TabIndex  = 5;
            this.lblBrand.Text      = "Brand:";

            // txtBrand
            this.txtBrand.Location = new System.Drawing.Point(x + 110, 110);
            this.txtBrand.Name     = "txtBrand";
            this.txtBrand.Size     = new System.Drawing.Size(200, 25);
            this.txtBrand.TabIndex = 6;

            // lblYear
            this.lblYear.Location  = new System.Drawing.Point(x, 150);
            this.lblYear.Name      = "lblYear";
            this.lblYear.Size      = new System.Drawing.Size(100, 25);
            this.lblYear.TabIndex  = 7;
            this.lblYear.Text      = "Year:";

            // txtYear
            this.txtYear.Location = new System.Drawing.Point(x + 110, 150);
            this.txtYear.Name     = "txtYear";
            this.txtYear.Size     = new System.Drawing.Size(80, 25);
            this.txtYear.TabIndex = 8;

            // lblColor
            this.lblColor.Location  = new System.Drawing.Point(x, 190);
            this.lblColor.Name      = "lblColor";
            this.lblColor.Size      = new System.Drawing.Size(100, 25);
            this.lblColor.TabIndex  = 9;
            this.lblColor.Text      = "Color:";

            // txtColor
            this.txtColor.Location = new System.Drawing.Point(x + 110, 190);
            this.txtColor.Name     = "txtColor";
            this.txtColor.Size     = new System.Drawing.Size(100, 25);
            this.txtColor.TabIndex = 10;

            // lblDailyRate
            this.lblDailyRate.Location  = new System.Drawing.Point(x, 230);
            this.lblDailyRate.Name      = "lblDailyRate";
            this.lblDailyRate.Size      = new System.Drawing.Size(100, 25);
            this.lblDailyRate.TabIndex  = 11;
            this.lblDailyRate.Text      = "Daily Rate:";

            // txtDailyRate
            this.txtDailyRate.Location = new System.Drawing.Point(x + 110, 230);
            this.txtDailyRate.Name     = "txtDailyRate";
            this.txtDailyRate.Size     = new System.Drawing.Size(120, 25);
            this.txtDailyRate.TabIndex = 12;

            // lblStatus
            this.lblStatus.Location  = new System.Drawing.Point(x, 270);
            this.lblStatus.Name      = "lblStatus";
            this.lblStatus.Size      = new System.Drawing.Size(100, 25);
            this.lblStatus.TabIndex  = 13;
            this.lblStatus.Text      = "Status:";

            // cboStatus
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[] { "Available", "Rented", "Maintenance" });
            this.cboStatus.Location      = new System.Drawing.Point(x + 110, 270);
            this.cboStatus.Name          = "cboStatus";
            this.cboStatus.Size          = new System.Drawing.Size(120, 25);
            this.cboStatus.TabIndex      = 14;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(x, 330);
            this.btnAdd.Name     = "btnAdd";
            this.btnAdd.Size     = new System.Drawing.Size(80, 35);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Text     = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click   += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(x + 100, 330);
            this.btnUpdate.Name     = "btnUpdate";
            this.btnUpdate.Size     = new System.Drawing.Size(80, 35);
            this.btnUpdate.TabIndex = 16;
            this.btnUpdate.Text     = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click   += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(x + 200, 330);
            this.btnDelete.Name     = "btnDelete";
            this.btnDelete.Size     = new System.Drawing.Size(80, 35);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text     = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click   += new System.EventHandler(this.btnDelete_Click);

            // CarManagementForm
            this.ClientSize    = new System.Drawing.Size(950, 520);
            this.Controls.Add(this.dgvCars);
            this.Controls.Add(this.lblCarNumber); this.Controls.Add(this.txtCarNumber);
            this.Controls.Add(this.lblModel);     this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblBrand);     this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.lblYear);      this.Controls.Add(this.txtYear);
            this.Controls.Add(this.lblColor);     this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblDailyRate); this.Controls.Add(this.txtDailyRate);
            this.Controls.Add(this.lblStatus);    this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Name          = "CarManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Car Management";
            this.Load         += new System.EventHandler(this.CarManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvCars;
        private System.Windows.Forms.Label    lblCarNumber;
        private System.Windows.Forms.TextBox  txtCarNumber;
        private System.Windows.Forms.Label    lblModel;
        private System.Windows.Forms.TextBox  txtModel;
        private System.Windows.Forms.Label    lblBrand;
        private System.Windows.Forms.TextBox  txtBrand;
        private System.Windows.Forms.Label    lblYear;
        private System.Windows.Forms.TextBox  txtYear;
        private System.Windows.Forms.Label    lblColor;
        private System.Windows.Forms.TextBox  txtColor;
        private System.Windows.Forms.Label    lblDailyRate;
        private System.Windows.Forms.TextBox  txtDailyRate;
        private System.Windows.Forms.Label    lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button   btnAdd;
        private System.Windows.Forms.Button   btnUpdate;
        private System.Windows.Forms.Button   btnDelete;
    }
}
