using System;

// The order of the parts of a write. C# evaluates the receiver of an indexer or a property, then
// the index arguments in the order they are written, then (for a compound assignment, ++ and --)
// reads the current value, then evaluates the right-hand value, and writes last; each part once.
// Every accessor here says what it is given, and the parts change each other (an index that a
// later index or the value increments, a receiver that the index or the value replaces, a get
// accessor that changes the index), so the output shows the order and how often.
//
// A to C and H are writes through indexers and properties with accessors, which CS2X gives every
// emitter in two forms (IRAccessorWrite). D to G are the forms next to them (array elements,
// fields, initializers, tuples, calls, operators), which have one form.
//
// Each group starts with a line that names it. Nothing here is null or out of range, so the
// program means the same with and without checks.

public class Grid
{
    private int[] cells = new int[16];

    public int this[int row, int column]
    {
        get { Console.WriteLine("  get " + row + "," + column); return cells[row * 4 + column]; }
        set { Console.WriteLine("  set " + row + "," + column + " " + value); cells[row * 4 + column] = value; }
    }
}

public class Row
{
    private int[] cells = new int[8];
    public string Name;

    public Row(string name) { Name = name; }

    public int this[int index]
    {
        get { Console.WriteLine("  get " + Name + "[" + index + "]"); return cells[index]; }
        set { Console.WriteLine("  set " + Name + "[" + index + "] " + value); cells[index] = value; }
    }
}

public class Names
{
    private string[] items = new string[4];

    public string this[int index]
    {
        get { Console.WriteLine("  get name " + index); return items[index]; }
        set { Console.WriteLine("  set name " + index + " " + value); items[index] = value; }
    }
}

public struct Cells
{
    public int[] Items;
    public int Tag;

    public int this[int index]
    {
        get { Console.WriteLine("  get cell " + Tag + ":" + index); return Items[index]; }
        set { Console.WriteLine("  set cell " + Tag + ":" + index + " " + value); Items[index] = value; }
    }

    public void Twice(int at)
    {
        this[at] += at++;
        Console.WriteLine(at);
    }
}

public class Account
{
    private int total;
    public string Name;
    public Cells Cells;
    public int Number;

    public Account(string name) { Name = name; }

    public int Total
    {
        get { Console.WriteLine("  get Total of " + Name); return total; }
        set { Console.WriteLine("  set Total of " + Name + " " + value); total = value; }
    }
}

public struct Vec
{
    public int X;

    public Vec(int x) { X = x; }

    public static Vec operator +(Vec left, Vec right) { return new Vec(left.X + right.X); }
    public static Vec operator ++(Vec value) { return new Vec(value.X + 1); }
}

public struct Point
{
    public int X;
    public int Y;
}

public class Shape
{
    public int Width;
    public int Height;
    public string Label;
    private int area;

    public Shape() { Console.WriteLine("  new Shape"); }
    public Shape(int width) { Console.WriteLine("  new Shape " + width); Width = width; }

    public int Area
    {
        get { return area; }
        set { Console.WriteLine("  set Area " + value); area = value; }
    }
}

public class Moving
{
    public static int At;
    public static Moving First;
    public static Moving Second;
    public static Moving Current;
    private int[] cells = new int[8];
    public string Name;

    public Moving(string name) { Name = name; }

    // A get accessor that changes what the index and the receiver are read from.
    public int this[int index]
    {
        get { Console.WriteLine("  get " + Name + "[" + index + "]"); At++; Current = Second; return cells[index]; }
        set { Console.WriteLine("  set " + Name + "[" + index + "] " + value); cells[index] = value; }
    }

    public int Level
    {
        get { Console.WriteLine("  get Level of " + Name); Current = Second; return cells[0]; }
        set { Console.WriteLine("  set Level of " + Name + " " + value); cells[0] = value; }
    }
}

public class Quiet
{
    private int[] cells = new int[8];
    private long[] wide = new long[8];
    public string Name;
    public Quiet Next;
    public int Position;

    public Quiet(string name) { Name = name; }

    // Accessors that change nothing else and say nothing: what most indexers are.
    public int this[int index]
    {
        get
        {
            if (index < 0) throw new ArgumentException("index");
            return cells[index];
        }
        set { cells[index] = value; }
    }

    public long this[long index, bool isWide]
    {
        get { return wide[(int)index]; }
        set { wide[(int)index] = value; }
    }

    public int Count { get { return cells[7]; } set { cells[7] = value; } }

    public int Own(int at)
    {
        this[at] += at++;
        this[at++]++;
        Count += at++;
        int x = this[at] = at++;
        return x * 100 + at * 10 + Count;
    }

    public string Show()
    {
        string result = Name + ":";
        for (int i = 0; i < 8; i++) result += " " + cells[i];
        return result + " /" + wide[1] + " " + wide[2];
    }
}

public class BaseBox
{
    protected int[] cells = new int[4];

    public virtual int this[int index]
    {
        get { Console.WriteLine("  base get " + index); return cells[index]; }
        set { Console.WriteLine("  base set " + index + " " + value); cells[index] = value; }
    }
}

public class DerivedBox : BaseBox
{
    public override int this[int index]
    {
        get { Console.WriteLine("  derived get " + index); return cells[index] + 100; }
        set { Console.WriteLine("  derived set " + index + " " + value); cells[index] = value; }
    }

    public int Through(int at)
    {
        base[at] += at++;
        int x = base[at++]++;
        return x + at;
    }
}

public class Bag<T>
{
    private T[] items = new T[4];

    public T this[int index]
    {
        get { Console.WriteLine("  bag get " + index); return items[index]; }
        set { Console.WriteLine("  bag set " + index); items[index] = value; }
    }
}

public interface ICounted
{
    int this[int index] { get; set; }
    int Size { get; set; }
}

public class Counted : ICounted
{
    private int[] cells = new int[4];
    private int size;

    public int this[int index]
    {
        get { Console.WriteLine("  counted get " + index); return cells[index]; }
        set { Console.WriteLine("  counted set " + index + " " + value); cells[index] = value; }
    }

    public int Size
    {
        get { Console.WriteLine("  get Size"); return size; }
        set { Console.WriteLine("  set Size " + value); size = value; }
    }
}

public static class Level
{
    private static int level;

    public static int Value
    {
        get { Console.WriteLine("  get Value"); return level; }
        set { Console.WriteLine("  set Value " + value); level = value; }
    }
}

public delegate int Two(int first, int second);

public static class Program
{
    private static Row shared;
    private static Row other;
    private static Account sharedAccount;
    private static Account otherAccount;
    private static int total;
    private static string text;
    private static int[] values;

    private static int Say(string what, int value)
    {
        Console.WriteLine("  " + what);
        return value;
    }

    private static string SayText(string what)
    {
        Console.WriteLine("  " + what);
        return what;
    }

    private static Row Pick(string name)
    {
        Console.WriteLine("  pick " + name);
        return name == "shared" ? shared : other;
    }

    private static Account Find(string name)
    {
        Console.WriteLine("  find " + name);
        return name == "shared" ? sharedAccount : otherAccount;
    }

    private static int[] PickArray(string name)
    {
        Console.WriteLine("  array " + name);
        return values;
    }

    private static int Swap(int value)
    {
        Console.WriteLine("  swap");
        Row held = shared;
        shared = other;
        other = held;
        return value;
    }

    private static int SwapAccount(int value)
    {
        Console.WriteLine("  swap accounts");
        Account held = sharedAccount;
        sharedAccount = otherAccount;
        otherAccount = held;
        return value;
    }

    private static int Replace(ref Row row, Row with, int value)
    {
        Console.WriteLine("  replace");
        row = with;
        return value;
    }

    private static int Bump()
    {
        Console.WriteLine("  bump");
        total += 10;
        return 1;
    }

    private static int Change(ref int value)
    {
        Console.WriteLine("  change");
        value += 10;
        return 1;
    }

    private static int ChangeNumber(Account account)
    {
        Console.WriteLine("  change number");
        account.Number += 10;
        return 1;
    }

    private static string Next()
    {
        Console.WriteLine("  next");
        text = text + "!";
        return "?";
    }

    private static Vec Step(ref int at)
    {
        Console.WriteLine("  step");
        at++;
        return new Vec(10);
    }

    private static string StepText(ref int at)
    {
        Console.WriteLine("  step text");
        at++;
        return "+";
    }

    private static int Add(int first, int second)
    {
        Console.WriteLine("  add " + first + " " + second);
        return first + second;
    }

    private static Two Choose(string name)
    {
        Console.WriteLine("  choose " + name);
        return Add;
    }

    private static string Maybe(string name, bool isNull)
    {
        Console.WriteLine("  maybe " + name);
        return isNull ? null : name;
    }

    private static void Fresh()
    {
        shared = new Row("shared");
        other = new Row("other");
        sharedAccount = new Account("shared");
        otherAccount = new Account("other");
        total = 0;
        text = "t";
        values = new int[8];
    }

    private static void Indexers()
    {
        Grid grid = new Grid();
        Row row = shared;
        int at = 1;
        int x;

        Console.WriteLine("A1 compound, index changed by a later index");
        grid[at, at++] += 3;
        Console.WriteLine(at);

        Console.WriteLine("A2 compound, index changed by the value");
        at = 1;
        row[at] += at++;
        Console.WriteLine(at);

        Console.WriteLine("A3 assignment, result used");
        x = grid[Say("row", 1), Say("column", 2)] = Say("value", 5);
        Console.WriteLine(x);

        Console.WriteLine("A4 increments");
        at = 1;
        x = grid[at, at++]++;
        Console.WriteLine(x + " " + at);
        at = 1;
        x = ++grid[at++, at];
        Console.WriteLine(x + " " + at);
        at = 1;
        x = grid[at++, at] -= at;
        Console.WriteLine(x + " " + at);
        at = 1;
        grid[at, at++]--;
        Console.WriteLine(at);

        Console.WriteLine("A5 assignment, receiver from a call");
        Pick("shared")[Say("index", 1)] = Say("value", 2);
        x = Pick("other")[Say("index", 1)] = Say("value", 3);
        Console.WriteLine(x);
        Pick("shared")[Say("index", 2)] += Say("value", 4);
        x = Pick("other")[Say("index", 2)]++;
        Console.WriteLine(x);

        Console.WriteLine("A6 receiver in a static field that the index or the value replaces");
        shared[Swap(1)] += 1;
        shared[1] += Swap(5);
        shared[2] = Swap(6);
        x = shared[3] = Swap(7);
        Console.WriteLine(x);
        shared[Swap(4)]++;
        x = shared[Swap(4)]--;
        Console.WriteLine(x);

        Console.WriteLine("A7 receiver in a local that the index replaces");
        row = shared;
        row[Replace(ref row, other, 5)] += 2;
        Console.WriteLine(row.Name);
        row = shared;
        row[Replace(ref row, other, 5)] = 3;
        Console.WriteLine(row.Name);
        row = shared;
        x = row[5] = Replace(ref row, other, 4);
        Console.WriteLine(row.Name + " " + x);

        Console.WriteLine("A8 a string");
        Names names = new Names();
        at = 1;
        names[at] = "a";
        names[at] += StepText(ref at);
        Console.WriteLine(at);
        at = 1;
        string joined = names[at++] += "b" + at;
        Console.WriteLine(joined + " " + at);

        Console.WriteLine("A9 nested and chained");
        row = shared;
        at = 1;
        grid[row[at++] = 2, at] += row[at];
        Console.WriteLine(at);
        at = 1;
        x = row[at++] = row[at++] = at;
        Console.WriteLine(x + " " + at);
        at = 1;
        row[at] = at++;
        Console.WriteLine(at);
        at = 1;
        row[row[at]++] += row[at]++;

        Console.WriteLine("A10 struct receivers");
        Cells cells = new Cells();
        cells.Items = new int[8];
        cells.Tag = 1;
        at = 1;
        cells[at] += at++;
        Console.WriteLine(at);
        Account account = sharedAccount;
        account.Cells.Items = new int[8];
        account.Cells.Tag = 2;
        at = 1;
        account.Cells[at++] += at;
        x = account.Cells[at] = at++;
        Console.WriteLine(x + " " + at);
        Cells[] many = new Cells[3];
        many[1].Items = new int[8];
        many[1].Tag = 3;
        many[2].Items = new int[8];
        many[2].Tag = 4;
        at = 1;
        many[at++][at] += 1;
        at = 1;
        x = many[at][at++]++;
        Console.WriteLine(x + " " + at);
        cells.Twice(2);
        sharedAccount.Cells[Say("index", 1)] += SwapAccount(1);
        SwapAccount(0);
    }

    private static void Named()
    {
        Grid grid = new Grid();
        int at = 1;
        int x;

        Console.WriteLine("B1 compound");
        grid[column: at, row: at++] += 3;
        Console.WriteLine(at);
        at = 1;
        grid[column: at, row: 1] += at++;
        Console.WriteLine(at);

        Console.WriteLine("B2 assignment, result used");
        x = grid[column: Say("column", 2), row: Say("row", 1)] = Say("value", 6);
        Console.WriteLine(x);
        at = 1;
        x = grid[column: at, row: at++] = at++;
        Console.WriteLine(x + " " + at);

        Console.WriteLine("B3 increments");
        at = 1;
        x = grid[column: at++, row: at]++;
        Console.WriteLine(x + " " + at);
        at = 1;
        x = --grid[column: at, row: at++];
        Console.WriteLine(x + " " + at);

        Console.WriteLine("B4 assignment as a statement");
        at = 1;
        grid[column: at, row: at++] = at;
        Console.WriteLine(at);
        grid[column: Say("column", 1), row: Say("row", 2)] = Say("value", 7);
    }

    private static void Properties()
    {
        int x;
        Account account = sharedAccount;

        Console.WriteLine("C1 compound");
        account.Total += Say("value", 2);
        Find("shared").Total += Say("value", 3);

        Console.WriteLine("C2 assignment, result used");
        x = Find("other").Total = Say("value", 4);
        Console.WriteLine(x);
        x = account.Total = Find("other").Total = Say("value", 5);
        Console.WriteLine(x);

        Console.WriteLine("C3 increments");
        Find("shared").Total++;
        x = Find("other").Total--;
        Console.WriteLine(x);
        x = ++Find("other").Total;
        Console.WriteLine(x);

        Console.WriteLine("C4 receiver in a static field that the value replaces");
        sharedAccount.Total += SwapAccount(4);
        sharedAccount.Total = SwapAccount(5);
        x = sharedAccount.Total = SwapAccount(6);
        Console.WriteLine(x);
        x = sharedAccount.Total -= SwapAccount(1);
        Console.WriteLine(x);
    }

    private static void Storage()
    {
        int at = 1;
        int x;

        Console.WriteLine("D1 array element, compound");
        values[at] += at++;
        Console.WriteLine(values[1] + " " + values[2] + " " + at);
        at = 1;
        values[at++] += at;
        Console.WriteLine(values[1] + " " + values[2] + " " + at);

        Console.WriteLine("D2 array element, assignment");
        at = 3;
        x = values[at] = at++;
        Console.WriteLine(x + " " + values[3] + " " + values[4] + " " + at);
        at = 5;
        values[at++] = at;
        Console.WriteLine(values[5] + " " + values[6] + " " + at);
        values[Say("index", 7)] = Say("value", 2);
        PickArray("a")[Say("index", 7)] += Say("value", 1);
        Console.WriteLine(values[7]);
        values[0] = 1;
        values[values[0]++] = values[0];
        Console.WriteLine(values[0] + " " + values[1] + " " + values[2]);

        Console.WriteLine("D3 a static field the value changes");
        total = 1;
        total += Bump();
        Console.WriteLine(total);
        total = 1;
        x = total + Bump();
        Console.WriteLine(x + " " + total);
        text = "t";
        text += Next();
        Console.WriteLine(text);

        Console.WriteLine("D4 a field of an object the value changes");
        Account account = sharedAccount;
        account.Number = 1;
        account.Number += ChangeNumber(account);
        Console.WriteLine(account.Number);
        Find("shared").Number = Say("value", 3);
        Find("shared").Number += Say("value", 4);
        Console.WriteLine(account.Number);

        Console.WriteLine("D5 a local the value changes");
        int local = 1;
        local += Change(ref local);
        Console.WriteLine(local);
        local = 1;
        local = local++ + local++;
        Console.WriteLine(local);
        local = 1;
        local += local++;
        Console.WriteLine(local);

        Console.WriteLine("D6 an operator of the program");
        Vec[] vecs = new Vec[4];
        vecs[1] = new Vec(1);
        vecs[2] = new Vec(2);
        at = 1;
        vecs[at] += Step(ref at);
        Console.WriteLine(vecs[1].X + " " + vecs[2].X + " " + at);
        at = 1;
        vecs[at++]++;
        Console.WriteLine(vecs[1].X + " " + vecs[2].X + " " + at);
        at = 1;
        Vec before = vecs[at++]++;
        Console.WriteLine(before.X + " " + vecs[1].X + " " + vecs[2].X + " " + at);
        string[] texts = new string[4];
        texts[1] = "a";
        texts[2] = "b";
        at = 1;
        texts[at] += StepText(ref at);
        Console.WriteLine(texts[1] + " " + texts[2] + " " + at);
    }

    private static void Initializers()
    {
        Console.WriteLine("E1 object initializers");
        Shape shape = new Shape { Width = Say("width", 1), Height = Say("height", 2), Area = Say("area", 3) };
        Console.WriteLine(shape.Width + " " + shape.Height + " " + shape.Area);
        shape = new Shape(Say("argument", 4)) { Height = Say("height", 5), Label = SayText("label") };
        Console.WriteLine(shape.Width + " " + shape.Height + " " + shape.Label);
        int at = 1;
        Point point = new Point { Y = at++, X = at++ };
        Console.WriteLine(point.X + " " + point.Y + " " + at);

        Console.WriteLine("E2 an indexer in an initializer");
        at = 1;
        Grid grid = new Grid { [Say("row", 0), Say("column", 1)] = Say("value", 5), [at, at++] = at };
        Console.WriteLine(grid[0, 1] + " " + at);

        Console.WriteLine("E3 array initializers");
        at = 1;
        int[] made = new int[] { at++, at++, at };
        Console.WriteLine(made[0] + " " + made[1] + " " + made[2]);
        int[] said = { Say("first", 1), Say("second", 2) };
        Console.WriteLine(said[0] + said[1]);
    }

    private static void Tuples()
    {
        Row row = shared;
        int at = 1;

        Console.WriteLine("F1 deconstruction into elements with side effects");
        (values[at++], values[at++]) = (Say("first", 1), Say("second", 2));
        Console.WriteLine(values[1] + " " + values[2] + " " + at);
        (PickArray("a")[Say("index", 3)], sharedAccount.Number) = (Say("first", 4), Say("second", 5));
        Console.WriteLine(values[3] + " " + sharedAccount.Number + " " + row.Name);

        Console.WriteLine("F2 deconstruction into elements and locals");
        at = 1;
        (values[at], at) = (at + 1, at + 5);
        Console.WriteLine(values[1] + " " + at);
        int a = 1;
        int b = 2;
        (a, b) = (b, a);
        Console.WriteLine(a + " " + b);

        Console.WriteLine("F4 comparison");
        bool same = (Say("a", 1), Say("b", 2)) == (Say("c", 1), Say("d", 3));
        Console.WriteLine(same);
    }

    private static void Others()
    {
        Console.WriteLine("G1 a delegate");
        int result = Choose("add")(Say("first", 1), Say("second", 2));
        Console.WriteLine(result);

        Console.WriteLine("G2 text");
        string joined = $"{Say("first", 1)} and {Say("second", 2)}";
        Console.WriteLine(joined);
        joined = SayText("a") + SayText("b") + SayText("c");
        Console.WriteLine(joined);

        Console.WriteLine("G3 null");
        Console.WriteLine(Maybe("x", true) ?? Maybe("y", false));
        Console.WriteLine(Maybe("x", false) ?? Maybe("y", false));

        Console.WriteLine("G4 operators");
        int at = 1;
        int sum = at++ + at++ * at++;
        Console.WriteLine(sum + " " + at);
        sum = Say("a", 1) - Say("b", 2) * Say("c", 3);
        Console.WriteLine(sum);
        bool both = Say("left", 1) == Say("right", 1) && Say("then", 2) > Say("last", 1);
        Console.WriteLine(both);
        int[] items = new int[4];
        at = 0;
        items[at++] = items[at++] = at++;
        Console.WriteLine(items[0] + " " + items[1] + " " + at);
    }

    private static Quiet quiet;
    private static Quiet spare;

    private static int SwapQuiet(int value)
    {
        Console.WriteLine("  swap quiet");
        Quiet held = quiet;
        quiet = spare;
        spare = held;
        return value;
    }

    private static int Move(Quiet from, int value)
    {
        Console.WriteLine("  move");
        from.Next = spare;
        from.Position += 2;
        return value;
    }

    private static void Pair(int first, int second)
    {
        Console.WriteLine("  pair " + first + " " + second);
    }

    private static int Counting<T>(T counted, int at) where T : ICounted
    {
        counted[at] += at++;
        int x = counted[at++]++;
        counted.Size += at++;
        x += counted.Size = at++;
        return x * 10 + at;
    }

    private static int Returned(Row row, int at)
    {
        return row[at] += at++;
    }

    // AccessorWriteTests reads what each emitter writes for these two. In Still no part of a write
    // changes another one, so every write keeps its direct form. In Moved the value changes the
    // index after the read and before the write, so the index needs a local.
    private static int Still(Quiet box, int at)
    {
        box[at] += 2;
        box[at]++;
        return box[at + 1] = at;
    }

    private static int Moved(Quiet box, int at)
    {
        return box[at] += at++;
    }

    private static void Edges()
    {
        int at = 1;
        int x;
        quiet = new Quiet("quiet");
        spare = new Quiet("spare");

        Console.WriteLine("H1 statements whose value replaces a receiver that stays in place");
        quiet[1] += SwapQuiet(5);
        quiet[2] = SwapQuiet(6);
        quiet[SwapQuiet(3)]++;
        quiet[SwapQuiet(4)] -= 2;
        Console.WriteLine(quiet.Show());
        Console.WriteLine(spare.Show());
        Quiet holder = new Quiet("holder");
        holder.Next = quiet;
        holder.Next[1] += Move(holder, 7);
        holder.Next[holder.Position] += Move(holder, 1);
        holder.Next[Move(holder, 5)] += 1;
        Console.WriteLine(quiet.Show());
        Console.WriteLine(spare.Show());
        Console.WriteLine(holder.Position);

        Console.WriteLine("H2 the same with the value used");
        quiet = new Quiet("quiet");
        spare = new Quiet("spare");
        x = quiet[1] += SwapQuiet(5);
        x += quiet[2] = SwapQuiet(6);
        x += quiet[SwapQuiet(3)]++;
        x += --quiet[SwapQuiet(4)];
        Console.WriteLine(x);
        Console.WriteLine(quiet.Show());
        Console.WriteLine(spare.Show());
        holder = new Quiet("holder");
        holder.Next = quiet;
        x = holder.Next[1] += Move(holder, 7);
        x += holder.Next[holder.Position] += Move(holder, 1);
        x += holder.Next[holder.Position]++;
        Console.WriteLine(x);
        Console.WriteLine(quiet.Show());
        Console.WriteLine(spare.Show());

        Console.WriteLine("H3 quiet accessors with indexes that change");
        quiet = new Quiet("quiet");
        at = 1;
        quiet[at] += at++;
        quiet[at++] += at;
        x = quiet[at] += at++;
        x += quiet[at]++ + quiet[at++]++;
        x += (int)(quiet[at++, true] += 5L == quiet[at, true] ? 1 : 2);
        long wide = quiet[2L, at++ > 0] = at++;
        wide += quiet[1L, true]++ + ++quiet[1L, true];
        Console.WriteLine(x + " " + at + " " + wide);
        Console.WriteLine(quiet.Show());
        Console.WriteLine(quiet.Own(1));
        Console.WriteLine(quiet.Show());

        Console.WriteLine("H4 a get accessor that changes the index and the receiver");
        Moving.First = new Moving("first");
        Moving.Second = new Moving("second");
        Moving.At = 1;
        Moving.Current = Moving.First;
        Moving.Current[Moving.At] += 5;
        Console.WriteLine(Moving.At);
        Moving.At = 1;
        Moving.Current = Moving.First;
        x = Moving.Current[Moving.At]++;
        Console.WriteLine(x + " " + Moving.At);
        Moving.At = 1;
        Moving.Current = Moving.First;
        x = Moving.Current[Moving.At] -= Moving.At;
        Console.WriteLine(x + " " + Moving.At);
        Moving.At = 1;
        Moving.Current = Moving.First;
        Moving.Current[Moving.At]--;
        Moving.Current = Moving.First;
        Moving.Current.Level += 3;
        Moving.Current = Moving.First;
        x = Moving.Current.Level++;
        Moving.Current = Moving.First;
        x += ++Moving.Current.Level;
        Console.WriteLine(x);

        Console.WriteLine("H5 a write among named arguments, in a loop, returned");
        Row row = shared;
        at = 1;
        Pair(second: row[at++] += 1, first: at);
        Pair(second: at, first: row[at] = at++);
        Pair(row[at]++, row[at++] += at);
        for (at = 1; at < 3; row[at++] += at)
        {
            Console.WriteLine("  loop " + at);
        }
        Console.WriteLine(Returned(row, 2));
        bool chosen = at > 0 && (row[at] += at++) > 0;
        x = chosen ? row[at++]++ : row[at] = at++;
        Console.WriteLine(x + " " + at);

        Console.WriteLine("H6 base, override, generic and interface");
        DerivedBox derived = new DerivedBox();
        BaseBox box = derived;
        at = 1;
        box[at] += at++;
        x = box[at++]++;
        Console.WriteLine(x + " " + at);
        Console.WriteLine(derived.Through(1));
        Bag<string> bag = new Bag<string>();
        at = 1;
        bag[at] = "a";
        bag[at] += at++;
        string held = bag[at++] = "b" + at;
        Console.WriteLine(bag[1] + " " + held + " " + at);
        Bag<long> longs = new Bag<long>();
        at = 1;
        longs[at] += at++;
        long big = longs[at++]++;
        big += longs[at] = at++;
        Console.WriteLine(longs[1] + " " + big + " " + at);
        Console.WriteLine(Counting(new Counted(), 1));

        Console.WriteLine("H7 locals with the names of the compiler, a local function, a try");
        int part0 = 1;
        int arg0 = 2;
        int temp0 = 3;
        row[part0] = arg0 + temp0;
        x = row[part0++] += arg0++ + temp0++;
        Pair(second: row[part0] = part0++, first: arg0);
        Console.WriteLine(x + " " + part0 + " " + arg0 + " " + temp0);
        int Inner(int by)
        {
            row[at] += by + at++;
            return row[at]++ + at++;
        }
        at = 1;
        Console.WriteLine(Inner(2) + " " + at);
        try
        {
            at = 1;
            x = row[at] += at++;
            x += row[at++]--;
            if (x > 0) throw new InvalidOperationException("thrown");
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e.Message + " " + x + " " + at + " " + row[1]);
        }
        finally
        {
            row[at] = at++;
            Console.WriteLine(at);
        }

        Console.WriteLine("H8 a static property");
        Level.Value += Say("value", 2);
        x = Level.Value = Say("value", 3);
        x += Level.Value++;
        x += --Level.Value;
        Console.WriteLine(x);

        Console.WriteLine("H9 the two methods the tests read");
        Console.WriteLine(Still(quiet, 1) + " " + Moved(quiet, 1));
        Console.WriteLine(quiet.Show());
    }

    public static void Main()
    {
        Fresh();
        Indexers();
        Fresh();
        Named();
        Fresh();
        Properties();
        Fresh();
        Storage();
        Fresh();
        Initializers();
        Fresh();
        Tuples();
        Fresh();
        Others();
        Fresh();
        Edges();
    }
}
