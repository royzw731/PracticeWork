

namespace PracticeWork
{
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(double width, double height, ShapeColor color): base (color)
        {

            Width = width; Height = height;
        }
        public override double getArea()
        {
            return Width * Height;
        }
        public override double getPerimteter()
        {
            return 2 * Height + 2 * Width;
        }
        public override string ToString()
        {
            return "Rectangle Id: " + Id
                + "  Width: " + Width
                + "  Height: " + Height
               + "  Area: " + getArea() + "  Perimeter: " + getPerimteter() + " color is: " + Color;
        }


    }
}
