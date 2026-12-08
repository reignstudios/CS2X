using System;

// Shows at run time that --bounds-checks adds the range check, without undefined behaviour in
// either build: a CS2X string is always followed by a zero terminator (see cs2x_string in
// cs2x_runtime.h), so reading the character at index Length is a valid read in C. By default it
// yields the terminator (expected.txt); with bounds checks it throws IndexOutOfRangeException
// (expected.bounds-checks.txt). No other out-of-range index is used here.
public static class Program
{
    private static string Read(string text, int index)
    {
        try
        {
            char c = text[index];
            return "char " + (int)c;
        }
        catch (IndexOutOfRangeException)
        {
            return "IndexOutOfRangeException";
        }
    }

    public static void Main()
    {
        string built = "ab" + 12.ToString();

        Console.WriteLine(Read("literal", 6));
        Console.WriteLine(Read("literal", 7));
        Console.WriteLine(Read(built, 3));
        Console.WriteLine(Read(built, built.Length));
        Console.WriteLine(Read("", 0));
    }
}
