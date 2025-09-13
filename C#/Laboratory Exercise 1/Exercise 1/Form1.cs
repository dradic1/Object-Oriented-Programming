using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OP_LV1
{
    public partial class Form1 : Form
    {
        bool a = false;
        bool b = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private int count = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            count++;
            label1.Text = "Tipka pritisnuta " + count.ToString()+ " puta";
            a = true;
            if(a && b)
                label3.Text = "Pritisnuta tipka 1";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private int count1 = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            count1++;
            label2.Text = "Tipka pritisnuta " + count1.ToString() + " puta";
            label3.Text = "Pritisnuta tipka 2";
            b = true;
            if (a && b)
                label3.Text = "Pritisnuta tipka 2";
        }
    }
}
