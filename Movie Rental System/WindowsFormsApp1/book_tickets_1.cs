using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace WindowsFormsApp1
{
    public partial class book_tickets_1 : Form
    {
        string movie;
        public book_tickets_1(string location , string time,string textfrombt1)
        {

            InitializeComponent();
            
            this.Size = new Size(1210, 900);
            movie = textfrombt1;

        }

        public book_tickets_1()
        {
        }

        private void book_tickets_1_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now;
            radioButton1.Text = today.ToString("dddd, MMM dd ");       // Today's date
            radioButton2.Text = today.AddDays(1).ToString("dddd, MMM dd ");  // Tomorrow's date
            radioButton3.Text = today.AddDays(2).ToString("dddd, MMM dd ");  // Day after tomorrow
            radioButton4.Text = today.AddDays(3).ToString("dddd, MMM dd ");  //three days from today   
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            dateTimePicker1.Hide();
            dateTimePicker1.MinDate = DateTime.Now.Date;

        }

       
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton1.ForeColor = Color.Brown;
            }
            else
            {
                radioButton1.ForeColor = Color.Black;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton2.ForeColor = Color.Brown;
            }
            else
            {
                radioButton2.ForeColor = Color.Black;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                radioButton3.ForeColor = Color.Brown;
            }
            else
            {
                radioButton3.ForeColor = Color.Black;
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                radioButton4.ForeColor = Color.Brown;
            }
            else
            {
                radioButton4.ForeColor = Color.Black;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                radioButton5.ForeColor = Color.Brown;
            }
            else
            {
                radioButton5.ForeColor = Color.Black;
            }
            

            dateTimePicker1.ValueChanged += new EventHandler(dateTimePicker1_valuechanged);
            dateTimePicker1.Show();


        }
        private void dateTimePicker1_valuechanged(object sender, EventArgs e)
        {
            radioButton5.Text = dateTimePicker1.Value.ToString("dddd, MMM dd ");
        }
        private void openform(string location , string time, string date,string textfrombt1)
        {
            book_tickets_2 op2 = new book_tickets_2(location, time,date,textfrombt1,this);
            op2.Show();
            
        }
        private string GetSelectedDate()
        {
           
            if (radioButton1.Checked) return radioButton1.Text;
            if (radioButton2.Checked) return radioButton2.Text;
            if (radioButton3.Checked) return radioButton3.Text;
            if (radioButton4.Checked) return radioButton4.Text;
            if (radioButton5.Checked) return radioButton5.Text;

            return "No Date Selected";  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Oberio Mall, Goregaon(E)";
            string time = button1.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Oberio Mall, Goregaon(E)";
            string time = button2.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Oberio Mall, Goregaon(E)";
            string time = button3.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button4.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button5.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button6.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button7.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button8.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

            private void button9_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button9.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1); 
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button10.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string location = "INOX: Megaplex, Inorbit Mall, Malad";
            string time = button11.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button12.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button13.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button14.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button15.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button16.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            string location = "PVR: Growel, Kandivail(E)";
            string time = button17.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Infinity Andheri(W)";
            string time = button18.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1); ;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Infinity Andheri(W)";
            string time = button19.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            string location = "PVR ICON: Infinity Andheri(W)";
            string time = button20.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            string location = "MOVIE TIME: HUB, goregaon(E)";
            string time = button21.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            string location = "MOVIE TIME: HUB, goregaon(E)";
            string time = button22.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            string location = "MOVIE TIME: HUB, goregaon(E)";
            string time = button23.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        private void button24_Click(object sender, EventArgs e)
        {
            string location = "MOVIE TIME: HUB, goregaon(E)";
            string time = button24.Text;
            string date = GetSelectedDate();
            string textfrombt1 = movie;
            openform(location, time, date, textfrombt1);
        }

        
    }
}
