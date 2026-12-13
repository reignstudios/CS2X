using System;

// The using statement and the using declaration: what is disposed, when, and in which order,
// compared with what .NET prints. Classes (sealed, with a virtual Dispose, with an explicit
// interface implementation) and structs; leaving the block by falling out, return, break,
// continue, goto and an exception; null resources; exceptions thrown by Dispose itself.
public static class Log
{
    public static string Text = "";

    public static void Add(string entry)
    {
        Text = Text.Length == 0 ? entry : Text + " " + entry;
    }

    public static void Flush(string title)
    {
        Console.WriteLine(title + ": " + Text);
        Text = "";
    }
}

public sealed class Handle : IDisposable
{
    private readonly string name;
    public int Uses;

    public Handle(string name)
    {
        this.name = name;
        Log.Add("+" + name);
    }

    public string Name
    {
        get { return name; }
    }

    public void Dispose()
    {
        Log.Add("-" + name);
    }
}

// Not sealed, Dispose is virtual: the call goes through the virtual table.
public class Stream : IDisposable
{
    protected readonly string name;

    public Stream(string name)
    {
        this.name = name;
        Log.Add("+" + name);
    }

    public virtual void Dispose()
    {
        Log.Add("-stream:" + name);
    }
}

public class BufferedStream : Stream
{
    public BufferedStream(string name) : base(name)
    {
    }

    public override void Dispose()
    {
        Log.Add("-flush:" + name);
        base.Dispose();
    }
}

// Not sealed, Dispose is not virtual: a direct call.
public class Connection : IDisposable
{
    public bool Closed;

    public void Dispose()
    {
        Closed = true;
        Log.Add("-connection");
    }
}

// Dispose is only reachable through the interface.
public sealed class Hidden : IDisposable
{
    void IDisposable.Dispose()
    {
        Log.Add("-hidden");
    }
}

public struct Scope : IDisposable
{
    private readonly string name;
    public int Count;

    public Scope(string name)
    {
        this.name = name;
        Count = 0;
        Log.Add("+" + name);
    }

    public void Touch()
    {
        Count++;
    }

    public void Dispose()
    {
        Log.Add("-" + name + "#" + Count);
    }
}

public struct Counter : IDisposable
{
    public static int Disposed;
    public int Value;

    public void Dispose()
    {
        Disposed += Value;
    }
}

public sealed class Faulty : IDisposable
{
    private readonly string name;

    public Faulty(string name)
    {
        this.name = name;
    }

    public void Dispose()
    {
        Log.Add("-" + name + "!");
        throw new InvalidOperationException("dispose of " + name);
    }
}

// Its Dispose is seen on the console.
public sealed class Loud : IDisposable
{
    public void Dispose()
    {
        Console.WriteLine("loud is disposed");
    }
}

// Its Dispose uses try/catch itself, while an exception may be passing.
public sealed class Careful : IDisposable
{
    public void Dispose()
    {
        try
        {
            throw new NotSupportedException("inside dispose");
        }
        catch (NotSupportedException exception)
        {
            Log.Add("-careful(" + exception.Message + ")");
        }
    }
}

public sealed class Holder<T> where T : IDisposable
{
    private readonly T item;

    public Holder(T item)
    {
        this.item = item;
    }

    public void Release()
    {
        using (item)
        {
            Log.Add("release");
        }
    }
}

public sealed class Owner
{
    private readonly Handle first;
    private static readonly int created = Create();

    private static int Create()
    {
        using (Handle handle = new Handle("static"))
        {
            return handle.Name.Length;
        }
    }

    public static int Created
    {
        get { return created; }
    }

    public Owner()
    {
        using (Handle temporary = new Handle("ctor"))
        {
            first = new Handle("kept");
        }
    }

    public string Kept
    {
        get { return first.Name; }
    }
}

public static class Program
{
    private static void Fail(string message)
    {
        throw new InvalidOperationException(message);
    }

    // ---- Order ----------------------------------------------------------------------------------

    private static void Order()
    {
        using (Handle a = new Handle("a"))
        {
            Log.Add("body");
            a.Uses++;
        }
        Log.Flush("statement");

        using (Handle a = new Handle("a"))
        using (Handle b = new Handle("b"))
        {
            using (Handle c = new Handle("c"))
            {
                Log.Add("inner");
            }
            Log.Add("outer");
        }
        Log.Flush("nested");

        using (Handle a = new Handle("a"), b = new Handle("b"), c = new Handle("c"))
        {
            Log.Add(a.Name + b.Name + c.Name);
        }
        Log.Flush("three in one");

        {
            using Handle a = new Handle("a");
            Log.Add("one");
            using Handle b = new Handle("b");
            Log.Add("two");
            {
                using Handle c = new Handle("c");
                Log.Add("three");
            }
            Log.Add("four");
        }
        Log.Flush("declarations");

        using (new Handle("unnamed"))
        {
            Log.Add("body");
        }
        Log.Flush("expression");

        using (Handle a = new Handle("a"))
        {
        }
        Log.Flush("empty body");

        using (Handle a = new Handle("a")) Log.Add("no braces");
        Log.Flush("single statement");
    }

    // ---- Kinds of resources ---------------------------------------------------------------------

    private static void Kinds()
    {
        using (Stream stream = new Stream("plain"))
        {
            Log.Add("body");
        }
        using (Stream stream = new BufferedStream("buffered"))
        {
            Log.Add("body");
        }
        using (BufferedStream stream = new BufferedStream("exact"))
        {
            Log.Add("body");
        }
        Log.Flush("virtual");

        Connection connection = new Connection();
        using (connection)
        {
            Log.Add("open:" + connection.Closed);
        }
        Log.Add("closed:" + connection.Closed);
        Log.Flush("not virtual");

        using (Hidden hidden = new Hidden())
        {
            Log.Add("body");
        }
        Log.Flush("explicit");

        using (Scope scope = new Scope("s"))
        {
            Log.Add("count:" + scope.Count);
        }
        Log.Flush("struct");

        // A method that changes the struct changes the variable that is disposed.
        using (Scope scope = new Scope("m"))
        {
            scope.Touch();
            scope.Touch();
            Log.Add("count:" + scope.Count);
        }
        Log.Flush("struct changed in the block");

        using (Scope outer = new Scope("outer"), inner = new Scope("inner"))
        {
            Log.Add("body");
        }
        Log.Flush("two structs");

        {
            using Scope scope = new Scope("declared");
            Log.Add("body");
        }
        Log.Flush("struct declaration");

        // "using (expression)" disposes a copy of a struct, made when the statement is entered.
        Scope kept = new Scope("copy");
        kept.Touch();
        using (kept)
        {
            kept.Touch();
            kept.Touch();
            Log.Add("count:" + kept.Count);
        }
        Log.Add("after:" + kept.Count);
        Log.Flush("struct expression");

        // The same for a reference: assigning the variable does not change what is disposed.
        Handle handle = new Handle("first");
        using (handle)
        {
#pragma warning disable CS0728 // the assignment is the point of this test
            handle = new Handle("second");
#pragma warning restore CS0728
            Log.Add("now:" + handle.Name);
        }
        Log.Flush("reassigned");

        Counter.Disposed = 0;
        for (int i = 1; i <= 100; i++)
        {
            Counter counter = new Counter();
            counter.Value = i;
            using (counter)
            {
            }
        }
        Console.WriteLine("counters: " + Counter.Disposed);
    }

    // ---- Null -----------------------------------------------------------------------------------

    private static Handle Maybe(bool create)
    {
        return create ? new Handle("maybe") : null;
    }

    private static void Nulls()
    {
        using (Handle none = null)
        {
            Log.Add("body:" + (none == null));
        }
        Log.Flush("null variable");

        using (Handle some = Maybe(true), none = Maybe(false))
        {
            Log.Add("body:" + (some != null) + (none == null));
        }
        Log.Flush("null from a call");

        Stream stream = null;
        using (stream)
        {
            Log.Add("body");
        }
        Log.Flush("null expression");

        using (null)
        {
            Log.Add("body");
        }
        Log.Flush("null literal");

        {
            using Handle none = Maybe(false);
            Log.Add("body");
        }
        Log.Flush("null declaration");

        try
        {
            using (Handle none = Maybe(false))
            {
                Fail("with null");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("null and an exception");
    }

    // ---- Leaving the block ----------------------------------------------------------------------

    private static string Describe(Handle handle)
    {
        Log.Add("describe");
        return "<" + handle.Name + ">";
    }

    private static string EarlyReturn(int mode)
    {
        using (Handle a = new Handle("a"))
        {
            if (mode == 0) return "zero";
            using (Handle b = new Handle("b"))
            {
                // The value is computed before anything is disposed.
                if (mode == 1) return Describe(b);
                Log.Add("stay");
            }
            if (mode == 2) return Describe(a);
        }
        return "end";
    }

    private static int ReturnFromDeclaration(int value)
    {
        using Scope scope = new Scope("r");
        if (value < 0) return -1;
        using Handle handle = new Handle("h");
        return value * 2;
    }

    private static void ReturnVoid(bool early)
    {
        using (Handle a = new Handle("a"))
        {
            if (early) return;
            Log.Add("late");
        }
    }

    private static void Loops()
    {
        for (int i = 0; i < 5; i++)
        {
            using (Handle handle = new Handle("i" + i))
            {
                if (i == 1) continue;
                if (i == 3) break;
                Log.Add("body" + i);
            }
        }
        Log.Flush("break and continue");

        int rounds = 0;
        while (true)
        {
            using Handle handle = new Handle("w" + rounds);
            rounds++;
            if (rounds < 3) continue;
            break;
        }
        Log.Flush("declaration in a loop");

        for (int i = 0; i < 2; i++)
        {
            using (Handle outer = new Handle("o" + i))
            {
                for (int j = 0; j < 3; j++)
                {
                    using (Handle inner = new Handle("n" + j))
                    {
                        if (j == 1) break;
                    }
                }
                if (i == 0) continue;
                Log.Add("end");
            }
        }
        Log.Flush("nested loops");

        int k = 0;
        switch (k)
        {
            case 0:
                using (Handle handle = new Handle("case"))
                {
                    break;
                }
        }
        Log.Flush("break out of a switch");

        int attempts = 0;
    again:
        using (Handle handle = new Handle("g" + attempts))
        {
            attempts++;
            if (attempts < 3) goto again;
            goto done;
        }
    done:
        Log.Flush("goto");
    }

    // ---- Exceptions -----------------------------------------------------------------------------

    private static void Deep(int levels)
    {
        using (Handle handle = new Handle("d" + levels))
        {
            if (levels == 0) Fail("bottom");
            Deep(levels - 1);
            Log.Add("not reached");
        }
    }

    private static void Sum(int levels)
    {
        Counter counter = new Counter();
        counter.Value = levels;
        using (counter)
        {
            if (levels == 0) Fail("sum");
            Sum(levels - 1);
        }
    }

    private static void Exceptions()
    {
        try
        {
            using (Handle a = new Handle("a"))
            {
                Fail("in the block");
                Log.Add("not reached");
            }
        }
        catch (InvalidOperationException exception)
        {
            // Dispose has run before the handler.
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("thrown inside");

        try
        {
            using (Handle a = new Handle("a"))
            using (Scope s = new Scope("s"))
            using (Stream b = new BufferedStream("b"))
            {
                Fail("three");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("order when thrown");

        try
        {
            Deep(3);
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("through four calls");

        Counter.Disposed = 0;
        try
        {
            Sum(1000);
        }
        catch (InvalidOperationException)
        {
        }
        Console.WriteLine("through a thousand calls: " + Counter.Disposed);

        // The resource expression throws: there is nothing to dispose yet.
        try
        {
            using (Handle a = new Handle("a"), b = Broken())
            {
                Log.Add("not reached");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("second resource fails");

        // try inside using: the handler runs, the resource is still open, and is disposed at the end.
        using (Handle a = new Handle("a"))
        {
            try
            {
                Fail("handled inside");
            }
            catch (InvalidOperationException exception)
            {
                Log.Add("caught:" + exception.Message);
            }
            Log.Add("still open");
        }
        Log.Flush("try inside using");

        // using inside try/finally: Dispose, then finally, then the handler further out.
        try
        {
            try
            {
                using (Handle a = new Handle("a"))
                {
                    Fail("with finally");
                }
            }
            finally
            {
                Log.Add("finally");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("using inside try/finally");

        // A local changed inside the block keeps its value in the handler.
        int progress = 0;
        try
        {
            using (Scope s = new Scope("s"))
            {
                progress = 1;
                Fail("progress");
                progress = 2;
            }
        }
        catch (InvalidOperationException)
        {
            progress += 10;
        }
        Log.Add("progress:" + progress);
        Log.Flush("locals");

        // Rethrown from a handler inside the block.
        try
        {
            using (Handle a = new Handle("a"))
            {
                try
                {
                    Fail("again");
                }
                catch (InvalidOperationException)
                {
                    Log.Add("first");
                    throw;
                }
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("second:" + exception.Message);
        }
        Log.Flush("rethrow");

        // An exception that is caught leaves the resources further out alone.
        using (Handle outer = new Handle("outer"))
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    using (Handle inner = new Handle("inner" + i))
                    {
                        if (i == 0) Fail("once");
                        Log.Add("body" + i);
                    }
                }
                catch (InvalidOperationException)
                {
                    Log.Add("caught");
                }
            }
        }
        Log.Flush("caught in a loop");
    }

    private static Handle Broken()
    {
        throw new InvalidOperationException("no resource");
    }

    private static void ThrowingDispose()
    {
        try
        {
            using (Faulty faulty = new Faulty("f"))
            {
                Log.Add("body");
            }
            Log.Add("not reached");
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("dispose throws");

        // Thrown while another exception passes: the new one replaces it.
        try
        {
            using (Handle a = new Handle("a"))
            using (Faulty faulty = new Faulty("f"))
            using (Handle b = new Handle("b"))
            {
                Fail("original");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("dispose throws while unwinding");

        try
        {
            using (Faulty first = new Faulty("f1"))
            using (Faulty second = new Faulty("f2"))
            {
                Log.Add("body");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("two disposes throw");

        // A Dispose that catches its own exception does not disturb the one that is passing.
        try
        {
            using (Careful careful = new Careful())
            {
                Fail("passing");
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        Log.Flush("dispose with a try of its own");

        try
        {
            using (Faulty faulty = new Faulty("f"))
            {
                return;
            }
        }
        catch (InvalidOperationException exception)
        {
            Log.Add("caught:" + exception.Message);
        }
        finally
        {
            Log.Flush("dispose throws on return");
        }
    }

    // ---- Generics, Type Classes, closures -------------------------------------------------------

    private static void Use<T>(T resource) where T : IDisposable
    {
        using (resource)
        {
            Log.Add("generic");
        }
    }

    private static T Same<T>(T value) where T : IDisposable
    {
        Log.Add("same");
        return value;
    }

    private static void Close(IDisposable resource)
    {
        using (resource)
        {
            Log.Add("type class");
        }
    }

    private static void Others()
    {
        Use(new Handle("h"));
        Use(new Scope("s"));
        Use<Stream>(new BufferedStream("b"));
        Log.Flush("generic method");

        using (Connection connection = Same(new Connection()))
        using (Scope scope = Same(new Scope("s")))
        {
            Log.Add("body");
        }
        Log.Flush("generic result");

        Close(new Handle("h"));
        Close(new Scope("s"));
        Close(new Hidden());
        Log.Flush("interface parameter");

        new Holder<Handle>(new Handle("held")).Release();
        new Holder<Scope>(new Scope("held")).Release();
        Log.Flush("generic class");

        // A resource captured by a local function lives in the closure.
        using (Handle captured = new Handle("captured"))
        {
            string Name()
            {
                return captured.Name;
            }
            Log.Add("name:" + Name());
        }
        Log.Flush("closure");

        for (int i = 0; i < 2; i++)
        {
            using Scope scope = new Scope("loop" + i);
            int Count()
            {
                return scope.Count + i;
            }
            Log.Add("count:" + Count());
        }
        Log.Flush("closure in a loop");

        Log.Add("static:" + Owner.Created);
        Owner owner = new Owner();
        Log.Add(owner.Kept);
        Log.Flush("constructors");
    }

    public static void Main()
    {
        // A "using" in a static initializer. CS2X runs it before Main, and .NET at this first use of the type.
        Log.Add("static:" + Owner.Created);
        Log.Flush("static initializer");

        Order();
        Kinds();
        Nulls();

        Console.WriteLine(EarlyReturn(0));
        Log.Flush("return 0");
        Console.WriteLine(EarlyReturn(1));
        Log.Flush("return 1");
        Console.WriteLine(EarlyReturn(2));
        Log.Flush("return 2");
        Console.WriteLine(EarlyReturn(3));
        Log.Flush("return 3");
        Console.WriteLine(ReturnFromDeclaration(-5));
        Log.Flush("declaration return 1");
        Console.WriteLine(ReturnFromDeclaration(21));
        Log.Flush("declaration return 2");
        ReturnVoid(true);
        ReturnVoid(false);
        Log.Flush("return void");

        Loops();
        Exceptions();
        ThrowingDispose();
        Others();

        using (Loud loud = new Loud())
        {
            Console.WriteLine("loud is open");
        }

        // Nothing catches this one: the resource is still disposed, then the program ends.
        using (Loud last = new Loud())
        {
            Console.WriteLine("before unhandled");
            Fail("unhandled");
        }
    }
}
