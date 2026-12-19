namespace System.Diagnostics
{
    /// <summary>
    /// Measures elapsed time with a roTimespan of BrightScript, a clock that only goes forward
    /// and counts in milliseconds: Frequency is 1000, and IsHighResolution is false. The count
    /// is a 32-bit integer of BrightScript, so it starts over after 24.8 days of a channel that
    /// runs that long (cs2x_runtime.brs, "Clock").
    /// </summary>
    public class Stopwatch
    {
        /// <summary>How many counts of the clock are one second.</summary>
        public const long Frequency = 1000;

        public const bool IsHighResolution = false;

        // In counts of the clock: what was measured before the last Stop, and when the last Start was.
        private long _elapsed;
        private long _started;
        private bool _running;

        /// <summary>The count of the clock now. Only the difference of two counts means something.</summary>
        [CS2X.Native("cs2x_stopwatch_timestamp")]
        public static extern long GetTimestamp();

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

        /// <summary>The measured time in counts of the clock, which are milliseconds.</summary>
        public long ElapsedTicks
        {
            get { return _running ? _elapsed + (GetTimestamp() - _started) : _elapsed; }
        }

        public TimeSpan Elapsed { get { return new TimeSpan(ElapsedTicks * TimeSpan.TicksPerMillisecond); } }

        public long ElapsedMilliseconds { get { return ElapsedTicks; } }

        /// <summary>The time from a count of GetTimestamp to now.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp)
        {
            return new TimeSpan((GetTimestamp() - startingTimestamp) * TimeSpan.TicksPerMillisecond);
        }

        /// <summary>The time between two counts of GetTimestamp.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp, long endingTimestamp)
        {
            return new TimeSpan((endingTimestamp - startingTimestamp) * TimeSpan.TicksPerMillisecond);
        }
    }
}
