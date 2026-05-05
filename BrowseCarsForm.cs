#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class BrowseCarsForm : Form
    {
        private readonly int  _userId;
        private readonly bool _isAdmin;

        public BrowseCarsForm(int userId, bool isAdmin)
        {
            _userId  = userId;
            _isAdmin = isAdmin;
            InitializeComponent();
        }

        private void BrowseCarsForm_Load(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            try
            {
                using (var con = new SqlConnection(AppConfig.ConnectionString))
                {
                    con.Open();
                    string query = cboFilter.SelectedIndex == 1
                        ? "SELECT CarID, CarNumber, Model, Brand, Year, Color, DailyRate, Status FROM Cars WHERE Status = 'Available' ORDER BY Brand"
                        : "SELECT CarID, CarNumber, Model, Brand, Year, Color, DailyRate, Status FROM Cars ORDER BY Brand";

                    var da = new SqlDataAdapter(query, con);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvCars.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading cars: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
