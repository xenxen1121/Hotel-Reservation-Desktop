using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;

namespace HotelReservationSystem.Services
{
    public partial class RoomForm: Form
    {
        private readonly ApiService apiService = new ApiService();

        private int selectedRoomId = 0;

        public RoomForm()
        {
            InitializeComponent();
        }

        private async void RoomForm_Load(object sender, EventArgs e)
        {
            await LoadRooms();
        }

        private async Task LoadRooms()
        {
            dgvRooms.DataSource = await apiService.GetRooms();
        }

        private void dgvRooms_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];

                selectedRoomId = Convert.ToInt32(row.Cells["Id"].Value);

                txtRoomNum.Text = row.Cells["RoomNumber"].Value.ToString();
                cbxRoomType.Text = row.Cells["RoomType"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
               // chkAvailable.Checked = Convert.ToBoolean(row.Cells["IsAvailable"].Value);
            }
        }

        private async void btnAdd_Click_1(object sender, EventArgs e)
        {
            Rooms room = new Rooms()
            {
                RoomNumber = txtRoomNum.Text,
                RoomType = cbxRoomType.Text,
                Price = decimal.Parse(txtPrice.Text),
               // IsAvailable = chkAvailable.Checked
            };

            await apiService.AddRoom(room);

            MessageBox.Show("Room Added Successfully");

            await LoadRooms();
            txtPrice.Clear();
            txtRoomNum.Clear();
            cbxRoomType.SelectedIndex = -1;
        }

        private async void btnUpdate_Click_1(object sender, EventArgs e)
        {
            Rooms room = new Rooms()
            {
                Id = selectedRoomId,
                RoomNumber = txtRoomNum.Text,
                RoomType = cbxRoomType.Text,
                Price = decimal.Parse(txtPrice.Text),
               // IsAvailable = chkAvailable.Checked
            };

            await apiService.UpdateRoom(selectedRoomId, room);

            MessageBox.Show("Room Updated Successfully");

            await LoadRooms();
            txtPrice.Clear();
            txtRoomNum.Clear();
            cbxRoomType.SelectedIndex = -1;
        }

        private async void btnDelete_Click_1(object sender, EventArgs e)
        {
            await apiService.DeleteRoom(selectedRoomId);

            MessageBox.Show("Room Deleted Successfully");

            await LoadRooms();
            txtPrice.Clear();
            txtRoomNum.Clear();
            cbxRoomType.SelectedIndex = -1;
        }

       
    }
}
