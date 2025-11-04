using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibClass_Lab8
{
    public class Point
    {
        double x, y, y_cycle, y_rec;

        public Point(double x, double y, double y_cycle, double y_rec)
        {
            this.x = x;
            this.y = y;
            this.y_cycle = y_cycle;
            this.y_rec = y_rec;
        }

        public double X { get { return x; } set { x = value; } }
        public double Y { get { return y; } set { y = value; } }
        public double Y_cycle { get { return y_cycle; } set { y_cycle = value; } }
        public double Y_rec { get { return y_rec; } set { y_rec = value; } }
    }
}
