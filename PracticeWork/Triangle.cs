using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWork
{
    public class Triangle: Shape
    {
        public double Rib1 { get; set; }
        public double Rib2 { get; set; }
        public double Rib3 { get; set; }
       
        public Triangle(double rib1, double rib2,double rib3, ShapeColor color): base(color)
        {
          Rib1 = rib1;
            Rib2 = rib2;
            Rib3 = rib3;
        }
        public override double getArea()
        {
            double s = (Rib1 + Rib2 + Rib3) / 2;

            return Math.Sqrt(
                s * (s - Rib1) *
                (s - Rib2) *
                (s - Rib3)
            );
        }
        public override double getPerimteter()
        {
            return Rib1 + Rib2 + Rib3;
        }
        public override string ToString()
        {
            return "Triangle Id: " + Id
                + " Sides: " + Rib1 + ", " + Rib2 + ", " + Rib3
                + " Area: " + getArea()
                + " Perimeter: " + getPerimteter() + " The color is: " + Color
            ;
        }
    }


    }

