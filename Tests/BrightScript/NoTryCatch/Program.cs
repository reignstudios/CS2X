using System;
using System.Collections.Generic;

// What a program does that is built without try and catch (a Roku platform before Roku OS 9.4,
// or "--no-try-catch"), and how a loop with "continue" is written for a platform whose
// BrightScript has no "continue" (before Roku OS 11.5).
//
// Without an argument nothing is thrown, and the program prints the same in every build: the
// code of a finally block and the Dispose of a using statement run on every way out of the body
// (its end, return, break, continue, goto), once, in the order of C#.
//
// With an argument the program throws an exception with that text inside a try statement that
// has a catch clause for it and a finally block. A build with try and catch catches it, runs
// the finally block and goes on. A build without them reports the exception as one nothing
// caught and ends there with exit code 1: the catch clause is not entered and no finally
// block runs.
internal sealed class Resource : IDisposable
{
    private readonly string _name;

    public Resource(string name)
    {
        _name = name;
        Console.WriteLine("open " + name);
    }

    public void Dispose()
    {
        Console.WriteLine("close " + _name);
    }
}

internal struct Pair
{
    public int First;
    public int Second;
}

internal static class Program
{
    private static int _finally;

    // The body ends.
    private static int Plain(int value)
    {
        int result = 0;
        try
        {
            result = value * 2;
        }
        catch (Exception)
        {
            result = -1;
        }
        finally
        {
            _finally++;
        }
        return result;
    }

    // No finally block: the body alone.
    private static int OnlyCatch(int value)
    {
        try
        {
            value += 5;
        }
        catch (InvalidOperationException)
        {
            value = 0;
        }
        return value;
    }

    // A return that is the last statement of the body.
    private static int ReturnAtEnd(int value)
    {
        try
        {
            Console.WriteLine("body " + value);
            return value + 1;
        }
        finally
        {
            Console.WriteLine("finally " + value);
        }
    }

    // What is returned is evaluated before the finally block runs.
    private static int ReturnBeforeFinally()
    {
        int n = 1;
        try
        {
            return n;
        }
        finally
        {
            n = 100;
            Console.WriteLine("n " + n);
        }
    }

    private static Pair StructBeforeFinally()
    {
        Pair pair;
        pair.First = 1;
        pair.Second = 2;
        try
        {
            return pair;
        }
        finally
        {
            pair.First = 50;
            Console.WriteLine("pair " + pair.First);
        }
    }

    // Returns in the middle of the body, and its end.
    private static string Classify(int value)
    {
        try
        {
            if (value < 0) return "negative";
            if (value == 0) return "zero";
            Console.WriteLine("positive " + value);
        }
        finally
        {
            Console.WriteLine("classified " + value);
        }
        return "positive";
    }

    private static void Void(int value)
    {
        try
        {
            if (value == 0) return;
            Console.WriteLine("void " + value);
        }
        finally
        {
            Console.WriteLine("void finally " + value);
        }
        Console.WriteLine("void end");
    }

    // break and continue out of the body, in a loop with a step.
    private static int Loop(int count)
    {
        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            try
            {
                if (i == 1) continue;
                if (i == 4) break;
                sum += i;
            }
            finally
            {
                sum += 100;
            }
        }
        return sum;
    }

    // A loop inside the body: its break and continue stay inside.
    private static int LoopInside(int count)
    {
        int sum = 0;
        try
        {
            for (int i = 0; i < count; i++)
            {
                if (i == 1) continue;
                if (i == 4) break;
                sum += i;
            }
            if (sum > 100) return -1;
        }
        finally
        {
            sum += 1000;
        }
        return sum;
    }

    // A return through two finally blocks.
    private static int Nested(int value)
    {
        try
        {
            try
            {
                if (value > 0) return value;
                Console.WriteLine("inner end");
            }
            finally
            {
                Console.WriteLine("inner finally");
            }
            Console.WriteLine("between");
        }
        finally
        {
            Console.WriteLine("outer finally");
        }
        return -1;
    }

    // A try statement in a finally block.
    private static int InFinally(int value)
    {
        try
        {
            if (value == 3) return 30;
            value++;
        }
        finally
        {
            try
            {
                Console.WriteLine("in finally " + value);
            }
            finally
            {
                Console.WriteLine("finally of finally");
            }
        }
        return value;
    }

    // A using statement and a using declaration, left at their end and by a return.
    private static int Using(bool early)
    {
        using (var a = new Resource("a"))
        {
            using var b = new Resource("b");
            if (early) return 1;
            Console.WriteLine("work");
        }
        return 2;
    }

    private static int UsingAtEnd(int value)
    {
        using var only = new Resource("only");
        Console.WriteLine("using " + value);
        return value * 3;
    }

    private static int UsingInLoop()
    {
        int count = 0;
        for (int i = 0; i < 4; i++)
        {
            using (var each = new Resource("r" + i))
            {
                if (i == 0) continue;
                if (i == 2) break;
                count++;
            }
        }
        return count;
    }

    // goto out of the body.
    private static int Goto(int value)
    {
        try
        {
            if (value == 1) goto done;
            Console.WriteLine("not one");
        }
        finally
        {
            Console.WriteLine("goto finally");
        }
        Console.WriteLine("after");
    done:
        return value;
    }

    // A switch in the body: its break stays inside; continue, the break of the loop and return leave.
    private static int Switch(int value)
    {
        int result = 0;
        while (true)
        {
            try
            {
                switch (value)
                {
                    case 0:
                        result += 10;
                        break;
                    case 1:
                        result += 20;
                        value = 0;
                        continue;
                    default:
                        return -1;
                }
                break;
            }
            finally
            {
                Console.WriteLine("switch finally " + value);
            }
        }
        return result;
    }

    // lock is its body on this target.
    private static readonly object Gate = new object();

    private static int Lock(int value)
    {
        lock (Gate)
        {
            if (value > 5) return 5;
            value++;
        }
        return value;
    }

    // ---- Loops with "continue" -------------------------------------------------------------------

    private static int ContinueFor()
    {
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            if ((i & 1) == 1) continue;
            sum += i;
        }
        return sum;
    }

    private static int ContinueWhile()
    {
        int i = 0;
        int sum = 0;
        while (i < 10)
        {
            i++;
            if (i == 3) continue;
            if (i == 5)
            {
                sum += 1000;
                continue;
            }
            sum += i;
        }
        return sum;
    }

    private static int ContinueDo()
    {
        int i = 0;
        int rounds = 0;
        do
        {
            i++;
            if (i % 3 == 0) continue;
            rounds++;
        }
        while (i < 10);
        return rounds;
    }

    private static int ContinueElse()
    {
        int sum = 0;
        for (int i = 0; i < 6; i++)
        {
            if (i < 3)
            {
                sum += 1;
            }
            else
            {
                sum += 10;
                continue;
            }
            sum += 100;
        }
        return sum;
    }

    // A "continue" that is deeper than one "if": what follows the outer "if" is reached from both of its branches.
    private static int ContinueDeep()
    {
        int sum = 0;
        for (int i = 0; i < 6; i++)
        {
            if (i > 1)
            {
                if (i == 3) continue;
                sum += 10;
            }
            sum += 1;
        }
        return sum;
    }

    private static int ContinueNested()
    {
        int sum = 0;
        for (int i = 0; i < 4; i++)
        {
            if (i == 2) continue;
            for (int k = 0; k < 4; k++)
            {
                if (k == i) continue;
                if (k == 3) break;
                sum += k;
            }
            sum += 100;
        }
        return sum;
    }

    private static int ContinueSwitch()
    {
        int sum = 0;
        for (int i = 0; i < 5; i++)
        {
            switch (i)
            {
                case 1:
                    continue;
                case 3:
                    sum += 30;
                    break;
                default:
                    sum += 1;
                    break;
            }
            sum += 100;
        }
        return sum;
    }

    private static int ContinueForeach()
    {
        var items = new List<int>();
        for (int i = 0; i < 6; i++) items.Add(i);
        int sum = 0;
        foreach (int item in items)
        {
            if (item == 2) continue;
            if (item == 5) break;
            sum += item;
        }
        foreach (int item in new[] { 7, 8, 9 })
        {
            if (item == 8) continue;
            sum += item;
        }
        return sum;
    }

    // ---- Something thrown ------------------------------------------------------------------------

    private static void Throw(string what)
    {
        try
        {
            Console.WriteLine("before");
            if (what.Length > 0) throw new InvalidOperationException(what);
            Console.WriteLine("not thrown");
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("caught " + e.Message);
        }
        finally
        {
            Console.WriteLine("finally");
        }
    }

    private static int Main(string[] args)
    {
        Console.WriteLine("plain " + Plain(4) + " " + Plain(5) + " " + _finally);
        Console.WriteLine("only catch " + OnlyCatch(1));
        Console.WriteLine("return at end " + ReturnAtEnd(7));
        Console.WriteLine("return before finally " + ReturnBeforeFinally());
        Pair pair = StructBeforeFinally();
        Console.WriteLine("struct before finally " + pair.First + " " + pair.Second);
        Console.WriteLine(Classify(-3));
        Console.WriteLine(Classify(0));
        Console.WriteLine(Classify(8));
        Void(0);
        Void(1);
        Console.WriteLine("loop " + Loop(8));
        Console.WriteLine("loop inside " + LoopInside(8));
        Console.WriteLine("nested " + Nested(2));
        Console.WriteLine("nested " + Nested(0));
        Console.WriteLine("in finally " + InFinally(3) + " " + InFinally(4));
        Console.WriteLine("using " + Using(true));
        Console.WriteLine("using " + Using(false));
        Console.WriteLine("using at end " + UsingAtEnd(5));
        Console.WriteLine("using in loop " + UsingInLoop());
        Console.WriteLine("goto " + Goto(1));
        Console.WriteLine("goto " + Goto(2));
        Console.WriteLine("switch " + Switch(1) + " " + Switch(0) + " " + Switch(9));
        Console.WriteLine("lock " + Lock(1) + " " + Lock(9));

        Console.WriteLine("continue for " + ContinueFor());
        Console.WriteLine("continue while " + ContinueWhile());
        Console.WriteLine("continue do " + ContinueDo());
        Console.WriteLine("continue else " + ContinueElse());
        Console.WriteLine("continue deep " + ContinueDeep());
        Console.WriteLine("continue nested " + ContinueNested());
        Console.WriteLine("continue switch " + ContinueSwitch());
        Console.WriteLine("continue foreach " + ContinueForeach());

        Throw("");
        if (args.Length > 0)
        {
            Throw(args[0]);
            Console.WriteLine("after the throw");
        }
        return 0;
    }
}
