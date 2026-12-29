using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

/// <summary>
/// Java names for IR entities.
///
///   package     the namespace in lower case ("System.Threading" is "system.threading"); a type
///               without a namespace is in "program". Java reads "System.out" as the class
///               java.lang.System, so a package cannot be called System.
///   class       the name of the type: containing types and type arguments are part of it
///               ("Outer_Inner", "List_Int32"). Two classes of a package differ in more than
///               case, because each is a file and a file system may not tell the case apart.
///   method      its C# name (+ type arguments, + "__" parameter types when overloaded). A
///               method that overrides has the name of the method it overrides, and the three
///               virtual methods of System.Object are toString, equals and hashCode.
///   field       its C# name.
///
/// Every reference to a class is written with its package, so nothing is imported and no class
/// of the program can be taken for one of java.lang. A qualified name begins with the name of
/// a package, which a variable, a field or a class of the same name would hide: such names
/// get a "_" appended. Names the emitter invents contain a "$", which no name made from C#
/// does ($this, $t1, $ctor, $set).
/// </summary>
internal sealed class JavaNames
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "abstract", "assert", "boolean", "break", "byte", "case", "catch", "char", "class", "const", "continue", "default",
        "do", "double", "else", "enum", "extends", "final", "finally", "float", "for", "goto", "if", "implements", "import",
        "instanceof", "int", "interface", "long", "native", "new", "package", "private", "protected", "public", "return",
        "short", "static", "strictfp", "super", "switch", "synchronized", "this", "throw", "throws", "transient", "try",
        "void", "volatile", "while", "true", "false", "null", "_",
        // words that are keywords in some places
        "var", "yield", "record", "sealed", "permits", "non", "exports", "module", "open", "opens", "provides", "requires",
        "to", "transitive", "uses", "with", "when"
    };

    /// <summary>Methods every Java object, and every exception, already has: a method of the program with such a name would override or clash with it.</summary>
    private static readonly string[] InheritedMethods =
    {
        "wait", "notify", "notifyAll", "getClass", "hashCode", "equals", "toString", "clone", "finalize",
        "getMessage", "getLocalizedMessage", "getCause", "initCause", "printStackTrace", "fillInStackTrace",
        "getStackTrace", "setStackTrace", "addSuppressed", "getSuppressed"
    };

    /// <summary>
    /// True for a name a static method of the class that starts a library cannot have, which is
    /// where the methods a program exports are (JavaEmitter.Library.cs): a word of Java, or a
    /// method every Java class has from java.lang.Object, which a static method cannot hide.
    /// </summary>
    public static bool IsTakenInAClass(string name)
    {
        return Keywords.Contains(name) || name is "wait" or "notify" or "notifyAll" or "getClass" or "hashCode" or "equals" or "toString" or "clone" or "finalize";
    }

    /// <summary>Names a file cannot have on Windows, whatever its extension.</summary>
    private static readonly HashSet<string> DeviceNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    /// <summary>The package of a type that has no namespace.</summary>
    public const string DefaultPackage = "program";

    /// <summary>The package of the runtime and of the class that starts the program. No namespace becomes it.</summary>
    public const string RuntimeRoot = "cs2x";

    private readonly IRProgram _program;
    private readonly Func<IRType, bool> _isStaticForm;
    private readonly Dictionary<IRType, string> _packages = new();
    private readonly Dictionary<IRType, string> _classes = new();
    private readonly Dictionary<IRType, string> _qualified = new();
    private readonly Dictionary<string, HashSet<string>> _classesOfPackage = new(StringComparer.Ordinal);
    private readonly HashSet<string> _packagePaths = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _roots = new(StringComparer.Ordinal) { "java", "javax", "jdk", "sun", RuntimeRoot };
    private readonly Dictionary<IRMethod, string> _methods = new();
    private readonly Dictionary<IRField, string> _fields = new();
    private readonly Dictionary<IRType, HashSet<string>> _methodNames = new();
    private readonly Dictionary<IRType, HashSet<string>> _fieldNames = new();

    /// <param name="isStaticForm">True for a type whose methods are all static methods in Java (see JavaEmitter).</param>
    public JavaNames(IRProgram program, Func<IRType, bool> isStaticForm)
    {
        _program = program;
        _isStaticForm = isStaticForm;
    }

    // ---------------------------------------------------------------------------------------------
    // Text
    // ---------------------------------------------------------------------------------------------

    /// <summary>Turns any text into a Java identifier of ASCII letters, digits and "_": every other run of characters becomes one "_".</summary>
    public static string Sanitize(string text)
    {
        var builder = new StringBuilder(text.Length);
        bool replaced = false;
        foreach (char c in text)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')
            {
                builder.Append(c);
                replaced = false;
            }
            else if (c > 127 && char.IsLetterOrDigit(c))
            {
                // The sources are ASCII: a letter of another alphabet is written as its number.
                builder.Append('u').Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                replaced = false;
            }
            else if (!replaced && builder.Length > 0)
            {
                builder.Append('_');
                replaced = true;
            }
        }

        // What stood for the last characters ("List<T>" ends in ">") is not part of the name.
        string result = replaced ? builder.ToString(0, builder.Length - 1) : builder.ToString();
        if (result.Length == 0 || result == "_") result = "__";
        if (result[0] >= '0' && result[0] <= '9') result = "_" + result;
        return Keywords.Contains(result) ? result + "_" : result;
    }

    /// <summary>
    /// The name of a type as part of another name: the namespaces of its type arguments are left
    /// out ("List&lt;System.Int32&gt;" is "List_Int32"), and "[]" is "_Array".
    /// </summary>
    public static string TypeText(string name)
    {
        var builder = new StringBuilder(name.Length);
        int start = 0;
        bool inArguments = false;
        void Flush(int end)
        {
            string word = name.Substring(start, end - start);
            if (inArguments)
            {
                int dot = word.LastIndexOf('.');
                if (dot >= 0) word = word.Substring(dot + 1);
            }
            builder.Append(word);
        }

        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if (char.IsLetterOrDigit(c) || c == '_' || c == '.') continue;
            Flush(i);
            start = i + 1;
            if (c == '<') inArguments = true;
            if (c == '[' && i + 1 < name.Length && name[i + 1] == ']')
            {
                builder.Append("_Array");
                i++;
                start = i + 1;
            }
            else if (builder.Length > 0 && builder[^1] != '_')
            {
                builder.Append('_');
            }
        }
        Flush(name.Length);
        return Sanitize(builder.ToString().TrimEnd('_'));
    }

    // ---------------------------------------------------------------------------------------------
    // Packages and classes
    // ---------------------------------------------------------------------------------------------

    private static string PackageOf(string @namespace)
    {
        if (string.IsNullOrEmpty(@namespace)) return DefaultPackage;
        var segments = new List<string>();
        foreach (string part in @namespace.Split('.', StringSplitOptions.RemoveEmptyEntries))
        {
            string segment = Sanitize(part).ToLowerInvariant();
            if (Keywords.Contains(segment) || DeviceNames.Contains(segment)) segment += "_";
            segments.Add(segment);
        }
        if (segments.Count == 0) return DefaultPackage;

        // A package of the program is not one of Java's or of the runtime.
        if (segments[0] is "java" or "javax" or "jdk" or "sun" or RuntimeRoot) segments[0] += "_";
        return string.Join(".", segments);
    }

    /// <summary>
    /// Names the classes of the program. The packages are known first, so that no class, field
    /// or variable gets the name a qualified name begins with.
    /// </summary>
    public void AddTypes(IReadOnlyList<IRType> types)
    {
        foreach (IRType type in types)
        {
            string package = PackageOf(type.Namespace);
            _packages[type] = package;
            string path = "";
            foreach (string segment in package.Split('.'))
            {
                path = path.Length == 0 ? segment : path + "." + segment;
                _packagePaths.Add(path);
            }
            _roots.Add(package.Split('.')[0]);
        }

        foreach (IRType type in types)
        {
            string package = _packages[type];
            if (!_classesOfPackage.TryGetValue(package, out HashSet<string>? taken))
            {
                taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                _classesOfPackage.Add(package, taken);
            }

            string candidate = TypeText(type.Name);
            if (DeviceNames.Contains(candidate) || _roots.Contains(candidate)) candidate += "_";
            string name = candidate;
            int counter = 2;

            // Not the name of another class of the package, and not the name of a package inside it.
            while (taken.Contains(name) || _packagePaths.Contains(package + "." + name)) name = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
            taken.Add(name);
            _classes[type] = name;
            _qualified[type] = package + "." + name;
        }
    }

    /// <summary>True for a name a qualified name can begin with: a variable or a field of that name would hide the package.</summary>
    public bool IsRoot(string name) => _roots.Contains(name);

    public string Package(IRType type) => _packages.TryGetValue(type, out string? name) ? name : throw Unknown(type);

    /// <summary>The name of the class without its package: the name of its file.</summary>
    public string Class(IRType type) => _classes.TryGetValue(type, out string? name) ? name : throw Unknown(type);

    /// <summary>The name of the class with its package, as every reference to it is written.</summary>
    public string Type(IRType type) => _qualified.TryGetValue(type, out string? name) ? name : throw Unknown(type);

    private static JavaEmitException Unknown(IRType type) => new($"Internal error: the type '{type.FullName}' has no Java class.");

    // ---------------------------------------------------------------------------------------------
    // Members
    // ---------------------------------------------------------------------------------------------

    /// <summary>True for a method that is an instance method of a Java class: it can override and be overridden.</summary>
    private bool IsInstance(IRMethod method)
    {
        return !method.IsStatic && method.Kind == IRMethodKind.Ordinary && !_isStaticForm(method.DeclaringType);
    }

    /// <summary>The class whose members a class inherits in Java: its base class, when that is a class of the program with instances.</summary>
    private IRType? JavaBase(IRType type)
    {
        IRType? parent = type.BaseType;
        return parent != null && !_isStaticForm(type) && !_isStaticForm(parent) ? parent : null;
    }

    private HashSet<string> Taken(Dictionary<IRType, HashSet<string>> table, IRType type, bool methods)
    {
        if (table.TryGetValue(type, out HashSet<string>? taken)) return taken;
        IRType? parent = JavaBase(type);
        taken = parent != null ? new HashSet<string>(Taken(table, parent, methods), StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal);
        if (parent == null && methods)
        {
            foreach (string inherited in InheritedMethods) taken.Add(inherited);
        }
        table.Add(type, taken);
        return taken;
    }

    private static string Unique(HashSet<string> taken, string candidate)
    {
        string name = candidate;
        int counter = 2;
        while (!taken.Add(name)) name = candidate + "$" + (counter++).ToString(CultureInfo.InvariantCulture);
        return name;
    }

    /// <summary>
    /// "toString", "equals" or "hashCode" for the three virtual methods of System.Object, which
    /// are known by what they take and return; null for every other method.
    /// </summary>
    public string? ObjectSlotName(IRMethod method)
    {
        IRMethod root = method.SlotMethod ?? method;
        if (!root.IsVirtual || !ReferenceEquals(root.DeclaringType, _program.ObjectType)) return null;
        if (root.Parameters.Count == 0) return ReferenceEquals(root.ReturnType, _program.StringType) ? "toString" : root.ReturnType.IsScalar ? "hashCode" : null;
        return root.Parameters.Count == 1 && ReferenceEquals(root.Parameters[0].Type, _program.ObjectType) ? "equals" : null;
    }

    /// <summary>The name a virtual call uses: the one of the method that introduced the slot.</summary>
    public string VirtualName(IRMethod method)
    {
        return ObjectSlotName(method) ?? Method(method.SlotMethod ?? method);
    }

    public string Method(IRMethod method)
    {
        if (_methods.TryGetValue(method, out string? name)) return name;

        if (IsInstance(method) && method.VirtualSlot >= 0 && method.SlotMethod is { } root && !ReferenceEquals(root, method))
        {
            // An override has the name of what it overrides. A struct overrides too (ToString), though no call of it is virtual.
            name = VirtualName(method);
        }
        else
        {
            var builder = new StringBuilder();
            builder.Append(method.Kind switch
            {
                IRMethodKind.Constructor => "$ctor",
                IRMethodKind.StaticConstructor => "$cctor",
                _ => Sanitize(method.Name)
            });
            foreach (IRType argument in method.TypeArguments) builder.Append('_').Append(TypeText(argument.Name));
            if (method.IsOverloaded && method.Parameters.Count > 0)
            {
                builder.Append('_');
                foreach (IRParameter parameter in method.Parameters) builder.Append('_').Append(TypeText(parameter.Type.Name));
            }
            name = Unique(Taken(_methodNames, method.DeclaringType, methods: true), builder.ToString());
        }

        _methods.Add(method, name);
        return name;
    }

    /// <summary>
    /// The name of a field, static or not. A class has the fields of its base classes too, and
    /// Java would take a field of the same name in a derived class for the one that is meant,
    /// so a name is used once in a line of classes.
    /// </summary>
    public string Field(IRField field)
    {
        if (_fields.TryGetValue(field, out string? name)) return name;
        string candidate = Sanitize(field.Name);
        if (_roots.Contains(candidate)) candidate += "_";
        name = Unique(Taken(_fieldNames, field.DeclaringType, methods: false), candidate);
        _fields.Add(field, name);
        return name;
    }

    /// <summary>A name for a local or a parameter. The caller makes it unique within its method.</summary>
    public string Local(string name)
    {
        string result = Sanitize(name);
        return _roots.Contains(result) ? result + "_" : result;
    }
}
