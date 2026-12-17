using System;

// The part of Tests/Apps/Arithmetic that comes after its floating-point part: the order in
// which the operands of an expression are evaluated. On the Python target that application
// ends in its floating-point part, where it divides 0.0 by 0.0, which is an error of Python
// (SPEC.md, "Floating point (Python target)"), so what follows it there is run here.
// expected.txt is the end of the expected output of that application.
public static class Program
{
    private static int counter;

    private static int Next()
    {
        counter++;
        return counter;
    }

    private static bool Trace(string name, bool result)
    {
        Console.Write(name);
        Console.Write(" ");
        return result;
    }

    private static void Order()
    {
        counter = 0;
        Console.WriteLine(Next() - Next() * Next());
        Console.WriteLine(Next() + (Next() << Next()));

        int i = 5;
        int j = i++ + ++i;
        Console.WriteLine(i);
        Console.WriteLine(j);
        j = i-- - --i;
        Console.WriteLine(i);
        Console.WriteLine(j);

        int k = 10;
        k += k++ * 2;
        Console.WriteLine(k);

        Console.WriteLine(Trace("a", false) && Trace("b", true));
        Console.WriteLine(Trace("c", true) || Trace("d", true));
        Console.WriteLine(Trace("e", true) & Trace("f", false));
        Console.WriteLine(Trace("g", false) | Trace("h", false));
        Console.WriteLine(Trace("i", true) ^ Trace("j", true));
        Console.WriteLine(!Trace("k", true) ? Next() : -Next());
    }

    public static void Main()
    {
        Order();
    }
}
