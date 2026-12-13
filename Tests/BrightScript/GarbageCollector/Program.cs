using System;

// The methods of GC on the BrightScript target, where the collector is the one of the Roku
// device: reference counts, and a collector for objects that refer to each other. No method
// throws. Collect asks BrightScript for a collection (RunGarbageCollector). GetTotalMemory and
// CollectionCount return 0, because BrightScript does not say how much memory is in use and
// does not count its collections. A build with --debug says so on the output of the program,
// once for each method.
public class Item
{
    public int[] Numbers = new int[10];
    public Item Other;
}

public static class Program
{
    public static void Main()
    {
        GC.Collect();
        GC.Collect();
        Console.WriteLine("collected");

        Item[] kept = new Item[200];
        for (int i = 0; i < kept.Length; i++) kept[i] = new Item();
        Console.WriteLine("GetTotalMemory: " + GC.GetTotalMemory(true).ToString() + " " + GC.GetTotalMemory(false).ToString());

        int count = GC.CollectionCount(0);
        GC.Collect();
        Console.WriteLine("CollectionCount after a collection: " + (GC.CollectionCount(0) > count ? "more" : "the same"));
        Console.WriteLine("CollectionCount of a generation there is not: " + GC.CollectionCount(-1).ToString() + " " + GC.CollectionCount(100).ToString());

        // What nothing refers to any more is the collector's, also objects that refer to each other.
        for (int round = 0; round < 20; round++)
        {
            Item[] dropped = new Item[200];
            for (int i = 0; i < dropped.Length; i++)
            {
                dropped[i] = new Item();
                dropped[i].Other = dropped[i];
            }
        }
        GC.Collect();
        Console.WriteLine("4,000 objects made and dropped");
        Console.WriteLine(kept.Length);
    }
}
