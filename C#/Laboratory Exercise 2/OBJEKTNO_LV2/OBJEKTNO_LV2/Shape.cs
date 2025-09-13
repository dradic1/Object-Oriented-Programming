using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OBJEKTNO_LV2
{
    abstract class Shape
    {
        protected Point startPoint;
        protected Point endPoint;
        protected Color color;

        public Shape(Point startPoint, Point endPoint, Color color)
        {
            this.startPoint = startPoint;
            this.endPoint = endPoint;
            this.color = color;
        }

        public abstract void Draw(Graphics g);
    }
}
