using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.payment2;

namespace WindowsFormsApp1
{
    public partial class movie_5 : Form, Slinklable
    {
        public movie_5()
        {
            InitializeComponent();
            linkLabel1.Hide();
            linkLabel2.Hide();
            this.Size = new Size(1110, 430);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string location = " ";  // Example location
            string time = " ";
            string movie = "BAD BOYS: Ride or Die";
            book_tickets_1 bt1 = new book_tickets_1(location, time, movie);  // Pass the arguments
            bt1.Show();
            this.Hide();
        }
        public void showlinklable()
        {
            linkLabel1.Show();
        }
        public void hideLinkLable()
        {
            linkLabel2.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.netflix.com/watch/81762792?trackId=255824129&tctx=0%2C0%2C1a640701-9321-4cff-9f25-fe8d35a7e5c7-75863354%2C1a640701-9321-4cff-9f25-fe8d35a7e5c7-75863354%7C2%2Cunknown%2C%2C%2C%2C%2CVideo%3A81762792%2C");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            payment2 pt = new payment2(this);
            pt.Show();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.netflix.com/watch/81762792?trackId=255824129&tctx=0%2C0%2C1a640701-9321-4cff-9f25-fe8d35a7e5c7-75863354%2C1a640701-9321-4cff-9f25-fe8d35a7e5c7-75863354%7C2%2Cunknown%2C%2C%2C%2C%2CVideo%3A81762792%2C");
            linkLabel2.Hide();
        }
    }
}
