using System;

// The shapes of try, using and lock that IntermediateSyntax has in two forms (IRWithoutCatch):
// the statement, and what a build without try and catch has in its place. WithoutCatchTests
// reads the forms of each method. Tests/BrightScript/NoTryCatch is the program that runs.

public sealed class Resource : IDisposable
{
    public void Dispose()
    {
        Program.Count();
    }
}

public static class Program
{
    private static int count;
    private static readonly object Gate = new object();

    public static void Count()
    {
        count++;
    }

    public static int None(int value)
    {
        if (value == 1) value = 10;
        return value;
    }

    // No finally block: the form is the body.
    public static int OnlyCatch(int value)
    {
        try
        {
            value += 1;
        }
        catch (Exception)
        {
            value = 0;
        }
        return value;
    }

    // No jump leaves the body: the body, then the finally block.
    public static int Plain(int value)
    {
        try
        {
            value += 1;
        }
        catch (Exception)
        {
            value = 0;
        }
        finally
        {
            value += 2;
        }
        return value;
    }

    // The one jump is the last statement of the body, and its value is evaluated in the body.
    public static int Tail(int value)
    {
        try
        {
            value += 1;
            return value * 2;
        }
        finally
        {
            value = 0;
            Count();
        }
    }

    // A constant is returned as it stands.
    public static int TailConstant(int value)
    {
        try
        {
            Count();
            return 5;
        }
        finally
        {
            Count();
        }
    }

    public static void TailVoid(int value)
    {
        try
        {
            Count();
            return;
        }
        finally
        {
            Count();
        }
    }

    // Two returns are one jump out of the body.
    public static int Several(int value)
    {
        try
        {
            if (value < 0) return -1;
            if (value == 0) return 0;
            Count();
        }
        finally
        {
            Count();
        }
        return value;
    }

    // continue, break and return: three jumps out of the body, each with its number.
    public static int InLoop(int count)
    {
        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            try
            {
                if (i == 1) continue;
                if (i == 4) break;
                if (i == 7) return i;
                sum += i;
            }
            finally
            {
                sum += 100;
            }
        }
        return sum;
    }

    // The jumps of a loop and of a switch inside the body stay inside it.
    public static int LoopInside(int count)
    {
        int sum = 0;
        try
        {
            for (int i = 0; i < count; i++)
            {
                if (i == 1) continue;
                if (i == 4) break;
                switch (i)
                {
                    case 2:
                        break;
                    default:
                        sum += i;
                        break;
                }
            }
        }
        finally
        {
            sum += 1000;
        }
        return sum;
    }

    // The jump out of the inner body is a jump out of the outer body as well.
    public static int Nested(int value)
    {
        try
        {
            try
            {
                if (value > 0) return value;
                Count();
            }
            finally
            {
                Count();
            }
            Count();
        }
        finally
        {
            Count();
        }
        return -1;
    }

    // Nothing that is thrown is caught, and the throw stays where it stands.
    public static int Throw(int value)
    {
        try
        {
            if (value < 0) throw new InvalidOperationException("negative");
            value++;
        }
        catch (InvalidOperationException)
        {
            value = 0;
        }
        finally
        {
            Count();
        }
        return value;
    }

    public static int Using(Resource resource)
    {
        using (resource)
        {
            Count();
        }
        return count;
    }

    public static int UsingReturn(int value)
    {
        using (var resource = new Resource())
        {
            if (value > 0) return 1;
            Count();
        }
        return 2;
    }

    // A using declaration is a using statement around the rest of its block.
    public static int UsingDeclaration(int value)
    {
        using var resource = new Resource();
        Count();
        return value + 1;
    }

    public static int Lock(int value)
    {
        lock (Gate)
        {
            value++;
        }
        return value;
    }

    public static int LockTail(int value)
    {
        lock (Gate)
        {
            value++;
            return value;
        }
    }

    public static int LockReturn(int value)
    {
        lock (Gate)
        {
            if (value > 5) return 5;
            value++;
        }
        return value;
    }

    // A goto out of the body, to a label after the statement.
    public static int Goto(int value)
    {
        try
        {
            if (value == 1) goto done;
            Count();
        }
        finally
        {
            Count();
        }
        Count();
    done:
        return value;
    }

    // The break of a switch around the statement leaves the body.
    public static int InSwitch(int value)
    {
        int result = 0;
        switch (value)
        {
            case 1:
                try
                {
                    if (result == 0) break;
                    result = 1;
                }
                finally
                {
                    Count();
                }
                result = 2;
                break;
            default:
                result = -1;
                break;
        }
        return result;
    }

    public static int Main()
    {
        TailVoid(1);
        return None(1) + OnlyCatch(1) + Plain(1) + Tail(1) + TailConstant(1) + Several(1) + InLoop(1) + LoopInside(1) + Nested(1)
            + Throw(1) + Using(new Resource()) + UsingReturn(1) + UsingDeclaration(1) + Lock(1) + LockTail(1) + LockReturn(1) + Goto(1) + InSwitch(1);
    }
}
