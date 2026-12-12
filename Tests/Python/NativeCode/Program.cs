using System;

// Native code in a project, which the Python target refuses: an extern member is bound to
// Python text, and only the core library has that. Nothing is written for this program.
public static class Program
{
    [CS2X.Native("time.time()")]
    public static extern double Now();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}
