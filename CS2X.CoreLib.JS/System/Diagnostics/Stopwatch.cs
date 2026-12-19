namespace System.Diagnostics
{
    /// <summary>
    /// Measures elapsed time with the finest clock the JavaScript engine has that only goes
    /// forward: performance.now() where there is one (a browser, node.js from version 16 on),
    /// else process.hrtime() of node.js, else Date.now(), the time of day in milliseconds
    /// (cs2x_runtime.js, "Clock"). The clock is chosen once, when the program starts.
    ///
    /// The count of the clock is in ticks of 100 nanoseconds, the ticks of a TimeSpan, so
    /// Frequency is a constant and no count is ever converted: a long is two numbers in
    /// JavaScript, and a conversion would be a 64-bit division at every reading. A browser
    /// makes performance.now() coarser than that on purpose (5 microseconds to 1 millisecond,
    /// depending on the browser and its settings).
    /// </summary>
    public class Stopwatch
    {
        /// <summary>How many counts of the clock are one second.</summary>
        public const long Frequency = 10000000;

        /// <summary>False only where the engine has nothing but Date.now().</summary>
        public static bool IsHighResolution { get { return ClockIsFine(); } }

        // In counts of the clock: what was measured before the last Stop, and when the last Start was.
        private long _elapsed;
        private long _started;
        private bool _running;

        /// <summary>The count of the clock now. Only the difference of two counts means something.</summary>
        [CS2X.Native("cs2x_stopwatch_timestamp")]
        public static extern long GetTimestamp();

        [CS2X.Native("cs2x_stopwatch_is_fine")]
        private static extern bool ClockIsFine();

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

        public TimeSpan Elapsed { get { return new TimeSpan(ElapsedTicks); } }

        public long ElapsedMilliseconds { get { return ElapsedTicks / TimeSpan.TicksPerMillisecond; } }

        /// <summary>The time from a count of GetTimestamp to now.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp)
        {
            return new TimeSpan(GetTimestamp() - startingTimestamp);
        }

        /// <summary>The time between two counts of GetTimestamp.</summary>
        public static TimeSpan GetElapsedTime(long startingTimestamp, long endingTimestamp)
        {
            return new TimeSpan(endingTimestamp - startingTimestamp);
        }
    }
}
