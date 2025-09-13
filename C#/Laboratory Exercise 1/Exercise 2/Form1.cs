using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Z2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a, b, c;
            double d, x1, x2;
            a = Convert.ToInt32(txtA.Text);
            b = Convert.ToInt32(txtB.Text);
            c = Convert.ToInt32(txtC.Text);

            d = b * b - 4 * a * c;

            if(d == 0)
            {
                x1 = -b / (2.0 * a);
                x2 = x1;
                txtX1.Text = x1.ToString();
                txtX2.Text = x2.ToString();
                label8.Text = "";
            }

            else if(d>0)
            {
                x1 = (-b + Math.Sqrt(d)) / (2 * a);
                x2 = (-b - Math.Sqrt(d)) / (2 * a);
                txtX1.Text = x1.ToString();
                txtX2.Text = x2.ToString();
                label8.Text = "";
            }
            else
            {
                label8.Text = "Unesena kvadratna ima kompleksna rješenja!";
                txtX1.Text = "";
                txtX2.Text = "";
            }
 
        }
    }
}
