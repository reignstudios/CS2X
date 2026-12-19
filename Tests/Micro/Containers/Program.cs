using System;

// A container a program writes for the Micro runtime: it owns the array it keeps its items in and
// frees it in Dispose, and it does not own the items, which whoever made them frees. "using"
// calls Dispose where the block ends, also when an exception passes it.

class Stack<T> : IDisposable
{
    private T[] items;
    private int count;

    public Stack(int capacity)
    {
        items = new T[capacity];
    }

    public int Count { get { return count; } }

    public void Push(T item)
    {
        if (count == items.Length) Array.Resize(ref items, count * 2);
        items[count] = item;
        count++;
    }

    public T Pop()
    {
        count--;
        return items[count];
    }

    public T this[int index] { get { return items[index]; } }

    // A struct: foreach over the stack makes no object.
    public Enumerator GetEnumerator() { return new Enumerator(this); }

    public struct Enumerator
    {
        private readonly Stack<T> stack;
        private int index;

        public Enumerator(Stack<T> stack)
        {
            this.stack = stack;
            index = stack.count;
            Current = default(T);
        }

        public T Current { get; private set; }

        public bool MoveNext()
        {
            if (index == 0) return false;
            index--;
            Current = stack.items[index];
            return true;
        }
    }

    public void Dispose()
    {
        GC.Free(items);
        items = null;
        count = 0;
    }
}

class Name
{
    public string Text;
    public int Number;
}

struct Pair
{
    public Name Left;
    public Name Right;
}

static class Registry
{
    // An object of a static field lives as long as the program, unless the program frees it.
    public static readonly int[] Squares = new int[5];
    public static Name Default = new Name();

    static Registry()
    {
        for (int i = 0; i < Squares.Length; i++) Squares[i] = i * i;
        Default.Text = "default";
    }
}

static class Program
{
    static void Label(string name, int value)
    {
        Console.Write(name);
        Console.Write(": ");
        Console.WriteLine(value);
    }

    [CS2X.ReturnsNew]
    static Name NewName(string prefix, int number)
    {
        Name name = new Name();
        string digits = number.ToString();
        name.Text = prefix + digits;
        name.Number = number;
        GC.Free(digits);
        return name;
    }

    // Frees a name and the text it owns.
    static void Free(Name name)
    {
        GC.Free(name.Text);
        GC.Free(name);
    }

    static void Throws(Stack<int> stack)
    {
        using (Stack<int> scratch = new Stack<int>(2))
        {
            scratch.Push(stack.Count);
            throw new InvalidOperationException("thrown inside using");
        }
    }

    static void Main()
    {
        // Two objects live from the start: those of the static fields.
        Label("live at start", GC.GetLiveObjectCount());
        Label("squares", Registry.Squares[4]);
        Console.WriteLine(Registry.Default.Text);

        // Numbers: the stack owns its array and nothing else
        Stack<int> numbers = new Stack<int>(2);
        for (int i = 1; i <= 10; i++) numbers.Push(i * 3);
        Label("count", numbers.Count);
        int sum = 0;
        foreach (int number in numbers) sum += number;
        Label("sum", sum);
        Label("popped", numbers.Pop());
        Label("live with numbers", GC.GetLiveObjectCount());
        numbers.Dispose();
        GC.Free(numbers);
        Label("live without them", GC.GetLiveObjectCount());

        // Objects in a container: the program frees each, then the container
        using (Stack<Name> names = new Stack<Name>(4))
        {
            for (int i = 0; i < 6; i++)
            {
                Name name = NewName("name", i);
                names.Push(name);
            }
            Label("live with names", GC.GetLiveObjectCount());
            foreach (Name name in names)
            {
                Console.Write(name.Text);
                Console.Write(' ');
            }
            Console.WriteLine();
            while (names.Count > 0)
            {
                Name name = names.Pop();
                Free(name);
            }
            Label("live with an empty stack", GC.GetLiveObjectCount());
            GC.Free(names);
        }
        Label("live after using", GC.GetLiveObjectCount());

        // A struct that refers to objects owns nothing by itself
        Pair pair;
        pair.Left = NewName("left", 1);
        pair.Right = NewName("right", 2);
        Console.Write(pair.Left.Text);
        Console.Write(' ');
        Console.WriteLine(pair.Right.Text);
        Free(pair.Left);
        Free(pair.Right);

        // An array of arrays
        int[][] rows = new int[3][];
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i] = new int[i + 1];
            rows[i][i] = i + 1;
        }
        Label("rows", rows[0][0] + rows[1][1] + rows[2][2]);
        for (int i = 0; i < rows.Length; i++) GC.Free(rows[i]);
        GC.Free(rows);

        // An exception that passes a using block: Dispose runs, and the catch frees the exception
        Stack<int> outer = new Stack<int>(1);
        outer.Push(1);
        try
        {
            Throws(outer);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e.Message);
            GC.Free(e);
        }
        outer.Dispose();
        GC.Free(outer);

        // Freeing null does nothing
        Name nothing = null;
        GC.Free(nothing);

        // What is left: the "scratch" stack of Throws, which nothing freed (its array was
        // freed by Dispose), and the two objects of the static fields.
        Label("live at end", GC.GetLiveObjectCount());
        GC.Free(Registry.Squares);
        GC.Free(Registry.Default);
        Label("live without the static objects", GC.GetLiveObjectCount());
    }
}
