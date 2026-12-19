using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

// What a program that measures its own work in threads uses together: Stopwatch, FileStream and
// Environment.ProcessorCount next to System.Threading.Thread. Each of them has native code of its
// own, and in single-file output all of it is one C file with the thread runtime, so a name of one
// must not be a name of another.
public static class Program
{
    private static readonly long[] _sums = new long[8];
    private static int _next = -1;

    private static void Worker()
    {
        int index;
        while ((index = Interlocked.Increment(ref _next)) < _sums.Length)
        {
            long sum = 0;
            for (int i = 0; i < 200000; i++) sum += (i * (index + 1)) % 7;
            _sums[index] = sum;
        }
    }

    public static void Main()
    {
        Stopwatch watch = Stopwatch.StartNew();
        int workers = Math.Min(Math.Max(Environment.ProcessorCount, 2), 4);
        var threads = new Thread[workers - 1];
        for (int t = 0; t != threads.Length; ++t)
        {
            threads[t] = new Thread(Worker);
            threads[t].Start();
        }
        Worker();
        for (int t = 0; t != threads.Length; ++t) threads[t].Join();
        watch.Stop();
        Console.WriteLine("Workers: " + (workers >= 2 && workers <= 4) + ", time measured: " + (!watch.IsRunning && watch.ElapsedTicks >= 0 && watch.Elapsed.TotalSeconds < 600.0));

        using (var stream = new FileStream("sums.bin", FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            for (int i = 0; i < _sums.Length; i++)
            {
                long sum = _sums[i];
                for (int b = 0; b < 8; b++) stream.WriteByte((byte)(sum >> (b * 8)));
            }
        }

        var bytes = new byte[64];
        int read;
        using (var stream = new FileStream("sums.bin", FileMode.Open, FileAccess.Read))
        {
            read = stream.Read(bytes, 0, bytes.Length);
        }
        Console.WriteLine("Bytes: " + read);
        for (int i = 0; i < _sums.Length; i++)
        {
            long sum = 0;
            for (int b = 7; b >= 0; b--) sum = (sum << 8) | bytes[(i * 8) + b];
            Console.WriteLine(i + ": " + sum + " " + (sum == _sums[i]));
        }
    }
}
