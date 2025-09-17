using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1._2__APDP_
{
    public class Circle: Figure
    {
        public double Radius { get; set; }

        public Circle(double r)
        {
            Radius = r;
        }

        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override string Info()
        {
            return $"Circle with radius={Radius}";
        }
    }
}
