using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

/// <summary>
/// C identifiers for IR entities.
///
/// Naming scheme (kept readable so the generated C can be debugged by hand):
///   type            Namespace_Type            (generic arguments are appended)
///   method          Type_Method               (+ type arguments, + "__" parameter types when overloaded)
///   static field    Type_Field
///   synthesized     Type__vtable, Type__vt, Type__box, Type__default, Type__cctor
/// Every global name goes through one table, so two C# names that sanitize to the same C identifier
/// get a numeric suffix. C89's 31-character significance limit for identifiers is not handled yet.
/// </summary>
internal sealed class CNames
{
    private static readonly HashSet<string> Reserved = new(StringComparer.Ordinal)
    {
        // C89
        "auto", "break", "case", "char", "const", "continue", "default", "do", "double", "else", "enum", "extern",
        "float", "for", "goto", "if", "int", "long", "register", "return", "short", "signed", "sizeof", "static",
        "struct", "switch", "typedef", "union", "unsigned", "void", "volatile", "while",
        // later C standards and common extensions
        "inline", "restrict", "asm", "typeof", "near", "far", "huge", "pascal", "cdecl", "interrupt", "fortran",
        // C++ (the output may be read by C++ tooling)
        "bool", "catch", "class", "delete", "explicit", "export", "false", "friend", "mutable", "namespace", "new",
        "operator", "private", "protected", "public", "template", "this", "throw", "true", "try", "typeid",
        "typename", "using", "virtual", "wchar_t", "and", "or", "not", "xor",
        // standard library and platform macros/objects
        "NULL", "EOF", "FILE", "stdin", "stdout", "stderr", "errno", "main", "environ", "assert", "offsetof",
        "size_t", "ptrdiff_t", "jmp_buf", "setjmp", "longjmp", "va_list", "min", "max", "small", "interface",
        "TRUE", "FALSE", "BOOL", "CONST", "VOID", "IN", "OUT", "OPTIONAL", "ERROR", "DELETE", "INFINITE",
        "HUGE_VAL", "INT_MAX", "INT_MIN", "CHAR_BIT", "RAND_MAX", "BUFSIZ", "SEEK_SET",
        // used by the emitter: the receiver parameter and the embedded base struct member
        "self", "self_slot", "base"
    };

    private readonly HashSet<string> _globals = new(StringComparer.Ordinal);
    private readonly HashSet<string> _locals = new(StringComparer.Ordinal);
    private readonly Dictionary<IRType, string> _types = new();
    private readonly Dictionary<IRMethod, string> _methods = new();
    private readonly Dictionary<IRField, string> _staticFields = new();
    private readonly Dictionary<IRField, string> _fields = new();

    public CNames()
    {
        foreach (string reserved in Reserved) _globals.Add(reserved);
    }

    public static bool IsReserved(string identifier)
    {
        return Reserved.Contains(identifier)
            || identifier.StartsWith("cs2x_", StringComparison.Ordinal)
            || identifier.StartsWith("CS2X_", StringComparison.Ordinal)
            || identifier.StartsWith("GC_", StringComparison.Ordinal);
    }

    /// <summary>Turns any text into a valid C identifier fragment.</summary>
    public static string Sanitize(string text)
    {
        var builder = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
            {
                builder.Append(c);
            }
            else if (c == '[' && i + 1 < text.Length && text[i + 1] == ']')
            {
                builder.Append("_Array");
                i++;
            }
            else if (c == '>' || c == ' ')
            {
                // dropped
            }
            else if (builder.Length == 0 || builder[^1] != '_')
            {
                builder.Append('_');
            }
        }

        string result = builder.ToString().Trim('_');
        if (result.Length == 0) result = "_";
        if (result[0] >= '0' && result[0] <= '9') result = "_" + result;
        return result;
    }

    /// <summary>A member, local or parameter name that cannot clash with C keywords or common macros.</summary>
    public static string Local(string name)
    {
        string result = Sanitize(name);

        // "_Upper" and "__" prefixes are reserved for the C implementation.
        if (result.Length > 1 && result[0] == '_' && (result[1] == '_' || (result[1] >= 'A' && result[1] <= 'Z'))) result = "m" + result;
        if (IsReserved(result)) result += "_";
        return result;
    }

    private string Unique(string candidate)
    {
        // The native runtime and BoehmGC own these prefixes. Generated names can have external
        // linkage (multi-file output), so they must stay out of them.
        if (candidate.StartsWith("cs2x_", StringComparison.Ordinal)
            || candidate.StartsWith("CS2X_", StringComparison.Ordinal)
            || candidate.StartsWith("GC_", StringComparison.Ordinal))
        {
            candidate = "m_" + candidate;
        }

        string name = candidate;
        int counter = 2;
        while (_globals.Contains(name) || _locals.Contains(name)) name = candidate + "_" + counter++;
        _globals.Add(name);
        return name;
    }

    public bool IsGlobal(string name) => _globals.Contains(name);

    /// <summary>Records a function-local name so that globals named later cannot be shadowed by it.</summary>
    public void NoteLocal(string name) => _locals.Add(name);

    public string Global(string candidate) => Unique(Sanitize(candidate));

    public string Type(IRType type)
    {
        if (!_types.TryGetValue(type, out string? name))
        {
            name = Unique(Sanitize(type.FullName));
            _types.Add(type, name);

            // Reserve the synthesized names that belong to this type.
            _globals.Add(name + "__vtable");
            _globals.Add(name + "__vt");
            _globals.Add(name + "__box");
            _globals.Add(name + "__default");
            _globals.Add(name + "__cctor_run");
            _globals.Add(name + "__cctor_state");
        }
        return name;
    }

    public string Method(IRMethod method)
    {
        if (!_methods.TryGetValue(method, out string? name))
        {
            var builder = new StringBuilder();
            builder.Append(Type(method.DeclaringType)).Append('_');
            builder.Append(method.Kind switch
            {
                IRMethodKind.Constructor => "_ctor",
                IRMethodKind.StaticConstructor => "_cctor",
                _ => Sanitize(method.Name)
            });

            foreach (IRType argument in method.TypeArguments) builder.Append('_').Append(Sanitize(argument.Name));

            if (method.IsOverloaded && method.Parameters.Count > 0)
            {
                builder.Append('_');
                foreach (IRParameter parameter in method.Parameters) builder.Append('_').Append(Sanitize(parameter.Type.Name));
            }

            name = Unique(builder.ToString());
            _methods.Add(method, name);
        }
        return name;
    }

    public string StaticField(IRField field)
    {
        if (!_staticFields.TryGetValue(field, out string? name))
        {
            name = Unique(Type(field.DeclaringType) + "_" + Sanitize(field.Name));
            _staticFields.Add(field, name);
        }
        return name;
    }

    /// <summary>The struct member name of an instance field.</summary>
    public string Field(IRField field)
    {
        if (field.NativeName != null) return field.NativeName;
        if (!_fields.TryGetValue(field, out string? name))
        {
            name = Local(field.Name);
            var taken = new HashSet<string>(field.DeclaringType.Fields.Where(f => !ReferenceEquals(f, field) && _fields.ContainsKey(f)).Select(f => _fields[f]));
            string candidate = name;
            int counter = 2;
            while (taken.Contains(candidate)) candidate = name + "_" + counter++;
            name = candidate;
            _fields.Add(field, name);
        }
        return name;
    }

    public string VTableStruct(IRType type) => Type(type) + "__vtable";
    public string VTableInstance(IRType type) => Type(type) + "__vt";
    public string BoxStruct(IRType type) => Type(type) + "__box";
    public string DefaultValue(IRType type) => Type(type) + "__default";
    public string StaticConstructorState(IRType type) => Type(type) + "__cctor_state";
    public string StaticConstructorRun(IRType type) => Type(type) + "__cctor_run";
}
