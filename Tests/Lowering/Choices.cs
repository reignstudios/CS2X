using System;

// The forms that IntermediateSyntax takes apart for a language that cannot write them in one
// piece: "&&", "||" and "?:" (IRChoice), and the loops as a loop that tests before each round
// (IRWhileForm). ChoiceTests reads the parts of each method. Tests/Apps/Choices is the program
// every target runs.

public static class Program
{
    public static bool And(bool a, bool b)
    {
        return a && b;
    }

    public static bool Or(bool a, bool b)
    {
        return a || b;
    }

    public static int Pick(bool c, int a, int b)
    {
        return c ? a : b;
    }

    public static int None(int a, int b)
    {
        return a + b;
    }

    public static int While(int n)
    {
        while (n > 0)
        {
            n--;
        }
        return n;
    }

    public static int WhileEver(int n)
    {
        while (true)
        {
            if (n > 3) return n;
            n++;
        }
    }

    public static int For(int n)
    {
        int sum = 0;
        for (int i = 0, j = n; i < j; i++, j--)
        {
            sum += i;
        }
        return sum;
    }

    public static int ForEver(int n)
    {
        for (; ; )
        {
            if (n > 3) return n;
            n++;
        }
    }

    public static int Do(int n)
    {
        do
        {
            n--;
        }
        while (n > 0);
        return n;
    }

    public static int DoOnce(int n)
    {
        do
        {
            n--;
        }
        while (false);
        return n;
    }

    public static int DoEver(int n)
    {
        do
        {
            if (n > 3) return n;
            n++;
        }
        while (true);
    }

    public static void Main()
    {
        Console.WriteLine(And(true, false) || Or(false, true));
        Console.WriteLine(Pick(true, 1, 2) + None(1, 2));
        Console.WriteLine(While(3) + WhileEver(0) + For(4) + ForEver(0) + Do(3) + DoOnce(1) + DoEver(0));
    }
}
