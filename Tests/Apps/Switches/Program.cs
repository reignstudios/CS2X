using System;

// A switch over every type a switch can be over. Each target writes it the way its language has
// it: C and JavaScript write a switch, Java writes a switch over byte, short, char and int and a
// chain of tests over long, ulong and bool, Python writes a chain of tests always. The chain is
// the lowered form of the switch (IRSwitchChain in CS2X.IntermediateSyntax), which also says
// which values belong to one section: Python tests them with "in". SwitchChainTests pins what
// each emitter writes for this program.

public enum Level : long
{
    Low = 1,
    Mid = 5000000000,
    High = 9000000000
}

public enum Color
{
    Red,
    Green,
    Blue
}

public sealed class Counter
{
    public long Wide;
    public int Reads;

    public long Next()
    {
        Reads++;
        return Wide;
    }
}

public static class Program
{
    // Two values in one section, one value, and default.
    public static int Kind(int value)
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

    public static int WideKind(long value)
    {
        int result;
        switch (value)
        {
            case 1:
            case 2:
                result = 10;
                break;
            case 5000000000:
                result = 50;
                break;
            default:
                result = -1;
                break;
        }
        return result;
    }

    // Four values in one section, and default that is not the last section.
    public static int Many(long value)
    {
        switch (value)
        {
            case -1:
                return 1;
            default:
                return 0;
            case 10:
            case 20:
            case 30:
            case 40000000000:
                return 4;
        }
    }

    public static string Unsigned(ulong value)
    {
        switch (value)
        {
            case 0:
                return "zero";
            case 18446744073709551615:
                return "max";
            case 9223372036854775808:
                return "half";
            default:
                return "other";
        }
    }

    public static int Truth(bool flag)
    {
        switch (flag)
        {
            case true:
                return 1;
            default:
                return 0;
        }
    }

    public static int Letter(char c)
    {
        switch (c)
        {
            case 'a':
            case 'e':
                return 1;
            case 'z':
                return 26;
            default:
                return 0;
        }
    }

    public static string LevelName(Level level)
    {
        switch (level)
        {
            case Level.Low:
                return "low";
            case Level.Mid:
            case Level.High:
                return "not low";
            default:
                return "none";
        }
    }

    public static string ColorName(Color color)
    {
        switch (color)
        {
            case Color.Red:
                return "red";
            case Color.Blue:
                return "blue";
            default:
                return "other";
        }
    }

    public static int Word(string word)
    {
        switch (word)
        {
            case "one":
                return 1;
            case "two":
            case "zwei":
                return 2;
            case null:
                return -1;
            default:
                return 0;
        }
    }

    // The value of a switch is read once: a call, a field that a section writes, an element with "++".
    public static int Once(Counter counter, long[] values, int at)
    {
        int result = 0;
        switch (counter.Next())
        {
            case 7:
                result += 1;
                break;
            case 8:
                result += 2;
                break;
        }
        switch (counter.Wide)
        {
            case 7:
                counter.Wide = 8;
                result += 10;
                break;
            case 8:
                result += 20;
                break;
        }
        switch (values[at++])
        {
            case 3:
                result += 100;
                break;
            default:
                result += 200;
                break;
        }
        return result + (at * 1000) + (counter.Reads * 10000);
    }

    // A section that writes the variable the switch is over: no other section runs.
    public static long Changes(long value)
    {
        switch (value)
        {
            case 1:
                value = 2;
                break;
            case 2:
                value = 30;
                break;
            default:
                value = -value;
                break;
        }
        return value;
    }

    // "break" of the switch beside "break" and "continue" of the loop around it and of loops in it.
    public static int Loops(long limit)
    {
        int total = 0;
        for (long i = 0; i < limit; i++)
        {
            switch (i % 4)
            {
                case 0:
                    continue;
                case 1:
                    for (int k = 0; k < 10; k++)
                    {
                        if (k == 3) break;
                        if (k == 1) continue;
                        total += 1;
                    }
                    break;
                case 2:
                    if (i > 5) break;
                    total += 100;
                    break;
                default:
                    while (true)
                    {
                        total += 1000;
                        break;
                    }
                    break;
            }
            total += 10000;
            if (total > 70000) break;
        }
        return total;
    }

    // A switch in a section of another: each "break" leaves its own switch.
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
                    case 2:
                        result = 12;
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
        switch (b)
        {
            case 2:
                switch (a)
                {
                    case 1:
                        result += 1000;
                        break;
                    default:
                        break;
                }
                result += 2000;
                break;
        }
        return result;
    }

    // goto case and goto default.
    public static string Jumps(long value)
    {
        string text = "";
        switch (value)
        {
            case 0:
                text += "zero ";
                goto case 2;
            case 1:
                text += "one ";
                goto default;
            case 2:
                text += "two ";
                if (text.Length < 12) goto case 1;
                break;
            case 3:
                text += "three ";
                break;
            default:
                text += "other ";
                if (value == 9) goto case 3;
                break;
        }
        return text;
    }

    public static int JumpsFlag(bool flag)
    {
        int count = 0;
        switch (flag)
        {
            case true:
                count += 1;
                goto default;
            default:
                count += 10;
                break;
        }
        return count;
    }

    // A local that one section declares and another uses.
    public static int Shared(long kind)
    {
        switch (kind)
        {
            case 1:
                int held = 5;
                return held;
            case 2:
                held = 7;
                return held + 1;
            default:
                return 0;
        }
    }

    // A switch that is the body of an "if", of an "else" and of a loop.
    public static int Bodies(long value)
    {
        int result = 0;
        if (value > 0)
            switch (value)
            {
                case 1:
                    result = 1;
                    break;
                default:
                    result = 2;
                    break;
            }
        else
            switch (value)
            {
                case -1:
                    result = -1;
                    break;
                default:
                    result = -2;
                    break;
            }
        for (long i = 0; i < 3; i++)
            switch (i)
            {
                case 1:
                    result += 10;
                    break;
                case 2:
                    result += 100;
                    break;
            }
        return result;
    }

    // "break" of the switch out of a try block: the finally block runs.
    public static int Guarded(long value)
    {
        int result = 0;
        switch (value)
        {
            case 1:
                try
                {
                    if (result == 0) break;
                    result = 5;
                }
                finally
                {
                    result += 100;
                }
                result += 1000;
                break;
            default:
                result = 7;
                break;
        }
        return result;
    }

    // Several values in one section: five of them, and two sections with several each.
    public static int Group(int value)
    {
        switch (value)
        {
            case 1:
            case 2:
            case 3:
            case 4:
            case 6:
                return 10;
            case -1:
            case -2:
                return 20;
            case 5:
                return 50;
            default:
                return -1;
        }
    }

    public static int UnsignedGroup(ulong value)
    {
        switch (value)
        {
            case 0:
            case 18446744073709551615:
            case 9223372036854775808:
                return 1;
            case 7:
                return 2;
            default:
                return 0;
        }
    }

    public static int Either(bool flag, bool other)
    {
        int result = 0;
        switch (flag)
        {
            case true:
            case false:
                result = 1;
                break;
        }
        switch (other)
        {
            case false:
                result += 10;
                break;
            case true:
                result += 20;
                break;
        }
        return result;
    }

    public static int Warm(Color color)
    {
        switch (color)
        {
            case Color.Red:
            case Color.Green:
                return 1;
            default:
                return 0;
        }
    }

    // Sections with several values in a switch that runs again, over a value that is read once.
    public static string Rounds(Counter counter)
    {
        string text = "";
        switch (counter.Next())
        {
            case 1:
            case 2:
            case 3:
                text += "low ";
                goto case 8;
            case 7:
            case 8:
                text += "high ";
                if (text.Length < 8) goto case 3;
                break;
            default:
                text += "none ";
                goto case 7;
        }
        return text;
    }

    public static int Main()
    {
        Console.WriteLine("-- int and long");
        Console.WriteLine(Kind(1) + Kind(2) + Kind(5) + Kind(0));
        Console.WriteLine(WideKind(1) + WideKind(2) + WideKind(5000000000) + WideKind(5));
        Console.WriteLine(Many(-1) + (Many(10) * 10) + (Many(40000000000) * 100) + (Many(7) * 1000));

        Console.WriteLine("-- other types");
        Console.WriteLine(Unsigned(0));
        Console.WriteLine(Unsigned(18446744073709551615));
        Console.WriteLine(Unsigned(9223372036854775808));
        Console.WriteLine(Unsigned(9223372036854775807));
        Console.WriteLine(Truth(true) + (Truth(false) * 10));
        Console.WriteLine(Letter('a') + Letter('e') + Letter('z') + Letter('b'));
        Console.WriteLine(LevelName(Level.Low));
        Console.WriteLine(LevelName(Level.High));
        Console.WriteLine(LevelName((Level)2));
        Console.WriteLine(ColorName(Color.Red));
        Console.WriteLine(ColorName(Color.Green));
        Console.WriteLine(ColorName(Color.Blue));
        Console.WriteLine(Word("one") + (Word("zwei") * 10) + (Word(null) * 100) + (Word("three") * 1000));

        Console.WriteLine("-- the value is read once");
        var counter = new Counter();
        counter.Wide = 7;
        long[] values = new long[] { 3, 4 };
        Console.WriteLine(Once(counter, values, 0));
        Console.WriteLine(Once(counter, values, 1));
        Console.WriteLine(counter.Wide);
        Console.WriteLine(Changes(1));
        Console.WriteLine(Changes(2));
        Console.WriteLine(Changes(3));

        Console.WriteLine("-- break and continue");
        Console.WriteLine(Loops(6));
        Console.WriteLine(Loops(40));
        Console.WriteLine(Nested(1, 1));
        Console.WriteLine(Nested(1, 2));
        Console.WriteLine(Nested(1, 3));
        Console.WriteLine(Nested(2, 2));
        Console.WriteLine(Bodies(1));
        Console.WriteLine(Bodies(8));
        Console.WriteLine(Bodies(-1));
        Console.WriteLine(Bodies(-8));
        Console.WriteLine(Guarded(1));
        Console.WriteLine(Guarded(2));

        Console.WriteLine("-- goto case and goto default");
        Console.WriteLine(Jumps(0));
        Console.WriteLine(Jumps(1));
        Console.WriteLine(Jumps(2));
        Console.WriteLine(Jumps(3));
        Console.WriteLine(Jumps(9));
        Console.WriteLine(Jumps(-4));
        Console.WriteLine(JumpsFlag(true) + (JumpsFlag(false) * 100));
        Console.WriteLine(Shared(1) + (Shared(2) * 10) + (Shared(3) * 100));

        Console.WriteLine("-- several values in one section");
        Console.WriteLine(Group(1) + Group(2) + Group(3) + Group(4) + Group(6));
        Console.WriteLine(Group(-1) + Group(-2) + Group(5));
        Console.WriteLine(Group(0) + Group(7) + Group(-3));
        Console.WriteLine(UnsignedGroup(0) + (UnsignedGroup(18446744073709551615) * 10) + (UnsignedGroup(9223372036854775808) * 100));
        Console.WriteLine(UnsignedGroup(7) + (UnsignedGroup(9223372036854775807) * 10) + (UnsignedGroup(1) * 100));
        Console.WriteLine(Either(true, true) + (Either(false, false) * 100));
        Console.WriteLine(Warm(Color.Red) + (Warm(Color.Green) * 10) + (Warm(Color.Blue) * 100));
        Console.WriteLine(Letter('e') + (LevelName(Level.Mid) == LevelName(Level.High) ? 10 : 0) + (Word("two") * 100));
        int reads = counter.Reads;
        counter.Wide = 2;
        Console.WriteLine(Rounds(counter));
        counter.Wide = 7;
        Console.WriteLine(Rounds(counter));
        counter.Wide = 8;
        Console.WriteLine(Rounds(counter));
        counter.Wide = 4;
        Console.WriteLine(Rounds(counter));
        Console.WriteLine(counter.Reads - reads);
        return 0;
    }
}
