using System;
using System.Threading;

// A static constructor waits for a thread that needs the type being constructed. This is the
// well-known way to hang a .NET program for ever.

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
        Console.WriteLine("not reached: " + Value);
    }
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Table.Value);
    }
}
