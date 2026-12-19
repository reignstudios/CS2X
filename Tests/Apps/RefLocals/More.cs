using System;

struct Pair
{
    public int X;
    public int Y;

    public void Bump() { X++; }
}

class Crate
{
    public Pair Value;
    public long Big;
    public int[] Items = new int[4];
    public string Name;
}

/// <summary>Ref locals where what one is found with is changed in a way that does not name it, and in the statements that are lowered.</summary>
static class More
{
    static int calls;

    static int Next() { return calls++; }

    // The index is changed through another ref local after the declaration.
    static void AliasIndex()
    {
        int[] items = new int[4];
        int i = 1;
        ref int ri = ref i;
        ref int p = ref items[i];
        ri = 3;
        p = 7;
        Console.WriteLine("alias index: " + items[0] + items[1] + items[2] + items[3] + " " + i);
    }

    // The same for the variable the array is in.
    static void AliasArray()
    {
        int[] a = new int[2];
        int[] b = new int[2];
        int[] cur = a;
        ref int[] rc = ref cur;
        ref int p = ref cur[0];
        rc = b;
        p = 5;
        Console.WriteLine("alias array: " + a[0] + " " + b[0]);
    }

    // The same for a field of a struct that is in a local, and for a parameter.
    static void AliasField(int index)
    {
        int[] items = new int[4];
        Pair pair = new Pair();
        ref int rx = ref pair.X;
        ref int rindex = ref index;
        ref int p = ref items[pair.X];
        ref int q = ref items[index];
        rx = 2;
        rindex = 3;
        p = 4;
        q = 6;
        Console.WriteLine("alias field: " + items[0] + items[1] + items[2] + items[3]);
    }

    static void LocalFunction()
    {
        int[] items = new int[4];
        int i = 1;
        void Move() { i = 3; }
        ref int p = ref items[i];
        Move();
        p = 7;
        Console.WriteLine("local function: " + items[1] + items[3] + " " + i);
    }

    static void RefParam(ref int[] arr, ref int index)
    {
        ref int p = ref arr[index];
        index = 2;
        arr = new int[3];
        p = 9;
    }

    static void Set(out int value) { value = 42; }

    static void Add(ref Pair p, in Pair q) { p.X += q.X; p.Y += q.Y; }

    static void Swap()
    {
        int[] items = { 1, 2, 3 };
        ref int a = ref items[0];
        ref int b = ref items[2];
        (a, b) = (b, a);
        Console.WriteLine("swap: " + items[0] + items[1] + items[2]);
    }

    static void InSwitch(int kind)
    {
        Pair[] ps = new Pair[3];
        switch (kind)
        {
            case 1:
                ref Pair p = ref ps[1];
                p.X = 5;
                p.Bump();
                break;
            default:
                ref Pair q = ref ps[2];
                q.Y = 8;
                break;
        }
        Console.WriteLine("switch: " + ps[1].X + " " + ps[2].Y);
    }

    static void Calls()
    {
        Pair[] ps = new Pair[3];
        ref Pair p = ref ps[Next()];
        ref readonly Pair q = ref ps[Next()];
        ps[1].X = 4;
        ps[1].Y = 6;
        Add(ref p, in q);
        Add(ref p, q);
        Set(out p.Y);
        Set(out ps[2].X);
        ref int y = ref p.Y;
        y += ps[2].X;
        Console.WriteLine("calls: " + ps[0].X + " " + ps[0].Y + " " + calls);
    }

    static T Generic<T>(T[] items, T value)
    {
        ref T slot = ref items[1];
        T old = slot;
        slot = value;
        return old;
    }

    static void Nullable()
    {
        int?[] ns = new int?[2];
        ref int? n = ref ns[1];
        n ??= 5;
        n += 2;
        Console.WriteLine("nullable: " + ns[1].Value + " " + ns[0].HasValue);
    }

    // A declaration with a label: its scope is the list the label is in, and the jump binds it again.
    static void Goto()
    {
        int[] items = new int[3];
        int i = 0;
    again:
        ref int p = ref items[i];
        i++;
        p += i;
        if (i < 3) goto again;

        int[][] rows = { new int[2], new int[2] };
        int[] row = rows[0];
        int at = 0;
    next:
        ref int cell = ref row[at];
        row = rows[1];
        at = 1;
        cell += 5;
        if (rows[1][1] == 0) goto next;
        Console.WriteLine("goto: " + items[0] + items[1] + items[2] + " " + rows[0][0] + rows[0][1] + rows[1][0] + rows[1][1]);
    }

    static int Try(Crate crate)
    {
        int i = 0;
        ref int ri = ref i;
        try
        {
            ref int p = ref crate.Items[i];
            ri = 2;
            p += 3;
            ref long big = ref crate.Big;
            big += 4000000000L;
            big++;
            if (p > 100) throw new Exception("no");
        }
        catch (Exception)
        {
            return -1;
        }
        finally
        {
            ref Pair v = ref crate.Value;
            v.Bump();
        }
        return crate.Items[0] * 10 + crate.Items[2];
    }

    static void While()
    {
        Pair[] ps = new Pair[4];
        int i = 0;
        while (i < ps.Length)
        {
            ref Pair p = ref ps[i++];
            if (i == 2) continue;
            p.X = i;
            ref int y = ref p.Y;
            y = p.X * 2;
            y++;
        }
        int sum = 0;
        foreach (Pair p in ps) sum = sum * 10 + p.X + p.Y;
        Console.WriteLine("while: " + sum);
    }

    static void Strings()
    {
        Crate crate = new Crate();
        ref string name = ref crate.Name;
        name ??= "a";
        name += "b";
        Crate other = crate;
        crate = new Crate();
        name += "c";
        Console.WriteLine("strings: " + other.Name + " " + (crate.Name == null));
    }

    public static void Run()
    {
        AliasIndex();
        AliasArray();
        AliasField(1);
        LocalFunction();
        int[] arr = new int[3];
        int[] first = arr;
        int index = 1;
        RefParam(ref arr, ref index);
        Console.WriteLine("ref param: " + first[1] + " " + arr[1] + arr[2] + " " + index);
        Swap();
        InSwitch(1);
        InSwitch(2);
        Calls();
        Console.WriteLine("generic: " + Generic(new[] { 1, 2 }, 9) + Generic(new[] { "a", "b" }, "c"));
        Nullable();
        Goto();
        Crate crate = new Crate();
        Console.WriteLine("try: " + Try(crate) + " " + crate.Big + " " + crate.Value.X);
        While();
        Strings();
    }
}
