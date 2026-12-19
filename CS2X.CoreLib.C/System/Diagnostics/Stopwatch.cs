namespace System.Diagnostics
{
    /// <summary>
    /// Measures elapsed time with the clock of the system that only goes forward, as in .NET
    /// (cs2x_clock.c says which clock each system has). Frequency is a property that asks the
    /// system, not a field as in .NET, so the class has no static constructor. An instance must
    /// not be used by two threads at once, as in .NET.
    /// </summary>
    [CS2X.NativeFeature("clock")]
    public class Stopwatch
    {
        /// <summary>Every clock a Stopwatch has here counts finer than the time of day of the system.</summary>
        public const bool IsHighResolution = true;

        // In counts of the clock: what was measured before the last Stop, and when the last Start was.
        private long _elapsed;
        private long _started;
        private bool _running;

        /// <summary>The count of the clock now. Only the difference of two counts means something.</summary>
        [CS2X.Native("cs2x_stopwatch_timestamp")]
        public static extern long GetTimestamp();

        /// <summary>How many counts of the clock are one second.</summary>
        public static long Frequency { get { return ClockFrequency(); } }

        [CS2X.Native("cs2x_stopwatch_frequency")]
        private static extern long ClockFrequency();

        public static Stopwatch StartNew()
        {
            Stopwatch watch = new Stopwatch();
            watch.Start();
            return watch;
        }

        public bool IsRunning { get { return _running; } }

        public void Start()
        {
            if (!_running)
            {
                _started = GetTimestamp();
                _running = true;
            }
        }

        public void Stop()
        {
            if (_running)
            {
                _elapsed += GetTimestamp() - _started;
                _running = false;
            }
        }

        public void Reset()
        {
            _elapsed = 0;
            _running = false;
        }

        public void Restart()
        {
            _elapsed = 0;
            _started = GetTimestamp();
            _running = true;
        }

        /// <summary>The measured time in counts of the clock (Frequency of them are one second).</summary>
        public long ElapsedTicks
        {
            get { return _running ? _elapsed + (GetTimestamp() - _started) : _elapsed; }
        }

        public TimeSpan Elapsed { get { return new TimeSpan(ToTimeSpanTicks(ElapsedTicks)); } }

        public long ElapsedMilliseconds { get { return ToTimeSpanTicks(ElapsedTicks) / TimeSpan.TicksPerMillisecond; } }

        /// <summary>The time from a count of GetTimestamp to now.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp)
        {
            return new TimeSpan(ToTimeSpanTicks(GetTimestamp() - startingTimestamp));
        }

        /// <summary>The time between two counts of GetTimestamp.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp, long endingTimestamp)
        {
            return new TimeSpan(ToTimeSpanTicks(endingTimestamp - startingTimestamp));
        }

        /// <summary>
        /// Counts of the clock as ticks of a TimeSpan (100 nanoseconds), in whole numbers: the
        /// seconds and the rest of a second are converted apart, so that nothing leaves the
        /// range of a long and nothing is lost to a double.
        /// </summary>
        private static long ToTimeSpanTicks(long counts)
        {
            long frequency = ClockFrequency();
            if (frequency == TimeSpan.TicksPerSecond) return counts;
            return (counts / frequency) * TimeSpan.TicksPerSecond + (counts % frequency) * TimeSpan.TicksPerSecond / frequency;
        }
    }
}
