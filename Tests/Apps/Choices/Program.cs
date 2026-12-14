using System;

// "&&", "||" and "?:" whose later part does something, and loops whose end part follows
// "continue": what a language without these forms writes as statements (IRChoice and
// IRWhileForm of IntermediateSyntax). C# evaluates the first part once and of what follows only
// what the first part asks for, and the end of a round runs for "continue" as well.
static class Program
{
    static int calls;
    static int[] cells = new int[4];

    static bool Count(bool value)
    {
        calls++;
        return value;
    }

    static int Next()
    {
        calls++;
        return calls;
    }

    static void Show(string name, bool value, int number)
    {
        Console.WriteLine(name + ": " + value.ToString() + " " + number.ToString() + " calls " + calls.ToString());
    }

    static void Logical()
    {
        int n = 0;
        bool both = Count(false) && (n = Next()) > 0;
        Show("false && store", both, n);
        both = Count(true) && (n = Next()) > 0;
        Show("true && store", both, n);
        both = Count(true) && (n = Next()) > 100;
        Show("true && false", both, n);

        bool either = Count(true) || (n = Next()) > 100;
        Show("true || store", either, n);
        either = Count(false) || (n = Next()) > 100;
        Show("false || false", either, n);
        either = Count(false) || (n = Next()) > 0;
        Show("false || store", either, n);

        int i = 0;
        bool chain = (i++ < 1) && (i++ < 2) && (i++ < 1) && (i++ < 9);
        Show("&& chain", chain, i);
        i = 0;
        bool any = (i++ > 100) || (i++ > 100) || (i++ > 0) || (i++ > 0);
        Show("|| chain", any, i);
        i = 0;
        bool mixed = (i++ > 0) && (i++ > 0) || (i++ > 0) && (i++ > 0);
        Show("mixed", mixed, i);

        // The right operand stores into an element and a field.
        bool stored = (cells[0] += 2) > 1 && (cells[1] += 3) > 5 || (cells[2] -= 1) < 0;
        Show("elements", stored, (cells[0] * 100) + (cells[1] * 10) + cells[2]);
    }

    static void Conditional()
    {
        int picked = Count(true) ? cells[3]++ : Next();
        Show("first branch", picked == 0, cells[3]);
        picked = Count(false) ? cells[3]++ : Next();
        Show("second branch", picked == calls, cells[3]);

        int n = 5;
        int nested = (n > 2 ? (Count(true) ? Next() : -1) : -2) + (n > 1000 ? Next() : 5);
        Show("nested", nested > 5, nested - calls);

        // As an argument, as an operand and as a condition.
        Show("argument", n > 3 ? Count(true) : Count(false), n > 3 ? n += 2 : n -= 2);
        int sum = (n > 6 ? n++ : n--) + (n > 7 ? n++ : n--) + n;
        Show("operands", sum == 24, n);
        if ((n > 0 ? Next() : 0) > 0 && (n += 3) > 2)
        {
            Show("condition", true, n);
        }

        // A choice whose value is not used, and one that picks between strings.
        string text = n > 10 ? "more" : "less";
        text = text.Length > 3 && n < 100 ? text + "!" : text + "?";
        Console.WriteLine(text);
    }

    static void Loops()
    {
        int sum = 0;
        for (int a = 0, b = 10; a < b; a++, b--)
        {
            if ((a & 1) == 1) continue;
            sum += a * b;
        }
        Console.WriteLine("for with two steps: " + sum.ToString());

        int rounds = 0;
        int k = 0;
        do
        {
            k++;
            if (k % 3 == 0) continue;
            rounds++;
        }
        while (k < 10);
        Console.WriteLine("do with continue: " + rounds.ToString() + " " + k.ToString());

        do
        {
            rounds += 100;
            if (rounds > 0) continue;
            rounds = -1;
        }
        while (false);
        Console.WriteLine("do once: " + rounds.ToString());

        for (; ; )
        {
            k--;
            if (k > 4) continue;
            break;
        }
        Console.WriteLine("for without a test: " + k.ToString());

        // The test at the end of a round does something, also after "continue".
        int tested = 0;
        int m = 0;
        do
        {
            m += 2;
            if (m == 4) continue;
            m++;
        }
        while (tested++ < 3);
        Console.WriteLine("do with a test that counts: " + m.ToString() + " " + tested.ToString());

        // A test before each round whose right operand stores.
        int steps = 0;
        for (int q = 0; q < 5 && (steps += q) < 100; q++)
        {
            if (q == 2) continue;
            steps++;
        }
        Console.WriteLine("for with a test that stores: " + steps.ToString());

        int w = 0;
        int seen = 0;
        while (w < 6 && (seen += w) >= 0 || Count(false))
        {
            w++;
            if (w == 3) continue;
            seen++;
        }
        Console.WriteLine("while with a test that stores: " + seen.ToString() + " " + w.ToString() + " calls " + calls.ToString());

        // Loops in loops: "continue" and "break" belong to the innermost one.
        int inner = 0;
        for (int x = 0; x < 4; x++)
        {
            int y = 0;
            do
            {
                y++;
                if (y == x) continue;
                if (y > 2) break;
                inner += (x * 10) + y;
            }
            while (y < 5);
            if (x == 2) continue;
            inner += 1000;
        }
        Console.WriteLine("nested loops: " + inner.ToString());
    }

    static void Main()
    {
        Logical();
        Conditional();
        Loops();
    }
}
