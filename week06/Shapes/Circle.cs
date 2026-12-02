using System.Dynamic;
using System.Net.NetworkInformation;

public class Circle: Shape
{
    private double _pi = Math.PI;
    private double _radius;

    public Circle(string color, double radius) : base(color)
    {
        _radius = radius;
    }

    public void SetRadius(double radius)
    {
        _radius = radius;
    }

    public override double GetArea()
    {
        return 0.5 * _pi * _radius * _radius;
    }
}