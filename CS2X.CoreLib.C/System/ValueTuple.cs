namespace System
{
    // Tuples. A C# tuple type "(T1 a, T2 b)" is System.ValueTuple<T1, T2> with other names for its
    // fields, so a tuple is a plain struct: it lives where it is declared (a local, a field, an
    // array element), is copied by value and is never allocated on its own. CS2X does not call
    // the constructors for a tuple written in source: "(a, b)" assigns the fields.
    //
    // Tuples have two to seven elements. C# makes a longer one by nesting an eighth type argument
    // (TRest), which CS2X does not have: C# reports such a tuple as an error (CS8179).
    //
    // == and != on tuples compare the elements and never come here. Equals and GetHashCode are
    // what a boxed tuple gets, and they box the elements that are value types.

    internal static class TupleHelpers
    {
        // Unsigned, so that the sums and products of the hash of a tuple wrap around: those of a
        // signed integer are undefined behaviour in C where they leave its range.
        public static uint Hash(object value)
        {
            return value == null ? 0u : (uint)value.GetHashCode();
        }
    }

    public struct ValueTuple<T1, T2>
    {
        public T1 Item1;
        public T2 Item2;

        public ValueTuple(T1 item1, T2 item2)
        {
            Item1 = item1;
            Item2 = item2;
        }

        public bool Equals(ValueTuple<T1, T2> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2> && Equals((ValueTuple<T1, T2>)obj);
        }

        public override int GetHashCode()
        {
            return (int)(TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ")";
        }
    }

    public struct ValueTuple<T1, T2, T3>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;

        public ValueTuple(T1 item1, T2 item2, T3 item3)
        {
            Item1 = item1;
            Item2 = item2;
            Item3 = item3;
        }

        public bool Equals(ValueTuple<T1, T2, T3> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2) && object.Equals(Item3, other.Item3);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2, T3> && Equals((ValueTuple<T1, T2, T3>)obj);
        }

        public override int GetHashCode()
        {
            return (int)((TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2)) * 31 + TupleHelpers.Hash(Item3));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ", " + Item3 + ")";
        }
    }

    public struct ValueTuple<T1, T2, T3, T4>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;
        public T4 Item4;

        public ValueTuple(T1 item1, T2 item2, T3 item3, T4 item4)
        {
            Item1 = item1;
            Item2 = item2;
            Item3 = item3;
            Item4 = item4;
        }

        public bool Equals(ValueTuple<T1, T2, T3, T4> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2) && object.Equals(Item3, other.Item3)
                && object.Equals(Item4, other.Item4);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2, T3, T4> && Equals((ValueTuple<T1, T2, T3, T4>)obj);
        }

        public override int GetHashCode()
        {
            return (int)(((TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2)) * 31 + TupleHelpers.Hash(Item3)) * 31 + TupleHelpers.Hash(Item4));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ", " + Item3 + ", " + Item4 + ")";
        }
    }

    public struct ValueTuple<T1, T2, T3, T4, T5>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;
        public T4 Item4;
        public T5 Item5;

        public ValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
        {
            Item1 = item1;
            Item2 = item2;
            Item3 = item3;
            Item4 = item4;
            Item5 = item5;
        }

        public bool Equals(ValueTuple<T1, T2, T3, T4, T5> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2) && object.Equals(Item3, other.Item3)
                && object.Equals(Item4, other.Item4) && object.Equals(Item5, other.Item5);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2, T3, T4, T5> && Equals((ValueTuple<T1, T2, T3, T4, T5>)obj);
        }

        public override int GetHashCode()
        {
            return (int)((((TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2)) * 31 + TupleHelpers.Hash(Item3)) * 31 + TupleHelpers.Hash(Item4)) * 31
                + TupleHelpers.Hash(Item5));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ", " + Item3 + ", " + Item4 + ", " + Item5 + ")";
        }
    }

    public struct ValueTuple<T1, T2, T3, T4, T5, T6>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;
        public T4 Item4;
        public T5 Item5;
        public T6 Item6;

        public ValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
        {
            Item1 = item1;
            Item2 = item2;
            Item3 = item3;
            Item4 = item4;
            Item5 = item5;
            Item6 = item6;
        }

        public bool Equals(ValueTuple<T1, T2, T3, T4, T5, T6> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2) && object.Equals(Item3, other.Item3)
                && object.Equals(Item4, other.Item4) && object.Equals(Item5, other.Item5) && object.Equals(Item6, other.Item6);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2, T3, T4, T5, T6> && Equals((ValueTuple<T1, T2, T3, T4, T5, T6>)obj);
        }

        public override int GetHashCode()
        {
            return (int)(((((TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2)) * 31 + TupleHelpers.Hash(Item3)) * 31 + TupleHelpers.Hash(Item4)) * 31
                + TupleHelpers.Hash(Item5)) * 31 + TupleHelpers.Hash(Item6));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ", " + Item3 + ", " + Item4 + ", " + Item5 + ", " + Item6 + ")";
        }
    }

    public struct ValueTuple<T1, T2, T3, T4, T5, T6, T7>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;
        public T4 Item4;
        public T5 Item5;
        public T6 Item6;
        public T7 Item7;

        public ValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
        {
            Item1 = item1;
            Item2 = item2;
            Item3 = item3;
            Item4 = item4;
            Item5 = item5;
            Item6 = item6;
            Item7 = item7;
        }

        public bool Equals(ValueTuple<T1, T2, T3, T4, T5, T6, T7> other)
        {
            return object.Equals(Item1, other.Item1) && object.Equals(Item2, other.Item2) && object.Equals(Item3, other.Item3)
                && object.Equals(Item4, other.Item4) && object.Equals(Item5, other.Item5) && object.Equals(Item6, other.Item6)
                && object.Equals(Item7, other.Item7);
        }

        public override bool Equals(object obj)
        {
            return obj is ValueTuple<T1, T2, T3, T4, T5, T6, T7> && Equals((ValueTuple<T1, T2, T3, T4, T5, T6, T7>)obj);
        }

        public override int GetHashCode()
        {
            return (int)((((((TupleHelpers.Hash(Item1) * 31 + TupleHelpers.Hash(Item2)) * 31 + TupleHelpers.Hash(Item3)) * 31 + TupleHelpers.Hash(Item4)) * 31
                + TupleHelpers.Hash(Item5)) * 31 + TupleHelpers.Hash(Item6)) * 31 + TupleHelpers.Hash(Item7));
        }

        public override string ToString()
        {
            return "(" + Item1 + ", " + Item2 + ", " + Item3 + ", " + Item4 + ", " + Item5 + ", " + Item6 + ", " + Item7 + ")";
        }
    }
}

namespace System.Runtime.CompilerServices
{
    // The C# compiler puts this attribute on a member whose type has tuple element names, and does
    // not accept such a member without it. The names are only C#'s: CS2X does not read them.
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.Property | AttributeTargets.ReturnValue
        | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Event)]
    public sealed class TupleElementNamesAttribute : Attribute
    {
        public TupleElementNamesAttribute(string[] transformNames)
        {
        }
    }
}
