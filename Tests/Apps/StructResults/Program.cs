using System;

// A struct result is a value of its own: the function that makes it, or the constructor, cannot
// be seen writing it. The value it is assigned to is the old one for as long as any code of the
// function runs, stays the old one when the function fails, and a value a function still needs
// is not changed by the same function running again inside it. A target that writes a result
// straight into the place it is assigned to, and reuses the objects of its temporaries and
// locals (the JavaScript target), must not be told apart from one that copies.
public struct Pair
{
    public int A;
    public int B;

    public Pair(int a, int b)
    {
        A = a;
        B = b;
    }

    public Pair Swapped() { return new Pair(B, A); }

    public Pair Plus(Pair other) { return new Pair(A + other.A, B + other.B); }

    public int Code() { return A * 1000 + B; }

    public static Pair operator +(Pair left, Pair right) { return new Pair(left.A + right.A, left.B + right.B); }
}

public struct Wide
{
    public Pair First;
    public Pair Second;
}

// Constructors that do not store every field themselves.
public struct Partial
{
    public int X;
    public int Y;
    public Pair P;

    public Partial(int x)
    {
        X = x;
        Y = 0;
        P = default(Pair);
        P.B = x;
    }

    public Partial(int x, int y) : this(x)
    {
        Y = y;
    }

    public Partial(Pair p)
    {
        this = default(Partial);
        P = p;
    }
}

// A constructor that reads the value it is about to replace, and can fail after its first store.
public struct Risky
{
    public int First;
    public int Second;

    public Risky(int first, int second)
    {
        First = first;
        if (second < 0) throw new InvalidOperationException("negative");
        Second = second + Program.Observed.First;
    }
}

// The static constructor runs at the first use of the type, after what stands to its left.
public struct Lazy
{
    public int V;

    private static int seed;

    static Lazy()
    {
        Console.WriteLine("  Lazy static constructor");
        seed = 40;
    }

    public Lazy(int v)
    {
        V = v + seed;
    }

    public static Lazy Make(int v) { return new Lazy(v); }
}

public delegate Pair Maker(int n);

public abstract class Shape
{
    public abstract Pair Size(int depth);
}

public sealed class Box : Shape
{
    public Shape Inner;

    public override Pair Size(int depth)
    {
        Pair own = new Pair(depth, 1);
        if (Inner == null) return own;
        return own + Inner.Size(depth + 1);
    }
}

public sealed class Dot : Shape
{
    public override Pair Size(int depth) { return new Pair(depth, 100); }
}

public sealed class Holder
{
    public Pair Value;
    public Wide Both;
    private Pair[] items = new Pair[3];

    public Pair Twice { get { return Value + Value; } }

    public Pair this[int index]
    {
        get { return items[index]; }
        set { items[index] = value; }
    }

    public Pair Make(int n) { return new Pair(n + Value.A, n + Value.B); }

    public Holder Named(string name)
    {
        Console.WriteLine("  " + name);
        return this;
    }
}

public sealed class Scope : IDisposable
{
    public void Dispose()
    {
        Program.Shared.A += 1;
    }
}

public static class Program
{
    public static Pair Shared = new Pair(5, 6);
    public static Pair Other = new Pair(70, 80);
    public static Risky Observed;
    private static Pair[] array = new Pair[4];
    private static Maker maker;
    private static int finished;

    private static void Show(string label, Pair value)
    {
        Console.WriteLine(label + ": " + value.A + ", " + value.B);
    }

    private static void Show(string label, Risky value)
    {
        Console.WriteLine(label + ": " + value.First + ", " + value.Second);
    }

    private static void Show(string label, Partial value)
    {
        Console.WriteLine(label + ": " + value.X + ", " + value.Y + ", " + value.P.A + ", " + value.P.B);
    }

    // ---- The function runs again before it has returned --------------------------------------

    // A result is needed across the second call.
    private static Pair Fib(int n)
    {
        if (n < 2) return new Pair(n, 1);
        return Fib(n - 1) + Fib(n - 2);
    }

    // Locals that are only written by the call that runs the function again.
    private static Pair Below(int n)
    {
        if (n == 0) return new Pair(1, 2);
        Pair below = Below(n - 1);
        Pair twice = below + below;
        return twice.Swapped();
    }

    // A local that is needed across the call.
    private static Pair Kept(int n)
    {
        Pair mine = new Pair(n, n * 2);
        if (n > 0)
        {
            Pair below = Kept(n - 1);
            mine = mine + below;
        }
        return mine;
    }

    // The same in a loop: one local is new in every round, the other is kept across the rounds.
    private static Pair Rounds(int n)
    {
        Pair total = new Pair(0, 0);
        for (int i = 0; i < n; i++)
        {
            Pair round = Rounds(i);
            round.A += 1;
            total = total + round;
        }
        total.B += 1;
        return total;
    }

    private static Pair Even(int n)
    {
        if (n == 0) return new Pair(0, 0);
        Pair below = Odd(n - 1);
        return below + new Pair(1, 0);
    }

    private static Pair Odd(int n)
    {
        Pair before = new Pair(n, n);
        Pair below = Even(n - 1);
        return below + before;
    }

    private static Pair ViaDelegate(int n)
    {
        if (n == 0) return new Pair(7, 7);
        Pair here = new Pair(n, 0);
        return here + maker(n - 1);
    }

    // A parameter the function changes, passed on to itself.
    private static Pair Down(Pair value, int n)
    {
        if (n == 0) return value;
        value.A += n;
        Pair below = Down(value, n - 1);
        value.B += below.A;
        return value;
    }

    private static (int Min, int Max) Range(int[] values, int from, int to)
    {
        if (to - from == 1) return (values[from], values[from]);
        int middle = (from + to) / 2;
        (int lowMin, int lowMax) = Range(values, from, middle);
        var high = Range(values, middle, to);
        return (lowMin < high.Min ? lowMin : high.Min, lowMax > high.Max ? lowMax : high.Max);
    }

    // The result of the call that runs the function again goes into the local the tuple is made from.
    private static (int, int) Twist(int n)
    {
        (int, int) value = (n, n + 1);
        if (n > 0) value = Twist(n - 1);
        return (value.Item2, value.Item1 + n);
    }

    // A value of a tuple literal runs the function again.
    private static (int Depth, int Sum) Deep(int n)
    {
        if (n == 0) return (0, 0);
        return (Deep(n - 1).Depth + 1, n + Deep(n - 1).Sum);
    }

    // A local function that runs again inside itself, and a struct it shares with the function around it.
    private static Pair WithLocalFunction(int n)
    {
        Pair seen = new Pair(n, 0);
        Pair Step(int k)
        {
            if (k == 0) return seen;
            Pair below = Step(k - 1);
            seen.B += 1;
            return below + new Pair(k, seen.B);
        }
        Pair result = Step(n);
        return result + seen;
    }

    // A result with a try statement, in a function that runs again inside itself.
    private static Pair Guarded(int n)
    {
        try
        {
            if (n == 0) return new Pair(1, 1);
            Pair below = Guarded(n - 1);
            return below + new Pair(n, 0);
        }
        finally
        {
            finished++;
        }
    }

    // The call that runs the function again fails: the local is what it was.
    private static Pair Caught(int n)
    {
        Pair value = new Pair(n, n);
        if (n == 0) throw new InvalidOperationException("bottom");
        try
        {
            value = Caught(n - 1);
        }
        catch (InvalidOperationException)
        {
            return value + new Pair(100, 100);
        }
        return value;
    }

    // ---- The result is assigned to what the function reads ------------------------------------

    private static Pair Identity(Pair value) { return value; }

    private static Pair Rotate(Pair value)
    {
        Pair result;
        result.A = value.B;
        result.B = value.A;
        return result;
    }

    private static Pair Grow(Pair value, int by)
    {
        value.A += by;
        value.B += by;
        return value;
    }

    private static Pair FromShared() { return new Pair(Shared.B, Shared.A); }

    private static Pair Chain() { return FromShared(); }

    private static Pair Choose(bool first) { return first ? Shared : Other; }

    private static Pair Nothing() { return default(Pair); }

    private static Wide Empty() { return new Wide(); }

    private static Pair SharedTwice()
    {
        // The result is made from the static before and after another function changed it.
        Pair before = Shared;
        Touch();
        return before + Shared;
    }

    private static void Touch()
    {
        Shared.A += 100;
    }

    private static T Pick<T>(T first, T second, bool takeFirst) { return takeFirst ? first : second; }

    private static (int, int) Flip((int, int) value) { return (value.Item2, value.Item1); }

    private static int Fail(string message)
    {
        throw new InvalidOperationException(message);
    }

    // ---- The function fails, or has a finally block -------------------------------------------

    private static Pair Fails(int n)
    {
        Pair result = new Pair(n, n);
        if (n > 5) throw new InvalidOperationException("too big");
        return result;
    }

    private static Pair FailsInside(int n) { return Fails(n); }

    private static Pair Finally(Pair value)
    {
        Pair result = value;
        try
        {
            result.A += 10;
            return result;
        }
        finally
        {
            // After the result was taken: neither store is in it.
            result.A = -1;
            Shared.B += 1000;
        }
    }

    private static Pair InUsing()
    {
        using (Scope scope = new Scope())
        {
            return Shared;
        }
    }

    private static int Exclusive(int n)
    {
        Risky local = new Risky(1, 1);
        local = new Risky(n, n - 5);
        return local.First * 100 + local.Second;
    }

    private static void LocalInTry()
    {
        Risky local = new Risky(3, 4);
        try
        {
            local = new Risky(9, -1);
        }
        catch (InvalidOperationException)
        {
            Show("local after a failed constructor", local);
        }
        local = new Risky(local.Second, local.First);
        Show("local from itself", local);
    }

    // ---- What is evaluated when ---------------------------------------------------------------

    private static int Note(string what, int value)
    {
        Console.WriteLine("  " + what);
        return value;
    }

    private static Pair[] Elements(string what)
    {
        Console.WriteLine("  " + what);
        return array;
    }

    private static Maker Delegate(string what)
    {
        Console.WriteLine("  " + what);
        return maker;
    }

    private static Lazy[] Slots(string what, Lazy[] slots)
    {
        Console.WriteLine("  " + what);
        return slots;
    }

    private static Pair Made(string what, int value)
    {
        Console.WriteLine("  " + what);
        return new Pair(value, value + 1);
    }

    private static void Fill(out Pair result, int n)
    {
        result = new Pair(n, n + 1);
    }

    private static void Bump(ref Pair value)
    {
        value = value + new Pair(1, 1);
        value = value.Swapped();
    }

    public static void Main()
    {
        // The function runs again before it has returned.
        Show("Fib", Fib(15));
        Show("Below", Below(6));
        Show("Kept", Kept(6));
        Show("Rounds", Rounds(6));
        Show("Even", Even(8));
        maker = ViaDelegate;
        Show("ViaDelegate", ViaDelegate(5));
        Box outer = new Box();
        Box inner = new Box();
        outer.Inner = inner;
        inner.Inner = new Dot();
        Show("Size", outer.Size(1));
        Show("Down", Down(new Pair(1, 1), 4));
        int[] values = new int[] { 5, 3, 9, -2, 7, 11, 0 };
        (int min, int max) = Range(values, 0, values.Length);
        Console.WriteLine("Range: " + min + ", " + max);
        (int, int) twisted = Twist(5);
        Console.WriteLine("Twist: " + twisted.Item1 + ", " + twisted.Item2);
        var deep = Deep(6);
        Console.WriteLine("Deep: " + deep.Depth + ", " + deep.Sum);
        Show("WithLocalFunction", WithLocalFunction(4));
        Show("Guarded", Guarded(4));
        Console.WriteLine("finished: " + finished);
        Show("Caught", Caught(3));

        // The result is assigned to what the function reads.
        Pair p = new Pair(1, 2);
        p = p.Swapped();
        Show("p = p.Swapped()", p);
        p = Identity(p);
        Show("p = Identity(p)", p);
        p = Rotate(p);
        Show("p = Rotate(p)", p);
        p = new Pair(p.B, p.A);
        Show("p = new Pair(p.B, p.A)", p);
        p = p + p;
        Show("p = p + p", p);
        p = p.Plus(p).Plus(p);
        Show("p = p.Plus(p).Plus(p)", p);
        Pair q = Grow(p, 1);
        Show("q = Grow(p, 1)", q);
        Show("p", p);
        p = Grow(p, 1);
        Show("p = Grow(p, 1)", p);
        q = Grow(Grow(p, 1), 2) + Grow(p, 3);
        Show("q = Grow(Grow(p, 1), 2) + Grow(p, 3)", q);
        q = Grow(q.A > 0 ? p : q, 5);
        Show("q = Grow(q.A > 0 ? p : q, 5)", q);
        p += q;
        Show("p += q", p);
        (p, q) = (q, p);
        Show("swapped p", p);
        Show("swapped q", q);
        (Pair, Pair) both = (p, q);
        both = (both.Item2, both.Item1);
        Show("both.Item1", both.Item1);
        Show("both.Item2", both.Item2);
        p = Pick(p, q, false);
        Show("p = Pick(p, q, false)", p);

        // A tuple literal is made of values that were all evaluated before it is stored.
        (int, int) t = (1, 2);
        t = (t.Item2, t.Item1);
        Console.WriteLine("t = (t.Item2, t.Item1): " + t.Item1 + ", " + t.Item2);
        t = Flip(t);
        Console.WriteLine("t = Flip(t): " + t.Item1 + ", " + t.Item2);
        int k = 1;
        (int, int, int) counted = (k, ++k, k);
        Console.WriteLine("(k, ++k, k): " + counted.Item1 + ", " + counted.Item2 + ", " + counted.Item3);
        counted = (counted.Item3 + k, k = 7, counted.Item1 + k);
        Console.WriteLine("counted: " + counted.Item1 + ", " + counted.Item2 + ", " + counted.Item3);
        try
        {
            t = (9, Fail("no second value"));
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("failed: " + exception.Message);
        }
        Console.WriteLine("t after a failed value: " + t.Item1 + ", " + t.Item2);
        (string Name, object Tag, int Count)[] named = new (string Name, object Tag, int Count)[2];
        named[1] = ("one", named, 1);
        named[0] = (named[1].Name + "!", null, named[1].Count + 1);
        Console.WriteLine("named: " + named[0].Name + ", " + (named[0].Tag == null) + ", " + named[0].Count + ", " + named[1].Name + ", " + (named[1].Tag == named));

        Shared = FromShared();
        Show("Shared = FromShared()", Shared);
        Shared = Chain();
        Show("Shared = Chain()", Shared);
        Shared = Choose(false);
        Show("Shared = Choose(false)", Shared);
        Shared = Choose(true);
        Show("Shared = Choose(true)", Shared);
        Shared = SharedTwice();
        Show("Shared = SharedTwice()", Shared);
        Other = Nothing();
        Show("Other = Nothing()", Other);

        Holder holder = new Holder();
        holder.Value = new Pair(3, 4);
        holder.Value = holder.Value.Swapped();
        Show("holder.Value", holder.Value);
        holder.Value = holder.Twice;
        Show("holder.Value = holder.Twice", holder.Value);
        holder[1] = holder.Make(1);
        holder[2] = holder[1] + holder.Twice;
        Show("holder[2]", holder[2]);
        holder.Both.First = holder.Value;
        holder.Both.Second = holder.Both.First.Swapped();
        holder.Both.First = holder.Both.First + holder.Both.Second;
        Show("holder.Both.First", holder.Both.First);
        Show("holder.Both.Second", holder.Both.Second);
        Wide wide = holder.Both;
        holder.Both = Empty();
        Show("wide.First", wide.First);
        Show("holder.Both.First after Empty()", holder.Both.First);
        Maker bound = holder.Make;
        array[0] = bound(10);
        array[1] = array[0] + array[1];
        array[1] = array[1] + array[0];
        Show("array[1]", array[1]);
        Console.WriteLine("Made(3).A: " + Made("made", 3).A);
        Console.WriteLine("chain: " + Made("first", 1).Plus(Made("second", 2)).Swapped().Code());

        Pair filled;
        Fill(out filled, 20);
        Bump(ref filled);
        Bump(ref array[1]);
        Show("filled", filled);
        Show("array[1] after Bump", array[1]);

        // Values that are kept are their own.
        object boxed = p.Swapped();
        Pair[] made = new Pair[] { p + p, Made("element", 8), p };
        p = new Pair(0, 0);
        Show("boxed", (Pair)boxed);
        Show("made[0]", made[0]);
        Show("made[1]", made[1]);
        Show("made[2]", made[2]);
        Pair sum = new Pair(0, 0);
        for (int i = 0; i < 5; i++) sum = sum + Grow(made[1], i) + Grow(made[2], i * 2);
        Show("sum", sum);

        // Constructors that do not store every field.
        Partial partial = new Partial(new Pair(8, 9));
        Show("Partial(Pair)", partial);
        partial = new Partial(4);
        Show("Partial(4)", partial);
        partial = new Partial(5, 6);
        Show("Partial(5, 6)", partial);
        Partial[] partials = new Partial[2];
        partials[1] = new Partial(new Pair(1, 2));
        partials[1] = new Partial(7);
        Show("partials[1]", partials[1]);
        partials[1] = new Partial();
        Show("partials[1] = new Partial()", partials[1]);

        // A constructor that sees the value it replaces, and one that fails.
        Observed = new Risky(1, 2);
        Show("Observed", Observed);
        Observed = new Risky(10, 20);
        Show("Observed again", Observed);
        try
        {
            Observed = new Risky(7, -1);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("failed: " + exception.Message);
        }
        Show("Observed after a failed constructor", Observed);
        LocalInTry();
        try
        {
            Console.WriteLine("Exclusive: " + Exclusive(3));
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("failed: " + exception.Message);
        }
        Console.WriteLine("Exclusive: " + Exclusive(8));

        // The function fails, or has a finally block.
        Shared = new Pair(5, 6);
        try
        {
            Shared = Fails(9);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("failed: " + exception.Message);
        }
        Show("Shared after Fails", Shared);
        try
        {
            array[2] = FailsInside(4);
            array[2] = FailsInside(8);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("failed: " + exception.Message);
        }
        Show("array[2] after FailsInside", array[2]);
        Shared = Finally(Shared);
        Show("Shared = Finally(Shared)", Shared);
        Pair kept = Finally(Shared);
        Show("kept = Finally(Shared)", kept);
        Show("Shared", Shared);
        Shared = InUsing();
        Show("Shared = InUsing()", Shared);
        kept = InUsing();
        Show("kept = InUsing()", kept);
        Show("Shared", Shared);

        // What is evaluated when.
        Console.WriteLine("element = call:");
        Elements("array")[Note("index", 3)] = Made("value", 30);
        Show("array[3]", array[3]);
        Console.WriteLine("field = call on an object:");
        holder.Named("target").Value = holder.Named("receiver").Make(Note("argument", 1));
        Show("holder.Value", holder.Value);
        Console.WriteLine("element = one of two:");
        Elements("array")[Note("index", 3)] = Note("condition", 1) == 1 ? Made("yes", 40) : Made("no", 50);
        Show("array[3]", array[3]);
        Console.WriteLine("element = delegate call:");
        Elements("array")[Note("index", 3)] = Delegate("delegate")(Note("argument", 2));
        Show("array[3]", array[3]);
        Console.WriteLine("element = constructor:");
        Elements("array")[Note("index", 3)] = new Pair(Note("first", 1), Note("second", 2));
        Show("array[3]", array[3]);
        Console.WriteLine("element = static method of a type that was not used:");
        Lazy[] slots = new Lazy[2];
        Slots("slots", slots)[Note("index", 1)] = Lazy.Make(2);
        Console.WriteLine("slots[1].V: " + slots[1].V);
    }
}
