using System.Runtime.CompilerServices;

namespace ArealberegningAfFigurer;

abstract class Shape
{
    public Shape()//Constructor
    {
        Console.WriteLine("Shape initialised:");
    }
    public abstract double GetArea();
    public abstract string ShapeType();
}

class Circle : Shape
{
    private double circleRadius;
    public Circle(double radius)//Constructor
    {
        Console.WriteLine($"Circle with radius {radius}");
        circleRadius = radius;
    }
    public override double GetArea()
    {
        return Math.PI * Math.Pow(circleRadius, 2);
    }
    public override string ShapeType()
    {
        return "Circle";
    }
}

class Rectangle : Shape
{
    private double rectangleHeight;
    private double rectangleWidth;
    public Rectangle(double height, double width)//Constructor
    {
        Console.WriteLine($"Rectangle with height {height} and width {width}");
        rectangleWidth = width;
        rectangleHeight = height;
    }
    public override double GetArea()
    {
        return rectangleWidth * rectangleHeight;
    }
    public override string ShapeType()
    {
        return "Rectangle";
    }
}

class Triangle : Shape
{
    //sides of triangle
    private double a;
    private double b;
    private double c;
    //private double semiperimiter;
    public Triangle(double A, double B)//Constructor for triangles that work with Pythagorean theorem
    {
        a = A;
        b = B;
        c = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2)); //Pythagorean theorem
        Console.WriteLine($"Triangle with A {A}, B {B}, and C {c}");
        //semiperimiter = (A + B + C) / 2.0;
    }
    public override double GetArea()
    {
        //Heron's formula was a bad idea: 2 4 6 triangle gave 0 area (that triangle was impossible, oops)
        //return Math.Sqrt(semiperimiter * (semiperimiter - triangleA) * (semiperimiter - triangleB) * (semiperimiter - triangleC));
        return Math.Sqrt((a + (b + c)) * (c - (a - b)) * (c + (a - b)) * (a + (b - c))) / 4.0;
    }
    public override string ShapeType()
    {
        return "Triangle";
    }
}
