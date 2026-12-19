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
        // "using" is supported, as a statement and as a declaration, and so is "lock".
        using (Resource resource = new Resource())
        {
            lock (resource)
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
        // "?.", "?[]" and "??=" are supported, and so is the value of a "?." that ends in a member
        // of a value type, which is a nullable value type.
        string upper = name?.ToUpper();
        name ??= "x";
        int size = name?.Length ?? 0;
        var length = name?.Length;
        bool empty = name?.Length == 0;
        Console.WriteLine(size + " " + (length == null) + " " + empty);
        string text = name ?? throw new Exception("missing");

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
        // A ref local is supported; giving it other storage later is not.
        ref int first = ref numbers[0];
        first = more[0] + grid[0, 0];
        first = ref numbers[1]; // expect: CS2X1017

        // A nullable value type is supported; a nullable reference type is not.
        int? maybe = null;
        string? unknown = null; // expect: CS2X1009
        Console.WriteLine((maybe == null) + unknown);

        unsafe // expect: CS2X1011
        {
            int* pointer = stackalloc int[4]; // expect: CS2X1011
        }
    }
}
