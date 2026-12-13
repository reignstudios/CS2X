using System;

// The shapes of goto that IntermediateSyntax has in two forms (IRJumps): LoweredJumpTests reads
// the forms of each method. Tests/Apps/Goto is the program every target runs.

public static class Program
{
    public static int None(int value)
    {
        int result = 0;
        for (int i = 0; i < value; i++) result += i;
        return result;
    }

    // Two jumps forward whose blocks nest once the second begins where the first does.
    public static int Forward(int value)
    {
        int result = 0;
        if (value < 0) goto negative;
        result += 1;
        if (value == 0) goto done;
        result += 10;
    negative:
        result += 100;
    done:
        return result;
    }

    // A jump backward: a loop written with goto.
    public static int Backward(int count)
    {
        int sum = 0;
        int i = 0;
    again:
        sum += i;
        i++;
        if (i <= count) goto again;
        return sum;
    }

    // A jump into the statements a jump backward repeats: no blocks and loops nest.
    public static int Crossing(int n)
    {
        int sum = 0;
        if (n > 5) goto middle;
    again:
        sum += 1;
    middle:
        sum += 10;
        n--;
        if (n > 0) goto again;
        return sum;
    }

    // A label in a nested block, and one in the list around it that is jumped to from inside.
    public static int Nested(int n)
    {
        int sum = 0;
        while (n > 0)
        {
            n--;
            if (n == 7) goto finish;
        retry:
            sum += n;
            if (sum % 3 == 1) goto retry;
        }
    finish:
        return sum;
    }

    // goto case and goto default, and a label nothing jumps to.
    public static int Cases(int n)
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
    unused:
        return sum;
    }

    public static int Main()
    {
        Console.WriteLine(None(4) + Forward(1) + Backward(3) + Crossing(2) + Nested(9) + Cases(0));
        return 0;
    }
}
