#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class AllBookingsForm : Form
    {
        private int _selectedBookingId = -1;

        public AllBookingsForm()
        {
            InitializeComponent();
        }

        private void AllBookingsForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void dgvBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                _selectedBookingId = Convert.ToInt32(dgvBookings.Rows[e.RowIndex].Cells["BookingID"].Value);
        }

        private void LoadBookings()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"SELECT b.BookingID, cust.FullName AS Customer, c.CarNumber, c.Model, c.Brand,
                                              b.StartDate, b.EndDate, b.TotalAmount, b.Status, u.Username AS BookedBy
                                       FROM Bookings b
                                       JOIN Customers cust ON b.CustomerID = cust.CustomerID
                                       JOIN Cars c         ON b.CarID      = c.CarID
                                       JOIN Users u        ON b.UserID     = u.UserID
                                       ORDER BY b.BookingDate DESC";
                var da = new SqlDataAdapter(query, con);
                var dt = new DataTable();
                da.Fill(dt);
                dgvBookings.DataSource = dt;
            }
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (_selectedBookingId == -1) { MessageBox.Show("Select a booking to cancel."); return; }
            if (MessageBox.Show("Cancel this booking? The car will become available.", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    int carId;
                    using (var cmd = new SqlCommand("SELECT CarID FROM Bookings WHERE BookingID = @bid", con, trans))
                    {
                        cmd.Parameters.AddWithValue("@bid", _selectedBookingId);
                        carId = (int)cmd.ExecuteScalar();
                    }
                    using (var cmd = new SqlCommand("UPDATE Bookings SET Status = 'Cancelled' WHERE BookingID = @bid", con, trans))
                    {
                        cmd.Parameters.AddWithValue("@bid", _selectedBookingId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqlCommand("UPDATE Cars SET Status = 'Available' WHERE CarID = @cid", con, trans))
                    {
                        cmd.Parameters.AddWithValue("@cid", carId);
                        cmd.ExecuteNonQuery();
                    }
                    trans.Commit();
                }
            }
            _selectedBookingId = -1;
            LoadBookings();
            MessageBox.Show("Booking cancelled.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
