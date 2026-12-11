using System;

// goto in every shape: forward and backward jumps, jumps out of loops and out of nested loops,
// jumps that cross each other (which no structured statement expresses), jumps into the middle
// of a list of statements from several places, goto case and goto default (also from inside a
// loop in a switch section), and jumps that leave try and using blocks.
//
// Every target runs this program. A target without goto (JavaScript) writes the plain cases as
// labeled blocks and loops, and only the crossing ones as a loop over a state.

public sealed class Resource : IDisposable
{
    private readonly string name;

    public Resource(string name)
    {
        this.name = name;
        Console.WriteLine("  open " + name);
    }

    public void Dispose()
    {
        Console.WriteLine("  close " + name);
    }
}

public static class Program
{
    private static int steps;

    private static int Step(string text)
    {
        steps++;
        Console.WriteLine("  " + text);
        return steps;
    }

    // A jump forward over statements.
    private static int Forward(int value)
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
    private static int Backward(int count)
    {
        int sum = 0;
        int i = 0;
    again:
        sum += i;
        i++;
        if (i <= count) goto again;
        return sum;
    }

    // Leaving two loops at once, and going on with the outer one from the inner one.
    private static string Nested(int rows, int columns, int stopAt)
    {
        string text = "";
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                if (column > row) goto nextRow;
                if (row * columns + column == stopAt) goto found;
                text += row.ToString() + column.ToString() + " ";
            }
        nextRow:
            text += "| ";
        }
        return text + "not found";
    found:
        return text + "found";
    }

    // Two jumps that cross: "middle" is entered from above and from below.
    private static string Crossing(int start)
    {
        string text = "";
        int rounds = 0;
        if (start == 1) goto middle;
        if (start == 2) goto last;
    first:
        text += "a";
    middle:
        text += "b";
        rounds++;
        if (rounds == 2) goto end;
    last:
        text += "c";
        if (rounds < 2 && start != 3) goto middle;
        if (start == 3 && rounds < 2)
        {
            start = 0;
            goto first;
        }
    end:
        return text;
    }

    // A state machine written with goto: the labels are reached in an order the data decides.
    private static string Machine(string input)
    {
        string output = "";
        int position = 0;
        int depth = 0;
    read:
        if (position == input.Length) goto finish;
        char c = input[position];
        position++;
        if (c == '(') goto open;
        if (c == ')') goto close;
        output += c;
        goto read;
    open:
        depth++;
        output += "<" + depth.ToString();
        goto read;
    close:
        if (depth == 0) goto error;
        output += depth.ToString() + ">";
        depth--;
        goto read;
    error:
        return output + " unbalanced";
    finish:
        return depth == 0 ? output : output + " open";
    }

    // goto case and goto default, with a value that is computed.
    private static string Cases(int value)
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
        return text + "end";
    }

    // goto case from inside a loop in a section, and break and continue of that loop beside it.
    private static string CasesInLoop(string word)
    {
        string text = "";
        switch (word)
        {
            case "count":
                for (int i = 0; i < 10; i++)
                {
                    if (i == 1) continue;
                    if (i == 4) break;
                    if (i == 3) goto case "stop";
                    text += i.ToString();
                }
                text += " counted";
                break;
            case "stop":
                text += " stopped";
                break;
            case "both":
                text += "both";
                goto case "count";
        }
        return text;
    }

    // A label inside a switch section, and a jump out of the switch.
    private static int Retry(int kind)
    {
        int attempts = 0;
        switch (kind)
        {
            case 1:
            retry:
                attempts++;
                if (attempts < 3) goto retry;
                break;
            case 2:
                attempts = 20;
                goto outside;
            default:
                attempts = -1;
                break;
        }
        attempts += 100;
    outside:
        return attempts;
    }

    // Leaving try and using blocks with goto: finally and Dispose run on the way out.
    private static void Leaving()
    {
        int round = 0;
    again:
        round++;
        try
        {
            Step("try " + round);
            using (Resource resource = new Resource("r" + round))
            {
                if (round < 3) goto again;
                Step("last round");
                goto done;
            }
        }
        finally
        {
            Step("finally " + round);
        }
    done:
        Step("done after " + round);
    }

    // A backward jump inside a loop body, with continue and break of the loop around it.
    private static string InLoop()
    {
        string text = "";
        for (int i = 0; i < 4; i++)
        {
            int tries = 0;
        retry:
            tries++;
            if (i == 1 && tries < 3) goto retry;
            if (i == 2) continue;
            text += i.ToString() + "x" + tries.ToString() + " ";
            if (i == 3) break;
        }
        return text + "end";
    }

    // while and do with goto to a label behind the loop and to one before it.
    private static int Loops(int limit)
    {
        int total = 0;
        int outer = 0;
    restart:
        outer++;
        int i = 0;
        while (true)
        {
            i++;
            total += i;
            if (total > limit) goto over;
            if (i == 3) break;
        }
        do
        {
            total += 100;
            if (outer < 2) goto restart;
        }
        while (total < 0);
        return total;
    over:
        return -total;
    }

    public static void Main()
    {
        Console.WriteLine("forward");
        Console.WriteLine(Forward(-1));
        Console.WriteLine(Forward(0));
        Console.WriteLine(Forward(5));

        Console.WriteLine("backward");
        Console.WriteLine(Backward(0));
        Console.WriteLine(Backward(4));
        Console.WriteLine(Backward(100));

        Console.WriteLine("nested");
        Console.WriteLine(Nested(3, 3, 4));
        Console.WriteLine(Nested(3, 3, 100));
        Console.WriteLine(Nested(2, 4, 0));

        Console.WriteLine("crossing");
        Console.WriteLine(Crossing(0));
        Console.WriteLine(Crossing(1));
        Console.WriteLine(Crossing(2));
        Console.WriteLine(Crossing(3));

        Console.WriteLine("machine");
        Console.WriteLine(Machine("a(b(c)d)e"));
        Console.WriteLine(Machine("(x"));
        Console.WriteLine(Machine("x)y"));
        Console.WriteLine(Machine(""));

        Console.WriteLine("cases");
        for (int value = 0; value < 5; value++) Console.WriteLine(Cases(value));
        Console.WriteLine(Cases(9));

        Console.WriteLine("cases in a loop");
        Console.WriteLine(CasesInLoop("count"));
        Console.WriteLine(CasesInLoop("stop"));
        Console.WriteLine(CasesInLoop("both"));
        Console.WriteLine("[" + CasesInLoop("none") + "]");

        Console.WriteLine("retry");
        Console.WriteLine(Retry(1));
        Console.WriteLine(Retry(2));
        Console.WriteLine(Retry(3));

        Console.WriteLine("leaving");
        Leaving();
        Console.WriteLine(steps);

        Console.WriteLine("in a loop");
        Console.WriteLine(InLoop());

        Console.WriteLine("loops");
        Console.WriteLine(Loops(1000));
        Console.WriteLine(Loops(8));
    }
}
