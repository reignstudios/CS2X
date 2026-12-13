using System;

// The shapes of a switch that IntermediateSyntax has in two forms (IRSwitchChain):
// SwitchChainTests reads the forms of each method. Tests/Apps/Switches is the program every
// target runs.

public static class Program
{
    public static int None(int value)
    {
        int result = 0;
        if (value == 1) result = 10;
        return result;
    }

    // A parameter that is passed by value: every test reads it.
    public static int Plain(int value)
    {
        int result;
        switch (value)
        {
            case 1:
            case 2:
                result = 10;
                break;
            case 5:
                result = 50;
                break;
            default:
                result = -1;
                break;
        }
        return result;
    }

    // A local: every test reads it. "default" is not the last section, and no section has a break.
    public static int Local(int n)
    {
        long kind = n * 2L;
        switch (kind)
        {
            case 2:
                return 1;
            default:
                return 0;
            case 4:
                return 2;
        }
    }

    // An element: the value is read once, into a local.
    public static int Held(long[] values, int at)
    {
        int result = 0;
        switch (values[at])
        {
            case 3:
                result = 1;
                break;
            case 4:
                result = 2;
                break;
        }
        return result;
    }

    // A parameter that is passed by reference is held as well.
    public static int ByReference(ref int value)
    {
        switch (value)
        {
            case 1:
                value = 2;
                return 1;
            default:
                return 0;
        }
    }

    // "break" of the switch, and "break" and "continue" of the loop around it and of a loop in it.
    public static int InLoop(int n)
    {
        int total = 0;
        for (int i = 0; i < n; i++)
        {
            switch (i)
            {
                case 0:
                    continue;
                case 1:
                    while (true)
                    {
                        total += 1;
                        break;
                    }
                    break;
                default:
                    if (i > 5) break;
                    total += 10;
                    break;
            }
            if (total > 100) break;
        }
        return total;
    }

    // A switch over a long in a section of a switch over an int.
    public static int Nested(int a, long b)
    {
        int result = 0;
        switch (a)
        {
            case 1:
                switch (b)
                {
                    case 1:
                        result = 11;
                        break;
                    default:
                        result = 19;
                        break;
                }
                result += 100;
                break;
            default:
                result = 5;
                break;
        }
        return result;
    }

    // goto case and goto default.
    public static int Reentered(int n)
    {
        int sum = 0;
        switch (n)
        {
            case 0:
                sum += 1;
                goto case 2;
            case 1:
                sum += 10;
                goto default;
            case 2:
                sum += 100;
                break;
            default:
                sum += 1000;
                break;
        }
        return sum;
    }

    // goto default in a switch that has a section for every value of its type.
    public static int Full(bool flag)
    {
        int sum = 0;
        switch (flag)
        {
            case true:
                sum += 1;
                goto default;
            case false:
                sum += 10;
                break;
            default:
                sum += 100;
                break;
        }
        return sum;
    }

    // A switch that is the body of an "if", of an "else" and of a loop.
    public static int AsBody(int value)
    {
        int result = 0;
        if (value > 0)
            switch (value)
            {
                case 1:
                    result = 1;
                    break;
            }
        else
            switch (value)
            {
                case -1:
                    result = -1;
                    break;
            }
        while (result < 3)
            switch (result)
            {
                default:
                    result += 5;
                    break;
            }
        return result;
    }

    public static int Main()
    {
        long[] values = new long[] { 3, 4 };
        int byReference = 1;
        Console.WriteLine(None(1) + Plain(1) + Local(2) + Held(values, 1) + ByReference(ref byReference) + InLoop(4) + Nested(1, 1) + Reentered(0) + Full(true) + AsBody(1));
        return 0;
    }
}
