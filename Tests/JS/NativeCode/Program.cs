using System;

// Native code of a program's own on the JavaScript target: an extern member is what its
// [CS2X.Native] attribute names. A name is a function of JavaScript, called with the arguments.
// Anything else is JavaScript text, in which "$0", "$1" ... stand for the arguments. CS2X
// writes it as it is and does not check that JavaScript has it.
public static class Program
{
    [CS2X.Native("Date.now()")]
    public static extern double Now();

    [CS2X.Native("Math.max($0, $1)")]
    public static extern double Max(double a, double b);

    [CS2X.Native("$0.toUpperCase()")]
    public static extern string Upper(string text);

    [CS2X.Native("parseInt")]
    public static extern int Parse(string text);

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
        Console.WriteLine(Max(2.5, 7.5));
        Console.WriteLine(Upper("abc"));
        Console.WriteLine(Parse("42") + 1);
    }
}
