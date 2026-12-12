using System;

// The methods of GC on the Java target, where the collector is the one of the Java virtual
// machine: each does what it says. Collect asks the virtual machine for a collection,
// GetTotalMemory is what the heap holds, and CollectionCount is what the collectors of the
// virtual machine have counted. The numbers differ from run to run, so the program prints
// what is always true of them.
public class Item
{
    public int[] Numbers = new int[100];
}

public static class Program
{
    public static void Main()
    {
        GC.Collect();
        GC.Collect();
        Console.WriteLine("collected");

        long before = GC.GetTotalMemory(true);
        Item[] kept = new Item[20000];
        for (int i = 0; i < kept.Length; i++) kept[i] = new Item();
        long after = GC.GetTotalMemory(true);
        Console.WriteLine("GetTotalMemory: " + (before > 0).ToString() + ", more with 8 MB kept: " + (after > before + 4000000).ToString());

        int count = GC.CollectionCount(0);
        GC.Collect();
        Console.WriteLine("CollectionCount: " + (count > 0).ToString() + ", more after a collection: " + (GC.CollectionCount(0) > count).ToString());

        // What nothing refers to any more is collected.
        for (int round = 0; round < 200; round++)
        {
            Item[] dropped = new Item[20000];
            for (int i = 0; i < dropped.Length; i++) dropped[i] = new Item();
        }
        Console.WriteLine("1.6 GB allocated and dropped");
        Console.WriteLine(kept.Length);
    }
}
