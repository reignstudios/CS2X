using System;

namespace CS2X
{
    /// <summary>
    /// Makes a property another field under its own name. The property has no storage and no
    /// accessor: reading it reads the field the path names, starting at the instance. Each part
    /// of the path is the name of a field, in C# or as [Native] names it for the target, so
    ///
    ///     [NativeFieldName("_items.length")]
    ///     public int Count { get; }
    ///
    /// is the length field of the array in "_items", read where "Count" is written. The property
    /// is declared "{ get; }" and cannot be assigned: assign the field it names.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class NativeFieldNameAttribute : Attribute
    {
        public NativeFieldNameAttribute(string path)
        {
        }
    }
}