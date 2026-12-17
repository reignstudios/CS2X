using System;

// An extern method without [CS2X.Native], which the C target refuses where Main reaches it:
// nothing names the C function it is. Unused has no name either and is not reached, so it is
// not an error on C.
public static class Program
{
    public static extern double Now();

    public static extern double Unused();

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
    }
}
