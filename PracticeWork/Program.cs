using System;
using System.Collections.Generic;
using System.Data.SqlTypes;

namespace PracticeWork
{
    internal class Program
    {
        static void Main(string[] args) { 
        ///////////
            Dictionary<string, Shape> shapes = new Dictionary<string, Shape>();
            Rectangle r = new Rectangle(5, 2, Shape.ShapeColor.Red);
            Triangle t = new Triangle(3, 5, 7, Shape.ShapeColor.Black);
            Circle c = new Circle(5, Shape.ShapeColor.Green);
          
          
            shapes.Add(r.Id,r);
            shapes.Add(t.Id, t);
            shapes.Add(c.Id, c);
            foreach (Shape shape in shapes.Values)
            {
                Console.WriteLine(shape);
                if (shape is IRoleable rollable)
                {
                    rollable.Roll();
                }
               
            }
        }
    }
}
