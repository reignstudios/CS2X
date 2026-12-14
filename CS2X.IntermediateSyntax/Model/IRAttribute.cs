namespace CS2X.IntermediateSyntax;

/// <summary>
/// An attribute the program wrote on a type, a field, a method or a parameter, as data: the name
/// of its class and the constants it was given. The class of the attribute is not loaded for it
/// and is not part of the program, so recording attributes adds no type and no method.
///
/// The attributes the loader itself acts on ([CS2X.Native] and the like) are here as well; what
/// they mean is still read from the properties they set (<see cref="IRType.NativeName"/>).
/// A target reads the attributes its core library defines: a shader target finds the function of
/// a stage by one, and the stream slot of a field.
/// </summary>
public sealed class IRAttribute
{
    public IRAttribute(string name, IReadOnlyList<object?> arguments, IReadOnlyDictionary<string, object?> namedArguments)
    {
        Name = name;
        Arguments = arguments;
        NamedArguments = namedArguments;
    }

    /// <summary>The full name of the attribute class: <c>CS2X.VertexAttribute</c>.</summary>
    public string Name { get; }

    /// <summary>
    /// The arguments of the constructor, in order. Each is null, a bool, a char, a string, a
    /// float, a double or a boxed integer (the value of an enum is the integer under it); an
    /// array is an <c>object?[]</c> of those, and a <c>typeof</c> is the full name of its type.
    /// </summary>
    public IReadOnlyList<object?> Arguments { get; }

    /// <summary>The properties and fields set by name (<c>[A(Slot = 1)]</c>), with values as in <see cref="Arguments"/>.</summary>
    public IReadOnlyDictionary<string, object?> NamedArguments { get; }

    public IRSourceLocation? Location { get; set; }

    /// <summary>True when the attribute class has this full name, with or without the "Attribute" at its end.</summary>
    public bool Is(string name)
    {
        return Name == name || (Name.Length == name.Length + 9 && Name.EndsWith("Attribute", StringComparison.Ordinal) && Name.StartsWith(name, StringComparison.Ordinal));
    }

    /// <summary>The first of the attributes with this name (<see cref="Is"/>), or null.</summary>
    public static IRAttribute? Find(IReadOnlyList<IRAttribute> attributes, string name)
    {
        foreach (IRAttribute attribute in attributes)
        {
            if (attribute.Is(name)) return attribute;
        }
        return null;
    }

    /// <summary>The argument at this place as an integer, or <paramref name="otherwise"/> when there is none or it is no integer.</summary>
    public int Int32(int index, int otherwise = 0)
    {
        if (index >= Arguments.Count) return otherwise;
        return Arguments[index] switch
        {
            int value => value,
            byte value => value,
            sbyte value => value,
            short value => value,
            ushort value => value,
            uint value => (int)value,
            long value => (int)value,
            ulong value => (int)value,
            _ => otherwise
        };
    }

    /// <summary>The argument at this place as a text, or null when there is none or it is no text.</summary>
    public string? Text(int index) => index < Arguments.Count ? Arguments[index] as string : null;

    public override string ToString() => Arguments.Count == 0 ? Name : $"{Name}({string.Join(", ", Arguments)})";
}
