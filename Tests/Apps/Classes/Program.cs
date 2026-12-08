using System;

// Classes: fields, constructors and chaining, auto-properties, static members, static constructors,
// constants, reference semantics, nested types and object graphs kept alive by the collector.
public class Account
{
    public const int MaxDeposit = 1000;
    public static readonly string Bank = "CS2X Bank";
    private static int nextId = 1;
    public static int Count { get; private set; }

    private readonly int id;
    private int balance;
    private int deposits = 0;
    public string Owner { get; set; }
    public bool Frozen { get; set; } = false;
    public int Limit { get; } = 500;

    public Account(string owner) : this(owner, 0)
    {
    }

    public Account(string owner, int balance)
    {
        id = nextId++;
        Owner = owner;
        this.balance = balance;
        Count++;
    }

    public int Id
    {
        get { return id; }
    }

    public int Balance
    {
        get { return balance; }
    }

    public int Deposits => deposits;

    public bool Deposit(int amount)
    {
        if (Frozen || amount <= 0 || amount > MaxDeposit) return false;
        balance += amount;
        deposits++;
        return true;
    }

    public bool TransferTo(Account target, int amount)
    {
        if (amount > balance + Limit) return false;
        balance -= amount;
        target.balance += amount;
        return true;
    }

    public string Describe()
    {
        return "#" + id + " " + Owner + ": " + balance;
    }
}

public class Node
{
    public int Value;
    public Node Next;

    public Node(int value, Node next)
    {
        Value = value;
        Next = next;
    }
}

public class Stack
{
    private Node top;
    public int Count { get; private set; }

    public void Push(int value)
    {
        top = new Node(value, top);
        Count++;
    }

    public int Pop()
    {
        Node node = top;
        top = node.Next;
        Count--;
        return node.Value;
    }

    public bool IsEmpty
    {
        get { return top == null; }
    }
}

public static class Registry
{
    public static int Initialized;
    public static readonly int[] Table = new int[4];
    public static string Log = "";

    static Registry()
    {
        Log += "Registry;";
        for (int i = 0; i < Table.Length; i++) Table[i] = i * i;
        Initialized = 1;
    }

    public static int Lookup(int index)
    {
        return Table[index];
    }
}

public class Lazy
{
    public static int Created = Announce("Lazy.Created");
    public int Value = 5;

    // An explicit static constructor makes the initialization point exact: the first use of the type.
    static Lazy()
    {
    }

    private static int Announce(string name)
    {
        Registry.Log += name + ";";
        return 42;
    }
}

public class Outer
{
    public class Inner
    {
        public int Value;

        public Inner(int value)
        {
            Value = value;
        }
    }

    private Inner inner = new Inner(3);
    public Inner Other { get; set; }

    public int Total()
    {
        return inner.Value + (Other == null ? 0 : Other.Value);
    }
}

public class Matrix
{
    private readonly int[] cells;
    public int Size { get; }

    public Matrix(int size)
    {
        Size = size;
        cells = new int[size * size];
    }

    public int this[int row, int column]
    {
        get { return cells[row * Size + column]; }
        set { cells[row * Size + column] = value; }
    }

    public int Trace()
    {
        int sum = 0;
        for (int i = 0; i < Size; i++) sum += this[i, i];
        return sum;
    }
}

public static class Program
{
    private static int Fibonacci(int n)
    {
        return n < 2 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    private static void Rename(Account account, string owner)
    {
        account.Owner = owner;
    }

    public static void Main()
    {
        Console.WriteLine(Account.Bank);
        Console.WriteLine(Account.Count);
        Account alice = new Account("Alice", 100);
        Account bob = new Account("Bob");
        Console.WriteLine(Account.Count);
        Console.WriteLine(alice.Describe());
        Console.WriteLine(bob.Describe());

        Console.WriteLine(alice.Deposit(50));
        Console.WriteLine(alice.Deposit(Account.MaxDeposit + 1));
        Console.WriteLine(alice.Deposit(-1));
        Console.WriteLine(alice.TransferTo(bob, 120));
        Console.WriteLine(alice.TransferTo(bob, 10000));
        bob.Frozen = true;
        Console.WriteLine(bob.Deposit(1));
        Console.WriteLine(alice.Balance);
        Console.WriteLine(bob.Balance);
        Console.WriteLine(alice.Deposits + bob.Deposits);
        Console.WriteLine(alice.Id + bob.Id);
        Console.WriteLine(bob.Limit);

        Account same = alice;
        Rename(same, "Alicia");
        Console.WriteLine(alice.Owner);
        Console.WriteLine(same == alice);
        Console.WriteLine(alice == bob);
        Console.WriteLine(alice.Equals(same));
        Console.WriteLine(alice.ToString());

        Account carol = new Account("Carol") { Frozen = true, Owner = "Caroline" };
        Console.WriteLine(carol.Describe());
        Console.WriteLine(carol.Frozen);

        Stack stack = new Stack();
        for (int i = 1; i <= 5; i++) stack.Push(i * i);
        Console.WriteLine(stack.Count);
        int sum = 0;
        while (!stack.IsEmpty) sum = sum * 2 + stack.Pop();
        Console.WriteLine(sum);

        Console.WriteLine(Registry.Log);
        Console.WriteLine(Registry.Lookup(3));
        Console.WriteLine(Registry.Initialized);
        Console.WriteLine(new Lazy().Value + Lazy.Created);
        Console.WriteLine(Registry.Log);

        Outer outer = new Outer();
        Console.WriteLine(outer.Total());
        outer.Other = new Outer.Inner(10);
        outer.Other.Value++;
        Console.WriteLine(outer.Total());

        Matrix matrix = new Matrix(3);
        for (int row = 0; row < matrix.Size; row++)
        {
            for (int column = 0; column < matrix.Size; column++) matrix[row, column] = row * 3 + column;
        }
        matrix[1, 1] += 100;
        matrix[2, 2]++;
        Console.WriteLine(matrix.Trace());

        Console.WriteLine(Fibonacci(20));

        // Enough garbage to make the collector run many times while a live list is kept.
        Node keep = null;
        for (int i = 0; i < 200000; i++)
        {
            Node garbage = new Node(i, null);
            if (i % 1000 == 0) keep = new Node(garbage.Value, keep);
        }
        int length = 0;
        long total = 0;
        for (Node node = keep; node != null; node = node.Next)
        {
            length++;
            total += node.Value;
        }
        Console.WriteLine(length);
        Console.WriteLine(total);
    }
}
