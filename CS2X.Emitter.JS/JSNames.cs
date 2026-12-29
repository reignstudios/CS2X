using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

/// <summary>
/// JavaScript identifiers for IR entities.
///
/// The scheme is the one of the C emitter, so the two outputs read alike:
///   type            Namespace_Type            (generic arguments are appended)
///   method          Type_Method               (+ type arguments, + "__" parameter types when overloaded)
///   static field    Type_Field
/// Every global name goes through one table, so two C# names that become the same identifier get
/// a numeric suffix. The whole program is inside one function, so "global" means the top level
/// of that function and nothing leaks into the page.
///
/// Names the emitter invents contain a "$", which no name made from C# does ($this, $t1, T$copy,
/// p$o): the two kinds cannot meet. The runtime file owns the prefixes cs2x_ and CS2X_.
/// </summary>
internal sealed class JSNames
{
    private static readonly HashSet<string> Reserved = new(StringComparer.Ordinal)
    {
        // keywords, and the words strict mode reserves
        "break", "case", "catch", "class", "const", "continue", "debugger", "default", "delete", "do", "else", "enum",
        "export", "extends", "false", "finally", "for", "function", "if", "import", "in", "instanceof", "new", "null",
        "return", "super", "switch", "this", "throw", "true", "try", "typeof", "var", "void", "while", "with",
        "implements", "interface", "let", "package", "private", "protected", "public", "static", "yield", "await", "async",
        "arguments", "eval", "of", "get", "set",
        // values and objects of the language and of its hosts that the runtime or generated code names
        "undefined", "NaN", "Infinity", "globalThis", "window", "self", "global", "document", "navigator", "location",
        "console", "process", "require", "module", "exports", "Buffer",
        "Object", "Function", "Array", "String", "Number", "Boolean", "Symbol", "BigInt", "Math", "Date", "JSON", "RegExp",
        "Error", "TypeError", "RangeError", "Map", "Set", "WeakMap", "WeakSet", "Promise", "Proxy", "Reflect",
        "ArrayBuffer", "DataView", "Int8Array", "Uint8Array", "Uint8ClampedArray", "Int16Array", "Uint16Array",
        "Int32Array", "Uint32Array", "Float32Array", "Float64Array", "BigInt64Array", "BigUint64Array",
        "isNaN", "isFinite", "parseInt", "parseFloat", "setTimeout", "setInterval", "alert", "name", "length", "status", "top", "parent"
    };

    /// <summary>Property names every JavaScript object already has a meaning for.</summary>
    private static readonly HashSet<string> ObjectMembers = new(StringComparer.Ordinal)
    {
        "__proto__", "constructor", "toString", "toLocaleString", "valueOf", "hasOwnProperty", "isPrototypeOf",
        "propertyIsEnumerable", "__defineGetter__", "__defineSetter__", "__lookupGetter__", "__lookupSetter__", "v"
    };

    /// <summary>True for a word of JavaScript, or a name of JavaScript or of its hosts that the file uses itself.</summary>
    public static bool IsReserved(string name) => Reserved.Contains(name);

    /// <summary>True for the name of a member every JavaScript object has already.</summary>
    public static bool IsMemberOfEveryObject(string name) => name != "v" && ObjectMembers.Contains(name);

    private readonly HashSet<string> _globals = new(StringComparer.Ordinal);
    private readonly Dictionary<IRType, string> _types = new();
    private readonly Dictionary<IRMethod, string> _methods = new();
    private readonly Dictionary<IRField, string> _staticFields = new();
    private readonly Dictionary<IRField, string> _fields = new();

    public JSNames()
    {
        foreach (string reserved in Reserved) _globals.Add(reserved);
    }

    /// <summary>
    /// Turns any text into an identifier fragment of letters, digits and "_". "[]" becomes
    /// "_Array", ">" and spaces are dropped, and every other run of characters becomes one "_".
    /// The same rule as in the C emitter, so that a C# name reads the same in both outputs.
    /// </summary>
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

    private static bool IsRuntimeName(string name)
    {
        return name.StartsWith("cs2x_", StringComparison.Ordinal) || name.StartsWith("CS2X_", StringComparison.Ordinal);
    }

    private string Unique(string candidate)
    {
        if (IsRuntimeName(candidate)) candidate = "m_" + candidate;
        string name = candidate;
        int counter = 2;
        while (_globals.Contains(name)) name = candidate + "_" + counter++;
        _globals.Add(name);
        return name;
    }

    public bool IsGlobal(string name) => _globals.Contains(name);

    /// <summary>A name for a local or a parameter. The caller makes it unique within its function.</summary>
    public static string Local(string name)
    {
        string result = Sanitize(name);
        if (IsRuntimeName(result)) result = "m_" + result;
        return result;
    }

    public string Type(IRType type)
    {
        if (!_types.TryGetValue(type, out string? name))
        {
            name = Unique(Sanitize(type.FullName));
            _types.Add(type, name);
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

    /// <summary>
    /// The property name of an instance field: its C# name, or the name the core library gives
    /// ([CS2X.Native("length")]). An object has the fields of all its base classes as properties
    /// of its own, so a field that a base class also has under that name gets the depth of its
    /// class appended.
    /// </summary>
    public string Field(IRField field)
    {
        if (_fields.TryGetValue(field, out string? name)) return name;

        // Name the fields of the base classes first, so that the names taken are known.
        IRType type = field.DeclaringType;
        if (type.BaseType != null)
        {
            foreach (IRField inherited in type.BaseType.Fields) Field(inherited);
        }

        var taken = new HashSet<string>(StringComparer.Ordinal);
        int depth = 0;
        for (IRType? ancestor = type.BaseType; ancestor != null; ancestor = ancestor.BaseType)
        {
            depth++;
            foreach (IRField inherited in ancestor.Fields) taken.Add(Field(inherited));
        }

        foreach (IRField member in type.Fields)
        {
            if (_fields.ContainsKey(member)) continue;
            string candidate = member.NativeName ?? Sanitize(member.Name);
            if (ObjectMembers.Contains(candidate) || IsRuntimeName(candidate)) candidate += "$";
            string unique = candidate;
            int counter = 0;
            while (!taken.Add(unique)) unique = candidate + "$" + (counter++ == 0 ? depth.ToString() : depth + "_" + counter);
            _fields.Add(member, unique);
        }

        if (!_fields.TryGetValue(field, out name))
        {
            name = field.NativeName ?? Sanitize(field.Name);
            _fields.Add(field, name);
        }
        return name;
    }

    public string Copy(IRType type) => Type(type) + "$copy";
    public string Clone(IRType type) => Type(type) + "$clone";

}