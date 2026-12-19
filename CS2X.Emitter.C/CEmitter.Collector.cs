using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// -------------------------------------------------------------------------------------------------
// The garbage collector
//
// Generated code reaches a collector through the cs2x_gc_* functions of cs2x_runtime.h only, and
// the adapter that implements them is chosen by name (CEmitterOptions.GarbageCollector).
//
//   boehm      BoehmGC looks at every word of the heap, the stacks and the static data, so a
//              program needs nothing but the calls.
//   portable   PortableGC (cs2x_gc_portable.c) traces the heap exactly, so a program built with
//              it also says where its references are:
//
//                - every type that holds references has a table of the pointer-sized slots they
//                  are in, and its type record points at it (cs2x_type.references);
//                - cs2x_gc_static_roots lists the static fields that hold references;
//                - the [ThreadStatic] fields of a thread are an object with a type record of
//                  its own, so the collector can trace them like any other.
//
//              All of it is constant data the C compiler computes from the real layouts
//              (offsetof), so it is right for any pointer size and alignment.
//
// None of this is in the C of a program built with another collector: the parts of the native
// runtime that serve PortableGC are parts of the native feature "gc-portable" (see
// WithoutFeatureParts).
// -------------------------------------------------------------------------------------------------
public sealed partial class CEmitter
{
    public const string PortableCollector = "portable";
    public const string BoehmCollector = "boehm";

    /// <summary>
    /// No collector: the adapter of the Micro runtime (CS2X.CoreLib.C.Micro, cs2x_gc_none.c),
    /// which takes memory from the C library and gives it back when the program says so
    /// (GC.Free). It is not an option of a build: a program has it because of the core library
    /// it references (<see cref="CCompiler.MicroRuntime"/>), and no other program can have it.
    /// To the emitter it is a collector that needs nothing: no type bitmaps, no root table, no
    /// shadow stack and no polls, which is what every collector but PortableGC gets.
    /// </summary>
    public const string NoCollector = "none";

    /// <summary>
    /// The macro of the least a program allocates between two collections, in bytes. PortableGC
    /// reads it (cs2x_gc_portable.c, where it is 64 KB unless it is defined). A build that names
    /// a number has it in the program (CEmitterOptions.CollectorMinimumAllocation); otherwise the
    /// compiler is given the platform's, where the platform has one (1 MB on Windows and Linux:
    /// CPlatformSettings.PortableMinimumAllocation, CBuilder.Build). The build of BoehmGC for a
    /// platform that sets one for it has the same name for its own number (CBuilder.BuildBoehm).
    /// </summary>
    public const string MinimumAllocationDefine = "CS2X_GC_MIN_BYTES_ALLOCD";

    /// <summary>The least a build may name: 64 KB, which is also PortableGC's own number.</summary>
    public const long MinimumAllocationLeast = 64L * 1024;

    /// <summary>The most a build may name: 1 GB, which a platform with pointers of 32 bits can still count.</summary>
    public const long MinimumAllocationMost = 1024L * 1024 * 1024;

    private const string GcPortableFeature = "gc-portable";

    /// <summary>True when the program is built with PortableGC, which traces objects by their types.</summary>
    private bool Portable => string.Equals(_options.GarbageCollector, PortableCollector, StringComparison.OrdinalIgnoreCase);

    // ---------------------------------------------------------------------------------------------
    // Shadow stack
    //
    // How PortableGC finds what running code holds is decided by the platform, one way for
    // each, and no option changes it (CPlatformSettings.HasStackScan). Where the collector can
    // read the registers and the stacks of the program it does, and the generated code is what
    // it is with any collector. Where it cannot (WebAssembly and asm.js) the program has a
    // shadow stack: a function keeps the references it holds in a struct the collector walks;
    // cs2x_gc_portable.h, "Shadow stack", says what is in it and who holds what across a call.
    // In the emitter that is:
    //
    //   locals, temporaries      one that is a reference, a struct with references or a pointer
    //                            is a member of the struct "roots" of its function (LocalName,
    //                            NewTemporary), and its text is "roots.name"; a local that never
    //                            holds a value while something can collect is left out and is a
    //                            plain C variable (CEmitter.Frames.cs)
    //   parameters               stay C parameters, which the caller holds; one that the
    //                            function assigns to or passes by reference, and a struct with
    //                            references, is copied into "roots" on entry (GetScope)
    //   arguments                one the caller does not hold yet is copied to a temporary of
    //                            its frame first (Operands with "hold", HeldValue, HeldAddress)
    //   return                   the value is computed, the frame is taken off the chain, the
    //                            function returns (Return)
    //   catch, finally           set the top of the chain to their function's frame (Try)
    //
    // A function whose code can never be running when a collection starts (it calls nothing
    // and allocates nothing; with real threads it also has no loop) has "roots" without the
    // link and never puts it on the chain: FunctionState.Safepoint says which it is.
    // ---------------------------------------------------------------------------------------------

    private const string ShadowStackFeature = "shadow-stack";
    private const string CooperativeThreadsFeature = "threads-cooperative";
    public const string ShadowStackDefine = "CS2X_SHADOW_STACK";
    public const string CooperativeThreadsDefine = "CS2X_GC_COOPERATIVE";

    /// <summary>The struct of a function that holds its references, and the prefix of the text of each.</summary>
    private const string Roots = "roots";
    private const string RootsPrefix = Roots + ".";


    /// <summary>True when the program is built with a shadow stack.</summary>
    private readonly bool _shadow;


    /// <summary>The platform decides: a shadow stack where PortableGC cannot read the stack. Another collector has no use for one.</summary>
    private bool SelectShadowStack() => Portable && !_settings.HasStackScan;

    private HashSet<string>? _slotStructs;

    /// <summary>True when a variable of the type is kept in the frame of its function.</summary>
    private bool IsSlotType(IRType type) => _shadow && type.ContainsReferences;

    /// <summary>The same by the C type: every pointer, and a struct that holds references.</summary>
    private bool IsSlotCType(string cType)
    {
        if (!_shadow) return false;
        if (cType.EndsWith("*", StringComparison.Ordinal)) return true;
        _slotStructs ??= new HashSet<string>(_types.Where(type => type.Kind == IRTypeKind.Struct && type.ContainsReferences).Select(CType), StringComparer.Ordinal);
        return _slotStructs.Contains(cType);
    }

    /// <summary>The code being emitted can be running when a collection starts, so its function has a frame on the chain.</summary>
    private void Safepoint()
    {
        if (!_shadow || _fn == null) return;
        _fn.Safepoint = true;
        _fn.Safepoints++;
    }

    /// <summary>
    /// True when the caller of a call holds the value of the argument for as long as the call
    /// runs without doing anything: it is a variable of its frame or a parameter that nothing
    /// in this call can assign to, or a constant. <paramref name="operands"/> are the operands
    /// of the call.
    /// </summary>
    private bool HeldValue(IRExpression expression, IReadOnlyList<Operand> operands)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRThis instance:
                return instance.Type.Kind != IRTypeKind.Struct;
            case IRFieldAccess { Instance: { Type.IsValueType: true } instance }:
                // Part of a struct the function holds.
                return instance is not IRThis && HeldValue(instance, operands);
            case IRLocalReference local:
                // A local that is not in the frame though it holds references is not held (CEmitter.Frames.cs).
                return (!IsSlotType(local.Type) || InFrame(local.Local)) && !AddressPassed(local.Local, operands);
            case IRParameterReference parameter:
                return !parameter.Parameter.IsByReference && !AddressPassed(parameter.Parameter, operands);
            case IRCast { Kind: IRCastKind.Upcast or IRCastKind.Downcast } cast:
                return HeldValue(cast.Operand, operands);
            default:
                return false;
        }
    }

    /// <summary>
    /// True when the text of a value is a temporary of the function's frame that was made after
    /// <paramref name="mark"/> temporaries existed, as it is or converted to another pointer
    /// type: the value of an expression that put its result there itself (a new object).
    /// </summary>
    private bool IsHeldTemporary(string text, int mark)
    {
        if (text.StartsWith("((", StringComparison.Ordinal) && text.EndsWith(")", StringComparison.Ordinal))
        {
            // "((T*)roots.t1)"
            int close = text.IndexOf(')');
            if (close > 0 && text.IndexOf('(', 2) < 0) text = text.Substring(close + 1, text.Length - close - 2);
        }
        return text.StartsWith(RootsPrefix, StringComparison.Ordinal) && IsTemporarySince(text, mark);
    }

    /// <summary>True when the address of the variable is an operand of the call too: the code called can then assign to it.</summary>
    private static bool AddressPassed(object variable, IReadOnlyList<Operand> operands)
    {
        foreach (Operand operand in operands)
        {
            if (operand.Expression != null && operand.Mode != OperandMode.Value && ReferenceEquals(IRWalk.Root(operand.Expression), variable)) return true;
        }
        return false;
    }

    /// <summary>
    /// True when the storage an argument passed by address designates stays where it is for as
    /// long as the call runs: it is in the frame of the caller or of one of its callers, in a
    /// static field, or inside an object the caller holds.
    /// </summary>
    private bool HeldAddress(IRExpression expression, IReadOnlyList<Operand> operands)
    {
        switch (expression)
        {
            case IRLocalReference local:
                // A local that is not in the frame though it holds references is never passed on (CEmitter.Frames.cs).
                return !IsSlotType(local.Type) || InFrame(local.Local);
            case IRParameterReference:
            case IRThis:
                return true;
            case IRFieldAccess field:
                if (field.Instance == null) return true;
                return field.Instance.Type.IsReferenceType ? HeldValue(field.Instance, operands) : HeldAddress(field.Instance, operands);
            case IRArrayElement element:
                return HeldValue(element.Array, operands);
            case IRSequence:
                return false;
            default:
                // A value without storage is copied to a temporary of the frame, and that is passed.
                return true;
        }
    }

    private const string ThreadStaticsReferences = "cs2x_thread_static_references";
    private const string ThreadStaticsType = "cs2x_thread_static_type";

    private string ReferenceTableName(IRType type) => _names.Type(type) + "__refs";

    /// <summary>The class in the base chain of a class whose layout is a struct of the native runtime other than the bare object header, or null.</summary>
    private static IRType? NativeLayout(IRType type)
    {
        for (IRType? current = type; current != null; current = current.BaseType)
        {
            if (current.NativeName != null && current.BaseType != null) return current;
        }
        return null;
    }

    /// <summary>True when the type has a table of reference slots of its own (WriteReferenceTable).</summary>
    private bool HasReferenceTable(IRType type)
    {
        if (!Portable) return false;
        if (type.Kind == IRTypeKind.Struct) return type.ContainsReferences;
        return type.Kind == IRTypeKind.Class && !IsStaticClass(type) && NativeLayout(type) == null && !IsAtomic(type);
    }

    /// <summary>
    /// What the type record of a type has as cs2x_type.references: the table of the type, the
    /// table of the element type for an array of structs, the table the native runtime has for
    /// its own layout (cs2x_delegate_references and the like), or NULL.
    /// </summary>
    private string ReferenceTable(IRType type)
    {
        if (type.Kind == IRTypeKind.Array)
        {
            IRType element = type.ElementType!;
            return element.Kind == IRTypeKind.Struct && element.ContainsReferences ? ReferenceTableName(element) : "NULL";
        }
        if (HasReferenceTable(type)) return ReferenceTableName(type);
        if (type.IsReferenceType && NativeLayout(type) is { } native) return native.NativeName + "_references";
        return "NULL";
    }

    /// <summary>
    /// The offsets of the references in a value of <paramref name="type"/>, as C expressions:
    /// its own fields, those of its base classes (a base is the first member, at offset 0) and
    /// those inside fields that are structs.
    /// </summary>
    private void ReferenceOffsets(IRType type, string prefix, List<string> offsets)
    {
        if (type.Kind != IRTypeKind.Struct && type.BaseType != null) ReferenceOffsets(type.BaseType, prefix, offsets);
        string holder = CStruct(type);
        foreach (IRField field in type.Fields)
        {
            string offset = $"{prefix}offsetof({holder}, {_names.Field(field)})";
            if (field.Type.IsReferenceType) offsets.Add(offset);
            else if (field.Type.Kind == IRTypeKind.Struct && field.Type.ContainsReferences) ReferenceOffsets(field.Type, offset + " + ", offsets);
        }
    }

    /// <summary>
    /// An upper bound of the size of a value in bytes, on any platform: the emitter does not know
    /// the layout the C compiler makes, only that padding at most doubles what the fields need.
    /// </summary>
    private static int SizeBound(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Primitive:
            case IRTypeKind.Enum:
                return type.ScalarPrimitive switch
                {
                    IRPrimitive.Boolean or IRPrimitive.SByte or IRPrimitive.Byte => 1,
                    IRPrimitive.Char or IRPrimitive.Int16 or IRPrimitive.UInt16 => 2,
                    IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Single => 4,
                    _ => 8
                };
            case IRTypeKind.Struct:
                // A native layout may hold more than the fields the C# type declares.
                return Math.Max(type.NativeName != null ? NativeLayoutBound : 1, type.Fields.Sum(field => 2 * SizeBound(field.Type)));
            default:
                return 8;
        }
    }

    /// <summary>
    /// The most bytes a struct of the native runtime has beyond the fields its C# type declares
    /// (a vector: 16 today, 64 for the widest there is). It only sizes the tables of reference
    /// slots, and a table that is too short for the real size does not compile (WriteReferenceWords).
    /// </summary>
    private const int NativeLayoutBound = 64;

    /// <summary>The same for an instance of a class: the object header, the fields of its base classes and its own.</summary>
    private static int InstanceSizeBound(IRType type)
    {
        int size = 16;
        for (IRType? current = type; current != null; current = current.BaseType) size += current.Fields.Sum(field => 2 * SizeBound(field.Type));
        return size;
    }

    /// <summary>
    /// Writes a table of reference slots: one bit for each pointer-sized slot of the layout
    /// <paramref name="layout"/> (a C type), set where an offset of <paramref name="offsets"/>
    /// falls. Every word of the table is an OR of CS2X_REF_SLOT over all offsets, which yields
    /// the bit when the offset is in that word and 0 otherwise, so the C compiler places the
    /// bits. The emitter only has to give the table enough words, which it does from a bound of
    /// the size; the dimension is written so that a table that is too short for the real size
    /// does not compile.
    /// </summary>
    private void WriteReferenceWords(CWriter w, string name, string layout, int sizeBound, List<string> offsets, string linkage)
    {
        // Pointers are at least 4 bytes wide wherever this bound is used: a slot is a pointer.
        int words = Math.Max(1, (sizeBound / 4 + 31) / 32);
        string count = words.ToString(CultureInfo.InvariantCulture);
        w.Line($"{linkage}const cs2x_uint32 {name}[{count} * 32 * sizeof(void*) >= sizeof({layout}) ? {count} : -1] =");
        w.Open();
        for (int word = 0; word < words; word++)
        {
            string index = word.ToString(CultureInfo.InvariantCulture);
            string bits = offsets.Count == 0 ? "0" : string.Join(" | ", offsets.Select(offset => $"CS2X_REF_SLOT({offset}, {index})"));
            w.Line(bits + (word + 1 < words ? "," : ""));
        }
        w.Close(";");
    }

    /// <summary>The table of a class or struct that holds references, in front of its type record.</summary>
    private void WriteReferenceTable(CWriter w, IRType type)
    {
        if (!HasReferenceTable(type)) return;
        var offsets = new List<string>();
        ReferenceOffsets(type, "", offsets);
        bool isStruct = type.Kind == IRTypeKind.Struct;
        WriteReferenceWords(w, ReferenceTableName(type), CStruct(type), isStruct ? SizeBound(type) : InstanceSizeBound(type), offsets, _linkage);
    }

    /// <summary>
    /// A class whose layout belongs to the native runtime is traced by the runtime's table for
    /// that layout, so it must not add references the table does not know.
    /// </summary>
    private void CheckNativeLayouts()
    {
        if (!Portable) return;
        foreach (IRType type in _types)
        {
            if (!type.IsReferenceType || type.Kind == IRTypeKind.Array || NativeLayout(type) is not { } native) continue;
            for (IRType? current = type; current != null && !ReferenceEquals(current, native); current = current.BaseType)
            {
                IRField? field = current.Fields.FirstOrDefault(member => member.Type.ContainsReferences);
                if (field == null) continue;
                throw new CEmitException(
                    $"'{current.FullName}' derives from '{native.FullName}', whose layout belongs to the native runtime ({native.NativeName}), and adds the field '{field.Name}', which holds a reference. " +
                    "PortableGC would not see it. Keep the reference in another object" +
                    (CS2X.Core.Platforms.PlatformCatalog.AllowsBoehm(_settings.Platform) ? ", or build with --gc boehm." : "."));
            }
        }
    }

    /// <summary>
    /// cs2x_gc_static_roots: the address of every reference in a static field, ended by NULL.
    /// [ThreadStatic] fields of a program with threads are not among them: they are in an
    /// object of each thread.
    /// </summary>
    private void WriteStaticRoots(CWriter w)
    {
        if (!Portable) return;
        var places = new List<string>();
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields)
            {
                if (IsThreadStaticField(field)) continue;
                StaticRootPlaces(field.Type, _names.StaticField(field), places);
            }
        }
        w.Comment("Where the static fields hold references, for the garbage collector");
        w.Line("void** const cs2x_gc_static_roots[] =");
        w.Open();
        foreach (string place in places) w.Line($"(void**)&{place},");
        w.Line("NULL");
        w.Close(";");
        w.Line();
    }

    private void StaticRootPlaces(IRType type, string place, List<string> places)
    {
        if (type.IsReferenceType)
        {
            places.Add(place);
            return;
        }
        if (type.Kind != IRTypeKind.Struct || !type.ContainsReferences) return;
        foreach (IRField field in type.Fields) StaticRootPlaces(field.Type, place + "." + _names.Field(field), places);
    }

    /// <summary>The type record of the object that holds the [ThreadStatic] fields of a thread, after the struct of those fields.</summary>
    private void WriteThreadStaticsType(CWriter w)
    {
        if (!Portable || _threadStatics.Count == 0) return;
        var offsets = new List<string>();
        foreach (IRField field in _threadStatics)
        {
            string offset = $"offsetof(struct {ThreadStaticsStruct}, {_names.StaticField(field)})";
            if (field.Type.IsReferenceType) offsets.Add(offset);
            else if (field.Type.Kind == IRTypeKind.Struct && field.Type.ContainsReferences) ReferenceOffsets(field.Type, offset + " + ", offsets);
        }
        w.Comment("The [ThreadStatic] fields of a thread are an object, so that the garbage collector finds the references in them");
        WriteReferenceWords(w, ThreadStaticsReferences, "struct " + ThreadStaticsStruct, 16 + _threadStatics.Sum(field => 2 * SizeBound(field.Type)), offsets, "static ");
        w.Line($"static const cs2x_type {ThreadStaticsType} = {{ NULL, {CString("[ThreadStatic] fields")}, (cs2x_uint32)sizeof(struct {ThreadStaticsStruct}), 0, CS2X_TYPE_CLASS, {ThreadStaticsReferences} }};");
        w.Line();
    }
}
