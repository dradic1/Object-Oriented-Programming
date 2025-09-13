using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Globalization;

namespace LV5_OOP
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;
        string[] colors = { "green", "black", "blue", "yellow", "red", "white" };
        public Form1()
        {
            InitializeComponent();
            pnl_status.BackColor = Color.Red;
    }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_conn_Click(object sender, EventArgs e)
        {
            string message = "Successfully connected!";
            int port = Convert.ToInt32(txt_port.Text);

            try
            {
                    pnl_status.BackColor = Color.Green;
                    byte[] sendData = Encoding.ASCII.GetBytes(message);
                    client = new TcpClient(txt_hostname.Text, port);
                    stream = client.GetStream();
                    stream.Write(sendData, 0, sendData.Length);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                pnl_status.BackColor = Color.Red;
            }
        }

        private void btn_lineran_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            txt_linex1.Text = (random.NextDouble() * (800 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_liney1.Text = (random.NextDouble() * (600 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_linex2.Text = (random.NextDouble() * (800 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_liney2.Text = (random.NextDouble() * (600 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            int r = random.Next(colors.Length);
            txt_linecol.Text = ((string)colors[r]);

        }

        private void btn_linesend_Click(object sender, EventArgs e)
        {
 
            string message = "Line "+ txt_linecol.Text + " " + txt_linex1.Text + " " + txt_liney1.Text + " " + txt_linex2.Text + " " + txt_liney2.Text;
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");
        }
        
        private void btn_close_Click(object sender, EventArgs e)
        {
            if (client != null)
            {
                client.Close();
                pnl_status.BackColor = Color.Red;
            }
        }

        private void btn_trianglesend_Click(object sender, EventArgs e)
        {
            string message = "Triangle " + txt_trianglecol.Text + " " + txt_trianglex1.Text + " " + txt_triangley1.Text + " " + txt_trianglex2.Text + " " 
                + txt_triangley2.Text + " " + txt_trianglex3.Text + " " + txt_triangley3.Text;
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");
        }

        private void btn_triangleran_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            txt_trianglex1.Text = (random.NextDouble() * (800 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_triangley1.Text = (random.NextDouble() * (600 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_trianglex2.Text = (random.NextDouble() * (800 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_triangley2.Text = (random.NextDouble() * (600 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_trianglex3.Text = (random.NextDouble() * (800 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            txt_triangley3.Text = (random.NextDouble() * (600 - 1) + 1).ToString(CultureInfo.InvariantCulture);
            int r = random.Next(colors.Length);
            txt_trianglecol.Text = ((string)colors[r]);
        }

        private void btn_rectsend_Click(object sender, EventArgs e)
        {
            string message = "Rectangle " + txt_rectcol.Text + " " + txt_rectx.Text + " " + txt_recty.Text + " " + txt_recth.Text + " "
                + txt_rectw.Text;
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");
        }

        private void btn_rectran_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            double x = random.NextDouble() * (800 - 1) + 1;
            double y = random.NextDouble() * (600 - 1) + 1;
            double height = random.NextDouble() * (600 - y);
            double width = random.NextDouble() * (800 - x);
            txt_rectx.Text = x.ToString(CultureInfo.InvariantCulture);
            txt_recty.Text = y.ToString(CultureInfo.InvariantCulture);
            txt_recth.Text = height.ToString(CultureInfo.InvariantCulture);
            txt_rectw.Text = width.ToString(CultureInfo.InvariantCulture);
            int r = random.Next(colors.Length);
            txt_rectcol.Text = ((string)colors[r]);
        }

        private void btn_circlesend_Click(object sender, EventArgs e)
        {
            string message = "Circle " + txt_circlecol.Text + " " + txt_circlex.Text + " " + txt_circley.Text + " " + txt_circler.Text;
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");
        }

        private void btn_circleran_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            double centerX = random.NextDouble() * (800 - 1) + 1;
            double centerY = random.NextDouble() * (600 - 1) + 1;
            double maxRadiusX = Math.Min(centerX, 800 - centerX);
            double maxRadiusY = Math.Min(centerY, 600 - centerY);
            double maxRadius = Math.Min(maxRadiusX, maxRadiusY);
            double radius = random.NextDouble() * maxRadius;
            txt_circlex.Text = centerX.ToString(CultureInfo.InvariantCulture);
            txt_circley.Text = centerY.ToString(CultureInfo.InvariantCulture);
            txt_circler.Text = radius.ToString(CultureInfo.InvariantCulture);
            int r = random.Next(colors.Length);
            txt_circlecol.Text = ((string)colors[r]);
        }

        private void btn_ellipsesend_Click(object sender, EventArgs e)
        {
            string message = "Ellipse " + txt_ellipsecol.Text + " " + txt_ellipsex.Text + " " + txt_ellipsey.Text + " " + txt_ellipser1.Text + " " + txt_ellipser2.Text;
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");

        }

        private void btn_ellipseran_Click(object sender, EventArgs e)
        {   
            Random random = new Random();
            double centerX = random.NextDouble() * (800 - 1) + 1;
            double centerY = random.NextDouble() * (600 - 1) + 1;
            double maxRadiusX1 = Math.Min(centerX, 800 - centerX);
            double maxRadiusY1 = Math.Min(centerY, 600 - centerY);
            double radius1 = random.NextDouble() * maxRadiusX1;
            double radius2 = random.NextDouble() * maxRadiusY1;
            txt_ellipsex.Text = centerX.ToString(CultureInfo.InvariantCulture);
            txt_ellipsey.Text = centerY.ToString(CultureInfo.InvariantCulture);
            txt_ellipser1.Text = radius1.ToString(CultureInfo.InvariantCulture);
            txt_ellipser2.Text = radius2.ToString(CultureInfo.InvariantCulture);
            int r = random.Next(colors.Length);
            txt_ellipsecol.Text = ((string)colors[r]);
        }

        private void btn_polyran_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int n = random.Next(3, 10);
            listBox_poly.Items.Clear();
            int centerX = random.Next(100, 700);
            int centerY = random.Next(100, 500);
            Point centroid = new Point(centerX, centerY);
            List<Point> points = new List<Point>();
            List<double> angles = new List<double>();
            for (int i = 0; i < n; i++)
            {
                angles.Add(random.NextDouble() * 2 * Math.PI);
            }

            angles.Sort();
            for (int i = 0; i < n; i++)
            {
                double angle = angles[i];
                int offsetX = (int)(centroid.X + 100 * Math.Cos(angle));
                int offsetY = (int)(centroid.Y + 100 * Math.Sin(angle));
                points.Add(new Point(offsetX, offsetY));
                listBox_poly.Items.Add($"{offsetX} {offsetY}");
            }
            int r = random.Next(colors.Length);
            txt_polycol.Text = colors[r];

        }

        private void btn_polyadd_Click(object sender, EventArgs e)
        {
            listBox_poly.Items.Add($"{txt_polyx.Text} {txt_poly_y.Text} ");
        }

        private void btn_polysend_Click(object sender, EventArgs e)
        {
            StringBuilder messageBuilder = new StringBuilder();
            messageBuilder.Append($"Polygon {txt_polycol.Text}");

            foreach (var item in listBox_poly.Items)
            {
                messageBuilder.Append($" {item}");
            }

            string message = messageBuilder.ToString();
            byte[] sendData = Encoding.ASCII.GetBytes(message);
            if (client.Connected)
                stream.Write(sendData, 0, sendData.Length);
            else
                MessageBox.Show("Client is not connected.");
        }
    }
}
