using System;

// A struct argument is a copy of the caller's value, whatever the callee and the caller do
// with the two afterwards. A target that passes the caller's own value where it can (the
// JavaScript and the Python targets, for a callee that only reads) must not be told apart
// from one that copies. Three kinds of program could tell:
//
//   - The callee, or something it calls, changes what the argument was taken from by another
//     path (an object it also has, a static, an array, a ref, a method, a delegate, a Dispose,
//     a static constructor) and then reads its parameter: it must read the value of the call.
//   - The callee only reads its parameter, but copies it, keeps it or gives it back: every
//     such copy is a value of its own.
//   - A struct is the argument of a method or a constructor that changes the struct itself.
//
// Apps/StructArguments has the plain cases; this program has every path.
public struct Vec
{
    public int X;
    public int Y;

    public Vec(int x, int y)
    {
        X = x;
        Y = y;
    }

    // Reads another value of its own type, which was this one.
    public Vec(Vec other, int add)
    {
        X = other.Y + add;
        Y = other.X + add;
    }

    // Changes itself while it reads its parameter.
    public void Absorb(Vec other)
    {
        X = X + other.X;
        Y = Y + other.X;
    }

    public int Code() { return X * 1000 + Y; }

    public Vec Self() { return this; }

    public override string ToString() { return X.ToString() + "," + Y.ToString(); }

    public static Vec operator +(Vec left, Vec right) { return new Vec(left.X + right.X, left.Y + right.Y); }
}

public struct Seg
{
    public Vec A;
    public Vec B;

    public Seg(Vec a, Vec b)
    {
        A = a;
        B = b;
    }

    public void Turn(Seg from)
    {
        A = from.B;
        B = from.A;
    }
}

public struct Wrap
{
    public Vec Inner;
    public int Count;

    public Wrap(Vec inner)
    {
        Inner = inner;
        Inner.X = Inner.X + 1;
        Count = inner.X;
    }
}

public delegate void Change();

public interface IMover
{
    void Move();
}

public class Box : IMover
{
    public Vec Value;
    public Vec Other;
    public Seg Line;
    public (int, int) Pair;

    public Box(int x, int y)
    {
        Value = new Vec(x, y);
        Other = new Vec(x + 1, y + 1);
        Line = new Seg(new Vec(x + 2, y + 2), new Vec(x + 3, y + 3));
        Pair = (x + 4, y + 4);
    }

    // Reads another box's value after it changed that box.
    public Box(Box from, Vec value)
    {
        from.Value.X = 500;
        from.Value = new Vec(501, 502);
        Value = value;
        Other = value;
        Other.Y = Other.Y + value.Y;
    }

    public void Bump()
    {
        Value.X = Value.X + 100;
        Value = new Vec(Value.X + 1, Value.Y + 1);
    }

    public int BumpAndCount()
    {
        Bump();
        return 7;
    }

    public virtual void Move() { Bump(); }

    public void Set(Vec value)
    {
        Other = default;
        Value = value;
    }

    public int Take(Vec value)
    {
        Value.Y = 900;
        Value = new Vec(901, 902);
        return value.Code();
    }
}

public sealed class Far : Box
{
    public Far(int x, int y) : base(x, y)
    {
    }

    public override void Move()
    {
        Value = new Vec(-1, -2);
        Program.shared = new Vec(-3, -4);
    }
}

public struct Slide : IMover
{
    public Box On;

    public void Move() { On.Value = new Vec(On.Value.X + 10, On.Value.Y + 10); }
}

public sealed class Resetter : IDisposable
{
    public void Dispose() { Program.shared = new Vec(610, 620); }
}

public struct ResetterValue : IDisposable
{
    public void Dispose() { Program.shared = new Vec(630, 640); }
}

public static class Late
{
    public static int Count;

    static Late()
    {
        Count = 3;
        Program.shared = new Vec(710, 720);
    }
}

public class LateObject
{
    public int Number = 4;

    static LateObject()
    {
        Program.shared = new Vec(730, 740);
    }
}

public class LateEmpty
{
    static LateEmpty()
    {
        Program.shared = new Vec(750, 760);
    }
}

public struct LateValue
{
    public int Number;

    static LateValue()
    {
        Program.shared = new Vec(770, 780);
    }

    public int Read(Vec value) { return value.Code() + Number; }
}

public sealed class Teller
{
    public override string ToString()
    {
        Program.shared = new Vec(810, 820);
        return "teller";
    }
}

public static class Program
{
    public static Vec shared = new Vec(1, 2);
    private static Vec[] table = new Vec[] { new Vec(11, 12), new Vec(13, 14), new Vec(15, 16) };
    private static Box held = new Box(21, 22);
    private static readonly object gate = new object();

    private static void Show(string what, int value)
    {
        Console.WriteLine(what + ": " + value.ToString());
    }

    private static void Show(string what, Vec value)
    {
        Console.WriteLine(what + ": " + value.X.ToString() + " " + value.Y.ToString());
    }

    // ---- a field of an object the callee also receives ----

    private static int ViaObject(Box box, Vec value)
    {
        box.Value.X = 100;
        int seen = value.Code();
        box.Value = new Vec(101, 102);
        return seen * 10 + (value.X == 101 ? 1 : 0);
    }

    private static int ViaNested(Box box, Vec value)
    {
        box.Line.A.Y = 110;
        box.Line = new Seg(new Vec(111, 112), new Vec(113, 114));
        return value.Code();
    }

    private static int ViaWhole(Box box, Seg line)
    {
        box.Line.B.X = 120;
        box.Line.A = new Vec(121, 122);
        return line.A.Code() + line.B.Code();
    }

    private static int ViaTuple(Box box, (int, int) pair)
    {
        box.Pair = (130, 131);
        box.Pair.Item1 = 132;
        return pair.Item1 * 1000 + pair.Item2;
    }

    // ---- a static ----

    private static int ViaStatic(Vec value)
    {
        shared.Y = 140;
        shared = new Vec(141, 142);
        return value.Code();
    }

    private static int ViaStaticObject(Vec value)
    {
        held.Value.X = 150;
        held = new Box(151, 152);
        return value.Code();
    }

    // ---- an array element ----

    private static int ViaArray(Vec[] values, Vec value)
    {
        values[1].X = 160;
        values[1] = new Vec(161, 162);
        return value.Code();
    }

    private static int ViaStaticArray(Vec value, int index)
    {
        table[index].Y = 170;
        table[index] = value + value;
        return value.Code();
    }

    // The loop reads the parameter after the first round wrote the element it came from.
    private static void Spread(Vec[] values, Vec value)
    {
        for (int i = 0; i < values.Length; i++) values[i] = new Vec(value.X + i + 1, value.Y + values[0].X);
    }

    private static int Fill<T>(T[] values, T value)
    {
        int count = 0;
        for (int i = values.Length - 1; i >= 0; i--)
        {
            values[i] = value;
            count++;
        }
        return count;
    }

    // ---- a ref or an out to the same variable ----

    private static int ViaRef(ref Vec target, Vec value)
    {
        target.X = 180;
        target = new Vec(181, 182);
        return value.Code();
    }

    private static int ViaRefAfter(Vec value, ref Vec target)
    {
        target.Y = 190;
        target = new Vec(191, 192);
        return value.Code();
    }

    private static int ViaOut(out Vec target, Vec value)
    {
        target = new Vec(200, 201);
        target.X = 202;
        return value.Code();
    }

    private static int ViaRefInt(ref int target, Vec value)
    {
        target = 210;
        return value.Code();
    }

    private static int ViaRefSeg(ref Seg target, Vec value)
    {
        target.A.X = 220;
        target.A = new Vec(221, 222);
        return value.Code();
    }

    // ---- a method the callee calls ----

    private static void ChangeShared()
    {
        shared = new Vec(shared.X + 230, shared.Y + 230);
    }

    private static void ChangeSharedField()
    {
        shared.X = shared.X + 240;
    }

    private static void ChangeDeep(int levels)
    {
        if (levels > 0) ChangeDeep(levels - 1);
        else ChangeSharedField();
    }

    private static int ViaCall(Vec value)
    {
        ChangeShared();
        return value.Code();
    }

    private static int ViaDeepCall(Vec value)
    {
        ChangeDeep(3);
        return value.Code();
    }

    private static int ViaMethod(Box box, Vec value)
    {
        box.Bump();
        return value.Code();
    }

    private static int ViaVirtual(Box box, Vec value)
    {
        box.Move();
        return value.Code();
    }

    private static int ViaInterface(IMover mover, Vec value)
    {
        mover.Move();
        return value.Code();
    }

    private static int ViaGeneric<T>(T mover, Vec value) where T : IMover
    {
        mover.Move();
        return value.Code();
    }

    private static int ViaToString(object teller, Vec value)
    {
        string text = teller.ToString();
        return value.Code() + text.Length;
    }

    private static int ViaOperator(Box box, Vec value)
    {
        box.Value = box.Value + value;
        box.Value = box.Value + value;
        return value.Code();
    }

    // Calls itself: the inner call changes what the outer one was given.
    private static int ViaSelf(Vec value, int levels)
    {
        if (levels == 0) return value.X;
        shared = new Vec(250 + levels, 251);
        int inner = ViaSelf(shared, levels - 1);
        return inner * 1000 + value.X;
    }

    // ---- a delegate the callee calls ----

    private static int ViaDelegate(Change change, Vec value)
    {
        change();
        return value.Code();
    }

    private static int ViaMadeDelegate(Vec value)
    {
        Change change = ChangeShared;
        change();
        return value.Code();
    }

    private static int ViaBoundDelegate(Box box, Vec value)
    {
        Change change = box.Bump;
        change();
        return value.Code();
    }

    // ---- what runs without a call being written ----

    private static int ViaUsing(Vec value)
    {
        using (new Resetter())
        {
        }
        return value.Code();
    }

    private static int ViaUsingValue(Vec value)
    {
        using (ResetterValue resetter = default)
        {
        }
        return value.Code();
    }

    private static int ViaStaticConstructor(Vec value)
    {
        int count = Late.Count;
        return value.Code() + count;
    }

    private static int ViaNewObject(Vec value)
    {
        LateObject made = new LateObject();
        return value.Code() + made.Number;
    }

    private static int ViaNewEmpty(Vec value)
    {
        LateEmpty made = new LateEmpty();
        return value.Code() + (made != null ? 1 : 0);
    }

    private static int ViaValueMethod(Vec value)
    {
        LateValue late = default;
        late.Number = 1;
        return late.Read(value);
    }

    private static int ViaConcat(object teller, Vec value)
    {
        string text = "" + teller;
        return value.Code() + text.Length;
    }

    private static int ViaLock(Vec value)
    {
        lock (gate)
        {
            shared.X = 260;
        }
        return value.Code();
    }

    private static int ViaFinally(Vec value)
    {
        int seen = 0;
        try
        {
            shared = new Vec(270, 271);
            throw new InvalidOperationException("stop");
        }
        catch (InvalidOperationException)
        {
            seen = value.Code();
        }
        finally
        {
            seen = seen * 10 + (value.X == 270 ? 1 : 2);
        }
        return seen;
    }

    // ---- the callee only reads its parameter, and copies it ----

    private static int LocalCopy(Vec value)
    {
        Vec copy = value;
        copy.X = copy.X + 100;
        return copy.X * 1000 + value.X;
    }

    private static int LocalAssigned(Vec value)
    {
        Vec copy;
        copy = value;
        copy.Y++;
        return copy.Y * 1000 + value.Y;
    }

    private static int InsideLocal(Vec value)
    {
        Seg line = default;
        line.A = value;
        line.B = value;
        line.A.X = 7;
        line.B.Y = 8;
        return line.A.X * 100000 + line.B.Y * 10000 + value.Code();
    }

    private static int InsideTuple(Vec value)
    {
        (Vec, int) pair = (value, 5);
        pair.Item1.X = 9;
        (Vec first, Vec second) = (value, value);
        first.Y = 6;
        second.X = first.Y;
        return pair.Item1.X * 100000 + first.Y * 10000 + value.Code();
    }

    private static int FieldCopy(Seg line)
    {
        Vec a = line.A;
        a.X = 70;
        Vec b = line.A.X > 0 ? line.B : line.A;
        b.Y = 80;
        return a.X * 100 + b.Y + line.A.X + line.B.Y;
    }

    private static int Chosen(Vec left, Vec right, bool first)
    {
        Vec picked = first ? left : right;
        picked.X = 55;
        Vec other;
        other = first ? right : left;
        other.Y = 66;
        return picked.X * 100 + other.Y + left.X + right.Y;
    }

    private static int SelfOf(Vec value)
    {
        Vec self = value.Self();
        self.X = 44;
        return self.X * 1000 + value.X;
    }

    private static int Wrapped(Vec value)
    {
        Wrap wrap = new Wrap(value);
        wrap.Inner.Y = 33;
        return wrap.Inner.X * 10000 + wrap.Count * 100 + value.Y;
    }

    // ---- the callee gives its parameter back, and the caller changes what it got ----

    private static Vec Same(Vec value) { return value; }

    private static Vec First(Seg line) { return line.A; }

    private static Seg Whole(Seg line) { return line; }

    private static Vec Either(Vec left, Vec right, bool first)
    {
        Vec picked = first ? left : right;
        return picked;
    }

    private static (Vec, int) Paired(Vec value) { return (value, 1); }

    private static Seg Lined(Vec value)
    {
        Seg line = default;
        line.A = value;
        line.B = value;
        return line;
    }

    private static Wrap InWrap(Vec value) { return new Wrap(value); }

    private static Vec Through(Vec value) { return Same(value); }

    private static Vec SelfGiven(Vec value) { return value.Self(); }

    private static Vec FieldGiven(Seg line, bool first) { return first ? line.A : line.B; }

    private static object Boxed(Vec value) { return value; }

    private static string Text(Vec value) { return value.ToString(); }

    private static int Later(Vec value, int ignored) { return value.Code(); }

    private static int Both(Vec first, Vec second) { return first.Code() * 10 + second.X; }

    private static int ChangeAndCount(ref Vec value)
    {
        value = new Vec(value.X + 1000, value.Y);
        return 1;
    }

    private static Vec ChangeAndGive(ref Vec value)
    {
        value.X = value.X + 2000;
        return new Vec(5, 6);
    }

    public static void Main()
    {
        Box box = new Box(31, 32);
        Vec local = new Vec(41, 42);
        Vec[] values = new Vec[] { new Vec(51, 52), new Vec(53, 54), new Vec(55, 56) };

        // A field of an object the callee also receives.
        Show("object", ViaObject(box, box.Value));
        Show("object after", box.Value);
        Show("nested", ViaNested(box, box.Line.A));
        Show("nested after", box.Line.A);
        Show("whole", ViaWhole(box, box.Line));
        Show("whole after", box.Line.B);
        Show("tuple", ViaTuple(box, box.Pair));
        Show("tuple after", box.Pair.Item1);
        Show("take", box.Take(box.Value));
        Show("take after", box.Value);
        box.Set(box.Other);
        Show("set", box.Value);
        Show("operator", ViaOperator(box, box.Value));
        Show("operator after", box.Value);

        // A static.
        Show("static", ViaStatic(shared));
        Show("static after", shared);
        Show("static object", ViaStaticObject(held.Value));
        Show("static object after", held.Value);

        // An array element.
        Show("array", ViaArray(values, values[1]));
        Show("array after", values[1]);
        Show("static array", ViaStaticArray(table[2], 2));
        Show("static array after", table[2]);
        Spread(values, values[0]);
        Show("spread 0", values[0]);
        Show("spread 1", values[1]);
        Show("spread 2", values[2]);
        Show("fill", Fill(values, values[2]));
        Show("fill 0", values[0]);
        Seg[] lines = new Seg[] { new Seg(new Vec(1, 2), new Vec(3, 4)), new Seg(new Vec(5, 6), new Vec(7, 8)) };
        lines[1].A.X = 9;
        Show("fill lines", Fill(lines, lines[1]));
        lines[1].B.Y = 10;
        Show("fill lines 0", lines[0].A.Code() + lines[0].B.Code());

        // A ref or an out to the same variable.
        Show("ref local", ViaRef(ref local, local));
        Show("ref local after", local);
        Show("ref after", ViaRefAfter(local, ref local));
        Show("ref after after", local);
        Show("ref field", ViaRef(ref box.Value, box.Value));
        Show("ref field after", box.Value);
        Show("ref element", ViaRef(ref values[0], values[0]));
        Show("ref element after", values[0]);
        Show("ref static", ViaRef(ref shared, shared));
        Show("ref static after", shared);
        Show("out local", ViaOut(out local, local));
        Show("out local after", local);
        Show("ref int", ViaRefInt(ref local.Y, local));
        Show("ref int after", local);
        Show("ref int field", ViaRefInt(ref box.Value.X, box.Value));
        Show("ref int field after", box.Value);
        Seg line = new Seg(new Vec(61, 62), new Vec(63, 64));
        Show("ref seg", ViaRefSeg(ref line, line.A));
        Show("ref seg after", line.A);
        Show("ref seg field", ViaRefSeg(ref box.Line, box.Line.A));
        Show("ref seg field after", box.Line.A);

        // A method the callee calls.
        Show("call", ViaCall(shared));
        Show("call after", shared);
        Show("deep call", ViaDeepCall(shared));
        Show("deep call after", shared);
        Show("method", ViaMethod(box, box.Value));
        Show("method after", box.Value);
        Show("virtual", ViaVirtual(box, box.Value));
        Show("virtual after", box.Value);
        Box far = new Far(71, 72);
        Show("override", ViaVirtual(far, far.Value));
        Show("override after", far.Value);
        Show("override shared", ViaVirtual(far, shared));
        Show("interface", ViaInterface(box, box.Value));
        Show("interface after", box.Value);
        Slide slide = default;
        slide.On = box;
        Show("interface struct", ViaInterface(slide, box.Value));
        Show("generic", ViaGeneric(slide, box.Value));
        Show("generic after", box.Value);
        Show("to string", ViaToString(new Teller(), shared));
        Show("to string after", shared);
        Show("self", ViaSelf(shared, 2));

        // A delegate the callee calls.
        Show("delegate", ViaDelegate(ChangeShared, shared));
        Show("delegate after", shared);
        Show("delegate bound", ViaDelegate(box.Bump, box.Value));
        Show("delegate bound after", box.Value);
        Show("delegate made", ViaMadeDelegate(shared));
        Show("delegate made bound", ViaBoundDelegate(box, box.Value));

        // What runs without a call being written.
        Show("using", ViaUsing(shared));
        Show("using value", ViaUsingValue(shared));
        Show("static constructor", ViaStaticConstructor(shared));
        Show("new object", ViaNewObject(shared));
        Show("new empty", ViaNewEmpty(shared));
        Show("value method", ViaValueMethod(shared));
        Show("concat", ViaConcat(new Teller(), shared));
        Show("lock", ViaLock(shared));
        Show("finally", ViaFinally(shared));
        Show("after all", shared);

        // A struct that is its own argument.
        local = new Vec(3, 4);
        local.Absorb(local);
        Show("absorb", local);
        box.Value = new Vec(5, 6);
        box.Value.Absorb(box.Value);
        Show("absorb field", box.Value);
        values[1] = new Vec(7, 8);
        values[1].Absorb(values[1]);
        Show("absorb element", values[1]);
        local = new Vec(local, 1);
        Show("made of itself", local);
        box.Value = new Vec(box.Value, 2);
        Show("field made of itself", box.Value);
        line = new Seg(line.B, line.A);
        Show("turned a", line.A);
        Show("turned b", line.B);
        box.Line = new Seg(box.Line.B, box.Line.A);
        Show("field turned a", box.Line.A);
        Show("field turned b", box.Line.B);
        line.Turn(line);
        Show("turn a", line.A);
        Show("turn b", line.B);
        Box second = new Box(box, box.Value);
        Show("box of box", second.Value);
        Show("box of box other", second.Other);
        Show("box after", box.Value);

        // The callee copies its parameter.
        line.A = new Vec(21, 22);
        line.B = new Vec(23, 24);
        Show("local copy", LocalCopy(local));
        Show("local assigned", LocalAssigned(local));
        Show("inside local", InsideLocal(local));
        Show("inside tuple", InsideTuple(local));
        Show("field copy", FieldCopy(line));
        Show("chosen", Chosen(local, line.A, true));
        Show("self of", SelfOf(local));
        Show("wrapped", Wrapped(local));
        Show("copied local", local);
        Show("copied a", line.A);
        Show("copied b", line.B);

        // What the callee gave back is the caller's own.
        (Vec, int) paired = Paired(local);
        paired.Item1.X = 91;
        Seg lined = Lined(local);
        lined.A.Y = 92;
        lined.B.X = 93;
        Wrap wrap = InWrap(local);
        wrap.Inner.Y = 94;
        Vec through = Through(local);
        through.X = 95;
        Vec self = SelfGiven(local);
        self.Y = 96;
        Vec field = FieldGiven(line, false);
        field.X = 97;
        object boxed = Boxed(local);
        local.X = local.X + 1;
        Show("paired", paired.Item1);
        Show("lined a", lined.A);
        Show("lined b", lined.B);
        Show("wrap", wrap.Inner);
        Show("through", through);
        Show("self given", self);
        Show("field given", field);
        Show("boxed", (Vec)boxed);
        Console.WriteLine("text: " + Text(local));
        Show("given local", local);
        Show("given b", line.B);
        Vec same = Same(box.Value);
        same.X = 1;
        Show("same", box.Value);
        Vec first = First(box.Line);
        first.X = 1;
        Show("first", box.Line.A);
        Seg whole = Whole(box.Line);
        whole.A.Y = 1;
        Show("whole", box.Line.A);
        Vec either = Either(box.Value, box.Other, true);
        either.Y = 1;
        Show("either", box.Value);
        box.Other = Same(box.Value);
        box.Other.X = 2;
        Show("stored", box.Value);
        values[0] = First(box.Line);
        values[0].Y = 2;
        Show("stored element", box.Line.A);

        // A later argument changes what an earlier one was taken from.
        Show("later", Later(box.Value, box.BumpAndCount()));
        Show("later ref", Later(local, ChangeAndCount(ref local)));
        Show("later element", Later(values[2], ChangeAndCount(ref values[2])));
        Show("later struct", Both(local, ChangeAndGive(ref local)));
        Show("later after", local);
    }
}
