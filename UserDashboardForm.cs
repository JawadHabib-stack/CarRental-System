#nullable disable
using System;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class UserDashboardForm : Form
    {
        private readonly int    _userId;
        private readonly string _username;

        public UserDashboardForm(int userId, string username)
        {
            _userId   = userId;
            _username = username;
            InitializeComponent();
            this.Text = $"Car Rental — User: {username}";
        }

        private void btnBrowseCars_Click(object sender, EventArgs e)
        {
            new BrowseCarsForm(_userId, false).ShowDialog();
        }

        private void btnBookCar_Click(object sender, EventArgs e)
        {
            new BookingForm(_userId, false).ShowDialog();
        }

        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            new MyBookingsForm(_userId).ShowDialog();
        }

        private void btnReturnCar_Click(object sender, EventArgs e)
        {
            new ReturnForm(_userId, false).ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            new PersonalHistoryForm(_userId).ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }
    }
}
