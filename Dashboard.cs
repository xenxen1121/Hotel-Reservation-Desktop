using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelReservationSystem.Services;

namespace HotelReservationSystem
{
    public partial class Dashboard: Form
    {
        private ApiService apiService = new ApiService();
        public Dashboard()
        {
            InitializeComponent();
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            await LoadDashboardData();
        }
        private async Task LoadDashboardData()
        {
            var clients = await apiService.GetClients();
            var rooms = await apiService.GetRooms();
            var reservations = await apiService.GetReservations();

            lblClient.Text = clients.Count.ToString();

            lblRooms.Text = rooms.Count.ToString();

            lblReserve.Text = reservations.Count.ToString();
        }
    }
}
