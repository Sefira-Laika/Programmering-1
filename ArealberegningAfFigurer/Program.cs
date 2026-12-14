namespace ArealberegningAfFigurer;

class Program
{
    static int Main(string[] args)
    {
        // Console.WriteLine("Main Started");
        // List<Shape> shapes = [new Circle(5), new Circle(3), new Rectangle(1, 5), new Rectangle(5, 3), new Triangle(1, 1), new Triangle(2, 4)];
        // foreach (Shape shape in shapes)
        // {
        //     Console.WriteLine(shape.ShapeType() + " with area " + shape.GetArea());
        // }
        Console.WriteLine("User input being processed now...");
        List<Shape> userShapes = [];
        string lastArgs = "first";
        for (int i = 0; i < args.Length; i++)
        {
            switch (lastArgs)
            {
                case "circle":
                    double radius;
                    try { radius = double.Parse(args[i]); }
                    catch { return -1; }
                    userShapes.Add(new Circle(radius));
                    break;
                case "rectangle":
                    double height, width;
                    try {  height = double.Parse(args[i]); width = double.Parse(args[i + 1]); }
                    catch { return -1; }
                    userShapes.Add(new Rectangle(height, width));
                    break;
                case "triangle":
                    double a, b;
                    try { a = double.Parse(args[i]); b = double.Parse(args[i + 1]); }
                    catch { return -1; }
                    userShapes.Add(new Triangle(a, b));
                    break;
            }
            string lowerArgs = args[i].ToLower();
            lastArgs = lowerArgs;
        }
        foreach (Shape shape in userShapes)
        {
            Console.WriteLine(shape.ShapeType() + " with area " + shape.GetArea());
        }
        return 0; //Error state = Nothing
    }
}
