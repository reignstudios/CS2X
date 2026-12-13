using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// The types of the program.
//
// BrightScript has no classes. An object of a class is an associative array with a key for
// every field and one more, "vt", for the table of its class: an associative array that every
// object of the class shares, with a key for each virtual method ("ToString_v0", the function
// that implements it for the class), a key for the class and for each class it derives from
// ("t7": what "is" and a catch clause ask for), and the name of the class.
//
//       class Dog : Animal { int age; string name; }
//
//       function Zoo_Dog_new()
//           return {vt: m.Zoo_Dog_vt, legs: 0, age: 0}
//       end function
//
//       m.Zoo_Dog_vt = {
//           cs2x_name: "Zoo.Dog"
//           t1: true                         ' System.Object
//           t4: true                         ' Zoo.Animal
//           t5: true                         ' Zoo.Dog
//           ToString_v0: System_Object_ToString
//           Speak_v3: Zoo_Dog_Speak
//       }
//
// A field that is a reference has no key until something is stored: a key that is not there
// reads as invalid, which is null. A method is a function of the file that takes the object
// first ("self"). A call of a method that is not virtual, or of one whose class is known, is
// a call of that function; a virtual call is "o.vt.Speak_v3(o)".
//
// A struct is an associative array with its fields and no table: nothing asks a struct what
// it is, since no struct is ever an object (no boxing). Three functions belong to it: one makes
// a value with every field at its default, one copies a value into an object, one makes a new
// object with a value.
//
// A static field is a key of the global associative array, set before any code of the program
// runs. The tables of the classes are keys of it as well.
public sealed partial class BrightScriptEmitter
{
    /// <summary>The classes the program makes objects of: each has a function that makes one with every field at its default.</summary>
    private readonly List<IRType> _newClasses = new();

    /// <summary>Functions that carry out a virtual call on something that may be no object of a class of the program, by the key of the slot.</summary>
    private readonly Dictionary<string, (string Name, IRMethod Method)> _virtualHelpers = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Functions that call a method with the arguments a delegate or a table calls with: the
    /// object first, which a static method does not take, and for a method that is BrightScript
    /// text, a function that is the text.
    /// </summary>
    private readonly Dictionary<(IRMethod Method, bool Bound), string> _thunks = new();

    private void WriteFunctions(BrightScriptWriter w, IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) WriteStructFunctions(w, type);
        foreach (IRMethod method in type.Methods)
        {
            if (method.Kind == IRMethodKind.DelegateInvoke || method.IsExtern || !HasBody(method)) continue;
            WriteMethod(w, method);
        }
    }

    /// <summary>The value a field or a variable of a type has before anything is stored: zero, false, null, or a new object of a struct.</summary>
    private string ZeroText(IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) return _names.OfType(type, "new") + "()";
        return Zero(StoredAs(type));
    }

    /// <summary>A new object of a class or a struct, every field at its default.</summary>
    private string NewInstance(IRType type)
    {
        if (type.Kind != IRTypeKind.Struct && !_newClasses.Contains(type)) _newClasses.Add(type);
        return _names.OfType(type, "new") + "()";
    }

    /// <summary>The keys a new object has for its fields. A reference has none: a key that is not there reads as invalid.</summary>
    private void DefaultFields(IRType type, List<string> entries)
    {
        foreach (IRField field in type.Fields)
        {
            if (field.Type.Kind != IRTypeKind.Struct && StoredAs(field.Type) == Stored.None) continue;
            entries.Add($"{_names.Field(field)}: {ZeroText(field.Type)}");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Structs
    // ---------------------------------------------------------------------------------------------

    private void WriteStructFunctions(BrightScriptWriter w, IRType type)
    {
        var defaults = new List<string>();
        DefaultFields(type, defaults);
        w.Comment($"{type.FullName}: a new value with every field at its default.");
        w.Open($"function {_names.OfType(type, "new")}()");
        w.Line($"return {{{string.Join(", ", defaults)}}}");
        w.Close("end function");

        w.Comment($"{type.FullName}: makes the object d the value of s, and returns d.");
        w.Open($"function {_names.OfType(type, "copy")}(d, s)");
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            w.Line(field.Type.Kind == IRTypeKind.Struct ? $"{_names.OfType(field.Type, "copy")}(d.{member}, s.{member})" : $"d.{member} = s.{member}");
        }
        w.Line("return d");
        w.Close("end function");

        w.Comment($"{type.FullName}: a new object with the value of s.");
        w.Open($"function {_names.OfType(type, "clone")}(s)");
        var copies = new List<string>();
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            copies.Add(field.Type.Kind == IRTypeKind.Struct ? $"{member}: {_names.OfType(field.Type, "clone")}(s.{member})" : $"{member}: s.{member}");
        }
        w.Line($"return {{{string.Join(", ", copies)}}}");
        w.Close("end function");
    }

    // ---------------------------------------------------------------------------------------------
    // Tables and statics
    // ---------------------------------------------------------------------------------------------

    /// <summary>cs2x_tables: the table of every class the program can have an object of. Main calls it first.</summary>
    private void WriteTables(BrightScriptWriter w)
    {
        w.Comment("The table of each class: its name, the classes its objects are instances of, and its virtual methods.");
        w.Open("sub cs2x_tables()");
        foreach (IRType type in _types)
        {
            if (!IsEmittedClass(type) || type.IsStatic || type.IsAbstract) continue;
            w.Open($"m.{_names.OfType(type, "vt")} = {{");
            w.Line($"cs2x_name: {StringLiteral(type.FullName).Text}");

            var ancestors = new List<IRType>();
            for (IRType? ancestor = type; ancestor != null && IsEmittedClass(ancestor); ancestor = ancestor.BaseType) ancestors.Insert(0, ancestor);
            foreach (IRType ancestor in ancestors) w.Line($"{_names.TypeKey(ancestor)}: true");

            foreach (IRMethod method in type.VirtualTable)
            {
                if (method.VirtualSlot < 0 || method.IsAbstract) continue;
                string? function = SlotFunction(method);
                if (function != null) w.Line($"{_names.Slot(method)}: {function}");
            }
            w.Close("}");
        }
        w.Close("end sub");
    }

    /// <summary>The function a table has for a virtual method: one that takes the object and the arguments.</summary>
    private string? SlotFunction(IRMethod method)
    {
        if (!method.IsExtern) return HasBody(method) ? _names.Method(method) : null;
        if (string.IsNullOrEmpty(method.NativeName)) return null;
        string native = NativeText(method);
        return IsIdentifier(native) ? RuntimeFunction(method.DisplayName, native) : Thunk(method, bound: true);
    }

    /// <summary>cs2x_statics: every static field at its default, or at its constant. Main calls it before any static constructor.</summary>
    private void WriteStatics(BrightScriptWriter w)
    {
        w.Comment("The static fields: keys of the global associative array. A reference has no key until something is stored.");
        w.Open("sub cs2x_statics()");
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields)
            {
                // Every thread has its own (cs2x_thread_statics).
                if (IsPerThread(field)) continue;
                if (field.ConstantInitializer != null)
                {
                    w.Line($"m.{_names.StaticField(field)} = {Literal(field.Type, field.ConstantInitializer.Value).Text}");
                }
                else if (field.Type.Kind == IRTypeKind.Struct || StoredAs(field.Type) != Stored.None)
                {
                    w.Line($"m.{_names.StaticField(field)} = {ZeroText(field.Type)}");
                }
            }
        }
        w.Close("end sub");
    }

    // ---------------------------------------------------------------------------------------------
    // Functions the emitter makes
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A call of a method with operands that are already BrightScript text. Null when the method has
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
            return ExpandNative(native, (index, asString) => asString ? new Brs($"cs2x_str({operands[index]})", PrecAtom) : new Brs(operands[index], PrecAtom));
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

    /// <summary>
    /// The function a delegate or a table holds for a method that cannot be held itself. Both
    /// call with the object first. A static method takes none (<paramref name="bound"/> false):
    /// its function leaves the object out. A method that is BrightScript text is no function:
    /// its function is the text, with the object as the first operand.
    /// </summary>
    private string Thunk(IRMethod method, bool bound)
    {
        if (!_thunks.TryGetValue((method, bound), out string? name))
        {
            name = _names.Global(_names.Method(method) + "_d");
            _thunks.Add((method, bound), name);
        }
        return name;
    }

    /// <summary>
    /// The function that carries out a virtual call on a receiver of type object, which can be
    /// a string, an array or a delegate: those have no table.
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

    private void WriteLateFunctions(BrightScriptWriter w)
    {
        foreach (IRType type in _newClasses)
        {
            var entries = new List<string> { $"vt: m.{_names.OfType(type, "vt")}" };
            var owners = new List<IRType>();
            for (IRType? owner = type; owner != null && IsEmittedClass(owner); owner = owner.BaseType) owners.Insert(0, owner);
            foreach (IRType owner in owners) DefaultFields(owner, entries);

            w.Comment($"{type.FullName}: a new object with every field at its default.");
            w.Open($"function {_names.OfType(type, "new")}()");
            w.Line($"return {{{string.Join(", ", entries)}}}");
            w.Close("end function");
        }

        foreach ((string slot, (string name, IRMethod method)) in _virtualHelpers.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            List<string> arguments = ArgumentNames(method);
            var operands = new List<string> { "o" };
            operands.AddRange(arguments);
            bool isVoid = method.ReturnType.IsVoid;

            void Call(string call)
            {
                if (isVoid)
                {
                    w.Line(call);
                    w.Line("return");
                }
                else
                {
                    w.Line("return " + call);
                }
            }

            void Case(IRType? type, string test)
            {
                if (type == null || method.VirtualSlot >= type.VirtualTable.Count) return;
                string? call = StaticCall(type.VirtualTable[method.VirtualSlot], operands.ToArray());
                if (call == null) return;
                w.Open($"if {test} then");
                Call(call);
                w.Close("end if");
            }

            string dispatch = $"o.vt.{slot}({string.Join(", ", operands)})";
            w.Comment($"{method.DisplayName}, called on something that may be no object of a class of the program.");
            w.Open($"{(isVoid ? "sub" : "function")} {name}({string.Join(", ", operands)})");
            w.Open("if type(o) = \"roAssociativeArray\" then");
            w.Open("if o.DoesExist(\"vt\") then");
            Call(dispatch);
            w.Close("end if");
            IRType? delegates = _delegateBases.OrderBy(type => type.FullName, StringComparer.Ordinal).FirstOrDefault();
            if (delegates != null && method.VirtualSlot < delegates.VirtualTable.Count && StaticCall(delegates.VirtualTable[method.VirtualSlot], operands.ToArray()) is string held) Call(held);
            w.Close("end if");
            Case(_program.StringType, "cs2x_is_string(o)");
            Case(_program.ArrayType, "cs2x_is_array(o)");
            if (_options.NullChecks) w.Line("cs2x_throw_null_reference()");

            // Null: the error of BrightScript for the use of invalid.
            Call(dispatch);
            w.Close(isVoid ? "end sub" : "end function");
        }

        // A function can name another one that is made here: until none is left.
        var written = new HashSet<(IRMethod, bool)>();
        while (written.Count < _thunks.Count)
        {
            foreach (((IRMethod method, bool bound), string name) in _thunks.OrderBy(entry => entry.Value, StringComparer.Ordinal).ToList())
            {
                if (!written.Add((method, bound))) continue;
                List<string> arguments = ArgumentNames(method);
                var parameters = new List<string> { "t" };
                parameters.AddRange(arguments);
                string? call = StaticCall(method, (bound ? parameters : arguments).ToArray())
                    ?? throw new BrightScriptEmitException($"A delegate is made from '{method.DisplayName}', which has no code.");
                bool isVoid = method.ReturnType.IsVoid && method.Kind != IRMethodKind.Constructor;

                w.Comment($"{method.DisplayName}, as a delegate or a table calls it.");
                w.Open($"{(isVoid ? "sub" : "function")} {name}({string.Join(", ", parameters)})");
                w.Line(isVoid ? call : "return " + call);
                w.Close(isVoid ? "end sub" : "end function");
            }
        }
    }
}
