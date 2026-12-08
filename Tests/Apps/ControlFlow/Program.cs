using System;

// Statements: if/else, loops, break/continue, switch (int, char, string, enum), goto and labels.
public static class Program
{
    private enum Color
    {
        Red,
        Green,
        Blue
    }

    private static string Classify(int value)
    {
        if (value < 0) return "negative";
        else if (value == 0) return "zero";
        else if (value < 10) return "small";
        return "large";
    }

    private static int SumTo(int limit)
    {
        int sum = 0;
        for (int i = 1; i <= limit; i++) sum += i;
        return sum;
    }

    private static int Collatz(int value)
    {
        int steps = 0;
        while (value != 1)
        {
            if (value % 2 == 0) value /= 2;
            else value = value * 3 + 1;
            steps++;
        }
        return steps;
    }

    private static string Describe(int value)
    {
        switch (value)
        {
            case 0:
                return "none";
            case 1:
            case 2:
                return "few";
            case 3:
                {
                    string text = "three";
                    return text;
                }
            default:
                return "many";
        }
    }

    private static int Weight(char c)
    {
        int weight = 0;
        switch (c)
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                weight = 2;
                break;
            case ' ':
                break;
            default:
                weight = 1;
                break;
        }
        return weight;
    }

    private static int Parse(string word)
    {
        switch (word)
        {
            case "one": return 1;
            case "two": return 2;
            case "three": return 3;
            case "": return 0;
            case null: return -2;
            default: return -1;
        }
    }

    private static string Name(Color color)
    {
        switch (color)
        {
            case Color.Red: return "red";
            case Color.Green: return "green";
            case Color.Blue: return "blue";
        }
        return "unknown";
    }

    private static int GotoCase(int value)
    {
        int result = 0;
        switch (value)
        {
            case 1:
                result += 1;
                goto case 2;
            case 2:
                result += 10;
                goto default;
            case 3:
                result += 100;
                break;
            default:
                result += 1000;
                break;
        }
        return result;
    }

    private static int FirstCommon(int[] left, int[] right)
    {
        int found = -1;
        for (int i = 0; i < left.Length; i++)
        {
            for (int j = 0; j < right.Length; j++)
            {
                if (left[i] == right[j])
                {
                    found = left[i];
                    goto done;
                }
            }
        }
    done:
        return found;
    }

    public static void Main()
    {
        Console.WriteLine(Classify(-5));
        Console.WriteLine(Classify(0));
        Console.WriteLine(Classify(7));
        Console.WriteLine(Classify(70));

        Console.WriteLine(SumTo(100));
        Console.WriteLine(Collatz(27));

        int n = 0;
        do
        {
            n += 3;
        }
        while (n < 10);
        Console.WriteLine(n);

        int odd = 0;
        for (int i = 0; i < 100; i++)
        {
            if (i % 2 == 0) continue;
            if (i > 20) break;
            odd += i;
        }
        Console.WriteLine(odd);

        int outer = 0, inner = 0;
        for (int i = 0, j = 10; i < j; i++, j--)
        {
            outer++;
            int k = 0;
            while (true)
            {
                k++;
                if (k > i) break;
                inner++;
            }
        }
        Console.WriteLine(outer);
        Console.WriteLine(inner);

        for (int i = 0; i < 5; i++) Console.WriteLine(Describe(i));

        string sentence = "the quick brown fox";
        int total = 0;
        foreach (char c in sentence) total += Weight(c);
        Console.WriteLine(total);

        Console.WriteLine(Parse("one") + Parse("two") * 10 + Parse("three") * 100);
        Console.WriteLine(Parse("four"));
        Console.WriteLine(Parse(""));
        Console.WriteLine(Parse(null));

        Console.WriteLine(Name(Color.Green));
        Console.WriteLine(Name((Color)2));
        Console.WriteLine(Name((Color)7));

        Console.WriteLine(GotoCase(1));
        Console.WriteLine(GotoCase(2));
        Console.WriteLine(GotoCase(3));
        Console.WriteLine(GotoCase(4));

        Console.WriteLine(FirstCommon(new int[] { 1, 3, 5, 7 }, new int[] { 8, 6, 5, 3 }));
        Console.WriteLine(FirstCommon(new int[] { 1 }, new int[] { 2 }));

        int[] values = { 4, 8, 15, 16, 23, 42 };
        int sum = 0;
        foreach (int value in values)
        {
            if (value == 16) continue;
            sum += value;
        }
        Console.WriteLine(sum);

        int x = 7;
        string size = x > 5 ? (x > 6 ? "big" : "medium") : "small";
        Console.WriteLine(size);

        string missing = null;
        Console.WriteLine(missing ?? "fallback");
        Console.WriteLine(size ?? "fallback");
    }
}
