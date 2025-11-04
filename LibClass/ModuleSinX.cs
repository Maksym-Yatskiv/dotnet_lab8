using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibClass
{
    [DisplayName("|Sin(x)| Calculator")]
    [Description("Обчислює суму ряду |sin(x)|")]
    public partial class ModuleSinX : Component
    {
        double x;
        double min = 0.001;
        public ModuleSinX()
        {
            x = 0;
        }

        public ModuleSinX(double xx)
        {
            x = xx;
        }

        [Category("Parameters")]
        [DefaultValue(0.0)]
        public double X
        {
            get { return x; }
        }


        // Обчислення через ітерацію
        public double SumIterative()
        {
            double min = 0.001;
            double current = 0.0;
            double s = 0.0;
            int k = 1;

            do
            {
                current = Math.Cos(2.0 * k * x) / ((2 * k - 1) * (2 * k + 1));
                s += current;
                k++;
            }
            while (Math.Abs(current) > min);

            return 2.0 / Math.PI - (4.0 / Math.PI) * s;
        }

        private double SumRecursiveHelper(int k, double x, double min)
        {
            double current = Math.Cos(2.0 * k * x) / ((2 * k - 1) * (2 * k + 1));

            if (Math.Abs(current) < min)
                return 0.0;

            return current + SumRecursiveHelper(k + 1, x, min);
        }

        // Обчислення через рекурсію з точністю min
        public double SumRecursive()
        {
            double s = SumRecursiveHelper(1, x, min);
            return 2.0 / Math.PI - (4.0 / Math.PI) * s;
        }

        public static double Exact(double x) => Math.Abs(Math.Sin(x));

    }
}
