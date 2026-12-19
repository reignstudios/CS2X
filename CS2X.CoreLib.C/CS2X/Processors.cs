namespace CS2X
{
    /// <summary>
    /// The native half of Environment.ProcessorCount, in a class of its own so that only a
    /// program that asks for the number has the native code that finds it (cs2x_processors.c).
    /// </summary>
    [NativeFeature("processors")]
    internal static class Processors
    {
        [Native("cs2x_processor_count")]
        public static extern int Count { get; }
    }
}
