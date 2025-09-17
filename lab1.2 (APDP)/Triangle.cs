using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1._2__APDP_
{
    public class Triangle: Figure
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public Triangle(double b, double h)
        {
            Base = b;
            Height = h;
        }

        public override double Area()
        {
            return 0.5 * Base * Height;
        }

        public override string Info()
        {
            return $"Triangle with base={Base}, height={Height}";
        }
    }
}
