using System;

public static class Program
{
    public static void Main()
    {
        object value = "five";
        if (value is string words) Console.WriteLine(words); // expect: CS2X1004
        if (value is null) Console.WriteLine("null"); // expect: CS2X1004
        if (value is not Exception) Console.WriteLine("not an exception"); // expect: CS2X1004
        string text = value switch // expect: CS2X1004
        {
            string => "string",
            _ => "other"
        };
        Console.WriteLine(text);

        switch (value)
        {
            case string s when s.Length > 3: // expect: CS2X1004
                break;
            case Exception e: // expect: CS2X1004
                break;
        }

        // The classic type test is part of the subset.
        if (value is string) Console.WriteLine("string");
    }
}
