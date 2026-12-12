using System;

// Native code in a project, which the Java target refuses: an extern member is bound to Java
// text, and only the core library has that. Nothing is written for this program.
public static class Program
{
    [CS2X.Native("java.lang.System.nanoTime()")]
    public static extern long Now();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}
