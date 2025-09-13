using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OBJEKTNO_LV2
{
    class CircleShape : Shape
    {
        public CircleShape(Point startPoint, Point endPoint, Color color) : base(startPoint, endPoint, color) { }

        public override void Draw(Graphics g)
        {
            int radius = Math.Min(Math.Abs(endPoint.X - startPoint.X), Math.Abs(endPoint.Y - startPoint.Y)) / 2;
            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            using (Pen pen = new Pen(color))
            {
                g.DrawEllipse(pen, x, y, radius * 2, radius * 2);
            }
        }
    }
}
