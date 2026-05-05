#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class AdminReportsForm : Form
    {
        public AdminReportsForm()
        {
            InitializeComponent();
        }

        private void btnAllCars_Click(object sender, EventArgs e)      => LoadReport("AllCars");
        private void btnAvailableCars_Click(object sender, EventArgs e) => LoadReport("AvailableCars");
        private void btnAllBookings_Click(object sender, EventArgs e)   => LoadReport("AllBookings");

        private void LoadReport(string reportType)
        {
            string query = reportType switch
            {
                "AllCars"       => "SELECT CarID, CarNumber, Model, Brand, Year, Color, DailyRate, Status FROM Cars ORDER BY Brand",
                "AvailableCars" => "SELECT CarID, CarNumber, Model, Brand, Year, Color, DailyRate FROM Cars WHERE Status = 'Available' ORDER BY Brand",
                "AllBookings"   => @"SELECT b.BookingID, cust.FullName AS Customer, c.CarNumber,
                                            b.StartDate, b.EndDate, b.TotalAmount, b.Status
                                     FROM Bookings b
                                     JOIN Customers cust ON b.CustomerID = cust.CustomerID
                                     JOIN Cars c         ON b.CarID      = c.CarID
                                     ORDER BY b.BookingDate DESC",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(query)) return;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                var da = new SqlDataAdapter(query, con);
                var dt = new DataTable();
                da.Fill(dt);
                dgvReport.DataSource = dt;
            }
        }
    }
}
