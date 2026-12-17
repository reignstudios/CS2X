using System;
using System.Threading;

// A static constructor that starts a thread and waits for it, while the thread needs the type
// that is being constructed. This is the well-known way to hang a .NET program for ever: the
// thread waits for the static constructor, and the static constructor waits for the thread.
//
// CS2X runs every static constructor on the first thread before Main, and no thread waits for
// one (SPEC.md, "When a static constructor runs"): the thread reads the static field as it is
// then, and the program goes on. expected.txt is what CS2X prints; dotnet.txt is what .NET
// prints before it hangs.

public static class Table
{
    public static readonly int Value = Fill();

    private static int Fill()
    {
        Console.WriteLine("the static constructor starts a thread and waits for it");
        Thread helper = new Thread(Help);
        helper.Start();
        helper.Join();
        return 1;
    }

    private static void Help()
    {
        Console.WriteLine("the thread reads the value as it is then: " + Value);
    }
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Main reads the value: " + Table.Value);
    }
}