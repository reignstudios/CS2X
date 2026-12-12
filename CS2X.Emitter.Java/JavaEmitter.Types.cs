using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// The file of a type.
public sealed partial class JavaEmitter
{
    /// <summary>Methods that call "super" for code that is not in an instance method (a constructor), by the method of the base class.</summary>
    private readonly Dictionary<IRMethod, string> _bridges = new();

    private string GenerateType(IRType type)
    {
        var w = new JavaWriter();
        _bridges.Clear();
        switch (type.Kind)
        {
            case IRTypeKind.Delegate:
                WriteDelegate(w, type);
                break;
            case IRTypeKind.Struct:
                WriteStruct(w, type);
                break;
            case IRTypeKind.Primitive:
            case IRTypeKind.Enum:
                WriteBox(w, type);
                break;
            default:
                if (IsEmittedClass(type) && !type.IsStatic) WriteClass(w, type);
                else WriteHolder(w, type);
                break;
        }
        return FileHeader(_names.Package(type), type.FullName) + w;
    }

    private void WriteName(JavaWriter w, IRType type)
    {
        w.Comment("The name of the C# type, as Object.ToString gives it.");
        w.Line($"public static final java.lang.String $NAME = {StringLiteral(type.FullName)};");
        w.Line();
        w.Open("public java.lang.String $name()");
        w.Line("return $NAME;");
        w.Close();
    }

    /// <summary>The method that implements one of the three virtual methods of System.Object for a type, or null when the program never calls it.</summary>
    private IRMethod? ObjectSlot(IRType type, string name)
    {
        foreach (IRMethod method in type.VirtualTable)
        {
            if (_names.ObjectSlotName(method) == name) return method;
        }
        return null;
    }

    /// <summary>
    /// A call of a method that is not a Java instance method (one of object, ValueType or a
    /// primitive), with operands that are already Java text: what toString, equals and
    /// hashCode of a class forward to. Null when the method has no code.
    /// </summary>
    private string? StaticCall(IRMethod method, params string[] operands)
    {
        if (method.IsExtern)
        {
            if (string.IsNullOrEmpty(method.NativeName)) return null;
            string native = NativeText(method);
            if (IsQualifiedName(native)) return $"{native}({string.Join(", ", operands)})";
            return ExpandNative(method.DisplayName, native, operands.Length, (index, asString) => asString ? $"{Runtime}.Strings.text({operands[index]})" : operands[index]);
        }
        if (!HasBody(method)) return null;
        return $"{_names.Type(method.DeclaringType)}.{_names.Method(method)}({string.Join(", ", operands)})";
    }

    /// <summary>
    /// toString, equals and hashCode of Java for a class whose C# methods of those names are
    /// not Java instance methods: Java code (the runtime, a string concatenation, a virtual
    /// call on an object) reaches the C# method through them.
    /// </summary>
    private void WriteObjectMethods(JavaWriter w, IRType type, string self, bool all)
    {
        IRMethod? text = ObjectSlot(type, "toString");
        if (text != null && !IsInstanceMethod(text))
        {
            w.Line();
            w.Open("public java.lang.String toString()");
            w.Line($"return {StaticCall(text, ReceiverOf(text, type, self)) ?? $"{Runtime}.Types.name(this)"};");
            w.Close();
        }
        if (!all) return;

        IRMethod? equals = ObjectSlot(type, "equals");
        if (equals != null && !IsInstanceMethod(equals))
        {
            w.Line();
            w.Open("public boolean equals(java.lang.Object other)");
            w.Line($"return {StaticCall(equals, ReceiverOf(equals, type, self), "other") ?? "$valueEquals(other)"};");
            w.Close();
        }

        IRMethod? hash = ObjectSlot(type, "hashCode");
        if (hash != null && !IsInstanceMethod(hash))
        {
            w.Line();
            w.Open("public int hashCode()");
            w.Line($"return {StaticCall(hash, ReceiverOf(hash, type, self)) ?? "$valueHash()"};");
            w.Close();
        }
    }

    /// <summary>The receiver a method takes when it runs for an object of <paramref name="type"/>: the value for a method of the type itself, the object for one of a base.</summary>
    private static string ReceiverOf(IRMethod method, IRType type, string self)
    {
        return ReferenceEquals(method.DeclaringType, type) ? self : "this";
    }

    // ---------------------------------------------------------------------------------------------
    // Members
    // ---------------------------------------------------------------------------------------------

    private void WriteFields(JavaWriter w, IRType type)
    {
        foreach (IRField field in type.Fields)
        {
            // A field of a struct type owns its object from the start.
            string value = field.Type.Kind == IRTypeKind.Struct ? $" = new {_names.Type(field.Type)}()" : "";
            w.Line($"public {(field.IsVolatile ? "volatile " : "")}{JType(field.Type)} {_names.Field(field)}{value};");
        }
    }

    private void WriteStatics(JavaWriter w, IRType type)
    {
        var perThread = new List<IRField>();
        foreach (IRField field in type.StaticFields)
        {
            if (IsPerThread(field))
            {
                perThread.Add(field);
                continue;
            }
            string value = field.ConstantInitializer != null ? " = " + Unwrap(Literal(field.Type, field.ConstantInitializer.Value))
                : field.Type.Kind == IRTypeKind.Struct ? $" = new {_names.Type(field.Type)}()"
                : "";

            // Never final: a final field with a constant is a constant of Java, which changes what Java says can be reached.
            w.Line($"public static {(field.IsVolatile ? "volatile " : "")}{JType(field.Type)} {_names.Field(field)}{value};");
        }
        if (perThread.Count > 0) WritePerThread(w, type, perThread);
        if (!HasStaticConstructor(type)) return;
        if (Threaded)
        {
            WriteThreadedInit(w, type);
            return;
        }

        // The flag is set first, as in .NET, so a cycle sees partly initialized statics instead of recursing forever.
        w.Line();
        w.Line("public static boolean $ready;");
        w.Line();
        w.Comment("Runs the static constructor once. The result is null: a use of a static member is written through it.");
        w.Open($"public static {_names.Type(type)} $init()");
        w.Open("if (!$ready)");
        w.Line("$ready = true;");
        w.Line($"{_names.Method(type.StaticConstructor!)}();");
        w.Close();
        w.Line("return null;");
        w.Close();
    }

    private void WriteMethods(JavaWriter w, IRType type)
    {
        foreach (IRMethod method in type.Methods)
        {
            if (method.Kind == IRMethodKind.DelegateInvoke || method.IsExtern) continue;
            w.Line();
            if (HasBody(method)) WriteMethod(w, method);
            else WriteMissingMethod(w, method);
        }

        foreach (KeyValuePair<IRMethod, string> bridge in _bridges)
        {
            IRMethod method = bridge.Key;
            var parameters = new List<string>();
            var arguments = new List<string>();
            for (int i = 0; i < method.Parameters.Count; i++)
            {
                string name = "p" + i.ToString(CultureInfo.InvariantCulture);
                parameters.Add($"{ParameterType(method.Parameters[i])} {name}");
                arguments.Add(name);
            }
            w.Line();
            w.Comment($"base.{method.Name}, for code that is not in an instance method.");
            w.Open($"public {JType(method.ReturnType)} {bridge.Value}({string.Join(", ", parameters)})");
            w.Line($"{(method.ReturnType.IsVoid ? "" : "return ")}super.{_names.Method(method)}({string.Join(", ", arguments)});");
            w.Close();
        }
    }

    /// <summary>An abstract method, or one whose body the program does not have. A class that derives overrides it; Java needs it to be there.</summary>
    private void WriteMissingMethod(JavaWriter w, IRMethod method)
    {
        if (!IsInstanceMethod(method)) return;
        var parameters = new List<string>();
        for (int i = 0; i < method.Parameters.Count; i++)
        {
            parameters.Add($"{ParameterType(method.Parameters[i])} p{i.ToString(CultureInfo.InvariantCulture)}");
        }
        w.Comment(method.DisplayName);
        w.Open($"public {JType(method.ReturnType)} {_names.Method(method)}({string.Join(", ", parameters)})");
        w.Line("throw new java.lang.AbstractMethodError();");
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Classes
    // ---------------------------------------------------------------------------------------------

    private void WriteClass(JavaWriter w, IRType type)
    {
        IRType? parent = type.BaseType;
        bool derived = parent != null && IsEmittedClass(parent);
        bool exception = !derived && ReferenceEquals(type, _program.ExceptionType);

        // System.Exception is a Java exception, so that "throw" and "catch" are those of Java.
        string extends = derived ? $" extends {_names.Type(parent!)}" : exception ? $" extends {Runtime}.Thrown" : $" implements {Runtime}.Typed";
        w.Open($"public {(type.IsAbstract ? "abstract " : "")}class {_names.Class(type)}{extends}");
        WriteName(w, type);
        if (type.Fields.Count > 0) w.Line();
        WriteFields(w, type);
        if (type.StaticFields.Count > 0) w.Line();
        WriteStatics(w, type);
        if (!derived) WriteObjectMethods(w, type, "this", all: false);
        WriteMethods(w, type);
        w.Close();
    }

    /// <summary>
    /// The class of a type that has no objects of its own: a static class, and a type whose
    /// values are objects of a class of Java (object, string, the bases of arrays, delegates
    /// and value types). It only holds the methods and the static fields.
    /// </summary>
    private void WriteHolder(JavaWriter w, IRType type)
    {
        if (type.NativeName != null) w.Comment($"The methods of {type.FullName}, whose values are {type.NativeName} in Java: each takes the receiver first.");
        w.Open($"public final class {_names.Class(type)}");
        w.Open($"private {_names.Class(type)}()");
        w.Close();
        if (type.StaticFields.Count > 0) w.Line();
        WriteStatics(w, type);
        WriteMethods(w, type);
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Structs
    // ---------------------------------------------------------------------------------------------

    private void WriteStruct(JavaWriter w, IRType type)
    {
        string name = _names.Type(type);
        w.Open($"public final class {_names.Class(type)} implements {Runtime}.Value");
        WriteName(w, type);
        if (type.Fields.Count > 0) w.Line();
        WriteFields(w, type);
        if (type.StaticFields.Count > 0) w.Line();
        WriteStatics(w, type);

        w.Line();
        w.Comment("Makes this object the value of another, and returns this object.");
        w.Open($"public {name} $set({name} other)");
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            w.Line(field.Type.Kind == IRTypeKind.Struct ? $"this.{member}.$set(other.{member});" : $"this.{member} = other.{member};");
        }
        w.Line("return this;");
        w.Close();

        w.Line();
        w.Comment("A new object with the same value.");
        w.Open($"public {name} $clone()");
        if (type.Fields.Count == 0)
        {
            w.Line($"return new {name}();");
        }
        else
        {
            w.Line($"{name} copy = new {name}();");
            foreach (IRField field in type.Fields)
            {
                string member = _names.Field(field);
                w.Line(field.Type.Kind == IRTypeKind.Struct ? $"copy.{member}.$set(this.{member});" : $"copy.{member} = this.{member};");
            }
            w.Line("return copy;");
        }
        w.Close();

        w.Line();
        w.Comment("A new array whose elements each have an object.");
        w.Open($"public static {name}[] $array(int length)");
        w.Line($"{name}[] array = new {name}[length];");
        w.Line($"for (int i = 0; i < length; i++) array[i] = new {name}();");
        w.Line("return array;");
        w.Close();

        if (_options.NullChecks)
        {
            w.Line();
            w.Comment("A store into a field of an object, in the order of C#: the object, the value, and only then the field of the object.");
            w.Open($"public static {name} $store(java.lang.Object owner, {name} value, {name} target)");
            w.Line("return target.$set(value);");
            w.Close();
        }
        if (_options.NullChecks || _options.BoundsChecks)
        {
            w.Line();
            w.Comment("A store into an array element, in the order of C#: the array, the index, the value, and only then the element.");
            w.Open($"public static {name} $put({name}[] array, int index, {name} value)");
            w.Line("return array[index].$set(value);");
            w.Close();
        }

        w.Line();
        w.Open("public java.lang.Object $copy()");
        w.Line("return $clone();");
        w.Close();

        w.Line();
        w.Open("public void $assign(java.lang.Object other)");
        w.Line($"$set(({name}) other);");
        w.Close();

        w.Line();
        w.Comment("ValueType.Equals of a struct that does not override it: the same type, and every field the same.");
        w.Open("public boolean $valueEquals(java.lang.Object other)");
        if (type.Fields.Count == 0)
        {
            w.Line($"return other instanceof {name};");
        }
        else
        {
            w.Line($"if (!(other instanceof {name} value)) return false;");
            var tests = new List<string>();
            foreach (IRField field in type.Fields)
            {
                string member = _names.Field(field);
                tests.Add(field.Type.Kind == IRTypeKind.Struct ? $"this.{member}.$valueEquals(value.{member})"
                    : Kind(field.Type) == Number.F32 ? $"java.lang.Float.floatToRawIntBits(this.{member}) == java.lang.Float.floatToRawIntBits(value.{member})"
                    : Kind(field.Type) == Number.F64 ? $"java.lang.Double.doubleToRawLongBits(this.{member}) == java.lang.Double.doubleToRawLongBits(value.{member})"
                    : $"this.{member} == value.{member}");
            }
            w.Line($"return {string.Join(" && ", tests)};");
        }
        w.Close();

        w.Line();
        w.Comment("ValueType.GetHashCode of a struct that does not override it: a hash of the fields.");
        w.Open("public int $valueHash()");
        w.Line("int hash = (int) 2166136261L;");
        foreach (IRField field in type.Fields)
        {
            string member = "this." + _names.Field(field);
            Number kind = Kind(field.Type);
            if (field.Type.Kind == IRTypeKind.Struct)
            {
                w.Line($"hash = (hash ^ {member}.$valueHash()) * 16777619;");
            }
            else if (kind is Number.I64 or Number.U64 or Number.F64)
            {
                string bits = kind == Number.F64 ? $"java.lang.Double.doubleToRawLongBits({member})" : member;
                w.Line($"hash = (hash ^ (int) {bits}) * 16777619;");
                w.Line($"hash = (hash ^ (int) ({bits} >>> 32)) * 16777619;");
            }
            else
            {
                string part = kind switch
                {
                    Number.None => $"java.lang.System.identityHashCode({member})",
                    Number.Bool => $"({member} ? 1 : 0)",
                    Number.F32 => $"java.lang.Float.floatToRawIntBits({member})",
                    _ => Convert(kind, Number.I32, member)
                };
                w.Line($"hash = (hash ^ {part}) * 16777619;");
            }
        }
        w.Line("return hash;");
        w.Close();

        WriteObjectMethods(w, type, "this", all: true);
        WriteMethods(w, type);
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Primitives and enums
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The class of a primitive or an enum. A boxed value is an object of it, and it holds the
    /// methods of the type as static methods that take the value first.
    /// </summary>
    private void WriteBox(JavaWriter w, IRType type)
    {
        string name = _names.Type(type);
        Number kind = Kind(type);
        string primitive = JavaName(kind);
        string marker = type.Kind == IRTypeKind.Enum ? "EnumValue" : "Value";
        w.Open($"public final class {_names.Class(type)} implements {Runtime}.{marker}");
        WriteName(w, type);

        w.Line();
        w.Comment("The value of a boxed object.");
        w.Line($"public {primitive} v;");
        w.Line();
        w.Open($"public {_names.Class(type)}({primitive} v)");
        w.Line("this.v = v;");
        w.Close();
        if (type.StaticFields.Count > 0) w.Line();
        WriteStatics(w, type);

        w.Line();
        w.Open("public java.lang.Object $copy()");
        w.Line($"return new {name}(this.v);");
        w.Close();

        w.Line();
        w.Open("public void $assign(java.lang.Object other)");
        w.Line($"this.v = (({name}) other).v;");
        w.Close();

        w.Line();
        w.Open("public boolean $valueEquals(java.lang.Object other)");
        string same = kind == Number.F32 ? "java.lang.Float.floatToRawIntBits(value.v) == java.lang.Float.floatToRawIntBits(this.v)"
            : kind == Number.F64 ? "java.lang.Double.doubleToRawLongBits(value.v) == java.lang.Double.doubleToRawLongBits(this.v)"
            : "value.v == this.v";
        w.Line($"return other instanceof {name} value && {same};");
        w.Close();

        w.Line();
        w.Open("public int $valueHash()");
        w.Line("return " + kind switch
        {
            Number.Bool => "this.v ? 1 : 0",
            Number.I64 or Number.U64 => "(int) this.v ^ (int) (this.v >>> 32)",
            Number.F32 => "java.lang.Float.floatToRawIntBits(this.v)",
            Number.F64 => "java.lang.Long.hashCode(java.lang.Double.doubleToRawLongBits(this.v))",
            _ => Unwrap(Convert(kind, Number.I32, "this.v"))
        } + ";");
        w.Close();

        WriteObjectMethods(w, type, "this.v", all: true);
        WriteMethods(w, type);
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Delegates
    // ---------------------------------------------------------------------------------------------

    /// <summary>A delegate type is an interface with one method, so a method reference or a lambda is a delegate.</summary>
    private void WriteDelegate(JavaWriter w, IRType type)
    {
        IRMethod? invoke = type.DelegateInvoke;
        w.Open($"public interface {_names.Class(type)} extends {Runtime}.Delegate");
        if (invoke != null)
        {
            var parameters = new List<string>();
            for (int i = 0; i < invoke.Parameters.Count; i++)
            {
                parameters.Add($"{ParameterType(invoke.Parameters[i])} p{i.ToString(CultureInfo.InvariantCulture)}");
            }
            w.Line($"{JType(invoke.ReturnType)} Invoke({string.Join(", ", parameters)});");
            w.Line();
        }
        w.Comment("The name of the C# type, as Object.ToString gives it.");
        w.Open("default java.lang.String $name()");
        w.Line($"return {StringLiteral(type.FullName)};");
        w.Close();
        w.Close();
    }
}
