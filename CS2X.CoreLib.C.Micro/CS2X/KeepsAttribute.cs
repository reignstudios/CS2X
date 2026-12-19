using System;

namespace CS2X
{
    /// <summary>
    /// Says that a method keeps the object it is given for this parameter, or frees it: the
    /// object is the method's from the call on. A new object that is passed for any other
    /// parameter is only lent: the compiler frees it once the expression of the call has been
    /// evaluated ("Print(a + b)"). One that is passed for a parameter with this attribute is not
    /// freed by the compiler ("list.Add(new Item())", "new Exception(a + b)").
    ///
    /// It only matters where the argument is a new object written in the call itself. It is a
    /// promise of the method, and nothing checks that the method keeps it. A method that keeps
    /// an object without the attribute is left with a freed object when it is given a new one
    /// directly.
    ///
    /// On a parameter of an indexer it is about what is stored: reading an element lends its
    /// arguments ("table[a + b]" frees the key after the read), and writing one keeps them.
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class KeepsAttribute : Attribute
    {
    }
}
