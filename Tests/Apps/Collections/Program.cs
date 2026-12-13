using System;
using System.Collections.Generic;

// Collections: List<T> and foreach over a collection. foreach calls the GetEnumerator() of the
// collection and the MoveNext() of its enumerator directly and reads Current; the enumerator is
// a struct or class of its own and nothing is boxed. A parameter of the type IEnumerable<T> has
// the type of its argument, a list or an array.
public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Point other) { return X == other.X && Y == other.Y; }

    public override int GetHashCode() { return X * 31 + Y; }

    public override string ToString() { return "(" + X + ", " + Y + ")"; }
}

public sealed class Named
{
    public readonly string Name;

    public Named(string name)
    {
        Name = name;
    }
}

public sealed class Node
{
    public readonly string Name;
    public readonly List<Node> Children = new List<Node>();

    public Node(string name)
    {
        Name = name;
    }

    public Node With(Node child)
    {
        Children.Add(child);
        return this;
    }
}

// A collection of its own: foreach needs only the three members, and no interface.
public sealed class Range
{
    private readonly int _from;
    private readonly int _to;

    public Range(int from, int to)
    {
        _from = from;
        _to = to;
    }

    public Walker GetEnumerator() { return new Walker(_from, _to); }

    public struct Walker
    {
        private int _next;
        private readonly int _to;

        internal Walker(int from, int to)
        {
            _next = from;
            _to = to;
            Current = 0;
        }

        // A property that is a field.
        public int Current { get; private set; }

        public bool MoveNext()
        {
            if (_next >= _to) return false;
            Current = _next;
            _next++;
            return true;
        }
    }
}

// A collection that is a struct, with an enumerator that is a class, has a Current with a body,
// and is disposed when the loop ends.
public struct Countdown
{
    public int From;

    public Steps GetEnumerator() { return new Steps(From); }

    public sealed class Steps : IDisposable
    {
        private int _left;

        internal Steps(int from)
        {
            _left = from + 1;
        }

        public string Current { get { return "T-" + _left; } }

        public bool MoveNext()
        {
            _left--;
            return _left > 0;
        }

        public void Dispose()
        {
            Console.WriteLine("  steps disposed at " + _left);
        }
    }
}

public static class Program
{
    private static int Sum(IEnumerable<int> items)
    {
        int total = 0;
        foreach (int item in items) total += item;
        return total;
    }

    private static string Join<T>(IEnumerable<T> items)
    {
        string text = "";
        foreach (T item in items) text += "[" + item.ToString() + "]";
        return text;
    }

    private static int Longest<TList>(TList items) where TList : IEnumerable<string>
    {
        int longest = 0;
        foreach (string item in items)
        {
            if (item.Length > longest) longest = item.Length;
        }
        return longest;
    }

    private static int FirstAbove(List<int> items, int limit)
    {
        foreach (int item in items)
        {
            if (item > limit) return item;
        }
        return -1;
    }

    private static void Numbers()
    {
        Console.WriteLine("Numbers:");
        List<int> numbers = new List<int>();
        Console.WriteLine("  " + numbers.Count + " " + Sum(numbers));
        for (int i = 1; i <= 10; i++) numbers.Add(i * i);
        Console.WriteLine("  " + numbers.Count + " " + numbers[0] + " " + numbers[9] + " " + Sum(numbers));

        int total = 0;
        foreach (int number in numbers)
        {
            if (number == 16) continue;
            if (number > 60) break;
            total += number;
        }
        Console.WriteLine("  " + total + " " + FirstAbove(numbers, 30) + " " + FirstAbove(numbers, 100));

        numbers[2] = -9;
        numbers.Insert(0, 500);
        numbers.Insert(numbers.Count, 600);
        numbers.RemoveAt(1);
        Console.WriteLine("  " + Join(numbers));
        Console.WriteLine("  " + numbers.IndexOf(600) + " " + numbers.IndexOf(1) + " " + numbers.Contains(-9) + " " + numbers.Contains(9)
            + " " + numbers.Remove(49) + " " + numbers.Remove(49) + " " + numbers.Count);

        int[] copy = numbers.ToArray();
        copy[0] = 0;
        Console.WriteLine("  " + copy.Length + " " + numbers[0] + " " + Sum(copy) + " " + Sum(numbers) + " " + Sum(new int[] { 1, 2, 3 }));

        // Loops inside each other over one list, each with its own enumerator.
        int pairs = 0;
        foreach (int a in numbers)
        {
            foreach (int b in numbers)
            {
                if (a < b) pairs++;
            }
        }
        Console.WriteLine("  " + pairs);

        numbers.Clear();
        Console.WriteLine("  " + numbers.Count + " " + Sum(numbers) + " " + numbers.Contains(4));
        numbers.Add(7);
        Console.WriteLine("  " + numbers.Count + " " + numbers[0]);
    }

    private static void Growth()
    {
        Console.WriteLine("Growth:");
        List<int> many = new List<int>(16);
        for (int i = 0; i < 100000; i++) many.Add(i);
        long total = 0;
        foreach (int item in many) total += item;
        Console.WriteLine("  " + many.Count + " " + total + " " + many[99999]);
        for (int i = 0; i < 99990; i++) many.RemoveAt(many.Count - 1);
        Console.WriteLine("  " + many.Count + " " + Join(many));

        List<long> wide = new List<long>();
        wide.Add(5000000000L);
        wide.Add(-1);
        long sum = 0;
        foreach (long item in wide) sum += item;
        Console.WriteLine("  " + sum + " " + wide.IndexOf(-1) + " " + wide.Contains(5000000000L));

        List<double> reals = new List<double>();
        reals.Add(0.5);
        reals.Add(1.25);
        double product = 1;
        foreach (double item in reals) product *= item;
        Console.WriteLine("  " + product + " " + reals.IndexOf(1.25));
    }

    private static void References()
    {
        Console.WriteLine("References:");
        List<string> names = new List<string>();
        names.Add("one");
        names.Add("three");
        names.Add(null);
        names.Add("two");
        string joined = "";
        foreach (string name in names) joined += (name ?? "none") + ";";
        string three = "thr";
        three += "ee";
        Console.WriteLine("  " + joined + " " + names.IndexOf(three) + " " + names.IndexOf(null) + " " + names.Contains("four"));
        names.Remove(null);
        Console.WriteLine("  " + names.Count + " " + Longest(names) + " " + Longest(new string[] { "a", "bc" }));

        Named first = new Named("first");
        List<Named> items = new List<Named>();
        items.Add(first);
        items.Add(new Named("second"));
        items.Add(first);
        foreach (Named item in items) Console.WriteLine("  " + item.Name);
        Console.WriteLine("  " + items.IndexOf(first) + " " + items.IndexOf(new Named("first")) + " " + items.Remove(first) + " " + items.IndexOf(first));

        List<List<int>> rows = new List<List<int>>();
        for (int i = 0; i < 3; i++)
        {
            List<int> row = new List<int>();
            for (int j = 0; j <= i; j++) row.Add(i * 10 + j);
            rows.Add(row);
        }
        foreach (List<int> row in rows) Console.WriteLine("  " + row.Count + " " + Join(row));
    }

    private static void Values()
    {
        Console.WriteLine("Values:");
        List<Point> points = new List<Point>();
        points.Add(new Point(1, 2));
        points.Add(new Point(3, 4));
        Point changed = points[0];
        changed.X = 9;
        Console.WriteLine("  " + points[0].ToString() + " " + changed.ToString() + " " + Join(points));
        foreach (Point point in points)
        {
            Point copy = point;
            copy.Y = 0;
            Console.WriteLine("  " + point.X + "," + point.Y + " " + copy.Y);
        }
        // A list holds its own copy of a value.
        Point kept = new Point(5, 6);
        points.Add(kept);
        kept.X = 50;
        points.Insert(0, kept);
        kept.Y = 60;
        Point[] copies = points.ToArray();
        copies[1].X = 70;
        Console.WriteLine("  " + Join(points) + " " + kept.ToString() + " " + copies[1].ToString());
        points.RemoveAt(0);
        points.RemoveAt(2);
        Console.WriteLine("  " + points.IndexOf(new Point(3, 4)) + " " + points.Contains(new Point(4, 3)) + " " + points.Remove(new Point(1, 2)) + " " + points.Count);

        List<(int number, string name)> pairs = new List<(int number, string name)>();
        pairs.Add((1, "one"));
        pairs.Add((2, "two"));
        foreach (var (number, name) in pairs) Console.WriteLine("  " + number + "=" + name);
        foreach ((int number, string name) pair in pairs) Console.WriteLine("  " + pair.name + "=" + pair.number);

        List<int?> maybe = new List<int?>();
        maybe.Add(4);
        maybe.Add(null);
        maybe.Add(6);
        int total = 0;
        int missing = 0;
        foreach (int? item in maybe)
        {
            if (item == null) missing++;
            else total += item.Value;
        }
        Console.WriteLine("  " + total + " " + missing + " " + maybe.IndexOf(null) + " " + maybe.IndexOf(6));

        List<bool> flags = new List<bool>();
        flags.Add(true);
        flags.Add(false);
        List<char> letters = new List<char>();
        letters.Add('a');
        letters.Add('b');
        Console.WriteLine("  " + Join(flags) + " " + Join(letters) + " " + letters.IndexOf('b'));
    }

    // A loop that calls its own method while it walks: each call has its own enumerator.
    private static string Outline(Node node, int depth)
    {
        string text = node.Name + ":" + depth;
        foreach (Node child in node.Children)
        {
            text += " " + Outline(child, depth + 1);
            foreach (Node other in node.Children)
            {
                if (other == child) text += "!";
            }
        }
        return text;
    }

    private static int Leaves(Node node)
    {
        if (node.Children.Count == 0) return 1;
        int leaves = 0;
        foreach (Node child in node.Children) leaves += Leaves(child);
        return leaves;
    }

    private static void Trees()
    {
        Console.WriteLine("Trees:");
        Node root = new Node("root")
            .With(new Node("a").With(new Node("a1")).With(new Node("a2").With(new Node("a2x"))))
            .With(new Node("b"))
            .With(new Node("c").With(new Node("c1")));
        Console.WriteLine("  " + Outline(root, 0));
        Console.WriteLine("  " + Leaves(root));
    }

    private static string Steps(int from, int stopAt)
    {
        Countdown countdown = new Countdown();
        countdown.From = from;
        string text = "";
        foreach (string step in countdown)
        {
            if (text.Length > 0) text += " ";
            text += step;
            if (step == "T-" + stopAt) return text + " stopped";
        }
        return text;
    }

    private static void OtherCollections()
    {
        Console.WriteLine("Other collections:");
        int total = 0;
        foreach (int number in new Range(3, 7)) total += number;
        Range range = new Range(0, 3);
        string twice = "";
        foreach (int a in range)
        {
            foreach (int b in range) twice += a * 3 + b;
        }
        Console.WriteLine("  " + total + " " + twice);
        foreach (int never in new Range(5, 5)) Console.WriteLine("  never " + never);

        Console.WriteLine("  " + Steps(3, 0));
        Console.WriteLine("  " + Steps(3, 2));
        try
        {
            Countdown countdown = new Countdown();
            countdown.From = 2;
            foreach (string step in countdown) throw new InvalidOperationException(step);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("  caught " + e.Message);
        }
    }

    public static void Main()
    {
        Numbers();
        Growth();
        References();
        Values();
        Trees();
        OtherCollections();
    }
}
