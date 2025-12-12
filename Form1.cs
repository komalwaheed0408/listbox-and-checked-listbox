using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3_lec_13_listbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear(); // remove old items
            foreach (var Drives in Environment.GetLogicalDrives())
            {
                System.IO.DriveInfo DriveInf = new System.IO.DriveInfo(Drives);
                if (DriveInf.IsReady == true)
                {
                    listBox1.Items.Add("Name  " + DriveInf.Name);
                    listBox1.Items.Add("Total Size" + DriveInf.TotalSize);
                    listBox1.Items.Add("Format " + DriveInf.DriveFormat);
                    listBox1.Items.Add("Free Space" + DriveInf.TotalFreeSpace);
                    listBox1.Items.Add("");
                }
            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();

            checkedListBox1.Items.Add("Sunday ", CheckState.Checked);
            checkedListBox1.Items.Add("Monday", CheckState.Unchecked);
            checkedListBox1.Items.Add("Tuesday", CheckState.Indeterminate);
            checkedListBox1.Items.Add("Wednesday", CheckState.Checked);
            checkedListBox1.Items.Add("Thursday", CheckState.Unchecked);
            checkedListBox1.Items.Add("Friday", CheckState.Indeterminate);
            checkedListBox1.Items.Add("Saturday", CheckState.Indeterminate);

        }
        private void button3_Click(object sender, EventArgs e)
        {
            string s = "Selected days:\n";

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    s += checkedListBox1.Items[i].ToString() + "\n";
                }
            }

            MessageBox.Show(s);
        }
        
    

        private void button5_Click(object sender, EventArgs e)
        {
            int i, price = 0;
            string s;
            s = "Checked items:\n";
            for (i = 0; i <= (checkedListBox2.Items.Count - 1); i++)
            {
                if (checkedListBox2.GetItemChecked(i))
                {
                    price = price + 10;
                    s = s + "Item " + (i + 1).ToString() + " = " + checkedListBox2.Items[i].ToString() + "\n";
                    s = s + " Total Price=" + price.ToString();
                }
            }
            MessageBox.Show(s);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            checkedListBox2.Items.Clear();

            checkedListBox2.Items.Add("Apple ", CheckState.Checked);
            checkedListBox2.Items.Add("Mango", CheckState.Unchecked);
            checkedListBox2.Items.Add("Orange", CheckState.Indeterminate);
            checkedListBox2.Items.Add("Juice", CheckState.Checked);
            checkedListBox2.Items.Add("Milk", CheckState.Unchecked);
            checkedListBox2.Items.Add("Icecream", CheckState.Indeterminate);
            checkedListBox2.Items.Add("Tea", CheckState.Indeterminate);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.InitialDirectory = "c:\\";
            openFileDialog1.Filter = "All files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox1.Image = new Bitmap(openFileDialog1.FileName);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image" + ex.Message);
                }
            }

        }
    }
}
