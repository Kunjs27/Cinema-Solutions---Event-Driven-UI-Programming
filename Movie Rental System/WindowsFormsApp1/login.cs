using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection.Emit;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace WindowsFormsApp1
{
    public partial class login : Form
    {
        SqlConnection con;
        string query;
        SqlDataAdapter sda;
        DataTable dt;
        SqlCommand cmd;
        int count;
        public login()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\kunj\eup mini project\Movie Rental System\WindowsFormsApp1\Database1.mdf"";Integrated Security=True");
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Image = Image.FromFile(@"D:\kunj\eup mini project\Movie Rental System\Movie night Instagram post.png");
            this.Size = new System.Drawing.Size(1110, 696);
            progressBar1.Hide();
            label6.Hide();
            label7.Hide();
            this.FormClosing += new FormClosingEventHandler(this.myform_formclosing);
        }
        //log in
        private void button1_Click(object sender, EventArgs e)
        {
       
            con.Open();
            query = "select * from details where user_id= '" + textBox1.Text + "' and password= '" + textBox2.Text + "'";
            sda = new SqlDataAdapter(query, con);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (textBox1.Text == "" && textBox2.Text == "")
                {
                    MessageBox.Show("please fill al details");
                }

                else
                {
                    MessageBox.Show("logged IN");
                    progressBar1.Show();
                    label6.Show();
                    label7.Show();
                    timer1.Enabled = false;
                    timer1.Start();
                    timer1.Interval = 700;
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = 100;
                    timer1.Tick += new EventHandler(timer1_tick);
                }
            }
           
            else
            {
                MessageBox.Show("invalid user");
            }
        }

        
             void timer1_tick(object sender, EventArgs e)
            {
                if (progressBar1.Value != 100)
                {
                    progressBar1.Value = progressBar1.Value + 20;
                    count = progressBar1.Value;
                    label6.Text = count.ToString() + " %";
                    label6.Visible = true;
                }
                else
                {
                    timer1.Stop();
                    label6.Text = "proceeding";
                    movies_main frm2 = new movies_main(textBox1.Text);
                    frm2.Show();
                    this.Hide();
                }
            }
            //sign up
            private void button2_Click(object sender, EventArgs e)
            {
           
            con.Open();
               query = "SELECT COUNT(*) FROM details WHERE user_id = @user_id";
               cmd = new SqlCommand(query, con);
               cmd.Parameters.AddWithValue("@user_id", textBox1.Text);
             
            
                int userExists = (int)cmd.ExecuteScalar();

            if (userExists > 0)
            {

                MessageBox.Show("You have already signed up, please login");
            }
            else
            {
                if (textBox1.Text == "" && textBox2.Text == "")
                {
                    MessageBox.Show("please fill al details");
                }

                else
                {
                    query = "INSERT INTO details (user_id, password) VALUES (@user_id, @password)";
                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@user_id", textBox1.Text);
                    cmd.Parameters.AddWithValue("@password", textBox2.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Signed UP");


                    textBox1.Clear();
                    textBox2.Clear();
                }
            }

            con.Close();

        }
        private void myform_formclosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("do you want to stop the booking?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
