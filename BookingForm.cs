#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class BookingForm : Form
    {
        private readonly int  _userId;
        private readonly bool _isAdmin;

        public BookingForm(int userId, bool isAdmin)
        {
            _userId  = userId;
            _isAdmin = isAdmin;
            InitializeComponent();
            this.Text = _isAdmin ? "Create Booking (Admin)" : "Book a Car";
        }

        private void BookingForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadAvailableCars();
        }

        private void LoadCustomers()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                var da = new SqlDataAdapter("SELECT CustomerID, FullName FROM Customers ORDER BY FullName", con);
                var dt = new DataTable();
                da.Fill(dt);
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember   = "CustomerID";
                cboCustomer.DataSource    = dt;
            }
        }

        private void LoadAvailableCars()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                var da = new SqlDataAdapter(
                    "SELECT CarID, CarNumber, Model, Brand, DailyRate FROM Cars WHERE Status = 'Available' ORDER BY Brand", con);
                var dt = new DataTable();
                da.Fill(dt);
                cboCar.DisplayMember = "CarNumber";
                cboCar.ValueMember   = "CarID";
                cboCar.DataSource    = dt;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (cboCar.SelectedValue == null) return;
            int days = (dtpEnd.Value - dtpStart.Value).Days;
            if (days <= 0) { MessageBox.Show("End date must be after start date."); return; }

            decimal dailyRate;
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT DailyRate FROM Cars WHERE CarID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", (int)cboCar.SelectedValue);
                    dailyRate = (decimal)cmd.ExecuteScalar();
                }
            }
            txtTotalAmount.Text = (dailyRate * days).ToString("N2");
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null || cboCar.SelectedValue == null)
            { MessageBox.Show("Select customer and car."); return; }
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal amount) || amount <= 0)
            { MessageBox.Show("Calculate total amount first."); return; }
            if ((dtpEnd.Value - dtpStart.Value).Days <= 0)
            { MessageBox.Show("Invalid date range."); return; }

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        const string insertBooking = @"INSERT INTO Bookings (CustomerID, CarID, UserID, StartDate, EndDate, TotalAmount, BookingDate, Status)
                                                       VALUES (@cid, @carid, @uid, @start, @end, @amt, GETDATE(), 'Active')";
                        using (var cmd = new SqlCommand(insertBooking, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@cid",   (int)cboCustomer.SelectedValue);
                            cmd.Parameters.AddWithValue("@carid", (int)cboCar.SelectedValue);
                            cmd.Parameters.AddWithValue("@uid",   _userId);
                            cmd.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                            cmd.Parameters.AddWithValue("@end",   dtpEnd.Value.Date);
                            cmd.Parameters.AddWithValue("@amt",   amount);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand("UPDATE Cars SET Status = 'Rented' WHERE CarID = @carid", con, trans))
                        {
                            cmd.Parameters.AddWithValue("@carid", (int)cboCar.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            MessageBox.Show("Booking successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
