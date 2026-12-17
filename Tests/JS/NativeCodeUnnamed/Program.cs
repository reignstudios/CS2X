using System;

// An extern member without [CS2X.Native], which the JavaScript target refuses: nothing says what
// it is in JavaScript, so there is nothing to write. Nothing is written for this program.
public static class Program
{
    public static extern double Now();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}
