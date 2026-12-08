using System;

public static class Program
{
    public static void Main()
    {
        object value = 5;
        if (value is int number) Console.WriteLine(number); // expect: CS2X1004
        if (value is null) Console.WriteLine("null"); // expect: CS2X1004
        if (value is not string) Console.WriteLine("not a string"); // expect: CS2X1004
        string text = value switch // expect: CS2X1004
        {
            int => "int",
            _ => "other"
        };
        Console.WriteLine(text);

        switch (value)
        {
            case int n when n > 3: // expect: CS2X1004
                break;
            case string s: // expect: CS2X1004
                break;
        }

        // The classic type test is part of the subset.
        if (value is int) Console.WriteLine("int");
    }
}
