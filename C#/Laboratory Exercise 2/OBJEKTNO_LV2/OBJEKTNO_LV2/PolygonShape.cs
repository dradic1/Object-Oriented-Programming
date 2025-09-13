using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OBJEKTNO_LV2
{
    class PolygonShape : Shape
    {
        private Point[] points;

        public PolygonShape(Point[] points, Color color) : base(points[0], points[points.Length - 1], color)
        {
            this.points = points;
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(color))
            {
                g.DrawPolygon(pen, points);
            }
        }
    }
}
