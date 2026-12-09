using System;
using System.Threading;

// The end of a program with threads: Main returns while a foreground thread still works and a
// background thread never ends. The program waits for the foreground thread, does not wait for
// the background thread, and ends with the value Main returned.

public static class Program
{
    private static volatile bool s_mainReturned;
    private static int s_sum;

    private static void Foreground()
    {
        // Still running when Main returns: it waits for exactly that.
        while (!s_mainReturned) Thread.Sleep(1);
        for (int i = 1; i <= 1000; i++) s_sum += i;

        Console.WriteLine("foreground thread ends, sum " + s_sum);

        // A thread started after Main returned is waited for as well.
        Thread late = new Thread(Late);
        late.Start();
    }

    private static void Late()
    {
        Thread.Sleep(50);
        Console.WriteLine("late thread ends");
    }

    private static void Background()
    {
        for (;;) Thread.Sleep(1);
    }

    private static void BackgroundComputing()
    {
        long rounds = 0;
        for (;;) rounds++;
    }

    public static int Main()
    {
        Thread background = new Thread(Background);
        background.IsBackground = true;
        background.Start();

        Thread computing = new Thread(BackgroundComputing);
        computing.IsBackground = true;
        computing.Start();

        Thread foreground = new Thread(Foreground);
        foreground.Start();

        Console.WriteLine("Main returns 3");
        s_mainReturned = true;
        return 3;
    }
}
