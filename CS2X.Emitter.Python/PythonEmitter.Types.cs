using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// The classes of the program, the functions that belong to a type, its statics, and the
// attributes that make a virtual call work.
public sealed partial class PythonEmitter
{
    /// <summary>Classes that are made without a constructor somewhere: each gets a function that makes an object with every field at its default.</summary>
    private readonly List<IRType> _newClasses = new();

    /// <summary>Functions that carry out a virtual call on something that may be no object of a class of the program, by the attribute of the slot.</summary>
    private readonly Dictionary<string, (string Name, IRMethod Method)> _virtualHelpers = new(StringComparer.Ordinal);

    /// <summary>Methods a delegate is made from with an object: each is also an attribute of its class, so that "object.attribute" is the delegate.</summary>
    private readonly Dictionary<IRMethod, string> _boundMethods = new();

    private static string TupleText(IEnumerable<string> names)
    {
        var list = names.Select(name => "\"" + name + "\"").ToList();
        return list.Count switch
        {
            0 => "()",
            1 => "(" + list[0] + ",)",
            _ => "(" + string.Join(", ", list) + ")"
        };
    }

    /// <summary>The class a class of the program derives from in Python.</summary>
    private string BaseClass(IRType type)
    {
        return type.BaseType != null && IsEmittedClass(type.BaseType) ? _names.Type(type.BaseType) : "object";
    }

    private void WriteClass(PythonWriter w, IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Class:
                {
                    if (!IsEmittedClass(type) || type.IsStatic) return;

                    // System.Exception is a Python exception, so that "throw" and "catch" are "raise" and "except".
                    string bases = BaseClass(type) + (ReferenceEquals(type, _program.ExceptionType) ? ", Exception" : "");
                    w.Open($"class {_names.Type(type)}({bases})");
                    w.Line("__slots__ = " + TupleText(type.Fields.Select(_names.Field)));
                    w.Line("cs2x_name = " + StringLiteral(type.FullName));
                    if (ReferenceEquals(type, _program.ValueTypeType)) w.Line("cs2x_enum = False");
                    w.Close();
                    break;
                }

            case IRTypeKind.Struct:
                w.Open($"class {_names.Type(type)}({BaseClass(type)})");
                w.Line("__slots__ = " + TupleText(type.Fields.Select(_names.Field)));
                w.Line("cs2x_name = " + StringLiteral(type.FullName));
                w.Line("cs2x_fields = " + TupleText(type.Fields.Select(_names.Field)));
                w.Close();
                break;

            case IRTypeKind.Primitive:
            case IRTypeKind.Enum:
                // The class of a boxed value. The methods of the type are functions that take the value itself.
                w.Open($"class {_names.Type(type)}({BaseClass(type)})");
                w.Line("__slots__ = (\"v\",)");
                w.Line("cs2x_name = " + StringLiteral(type.FullName));
                w.Line("cs2x_fields = (\"v\",)");
                if (type.Kind == IRTypeKind.Enum) w.Line("cs2x_enum = True");
                w.Open("def __init__(self, v)");
                w.Line("self.v = v");
                w.Close();
                w.Close();
                break;

            case IRTypeKind.Array:
                WriteArrayClass(w, type);
                break;
        }
    }

    private void WriteFunctions(PythonWriter w, IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) WriteStructFunctions(w, type);
        foreach (IRMethod method in type.Methods)
        {
            if (method.Kind == IRMethodKind.DelegateInvoke || method.IsExtern || !HasBody(method)) continue;
            WriteMethod(w, method);
        }
    }

    /// <summary>The value a field or a variable of a type has before anything is stored: zero, null, or a new object of a struct.</summary>
    private string ZeroText(IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) return _names.OfType(type, "new") + "()";
        return Kind(type) switch
        {
            Number.None => "None",
            Number.Bool => "False",
            Number.F32 or Number.F64 => "0.0",
            _ => "0"
        };
    }

    // ---------------------------------------------------------------------------------------------
    // Structs
    // ---------------------------------------------------------------------------------------------

    private void WriteStructFunctions(PythonWriter w, IRType type)
    {
        string name = _names.Type(type);

        w.Comment($"{type.FullName}: a new value with every field at its default.");
        w.Open($"def {_names.OfType(type, "new")}()");
        w.Line($"o = {name}()");
        foreach (IRField field in type.Fields) w.Line($"o.{_names.Field(field)} = {ZeroText(field.Type)}");
        w.Line("return o");
        w.Close();

        w.Comment($"{type.FullName}: makes the object d the value of s, and returns d.");
        w.Open($"def {_names.OfType(type, "copy")}(d, s)");
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            w.Line(field.Type.Kind == IRTypeKind.Struct ? $"{_names.OfType(field.Type, "copy")}(d.{member}, s.{member})" : $"d.{member} = s.{member}");
        }
        w.Line("return d");
        w.Close();

        w.Comment($"{type.FullName}: a new object with the value of s.");
        w.Open($"def {_names.OfType(type, "clone")}(s)");
        w.Line($"o = {name}()");
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            w.Line(field.Type.Kind == IRTypeKind.Struct ? $"o.{member} = {_names.OfType(field.Type, "clone")}(s.{member})" : $"o.{member} = s.{member}");
        }
        w.Line("return o");
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Statics
    // ---------------------------------------------------------------------------------------------

    private void WriteStatics(PythonWriter w, IRType type)
    {
        foreach (IRField field in type.StaticFields)
        {
            if (IsPerThread(field)) continue;
            string value = field.ConstantInitializer != null ? Literal(field.Type, field.ConstantInitializer.Value).Text : ZeroText(field.Type);
            w.Line($"{_names.StaticField(field)} = {value}");
        }
        WritePerThread(w, type);

        // The flag is set first, as in .NET, so a cycle sees partly initialized statics instead of recursing forever.
        if (HasStaticConstructor(type))
        {
            w.Line($"{_names.OfType(type, "cctor_done")} = False");
            WriteStaticConstructorOnce(w, type);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Virtual methods
    //
    // A class has an attribute for every virtual method it implements itself, named after the
    // method that introduced the slot and the number of the slot ("ToString_v0"). What a base
    // class implements, Python finds there.
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A call of a method with operands that are already Python text. Null when the method has
    /// no code.
    /// </summary>
    private string? StaticCall(IRMethod method, params string[] operands)
    {
        if (method.IsExtern)
        {
            if (string.IsNullOrEmpty(method.NativeName)) return null;
            string native = NativeText(method);
            if (IsIdentifier(native)) return $"{RuntimeFunction(method.DisplayName, native)}({string.Join(", ", operands)})";
            NativeUses(method.DisplayName, native, operands.Length);
            return ExpandNative(native, (index, asString) => asString ? new Py($"({operands[index]} or u\"\")", PrecAtom) : new Py(operands[index], PrecAtom));
        }
        if (!HasBody(method)) return null;
        return $"{_names.Method(method)}({string.Join(", ", operands)})";
    }

    private static List<string> ArgumentNames(IRMethod method)
    {
        var names = new List<string>();
        for (int i = 0; i < method.Parameters.Count; i++) names.Add("a" + i.ToString(CultureInfo.InvariantCulture));
        return names;
    }

    private void WriteSlots(PythonWriter w, IRType type)
    {
        bool box = type.Kind is IRTypeKind.Primitive or IRTypeKind.Enum;
        bool instance = IsInstanceForm(type) && !type.IsStatic;
        if (!box && !instance) return;
        string name = _names.Type(type);

        if (type.Kind == IRTypeKind.Struct) w.Line($"{name}.cs2x_copy = {_names.OfType(type, "copy")}");

        foreach (IRMethod method in type.VirtualTable)
        {
            if (method.VirtualSlot < 0 || !ReferenceEquals(method.DeclaringType, type) || method.IsAbstract) continue;
            if (!method.IsExtern && !HasBody(method)) continue;
            string slot = _names.Slot(method);

            if (!box && !method.IsExtern)
            {
                w.Line($"{name}.{slot} = {_names.Method(method)}");
                continue;
            }
            if (!box && IsIdentifier(NativeText(method)))
            {
                w.Line($"{name}.{slot} = {RuntimeFunction(method.DisplayName, NativeText(method))}");
                continue;
            }

            // A method of a primitive or an enum takes the value, which the boxed object has as "v"; text of the core library takes its operands.
            List<string> arguments = ArgumentNames(method);
            var operands = new List<string> { box ? "self.v" : "self" };
            operands.AddRange(arguments);
            string? call = StaticCall(method, operands.ToArray());
            if (call == null) continue;
            w.Line($"{name}.{slot} = lambda {string.Join(", ", new[] { "self" }.Concat(arguments))}: {call}");
        }
    }

    /// <summary>The function that makes an object of a class with every field at its default, for "new" without a constructor.</summary>
    private string NewFunction(IRType type)
    {
        if (!_newClasses.Contains(type)) _newClasses.Add(type);
        return _names.OfType(type, "new");
    }

    /// <summary>
    /// The function that carries out a virtual call on a receiver of type object, which can be
    /// a string, an array or a delegate: those have no attribute for the slot.
    /// </summary>
    private string VirtualHelper(IRMethod method)
    {
        string slot = _names.Slot(method);
        if (!_virtualHelpers.TryGetValue(slot, out (string Name, IRMethod Method) helper))
        {
            helper = (_names.Global("cs2x_call_" + slot), method);
            _virtualHelpers.Add(slot, helper);
        }
        return helper.Name;
    }

    /// <summary>The attribute of a class that is a method a delegate is made from.</summary>
    private string BoundMethod(IRMethod method)
    {
        if (!_boundMethods.TryGetValue(method, out string? attribute))
        {
            attribute = "cs2x_d_" + _names.Method(method);
            _boundMethods.Add(method, attribute);
        }
        return attribute;
    }

    private void WriteLateFunctions(PythonWriter w)
    {
        foreach (IRType type in _newClasses)
        {
            w.Open($"def {_names.OfType(type, "new")}()");
            w.Line($"o = {_names.Type(type)}()");
            for (IRType? owner = type; owner != null && IsEmittedClass(owner); owner = owner.BaseType)
            {
                foreach (IRField field in owner.Fields) w.Line($"o.{_names.Field(field)} = {ZeroText(field.Type)}");
            }
            w.Line("return o");
            w.Close();
        }

        foreach ((string slot, (string name, IRMethod method)) in _virtualHelpers.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            List<string> arguments = ArgumentNames(method);
            string list = string.Join(", ", arguments);
            var operands = new List<string> { "o" };
            operands.AddRange(arguments);

            w.Open($"def {name}({string.Join(", ", operands)})");
            w.Open($"if isinstance(o, {_names.Type(_program.ObjectType!)})");
            w.Line($"return o.{slot}({list})");
            w.Close();

            void Case(IRType? type, string test)
            {
                if (type == null || method.VirtualSlot >= type.VirtualTable.Count) return;
                string? call = StaticCall(type.VirtualTable[method.VirtualSlot], operands.ToArray());
                if (call == null) return;
                w.Open($"if {test}");
                w.Line($"return {call}");
                w.Close();
            }

            Case(_program.StringType, "isinstance(o, cs2x_text)");
            Case(_program.ArrayType, "isinstance(o, list)");
            if (_options.NullChecks) w.Line("if o is None: cs2x_throw_null_reference()");
            Case(_delegateBases.OrderBy(type => type.FullName, StringComparer.Ordinal).FirstOrDefault(), "o is not None");

            // Null: the error of Python for the use of a null reference.
            w.Line($"return o.{slot}({list})");
            w.Close();
        }

        foreach ((IRMethod method, string attribute) in _boundMethods.OrderBy(entry => entry.Value, StringComparer.Ordinal))
        {
            w.Line($"{_names.Type(method.DeclaringType)}.{attribute} = {_names.Method(method)}");
        }
    }
}
