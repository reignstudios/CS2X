namespace System.Collections.Generic
{
    /// <summary>
    /// What walks a collection in a foreach statement. Modified from .NET: it is not an
    /// IDisposable and has no non-generic base, no "object Current" and no Reset, so nothing is
    /// boxed. An enumerator is a struct or class of its own, and foreach calls its MoveNext and
    /// reads its Current directly. Declare Current as a property that is a field
    /// ("public T Current { get; private set; }") and reading it is reading a field.
    /// </summary>
    public interface IEnumerator<T>
    {
        T Current { get; }

        bool MoveNext();
    }

    /// <summary>
    /// A collection that foreach can walk. Modified from .NET: it has no non-generic base.
    ///
    /// Interfaces are type classes in CS2X, so this one is a parameter type or a constraint and
    /// never the type of a value. foreach over a parameter of this type is foreach over the
    /// argument: an array, or a collection with a public GetEnumerator() that returns its own
    /// enumerator, a struct or class with "bool MoveNext()" and "Current". That public method is
    /// what foreach calls. The method of this interface returns an interface, so a collection
    /// implements it explicitly, only because C# asks for it:
    ///
    ///     public Enumerator GetEnumerator() { return new Enumerator(this); }
    ///     IEnumerator&lt;T&gt; IEnumerable&lt;T&gt;.GetEnumerator() { return GetEnumerator(); }
    ///
    /// The second one is never called and never compiled.
    /// </summary>
    public interface IEnumerable<T>
    {
        IEnumerator<T> GetEnumerator();
    }
}