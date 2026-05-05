namespace CarRentalSystem
{
    partial class LoginForm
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
            this.lblTitle    = new System.Windows.Forms.Label();
            this.lblRole     = new System.Windows.Forms.Label();
            this.cboRole     = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin    = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location  = new System.Drawing.Point(80, 20);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Size      = new System.Drawing.Size(240, 30);
            this.lblTitle.TabIndex  = 0;
            this.lblTitle.Text      = "Car Rental System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblRole
            this.lblRole.Location  = new System.Drawing.Point(50, 70);
            this.lblRole.Name      = "lblRole";
            this.lblRole.Size      = new System.Drawing.Size(80, 25);
            this.lblRole.TabIndex  = 1;
            this.lblRole.Text      = "Role:";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // cboRole
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Items.AddRange(new object[] { "Admin", "User" });
            this.cboRole.Location      = new System.Drawing.Point(140, 70);
            this.cboRole.Name          = "cboRole";
            this.cboRole.Size          = new System.Drawing.Size(180, 25);
            this.cboRole.TabIndex      = 2;
            this.cboRole.SelectedIndex = 0;

            // lblUsername
            this.lblUsername.Location  = new System.Drawing.Point(50, 110);
            this.lblUsername.Name      = "lblUsername";
            this.lblUsername.Size      = new System.Drawing.Size(80, 25);
            this.lblUsername.TabIndex  = 3;
            this.lblUsername.Text      = "Username:";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(140, 110);
            this.txtUsername.Name     = "txtUsername";
            this.txtUsername.Size     = new System.Drawing.Size(180, 25);
            this.txtUsername.TabIndex = 4;

            // lblPassword
            this.lblPassword.Location  = new System.Drawing.Point(50, 150);
            this.lblPassword.Name      = "lblPassword";
            this.lblPassword.Size      = new System.Drawing.Size(80, 25);
            this.lblPassword.TabIndex  = 5;
            this.lblPassword.Text      = "Password:";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtPassword
            this.txtPassword.Location     = new System.Drawing.Point(140, 150);
            this.txtPassword.Name         = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size         = new System.Drawing.Size(180, 25);
            this.txtPassword.TabIndex     = 6;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(150, 200);
            this.btnLogin.Name     = "btnLogin";
            this.btnLogin.Size     = new System.Drawing.Size(100, 35);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text     = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click   += new System.EventHandler(this.btnLogin_Click);

            // LoginForm
            this.ClientSize            = new System.Drawing.Size(400, 280);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cboRole);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle       = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox           = false;
            this.Name                  = "LoginForm";
            this.StartPosition         = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                  = "Car Rental System - Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label    lblTitle;
        private System.Windows.Forms.Label    lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label    lblUsername;
        private System.Windows.Forms.TextBox  txtUsername;
        private System.Windows.Forms.Label    lblPassword;
        private System.Windows.Forms.TextBox  txtPassword;
        private System.Windows.Forms.Button   btnLogin;
    }
}
