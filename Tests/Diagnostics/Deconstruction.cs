using System;

public struct Point
{
    public int X;
    public int Y;

    public void Deconstruct(out int x, out int y)
    {
        x = X;
        y = Y;
    }
}

public static class Program
{
    public static void Main()
    {
        Point point = new Point();
        var (x, y) = point; // expect: CS2X1008
        int a, b;
        (a, b) = point; // expect: CS2X1008
        (int c, int d) = point; // expect: CS2X1008
        Point[] points = new Point[2];
        foreach (var (e, f) in points) // expect: CS2X1008
        {
            Console.WriteLine(e + f);
        }
        foreach ((int g, int h) in points) // expect: CS2X1008
        {
            Console.WriteLine(g + h);
        }

        // Tuples are part of the subset, and so is deconstructing one.
        (int, int) pair = (1, 2);
        var (i, j) = pair;
        (a, b) = (b, a);
        Console.WriteLine(x + y + a + b + c + d + i + j);
    }
}
