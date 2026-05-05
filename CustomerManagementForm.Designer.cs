namespace CarRentalSystem
{
    partial class CustomerManagementForm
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
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.lblName      = new System.Windows.Forms.Label();
            this.txtFullName  = new System.Windows.Forms.TextBox();
            this.lblCNIC      = new System.Windows.Forms.Label();
            this.txtCNIC      = new System.Windows.Forms.TextBox();
            this.lblPhone     = new System.Windows.Forms.Label();
            this.txtPhone     = new System.Windows.Forms.TextBox();
            this.lblEmail     = new System.Windows.Forms.Label();
            this.txtEmail     = new System.Windows.Forms.TextBox();
            this.lblAddress   = new System.Windows.Forms.Label();
            this.txtAddress   = new System.Windows.Forms.TextBox();
            this.lblLicense   = new System.Windows.Forms.Label();
            this.txtLicense   = new System.Windows.Forms.TextBox();
            this.btnAdd       = new System.Windows.Forms.Button();
            this.btnUpdate    = new System.Windows.Forms.Button();
            this.btnDelete    = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.SuspendLayout();

            int x = 540;

            // dgvCustomers
            this.dgvCustomers.AllowUserToAddRows       = false;
            this.dgvCustomers.AutoSizeColumnsMode       = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.Location                  = new System.Drawing.Point(20, 20);
            this.dgvCustomers.Name                      = "dgvCustomers";
            this.dgvCustomers.ReadOnly                  = true;
            this.dgvCustomers.RowHeadersVisible         = false;
            this.dgvCustomers.SelectionMode             = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvCustomers.Size                      = new System.Drawing.Size(500, 450);
            this.dgvCustomers.TabIndex                  = 0;
            this.dgvCustomers.CellClick                += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellClick);

            // lblName
            this.lblName.Location = new System.Drawing.Point(x, 30);
            this.lblName.Name     = "lblName";
            this.lblName.Size     = new System.Drawing.Size(100, 25);
            this.lblName.TabIndex = 1;
            this.lblName.Text     = "Full Name:";

            // txtFullName
            this.txtFullName.Location = new System.Drawing.Point(x + 110, 30);
            this.txtFullName.Name     = "txtFullName";
            this.txtFullName.Size     = new System.Drawing.Size(200, 25);
            this.txtFullName.TabIndex = 2;

            // lblCNIC
            this.lblCNIC.Location = new System.Drawing.Point(x, 70);
            this.lblCNIC.Name     = "lblCNIC";
            this.lblCNIC.Size     = new System.Drawing.Size(100, 25);
            this.lblCNIC.TabIndex = 3;
            this.lblCNIC.Text     = "CNIC:";

            // txtCNIC
            this.txtCNIC.Location = new System.Drawing.Point(x + 110, 70);
            this.txtCNIC.Name     = "txtCNIC";
            this.txtCNIC.Size     = new System.Drawing.Size(200, 25);
            this.txtCNIC.TabIndex = 4;

            // lblPhone
            this.lblPhone.Location = new System.Drawing.Point(x, 110);
            this.lblPhone.Name     = "lblPhone";
            this.lblPhone.Size     = new System.Drawing.Size(100, 25);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text     = "Phone:";

            // txtPhone
            this.txtPhone.Location = new System.Drawing.Point(x + 110, 110);
            this.txtPhone.Name     = "txtPhone";
            this.txtPhone.Size     = new System.Drawing.Size(200, 25);
            this.txtPhone.TabIndex = 6;

            // lblEmail
            this.lblEmail.Location = new System.Drawing.Point(x, 150);
            this.lblEmail.Name     = "lblEmail";
            this.lblEmail.Size     = new System.Drawing.Size(100, 25);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text     = "Email:";

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(x + 110, 150);
            this.txtEmail.Name     = "txtEmail";
            this.txtEmail.Size     = new System.Drawing.Size(200, 25);
            this.txtEmail.TabIndex = 8;

            // lblAddress
            this.lblAddress.Location = new System.Drawing.Point(x, 190);
            this.lblAddress.Name     = "lblAddress";
            this.lblAddress.Size     = new System.Drawing.Size(100, 25);
            this.lblAddress.TabIndex = 9;
            this.lblAddress.Text     = "Address:";

            // txtAddress
            this.txtAddress.Location  = new System.Drawing.Point(x + 110, 190);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name      = "txtAddress";
            this.txtAddress.Size      = new System.Drawing.Size(200, 60);
            this.txtAddress.TabIndex  = 10;

            // lblLicense
            this.lblLicense.Location = new System.Drawing.Point(x, 270);
            this.lblLicense.Name     = "lblLicense";
            this.lblLicense.Size     = new System.Drawing.Size(100, 25);
            this.lblLicense.TabIndex = 11;
            this.lblLicense.Text     = "License No:";

            // txtLicense
            this.txtLicense.Location = new System.Drawing.Point(x + 110, 270);
            this.txtLicense.Name     = "txtLicense";
            this.txtLicense.Size     = new System.Drawing.Size(200, 25);
            this.txtLicense.TabIndex = 12;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(x, 330);
            this.btnAdd.Name     = "btnAdd";
            this.btnAdd.Size     = new System.Drawing.Size(80, 35);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text     = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click   += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(x + 100, 330);
            this.btnUpdate.Name     = "btnUpdate";
            this.btnUpdate.Size     = new System.Drawing.Size(80, 35);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text     = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click   += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(x + 200, 330);
            this.btnDelete.Name     = "btnDelete";
            this.btnDelete.Size     = new System.Drawing.Size(80, 35);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text     = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click   += new System.EventHandler(this.btnDelete_Click);

            // CustomerManagementForm
            this.ClientSize    = new System.Drawing.Size(950, 520);
            this.Controls.Add(this.dgvCustomers);
            this.Controls.Add(this.lblName);    this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblCNIC);    this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.lblPhone);   this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmail);   this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblAddress); this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblLicense); this.Controls.Add(this.txtLicense);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Name          = "CustomerManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Customer Management";
            this.Load         += new System.EventHandler(this.CustomerManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Label    lblName;
        private System.Windows.Forms.TextBox  txtFullName;
        private System.Windows.Forms.Label    lblCNIC;
        private System.Windows.Forms.TextBox  txtCNIC;
        private System.Windows.Forms.Label    lblPhone;
        private System.Windows.Forms.TextBox  txtPhone;
        private System.Windows.Forms.Label    lblEmail;
        private System.Windows.Forms.TextBox  txtEmail;
        private System.Windows.Forms.Label    lblAddress;
        private System.Windows.Forms.TextBox  txtAddress;
        private System.Windows.Forms.Label    lblLicense;
        private System.Windows.Forms.TextBox  txtLicense;
        private System.Windows.Forms.Button   btnAdd;
        private System.Windows.Forms.Button   btnUpdate;
        private System.Windows.Forms.Button   btnDelete;
    }
}
