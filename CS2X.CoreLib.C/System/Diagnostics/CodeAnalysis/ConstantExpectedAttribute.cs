namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// On a parameter: the argument has to be a constant. The intrinsics classes
    /// (System.Runtime.Intrinsics.X86 and the others) mark the immediate operands of an
    /// instruction with it. In CS2X such an argument must be a constant where the method is
    /// called (CS2X2001 otherwise): the constant is written into the instruction, and nothing
    /// stands in for a value that is only known while the program runs, which .NET has.
    /// The Min and Max of .NET's attribute are not here: they are of type object, and CS2X
    /// has no boxing.
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
    public sealed class ConstantExpectedAttribute : Attribute
    {
        public ConstantExpectedAttribute()
        {
        }
    }
}
