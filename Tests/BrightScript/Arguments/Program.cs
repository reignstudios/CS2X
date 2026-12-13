using System;

// What a BrightScript program gets from "cs2x --run" and from the tests, which a Roku channel
// does not have of its own: the arguments of Main and an exit code.
static class Program
{
    static int Main(string[] args)
    {
        Console.WriteLine(args.Length);
        for (int i = 0; i < args.Length; i++) Console.WriteLine("[" + args[i] + "]");
        Console.Write("no line end");
        Console.WriteLine();
        return 40 + args.Length;
    }
}
