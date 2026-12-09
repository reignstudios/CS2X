using System;
using System.Threading;

// An exception nobody catches inside a thread ends the whole program, as it does in Main:
// the text goes to standard error and the exit code is not 0. Nothing after it runs.

public static class Program
{
    private static void Fails()
    {
        Console.WriteLine("the thread throws");
        throw new InvalidOperationException("not caught in the thread");
    }

    public static void Main()
    {
        Thread thread = new Thread(Fails);
        thread.Start();
        thread.Join();
        Thread.Sleep(2000);
        Console.WriteLine("not reached");
    }
}
