using System;

// System.Random. With a seed the numbers are those of .NET, so they are printed and compared.
// Without a seed there is nothing to compare with: only what must hold for any numbers is printed.
public static class Program
{
    private static void Seeded(int seed)
    {
        var random = new Random(seed);
        string line = "seed " + seed + ":";
        for (int i = 0; i < 4; i++) line += " " + random.Next();
        for (int i = 0; i < 4; i++) line += " " + random.Next(100);
        for (int i = 0; i < 4; i++) line += " " + random.Next(-50, 50);
        for (int i = 0; i < 2; i++) line += " " + (int)(random.NextDouble() * 1000000);
        Console.WriteLine(line);
    }

    private static void Ranges()
    {
        var random = new Random(2026);
        Console.WriteLine("Ranges:");
        Console.WriteLine(random.Next(0) + " " + random.Next(1) + " " + random.Next(7, 7) + " " + random.Next(7, 8));
        Console.WriteLine(random.Next(int.MaxValue) + " " + random.Next(0, int.MaxValue) + " " + random.Next(int.MinValue, 0));

        // A range wider than int.MaxValue is made in another way.
        string wide = "";
        for (int i = 0; i < 4; i++) wide += random.Next(int.MinValue, int.MaxValue) + " ";
        for (int i = 0; i < 4; i++) wide += random.Next(-2000000000, 2000000000) + " ";
        Console.WriteLine(wide + random.Next(-1, int.MaxValue));
    }

    private static void Long()
    {
        // Long enough to go around the generator's table many times.
        var random = new Random(12345);
        uint sum = 0;
        int smallest = int.MaxValue;
        int largest = 0;
        for (int i = 0; i < 200000; i++)
        {
            int value = random.Next();
            sum = (uint)(sum * 31 + (uint)value);
            if (value < smallest) smallest = value;
            if (value > largest) largest = value;
        }
        Console.WriteLine("Long: " + sum + " " + smallest + " " + largest + " " + random.Next(1000) + " " + (int)(random.NextDouble() * 1000));

        // Two generators with one seed give the same numbers; each has its own state.
        var first = new Random(7);
        var second = new Random(7);
        bool same = true;
        for (int i = 0; i < 1000; i++) same &= first.Next() == second.Next();
        first.Next();
        Console.WriteLine("Same seed: " + same + " " + (first.Next() == second.Next()));
    }

    private static void Unseeded()
    {
        Console.WriteLine("Without a seed:");
        var random = new Random();

        bool inRange = true;
        int[] seen = new int[10];
        for (int i = 0; i < 20000; i++)
        {
            int value = random.Next(10);
            if (value < 0 || value >= 10) inRange = false;
            else seen[value]++;
        }
        bool allSeen = true;
        bool even = true;
        foreach (int count in seen)
        {
            if (count == 0) allSeen = false;
            if (count < 1500 || count > 2500) even = false;
        }
        Console.WriteLine("Next(10): in range " + inRange + ", every number comes up " + allSeen + ", about as often " + even);

        bool positive = true;
        bool between = true;
        bool fraction = true;
        bool wide = true;
        int high = 0;
        int negative = 0;
        double total = 0;
        for (int i = 0; i < 20000; i++)
        {
            int value = random.Next();
            if (value < 0 || value == int.MaxValue) positive = false;
            if (value > int.MaxValue / 2) high++;

            int ranged = random.Next(-5, 8);
            if (ranged < -5 || ranged >= 8) between = false;

            double d = random.NextDouble();
            if (d < 0.0 || d >= 1.0) fraction = false;
            total += d;

            int any = random.Next(int.MinValue, int.MaxValue);
            if (any == int.MaxValue) wide = false;
            if (any < 0) negative++;
        }
        Console.WriteLine("Next(): in range " + positive + ", the upper half about half the time " + (high > 9000 && high < 11000));
        Console.WriteLine("Next(-5, 8): in range " + between);
        Console.WriteLine("NextDouble(): in range " + fraction + ", around a half on average " + (total > 9000 && total < 11000));
        Console.WriteLine("Next(int.MinValue, int.MaxValue): in range " + wide + ", negative about half the time " + (negative > 9000 && negative < 11000));
        Console.WriteLine(random.Next(0) + " " + random.Next(1) + " " + random.Next(7, 7) + " " + random.Next(7, 8));

        // Two generators made one after the other do not give the same numbers.
        var first = new Random();
        var second = new Random();
        int equal = 0;
        for (int i = 0; i < 100; i++)
        {
            if (first.Next() == second.Next()) equal++;
        }
        Console.WriteLine("Two generators differ: " + (equal < 5));
    }

    public static void Main()
    {
        Seeded(0);
        Seeded(1);
        Seeded(42);
        Seeded(-42);
        Seeded(int.MaxValue);
        Seeded(int.MinValue);
        Ranges();
        Long();
        Unseeded();
    }
}
