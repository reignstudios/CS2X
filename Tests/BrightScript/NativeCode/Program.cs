using System;

// Native code of a program's own on the BrightScript target: an extern member is what its
// [CS2X.Native] attribute names. A name is a function of BrightScript, called with the
// arguments. Anything else is BrightScript text, in which "$0", "$1" ... stand for the
// arguments. CS2X writes it as it is and does not check that BrightScript has it.
public static class Program
{
    [CS2X.Native("UpTime(0)")]
    public static extern double Now();

    [CS2X.Native("Len")]
    public static extern int Length(string text);

    [CS2X.Native("UCase($0)")]
    public static extern string Upper(string text);

    [CS2X.Native("Asc(Mid($0, $1, 1))")]
    public static extern int CodeAt(string text, int position);

    public static void Main()
    {
        Console.WriteLine(Now() >= 0);
        Console.WriteLine(Length("four"));
        Console.WriteLine(Upper("abc"));
        Console.WriteLine(CodeAt("abc", 2));
    }
}
