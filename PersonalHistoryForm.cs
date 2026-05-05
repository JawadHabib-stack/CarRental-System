#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class PersonalHistoryForm : Form
    {
        private readonly int _userId;

        public PersonalHistoryForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        private void PersonalHistoryForm_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"SELECT b.BookingID, c.CarNumber, c.Model, c.Brand,
                                              b.StartDate, b.EndDate, b.TotalAmount, b.Status,
                                              r.ReturnDate, r.TotalPaid AS AmountPaid
                                       FROM Bookings b
                                       JOIN Cars c          ON b.CarID      = c.CarID
                                       LEFT JOIN Returns r   ON b.BookingID  = r.BookingID
                                       WHERE b.UserID = @uid
                                       ORDER BY b.BookingDate DESC";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uid", _userId);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvHistory.DataSource = dt;
                }
            }
        }
    }
}
