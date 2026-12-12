using System;

// The methods of GC on the Python target, where the collector is the one of Python: reference
// counts, and a collector for objects that refer to each other. No method throws. Collect
// asks Python for a collection. GetTotalMemory returns 0, because Python does not say how
// much memory is in use. CollectionCount is what Python 3 has counted, and 0 on Python 2.7,
// which does not count. A build with --debug says so on standard error, once for each method.
public class Item
{
    public int[] Numbers = new int[100];
    public Item Other;
}

public static class Program
{
    public static void Main()
    {
        GC.Collect();
        GC.Collect();
        Console.WriteLine("collected");

        Item[] kept = new Item[2000];
        for (int i = 0; i < kept.Length; i++) kept[i] = new Item();
        Console.WriteLine("GetTotalMemory: " + GC.GetTotalMemory(true).ToString() + " " + GC.GetTotalMemory(false).ToString());

        int count = GC.CollectionCount(0);
        GC.Collect();
        Console.WriteLine("CollectionCount after a collection: " + (GC.CollectionCount(0) > count ? "more" : "the same"));
        Console.WriteLine("CollectionCount of a generation there is not: " + GC.CollectionCount(-1).ToString() + " " + GC.CollectionCount(100).ToString());

        // What nothing refers to any more is collected, also objects that refer to each other.
        for (int round = 0; round < 100; round++)
        {
            Item[] dropped = new Item[2000];
            for (int i = 0; i < dropped.Length; i++)
            {
                dropped[i] = new Item();
                dropped[i].Other = dropped[i];
            }
        }
        GC.Collect();
        Console.WriteLine("200,000 objects made and dropped");
        Console.WriteLine(kept.Length);
    }
}
