using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1._2__APDP_
{
    public class Rectangle: Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double w, double h)
        {
            Width = w;
            Height = h;
        }

        public override double Area()
        {
            return Width * Height;
        }

        public override string Info()
        {
            return $"Rectangle with width={Width}, height={Height}";
        }
    }
}
