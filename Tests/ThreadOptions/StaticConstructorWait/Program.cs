using System;
using System.Threading;

// A static constructor that lets its type out before it has finished: it makes an object of the
// type and starts threads on instance methods of that object, and on a static method of the
// type, while it is still at work.
//
// What .NET does with such a thread depends on how the type is written:
//
//   Catalog declares a static constructor. A thread waits for it where it calls a static method
//   of the type (also one it was started on). It does not wait where it reads a static field:
//   it sees the field as the static constructor has left it so far.
//
//   Settings has initializers only. A thread waits where it reads a static field.
//
// A method that uses no static member of its type never waits.
//
// (.NET makes a call wait when it compiles the call the ordinary way, as it does for a method
// that runs for the first time. Told to optimize everything at once, DOTNET_TieredCompilation=0,
// it puts NextRead into Count, and Count then runs through. expected.txt is what .NET prints as
// it comes.)
//
// Only the main thread prints. The static constructors run on it, and each waits for the threads
// it expects to run through; a thread that waits where it should not would hang the program, and
// one that runs through where it should wait is counted.

public sealed class Catalog
{
    public static int Entries;
    private static int s_reads;

    private readonly int _own;

    static Catalog()
    {
        Program.Say("Catalog: the static constructor begins");
        Entries = 1;
        Catalog catalog = new Catalog(7);

        Thread own = new Thread(catalog.OwnOnly);
        own.Start();
        own.Join();
        Program.Say("  a method that uses no static member has run: " + Program.OwnSaw);

        Thread reader = new Thread(catalog.Read);
        reader.Start();
        reader.Join();
        Program.Say("  a method that reads a static field has run and saw " + Program.ReaderSaw);

        Program.Callers = new Thread[] { new Thread(catalog.Count), new Thread(Report) };
        Program.Callers[0].Start();
        Program.Callers[1].Start();
        Program.Say("  threads that got past a call of a static method: " + Program.PastOf(2));

        Entries = 100;
        s_reads = 1000;
        Program.Say("Catalog: the static constructor ends");
    }

    private Catalog(int own)
    {
        _own = own;
    }

    private void OwnOnly()
    {
        Program.OwnSaw = _own * 3;
    }

    private void Read()
    {
        Program.ReaderSaw = _own * 1000 + Entries;
    }

    private void Count()
    {
        int reads = NextRead();
        Program.CounterSaw = reads;
        Interlocked.Increment(ref Program.Passed);
    }

    private static int NextRead()
    {
        return Interlocked.Increment(ref s_reads);
    }

    // A thread is started on this one: the first thing that thread does is call a static method of the type.
    private static void Report()
    {
        Program.ReportSaw = Entries;
        Interlocked.Increment(ref Program.Passed);
    }
}

public sealed class Settings
{
    public static int Level = Load();

    private readonly int _own;

    private Settings(int own)
    {
        _own = own;
    }

    private static int Load()
    {
        Program.Say("Settings: the initializer begins");
        Settings settings = new Settings(5);

        Thread own = new Thread(settings.OwnOnly);
        own.Start();
        own.Join();
        Program.Say("  a method that uses no static member has run: " + Program.OwnSaw);

        Program.Callers = new Thread[] { new Thread(settings.Read) };
        Program.Callers[0].Start();
        Program.Say("  threads that got past a static field: " + Program.PastOf(1));

        Program.Say("Settings: the initializer ends");
        return 9;
    }

    private void OwnOnly()
    {
        Program.OwnSaw = _own * 3;
    }

    private void Read()
    {
        Program.ReaderSaw = _own * 1000 + Level;
        Interlocked.Increment(ref Program.Passed);
    }
}

public static class Program
{
    public static Thread[] Callers;
    public static int Passed;
    public static int OwnSaw;
    public static int ReaderSaw;
    public static int CounterSaw;
    public static int ReportSaw;

    public static void Say(string text)
    {
        Console.WriteLine(text);
    }

    // How many of the threads just started run through, when given the time. A thread that has to
    // wait for the static constructor cannot, however long this waits.
    public static int PastOf(int threads)
    {
        for (int i = 0; i < 30 && Volatile.Read(ref Passed) < threads; i++) Thread.Sleep(1);
        return Volatile.Read(ref Passed);
    }

    private static void JoinCallers()
    {
        for (int i = 0; i < Callers.Length; i++) Callers[i].Join();
        Passed = 0;
    }

    public static void Main()
    {
        Say("main: uses Catalog for the first time");
        int entries = Catalog.Entries;
        JoinCallers();
        Say("main: entries " + entries);
        Say("main: the method that calls a static method saw " + CounterSaw);
        Say("main: the static method a thread was started on saw " + ReportSaw);

        Say("main: uses Settings for the first time");
        int level = Settings.Level;
        JoinCallers();
        Say("main: level " + level);
        Say("main: the method that reads a static field saw " + ReaderSaw);
        Say("done");
    }
}
