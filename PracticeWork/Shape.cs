using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWork
{
    public abstract class Shape
    {
        public ShapeColor Color { get; set; }
        private static int counter = 0; 
        public string Id;
     
        public Shape()
        {
            counter++;
            Id = counter.ToString("D9");
        }
        public Shape(ShapeColor color)
        {
            Color = color;
            counter++;
            Id = counter.ToString("D9");
        }
        public virtual double getPerimteter()
        {
            return 0;
        }
        public virtual double getArea()
        {
            return 0;
        }
        public override string ToString()
        {
            return "The shape ID is:" + Id;
        }
        public enum ShapeColor{
            Red,
            Blue,
            Green,
            Yellow,
            Black,
            White
        }



    }
}
