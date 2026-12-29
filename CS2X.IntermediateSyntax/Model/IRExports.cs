namespace CS2X.IntermediateSyntax;

/// <summary>
/// A method of a program that is built as a library, which the program of a host calls: a
/// static method with <c>[UnmanagedCallersOnly(EntryPoint = "name")]</c>
/// (<see cref="IRProgram.Exports"/>).
///
/// The method is a root of the program, as <c>Main</c> is: it and what it reaches are loaded
/// although no C# code calls it (the C# compiler refuses such a call). The C# compiler has
/// also seen to its signature: it is static and not generic, takes nothing by reference, and
/// its parameters and its result are numbers, bool, char, enums and structs without a
/// reference in them.
///
/// The loader knows no target. It has checked that <see cref="Name"/> is a name of one method
/// of the program; whether it is a word of the language the library is written in is for the
/// emitter to say, and so is how the method is made visible to a host.
/// </summary>
public sealed class IRExport
{
    /// <summary>The full name of the attribute class that marks an exported method.</summary>
    public const string AttributeName = "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute";

    /// <summary>The name of the field of the attribute that gives the name a host calls the method by.</summary>
    public const string EntryPointName = "EntryPoint";

    public IRExport(IRMethod method, string name)
    {
        Method = method;
        Name = name;
    }

    public IRMethod Method { get; }

    /// <summary>The name a host calls the method by, exactly as the program wrote it.</summary>
    public string Name { get; }

    public IRSourceLocation? Location { get; set; }
}
