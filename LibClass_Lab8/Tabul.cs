using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibClass_Lab8
{
    public class Tabul
    {
        public List<Point> points = new List<Point>();

        public void add(Point p) { points.Add(p); }

        public void GetList(double xn, double xk, double h)
        {
            try
            {
                double x = xn;
                double y = 0, y_cycle = 0, y_rec = 1;
                while (x < xk)
                {
                    var moduleSinX = new ModuleSinX(x);
                    y = Math.Abs(Math.Sin(x));


                    y_cycle = moduleSinX.SumIterative();
                    y_rec = moduleSinX.SumRecursive();
                    Point p = new Point(x, y, y_cycle, y_rec);
                    add(p);

                    x += h;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetList: " + ex.Message);
            }

        }
    }
}
