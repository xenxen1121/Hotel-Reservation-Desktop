using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;

namespace HotelReservationSystem.Services
{
    public partial class ClientForm: Form
    {

        private readonly ApiService apiService = new ApiService();
        private int selectedClientId = 0;
        public ClientForm()
        {
            InitializeComponent();
        }

        private async void ClientForm_Load(object sender, EventArgs e)
        {
            await LoadClients();
        }
        private async Task LoadClients()
        {
            dgvClients.DataSource = await apiService.GetClients();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            Client client = new Client()
            {
                FullName = txtName.Text,
                Email = txtEmail.Text,
                Phone = txtContact.Text
            };

            await apiService.AddClient(client);

            MessageBox.Show("Client Added Successfully");

            await LoadClients();
            txtName.Clear();
            txtEmail.Clear();
            txtContact.Clear();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            Client client = new Client()
            {
                Id = selectedClientId,
                FullName = txtName.Text,
                Email = txtEmail.Text,
                Phone = txtContact.Text
            };

            await apiService.UpdateClient(selectedClientId, client);

            MessageBox.Show("Client Updated Successfully");

            await LoadClients();
            txtName.Clear();
            txtEmail.Clear();
            txtContact.Clear();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await apiService.DeleteClient(selectedClientId);

            MessageBox.Show("Client Deleted Successfully");

            await LoadClients();
            txtName.Clear();
            txtEmail.Clear();
            txtContact.Clear();
        }

        private void dgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClients.Rows[e.RowIndex];

                selectedClientId = Convert.ToInt32(row.Cells["Id"].Value);

                txtName.Text = row.Cells["FullName"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtContact.Text = row.Cells["Phone"].Value.ToString();
            }
        }
    }
}
