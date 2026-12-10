using System;
using System.Threading;

// Locks and atomic operations: "lock" on an object and on a System.Threading.Lock, Monitor,
// Lock.Enter/Exit/EnterScope, re-entering, leaving a lock in every way a statement can be left,
// Interlocked and Volatile. The threads contend for the locks but none ever has to wait for
// something a thread that began earlier does later, so this also runs where a thread runs to
// its end once it has begun (nested emulation).

public class Account
{
    private readonly object _gate = new object();
    private long _balance;

    public void Deposit(int amount)
    {
        lock (_gate)
        {
            _balance += amount;
        }
    }

    public long Balance
    {
        get
        {
            lock (_gate) return _balance;
        }
    }

    // A second amount with a lock of its own: the object itself.
    private long _bonus;

    public void AddBonus(int amount)
    {
        lock (this)
        {
            _bonus += amount;
        }
    }

    public long Bonus
    {
        get
        {
            lock (this)
            {
                return _bonus;
            }
        }
    }
}

public class Stack
{
    private class Entry
    {
        public int Value;
        public Entry Next;
    }

    private readonly Lock _gate = new Lock();
    private Entry _top;
    private int _count;

    public void Push(int value)
    {
        Entry entry = new Entry();
        entry.Value = value;
        lock (_gate)
        {
            entry.Next = _top;
            _top = entry;
            _count++;
        }
    }

    public bool TryPop(out int value)
    {
        using (_gate.EnterScope())
        {
            if (_top == null)
            {
                value = 0;
                return false;
            }
            value = _top.Value;
            _top = _top.Next;
            _count--;
            return true;
        }
    }

    public int Count
    {
        get
        {
            lock (_gate) return _count;
        }
    }
}

public class Probe
{
    private readonly object _gate;
    private readonly Lock _lock;
    private readonly int _milliseconds;
    public bool Entered;

    public Probe(object gate, int milliseconds)
    {
        _gate = gate;
        _milliseconds = milliseconds;
    }

    public Probe(Lock gate, int milliseconds)
    {
        _lock = gate;
        _milliseconds = milliseconds;
    }

    public void Run()
    {
        if (_lock != null)
        {
            Entered = _milliseconds == 0 ? _lock.TryEnter() : _lock.TryEnter(_milliseconds);
            if (Entered) _lock.Exit();
        }
        else
        {
            Entered = _milliseconds == 0 ? Monitor.TryEnter(_gate) : Monitor.TryEnter(_gate, _milliseconds);
            if (Entered) Monitor.Exit(_gate);
        }
    }

    /// <summary>True when a thread other than the caller can take the lock of the object right now.</summary>
    public static bool IsFree(object gate)
    {
        Probe probe = new Probe(gate, 0);
        Thread thread = new Thread(probe.Run);
        thread.Start();
        thread.Join();
        return probe.Entered;
    }

    public static bool IsFree(Lock gate)
    {
        Probe probe = new Probe(gate, 0);
        Thread thread = new Thread(probe.Run);
        thread.Start();
        thread.Join();
        return probe.Entered;
    }

    public static bool IsFreeWithin(object gate, int milliseconds)
    {
        Probe probe = new Probe(gate, milliseconds);
        Thread thread = new Thread(probe.Run);
        thread.Start();
        thread.Join();
        return probe.Entered;
    }

    public static bool IsFreeWithin(Lock gate, int milliseconds)
    {
        Probe probe = new Probe(gate, milliseconds);
        Thread thread = new Thread(probe.Run);
        thread.Start();
        thread.Join();
        return probe.Entered;
    }
}

public static class Program
{
    private const int Threads = 4;
    private const int Rounds = 50000;

    private static readonly object s_gate = new object();
    private static readonly Lock s_lock = new Lock();
    private static object s_changing = new object();

    private static int s_plain;
    private static int s_withLock;
    private static int s_withScope;
    private static int s_withMonitor;
    private static int s_withEnter;
    private static int s_interlocked;
    private static long s_interlockedLong;
    private static int s_added;
    private static int s_compareExchanged;
    private static volatile bool s_flag;
    private static volatile int s_volatile;
    private static string s_text = "first";

    private static Account s_account = new Account();
    private static Stack s_stack = new Stack();

    private static void Count()
    {
        for (int i = 0; i < Rounds; i++)
        {
            lock (s_gate)
            {
                s_plain++;
            }
            lock (s_lock)
            {
                s_withLock++;
            }
            using (s_lock.EnterScope())
            {
                s_withScope++;
            }

            bool taken = false;
            try
            {
                Monitor.Enter(s_gate, ref taken);
                s_withMonitor++;
            }
            finally
            {
                if (taken) Monitor.Exit(s_gate);
            }

            s_lock.Enter();
            s_withEnter++;
            s_lock.Exit();

            Interlocked.Increment(ref s_interlocked);
            Interlocked.Increment(ref s_interlockedLong);
            Interlocked.Add(ref s_added, 3);

            int seen;
            do
            {
                seen = s_compareExchanged;
            }
            while (Interlocked.CompareExchange(ref s_compareExchanged, seen + 2, seen) != seen);

            s_account.Deposit(1);
            s_account.AddBonus(2);
            if (i % 10 == 0) s_stack.Push(i);
        }
    }

    private static void Pop()
    {
        int value;
        int popped = 0;
        while (s_stack.TryPop(out value)) popped++;
        Interlocked.Add(ref s_added, popped);
    }

    // Each of these leaves a lock statement in another way; afterwards the lock must be free.

    private static int LeaveByReturn(object gate, int value)
    {
        lock (gate)
        {
            if (value > 0) return value * 2;
        }
        return -1;
    }

    private static int LeaveByBreakAndContinue(Lock gate)
    {
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            lock (gate)
            {
                if (i % 2 == 0) continue;
                if (i == 7) break;
                sum += i;
            }
        }
        return sum;
    }

    private static int LeaveByGoto(object gate)
    {
        int rounds = 0;
    again:
        lock (gate)
        {
            rounds++;
            if (rounds < 3) goto again;
            goto done;
        }
    done:
        return rounds;
    }

    private static void LeaveByException(object gate, Lock other)
    {
        lock (gate)
        {
            lock (other)
            {
                throw new InvalidOperationException("thrown inside two locks");
            }
        }
    }

    private static int Nested(object gate, int depth)
    {
        lock (gate)
        {
            if (depth == 0) return Probe.IsFree(gate) ? 100 : 0;
            return 1 + Nested(gate, depth - 1);
        }
    }

    public static void Main()
    {
        Thread[] threads = new Thread[Threads];
        for (int i = 0; i < Threads; i++)
        {
            threads[i] = new Thread(Count);
            threads[i].Start();
        }
        for (int i = 0; i < Threads; i++) threads[i].Join();

        Console.WriteLine("lock (object): " + s_plain);
        Console.WriteLine("lock (Lock): " + s_withLock);
        Console.WriteLine("EnterScope: " + s_withScope);
        Console.WriteLine("Monitor.Enter: " + s_withMonitor);
        Console.WriteLine("Lock.Enter: " + s_withEnter);
        Console.WriteLine("Interlocked.Increment: " + s_interlocked + " " + s_interlockedLong);
        Console.WriteLine("Interlocked.Add: " + s_added);
        Console.WriteLine("Interlocked.CompareExchange: " + s_compareExchanged);
        Console.WriteLine("account: " + s_account.Balance + " " + s_account.Bonus);
        Console.WriteLine("stack: " + s_stack.Count);

        s_added = 0;
        for (int i = 0; i < Threads; i++)
        {
            threads[i] = new Thread(Pop);
            threads[i].Start();
        }
        for (int i = 0; i < Threads; i++) threads[i].Join();
        Console.WriteLine("popped: " + s_added + ", left: " + s_stack.Count);

        // The other Interlocked and Volatile methods.
        int number = 5;
        long big = 5000000000;
        Console.WriteLine("Exchange: " + Interlocked.Exchange(ref number, 9) + " -> " + number);
        Console.WriteLine("Exchange long: " + Interlocked.Exchange(ref big, 7000000000) + " -> " + big);
        Console.WriteLine("CompareExchange: " + Interlocked.CompareExchange(ref number, 1, 5) + " -> " + number
            + ", " + Interlocked.CompareExchange(ref number, 1, 9) + " -> " + number);
        Console.WriteLine("CompareExchange long: " + Interlocked.CompareExchange(ref big, 1, 7000000000) + " -> " + big);
        Console.WriteLine("Decrement: " + Interlocked.Decrement(ref number) + " " + Interlocked.Decrement(ref big));
        Console.WriteLine("Add long: " + Interlocked.Add(ref big, 10000000000) + ", Read: " + Interlocked.Read(ref big));
        Console.WriteLine("Exchange of references: " + Interlocked.Exchange(ref s_text, "second") + " -> " + s_text);
        Console.WriteLine("CompareExchange of references: " + Interlocked.CompareExchange(ref s_text, "third", "no") + " -> " + s_text);
        s_flag = true;
        s_volatile = 12;
        Volatile.Write(ref number, 44);

        // "++" and "+=" of a volatile field are a read and a write of it, with the usual values.
        s_volatile++;
        s_volatile += 5;
        int before = s_volatile--;
        int after = ++s_volatile;
        s_volatile -= 6;
        Console.WriteLine("volatile: " + s_flag + " " + s_volatile + " " + Volatile.Read(ref number) + ", counted " + before + " " + after);

        // A lock is not free while it is held, for another thread, and free again afterwards.
        lock (s_gate)
        {
            Console.WriteLine("held object: free for another thread " + Probe.IsFree(s_gate) + ", within 30 ms " + Probe.IsFreeWithin(s_gate, 30));
            Console.WriteLine("held object: this thread enters again " + Monitor.TryEnter(s_gate));
            Monitor.Exit(s_gate);
            Console.WriteLine("another object: free " + Probe.IsFree(s_lock));
        }
        Console.WriteLine("object after the lock: free " + Probe.IsFree(s_gate));

        lock (s_lock)
        {
            Console.WriteLine("held Lock: free for another thread " + Probe.IsFree(s_lock) + ", within 30 ms " + Probe.IsFreeWithin(s_lock, 30));
            Console.WriteLine("held Lock: this thread enters again " + s_lock.TryEnter());
            s_lock.Exit();
        }
        Console.WriteLine("Lock after the lock: free " + Probe.IsFree(s_lock));

        Console.WriteLine("entered 4 times: " + Nested(s_gate, 3) + ", free afterwards " + Probe.IsFree(s_gate));

        Console.WriteLine("return: " + LeaveByReturn(s_gate, 21) + " " + LeaveByReturn(s_gate, 0) + ", free " + Probe.IsFree(s_gate));
        Console.WriteLine("break and continue: " + LeaveByBreakAndContinue(s_lock) + ", free " + Probe.IsFree(s_lock));
        Console.WriteLine("goto: " + LeaveByGoto(s_gate) + ", free " + Probe.IsFree(s_gate));
        try
        {
            LeaveByException(s_gate, s_lock);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("exception: " + exception.Message + ", free " + Probe.IsFree(s_gate) + " " + Probe.IsFree(s_lock));
        }

        // The lock that is left is the one that was entered, whatever the body does to the variable.
        object original = s_changing;
        lock (s_changing)
        {
            s_changing = new object();
        }
        Console.WriteLine("variable assigned inside: free " + Probe.IsFree(original) + " " + Probe.IsFree(s_changing));

        // Many objects locked at once, and many locked one after the other.
        object[] gates = new object[200];
        for (int i = 0; i < gates.Length; i++)
        {
            gates[i] = new object();
            Monitor.Enter(gates[i]);
        }
        int held = 0;
        for (int i = 0; i < gates.Length; i++)
        {
            if (!Probe.IsFree(gates[i])) held++;
            Monitor.Exit(gates[i]);
        }
        int free = 0;
        for (int i = 0; i < 20000; i++)
        {
            object gate = new object();
            lock (gate)
            {
                free++;
            }
        }
        Console.WriteLine("200 objects held: " + held + ", 20000 locked in turn: " + free);
        Console.WriteLine("done");
    }
}
