namespace System
{
    /// <summary>
    /// What <see cref="System.Threading.Tasks.Parallel"/> throws when a body threw: the first
    /// exception a body threw is <see cref="Exception.InnerException"/>. Unlike .NET it holds that
    /// one exception only (there is no InnerExceptions).
    /// </summary>
    public class AggregateException : Exception
    {
        public AggregateException() : base("One or more errors occurred.") { }
        public AggregateException(string message) : base(message) { }
        public AggregateException(string message, Exception innerException) : base(message, innerException) { }
        public AggregateException(Exception innerException) : base("One or more errors occurred.", innerException) { }
    }
}

namespace System.Threading.Tasks
{
    /// <summary>How a loop of <see cref="Parallel"/> is run.</summary>
    public class ParallelOptions
    {
        /// <summary>The most threads a loop runs on, the calling thread included; -1 (the default) for one for each processor.</summary>
        public int MaxDegreeOfParallelism { get; set; }

        public ParallelOptions()
        {
            MaxDegreeOfParallelism = -1;
        }
    }

    /// <summary>What a loop of <see cref="Parallel"/> returns. Every loop runs to its end (there is no ParallelLoopState), so it is always completed.</summary>
    public struct ParallelLoopResult
    {
        public bool IsCompleted { get; internal set; }
    }

    /// <summary>
    /// Loops whose rounds run on several threads at once, modified from .NET to fit CS2X
    /// (DOCS.md, "Parallel").
    ///
    /// A loop starts its threads when it is called and waits for them before it returns: there is
    /// no thread pool, and the calling thread is one of the threads of the loop. The threads take
    /// the rounds in ranges, each from one shared position, so a round that takes longer does not
    /// hold up the others. The body is a method or a local function (CS2X has no lambdas). An
    /// exception a body throws ends the range of its thread, the other threads end after the range
    /// they are in, and the caller gets the first one in an <see cref="AggregateException"/>.
    /// </summary>
    public static class Parallel
    {
        public static ParallelLoopResult For(int fromInclusive, int toExclusive, Action<int> body)
        {
            return For(fromInclusive, toExclusive, null, body);
        }

        public static ParallelLoopResult For(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<int> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            if (toExclusive > fromInclusive)
            {
                long count = (long)toExclusive - fromInclusive;
                var loop = new ParallelFor(fromInclusive, toExclusive, body);
                int threads = ParallelRun.Threads(parallelOptions, count);
                loop.Range = (int)ParallelRun.Range(count, threads);
                ParallelRun.Run(loop.Run, threads);
                if (loop.Error != null) throw new AggregateException(loop.Error);
            }
            return Completed();
        }

        public static ParallelLoopResult For(long fromInclusive, long toExclusive, Action<long> body)
        {
            return For(fromInclusive, toExclusive, null, body);
        }

        public static ParallelLoopResult For(long fromInclusive, long toExclusive, ParallelOptions parallelOptions, Action<long> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            if (toExclusive > fromInclusive)
            {
                long count = toExclusive - fromInclusive;
                var loop = new ParallelForLong(fromInclusive, toExclusive, body);
                int threads = ParallelRun.Threads(parallelOptions, count);
                loop.Range = ParallelRun.Range(count, threads);
                ParallelRun.Run(loop.Run, threads);
                if (loop.Error != null) throw new AggregateException(loop.Error);
            }
            return Completed();
        }

        /// <summary>The body for every element of an array.</summary>
        public static ParallelLoopResult ForEach<TSource>(TSource[] source, Action<TSource> body)
        {
            return ForEach(source, null, body);
        }

        public static ParallelLoopResult ForEach<TSource>(TSource[] source, ParallelOptions parallelOptions, Action<TSource> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (source == null) CS2X.ArgumentChecks.ThrowNull("source");
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            return Each(source, source.Length, parallelOptions, body);
        }

        /// <summary>The body for every item of a list, which must not be changed while the loop runs: the loop reads the array of the list.</summary>
        public static ParallelLoopResult ForEach<TSource>(System.Collections.Generic.List<TSource> source, Action<TSource> body)
        {
            return ForEach(source, null, body);
        }

        public static ParallelLoopResult ForEach<TSource>(System.Collections.Generic.List<TSource> source, ParallelOptions parallelOptions, Action<TSource> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (source == null) CS2X.ArgumentChecks.ThrowNull("source");
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            return Each(source.GetBackingArray(), source.Count, parallelOptions, body);
        }

        private static ParallelLoopResult Each<TSource>(TSource[] items, int count, ParallelOptions parallelOptions, Action<TSource> body)
        {
            if (count > 0)
            {
                var loop = new ParallelForEach<TSource>(items, count, body);
                int threads = ParallelRun.Threads(parallelOptions, count);
                loop.Range = (int)ParallelRun.Range(count, threads);
                ParallelRun.Run(loop.Run, threads);
                if (loop.Error != null) throw new AggregateException(loop.Error);
            }
            return Completed();
        }

        /// <summary>Every action, each once.</summary>
        public static void Invoke(params Action[] actions)
        {
            Invoke(null, actions);
        }

        public static void Invoke(ParallelOptions parallelOptions, params Action[] actions)
        {
#if CS2X_ARGUMENT_CHECKS
            if (actions == null) CS2X.ArgumentChecks.ThrowNull("actions");
#endif
            if (actions.Length == 0) return;
            var loop = new ParallelInvoke(actions);
            ParallelRun.Run(loop.Run, ParallelRun.Threads(parallelOptions, actions.Length));
            if (loop.Error != null) throw new AggregateException(loop.Error);
        }

        private static ParallelLoopResult Completed()
        {
            ParallelLoopResult result = default(ParallelLoopResult);
            result.IsCompleted = true;
            return result;
        }
    }

    /// <summary>What every loop of <see cref="Parallel"/> does the same way.</summary>
    internal static class ParallelRun
    {
        /// <summary>How many threads a loop of so many rounds runs on, the calling thread included.</summary>
        public static int Threads(ParallelOptions options, long count)
        {
            int threads = Environment.ProcessorCount;
            if (options != null && options.MaxDegreeOfParallelism > 0 && options.MaxDegreeOfParallelism < threads) threads = options.MaxDegreeOfParallelism;
            if (threads > count) threads = (int)count;
            return threads < 1 ? 1 : threads;
        }

        /// <summary>
        /// How many rounds a thread takes at once: an eighth of its share, so that the threads
        /// seldom meet at the shared position and a thread whose rounds take longer leaves the
        /// rest of its share to the others.
        /// </summary>
        public static long Range(long count, int threads)
        {
            long range = count / ((long)threads * 8);
            if (range > 0x40000000) range = 0x40000000;
            return range < 1 ? 1 : range;
        }

        /// <summary>Runs the loop on so many threads, of which the calling thread is one, and returns when all have ended.</summary>
        public static void Run(ThreadStart run, int threads)
        {
            if (threads <= 1)
            {
                run();
                return;
            }

            Thread[] others = new Thread[threads - 1];
            for (int i = 0; i < others.Length; i++)
            {
                Thread thread = new Thread(run);
                thread.IsBackground = true;
                others[i] = thread;
                thread.Start();
            }
            run();
            for (int i = 0; i < others.Length; i++) others[i].Join();
        }
    }

    internal sealed class ParallelFor
    {
        private int _next;
        private readonly int _to;
        private readonly Action<int> _body;

        public int Range;
        public Exception Error;

        public ParallelFor(int from, int to, Action<int> body)
        {
            _next = from;
            _to = to;
            _body = body;
        }

        /// <summary>What each thread of the loop runs.</summary>
        public void Run()
        {
            try
            {
                Rounds();
            }
            catch (Exception error)
            {
                lock (this)
                {
                    if (Error == null) Error = error;
                }
            }
        }

        // The rounds are in a method without a try statement, which the C target computes faster:
        // ranges of rounds until none is left or a body threw.
        private void Rounds()
        {
            Action<int> body = _body;
            int to = _to;
            int range = Range;
            while (true)
            {
                int start = Take();
                if (start >= to) break;
                int end = to - start > range ? start + range : to;
                for (int i = start; i < end; i++) body(i);
            }
        }

        /// <summary>The start of the next range, which is then taken, or the end of the loop when nothing is left to run.</summary>
        private int Take()
        {
            int start;
            lock (this)
            {
                start = _next;
                if (Error != null) start = _to;
                // A range is no more than what is left, so the position stays in the range of its type.
                if (start < _to) _next = _to - start > Range ? start + Range : _to;
            }
            return start;
        }
    }

    internal sealed class ParallelForLong
    {
        private long _next;
        private readonly long _to;
        private readonly Action<long> _body;

        public long Range;
        public Exception Error;

        public ParallelForLong(long from, long to, Action<long> body)
        {
            _next = from;
            _to = to;
            _body = body;
        }

        /// <summary>What each thread of the loop runs.</summary>
        public void Run()
        {
            try
            {
                Rounds();
            }
            catch (Exception error)
            {
                lock (this)
                {
                    if (Error == null) Error = error;
                }
            }
        }

        // The rounds are in a method without a try statement, which the C target computes faster:
        // ranges of rounds until none is left or a body threw.
        private void Rounds()
        {
            Action<long> body = _body;
            long to = _to;
            long range = Range;
            while (true)
            {
                long start = Take();
                if (start >= to) break;
                long end = to - start > range ? start + range : to;
                for (long i = start; i < end; i++) body(i);
            }
        }

        /// <summary>The start of the next range, which is then taken, or the end of the loop when nothing is left to run.</summary>
        private long Take()
        {
            long start;
            lock (this)
            {
                start = _next;
                if (Error != null) start = _to;
                // A range is no more than what is left, so the position stays in the range of its type.
                if (start < _to) _next = _to - start > Range ? start + Range : _to;
            }
            return start;
        }
    }

    internal sealed class ParallelForEach<TSource>
    {
        private int _next;
        private readonly int _count;
        private readonly TSource[] _items;
        private readonly Action<TSource> _body;

        public int Range;
        public Exception Error;

        public ParallelForEach(TSource[] items, int count, Action<TSource> body)
        {
            _items = items;
            _count = count;
            _body = body;
        }

        public void Run()
        {
            try
            {
                Rounds();
            }
            catch (Exception error)
            {
                lock (this)
                {
                    if (Error == null) Error = error;
                }
            }
        }

        private void Rounds()
        {
            Action<TSource> body = _body;
            TSource[] items = _items;
            int count = _count;
            int range = Range;
            while (true)
            {
                int start = Take();
                if (start >= count) break;
                int end = count - start > range ? start + range : count;
                for (int i = start; i < end; i++) body(items[i]);
            }
        }

        private int Take()
        {
            int start;
            lock (this)
            {
                start = _next;
                if (Error != null) start = _count;
                if (start < _count) _next = _count - start > Range ? start + Range : _count;
            }
            return start;
        }
    }

    internal sealed class ParallelInvoke
    {
        private int _next;
        private readonly Action[] _actions;

        public Exception Error;

        public ParallelInvoke(Action[] actions)
        {
            _actions = actions;
        }

        public void Run()
        {
            try
            {
                Rounds();
            }
            catch (Exception error)
            {
                lock (this)
                {
                    if (Error == null) Error = error;
                }
            }
        }

        private void Rounds()
        {
            Action[] actions = _actions;
            while (true)
            {
                int index = Take();
                if (index >= actions.Length) break;
                actions[index]();
            }
        }

        private int Take()
        {
            int index;
            lock (this)
            {
                index = _next;
                if (Error != null) index = _actions.Length;
                if (index < _actions.Length) _next = index + 1;
            }
            return index;
        }
    }
}
