using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(Number1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);
            int result = 1;

            if (radioButton2.Checked)
            {
                result = num1 + num2;
            }
            else if (radioButton3.Checked)
            {
                result = num1 - num2;
            }
            else if (radioButton4.Checked)
            {
                for (int i = 0; i < num2; i += 1)
                {
                    result = result * num1;
                }
            }
            else
            {
                MessageBox.Show("Please select an operation.");
                return;
            }

            textBox3.Text = "Result: " + result;
        }
    }
}