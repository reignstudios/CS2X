using System;

// The basics of the Micro runtime: every object the program makes has a name, and the program
// frees it. What is left when Main ends is printed last, and it is nothing.

class Node
{
    public int Value;
    public Node Next;

    public Node(int value)
    {
        Value = value;
    }
}

struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Shape
{
    public virtual int Area() { return 0; }

    public override string ToString()
    {
        return String.Copy("Shape");
    }
}

class Square : Shape
{
    public int Side;

    public Square(int side)
    {
        Side = side;
    }

    public override int Area() { return Side * Side; }

    public override string ToString()
    {
        string side = Side.ToString();
        string text = String.Concat("Square ", side);
        GC.Free(side);
        return text;
    }
}

delegate int Operation(int left, int right);

static class Program
{
    static int Add(int left, int right) { return left + right; }
    static int Multiply(int left, int right) { return left * right; }

    static void Label(string name, int value)
    {
        Console.Write(name);
        Console.Write(": ");
        Console.WriteLine(value);
    }

    // A method that returns a new object says so, and its caller frees the object.
    [CS2X.ReturnsNew]
    static Node Chain(int count)
    {
        Node first = null;
        for (int i = count; i >= 1; i--)
        {
            Node node = new Node(i);
            node.Next = first;
            first = node;
        }
        return first;
    }

    static void FreeChain(Node first)
    {
        while (first != null)
        {
            Node next = first.Next;
            GC.Free(first);
            first = next;
        }
    }

    static int Sum(Node first)
    {
        int sum = 0;
        for (Node node = first; node != null; node = node.Next) sum += node.Value;
        return sum;
    }

    static int Checked(int value)
    {
        if (value < 0) throw new ArgumentException("negative");
        return value * 2;
    }

    static void Main()
    {
        Label("live at start", GC.GetLiveObjectCount());

        // Objects
        Node chain = Chain(5);
        Label("chain sum", Sum(chain));
        Label("live with a chain", GC.GetLiveObjectCount());
        FreeChain(chain);
        Label("live without it", GC.GetLiveObjectCount());

        // Values need nothing
        Point point = new Point(3, 4);
        (int, int) pair = (point.X, point.Y);
        int? maybe = pair.Item1;
        Label("point", point.X * 10 + point.Y);
        Label("pair", pair.Item1 + pair.Item2);
        Label("nullable", maybe ?? -1);

        // Arrays
        int[] numbers = new int[4];
        for (int i = 0; i < numbers.Length; i++) numbers[i] = i * i;
        Array.Resize(ref numbers, 6);
        numbers[5] = 100;
        int total = 0;
        foreach (int number in numbers) total += number;
        Label("array total", total);
        GC.Free(numbers);

        Point[] points = new Point[] { new Point(1, 2), new Point(3, 4) };
        Label("points", points[1].X + points[0].Y);
        GC.Free(points);

        // Strings
        string hello = "Hello";
        string world = "World";
        string start = hello + ", ";
        string both = start + world;
        Console.WriteLine(both);
        Label("length", both.Length);
        string upper = both.ToUpper();
        Console.WriteLine(upper);
        string part = both.Substring(7, 5);
        Console.WriteLine(part);
        Console.WriteLine(part == world ? "same text" : "other text");
        string three = String.Concat("a", "b", "c");
        Console.WriteLine(three);
        string number42 = 42.ToString();
        string answer = "answer " + number42;
        Console.WriteLine(answer);
        Label("index", both.IndexOf("World"));
        foreach (char c in part) Console.Write(c);
        Console.WriteLine();
        GC.Free(start);
        GC.Free(both);
        GC.Free(upper);
        GC.Free(part);
        GC.Free(three);
        GC.Free(number42);
        GC.Free(answer);

        // Printing a value makes no string the program has to free
        Console.WriteLine(12345);
        Console.WriteLine(-9876543210L);
        Console.WriteLine(1.5);
        Console.WriteLine(true);
        Console.WriteLine('x');

        // Virtual methods
        Shape shape = new Square(7);
        Label("area", shape.Area());
        Console.WriteLine(shape);
        GC.Free(shape);

        // Delegates
        Operation add = Add;
        Operation multiply = Multiply;
        Label("add", add(3, 4));
        Label("multiply", multiply(3, 4));
        GC.Free(add);
        GC.Free(multiply);

        // A local function that takes what it needs
        static int Twice(int value) { return value * 2; }
        Label("twice", Twice(21));

        // Exceptions: whoever catches one frees it
        try
        {
            Label("checked", Checked(4));
            Label("checked", Checked(-1));
        }
        catch (ArgumentException e)
        {
            Console.Write("caught: ");
            Console.WriteLine(e.Message);
            GC.Free(e);
        }
        finally
        {
            Console.WriteLine("finally");
        }

        Label("live at end", GC.GetLiveObjectCount());
    }
}
