#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalSystem
{
    public partial class CarManagementForm : Form
    {
        private int _selectedCarId = -1;

        public CarManagementForm()
        {
            InitializeComponent();
        }

        private void CarManagementForm_Load(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = "SELECT CarID, CarNumber, Model, Brand, Year, Color, DailyRate, Status FROM Cars ORDER BY CarID";
                var da = new SqlDataAdapter(query, con);
                var dt = new DataTable();
                da.Fill(dt);
                dgvCars.DataSource = dt;
            }
        }

        private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCars.Rows[e.RowIndex];
            _selectedCarId      = Convert.ToInt32(row.Cells["CarID"].Value);
            txtCarNumber.Text   = row.Cells["CarNumber"].Value.ToString();
            txtModel.Text       = row.Cells["Model"].Value.ToString();
            txtBrand.Text       = row.Cells["Brand"].Value.ToString();
            txtYear.Text        = row.Cells["Year"].Value.ToString();
            txtColor.Text       = row.Cells["Color"].Value.ToString();
            txtDailyRate.Text   = row.Cells["DailyRate"].Value.ToString();
            cboStatus.Text      = row.Cells["Status"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarNumber.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text)     ||
                string.IsNullOrWhiteSpace(txtBrand.Text)     ||
                !decimal.TryParse(txtDailyRate.Text, out decimal rate))
            {
                MessageBox.Show("Please fill all required fields correctly.");
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year))
                year = DateTime.Now.Year;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = @"INSERT INTO Cars (CarNumber, Model, Brand, Year, Color, DailyRate, Status, AddedDate)
                                       VALUES (@num, @model, @brand, @year, @color, @rate, @status, GETDATE())";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@num",    txtCarNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@model",  txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("@brand",  txtBrand.Text.Trim());
                    cmd.Parameters.AddWithValue("@year",   year);
                    cmd.Parameters.AddWithValue("@color",  txtColor.Text.Trim());
                    cmd.Parameters.AddWithValue("@rate",   rate);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCars();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCarId == -1) { MessageBox.Show("Select a car to update."); return; }
            if (!decimal.TryParse(txtDailyRate.Text, out decimal rate)) rate = 0;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                const string query = "UPDATE Cars SET CarNumber=@num, Model=@model, Brand=@brand, Year=@year, " +
                                     "Color=@color, DailyRate=@rate, Status=@status WHERE CarID=@id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@num",    txtCarNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@model",  txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("@brand",  txtBrand.Text.Trim());
                    cmd.Parameters.AddWithValue("@year",   int.Parse(txtYear.Text));
                    cmd.Parameters.AddWithValue("@color",  txtColor.Text.Trim());
                    cmd.Parameters.AddWithValue("@rate",   rate);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@id",     _selectedCarId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCars();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCarId == -1) { MessageBox.Show("Select a car to delete."); return; }
            if (MessageBox.Show("Delete this car? Related bookings will be affected.", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (var con = new SqlConnection(AppConfig.ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM Cars WHERE CarID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", _selectedCarId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadCars();
            ClearFields();
        }

        private void ClearFields()
        {
            txtCarNumber.Text = txtModel.Text = txtBrand.Text =
            txtYear.Text      = txtColor.Text = txtDailyRate.Text = string.Empty;
            cboStatus.SelectedIndex = -1;
            _selectedCarId = -1;
        }
    }
}
