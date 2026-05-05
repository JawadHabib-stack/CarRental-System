#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class CustomerManagementForm : Form
    {
        private int _selectedCustomerId = -1;

        public CustomerManagementForm()
        {
            InitializeComponent();
        }

        private void CustomerManagementForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = "SELECT CustomerID, FullName, CNIC, Phone, Email, Address, LicenseNumber " +
                                     "FROM Customers ORDER BY CustomerID";
                var da = new SqlDataAdapter(query, con);
                var dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCustomers.Rows[e.RowIndex];
            _selectedCustomerId = Convert.ToInt32(row.Cells["CustomerID"].Value);
            txtFullName.Text    = row.Cells["FullName"].Value.ToString();
            txtCNIC.Text        = row.Cells["CNIC"].Value.ToString();
            txtPhone.Text       = row.Cells["Phone"].Value.ToString();
            txtEmail.Text       = row.Cells["Email"].Value.ToString();
            txtAddress.Text     = row.Cells["Address"].Value.ToString();
            txtLicense.Text     = row.Cells["LicenseNumber"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtCNIC.Text)     ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Name, CNIC, and Phone are required."); return; }

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"INSERT INTO Customers (FullName, CNIC, Phone, Email, Address, LicenseNumber, RegistrationDate)
                                       VALUES (@name, @cnic, @phone, @email, @addr, @license, GETDATE())";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name",    txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cnic",    txtCNIC.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone",   txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email",   txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@addr",    txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@license", txtLicense.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCustomers();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == -1) { MessageBox.Show("Select a customer to update."); return; }

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = "UPDATE Customers SET FullName=@name, CNIC=@cnic, Phone=@phone, " +
                                     "Email=@email, Address=@addr, LicenseNumber=@license WHERE CustomerID=@id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name",    txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cnic",    txtCNIC.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone",   txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email",   txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@addr",    txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@license", txtLicense.Text.Trim());
                    cmd.Parameters.AddWithValue("@id",      _selectedCustomerId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCustomers();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == -1) { MessageBox.Show("Select a customer to delete."); return; }
            if (MessageBox.Show("Delete this customer? Their bookings will also be deleted.", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", _selectedCustomerId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCustomers();
            ClearFields();
        }

        private void ClearFields()
        {
            txtFullName.Text = txtCNIC.Text = txtPhone.Text =
            txtEmail.Text    = txtAddress.Text = txtLicense.Text = string.Empty;
            _selectedCustomerId = -1;
        }
    }
}
