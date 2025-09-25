using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class book_tickets_2 : Form
    {
        private int cost = 0;
        private int totalcost = 0;

        
        
        private book_tickets_1 Book_Tickets_1Instance;


        public book_tickets_2(string lablefromform2, string time, string date, string movie , book_tickets_1 parentform1)
        {
            InitializeComponent();
            this.Size = new Size(1450, 790);
            label6.Text = lablefromform2;
            label8.Text = time;
            label21.Text = date;
            label16.Text = movie;
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            label28.MouseEnter += new EventHandler(label28_MouseEnter);
            label28.MouseLeave += new EventHandler(label28_Mouseleave);
            label31.MouseEnter += new EventHandler(label31_MouseEnter);
            label31.MouseLeave += new EventHandler(label31_Mouseleave);
            treeView1.Hide();
            label31.Hide();
            Book_Tickets_1Instance = parentform1;   


            foreach (Control control in this.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.CheckedChanged += checkBox_checkedchange;
                }
            }
            // Subscribe to CheckedChanged event for all checkboxes
            foreach (Control control in this.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.CheckedChanged += checkbox_changed;
                }
            }

        }

        private void updatelable()
        {
            List<string> selectedValues = new List<string>();

            // Loop through all controls on the form
            foreach (Control control in this.Controls)
            {
                // Check if the control is a CheckBox and is checked
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    // Check if the Tag property is set
                    if (checkBox.Tag != null)
                    {
                        selectedValues.Add(checkBox.Tag.ToString());
                    }
                }
            }
            selectedValues.Sort();
            label10.Text = string.Join(",", selectedValues);
            // Optionally log or show a message for debugging
        }



        // Common event handler for all checkboxes
        private void checkBox_checkedchange(object sender, EventArgs e)
        {
            updatelable();  // Call the method to update the label text
        }

        private void book_tickets_2_Load(object sender, EventArgs e)
        {

            // Assign tags to checkboxes
            //F
            checkBox78.Tag = "F1"; checkBox77.Tag = "F2"; checkBox76.Tag = "F3"; checkBox75.Tag = "F4";
            checkBox54.Tag = "F5"; checkBox53.Tag = "F6"; checkBox52.Tag = "F7"; checkBox1.Tag = "F8"; checkBox2.Tag = "F9";
            checkBox3.Tag = "F10"; checkBox4.Tag = "F11"; checkBox8.Tag = "F12"; checkBox7.Tag = "F13"; checkBox6.Tag = "F14";
            checkBox5.Tag = "F15"; checkBox16.Tag = "F16"; checkBox15.Tag = "F17"; checkBox14.Tag = "F18"; checkBox13.Tag = "F19"; checkBox12.Tag = "F20";
            checkBox11.Tag = "F21"; checkBox10.Tag = "F22"; checkBox9.Tag = "F23"; checkBox51.Tag = "F24"; checkBox50.Tag = "F25";
            checkBox49.Tag = "F26"; checkBox66.Tag = "F27"; checkBox65.Tag = "F28"; checkBox64.Tag = "F29"; checkBox63.Tag = "F30";



            //E
            checkBox74.Tag = "E1"; checkBox32.Tag = "E5"; checkBox31.Tag = "E6"; checkBox30.Tag = "E7";
            checkBox73.Tag = "E2"; checkBox29.Tag = "E8"; checkBox28.Tag = "E9"; checkBox27.Tag = "E10";
            checkBox72.Tag = "E3"; checkBox26.Tag = "E11"; checkBox25.Tag = "E12"; checkBox24.Tag = "E13";
            checkBox71.Tag = "E4"; checkBox23.Tag = "E14"; checkBox22.Tag = "E15"; checkBox21.Tag = "E16";
            checkBox20.Tag = "E17"; checkBox19.Tag = "E18"; checkBox18.Tag = "E19"; checkBox17.Tag = "E20";
            checkBox62.Tag = "E21"; checkBox61.Tag = "E22"; checkBox60.Tag = "E23"; checkBox59.Tag = "E24";
            checkBox50.Tag = "E25"; checkBox49.Tag = "E26"; checkBox66.Tag = "E27"; checkBox65.Tag = "E28";
            checkBox64.Tag = "E29"; checkBox63.Tag = "E30";

            //D
            checkBox174.Tag = "D1"; checkBox110.Tag = "D5"; checkBox106.Tag = "D9"; checkBox102.Tag = "D13";
            checkBox173.Tag = "D2"; checkBox109.Tag = "D6"; checkBox105.Tag = "D10"; checkBox101.Tag = "D14";
            checkBox172.Tag = "D3"; checkBox108.Tag = "D7"; checkBox104.Tag = "D11"; checkBox100.Tag = "D15";
            checkBox171.Tag = "D4"; checkBox107.Tag = "D8"; checkBox103.Tag = "D12"; checkBox99.Tag = "D16";
            checkBox98.Tag = "D17"; checkBox97.Tag = "D18"; checkBox96.Tag = "D19"; checkBox95.Tag = "D20";
            checkBox190.Tag = "D21"; checkBox189.Tag = "D22"; checkBox188.Tag = "D23"; checkBox187.Tag = "D24";

            //C
            checkBox170.Tag = "C1"; checkBox94.Tag = "C5"; checkBox90.Tag = "C9"; checkBox86.Tag = "C13";
            checkBox169.Tag = "C2"; checkBox93.Tag = "C6"; checkBox89.Tag = "C10"; checkBox85.Tag = "C14";
            checkBox168.Tag = "C3"; checkBox92.Tag = "C7"; checkBox88.Tag = "C11"; checkBox84.Tag = "C15";
            checkBox167.Tag = "C4"; checkBox91.Tag = "C8"; checkBox87.Tag = "C12"; checkBox83.Tag = "C16";
            checkBox98.Tag = "C17"; checkBox82.Tag = "C18"; checkBox81.Tag = "C19"; checkBox80.Tag = "C20"; checkBox79.Tag = "C21";
            checkBox186.Tag = "C22"; checkBox185.Tag = "C23"; checkBox184.Tag = "C24"; checkBox183.Tag = "C25";

            //B
            checkBox226.Tag = "B1"; checkBox220.Tag = "B5"; checkBox216.Tag = "B9"; checkBox212.Tag = "B13";
            checkBox225.Tag = "B2"; checkBox219.Tag = "B6"; checkBox215.Tag = "B10"; checkBox211.Tag = "B14";
            checkBox222.Tag = "B3"; checkBox218.Tag = "B7"; checkBox214.Tag = "B11"; checkBox210.Tag = "B15";
            checkBox221.Tag = "B4"; checkBox217.Tag = "B8"; checkBox213.Tag = "B12"; checkBox209.Tag = "B16";
            checkBox208.Tag = "B17"; checkBox207.Tag = "B18"; checkBox230.Tag = "B19"; checkBox229.Tag = "B20";

            //A
            checkBox224.Tag = "A1"; checkBox204.Tag = "A5"; checkBox200.Tag = "A9"; checkBox196.Tag = "A13";
            checkBox223.Tag = "A2"; checkBox203.Tag = "A6"; checkBox199.Tag = "A10"; checkBox195.Tag = "A14";
            checkBox206.Tag = "A3"; checkBox202.Tag = "A7"; checkBox198.Tag = "A11"; checkBox194.Tag = "A15";
            checkBox205.Tag = "A4"; checkBox201.Tag = "A8"; checkBox197.Tag = "A12"; checkBox193.Tag = "A16";
            checkBox192.Tag = "A17"; checkBox191.Tag = "A18"; checkBox228.Tag ="A19"; checkBox227.Tag = "A20";
           

           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }
        }
        private void checkbox_changed(object sender, EventArgs e)
        {
            int pricePerSeatf_e = 830;
            int pricePerSeatD_C = 500;
            int pricePerSeatB_A = 230;
            double totalPrice = 0;
            double grandtotal = 0;


            foreach (Control control in this.Controls)
            {
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    if (checkBox.Tag.ToString().StartsWith("C") || checkBox.Tag.ToString().StartsWith("D"))
                    {
                        totalPrice += pricePerSeatD_C;
                    }
                    else if (checkBox.Tag.ToString().StartsWith("A") || checkBox.Tag.ToString().StartsWith("B"))
                    {
                        totalPrice += pricePerSeatB_A;
                    }
                    else
                    {
                        totalPrice += pricePerSeatf_e;
                    }
                }
            }

            grandtotal = (totalPrice + cost) * 1.18;
          
            label17.Text = "₹ " + totalPrice.ToString();
            label26.Text = "₹ " + grandtotal.ToString();
            label30.Text ="₹ "+ cost.ToString();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            listBox1.Items.Clear();
            if (comboBox1.SelectedIndex == 0)
            {
                comboBox2.Items.Add("Coke");
                comboBox2.Items.Add("Pepsi");
                comboBox2.Items.Add("Sprite");
            }

            else if (comboBox1.SelectedIndex == 1)
            {

                comboBox2.Items.Add("Nachos");
                comboBox2.Items.Add("Burger");
                comboBox2.Items.Add("Sandwwich");
                comboBox2.Items.Add("Pizza");
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                comboBox2.Items.Add("Cheese");
                comboBox2.Items.Add("salted");
                comboBox2.Items.Add("Caramel");
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                comboBox2.Items.Add("Popcorn combo");
                comboBox2.Items.Add("Nachos combo");
                comboBox2.Items.Add("Pizza combo");
            }


        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox2.SelectedItem != null)
            {
                string items = comboBox2.SelectedItem.ToString();


                switch (items)
                {
                    //Beverages
                    case "Coke":
                        listBox1.Items.Add("Coke small (250ml)  .................................................................................₹300");
                        listBox1.Items.Add("Coke medium (540ml)  ................................................................................₹450");
                        listBox1.Items.Add("Coke large (810ml)  .................................................................................₹520");
                        break;

                    case "Pepsi":
                        listBox1.Items.Add("Pepsi small (250ml)  ................................................................................₹300");
                        listBox1.Items.Add("Pepsi medium (540ml)  ...............................................................................₹450");
                        listBox1.Items.Add("Pepsi large (810ml)  ................................................................................₹520");
                        break;
                    case "Sprite":
                        listBox1.Items.Add("Sprite small (250ml)  ...............................................................................₹300");
                        listBox1.Items.Add("Sprite medium (540ml)  ..............................................................................₹450");
                        listBox1.Items.Add("Sprite large (810ml)  ...............................................................................₹520");
                        break;
                    //Snacks
                    case "Nachos":
                        listBox1.Items.Add("Nachos with cheese & Salsa(90g)  .................................................................₹420");
                        listBox1.Items.Add("Nachos with cheese & Beans(90g)  .................................................................₹420");
                        listBox1.Items.Add("Nachos aonly cheese (90g)  .......................................................................₹350");
                        break;
                    case "Burger":
                        listBox1.Items.Add("Crispy paneer Burger(170g)  .........................................................................₹300");
                        listBox1.Items.Add("Spicy grilled Burger(170g)  .........................................................................₹450");
                        listBox1.Items.Add("Aloo Tikki Burger(170g)  ............................................................................₹520");
                        break;
                    case "Sandwwich":
                        listBox1.Items.Add("Grilled Sandwich (190g)  ............................................................................₹300");
                        listBox1.Items.Add("Paneer Sandwich (190g)  .............................................................................₹450");
                        listBox1.Items.Add("Veggie Sandwich (190g)  .............................................................................₹520");
                        break;
                    case "Pizza":
                        listBox1.Items.Add("Paneer Tikka Pizza (19cm)  ..........................................................................₹420");
                        listBox1.Items.Add("Vegetable Pizza (19cm)  .............................................................................₹420");
                        listBox1.Items.Add("Veggie Sandwich (19cm)  .............................................................................₹420");
                        break;
                    //Popcorns
                    case "Cheese":
                        listBox1.Items.Add("Cheese small (90g)  ..................................................................................₹420");
                        listBox1.Items.Add("Cheese medium (180g)  ................................................................................₹570");
                        listBox1.Items.Add("Cheese large (240g)  .................................................................................₹730");
                        break;
                    case "salted":
                        listBox1.Items.Add("salted small (90g)  .................................................................................₹420");
                        listBox1.Items.Add("salted medium (180g)  ...............................................................................₹570");
                        listBox1.Items.Add("salted large (240g)  ................................................................................₹730");
                        break;
                    case "Caramel":
                        listBox1.Items.Add("Caramel small (90g)  ................................................................................₹420");
                        listBox1.Items.Add("Caramel medium (180g)  ..............................................................................₹570");
                        listBox1.Items.Add("Caramel large (240g)  ...............................................................................₹730");
                        break;
                    
                    //combos
                    case "Popcorn combo":
                        listBox1.Items.Add("popcorn + Coke small (250ml)  ................................................................... .₹400");
                        listBox1.Items.Add("popcorn + Coke medium (540ml)  ....................................................................₹550");
                        listBox1.Items.Add("popcorn + Coke large (810ml)  .....................................................................₹620");
                        break;

                    case "Nachos combo":
                        listBox1.Items.Add("Nachos + Pepsi small (250ml)  .......................................................................₹400");
                        listBox1.Items.Add("Nachos + Pepsi medium (540ml)  ......................................................................₹550");
                        listBox1.Items.Add("Nachos + Pepsi large (810ml)  .......................................................................₹620");
                        break;
                    case "Pizza combo":
                        listBox1.Items.Add("Pizza + Sprite small (250ml)  .......................................................................₹400");
                        listBox1.Items.Add("Pizza + Sprite medium (540ml)  ......................................................................₹550");
                        listBox1.Items.Add("Pizza + Sprite large (810ml)  .......................................................................₹620");
                        break;
                   
                    default:
                        MessageBox.Show("nothing selected");
                        break;


                }
                
            }
            
            
            checkbox_changed(this, EventArgs.Empty); 


        }
        private List<object> previouslySelectedItems = new List<object>();
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        { totalcost = 0;


            // Loop through all selected items
            foreach (var selectedItem in listBox1.SelectedItems)
            {
                string item = selectedItem.ToString();
                string[] parts = item.Split('₹'); // Split the item description and price
                if (parts.Length > 1)
                {
                    string priceString = parts[1].Trim(); // Get the price part and trim any whitespace
                    if (int.TryParse(priceString, out int price)) // Try to parse the price
                    {
                        if (listBox1.SelectedItems.Count > 1) {
                            totalcost += price; // Add to total cost
                         }
                        else
                        {
                            totalcost = price;
                        }
                        cost += totalcost;
                        checkbox_changed(this, EventArgs.Empty); 

                    }
                    else
                    {
                        MessageBox.Show("Could not extract price for item: " + item);
                    }
                }

            }
            

         
        }

    

        public void label28_MouseEnter(object sender, EventArgs e)
        {
            label28.ForeColor = Color.Brown;
        }
        public void label28_Mouseleave(object sender, EventArgs e)
        {
            label28.ForeColor = Color.Black;
        }
        public void label31_MouseEnter(object sender, EventArgs e)
        {
            label31.ForeColor = Color.Brown;
        }
        public void label31_Mouseleave(object sender, EventArgs e)
        {
            label31.ForeColor = Color.Black;
        }
        //treeview:-
        private void label28_Click(object sender, EventArgs e)
        { 
            if(label28.Text == "See prize Distribution")
            {
                treeView1.Show();
                label31.Show();
                label28.Text = "show less";
            }
            else
            {    
                treeView1.Hide();
                label31.Hide();
                label28.Text = "See prize Distribution";

            }
            
            
            UpdateTreeView();

        }
       private void UpdateTreeView()
        {
            treeView1.Nodes.Clear(); 

            
            treeView1.Nodes.Add("Seat Price");
            treeView1.Nodes.Add("Food cost");
            treeView1.Nodes.Add("GST");
            treeView1.Nodes.Add("GrandTotal");


            string seatcost = "Total Cost: " + label17.Text; 
            string foodcost = "Total cost: " + label30.Text;
            string gst = "18%";
            string granttotal = label26.Text;
            
            treeView1.Nodes[0].Nodes.Add(seatcost); 
            treeView1.Nodes[1].Nodes.Add(foodcost); 
            treeView1.Nodes[2].Nodes.Add(gst);
            treeView1.Nodes[3].Nodes.Add(granttotal);


            treeView1.ExpandAll();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cost = 0;
            // Clear selections in the ListBox
            listBox1.ClearSelected();
            MessageBox.Show("removed items");
            checkbox_changed(this, EventArgs.Empty);
        }

       

        private void label31_Click(object sender, EventArgs e)
        {
            treeView1.Show();
            if (treeView1.Nodes.Count == 0)
            {
                treeView1.Nodes.Add("Seat Price");
                treeView1.Nodes.Add("Food cost");
                treeView1.Nodes.Add("GST");

            }
            treeView1.Nodes[0].Nodes.Clear();

            UpdateTreeView();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    
                    payment pt = new payment(this.Book_Tickets_1Instance, this);
                    pt.Show();
                    button3.Hide();
                    return; 
                }
            }

            
            MessageBox.Show("No seats selected. Please select your seats.");
        }
    }
}
