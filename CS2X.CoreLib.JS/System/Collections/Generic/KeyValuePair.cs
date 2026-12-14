namespace System.Collections.Generic
{
    /// <summary>
    /// A key and its value: what foreach over a Dictionary&lt;TKey, TValue&gt; gives. A plain value
    /// struct of two fields (Key and Value are properties that are fields), as in .NET, without
    /// its Deconstruct method: only tuples are deconstructed in CS2X.
    /// </summary>
    public struct KeyValuePair<TKey, TValue>
    {
        public KeyValuePair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public TKey Key { get; }

        public TValue Value { get; }
    }

    /// <summary>
    /// What the indexer of a Dictionary&lt;TKey, TValue&gt; throws for a key the dictionary does not
    /// have, in a build with --argument-checks. Without the option nothing is checked and nothing
    /// is thrown.
    /// </summary>
    public class KeyNotFoundException : SystemException
    {
        public KeyNotFoundException() : base("The given key was not present in the dictionary.") { }
        public KeyNotFoundException(string message) : base(message) { }
        public KeyNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}
