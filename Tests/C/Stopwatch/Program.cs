using System;
using System.Diagnostics;

// System.Diagnostics.Stopwatch and System.TimeSpan. What a TimeSpan computes and prints is what
// .NET computes and prints. A measured time has nothing to compare with, so only what must hold
// for any clock is printed.
public static class Program
{
    private static void Spans()
    {
        Console.WriteLine("TimeSpan:");
        var span = new TimeSpan(1, 2, 3, 4, 5);
        Console.WriteLine(span.Ticks + " " + span.Days + " " + span.Hours + " " + span.Minutes + " " + span.Seconds + " " + span.Milliseconds);
        Console.WriteLine(span.TotalDays + " " + span.TotalHours + " " + span.TotalMinutes + " " + span.TotalSeconds + " " + span.TotalMilliseconds);
        Console.WriteLine(span.ToString() + " " + new TimeSpan(3, 4, 5).ToString() + " " + new TimeSpan(2, 0, 0, 0).ToString() + " " + TimeSpan.Zero.ToString());
        Console.WriteLine(new TimeSpan(15000000).ToString() + " " + new TimeSpan(1).ToString() + " " + new TimeSpan(-1).ToString() + " " + span.Negate().ToString());
        Console.WriteLine(TimeSpan.MaxValue.ToString() + " " + TimeSpan.MinValue.ToString());

        TimeSpan half = TimeSpan.FromSeconds(0.5);
        TimeSpan minute = TimeSpan.FromMinutes(1);
        Console.WriteLine(half.Ticks + " " + minute.Ticks + " " + TimeSpan.FromMilliseconds(1.5).Ticks + " " + TimeSpan.FromHours(2).Ticks + " " + TimeSpan.FromDays(1).Ticks + " " + TimeSpan.FromTicks(7).Ticks);
        Console.WriteLine((minute + half).TotalSeconds + " " + (half - minute).TotalSeconds + " " + (-half).Ticks + " " + minute.Add(half).Ticks + " " + minute.Subtract(half).Ticks + " " + (half - minute).Duration().Ticks);
        Console.WriteLine((half < minute) + " " + (half <= minute) + " " + (half > minute) + " " + (half >= minute) + " " + (half == minute) + " " + (half != minute));
        Console.WriteLine(half.Equals(TimeSpan.FromMilliseconds(500)) + " " + half.CompareTo(minute) + " " + minute.CompareTo(half) + " " + half.CompareTo(half) + " " + (half.GetHashCode() == TimeSpan.FromTicks(5000000).GetHashCode()));

        // A negative time has negative parts.
        var negative = new TimeSpan(-1, -2, -3, -4, -5);
        Console.WriteLine(negative.Days + " " + negative.Hours + " " + negative.Minutes + " " + negative.Seconds + " " + negative.Milliseconds + " " + negative.ToString());
    }

    private static long Work(int rounds)
    {
        long sum = 0;
        for (int i = 0; i < rounds; i++) sum += i % 7;
        return sum;
    }

    private static void Watch()
    {
        Console.WriteLine("Stopwatch:");
        Console.WriteLine("Frequency at least 1000: " + (Stopwatch.Frequency >= 1000) + ", high resolution " + Stopwatch.IsHighResolution);

        var watch = new Stopwatch();
        Console.WriteLine("New: running " + watch.IsRunning + ", ticks " + watch.ElapsedTicks + ", milliseconds " + watch.ElapsedMilliseconds + ", elapsed " + watch.Elapsed.Ticks);

        watch.Start();
        long sum = 0;
        // Until the clock has moved: a machine may be too fast for a fixed amount of work.
        while (watch.ElapsedTicks == 0) sum += Work(1000);
        long first = watch.ElapsedTicks;
        while (watch.ElapsedTicks == first) sum += Work(1000);
        long second = watch.ElapsedTicks;
        Console.WriteLine("Started: running " + watch.IsRunning + ", the time grows " + (second > first && first > 0));

        watch.Stop();
        long stopped = watch.ElapsedTicks;
        TimeSpan elapsed = watch.Elapsed;
        sum += Work(200000);
        Console.WriteLine("Stopped: running " + watch.IsRunning + ", the time stands " + (watch.ElapsedTicks == stopped && watch.Elapsed == elapsed) + ", at least what was read " + (stopped >= second));

        // The three readings are one time in three units.
        long seconds = stopped / Stopwatch.Frequency;
        Console.WriteLine("Elapsed in seconds " + ((long)elapsed.TotalSeconds == seconds) + ", in milliseconds " + (watch.ElapsedMilliseconds == elapsed.Ticks / TimeSpan.TicksPerMillisecond));

        watch.Start();
        while (watch.ElapsedTicks == stopped) sum += Work(1000);
        watch.Stop();
        Console.WriteLine("Started again: the time goes on " + (watch.ElapsedTicks > stopped));

        watch.Reset();
        Console.WriteLine("Reset: running " + watch.IsRunning + ", ticks " + watch.ElapsedTicks);

        watch.Start();
        while (watch.ElapsedTicks == 0) sum += Work(1000);
        watch.Restart();
        long restarted = watch.ElapsedTicks;
        Console.WriteLine("Restart: running " + watch.IsRunning + ", the time starts over " + (restarted >= 0));

        Stopwatch other = Stopwatch.StartNew();
        Console.WriteLine("StartNew: running " + other.IsRunning);

        long before = Stopwatch.GetTimestamp();
        while (Stopwatch.GetTimestamp() == before) sum += Work(1000);
        long after = Stopwatch.GetTimestamp();
        TimeSpan between = Stopwatch.GetElapsedTime(before, after);
        Console.WriteLine("GetTimestamp: goes forward " + (after > before) + ", the time between " + (between.Ticks >= 0 && between.TotalSeconds < 60.0) + ", to now " + (Stopwatch.GetElapsedTime(before) >= between));
        Console.WriteLine("Work done: " + (sum > 0));
    }

    public static void Main()
    {
        Spans();
        Watch();
    }
}
