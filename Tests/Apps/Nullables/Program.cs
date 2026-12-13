using System;

// Nullable value types: "int?" is the value or null.

public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int Sum() { return X + Y; }

    public static Point operator +(Point a, Point b) { return new Point(a.X + b.X, a.Y + b.Y); }
    public static bool operator ==(Point a, Point b) { return a.X == b.X && a.Y == b.Y; }
    public static bool operator !=(Point a, Point b) { return !(a == b); }
    public override bool Equals(object other) { return other is Point && (Point)other == this; }
    public override int GetHashCode() { return X * 31 + Y; }
    public override string ToString() { return "(" + X + ", " + Y + ")"; }
}

public enum Color
{
    Red,
    Green,
    Blue
}

public sealed class Leaf
{
    public int Count;
    public int? Limit;
    public Leaf Next;
    public Point? Place;
    public string Name;

    public Leaf(int count) { Count = count; }

    public int Twice() { return Count * 2; }
    public int? Half() { return Count % 2 == 0 ? Count / 2 : (int?)null; }
}

public sealed class Holder<T>
{
    public T Value;
    public T[] Items = new T[3];

    public bool IsEmpty() { return Value == null; }
    public T First() { return Items[0]; }
}

public static class Program
{
    private static int? total;
    private static int calls;
    private static long? big = 5000000000L;

    private static string Show(int? value) { return value.HasValue ? value.Value.ToString() : "none"; }
    private static string ShowLong(long? value) { return value == null ? "none" : value.Value.ToString(); }
    private static string ShowDouble(double? value) { return value.HasValue ? value.Value.ToString() : "none"; }
    private static string ShowBool(bool? value) { return value == null ? "none" : value.Value ? "yes" : "no"; }

    private static int Next() { calls++; Console.WriteLine("  next " + calls); return calls; }
    private static int? Maybe(bool has) { calls++; Console.WriteLine("  maybe " + calls); return has ? calls : (int?)null; }
    private static int? Find(int[] values, int wanted)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == wanted) return i;
        }
        return null;
    }

    private static int Or(int? value, int otherwise = -1) { return value ?? otherwise; }
    private static int? Limit(int? value = null) { return value; }
    private static T Same<T>(T value) { return value; }
    private static bool IsNothing<T>(T value) { return value == null; }

    // A nullable type of a type parameter: one method for each value type it is used with.
    private static T? Pick<T>(bool has, T value) where T : struct { return has ? value : (T?)null; }
    private static T OrDefault<T>(T? value) where T : struct { return value ?? default(T); }
    private static T? First<T>(T[] values) where T : struct { return values.Length > 0 ? values[0] : (T?)null; }
    private static string Describe<T>(T? value) where T : struct { return value.HasValue ? value.Value.ToString() : "none"; }
    private static bool Same<T>(T? a, T? b) where T : struct { return a.HasValue == b.HasValue && (!a.HasValue || a.Value.Equals(b.Value)); }

    private static void Basics()
    {
        Console.WriteLine("-- basics");
        int? a = 5;
        int? b = null;
        int? c = new int?(7);
        int? d = new int?();
        int? e = default(int?);
        Console.WriteLine(Show(a) + " " + Show(b) + " " + Show(c) + " " + Show(d) + " " + Show(e));
        Console.WriteLine(a.HasValue + " " + b.HasValue + " " + (a != null) + " " + (b == null) + " " + (null == a));
        Console.WriteLine(a.Value + " " + a.GetValueOrDefault() + " " + b.GetValueOrDefault() + " " + b.GetValueOrDefault(9) + " " + a.GetValueOrDefault(9));
        b = a;
        a = 6;
        Console.WriteLine(Show(a) + " " + Show(b));
        b = null;
        Console.WriteLine(Show(b));
        int plain = (int)a;
        int viaValue = a.Value + 1;
        Console.WriteLine(plain + " " + viaValue);
    }

    private static void Conversions()
    {
        Console.WriteLine("-- conversions");
        int? a = 40;
        int? none = null;
        long? wide = a;
        long? wideNone = none;
        double? real = a;
        short small = 3;
        int? fromSmall = small;
        long? fromInt = 7;
        Console.WriteLine(ShowLong(wide) + " " + ShowLong(wideNone) + " " + ShowDouble(real) + " " + Show(fromSmall) + " " + ShowLong(fromInt));
        long back = (long)a;
        byte narrow = (byte)(int?)300;
        int? narrowed = (int?)wide;
        double? half = 2.5;
        int? cut = (int?)half;
        Console.WriteLine(back + " " + narrow + " " + Show(narrowed) + " " + Show(cut) + " " + ShowLong(big) + " " + ShowLong(big * 2));

        object boxed = a;
        object boxedNone = none;
        Console.WriteLine((boxed != null) + " " + (boxedNone == null) + " " + boxed + " " + (boxed is int) + " " + (boxed is int?) + " " + (boxed is long?));
        int? unboxed = (int?)boxed;
        int? unboxedNone = (int?)boxedNone;
        int direct = (int)boxed;
        Console.WriteLine(Show(unboxed) + " " + Show(unboxedNone) + " " + direct);
        object text = "text";
        int? asInt = boxed as int?;
        int? asNone = text as int?;
        long? asLong = boxed as long?;
        Console.WriteLine(Show(asInt) + " " + Show(asNone) + " " + ShowLong(asLong));
        Console.WriteLine((a is int) + " " + (none is int) + " " + (a is object));
    }

    private static void Operators()
    {
        Console.WriteLine("-- operators");
        int? a = 12;
        int? b = 5;
        int? none = null;
        int? nothing = null;
        Console.WriteLine(Show(a + b) + " " + Show(a - b) + " " + Show(a * b) + " " + Show(a / b) + " " + Show(a % b));
        Console.WriteLine(Show(a + 1) + " " + Show(1 + a) + " " + Show(a + none) + " " + Show(none + 1) + " " + Show(none * none));
        Console.WriteLine(Show(a << 2) + " " + Show(a >> 1) + " " + Show(a & b) + " " + Show(a | b) + " " + Show(a ^ b));
        Console.WriteLine(Show(-a) + " " + Show(~a) + " " + Show(+a) + " " + Show(-none));
        Console.WriteLine((a > b) + " " + (a < b) + " " + (a >= 12) + " " + (a <= none) + " " + (none < nothing) + " " + (none >= nothing) + " " + (none > 1));
        Console.WriteLine((a == b) + " " + (a != b) + " " + (a == 12) + " " + (12 == a) + " " + (a != 12) + " " + (a == none) + " " + (a != none));
        Console.WriteLine((none == nothing) + " " + (none != nothing) + " " + (none == null) + " " + (none != null) + " " + (none == 0) + " " + (none != 0));

        long? wide = 3000000000L;
        Console.WriteLine(ShowLong(wide + a) + " " + ShowLong(wide * 4) + " " + (wide > a) + " " + (wide == 3000000000L) + " " + ShowLong(wide - none));
        double? real = 1.5;
        Console.WriteLine(ShowDouble(real * a) + " " + ShowDouble(real + none) + " " + (real < 2) + " " + (real == 1.5));
        bool? yes = true;
        bool? unknown = null;
        Console.WriteLine(ShowBool(!yes) + " " + ShowBool(!unknown) + " " + (yes == true) + " " + (unknown == true) + " " + (unknown != false) + " " + ShowBool(yes ^ true));
        char? letter = 'x';
        Console.WriteLine(letter.Value + " " + (letter == 'x') + " " + Show(letter + 1));
        byte? tiny = 250;
        tiny += 10;
        Console.WriteLine(tiny.Value);
    }

    private static void Writes()
    {
        Console.WriteLine("-- writes");
        int? a = 1;
        int? none = null;
        a += 4;
        Console.WriteLine(Show(a));
        a *= 3;
        a -= none;
        Console.WriteLine(Show(a));
        a = 10;
        a++;
        ++a;
        Console.WriteLine(Show(a) + " " + Show(a++) + " " + Show(a) + " " + Show(++a) + " " + Show(a--) + " " + Show(--a));
        none++;
        none += 1;
        Console.WriteLine(Show(none) + " " + Show(none++));

        total = 3;
        total += 2;
        total++;
        Console.WriteLine(Show(total) + " " + Show(total += 4) + " " + Show(total--) + " " + Show(total));
        int?[] cells = new int?[3];
        cells[1] = 5;
        cells[1] += 1;
        cells[0]++;
        cells[2] = cells[1]++;
        Console.WriteLine(Show(cells[0]) + " " + Show(cells[1]) + " " + Show(cells[2]));
        Leaf leaf = new Leaf(1);
        leaf.Limit = 8;
        leaf.Limit <<= 1;
        leaf.Limit--;
        Console.WriteLine(Show(leaf.Limit));
    }

    private static void Coalesce()
    {
        Console.WriteLine("-- coalesce");
        int? a = 3;
        int? none = null;
        int? other = 8;
        Console.WriteLine((a ?? 0) + " " + (none ?? 0) + " " + Show(none ?? other) + " " + Show(a ?? other) + " " + Show(none ?? none) + " " + ((none ?? other) ?? 1));
        Console.WriteLine(((a + 1) ?? -1) + " " + ((none + 1) ?? -1) + " " + (Find(new int[] { 4, 5, 6 }, 6) ?? -1) + " " + (Find(new int[] { 4, 5, 6 }, 7) ?? -1));
        long widened = none ?? 5000000000L;
        long? wide = a ?? big;
        Console.WriteLine(widened + " " + ShowLong(wide));
        none ??= 4;
        a ??= 100;
        Console.WriteLine(Show(none) + " " + Show(a));
        int? fresh = null;
        int taken = fresh ??= 6;
        int again = fresh ??= 7;
        Console.WriteLine(taken + " " + again + " " + Show(fresh));
        total = null;
        total ??= 11;
        total ??= 12;
        Console.WriteLine(Show(total) + " " + Or(null) + " " + Or(2) + " " + Or(null, 5) + " " + Show(Limit()) + " " + Show(Limit(3)));
        try
        {
            int? missing = null;
            int value = missing ?? throw new Exception("no value");
            Console.WriteLine(value);
        }
        catch (Exception exception)
        {
            Console.WriteLine("caught " + exception.Message);
        }
    }

    private static void Members()
    {
        Console.WriteLine("-- members");
        Leaf leaf = new Leaf(4);
        Leaf nothing = null;
        leaf.Next = new Leaf(7);
        leaf.Name = "leaf";

        var count = leaf?.Count;
        var missing = nothing?.Count;
        int? twice = leaf?.Twice();
        int? deep = leaf?.Next?.Count;
        int? deeper = leaf?.Next?.Next?.Count;
        int? length = leaf?.Name?.Length;
        int? noLength = leaf.Next?.Name?.Length;
        Console.WriteLine(Show(count) + " " + Show(missing) + " " + Show(twice) + " " + Show(deep) + " " + Show(deeper) + " " + Show(length) + " " + Show(noLength));
        Console.WriteLine((leaf?.Count == 4) + " " + (nothing?.Count == 4) + " " + (nothing?.Count == null) + " " + (leaf?.Count > 3) + " " + (nothing?.Count > 3));
        Console.WriteLine((leaf?.Count ?? -1) + " " + (nothing?.Count ?? -1) + " " + (leaf?.Next?.Twice() ?? -1) + " " + (nothing?.Next?.Twice() ?? -1));

        // A member that is nullable itself.
        leaf.Limit = 9;
        Console.WriteLine(Show(leaf?.Limit) + " " + Show(leaf.Next?.Limit) + " " + Show(nothing?.Limit) + " " + (leaf?.Limit ?? -1) + " " + (leaf.Next?.Limit ?? -1) + " " + (nothing?.Limit ?? -1));
        Console.WriteLine(Show(leaf?.Half()) + " " + Show(leaf.Next?.Half()) + " " + Show(nothing?.Half()));

        // A receiver that is a nullable value.
        Point? place = new Point(2, 3);
        Point? nowhere = null;
        Console.WriteLine(Show(place?.X) + " " + Show(nowhere?.X) + " " + Show(place?.Sum()) + " " + (nowhere?.Sum() ?? -1) + " " + place?.ToString() + "|" + nowhere?.ToString() + "|");
        leaf.Place = place;
        Console.WriteLine(Show(leaf.Place?.Y) + " " + Show(leaf.Next.Place?.Y) + " " + Show(leaf?.Place?.Y) + " " + Show(nothing?.Place?.Y));
        int? limit = leaf.Limit;
        Console.WriteLine(limit?.ToString() + "|" + nothing?.Limit?.ToString() + "|" + limit?.CompareTo(3));
    }

    private static void Kinds()
    {
        Console.WriteLine("-- kinds");
        Point? place = new Point(1, 2);
        Point? nowhere = null;
        Point? nobody = null;
        Point? sum = place + place;
        Point? noSum = place + nowhere;
        Console.WriteLine(place.Value.X + " " + place.HasValue + " " + nowhere.HasValue + " " + sum.Value + " " + noSum.HasValue);
        Console.WriteLine((place == sum) + " " + (place != sum) + " " + (place == new Point(1, 2)) + " " + (nowhere == null) + " " + (place == nowhere) + " " + (nowhere == nobody));
        Point copy = place.Value;
        copy.X = 50;
        Console.WriteLine(place.Value.X + " " + copy.X + " " + place.GetValueOrDefault().Y + " " + nowhere.GetValueOrDefault().Y);

        Color? color = Color.Green;
        Color? noColor = null;
        Console.WriteLine((color == Color.Green) + " " + (color != Color.Blue) + " " + (noColor == Color.Red) + " " + (int)color.Value + " " + (int)(noColor ?? Color.Blue) + " " + (color > Color.Red));

        double? real = 2.5;
        float? single = 1.25f;
        long? wide = -9000000000L;
        ulong? huge = 18000000000000000000UL;
        Console.WriteLine(ShowDouble(real) + " " + single.Value + " " + ShowLong(wide) + " " + huge.Value + " " + ShowDouble(real + single) + " " + (huge > 1UL));
    }

    private static void Text()
    {
        Console.WriteLine("-- text");
        int? a = 42;
        int? none = null;
        Point? place = new Point(3, 4);
        Point? nowhere = null;
        Console.WriteLine(a.ToString() + "|" + none.ToString() + "|" + place.ToString() + "|" + nowhere.ToString() + "|");
        Console.WriteLine("a=" + a + " none=" + none + " place=" + place + " nowhere=" + nowhere + ".");
        Console.WriteLine($"a={a} none={none} sum={a + 1} missing={none + 1}.");
        Console.WriteLine(a);
        Console.WriteLine(none);
        Console.WriteLine(a.Equals(42) + " " + a.Equals(43) + " " + a.Equals(null) + " " + none.Equals(null) + " " + none.Equals(0) + " " + a.Equals(none) + " " + a.Equals((int?)42));
        Console.WriteLine((a.GetHashCode() == 42.GetHashCode()) + " " + none.GetHashCode() + " " + place.Equals(new Point(3, 4)) + " " + (place.GetHashCode() == new Point(3, 4).GetHashCode()));
        object boxed = a;
        Console.WriteLine(boxed.Equals(42) + " " + object.Equals(boxed, a) + " " + object.Equals(none, null));
    }

    private static void Places()
    {
        Console.WriteLine("-- places");
        int?[] values = new int?[] { 1, null, 3 };
        int count = 0;
        int sum = 0;
        foreach (int? value in values)
        {
            if (value.HasValue) sum += value.Value;
            else count++;
        }
        Console.WriteLine(sum + " " + count + " " + values.Length + " " + Show(values[1]) + " " + Show(values[2]));
        int[] plain = new int[] { 4, 5 };
        foreach (int? value in plain) sum += value ?? 0;
        foreach (long? value in plain) sum += (int)(value ?? 0);
        Console.WriteLine(sum);


        var holder = new Holder<int?>();
        Console.WriteLine(holder.IsEmpty() + " " + Show(holder.First()));
        holder.Value = 3;
        holder.Items[0] = holder.Value + 1;
        Console.WriteLine(holder.IsEmpty() + " " + Show(holder.First()) + " " + Show(Same<int?>(8)) + " " + Show(Same<int?>(null)) + " " + IsNothing<int?>(null) + " " + IsNothing<int?>(1));

        Console.WriteLine(Describe(Pick(true, 5)) + " " + Describe(Pick(false, 5)) + " " + Describe(Pick(true, 2.5)) + " " + (int)OrDefault(Pick(true, Color.Green)) + " " + (int)OrDefault(Pick(false, Color.Blue)) + " " + Describe(Pick(false, new Point(1, 2))));
        Console.WriteLine(OrDefault(Pick(true, 7L)) + " " + OrDefault(Pick(false, 7L)) + " " + OrDefault(Pick(false, true)) + " " + OrDefault(Pick(true, new Point(3, 4))).X + " " + OrDefault<Point>(null).Y);
        Console.WriteLine(Describe(First(plain)) + " " + Describe(First(new int[0])) + " " + Describe(First(new char[] { 'x' })) + " " + Same<int>(4, 4) + " " + Same<int>(4, null) + " " + Same<int>(null, null) + " " + Same(Pick(true, 'a'), Pick(true, 'b')));

        (int? number, string name) pair = (null, "pair");
        (int? number, string name) full = (5, "pair");
        Console.WriteLine(Show(pair.number) + " " + Show(full.number) + " " + (pair == full) + " " + (pair != full) + " " + (pair == ((int?)null, "pair")) + " " + (full == (5, "pair")));
        (long?, int) widened = ((int?)3, 4);
        var (first, second) = full;
        Console.WriteLine(ShowLong(widened.Item1) + " " + Show(first) + " " + second);

        // A deconstruction converts each element to its target: to a nullable type, and out of one.
        (int, int) plainPair = (6, 7);
        long? wide;
        int? same;
        (wide, same) = plainPair;
        Console.WriteLine(ShowLong(wide) + " " + Show(same));
        (wide, same) = (8, null);
        Console.WriteLine(ShowLong(wide) + " " + Show(same));
        (int?, int) mixed = (5, 6);
        (wide, holder.Items[1]) = mixed;
        object kept;
        string name;
        (kept, name) = full;
        Console.WriteLine(ShowLong(wide) + " " + Show(holder.Items[1]) + " " + kept + " " + name);
        var both = ((wide, same) = (same, 9));
        Console.WriteLine(ShowLong(both.Item1) + " " + Show(both.Item2) + " " + ShowLong(wide) + " " + Show(same));
        (int?, long)[] pairs = new (int?, long)[] { (1, 2), (null, 4) };
        foreach ((long? left, long right) in pairs) Console.WriteLine(ShowLong(left) + " " + right);
    }

    private static void Order()
    {
        Console.WriteLine("-- order");
        calls = 0;
        Console.WriteLine(Show(Maybe(true) + Next()));
        Console.WriteLine(Show(Maybe(false) + Next()));
        Console.WriteLine(Show(Next() + Maybe(false)));
        Console.WriteLine(Maybe(false) == Maybe(false));
        Console.WriteLine(Maybe(true) < Maybe(true));
        Console.WriteLine(Maybe(false) ?? Next());
        Console.WriteLine(Maybe(true) ?? Next());
        Console.WriteLine(Maybe(false).GetValueOrDefault(Next()));
        int?[] cells = new int?[4];
        cells[Next() - 16] = Maybe(true);
        cells[Next() - 17] += Next();
        cells[Next() - 20] += Next();
        Console.WriteLine(Show(cells[0]) + " " + Show(cells[1]) + " " + Show(cells[2]) + " " + calls);
    }

    public static void Main()
    {
        Basics();
        Conversions();
        Operators();
        Writes();
        Coalesce();
        Members();
        Kinds();
        Text();
        Places();
        Order();
    }
}
