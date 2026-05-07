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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            dashboard();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            ClientForm cf = new ClientForm();
            cf.TopLevel = false;
            pnlContent.Controls.Add(cf);
            cf.BringToFront();
            cf.Show();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            RoomForm rf = new RoomForm();
            rf.TopLevel = false;
            pnlContent.Controls.Add(rf);
            rf.BringToFront();
            rf.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard intro = new Dashboard();
            intro.TopLevel = false;
            pnlContent.Controls.Add(intro);
            intro.BringToFront();
            intro.Show();
        }

        private void dashboard()
        {

            Dashboard intro = new Dashboard();
            intro.TopLevel = false;
            pnlContent.Controls.Add(intro);
            intro.BringToFront();
            intro.Show();

        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            Reservartion reserve = new Reservartion();
            reserve.TopLevel = false;
            pnlContent.Controls.Add(reserve);
            reserve.BringToFront();
            reserve.Show();
        }
    }
}
