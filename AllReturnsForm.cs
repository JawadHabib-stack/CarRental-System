#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class AllReturnsForm : Form
    {
        public AllReturnsForm()
        {
            InitializeComponent();
        }

        private void AllReturnsForm_Load(object sender, EventArgs e)
        {
            LoadReturns();
        }

        private void LoadReturns()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"SELECT r.ReturnID, cust.FullName AS Customer, c.CarNumber,
                                              b.StartDate, b.EndDate,
                                              r.ReturnDate, r.LateFee, r.AdditionalCharges, r.TotalPaid
                                       FROM Returns r
                                       JOIN Bookings b    ON r.BookingID  = b.BookingID
                                       JOIN Customers cust ON b.CustomerID = cust.CustomerID
                                       JOIN Cars c         ON b.CarID      = c.CarID
                                       ORDER BY r.ReturnDate DESC";
                var da = new SqlDataAdapter(query, con);
                var dt = new DataTable();
                da.Fill(dt);
                dgvReturns.DataSource = dt;
            }
        }
    }
}
