#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class ReturnForm : Form
    {
        private readonly int  _userId;
        private readonly bool _isAdmin;

        public ReturnForm(int userId, bool isAdmin)
        {
            _userId  = userId;
            _isAdmin = isAdmin;
            InitializeComponent();
            this.Text = _isAdmin ? "Process Return (Admin)" : "Return My Car";
        }

        private void ReturnForm_Load(object sender, EventArgs e)
        {
            LoadActiveBookings();
        }

        private void LoadActiveBookings()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                string query = _isAdmin
                    ? @"SELECT b.BookingID, c.CarNumber, cust.FullName AS Customer, b.StartDate, b.EndDate, b.TotalAmount
                        FROM Bookings b
                        JOIN Cars c         ON b.CarID      = c.CarID
                        JOIN Customers cust ON b.CustomerID = cust.CustomerID
                        WHERE b.Status = 'Active'"
                    : @"SELECT b.BookingID, c.CarNumber, cust.FullName AS Customer, b.StartDate, b.EndDate, b.TotalAmount
                        FROM Bookings b
                        JOIN Cars c         ON b.CarID      = c.CarID
                        JOIN Customers cust ON b.CustomerID = cust.CustomerID
                        WHERE b.Status = 'Active' AND b.UserID = @uid";

                using (var cmd = new SqlCommand(query, con))
                {
                    if (!_isAdmin) cmd.Parameters.AddWithValue("@uid", _userId);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cboBooking.DisplayMember = "Customer";
                    cboBooking.ValueMember   = "BookingID";
                    cboBooking.DataSource    = dt;
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (cboBooking.SelectedValue == null) return;
            decimal lateFee    = decimal.TryParse(txtLateFee.Text,    out decimal lf)  ? lf  : 0;
            decimal additional = decimal.TryParse(txtAdditional.Text, out decimal add) ? add : 0;

            decimal baseAmount;
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT TotalAmount FROM Bookings WHERE BookingID = @bid", con))
                {
                    cmd.Parameters.AddWithValue("@bid", (int)cboBooking.SelectedValue);
                    baseAmount = (decimal)cmd.ExecuteScalar();
                }
            }
            txtTotalPaid.Text = (baseAmount + lateFee + additional).ToString("N2");
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (cboBooking.SelectedValue == null) { MessageBox.Show("Select a booking."); return; }
            if (!decimal.TryParse(txtTotalPaid.Text, out decimal total) || total <= 0)
            { MessageBox.Show("Calculate total first."); return; }

            int     bookingId  = (int)cboBooking.SelectedValue;
            decimal lateFee    = decimal.TryParse(txtLateFee.Text,    out decimal lf)  ? lf  : 0;
            decimal additional = decimal.TryParse(txtAdditional.Text, out decimal add) ? add : 0;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        const string insertReturn = @"INSERT INTO Returns (BookingID, ReturnDate, LateFee, AdditionalCharges, TotalPaid, Remarks)
                                                      VALUES (@bid, GETDATE(), @late, @add, @total, '')";
                        using (var cmd = new SqlCommand(insertReturn, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@bid",   bookingId);
                            cmd.Parameters.AddWithValue("@late",  lateFee);
                            cmd.Parameters.AddWithValue("@add",   additional);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand("UPDATE Bookings SET Status = 'Completed' WHERE BookingID = @bid", con, trans))
                        {
                            cmd.Parameters.AddWithValue("@bid", bookingId);
                            cmd.ExecuteNonQuery();
                        }
                        int carId;
                        using (var cmd = new SqlCommand("SELECT CarID FROM Bookings WHERE BookingID = @bid", con, trans))
                        {
                            cmd.Parameters.AddWithValue("@bid", bookingId);
                            carId = (int)cmd.ExecuteScalar();
                        }
                        using (var cmd = new SqlCommand("UPDATE Cars SET Status = 'Available' WHERE CarID = @cid", con, trans))
                        {
                            cmd.Parameters.AddWithValue("@cid", carId);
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
            MessageBox.Show("Return processed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
