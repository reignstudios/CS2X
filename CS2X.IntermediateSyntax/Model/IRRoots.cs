namespace CS2X.IntermediateSyntax;

/// <summary>
/// How a program that has no <c>Main</c> is loaded. Such a program is not run from one place:
/// it is a set of classes that each stand for themselves (the shaders of a shader target), and
/// what is reachable is what their marked methods reach.
///
/// A target that has such programs names the class they derive from and the attributes that
/// mark the methods something outside the program calls. Every class of the project that
/// derives from that class, is not abstract and not generic, is a root
/// (<see cref="IRProgram.Roots"/>), and the program is everything its marked methods and its
/// constructor reach. A target may also name an attribute a class must have to be a root
/// (<see cref="TypeAttribute"/>): a class without it is then only what other classes derive
/// from. A target that gives no IRRoots gets a program that starts at <c>Main</c>, as before.
/// </summary>
public sealed class IRRoots
{
    public IRRoots(string baseType, IReadOnlyList<string> methodAttributes, string? typeAttribute = null)
    {
        BaseType = baseType;
        MethodAttributes = methodAttributes;
        TypeAttribute = typeAttribute;
    }

    /// <summary>The full name of the attribute class a class must have to be a root, or null where every class that derives from <see cref="BaseType"/> is one: <c>CS2X.ShaderEmitAttribute</c>.</summary>
    public string? TypeAttribute { get; }

    /// <summary>The full name of the class every root derives from: <c>CS2X.Shader</c>.</summary>
    public string BaseType { get; }

    /// <summary>The full names of the attribute classes that mark a method as one that is called from outside: <c>CS2X.VertexAttribute</c>.</summary>
    public IReadOnlyList<string> MethodAttributes { get; }

    /// <summary>
    /// The name of an attribute class of the namespace <c>CS2X</c> that says what a declaration
    /// is in the language of this build, or null: <c>HlslAttribute</c>. Core libraries that are
    /// one source for several languages (the shader targets, CS2X.CoreLib.Shaders) say what a
    /// declaration is in each language side by side (<c>[Hlsl("lerp"), Glsl("mix")]</c>), and
    /// the target of a build names its own here. A declaration with that attribute has its text
    /// as its native name; one without it has the text of <c>[CS2X.Native]</c>, which is then
    /// what the declaration is in every language. The loader knows no target: it reads the
    /// attribute it is told.
    /// </summary>
    public string? NativeAttribute { get; init; }
}

/// <summary>One class a program without an entry point starts from (<see cref="IRRoots"/>).</summary>
public sealed class IRRoot
{
    public IRRoot(IRType type) => Type = type;

    public IRType Type { get; }

    /// <summary>
    /// The marked methods of the class and of the classes it derives from, those of the base
    /// classes first, each as it is declared with its attribute. Where a marked method is
    /// virtual, what runs for this class is the entry of its slot in the virtual table of
    /// <see cref="Type"/> (<see cref="Implementation"/>).
    /// </summary>
    public List<IRMethod> Methods { get; } = new();

    /// <summary>
    /// The constructor without parameters of the class, or null when it has none. Nothing calls
    /// it; it is loaded because it says what the fields of the class start as (the assignments
    /// at its start, and those of the constructors of the base classes it calls).
    /// </summary>
    public IRMethod? Constructor { get; set; }

    /// <summary>The method that runs for <see cref="Type"/> where <paramref name="method"/> is called on it: the method itself, or what overrides it.</summary>
    public IRMethod Implementation(IRMethod method)
    {
        return method.VirtualSlot >= 0 && method.VirtualSlot < Type.VirtualTable.Count ? Type.VirtualTable[method.VirtualSlot] : method;
    }
}
