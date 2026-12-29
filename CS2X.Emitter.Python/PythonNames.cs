using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

/// <summary>
/// Python identifiers for IR entities.
///
/// The scheme is the one of the C and JavaScript emitters, so the outputs read alike:
///   type            Namespace_Type            (generic arguments are appended)
///   method          Type_Method               (+ type arguments, + "__" parameter types when overloaded)
///   static field    Type_Field
/// Every name of the file goes through one table, so two C# names that become the same
/// identifier get a numeric suffix. All of them are given out before any code is written:
/// a local of a function that had the name of a function or a static would hide it.
///
/// Python 2 allows only ASCII in a name, so every other character becomes "_". The runtime
/// file owns the prefix cs2x_, and so do the names the emitter invents for attributes of a
/// class; no name made from C# begins with it.
/// </summary>
internal sealed class PythonNames
{
    /// <summary>Words a name of the program must not be: the keywords of Python 2 and 3, and the names of Python the runtime and the code use.</summary>
    private static readonly HashSet<string> Reserved = new(StringComparer.Ordinal)
    {
        "False", "None", "True", "and", "as", "assert", "async", "await", "break", "class", "continue", "def", "del", "elif", "else",
        "except", "exec", "finally", "for", "from", "global", "if", "import", "in", "is", "lambda", "nonlocal", "not", "or", "pass",
        "print", "raise", "return", "try", "while", "with", "yield", "match", "case", "type",
        "abs", "all", "any", "ascii", "bin", "bool", "bytearray", "bytes", "callable", "chr", "classmethod", "compile", "complex",
        "delattr", "dict", "dir", "divmod", "enumerate", "eval", "filter", "float", "format", "frozenset", "getattr", "globals",
        "hasattr", "hash", "help", "hex", "id", "input", "int", "isinstance", "issubclass", "iter", "len", "list", "locals", "long",
        "map", "max", "memoryview", "min", "next", "object", "oct", "open", "ord", "pow", "property", "range", "repr", "reversed",
        "round", "set", "setattr", "slice", "sorted", "staticmethod", "str", "sum", "super", "tuple", "unichr", "unicode", "vars",
        "xrange", "zip", "basestring", "buffer", "cmp", "coerce", "intern", "reduce", "reload", "apply", "file", "raw_input",
        "Exception", "BaseException", "ArithmeticError", "AttributeError", "IndexError", "KeyError", "LookupError", "MemoryError",
        "NameError", "OverflowError", "RuntimeError", "StopIteration", "SystemExit", "TypeError", "ValueError", "ZeroDivisionError",
        "KeyboardInterrupt", "NotImplemented", "Ellipsis",
        "gc", "math", "os", "struct", "sys", "time", "threading", "functools", "msvcrt", "traceback", "self"
    };

    /// <summary>Attribute names an object of Python already has a meaning for (an exception is a BaseException).</summary>
    private static readonly HashSet<string> ReservedAttributes = new(StringComparer.Ordinal)
    {
        "args", "message", "with_traceback", "add_note", "v"
    };

    private readonly HashSet<string> _globals = new(StringComparer.Ordinal);
    private readonly Dictionary<IRType, string> _types = new();
    private readonly Dictionary<IRMethod, string> _methods = new();
    private readonly Dictionary<IRField, string> _staticFields = new();
    private readonly Dictionary<IRField, string> _fields = new();
    private readonly Dictionary<(IRType, string), string> _typeNames = new();
    private readonly HashSet<string> _attributes = new(StringComparer.Ordinal);

    public PythonNames()
    {
        foreach (string reserved in Reserved) _globals.Add(reserved);
    }

    /// <summary>
    /// Turns any text into an identifier fragment of letters, digits and "_". "[]" becomes
    /// "_Array", ">" and spaces are dropped, and every other run of characters becomes one "_".
    /// The same rule as in the C emitter, so that a C# name reads the same in every output.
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
        return name.StartsWith("cs2x_", StringComparison.Ordinal);
    }

    private string Unique(string candidate, bool own = false)
    {
        if (!own && IsRuntimeName(candidate)) candidate = "m_" + candidate;
        string name = candidate;
        int counter = 2;
        while (_globals.Contains(name)) name = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
        _globals.Add(name);
        return name;
    }

    /// <summary>True for a word of Python and a name of Python the runtime and the code use: no function of the file can have it.</summary>
    public static bool IsReserved(string name) => Reserved.Contains(name);

    /// <summary>
    /// Takes a name of the file for something a host calls by exactly that name
    /// (PythonEmitter.Library.cs). False when the name is taken already. It is called before
    /// any name is made from C#, so that those go around it.
    /// </summary>
    public bool Reserve(string name) => _globals.Add(name);

    /// <summary>True for a name of the file, and for a word of Python: a local must not have it.</summary>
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

    /// <summary>A name of the file that belongs to a type: "Type_suffix".</summary>
    public string OfType(IRType type, string suffix)
    {
        if (!_typeNames.TryGetValue((type, suffix), out string? name))
        {
            name = Unique(Type(type) + "_" + suffix);
            _typeNames.Add((type, suffix), name);
        }
        return name;
    }

    /// <summary>A name of the file the emitter invents. It begins with cs2x_, as the names of the runtime do.</summary>
    public string Global(string candidate) => Unique(candidate, own: true);

    /// <summary>The attribute a class has for a virtual method: every class that implements the slot sets it.</summary>
    public string Slot(IRMethod method)
    {
        IRMethod slot = method.SlotMethod ?? method;
        string name = Sanitize(slot.Name) + "_v" + method.VirtualSlot.ToString(CultureInfo.InvariantCulture);
        _attributes.Add(name);
        return name;
    }

    /// <summary>
    /// The attribute name of an instance field: its C# name. An object has the fields of all
    /// its base classes as attributes of its own, so a field that a base class also has under
    /// that name gets the depth of its class appended.
    /// </summary>
    public string Field(IRField field)
    {
        if (_fields.TryGetValue(field, out string? name)) return name;

        // Name the fields of the base classes first, so that the names taken are known.
        IRType type = field.DeclaringType;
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
            string candidate = Sanitize(member.Name);
            if (Reserved.Contains(candidate) || ReservedAttributes.Contains(candidate) || IsRuntimeName(candidate) || candidate.StartsWith("__", StringComparison.Ordinal) || _attributes.Contains(candidate))
            {
                candidate = "f_" + candidate.TrimStart('_');
            }
            string unique = candidate;
            int counter = 0;
            while (!taken.Add(unique) || _attributes.Contains(unique))
            {
                unique = candidate + "_" + (counter++ == 0 ? depth.ToString(CultureInfo.InvariantCulture) : depth.ToString(CultureInfo.InvariantCulture) + "_" + counter.ToString(CultureInfo.InvariantCulture));
            }
            _fields.Add(member, unique);
        }

        if (!_fields.TryGetValue(field, out name))
        {
            name = Sanitize(field.Name);
            _fields.Add(field, name);
        }
        return name;
    }
}
