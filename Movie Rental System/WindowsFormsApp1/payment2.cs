using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class payment2 : Form
    {
      SqlConnection con;
        string query;
        SqlDataAdapter sda;
        DataTable dt;
        SqlCommand cmd;
        int count;
        private Slinklable showInstance;
 
        public interface Slinklable
        {
            void showlinklable();
            void hideLinkLable();
        }

        public payment2(Slinklable parentform)
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\kunj\eup mini project\Movie Rental System\WindowsFormsApp1\Database1.mdf"";Integrated Security=True");
            progressBar1.Hide();
            label7.Hide();
            button3.Hide();
            label8.Hide();
            showInstance = parentform;
          
        }

        private void payment2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Please select your plan");
                return;
            }
            if (textBox1.Text == null|| textBox2.Text == null|| textBox3.Text == null || textBox4.Text == null)
            {
                MessageBox.Show("Please fill ALL your details");
            }
            if (textBox3.Text.Length != 3)
            {
                MessageBox.Show("CVV must have only 3 numbers");
                return;
            }
            if (DateTime.TryParseExact(textBox2.Text, "MM/yy", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
            {
                // Set expiration date to the last day of the specified month
                expiryDate = expiryDate.AddMonths(1).AddDays(-1);

                if (expiryDate < DateTime.Now)
                {
                    MessageBox.Show("Your card has expired.");
                    return; // Exit the method, as the card is expired
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid expiration date in MM/YY format.");
                return; // Exit the method, as the date format is invalid
            }
            con.Open();
            query = "select * from payment_details where card_no= '" + textBox1.Text + "' and exp_date= '" + textBox2.Text + "' and cvv= '" + textBox3.Text + "' and user_name= '" + textBox4.Text + "'";

            sda = new SqlDataAdapter(query, con);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                progressBar1.Show();
                label6.Show();
                label7.Show();
                timer1.Enabled = false;
                timer1.Start();
                timer1.Interval = 500;
                progressBar1.Minimum = 0;
                progressBar1.Maximum = 100;
                timer1.Tick += new EventHandler(timer1_tick);

            }
            else
            {
                MessageBox.Show("invalid user");


            }

            con.Close();
           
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
                label7.Hide();
                MessageBox.Show("SUCCESSFUL");
                label5.Text = "PAYMENT DONE  THANK YOU!";
                progressBar1.Hide();
                label7.Hide();
                label6.Hide();
                label8.Hide();
                button3.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox3.Text.Length != 3)
            {
                MessageBox.Show("CVV must only have 3 numbers");
                return;
            }
            if (DateTime.TryParseExact(textBox2.Text, "MM/yy", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
            {
                // Set expiration date to the last day of the specified month
                expiryDate = expiryDate.AddMonths(1).AddDays(-1);

                if (expiryDate < DateTime.Now)
                {
                    MessageBox.Show("Your card has expired.");
                    return; // Exit the method, as the card is expired
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid expiration date in MM/YY format.");
                return; // Exit the method, as the date format is invalid
            }

            con.Open();
            query = "SELECT COUNT(*) FROM payment_details WHERE card_no = @card_no";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@card_no", textBox1.Text);

            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("You have already signed up with this card number.");
                con.Close();
                return;
            }


            else
            {
                query = "INSERT INTO payment_details (card_no, exp_date, cvv, user_name) VALUES (@card_no, @exp_date, @cvv, @user_name)";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@card_no", textBox1.Text);
                cmd.Parameters.AddWithValue("@exp_date", textBox2.Text);
                cmd.Parameters.AddWithValue("@cvv", textBox3.Text);
                cmd.Parameters.AddWithValue("@user_name", textBox4.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Details added successfully.");


                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            
            if (radioButton1.Checked) // Buy option
            {
                showInstance.showlinklable();
            }
            else if (radioButton2.Checked) // Rent option
            {
                showInstance.hideLinkLable();
            }
            
        }
        

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
           
            MessageBox.Show("you can watch this movie for once after you start playback");
            label8.Text = "Price ₹ 199";
            label8.Show();
           
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label8.Show();
            label8.Text = "Price ₹ 499";
        }
    }
    
}
