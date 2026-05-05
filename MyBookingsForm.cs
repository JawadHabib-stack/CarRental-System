#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class MyBookingsForm : Form
    {
        private readonly int _userId;

        public MyBookingsForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        private void MyBookingsForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void LoadBookings()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"SELECT b.BookingID, c.CarNumber, c.Model, c.Brand,
                                              cust.FullName AS Customer,
                                              b.StartDate, b.EndDate, b.TotalAmount, b.Status
                                       FROM Bookings b
                                       JOIN Cars c      ON b.CarID      = c.CarID
                                       JOIN Customers cust ON b.CustomerID = cust.CustomerID
                                       WHERE b.UserID = @uid
                                       ORDER BY b.BookingDate DESC";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uid", _userId);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvBookings.DataSource = dt;
                }
            }
        }
    }
}
