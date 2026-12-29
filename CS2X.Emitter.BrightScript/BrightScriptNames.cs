using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

/// <summary>
/// BrightScript identifiers for IR entities.
///
/// The scheme is the one of the C and JavaScript emitters, so the outputs read alike:
///   type            Namespace_Type            (generic arguments are appended)
///   method          Type_Method               (+ type arguments, + "__" parameter types when overloaded)
///   static field    Type_Field                (a key of the global associative array)
/// Every name of the file goes through one table, so two C# names that become the same
/// identifier get a numeric suffix. All of them are given out before any code is written:
/// a local of a function that had the name of a function would hide it.
///
/// BrightScript does not tell upper case from lower case, in a name of a function, of a
/// variable or of a key of an associative array: "Count" and "count" are one name. So every
/// table here compares names without case, and two C# names that differ in case only are two
/// names in the output ("count" and "Count_2").
///
/// Only ASCII is allowed in a name, so every other character becomes "_". The runtime file
/// owns the prefix cs2x_, and so do the names the emitter invents; no name made from C# begins
/// with it.
/// </summary>
internal sealed class BrightScriptNames
{
    /// <summary>
    /// Words a name of the program must not be: the reserved words of BrightScript, the global
    /// functions (a local with the name of one would hide it from the code the emitter writes
    /// in that function), and the names a channel starts with.
    /// </summary>
    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "and", "as", "boolean", "box", "catch", "continue", "createobject", "dim", "double", "dynamic", "each", "else", "elseif", "end", "endfor", "endfunction",
        "endif", "endsub", "endtry", "endwhile", "eval", "exit", "exitfor", "exitwhile", "false", "float", "for", "function", "getglobalaa",
        "getlastruncompileerror", "getlastrunruntimeerror", "goto", "if", "in", "integer", "invalid", "let", "library", "line_num", "longinteger", "m", "mod", "next", "not",
        "object", "objfun", "or", "pos", "print", "rem", "return", "run", "step", "stop", "string", "sub", "tab", "then", "throw", "to", "true", "try", "type", "void", "while",
        "abs", "asc", "atn", "cdbl", "chr", "cint", "cos", "csng", "exp", "fix", "instr", "int", "lcase", "left", "len", "log", "mid", "right", "rnd", "sgn", "sin",
        "sqr", "str", "stri", "stringi", "strtoi", "substitute", "tan", "trim", "ucase", "val", "copyfile", "createdirectory", "deletedirectory", "deletefile",
        "findmemberfunction", "formatdrive", "formatjson", "getinterface", "listdir", "matchfiles", "movefile", "parsejson", "readasciifile", "rebootsystem",
        "rungarbagecollector", "sleep", "uptime", "wait", "writeasciifile",
        "main", "runuserinterface", "runscreensaver", "runscreensaversettings", "self"
    };

    /// <summary>
    /// The functions of an associative array. A key with the name of one hides it ("o.Count()"
    /// would call the value of the key), and the runtime calls some of them on an object of the
    /// program (to tell whether two references are one object), so no field has such a name.
    /// Nor is a field a reserved word of BrightScript: not every one of them may follow a dot.
    /// </summary>
    private static readonly HashSet<string> ReservedFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "addreplace", "append", "clear", "count", "delete", "doesexist", "isempty", "isnext", "items", "keys", "lookup", "lookupci", "next", "reset",
        "setmodecasesensitive", "tostr", "vt",
        "and", "as", "catch", "continue", "createobject", "dim", "each", "else", "elseif", "end", "endfor", "endfunction", "endif", "endsub", "endtry", "endwhile",
        "eval", "exit", "exitfor", "exitwhile", "false", "for", "function", "goto", "if", "in", "invalid", "let", "line_num", "m", "mod", "not", "objfun", "or",
        "pos", "print", "rem", "return", "run", "step", "stop", "sub", "tab", "then", "throw", "to", "true", "try", "type", "while"
    };

    private readonly HashSet<string> _globals = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<IRType, string> _types = new();
    private readonly Dictionary<IRMethod, string> _methods = new();
    private readonly Dictionary<IRField, string> _staticFields = new();
    private readonly Dictionary<IRField, string> _fields = new();
    private readonly Dictionary<(IRType, string), string> _typeNames = new();
    private readonly Dictionary<IRType, string> _typeKeys = new();

    public BrightScriptNames()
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
        if (result.Length == 0) result = "v";
        if (result[0] >= '0' && result[0] <= '9') result = "v" + result;
        return result;
    }

    private static bool IsRuntimeName(string name)
    {
        return name.StartsWith("cs2x_", StringComparison.OrdinalIgnoreCase);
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

    /// <summary>
    /// Takes a name as it is, for something a host calls by exactly that name. False when the
    /// file has the name already, in any case, or when it is a word of BrightScript.
    /// </summary>
    public bool Reserve(string name) => _globals.Add(name);

    /// <summary>True for a name of the file, and for a word of BrightScript: a local must not have it.</summary>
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

    /// <summary>The key of a static field in the global associative array.</summary>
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

    /// <summary>
    /// The key a class has in its table for a virtual method: the name of the method that
    /// introduced the slot and the number of the slot ("ToString_v0"). No function of an
    /// associative array ends like that, so a key never hides one.
    /// </summary>
    public string Slot(IRMethod method)
    {
        IRMethod slot = method.SlotMethod ?? method;
        return Sanitize(slot.Name) + "_v" + method.VirtualSlot.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>The key the table of a class has for each class its objects are instances of: "t" and a number.</summary>
    public string TypeKey(IRType type)
    {
        if (!_typeKeys.TryGetValue(type, out string? key))
        {
            key = "t" + (_typeKeys.Count + 1).ToString(CultureInfo.InvariantCulture);
            _typeKeys.Add(type, key);
        }
        return key;
    }

    /// <summary>
    /// The key of an instance field: its C# name. An object has the fields of all its base
    /// classes as keys of its own, so a field that a base class also has under that name
    /// (without case) gets the depth of its class appended.
    /// </summary>
    public string Field(IRField field)
    {
        if (_fields.TryGetValue(field, out string? name)) return name;

        // Name the fields of the base classes first, so that the names taken are known.
        IRType type = field.DeclaringType;
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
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
            if (ReservedFields.Contains(candidate) || IsRuntimeName(candidate))
            {
                candidate = "f_" + candidate.TrimStart('_');
            }
            string unique = candidate;
            int counter = 0;
            while (!taken.Add(unique))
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
