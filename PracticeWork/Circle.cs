    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace PracticeWork
    {
        public class Circle: Shape, IRoleable
        {
            public double Radius {  get; set; }
        public Circle(double radius, ShapeColor color): base(color)
            {
                Radius = radius;
            }
            public override double getArea()
            {
                return Math.PI * Radius * Radius;
            }
            public override double getPerimteter()
            {
                return 2* Math.PI * Radius;
            }
        public void Roll()
        {
            Console.WriteLine("Circle is rolleable");
        }
            public override string ToString()
            {
                return "Circle Id: " + Id
                    + " radius " + Radius
                   + "  Area: " + getArea() + "  Perimeter: " + getPerimteter() + " The color is: " + Color;
            }

        }
    }
