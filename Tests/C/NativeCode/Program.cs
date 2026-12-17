using System;

// Native code of a program's own on the C target: an extern method is the C function its
// [CS2X.Native] attribute names, called with the arguments. CS2X writes the call and nothing
// else: it does not declare the function and includes no header for it. These three are
// declared by <math.h>, which the runtime of the core library includes.
public static class Program
{
    [CS2X.Native("floor")]
    public static extern double Floor(double value);

    [CS2X.Native("fabs")]
    public static extern double Magnitude(double value);

    [CS2X.Native("fmod")]
    public static extern double Remainder(double value, double divisor);

    public static void Main()
    {
        Console.WriteLine(Floor(7.75));
        Console.WriteLine(Magnitude(-2.5));
        Console.WriteLine(Remainder(7.5, 2.0));
    }
}
