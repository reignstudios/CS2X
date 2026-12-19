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
    /// The loops of .NET whose rounds may run on several threads, modified to fit CS2X (DOCS.md,
    /// "Parallel"). The threads of Python run one at a time (the interpreter lock), so threads would make a loop slower: the rounds run in order on the calling thread.
    /// That is one of the ways .NET may run such a loop. The body is a method or a local function
    /// (CS2X has no lambdas). An exception a body throws ends the loop, and the caller gets it in
    /// an <see cref="AggregateException"/>, as on the targets with threads.
    /// <see cref="ParallelOptions.MaxDegreeOfParallelism"/> changes nothing here.
    /// </summary>
    public static class Parallel
    {
        public static ParallelLoopResult For(int fromInclusive, int toExclusive, Action<int> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            try
            {
                for (int i = fromInclusive; i < toExclusive; i++) body(i);
            }
            catch (Exception error)
            {
                throw new AggregateException(error);
            }
            return Completed();
        }

        public static ParallelLoopResult For(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<int> body)
        {
            return For(fromInclusive, toExclusive, body);
        }

        public static ParallelLoopResult For(long fromInclusive, long toExclusive, Action<long> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            try
            {
                for (long i = fromInclusive; i < toExclusive; i++) body(i);
            }
            catch (Exception error)
            {
                throw new AggregateException(error);
            }
            return Completed();
        }

        public static ParallelLoopResult For(long fromInclusive, long toExclusive, ParallelOptions parallelOptions, Action<long> body)
        {
            return For(fromInclusive, toExclusive, body);
        }

        /// <summary>The body for every element of an array.</summary>
        public static ParallelLoopResult ForEach<TSource>(TSource[] source, Action<TSource> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (source == null) CS2X.ArgumentChecks.ThrowNull("source");
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            return Each(source, source.Length, body);
        }

        public static ParallelLoopResult ForEach<TSource>(TSource[] source, ParallelOptions parallelOptions, Action<TSource> body)
        {
            return ForEach(source, body);
        }

        /// <summary>The body for every item of a list, which must not be changed while the loop runs: the loop reads the array of the list.</summary>
        public static ParallelLoopResult ForEach<TSource>(System.Collections.Generic.List<TSource> source, Action<TSource> body)
        {
#if CS2X_ARGUMENT_CHECKS
            if (source == null) CS2X.ArgumentChecks.ThrowNull("source");
            if (body == null) CS2X.ArgumentChecks.ThrowNull("body");
#endif
            return Each(source.GetBackingArray(), source.Count, body);
        }

        public static ParallelLoopResult ForEach<TSource>(System.Collections.Generic.List<TSource> source, ParallelOptions parallelOptions, Action<TSource> body)
        {
            return ForEach(source, body);
        }

        private static ParallelLoopResult Each<TSource>(TSource[] items, int count, Action<TSource> body)
        {
            try
            {
                for (int i = 0; i < count; i++) body(items[i]);
            }
            catch (Exception error)
            {
                throw new AggregateException(error);
            }
            return Completed();
        }

        /// <summary>Every action, each once, in the order they are given.</summary>
        public static void Invoke(params Action[] actions)
        {
#if CS2X_ARGUMENT_CHECKS
            if (actions == null) CS2X.ArgumentChecks.ThrowNull("actions");
#endif
            try
            {
                for (int i = 0; i < actions.Length; i++) actions[i]();
            }
            catch (Exception error)
            {
                throw new AggregateException(error);
            }
        }

        public static void Invoke(ParallelOptions parallelOptions, params Action[] actions)
        {
            Invoke(actions);
        }

        private static ParallelLoopResult Completed()
        {
            ParallelLoopResult result = default(ParallelLoopResult);
            result.IsCompleted = true;
            return result;
        }
    }
}
