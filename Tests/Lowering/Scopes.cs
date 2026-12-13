using System;

// Where the program declared its locals (IRLocalScope) and the blocks it wrote as statements of
// their own (IRBlock.IsWritten): ScopeTests reads both for each method. Tests/Apps/Scopes is the
// program every target runs.

public static class Program
{
    // Locals in blocks inside blocks, and the variable of a "for".
    public static int Nested(int[] items, int limit)
    {
        int total = 0;
        for (int i = 0; i < items.Length; i++)
        {
            int item = items[i];
            if (item > limit)
            {
                int over = item - limit;
                total += over;
            }
        }
        return total;
    }

    // Two variables in the header of a loop, and a loop whose variable is declared before it.
    public static int Header(int count)
    {
        int total = 0;
        for (int i = 0, n = count; i < n; i++) total += i;
        int k;
        for (k = 0; k < count; k++) total += k;
        return total + k;
    }

    // A local nothing reads or writes after its declaration, and one that is only written.
    public static int Unused(int value)
    {
        int never = value;
        int later;
        later = value;
        return value;
    }

    private static void Split(int value, out int high, out int low)
    {
        high = value / 10;
        low = value % 10;
    }

    // Locals that have no declaration statement: "out" variables, the variables of a
    // deconstruction and the variable of a catch clause.
    public static int Without(int value)
    {
        Split(value, out int high, out var low);
        (int a, int b) = (high, low);
        int result = 0;
        try
        {
            result = a / b;
        }
        catch (Exception e)
        {
            result = e == null ? 1 : 2;
        }
        return result;
    }

    // "second" is declared between a jump and its label, and named after the label.
    public static int Separated(int value)
    {
        int first = value + 1;
        if (value < 0) goto skip;
        int second = first * 2;
        first = second;
    skip:
        second = first + 1;
        return second;
    }

    // A block the program wrote between statements, and the blocks that are the bodies of
    // statements.
    public static int Written(int value)
    {
        int total = 0;
        {
            int inner = value * 2;
            total += inner;
        }
        if (value > 0)
        {
            total++;
        }
        while (total > 10)
        {
            total -= 3;
        }
        switch (value)
        {
            case 1:
                {
                    total += 1;
                    break;
                }
            default:
                total += 2;
                break;
        }
        return total;
    }

    public static int Main()
    {
        int[] items = new int[] { 1, 20, 3 };
        Console.WriteLine(Nested(items, 2) + Header(3) + Unused(4) + Without(42) + Separated(5) + Written(1));
        return 0;
    }
}
