using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBJEKTNO_LV2
{
    public partial class Form1 : Form
    {   

        private List<Shape> shapes = new List<Shape>();
        private List<Point> polygonPoints = new List<Point>();

        Point mStartPoint, mCurrPoint, mCurrClick;  
        bool bMouseDown;

        Pen mDrawPen;
        Graphics mGraphicsHelper;

        private const int PEN_WIDTH = 1;


        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
            this.MouseClick += Form1_MouseClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bMouseDown = false;
            this.mCurrPoint = Point.Empty;
            mGraphicsHelper = this.CreateGraphics();
            mDrawPen = new Pen(Color.Red, PEN_WIDTH);  
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            this.mStartPoint = e.Location;
            this.bMouseDown = true;
            this.mCurrPoint = Point.Empty;
            
            this.Invalidate();

        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if(this.bMouseDown)
            {
                this.mCurrPoint = e.Location;
                this.Invalidate();
            }
            if (this.bMouseDown && rdbtnCircle.Checked)
            {
                this.mCurrPoint = e.Location;
                this.Invalidate();
            }            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var shape in shapes)
            {
                shape.Draw(e.Graphics);
            }
            if (rdbtnLine.Checked)
            {
                polygonPoints.Clear();
                mGraphicsHelper.DrawLine(mDrawPen, this.mStartPoint, this.mCurrPoint);
            }
            else if (rdbtnRectangle.Checked)
            {
                polygonPoints.Clear();
                int x = Math.Min(mStartPoint.X, mCurrPoint.X);
                int y = Math.Min(mStartPoint.Y, mCurrPoint.Y);
                int width = Math.Abs(mCurrPoint.X - mStartPoint.X);
                int height = Math.Abs(mCurrPoint.Y - mStartPoint.Y);
                e.Graphics.DrawRectangle(mDrawPen, x, y, width, height); ;
            }
            else if (rdbtnEllipse.Checked)
            {
                polygonPoints.Clear();
                mGraphicsHelper.DrawEllipse(mDrawPen, this.mStartPoint.X, this.mStartPoint.Y, this.mCurrPoint.X - this.mStartPoint.X, this.mCurrPoint.Y - this.mStartPoint.Y);
            }
            else if (rdbtnCircle.Checked)
            {
                polygonPoints.Clear();
                int diameter = Math.Min(Math.Abs(mCurrPoint.X - mStartPoint.X), Math.Abs(mCurrPoint.Y - mStartPoint.Y));

                int x = Math.Min(mStartPoint.X, mCurrPoint.X);
                int y = Math.Min(mStartPoint.Y, mCurrPoint.Y);

                mGraphicsHelper.DrawEllipse(mDrawPen, x, y, diameter, diameter);
            }
            if (rdbtnPolygon.Checked)
            {
                if (polygonPoints.Count > 1)
                {
                    e.Graphics.DrawLines(mDrawPen, polygonPoints.ToArray());
                }
                if (polygonPoints.Count > 2)
                {
                    e.Graphics.DrawLine(mDrawPen, polygonPoints.First(), polygonPoints.Last());
                }
            }

        }

        private void rdbtnBlack_CheckedChanged(object sender, EventArgs e)
        {
            polygonPoints.Clear();
            mDrawPen.Color = Color.Black;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            polygonPoints.Clear();
            mDrawPen.Color = Color.Red;
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            polygonPoints.Clear();
            mDrawPen.Color = Color.Blue;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
          
            if (rdbtnLine.Checked)
            {
                shapes.Add(new LineShape(mStartPoint, e.Location, mDrawPen.Color));
            }
            else if (rdbtnRectangle.Checked)
            {
                shapes.Add(new RectangleShape(mStartPoint, e.Location, mDrawPen.Color));
            }
            else if (rdbtnEllipse.Checked)
            {
                shapes.Add(new EllipseShape(mStartPoint, e.Location, mDrawPen.Color));
            }
            else if (rdbtnCircle.Checked)
            {
                shapes.Add(new CircleShape(mStartPoint, e.Location, mDrawPen.Color));
            }
            if (e.Button == MouseButtons.Left)
            {
                this.mCurrClick = e.Location;
                polygonPoints.Add(e.Location);
                this.Invalidate();
            }
            else if (e.Button == MouseButtons.Right && polygonPoints.Count > 2)
            {
                shapes.Add(new PolygonShape(polygonPoints.ToArray(), mDrawPen.Color));
                polygonPoints.Clear();
                this.Invalidate();
            }
        

    }
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            this.bMouseDown = false;
            this.Invalidate();
        }
    }
}
