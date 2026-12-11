using System;

// Native code in a project, which the JavaScript target refuses: an extern member is bound to
// JavaScript text, and only the core library has that. Nothing is written for this program.
public static class Program
{
    [CS2X.Native("Date.now()")]
    public static extern double Now();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}