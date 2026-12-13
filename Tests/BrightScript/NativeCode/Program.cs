using System;

// Native code in a project, which the BrightScript target refuses: an extern member is bound
// to BrightScript text, and only the core library has that. Nothing is written for this program.
public static class Program
{
    [CS2X.Native("UpTime(0)")]
    public static extern double Now();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}
