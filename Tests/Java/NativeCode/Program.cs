using System;

// Native code of a program's own on the Java target: an extern member is what its
// [CS2X.Native] attribute names. A qualified name is a static method of Java, called with the
// arguments. Anything else is Java text, in which "$0", "$1" ... stand for the arguments. CS2X
// writes it as it is and does not check that Java has it: javac does.
public static class Program
{
    [CS2X.Native("java.lang.System.nanoTime()")]
    public static extern long Now();

    [CS2X.Native("java.lang.Math.max")]
    public static extern double Max(double a, double b);

    [CS2X.Native("$0.toUpperCase()")]
    public static extern string Upper(string text);

    [CS2X.Native("java.lang.Integer.parseInt")]
    public static extern int Parse(string text);

    public static void Main()
    {
        Console.WriteLine(Now() > 0);
        Console.WriteLine(Max(2.5, 7.5));
        Console.WriteLine(Upper("abc"));
        Console.WriteLine(Parse("42") + 1);
    }
}
