using System;

// Generics and interfaces as type classes: generic classes, structs and methods are compiled once
// per set of type arguments, and methods that take an interface are compiled once per concrete type.
public interface IShape
{
    int Area();
    string Name { get; }
}

public interface IScalable
{
    void Scale(int factor);
}

public class Box : IShape, IScalable
{
    private int side;

    public Box(int side)
    {
        this.side = side;
    }

    public int Area()
    {
        return side * side;
    }

    public string Name
    {
        get { return "box"; }
    }

    public void Scale(int factor)
    {
        side *= factor;
    }
}

public struct Strip : IShape, IScalable
{
    public int Length;

    public Strip(int length)
    {
        Length = length;
    }

    public int Area()
    {
        return Length;
    }

    public string Name
    {
        get { return "strip"; }
    }

    public void Scale(int factor)
    {
        Length *= factor;
    }
}

public class List<T>
{
    private T[] items = new T[2];
    private int count;

    public int Count
    {
        get { return count; }
    }

    public void Add(T item)
    {
        if (count == items.Length)
        {
            T[] larger = new T[items.Length * 2];
            Array.Copy(items, 0, larger, 0, count);
            items = larger;
        }
        items[count++] = item;
    }

    public T this[int index]
    {
        get
        {
            if (index >= count) throw new ArgumentOutOfRangeException("index");
            return items[index];
        }
        set { items[index] = value; }
    }

    public int IndexOf(T item)
    {
        for (int i = 0; i < count; i++)
        {
            if (System.Collections.Generic.EqualityComparer<T>.Default.Equals(items[i], item)) return i;
        }
        return -1;
    }

    public List<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        List<TResult> result = new List<TResult>();
        for (int i = 0; i < count; i++) result.Add(selector(items[i]));
        return result;
    }
}

public struct Pair<TFirst, TSecond>
{
    public TFirst First;
    public TSecond Second;

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public Pair<TSecond, TFirst> Swap()
    {
        return new Pair<TSecond, TFirst>(Second, First);
    }

    public override string ToString()
    {
        return "<" + First + ", " + Second + ">";
    }
}

public class Node<T>
{
    public T Value;
    public Node<T> Next;
    public static int Created;

    public Node(T value, Node<T> next)
    {
        Value = value;
        Next = next;
        Created++;
    }
}

public class Cache<TKey, TValue> where TKey : IEquatable<TKey>
{
    private readonly List<TKey> keys = new List<TKey>();
    private readonly List<TValue> values = new List<TValue>();

    public void Set(TKey key, TValue value)
    {
        for (int i = 0; i < keys.Count; i++)
        {
            if (keys[i].Equals(key))
            {
                values[i] = value;
                return;
            }
        }
        keys.Add(key);
        values.Add(value);
    }

    public bool TryGet(TKey key, out TValue value)
    {
        for (int i = 0; i < keys.Count; i++)
        {
            if (keys[i].Equals(key))
            {
                value = values[i];
                return true;
            }
        }
        value = default(TValue);
        return false;
    }
}

public struct Id : IEquatable<Id>
{
    public int Number;

    public Id(int number)
    {
        Number = number;
    }

    public bool Equals(Id other)
    {
        return Number == other.Number;
    }
}

public static class Program
{
    private static T Identity<T>(T value)
    {
        return value;
    }

    private static void Swap<T>(ref T left, ref T right)
    {
        T temporary = left;
        left = right;
        right = temporary;
    }

    private static T Largest<T>(T[] values) where T : IComparable<T>
    {
        T best = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i].CompareTo(best) > 0) best = values[i];
        }
        return best;
    }

    private static T[] Repeat<T>(T value, int count)
    {
        T[] result = new T[count];
        for (int i = 0; i < count; i++) result[i] = value;
        return result;
    }

    private static bool IsDefault<T>(T value) where T : IEquatable<T>
    {
        return value.Equals(default(T));
    }

    private static Pair<T, T> Twice<T>(T value)
    {
        return new Pair<T, T>(value, value);
    }

    // Interface parameters: one copy of each method per concrete argument type, no interface casts.
    private static string Describe(IShape shape)
    {
        return shape.Name + " " + shape.Area();
    }

    private static int TotalArea(IShape first, IShape second)
    {
        return first.Area() + second.Area();
    }

    private static int ScaledArea<T>(T shape, int factor) where T : IShape, IScalable
    {
        shape.Scale(factor);
        return shape.Area();
    }

    private static void Grow(IScalable target)
    {
        target.Scale(10);
    }

    private static void GrowInPlace<T>(ref T target) where T : IScalable
    {
        target.Scale(10);
    }

    private static int Double(int value)
    {
        return value * 2;
    }

    private static string Text(int value)
    {
        return "#" + value;
    }

    public static void Main()
    {
        Console.WriteLine(Identity(42));
        Console.WriteLine(Identity("text"));
        Console.WriteLine(Identity(2.5));
        Console.WriteLine(Identity<long>(7) + 1);

        int a = 1, b = 2;
        Swap(ref a, ref b);
        Console.WriteLine(a * 10 + b);
        string x = "x", y = "y";
        Swap(ref x, ref y);
        Console.WriteLine(x + y);

        Console.WriteLine(Largest(new int[] { 3, 9, 4 }));
        Console.WriteLine(Largest(new string[] { "pear", "apple", "zebra", "mango" }));
        Console.WriteLine(Largest(new double[] { 0.5, -2.0 }));
        Console.WriteLine(Repeat("ab", 3).Length);
        Console.WriteLine(Repeat(7, 4)[3]);
        Console.WriteLine(IsDefault(0));
        Console.WriteLine(IsDefault(5));
        Console.WriteLine(IsDefault(new Id(0)));

        List<int> numbers = new List<int>();
        for (int i = 1; i <= 10; i++) numbers.Add(i * i);
        Console.WriteLine(numbers.Count);
        Console.WriteLine(numbers[9]);
        numbers[0] = 500;
        Console.WriteLine(numbers[0] + numbers[1]);
        Console.WriteLine(numbers.IndexOf(49));
        Console.WriteLine(numbers.IndexOf(50));

        List<string> names = new List<string>();
        names.Add("ada");
        names.Add("grace");
        names.Add("linus");
        Console.WriteLine(names[1]);
        Console.WriteLine(names.IndexOf("linus"));
        Console.WriteLine(names.Count);

        List<int> doubled = numbers.Map<int>(Double);
        Console.WriteLine(doubled[2]);
        List<string> texts = numbers.Map<string>(Text);
        Console.WriteLine(texts[3]);

        Pair<int, string> pair = new Pair<int, string>(1, "one");
        Console.WriteLine(pair.ToString());
        Console.WriteLine(pair.Swap().ToString());
        Console.WriteLine(pair.Swap().Swap().First);
        Console.WriteLine(Twice(3.5).ToString());
        Pair<Pair<int, int>, bool> nested = new Pair<Pair<int, int>, bool>(new Pair<int, int>(1, 2), true);
        nested.First.Second = 20;
        Console.WriteLine(nested.ToString());

        List<Pair<int, int>> pairs = new List<Pair<int, int>>();
        pairs.Add(new Pair<int, int>(1, 2));
        pairs.Add(new Pair<int, int>(3, 4));
        Console.WriteLine(pairs[1].First + pairs[0].Second);

        Node<int> ints = new Node<int>(1, new Node<int>(2, null));
        Node<string> strings = new Node<string>("a", null);
        Console.WriteLine(ints.Next.Value);
        Console.WriteLine(strings.Value);
        Console.WriteLine(Node<int>.Created);
        Console.WriteLine(Node<string>.Created);

        Cache<int, string> cache = new Cache<int, string>();
        cache.Set(1, "one");
        cache.Set(2, "two");
        cache.Set(1, "uno");
        string found;
        Console.WriteLine(cache.TryGet(1, out found));
        Console.WriteLine(found);
        Console.WriteLine(cache.TryGet(3, out found));
        Console.WriteLine(found == null);
        Cache<Id, int> ids = new Cache<Id, int>();
        ids.Set(new Id(7), 70);
        int number;
        Console.WriteLine(ids.TryGet(new Id(7), out number));
        Console.WriteLine(number);
        Cache<string, Id> byName = new Cache<string, Id>();
        byName.Set("seven", new Id(7));
        Id id;
        Console.WriteLine(byName.TryGet("seven", out id));
        Console.WriteLine(id.Number);

        Box box = new Box(3);
        Strip strip = new Strip(5);
        Console.WriteLine(Describe(box));
        Console.WriteLine(Describe(strip));
        Console.WriteLine(TotalArea(box, strip));
        Console.WriteLine(TotalArea(strip, strip));
        Console.WriteLine(ScaledArea(box, 2));
        Console.WriteLine(box.Area());
        Console.WriteLine(ScaledArea(strip, 2));
        Console.WriteLine(strip.Area());
        Grow(box);
        Console.WriteLine(box.Area());
        Grow(strip);
        Console.WriteLine(strip.Area());
        GrowInPlace(ref strip);
        Console.WriteLine(strip.Area());
        GrowInPlace(ref box);
        Console.WriteLine(box.Area());
    }
}
