namespace CS2X
{
    /// <summary>
    /// What the compiler knows of a type argument, for generic code of the core library that has
    /// a faster form for some types. A generic type unfolds into one copy per combination of
    /// type arguments, and in each copy a property of this class is a constant: the compiler
    /// writes true or false in its place, and an "if" over it (alone, or with "!", "&amp;&amp;"
    /// and "||" of other such properties) keeps the branch that runs and drops the other, which
    /// is not compiled for that copy at all. Nothing is tested when the program runs.
    ///
    ///     if (CS2X.TypeTraits&lt;TKey&gt;.IsString) { ...a native map with string keys... }
    ///     else { ...hash codes and Equals... }
    ///
    /// The properties have no code: the compiler knows them by name (CS2X.IntermediateSyntax).
    /// </summary>
    public static class TypeTraits<T>
    {
        /// <summary>T is string.</summary>
        public static extern bool IsString { get; }

        /// <summary>T is bool, char, an integer type of any width, or an enum.</summary>
        public static extern bool IsInteger { get; }

        /// <summary>T is float or double.</summary>
        public static extern bool IsFloatingPoint { get; }

        /// <summary>T is a class: string and arrays are among them.</summary>
        public static extern bool IsReferenceType { get; }
    }
}
