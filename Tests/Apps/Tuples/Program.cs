using System;

// Tuples: plain structs with the fields Item1, Item2, ... whatever C# calls them. Values, names,
// methods that take and return them, deconstruction, conversions, == and !=, and what a boxed
// tuple does.
public sealed class Node
{
    public int Value;
    public Node Next;

    public Node(int value, Node next)
    {
        Value = value;
        Next = next;
    }
}

public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static bool operator ==(Point left, Point right)
    {
        return left.X == right.X && left.Y == right.Y;
    }

    public static bool operator !=(Point left, Point right)
    {
        return !(left == right);
    }

    public override bool Equals(object obj)
    {
        return obj is Point && (Point)obj == this;
    }

    public override int GetHashCode()
    {
        return X * 31 + Y;
    }

    public override string ToString()
    {
        return "P" + X + "/" + Y;
    }
}

public class Pair<T>
{
    public (T first, T second) Both;

    public Pair(T first, T second)
    {
        Both = (first, second);
    }

    public (T, T) Swapped()
    {
        return (Both.second, Both.first);
    }
}

public class Holder
{
    public (int count, string name) Entry;
    public int Number;
    public string Text;
    public int[] Numbers = new int[3];
    public static (long low, long high) Range = (1, 2);
}

public static class Program
{
    private static int counter;

    private static int Count(string label)
    {
        counter++;
        Console.WriteLine("  " + label + " is evaluated as number " + counter);
        return counter;
    }

    private static (int quotient, int remainder) Divide(int value, int by)
    {
        return (value / by, value % by);
    }

    private static (Node first, Node second) Split(Node list, int at)
    {
        if (list == null) return default;
        if (list.Value < at)
        {
            var (first, second) = Split(list.Next, at);
            list.Next = first;
            return (list, second);
        }
        else
        {
            var (first, second) = Split(list.Next, at);
            list.Next = second;
            return (first, list);
        }
    }

    private static string Show(Node list)
    {
        string text = "[";
        for (Node node = list; node != null; node = node.Next)
        {
            if (node != list) text += " ";
            text += node.Value;
        }
        return text + "]";
    }

    private static int Sum((int, int, int) values)
    {
        return values.Item1 + values.Item2 + values.Item3;
    }

    private static void Grow(ref (int width, int height) size, out (int, int) old)
    {
        old = size;
        size.width *= 2;
        size.height += 1;
    }

    private static (T, T) Twice<T>(T value)
    {
        return (value, value);
    }

    private static T First<T>((T, T) pair)
    {
        return pair.Item1;
    }

    private static void Values()
    {
        Console.WriteLine("Values:");
        (int, string) plain = (1, "one");
        Console.WriteLine(plain.Item1 + " " + plain.Item2);

        (int number, string name) named = (2, "two");
        Console.WriteLine(named.number + " " + named.name + " " + named.Item1 + " " + named.Item2);

        var inferred = (count: 3, text: "three");
        Console.WriteLine(inferred.count + " " + inferred.text);

        int width = 4;
        string label = "four";
        var fromNames = (width, label);
        Console.WriteLine(fromNames.width + " " + fromNames.label);

        // The names are C#'s only: these are one type.
        plain = named;
        named = inferred;
        Console.WriteLine(plain.Item1 + " " + named.name);

        // A tuple is a value: a copy does not follow the original.
        var copy = named;
        named.number = 30;
        named.Item2 = "thirty";
        copy.Item1++;
        Console.WriteLine(named.number + " " + named.name + " / " + copy.number + " " + copy.name);

        (int, string) zero = default;
        Console.WriteLine(zero.Item1 + " " + (zero.Item2 == null ? "null" : zero.Item2));

        var seven = (1, 2L, 'c', "four", 5.5, true, (byte)7);
        Console.WriteLine(seven.Item1 + " " + seven.Item2 + " " + seven.Item3 + " " + seven.Item4 + " " + seven.Item5 + " " + seven.Item6 + " " + seven.Item7);

        var nested = (1, (2, "inner"), new Point(3, 4));
        Console.WriteLine(nested.Item1 + " " + nested.Item2.Item1 + " " + nested.Item2.Item2 + " " + nested.Item3.X + " " + nested.Item3.Y);
        nested.Item2.Item1 = 20;
        nested.Item3.Y = 40;
        Console.WriteLine(nested.Item2.Item1 + " " + nested.Item3.Y);
        Console.WriteLine((5, 6).Item2);
    }

    private static void Methods()
    {
        Console.WriteLine("Methods:");
        var result = Divide(17, 5);
        Console.WriteLine(result.quotient + " " + result.remainder);
        Console.WriteLine(Divide(9, 4).remainder);
        Console.WriteLine(Sum((1, 2, 3)));
        Console.WriteLine(Sum((result.quotient, result.remainder, 10)));

        (int width, int height) size = (3, 4);
        Grow(ref size, out (int, int) old);
        Console.WriteLine(size.width + "x" + size.height + " was " + old.Item1 + "x" + old.Item2);

        var twice = Twice("ab");
        Console.WriteLine(twice.Item1 + twice.Item2);
        Console.WriteLine(First(Twice(7)));
        Console.WriteLine(First((2.5, 3.5)));

        Node list = new Node(5, new Node(1, new Node(8, new Node(3, new Node(6, null)))));
        var parts = Split(list, 5);
        GC.Collect();
        Console.WriteLine(Show(parts.first) + " " + Show(parts.second));
        var none = Split(null, 1);
        Console.WriteLine((none.first == null) + " " + (none.second == null));
    }

    private static void Fields()
    {
        Console.WriteLine("Fields:");
        var holder = new Holder();
        holder.Entry = (5, "five");
        holder.Entry.count++;
        Console.WriteLine(holder.Entry.count + " " + holder.Entry.name);
        Console.WriteLine(Holder.Range.low + " " + Holder.Range.high);
        Holder.Range.high = 20;
        Holder.Range = (Holder.Range.high, Holder.Range.low);
        Console.WriteLine(Holder.Range.low + " " + Holder.Range.high);

        var pair = new Pair<string>("left", "right");
        var swapped = pair.Swapped();
        Console.WriteLine(pair.Both.first + " " + pair.Both.second + " " + swapped.Item1 + " " + swapped.Item2);
        var numbers = new Pair<int>(1, 2).Swapped();
        Console.WriteLine(numbers.Item1 + " " + numbers.Item2);

        (string name, int age)[] people = new (string, int)[3];
        people[0] = ("Ann", 30);
        people[1] = ("Bob", 25);
        people[2].name = "Cy";
        people[2].age = 41;
        people[1].age++;
        int total = 0;
        foreach ((string name, int age) person in people)
        {
            Console.WriteLine(person.name + " is " + person.age);
            total += person.age;
        }
        Console.WriteLine(total);

        (int, int)[] squares = new[] { (1, 1), (2, 4), (3, 9) };
        Console.WriteLine(squares.Length + " " + squares[2].Item2);
    }

    private static void Deconstruction()
    {
        Console.WriteLine("Deconstruction:");
        var (quotient, remainder) = Divide(23, 7);
        Console.WriteLine(quotient + " " + remainder);

        (int q, int r) = Divide(29, 6);
        Console.WriteLine(q + " " + r);

        (var a, var b) = (1, "b");
        Console.WriteLine(a + " " + b);

        (long big, object any) = (5, "text");
        Console.WriteLine(big + " " + any);

        var (_, onlyRemainder) = Divide(11, 4);
        Console.WriteLine(onlyRemainder);
        (_, _) = (Count("a discarded element"), 0);

        int x = 1;
        int y = 2;
        (x, y) = (y, x);
        Console.WriteLine(x + " " + y);
        (x, y) = (x + y, x - y);
        Console.WriteLine(x + " " + y);

        var holder = new Holder();
        (holder.Number, holder.Text) = (42, "answer");
        Console.WriteLine(holder.Number + " " + holder.Text);
        (holder.Numbers[0], holder.Numbers[2]) = Divide(50, 8);
        Console.WriteLine(holder.Numbers[0] + " " + holder.Numbers[1] + " " + holder.Numbers[2]);

        // The whole right side is read before anything is assigned.
        var t = (1, 2);
        (t.Item2, t.Item1) = t;
        Console.WriteLine(t.Item1 + " " + t.Item2);
        (t.Item1, t.Item2) = (t.Item2, t.Item1);
        Console.WriteLine(t.Item1 + " " + t.Item2);

        var (one, (two, three), four) = (1, (2, "three"), 4.5);
        Console.WriteLine(one + " " + two + " " + three + " " + four);
        var inner = (7, (8, 9));
        var (seven, (eight, nine)) = inner;
        Console.WriteLine(seven + " " + eight + " " + nine);
        int first;
        (first, var (second, third)) = inner;
        Console.WriteLine(first + " " + second + " " + third);

        // Order: what the targets are made of, then the values from left to right, then the assignments.
        counter = 0;
        int[] slots = new int[4];
        (slots[Count("the first index")], slots[Count("the second index")]) = (Count("the first value") * 10, Count("the second value") * 10);
        Console.WriteLine(slots[0] + " " + slots[1] + " " + slots[2] + " " + slots[3]);

        for (var (i, j) = (0, 10); i < j; (i, j) = (i + 1, j - 2))
        {
            Console.WriteLine("  " + i + " " + j);
        }

        (int, string)[] items = new[] { (1, "one"), (2, "two"), (3, "three") };
        foreach (var (number, word) in items)
        {
            Console.WriteLine(number + "=" + word);
        }
        ((int, int), string)[] deep = new[] { ((1, 2), "a"), ((3, 4), "b") };
        int sum = 0;
        foreach (((int left, int right), string name) in deep)
        {
            sum += left * right;
            Console.WriteLine(name + sum);
        }
    }

    private static void Conversions()
    {
        Console.WriteLine("Conversions:");
        (int, string) narrow = (3, "text");
        (long, object) wide = narrow;
        Console.WriteLine(wide.Item1 + " " + wide.Item2);

        (double, long) numbers = (1, 2);
        Console.WriteLine(numbers.Item1 + " " + numbers.Item2);

        (int, int) small = ((int, int))(5.9, 6L);
        Console.WriteLine(small.Item1 + " " + small.Item2);

        (object, (long, double)) nested = ("x", (1, 2));
        (int a, int b) inner = (7, 8);
        nested = (inner.a, inner);
        Console.WriteLine(nested.Item1 + " " + nested.Item2.Item1 + " " + nested.Item2.Item2);

        (string name, object value) entry = (null, null);
        Console.WriteLine((entry.name == null) + " " + (entry.value == null));
    }

    private static void Comparisons()
    {
        Console.WriteLine("Comparisons:");
        var a = (1, 2);
        var b = (1, 2);
        var c = (1, 3);
        Console.WriteLine((a == b) + " " + (a != b) + " " + (a == c) + " " + (a != c));
        Console.WriteLine((a == (1, 2)) + " " + ((2, 1) == a));

        string hello = "hel";
        hello += "lo";
        var words = (hello, 1);
        Console.WriteLine((words == ("hello", 1)) + " " + (words != ("hello", 1)) + " " + (words == ("world", 1)));

        var points = (new Point(1, 2), "p");
        Console.WriteLine((points == (new Point(1, 2), "p")) + " " + (points != (new Point(2, 1), "p")));

        var node = new Node(1, null);
        var nodes = (node, 5);
        Console.WriteLine((nodes == (node, 5)) + " " + (nodes == (new Node(1, null), 5)) + " " + (nodes != (null, 5)));

        var deep = (1, (2, "x"));
        Console.WriteLine((deep == (1, (2, "x"))) + " " + (deep != (1, (3, "x"))));

        // Elements of different types compare as the type both convert to.
        (int, long) narrow = (1, 2);
        (long, int) wide = (1, 2);
        (byte, double) small = (200, 2.5);
        (int, float) large = (200, 2.5f);
        Console.WriteLine((narrow == wide) + " " + (narrow != wide) + " " + (small == large) + " " + (narrow == (1L, 3)));

        // Both sides are evaluated completely, then compared from the left.
        counter = 0;
        Console.WriteLine((Count("left 1"), Count("left 2")) == (Count("right 1"), Count("right 2")));
    }

    private static void Boxed()
    {
        Console.WriteLine("Boxed:");
        var pair = (1, "one");
        Console.WriteLine(pair.ToString());
        Console.WriteLine(pair);
        Console.WriteLine("" + (1, 2L, 'c') + (true, 2.5) + ("a", (string)null, new Point(1, 2)));
        Console.WriteLine((1, (2, 3), (4, (5, 6), 7, 8, 9)).ToString());

        object boxed = pair;
        Console.WriteLine(boxed.ToString() + " " + (boxed is ValueTuple<int, string>) + " " + (boxed is ValueTuple<int, int>));
        var unboxed = ((int number, string name))boxed;
        Console.WriteLine(unboxed.number + " " + unboxed.name);

        string one = "on";
        one += "e";
        Console.WriteLine(pair.Equals((1, one)) + " " + pair.Equals((2, "one")) + " " + boxed.Equals((1, one)) + " " + boxed.Equals("one"));
        Console.WriteLine((pair.GetHashCode() == (1, one).GetHashCode()) + " " + ((1, 2, 3).GetHashCode() == (1, 2, 3).GetHashCode()));
        Console.WriteLine(((byte)1, 2L).Equals(((byte)1, 2L)) + " " + ((string)null, 1).Equals(((string)null, 1)));
    }

    private static void Closures()
    {
        Console.WriteLine("Closures:");
        var total = (count: 0, sum: 0);
        var (low, high) = (10, 20);

        void Add(int value)
        {
            total.count++;
            total.sum += value;
            (low, high) = (high, low + value);
        }

        Add(5);
        Add(7);
        Console.WriteLine(total.count + " " + total.sum + " " + low + " " + high);

        (int, string) Make(int value)
        {
            return (value + total.count, "made");
        }

        var made = Make(40);
        Console.WriteLine(made.Item1 + " " + made.Item2);
    }

    public static void Main()
    {
        Values();
        Methods();
        Fields();
        Deconstruction();
        Conversions();
        Comparisons();
        Boxed();
        Closures();
    }
}
