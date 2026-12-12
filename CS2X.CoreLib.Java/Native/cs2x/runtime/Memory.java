package cs2x.runtime;

/** System.GC: the collector is the one of the Java virtual machine. */
public final class Memory
{
    private Memory()
    {
    }

    /** GC.Collect. */
    public static void collect()
    {
        java.lang.System.gc();
    }

    /** GC.GetTotalMemory: the bytes in use on the heap. */
    public static long totalMemory(boolean forceFullCollection)
    {
        if (forceFullCollection) java.lang.System.gc();
        java.lang.Runtime runtime = java.lang.Runtime.getRuntime();
        return runtime.totalMemory() - runtime.freeMemory();
    }

    /** GC.CollectionCount: the collections the virtual machine has made so far, of every kind. */
    public static int collectionCount(int generation)
    {
        long count = 0;
        for (java.lang.management.GarbageCollectorMXBean collector : java.lang.management.ManagementFactory.getGarbageCollectorMXBeans())
        {
            long each = collector.getCollectionCount();
            if (each > 0) count += each;
        }
        return count > java.lang.Integer.MAX_VALUE ? java.lang.Integer.MAX_VALUE : (int)count;
    }
}
