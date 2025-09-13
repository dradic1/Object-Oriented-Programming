using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OBJEKTNO_LV2
{
    class LineShape : Shape
    {
        public LineShape(Point startPoint, Point endPoint, Color color) : base(startPoint, endPoint, color) { }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(color))
            {
                g.DrawLine(pen, startPoint, endPoint);
            }
        }
    }
}
