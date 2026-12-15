using System;

// Collections: how often the collector runs in a program that keeps almost nothing alive.
// 128 MB of arrays of 1 KB, each garbage as soon as the next one is made. A collector collects
// after a share of the live data, which here is next to nothing, and not before the least
// allocation between two collections. With PortableGC that is 1 MB on Windows and Linux
// (CPlatformSettings.PortableMinimumAllocation), so it collects about 128 times, and 64 KB on a
// hosted platform; "cs2x --gc-min-allocation" sets another. BoehmGC's own rule is about once per
// 130 KB, a thousand times; on Windows it gets 1 MB (CPlatformSettings.BoehmMinimumAllocation)
// and collects about once per megabyte.
// The size of an array of bytes is the same on a 32-bit and a 64-bit platform but for its header.
public static class Program
{
    public static void Main()
    {
        long sum = 0;
        for (int i = 0; i < 128 * 1024; i++)
        {
            byte[] block = new byte[1000];
            block[i % 1000] = 1;
            sum += block[i % 1000];
        }
        Console.WriteLine(sum);
        Console.WriteLine(GC.CollectionCount(0));
    }
}
