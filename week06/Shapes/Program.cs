using System;

class Program
{
    static void Main(string[] args)
    {
        Rectangle rectangle = new Rectangle("red", 12, 16);
        Circle circle = new Circle("blue", 6);
        Square square = new Square("orange", 2);

        List<Shape> shapes = new List<Shape>();
        shapes.Add(rectangle);
        shapes.Add(circle);
        shapes.Add(square);


        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.GetColor());
            Console.WriteLine(shape.GetArea());
        }
    }
}