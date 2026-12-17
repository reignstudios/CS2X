using System;

// JavaScript text that takes a long, which the JavaScript target refuses: a long is two numbers
// in JavaScript, and text has one operand for each operand of C#. Nothing is written for this
// program.
public static class Program
{
    [CS2X.Native("Math.abs($0)")]
    public static extern long Abs(long value);

    public static void Main()
    {
        Console.WriteLine(Abs(-5L));
    }
}
