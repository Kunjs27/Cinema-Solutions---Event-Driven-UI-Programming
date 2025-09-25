using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class movies_main : Form
    {

        SqlConnection con;
        string query;
        SqlDataAdapter sda;
        SqlCommand cmd;
        DataTable dt;
        
        DataRow row;
        public movies_main(string textfromform1)
        {
            InitializeComponent();
            dataGridView1.Hide();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            button1.Hide();
            button2.Hide();
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\kunj\eup mini project\Movie Rental System\WindowsFormsApp1\Database1.mdf"";Integrated Security=True");
            label6.Hide();
            label5.Text = textfromform1;
            this.Size = new Size(1110, 700);
            pictureBox5.Hide(); pictureBox1.Hide(); pictureBox7.Hide(); pictureBox8.Hide(); 
            label2.MouseEnter += new EventHandler(label2_MouseEnter);
            label2.MouseLeave += new EventHandler(label2_Mouseleave);
            menuStrip1.Dock = DockStyle.Top;

            // Align the MenuStrip items to the right
            menuStrip1.RightToLeft = RightToLeft.Yes;
            

        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (!pictureBox5.Visible)
            {
                label2.Text = "show less";
                pictureBox5.Show(); pictureBox1.Show(); pictureBox7.Show(); pictureBox8.Show();
            }
            else
            {
                label2.Text = "see all>";
                pictureBox5.Hide(); pictureBox1.Hide(); pictureBox7.Hide(); pictureBox8.Hide();
            }
            
        }

        public void label2_MouseEnter(object sender, EventArgs e)
        {
            label2.ForeColor = Color.White;
        }
        public void label2_Mouseleave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Black;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            movie_6 M6 = new movie_6();
            M6.Show();

            string user_name = label5.Text;
            string movie_name = "UNDER PARIS";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            movie_2 M2 = new movie_2();
            M2.Show();
          

            string user_name = label5.Text;
            string movie_name = "SRIKANTH";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            movie_3 M3 = new movie_3();
            M3.Show();
            string user_name = label5.Text;
            string movie_name = "KALKI";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            movie_4 M4 = new movie_4();
            M4.Show();
            string user_name = label5.Text;
            string movie_name = "ARTICLE 370";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            movie_5 M5 = new movie_5();
            M5.Show();
            string user_name = label5.Text;
            string movie_name = "BAD BOYS: Ride or Die";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            movie_7 M7 = new movie_7();
            M7.Show();
            string user_name = label5.Text;
            string movie_name = "FIGHTER";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            movie_8 M8 = new movie_8();
            M8.Show();
            string user_name = label5.Text;
            string movie_name = "DAMSEL";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            movie_1 M1 = new movie_1();
            M1.Show();
            string user_name = label5.Text;
            string movie_name = "CODE 8: part II";
            string date = "Last seen: " + DateTime.Today.ToString("dd/MM/yy");
            con.Open();
            query = "INSERT INTO history (user_name, movie_name, date) VALUES (@user_name, @movie_name, @date)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user_name", user_name);
            cmd.Parameters.AddWithValue("@movie_name", movie_name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private void dToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            login lg = new login();
            lg.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
        private void moviehistory()
        {
            string user_name = label5.Text;

            query = "SELECT user_name, movie_name, date FROM history WHERE user_name = @_user_name";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@_user_name", user_name);
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void historyToolStripMenuItem_Click(object sender, EventArgs e)
        {

            moviehistory();
            dataGridView1.Show();
            button1.Show();
            button2.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            dataGridView1.Hide();
            button1.Hide();
            button2.Hide();
        }
        private void clear()
        {
            string user_name = label5.Text;
            query = "DELETE FROM history WHERE user_name = @_user_name";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@_user_name", user_name);
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}

