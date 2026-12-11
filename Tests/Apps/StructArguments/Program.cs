using System;

// A struct argument is a copy of the caller's value: nothing the callee does to its parameter
// shows in the caller, and nothing that changes the caller's value after the argument was
// evaluated shows in the callee. A target that passes a struct without copying it where the
// callee only reads it (the JavaScript target) must not be told apart from one that copies.
public struct Pair
{
    public int A;
    public int B;

    public Pair(int a, int b)
    {
        A = a;
        B = b;
    }

    public int Sum() { return A + B; }

    public void Double()
    {
        A = A * 2;
        B = B * 2;
    }

    public static Pair operator +(Pair left, Pair right) { return new Pair(left.A + right.A, left.B + right.B); }
}

public struct Wide
{
    public Pair First;
    public Pair Second;
}

public sealed class Holder
{
    public Pair Value;
    public Pair Other;

    public Holder(Pair value)
    {
        // The parameter is read after the field was written.
        Value = value;
        Value.A = Value.A + value.A;
        Other = value;
    }

    // Stores into the object while it still reads its parameter.
    public int Move(Pair by)
    {
        Value = Value + by;
        Value = Value + by;
        return by.A * 100 + by.B;
    }
}

public static class Program
{
    private static Pair shared = new Pair(5, 6);

    private static void Show(string what, int value)
    {
        Console.WriteLine(what + ": " + value.ToString());
    }

    private static void Show(string what, Pair value)
    {
        Console.WriteLine(what + ": " + value.A.ToString() + " " + value.B.ToString());
    }

    // Only reads.
    private static int Sum(Pair pair) { return pair.A + pair.B; }

    private static int Sum(Pair left, Pair right) { return left.A + left.B + right.A + right.B; }

    private static int Weigh(Pair pair, int weight) { return pair.A * weight + pair.B; }

    // Changes its parameter.
    private static int Grow(Pair pair)
    {
        pair.A = pair.A + 100;
        pair.B++;
        return pair.A + pair.B;
    }

    private static int Replace(Pair pair)
    {
        pair = new Pair(7, 8);
        return pair.Sum();
    }

    private static int DoubleIt(Pair pair)
    {
        pair.Double();
        return pair.Sum();
    }

    private static int GrowInside(Wide wide)
    {
        wide.Second.B = wide.Second.B + 1000;
        return wide.First.A + wide.Second.B;
    }

    // Returns its parameter: the caller gets a value of its own.
    private static Pair Same(Pair pair) { return pair; }

    private static Pair Pick(Pair left, Pair right, bool first) { return first ? left : right; }

    private static Pair Second(Wide wide) { return wide.Second; }

    // Changes what the argument was taken from, and reads the parameter afterwards.
    private static int SetShared(Pair pair)
    {
        shared.A = 50;
        shared = new Pair(shared.A + 1, 60);
        return pair.A * 100 + pair.B;
    }

    private static int SetElement(Pair[] pairs, Pair pair)
    {
        pairs[0].A = 70;
        pairs[0] = new Pair(71, 72);
        return pair.A * 100 + pair.B;
    }

    private static int SetThrough(ref Pair target, Pair pair)
    {
        target.B = 80;
        target = new Pair(81, 82);
        return pair.A * 100 + pair.B;
    }

    private static int Change(ref Pair pair)
    {
        pair.A = pair.A + 1000;
        return 1;
    }

    private static int Take(Pair pair, int ignored) { return pair.A * 100 + pair.B; }

    // Only reads, and calls itself.
    private static int Depth(Pair pair, int levels)
    {
        if (levels == 0) return pair.A;
        return Depth(new Pair(pair.A + pair.B, pair.B), levels - 1) + Sum(pair);
    }

    private static object Box(Pair pair) { return pair; }

    private static Pair[] Keep(Pair pair) { return new Pair[] { pair, pair }; }

    public static void Main()
    {
        Pair value = new Pair(1, 2);
        Pair other = new Pair(3, 4);

        // Reading.
        Show("sum", Sum(value));
        Show("sum of two", Sum(value, other));
        Show("sum of one twice", Sum(value, value));
        Show("weigh", Weigh(value, 10));
        Show("depth", Depth(value, 3));

        // The callee changes its parameter.
        Show("grow", Grow(value));
        Show("after grow", value);
        Show("replace", Replace(value));
        Show("after replace", value);
        Show("double", DoubleIt(value));
        Show("after double", value);
        Wide wide = default;
        wide.First = value;
        wide.Second = other;
        Show("grow inside", GrowInside(wide));
        Show("after grow inside", wide.Second);

        // The callee returns its parameter.
        Pair same = Same(value);
        same.A = 9;
        Show("same", same);
        Show("after same", value);
        Pair picked = Pick(value, other, false);
        picked.B = 9;
        Show("picked", picked);
        Show("after pick", other);
        Pair second = Second(wide);
        second.A = 9;
        Show("second", second);
        Show("after second", wide.Second);

        // The callee changes what the argument came from.
        Show("set shared", SetShared(shared));
        Show("shared", shared);
        Pair[] pairs = new Pair[] { new Pair(11, 12), new Pair(13, 14) };
        Show("set element", SetElement(pairs, pairs[0]));
        Show("element", pairs[0]);
        Pair target = new Pair(21, 22);
        Show("set through", SetThrough(ref target, target));
        Show("target", target);
        Holder holder = new Holder(new Pair(31, 32));
        Show("move", holder.Move(holder.Value));
        Show("moved", holder.Value);
        Holder copy = new Holder(holder.Value);
        Show("copy", copy.Value);
        Show("copy other", copy.Other);

        // A later argument changes what an earlier one came from.
        Pair first = new Pair(41, 42);
        Show("change later", Take(first, Change(ref first)));
        Show("after change", first);
        int index = 0;
        Show("index later", Take(pairs[index], index++));
        Show("assign later", Take(first, (first = new Pair(43, 44)).A));
        Show("after assign", first);
        Show("field later", Take(first, first.B = 45));
        Show("double later", Sum(first, Same(first) + first));

        // The value is kept.
        object boxed = Box(first);
        Pair[] kept = Keep(first);
        first.A = 0;
        Show("boxed", (Pair)boxed);
        Show("kept", kept[0]);
        kept[0].A = 1;
        Show("kept twice", kept[1]);
    }
}