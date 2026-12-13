using System.Collections.Generic;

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
    // == and != on tuples compare the elements and never come here. Equals and GetHashCode compare
    // and hash the elements through EqualityComparer<T>, which boxes nothing. A tuple is a value
    // type and no object, so it has no Equals(object).
    //
    // The hash is added up as unsigned numbers, so that the sums and products wrap around: those
    // of a signed integer are undefined behaviour in C where they leave its range.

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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2);
        }

        public override int GetHashCode()
        {
            return (int)((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2));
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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2) && EqualityComparer<T3>.Default.Equals(Item3, other.Item3);
        }

        public override int GetHashCode()
        {
            return (int)(((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2)) * 31 + (uint)EqualityComparer<T3>.Default.GetHashCode(Item3));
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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2) && EqualityComparer<T3>.Default.Equals(Item3, other.Item3)
                && EqualityComparer<T4>.Default.Equals(Item4, other.Item4);
        }

        public override int GetHashCode()
        {
            return (int)((((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2)) * 31 + (uint)EqualityComparer<T3>.Default.GetHashCode(Item3)) * 31 + (uint)EqualityComparer<T4>.Default.GetHashCode(Item4));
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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2) && EqualityComparer<T3>.Default.Equals(Item3, other.Item3)
                && EqualityComparer<T4>.Default.Equals(Item4, other.Item4) && EqualityComparer<T5>.Default.Equals(Item5, other.Item5);
        }

        public override int GetHashCode()
        {
            return (int)(((((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2)) * 31 + (uint)EqualityComparer<T3>.Default.GetHashCode(Item3)) * 31 + (uint)EqualityComparer<T4>.Default.GetHashCode(Item4)) * 31
                + (uint)EqualityComparer<T5>.Default.GetHashCode(Item5));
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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2) && EqualityComparer<T3>.Default.Equals(Item3, other.Item3)
                && EqualityComparer<T4>.Default.Equals(Item4, other.Item4) && EqualityComparer<T5>.Default.Equals(Item5, other.Item5) && EqualityComparer<T6>.Default.Equals(Item6, other.Item6);
        }

        public override int GetHashCode()
        {
            return (int)((((((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2)) * 31 + (uint)EqualityComparer<T3>.Default.GetHashCode(Item3)) * 31 + (uint)EqualityComparer<T4>.Default.GetHashCode(Item4)) * 31
                + (uint)EqualityComparer<T5>.Default.GetHashCode(Item5)) * 31 + (uint)EqualityComparer<T6>.Default.GetHashCode(Item6));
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
            return EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2) && EqualityComparer<T3>.Default.Equals(Item3, other.Item3)
                && EqualityComparer<T4>.Default.Equals(Item4, other.Item4) && EqualityComparer<T5>.Default.Equals(Item5, other.Item5) && EqualityComparer<T6>.Default.Equals(Item6, other.Item6)
                && EqualityComparer<T7>.Default.Equals(Item7, other.Item7);
        }

        public override int GetHashCode()
        {
            return (int)(((((((uint)EqualityComparer<T1>.Default.GetHashCode(Item1) * 31 + (uint)EqualityComparer<T2>.Default.GetHashCode(Item2)) * 31 + (uint)EqualityComparer<T3>.Default.GetHashCode(Item3)) * 31 + (uint)EqualityComparer<T4>.Default.GetHashCode(Item4)) * 31
                + (uint)EqualityComparer<T5>.Default.GetHashCode(Item5)) * 31 + (uint)EqualityComparer<T6>.Default.GetHashCode(Item6)) * 31 + (uint)EqualityComparer<T7>.Default.GetHashCode(Item7));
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
