using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;

namespace HotelReservationSystem
{
    public partial class Reservartion: Form
    {
        private readonly ApiService apiService = new ApiService();
        private int selectedReservationId = 0;
        public Reservartion()
        {
            InitializeComponent();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            Reservation reservation = new Reservation()
            {
                ClientId = Convert.ToInt32(cbxClient.SelectedValue),
                RoomId = Convert.ToInt32(cbxRoom.SelectedValue),
                CheckInDate = dtpCheckIn.Value,
                CheckOutDate = dtpCheckOut.Value
            };

            await apiService.AddReservation(reservation);
            cbxClient.SelectedIndex = -1;
            cbxRoom.SelectedIndex = -1;
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            Reservation reservation = new Reservation()
            {
                Id = selectedReservationId,
                ClientId = Convert.ToInt32(cbxClient.SelectedValue),
                RoomId = Convert.ToInt32(cbxRoom.SelectedValue),
                CheckInDate = dtpCheckIn.Value,
                CheckOutDate = dtpCheckOut.Value
            };

            await apiService.UpdateReservation(selectedReservationId, reservation);

            MessageBox.Show("Reservation Updated Successfully");

            await LoadReservations();
            cbxClient.SelectedIndex = -1;
            cbxRoom.SelectedIndex = -1;
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await apiService.DeleteReservation(selectedReservationId);

            MessageBox.Show("Reservation Deleted Successfully");

            await LoadReservations();
            cbxClient.SelectedIndex = -1;
            cbxRoom.SelectedIndex = -1;
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;
        }

        private void dgvReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReservations.Rows[e.RowIndex];

                selectedReservationId = Convert.ToInt32(row.Cells["Id"].Value);

                cbxClient.SelectedValue = row.Cells["ClientId"].Value;
                cbxRoom.SelectedValue = row.Cells["RoomId"].Value;

                dtpCheckIn.Value = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
                dtpCheckOut.Value = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            }
        }
        private async Task LoadReservations()
        {
            dgvReservations.DataSource = await apiService.GetReservations();
        }

        private async void Reservartion_Load(object sender, EventArgs e)
        {
            await LoadReservations();
            await LoadComboBoxes();
        }
        private async Task LoadComboBoxes()
        {
            cbxClient.DataSource = await apiService.GetClients();
            cbxClient.DisplayMember = "FullName";
            cbxClient.ValueMember = "Id";

            cbxRoom.DataSource = await apiService.GetRooms();
            cbxRoom.DisplayMember = "RoomNumber";
            cbxRoom.ValueMember = "Id";
        }
    }
}
