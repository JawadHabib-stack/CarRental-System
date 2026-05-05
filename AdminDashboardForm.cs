#nullable disable
using System;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class AdminDashboardForm : Form
    {
        private readonly int    _userId;
        private readonly string _username;

        public AdminDashboardForm(int userId, string username)
        {
            _userId   = userId;
            _username = username;
            InitializeComponent();
            this.Text = $"Car Rental — Admin: {username}";
        }

        private void btnCarMgmt_Click(object sender, EventArgs e)
        {
            new CarManagementForm().ShowDialog();
        }

        private void btnCustomerMgmt_Click(object sender, EventArgs e)
        {
            new CustomerManagementForm().ShowDialog();
        }

        private void btnAllBookings_Click(object sender, EventArgs e)
        {
            new AllBookingsForm().ShowDialog();
        }

        private void btnAllReturns_Click(object sender, EventArgs e)
        {
            new AllReturnsForm().ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new AdminReportsForm().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }
    }
}
