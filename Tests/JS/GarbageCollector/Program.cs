using System;

// The methods of GC on the JavaScript target, where the collector is the one of the engine: a
// method that returns nothing does nothing, and one that returns a number of the heap returns
// 0, because no JavaScript engine tells a program such a number. None of them throws.
// A build with --debug says once for each method, on standard error, what it does not do.
public static class Program
{
    public static void Main()
    {
        GC.Collect();
        GC.Collect();
        Console.WriteLine("collected");

        long before = GC.GetTotalMemory(false);
        object[] kept = new object[1000];
        for (int i = 0; i < kept.Length; i++) kept[i] = new int[100];
        long after = GC.GetTotalMemory(true);
        Console.WriteLine("GetTotalMemory: " + before.ToString() + " " + after.ToString());

        int count = GC.CollectionCount(0);
        GC.Collect();
        Console.WriteLine("CollectionCount: " + count.ToString() + " " + GC.CollectionCount(0).ToString());
        Console.WriteLine(kept.Length);
    }
}