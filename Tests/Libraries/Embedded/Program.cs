using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// A program that is built as a library. A host runs it with CS2X_Main and ends it with
// CS2X_Shutdown; the program looks at Environment.HasShutdownStarted and returns from Main.
//
// Its first argument says what the host does:
//   ask     nothing: the program asks itself to end after a number of rounds. Native code of the
//           library (embedded_inside.c) calls the exported methods and CS2X_Shutdown from inside Main.
//   early   it has called CS2X_Shutdown before CS2X_Main, so the program ends at once.
//   wait    it calls CS2X_Shutdown from another thread while the program works.
public enum Mode : byte
{
    Off,
    On,
    Blinking
}

public struct Point
{
    public int X;
    public int Y;
}

public static class Exported
{
    public static int Calls;
    public static int Noted;

    [UnmanagedCallersOnly(EntryPoint = "embedded_add")]
    public static int Add(int left, int right)
    {
        Calls++;
        return left + right;
    }

    [UnmanagedCallersOnly(EntryPoint = "embedded_next")]
    public static Mode Next(Mode mode)
    {
        Calls++;
        return mode == Mode.Blinking ? Mode.Off : (Mode)((int)mode + 1);
    }

    [UnmanagedCallersOnly(EntryPoint = "embedded_half")]
    public static double Half(double value, float more, short less, char letter, bool yes)
    {
        Calls++;
        return yes ? ((value + more + less + (letter - 'A')) / 2) : 0;
    }

    [UnmanagedCallersOnly(EntryPoint = "embedded_note")]
    public static void Note(int value)
    {
        Calls++;
        Noted = value;
    }

    // What only a thread of the host can call: a struct by value, and a number of 64 bits.
    [UnmanagedCallersOnly(EntryPoint = "embedded_scale")]
    public static Point Scale(Point point, long by)
    {
        Calls++;
        Point scaled = new Point();
        scaled.X = (int)(point.X * by);
        scaled.Y = (int)(point.Y * by);
        return scaled;
    }

    [UnmanagedCallersOnly(EntryPoint = "embedded_calls")]
    public static int CallCount()
    {
        return Calls;
    }
}

public static class Program
{
    [CS2X.Native("embedded_inside")]
    private static extern int Inside(int rounds);

    // Makes garbage and checks what it made, so that a collection that loses an object shows.
    private static bool Work(int round)
    {
        List<string> words = new List<string>();
        int length = 0;
        for (int i = 0; i < 40; i++)
        {
            string word = "round " + round + " word " + i;
            words.Add(word);
            length += word.Length;
        }
        int counted = 0;
        foreach (string word in words) counted += word.Length;
        return counted == length && words[39] == "round " + round + " word 39";
    }

    public static int Main(string[] args)
    {
        Console.WriteLine("library: started with " + args.Length + " arguments");
        foreach (string argument in args) Console.WriteLine("library: argument " + argument);
        bool ask = args.Length > 0 && args[0] == "ask";
        bool wait = args.Length > 0 && args[0] == "wait";

        // With a host that asks from another thread, whether it has asked yet is a matter of time.
        if (!wait) Console.WriteLine("library: shutdown has " + (Environment.HasShutdownStarted ? "started" : "not started"));

        int rounds = 0;
        int inside = 0;
        bool right = true;
        while (!Environment.HasShutdownStarted)
        {
            if (!Work(rounds)) right = false;
            rounds++;
            if (ask && rounds == 3000) inside = Inside(rounds);
        }

        Console.WriteLine("library: its work was " + (right ? "right" : "WRONG"));
        if (!wait) Console.WriteLine("library: stopped after " + rounds + " rounds");
        if (ask)
        {
            Console.WriteLine("library: the code inside returned " + inside + " and noted " + Exported.Noted);
            Console.WriteLine("library: " + Exported.Calls + " calls of exported methods");
        }
        else
        {
            Console.WriteLine("library: stopped by its host");
        }
        return ask ? 42 : 7;
    }
}
