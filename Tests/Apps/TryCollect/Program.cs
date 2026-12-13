using System;

// References held by a method with a try statement, across garbage collections.
//
// The locals of such a method must be where the collector finds them, whatever the method does
// to keep them across the jump of an exception: reference locals, references inside struct
// locals and struct parameters, locals whose address the method takes, the exception that is
// caught, and the one that is on its way while a finally block runs. Every method here collects
// inside the try block, in the method that throws, in the catch block, in the finally block and
// after the statement, and then reads what it holds.
//
// Collect() collects and then allocates objects of the sizes the program uses, with other
// values in them: an object the collector freed although the method still holds it is then
// one of those, and the sums that are printed differ.

public sealed class Node
{
    public int Value;
    public Node Next;
    public string Name;

    public Node(int value, Node next)
    {
        Value = value;
        Next = next;
        Name = "n" + value;
    }
}

// A struct with references in it.
public struct Holder
{
    public Node First;
    public string Text;
    public int Number;
    public int[] Numbers;

    public void Fill(int seed)
    {
        First = Program.Chain(seed, 3);
        Text = "text" + seed;
        Number = seed;
        Numbers = Program.Numbers(seed);
    }

    public int Sum()
    {
        return Program.Total(First) + Program.Length(Text) + Number + Program.Total(Numbers);
    }
}

// A struct with a struct with references in it.
public struct Outer
{
    public long Tag;
    public Holder Inner;
    public Node Last;

    public int Sum()
    {
        return (int)Tag + Inner.Sum() + Program.Total(Last);
    }
}

public sealed class Resource : IDisposable
{
    public Node Held;
    public static int Disposed;

    public Resource(int seed)
    {
        Held = Program.Chain(seed, 2);
    }

    public void Dispose()
    {
        Program.Collect();
        Disposed += Program.Total(Held);
    }
}

public struct Scope : IDisposable
{
    public Node Held;
    public static int Disposed;

    public Scope(int seed)
    {
        Held = Program.Chain(seed, 2);
    }

    public void Dispose()
    {
        Program.Collect();
        Disposed += Program.Total(Held);
    }
}

public static class Program
{
    public static int Junk;

    public static Node Chain(int seed, int count)
    {
        Node node = null;
        for (int i = 0; i < count; i++) node = new Node(seed + i, node);
        return node;
    }

    public static int[] Numbers(int seed)
    {
        int[] numbers = new int[4];
        for (int i = 0; i < numbers.Length; i++) numbers[i] = seed * (i + 1);
        return numbers;
    }

    public static int Total(Node node)
    {
        int total = 0;
        while (node != null)
        {
            total += node.Value + node.Name.Length;
            node = node.Next;
        }
        return total;
    }

    public static int Total(int[] numbers)
    {
        int total = 0;
        if (numbers != null)
        {
            foreach (int number in numbers) total += number;
        }
        return total;
    }

    public static int Length(string text)
    {
        return text == null ? 0 : text.Length;
    }

    // Collects, makes what was freed into other objects of the same sizes, and collects those.
    public static void Collect()
    {
        GC.Collect();
        for (int i = 0; i < 16; i++)
        {
            Node junk = Chain(7000 + i * 7, 4);
            int[] numbers = Numbers(-1000 - i);
            string text = "junk" + (i * 37 % 1000) + "x";
            object held = new Node(-5000 - i, null);
            Exception exception = new InvalidOperationException("junk " + i);
            Junk += junk.Value + numbers[0] + text.Length + ((Node)held).Value + exception.Message.Length;
        }
        GC.Collect();
    }

    private static int Fail(int n)
    {
        Collect();
        if (n > 0) throw new InvalidOperationException("fail " + n);
        return n;
    }

    private static int Sum(Holder holder)
    {
        return holder.Sum();
    }

    private static void Replace(ref Node node, int seed)
    {
        node = Chain(seed, 2);
    }

    private static void Fresh(out string text, int seed)
    {
        text = "fresh" + seed;
    }

    private static void Refill(ref Holder holder, int seed)
    {
        holder.Fill(seed);
    }

    // Reference locals.
    private static int References(int n)
    {
        Node list = Chain(10, 3);
        string text = "start" + n;
        int[] numbers = Numbers(3);
        object held = new Node(40 + n, null);
        int result = 0;
        try
        {
            list = Chain(20 + n, 4);
            text = "inside" + n;
            Collect();
            numbers = Numbers(5 + n);
            held = new Node(50 + n, null);
            result += Total(list) + text.Length;
            Fail(n);
            list = Chain(30, 2);
            text = "end";
            Collect();
        }
        catch (InvalidOperationException e)
        {
            Collect();
            result += Total(list) + text.Length + Total(numbers) + ((Node)held).Value + e.Message.Length;
        }
        finally
        {
            Collect();
            result += Total(list) * 2 + text.Length + Total(numbers) + ((Node)held).Value;
        }
        Collect();
        return result + Total(list) + text.Length + Total(numbers) + ((Node)held).Value;
    }

    // Struct locals with references in them.
    private static int Structs(int n)
    {
        Holder holder = new Holder();
        Outer outer = new Outer();
        Holder[] holders = new Holder[2];
        int result = 0;
        holder.Fill(1);
        try
        {
            holder.Fill(10 + n);
            outer.Inner = holder;
            outer.Tag = 7;
            outer.Last = Chain(60 + n, 2);
            holders[1] = holder;
            Collect();
            result += Sum(holder) + outer.Sum();
            Fail(n);
            holder.Fill(100);
            outer.Inner.Fill(200);
            Collect();
        }
        catch (InvalidOperationException)
        {
            Collect();
            result += Sum(holder) + outer.Sum() + holders[1].Sum();
            holder.Text = "caught" + n;
        }
        finally
        {
            Collect();
            result += holder.Sum() + Sum(outer.Inner) + Total(outer.Last);
        }
        Collect();
        return result + Sum(holder) + outer.Sum() + holders[1].Sum() + holders[0].Sum();
    }

    // Parameters: a struct the method changes, a reference the method assigns, and ones it only reads.
    private static int Parameters(Holder changed, Node assigned, Holder read, Node kept, int n)
    {
        int result = 0;
        try
        {
            changed.Fill(20 + n);
            assigned = Chain(70 + n, 3);
            Collect();
            result += changed.Sum() + Total(assigned);
            Fail(n);
            changed = read;
            assigned = kept;
        }
        catch (InvalidOperationException)
        {
            Collect();
            result += Sum(changed) + Total(assigned) + read.Sum() + Total(kept);
        }
        finally
        {
            Collect();
            result += changed.Sum() + Total(assigned);
        }
        Collect();
        return result + Sum(changed) + Total(assigned) + Sum(read) + Total(kept);
    }

    // Locals whose address the method takes.
    private static int ByReference(int n)
    {
        Node node = Chain(5, 2);
        string text = "none";
        Holder holder = new Holder();
        int result = 0;
        try
        {
            Replace(ref node, 80 + n);
            Fresh(out text, n);
            Refill(ref holder, 30 + n);
            Collect();
            result += Total(node) + text.Length + holder.Sum();
            Fail(n);
            Replace(ref node, 0);
            Fresh(out text, 0);
        }
        catch (InvalidOperationException)
        {
            Collect();
            result += Total(node) + text.Length + holder.Sum();
            Replace(ref node, 90 + n);
        }
        finally
        {
            Collect();
            Fresh(out text, 1000 + n);
            result += Total(node) + text.Length + holder.Sum();
        }
        Collect();
        return result + Total(node) + text.Length + Sum(holder);
    }

    // try statements inside each other and in a loop, an exception that passes a finally block
    // that collects, and one that is thrown again.
    private static int Nested(int n)
    {
        Node outerList = Chain(1, 2);
        int result = 0;
        for (int round = 0; round < 3; round++)
        {
            Node roundList = Chain(40 + round, 2);
            Holder holder = new Holder();
            try
            {
                holder.Fill(round + n);
                try
                {
                    try
                    {
                        outerList = Chain(50 + round, 3);
                        Fail(round == 1 ? 0 : n);
                        result += 1;
                    }
                    finally
                    {
                        // An exception may be on its way here.
                        Collect();
                        result += Total(roundList) + holder.Sum();
                    }
                }
                catch (InvalidOperationException e)
                {
                    Collect();
                    result += e.Message.Length + Total(outerList);
                    if (round == 2) throw;
                }
            }
            catch (InvalidOperationException again)
            {
                Collect();
                result += again.Message.Length * 100 + Total(roundList) + Sum(holder);
            }
            finally
            {
                Collect();
                result += Total(outerList);
            }
        }
        return result + Total(outerList);
    }

    // What is lowered to a try statement, or passes one: using, foreach and lock.
    private static int Statements(int n)
    {
        Node[] nodes = new Node[3];
        object gate = new object();
        Holder holder = new Holder();
        int result = 0;
        for (int i = 0; i < nodes.Length; i++) nodes[i] = Chain(i + n, 2);
        try
        {
            using (Resource resource = new Resource(11 + n))
            using (Scope scope = new Scope(13 + n))
            {
                holder.Fill(n);
                foreach (Node node in nodes)
                {
                    lock (gate)
                    {
                        Collect();
                        result += Total(node) + Total(resource.Held) + Total(scope.Held);
                    }
                }
                Fail(n);
                result += 1;
            }
        }
        catch (InvalidOperationException e)
        {
            Collect();
            result += e.Message.Length + holder.Sum();
        }
        finally
        {
            Collect();
            foreach (Node node in nodes) result += Total(node);
        }
        return result + holder.Sum() + Resource.Disposed + Scope.Disposed;
    }

    private static int Counted(int value)
    {
        Collect();
        return value;
    }

    // Objects that only the expression holds while a call in it collects.
    private static int Expressions(int n)
    {
        int result = 0;
        try
        {
            result = Total(Chain(3 + n, 3)) + Counted(5) + Total(Chain(4 + n, 2)) + ("a" + n).Length + Counted(7) + Total(Numbers(n + 2));
            result += Fail(n) + Total(Chain(9, 2));
        }
        catch (InvalidOperationException e)
        {
            result += (e.Message + Counted(1)).Length + Total(Chain(6, 2));
        }
        return result;
    }

    public static int Main()
    {
        for (int n = 0; n < 3; n++)
        {
            Console.WriteLine("references " + n + ": " + References(n));
            Console.WriteLine("structs " + n + ": " + Structs(n));
            Holder read = new Holder();
            read.Fill(4 + n);
            Console.WriteLine("parameters " + n + ": " + Parameters(new Holder(), Chain(2, 2), read, Chain(8, 2), n));
            Console.WriteLine("by reference " + n + ": " + ByReference(n));
            Console.WriteLine("nested " + n + ": " + Nested(n));
            Console.WriteLine("statements " + n + ": " + Statements(n));
            Console.WriteLine("expressions " + n + ": " + Expressions(n));
        }
        return 0;
    }
}
