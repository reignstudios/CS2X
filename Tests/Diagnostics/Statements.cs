using System;

public class Resource : IDisposable
{
    public event Action Closed // expect: CS2X1012
    {
        add { }
        remove { }
    }

    public void Dispose()
    {
    }
}

public class Point(int x, int y) // expect: CS2X1027
{
    public int X = x;
    public int Y = y;
}

public static class Program
{
    private static ref int First(int[] values) // expect: CS2X1017
    {
        return ref values[0]; // expect: CS2X1017
    }

    public static void Main()
    {
        // "using" is supported, as a statement and as a declaration; "lock" is not.
        using (Resource resource = new Resource())
        {
            lock (resource) // expect: CS2X1013
            {
            }
        }
        using Resource scoped = new Resource();

        int[,] grid = new int[2, 2]; // expect: CS2X1016
        int total = checked(1 + 2); // expect: CS2X1015
        checked // expect: CS2X1015
        {
            total++;
        }

        string name = null;
        string upper = name?.ToUpper(); // expect: CS2X1010
        name ??= "x"; // expect: CS2X1010
        string text = name ?? throw new Exception("missing"); // expect: CS2X1020

        try
        {
            Console.WriteLine(upper + text);
        }
        catch (Exception exception) when (exception.Message == null) // expect: CS2X1014
        {
        }

        Console.WriteLine($"{total:X4} {total,5}"); // expect: CS2X1024

        int[] numbers = new int[] { 1, 2, 3 };
        int[] more = [4, 5, 6]; // expect: CS2X1025
        ref int first = ref numbers[0]; // expect: CS2X1017
        first = more[0] + grid[0, 0];

        int? maybe = null; // expect: CS2X1009
        Console.WriteLine(maybe == null);

        unsafe // expect: CS2X1011
        {
            int* pointer = stackalloc int[4]; // expect: CS2X1011
            Console.WriteLine(sizeof(int)); // expect: CS2X1011
        }
    }
}
