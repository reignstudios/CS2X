namespace CS2X.IntermediateSyntax;

public enum IRTypeKind
{
    Void,
    Primitive,
    Enum,
    Struct,
    Class,
    Array,
    Delegate
}

public enum IRPrimitive
{
    None,
    Boolean,
    Char,
    SByte,
    Byte,
    Int16,
    UInt16,
    Int32,
    UInt32,
    Int64,
    UInt64,
    Single,
    Double,
    IntPtr,
    UIntPtr
}

/// <summary>
/// A concrete (fully specialized) type. Interfaces never appear here: they are Type Classes that only
/// select which concrete method a call binds to while loading.
/// </summary>
public sealed class IRType
{
    public IRType(string fullName, string @namespace, string name, IRTypeKind kind)
    {
        FullName = fullName;
        Namespace = @namespace;
        Name = name;
        Kind = kind;
    }

    /// <summary>Unique C#-style display name, for example <c>System.Collections.List&lt;System.Int32&gt;</c>.</summary>
    public string FullName { get; }

    public string Namespace { get; }

    /// <summary>Name without namespace, including containing types and type arguments.</summary>
    public string Name { get; }

    public IRTypeKind Kind { get; }
    public IRPrimitive Primitive { get; set; }

    /// <summary>
    /// The class a class, an array or a delegate type inherits from. Null for <c>object</c> and
    /// for every value type: in CS2X a struct, an enum or a primitive is not an object. C# says a
    /// value type inherits from System.ValueType and System.Object so that its own syntax
    /// compiles; here it inherits nothing, has no virtual table and no type information at run
    /// time, and no value of one is ever converted to a reference (there is no boxing). A method
    /// a struct declares with "override" (ToString, GetHashCode) is a plain method of the struct.
    /// </summary>
    public IRType? BaseType { get; set; }

    /// <summary>Element type of an array.</summary>
    public IRType? ElementType { get; set; }

    /// <summary>
    /// The type arguments of one copy of a generic type, in the order of its type parameters:
    /// "int" for List&lt;int&gt;. Empty for a type that is not generic. A copy is a type like
    /// any other and nothing has to read this; it is for a target that writes a native generic
    /// type of its own with the argument (the shader targets: StructuredBuffer&lt;Particle&gt;).
    /// </summary>
    public List<IRType> TypeArguments { get; } = new();

    /// <summary>
    /// For "T?" (System.Nullable&lt;T&gt;): T. A nullable value type is a struct as any other, with
    /// two fields, in this order: the flag that says whether it has a value
    /// (<see cref="NullableHasValue"/>) and the value (<see cref="NullableValue"/>). No value is
    /// the default of the struct. Nothing is allocated for one and nothing about it needs an
    /// emitter to know this property; it is here for what reads the tree.
    /// </summary>
    public IRType? NullableUnderlying { get; set; }

    public bool IsNullable => NullableUnderlying != null;

    /// <summary>The field of a nullable value type that is true when it has a value.</summary>
    public IRField NullableHasValue => Fields[0];

    /// <summary>The field of a nullable value type that holds the value; the default of its type when there is none.</summary>
    public IRField NullableValue => Fields[1];

    /// <summary>Underlying primitive of an enum.</summary>
    public IRType? EnumUnderlyingType { get; set; }

    /// <summary>
    /// The members of an enum as the program declares them, in that order. A value of an enum
    /// is a number everywhere in the tree (an <see cref="IRLiteral"/> of the enum type); this
    /// list is for a target that writes the names (the HLSL target declares each member).
    /// </summary>
    public List<IREnumMember> EnumMembers { get; } = new();

    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }

    /// <summary>True for static classes: they have no instances, only static members.</summary>
    public bool IsStatic { get; set; }

    /// <summary>
    /// True for a type of the core library of the target, the project that declares
    /// <c>System.Object</c>, and false for a type of a project of the program and for a type
    /// the loader makes. Native code of the core library is known to its emitter; an
    /// <c>extern</c> member of any other type names code the emitter has never seen.
    /// </summary>
    public bool IsCoreLibrary { get; set; }

    /// <summary>
    /// Name of a hand-written native type that provides this type's layout (from <c>[CS2X.Native]</c>).
    /// Fields of such a type map onto members of the native type. A copy of a generic type has
    /// the name for its type arguments: <c>cs2x_vector_{T}</c> is <c>cs2x_vector_single</c> here
    /// for <c>Vector&lt;float&gt;</c>.
    /// </summary>
    public string? NativeName { get; set; }

    /// <summary>The attributes written on the type (<see cref="IRAttribute"/>).</summary>
    public List<IRAttribute> Attributes { get; } = new();

    /// <summary>Instance fields declared by this type (not inherited ones), in declaration order.</summary>
    public List<IRField> Fields { get; } = new();

    public List<IRField> StaticFields { get; } = new();

    /// <summary>Reachable methods declared by this type.</summary>
    public List<IRMethod> Methods { get; } = new();

    /// <summary>
    /// The complete virtual table: one entry per slot, inherited slots first. An entry is the method
    /// that implements the slot for this type; it is abstract when the type does not implement it.
    /// </summary>
    public List<IRMethod> VirtualTable { get; } = new();

    /// <summary>
    /// Runs static field initializers and the static constructor. Null when the type needs no runtime
    /// static initialization. The program runs it once when it starts, before Main, in the order
    /// of <see cref="IRProgram.StaticConstructorOrder"/>; it is called from nowhere else.
    /// </summary>
    public IRMethod? StaticConstructor { get; set; }

    /// <summary>For delegate types: the Invoke method. Its body is provided by the emitter.</summary>
    public IRMethod? DelegateInvoke { get; set; }

    public bool IsValueType => Kind is IRTypeKind.Primitive or IRTypeKind.Enum or IRTypeKind.Struct;
    public bool IsReferenceType => Kind is IRTypeKind.Class or IRTypeKind.Array or IRTypeKind.Delegate;
    public bool IsVoid => Kind == IRTypeKind.Void;

    /// <summary>The primitive that represents this type's values: itself for primitives, the underlying type for enums.</summary>
    public IRPrimitive ScalarPrimitive => Kind == IRTypeKind.Enum ? EnumUnderlyingType!.Primitive : Primitive;

    public bool IsScalar => Kind is IRTypeKind.Primitive or IRTypeKind.Enum;

    public bool IsIntegral => ScalarPrimitive is not (IRPrimitive.None or IRPrimitive.Single or IRPrimitive.Double or IRPrimitive.Boolean);

    public bool IsFloatingPoint => ScalarPrimitive is IRPrimitive.Single or IRPrimitive.Double;

    /// <summary>True when values of this type can hold GC references (used to pick atomic allocation).</summary>
    public bool ContainsReferences
    {
        get
        {
            if (IsReferenceType) return true;
            if (Kind != IRTypeKind.Struct) return false;
            foreach (IRField member in Fields)
            {
                if (member.Type.ContainsReferences) return true;
            }
            return false;
        }
    }

    public bool IsSubclassOf(IRType other)
    {
        for (IRType? type = BaseType; type != null; type = type.BaseType)
        {
            if (ReferenceEquals(type, other)) return true;
        }
        return false;
    }

    /// <summary>Number of base-type steps from this type up to <paramref name="ancestor"/>, or -1.</summary>
    public int DepthTo(IRType ancestor)
    {
        int depth = 0;
        for (IRType? type = this; type != null; type = type.BaseType, depth++)
        {
            if (ReferenceEquals(type, ancestor)) return depth;
        }
        return -1;
    }

    /// <summary>Loader bookkeeping (the Roslyn symbol). Not part of the language-agnostic model.</summary>
    internal object? Symbol { get; set; }

    internal bool IsSetUp { get; set; }

    public override string ToString() => FullName;
}

/// <summary>One member of an enum: its name and its value, a boxed integer of the underlying type.</summary>
public sealed class IREnumMember
{
    public IREnumMember(string name, object value)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; }
    public object Value { get; }
}

public sealed class IRField
{
    public IRField(string name, IRType type, IRType declaringType, bool isStatic)
    {
        Name = name;
        Type = type;
        DeclaringType = declaringType;
        IsStatic = isStatic;
    }

    public string Name { get; }
    public IRType Type { get; }
    public IRType DeclaringType { get; }
    public bool IsStatic { get; }
    public bool IsReadOnly { get; set; }

    /// <summary>True when the field is the storage of an auto-property (properties compile as fields).</summary>
    public bool IsProperty { get; set; }

    /// <summary>Member name inside the native type when the declaring type is native.</summary>
    public string? NativeName { get; set; }

    /// <summary>Compile-time constant initial value of a static field, when it has one.</summary>
    public IRLiteral? ConstantInitializer { get; set; }

    /// <summary>
    /// True for a static field marked <c>[ThreadStatic]</c>: every thread has its own copy, which
    /// starts as zero / null. A target only has to act on it in a program that can start a
    /// thread (<see cref="IRProgram.CanStartThreads"/>); with one thread it is an ordinary static.
    /// </summary>
    public bool IsThreadStatic { get; set; }

    /// <summary>True for a field declared <c>volatile</c>. It matters only where threads really run at the same time.</summary>
    public bool IsVolatile { get; set; }

    /// <summary>The attributes written on the field, or on the auto-property it is the storage of (<see cref="IRAttribute"/>).</summary>
    public List<IRAttribute> Attributes { get; } = new();

    public override string ToString() => $"{DeclaringType.FullName}.{Name}";
}

public enum IRMethodKind
{
    Ordinary,
    Constructor,
    StaticConstructor,

    /// <summary>The Invoke method of a delegate type. It has no body; emitters generate the dispatch.</summary>
    DelegateInvoke
}

public enum IRRefKind
{
    None,
    Ref,
    Out,
    In
}

public sealed class IRParameter
{
    public IRParameter(string name, IRType type, IRRefKind refKind, int index)
    {
        Name = name;
        Type = type;
        RefKind = refKind;
        Index = index;
    }

    public string Name { get; }
    public IRType Type { get; }
    public IRRefKind RefKind { get; }
    public int Index { get; }
    public bool IsByReference => RefKind != IRRefKind.None;

    /// <summary>
    /// True when a ref local of the method is another name for the parameter, or for a field of
    /// the struct in it, and can write it (<c>ref int r = ref value;</c>): a write through that
    /// ref local changes the parameter without naming it.
    /// </summary>
    public bool IsAliased { get; internal set; }

    /// <summary>The attributes written on the parameter (<see cref="IRAttribute"/>).</summary>
    public List<IRAttribute> Attributes { get; } = new();

    public override string ToString() => Name;
}

public sealed class IRLocal
{
    public IRLocal(string name, IRType type, bool isTemporary)
    {
        Name = name;
        Type = type;
        IsTemporary = isTemporary;
    }

    public string Name { get; }
    public IRType Type { get; }

    /// <summary>True for locals introduced by lowering rather than written in the source.</summary>
    public bool IsTemporary { get; }

    /// <summary>
    /// <see cref="IRRefKind.Ref"/> for a ref local (<c>ref var p = ref items[i];</c>) and
    /// <see cref="IRRefKind.In"/> for a ref readonly local; <see cref="IRRefKind.None"/> for every
    /// other local. A ref local is another name for the storage its declaration names, as a
    /// by-reference parameter is: reading it reads that storage and writing it writes there
    /// (<see cref="IRRefLocal"/>).
    /// </summary>
    public IRRefKind RefKind { get; internal set; }

    /// <summary>True for a ref local or a ref readonly local (<see cref="RefKind"/>).</summary>
    public bool IsByReference => RefKind != IRRefKind.None;

    /// <summary>
    /// True when a ref local of the method is another name for this local, or for a field of the
    /// struct in it, and can write it (<c>ref int r = ref i;</c>): a write through that ref local
    /// changes this local without naming it.
    /// </summary>
    public bool IsAliased { get; internal set; }

    public override string ToString() => Name;
}

/// <summary>A concrete (fully specialized) method.</summary>
public sealed class IRMethod
{
    public IRMethod(string name, IRType declaringType, IRMethodKind kind, bool isStatic)
    {
        Name = name;
        DeclaringType = declaringType;
        Kind = kind;
        IsStatic = isStatic;
    }

    public string Name { get; }
    public IRType DeclaringType { get; }
    public IRMethodKind Kind { get; }
    public bool IsStatic { get; }

    public IRType ReturnType { get; set; } = null!;
    public List<IRParameter> Parameters { get; } = new();

    /// <summary>Type arguments this method was specialized with (generic arguments, then Type Class arguments).</summary>
    public List<IRType> TypeArguments { get; } = new();

    /// <summary>True when more than one method with this name is declared by the declaring type.</summary>
    public bool IsOverloaded { get; set; }

    public bool IsVirtual { get; set; }
    public bool IsAbstract { get; set; }

    /// <summary>Index into <see cref="IRType.VirtualTable"/>, or -1 for non-virtual methods.</summary>
    public int VirtualSlot { get; set; } = -1;

    /// <summary>For virtual methods: the type whose declaration introduced the slot.</summary>
    public IRType? SlotDeclaringType { get; set; }

    /// <summary>For virtual methods: the method that introduced the slot (itself when not an override).</summary>
    public IRMethod? SlotMethod { get; set; }

    /// <summary>True for methods implemented by the target's native runtime instead of a body.</summary>
    public bool IsExtern { get; set; }

    /// <summary>Name of the native function that implements an extern method.</summary>
    public string? NativeName { get; set; }

    /// <summary>
    /// True for extern constructors: the native function allocates and returns the instance itself, so
    /// object creation is a plain call.
    /// </summary>
    public bool IsNativeFactory { get; set; }

    /// <summary>
    /// For a method with a body that is only atomic while one thread runs at a time (the
    /// methods of Interlocked and Volatile): the name of the target's atomic operation that does
    /// the same. A target whose threads run at the same time calls that operation in place of
    /// the body; every other target uses the body and ignores the name.
    /// </summary>
    public string? AtomicName { get; set; }

    /// <summary>
    /// True for a method that is known never to return to its caller: one the loader made for a
    /// throw expression (<c>a ?? throw e</c>), whose body is one throw. It has a return type all
    /// the same, the type of the value the throw stands for. A target whose compiler can be told
    /// tells it, so the code around the call is compiled as if nothing followed it.
    /// </summary>
    public bool NeverReturns { get; set; }

    /// <summary>The attributes written on the method, or on the property an accessor belongs to (<see cref="IRAttribute"/>).</summary>
    public List<IRAttribute> Attributes { get; } = new();

    /// <summary>
    /// The attributes written on the methods this one overrides, the nearest first. A value type
    /// has no virtual table, so this is the only place that says what the ToString() of a struct
    /// overrides.
    /// </summary>
    public List<IRAttribute> OverriddenAttributes { get; } = new();

    /// <summary>
    /// True when the program asks for calls of the method to be replaced by its body:
    /// <c>[MethodImpl(MethodImplOptions.AggressiveInlining)]</c>. It is a wish and changes
    /// nothing a program computes. A target whose compiler takes such a wish passes it on,
    /// and every other target ignores it. The other values of MethodImplOptions
    /// (AggressiveOptimization, NoInlining and the rest) mean nothing to CS2X.
    /// </summary>
    public bool IsAggressiveInlining
    {
        get
        {
            IRAttribute? attribute = IRAttribute.Find(Attributes, "System.Runtime.CompilerServices.MethodImpl");
            return attribute != null && (attribute.Int32(0) & AggressiveInliningOption) != 0;
        }
    }

    /// <summary>MethodImplOptions.AggressiveInlining, the number .NET gives it.</summary>
    public const int AggressiveInliningOption = 256;

    /// <summary>For the accessor of a property or an indexer: true. Its name is "get_" or "set_" and the name of the property.</summary>
    public bool IsAccessor { get; set; }

    public IRBlock? Body { get; set; }
    public List<IRLocal> Locals { get; } = new();

    /// <summary>True when the body contains a try statement.</summary>
    public bool HasTry { get; set; }

    /// <summary>
    /// True when the body declares a ref local (<see cref="IRLocal.IsByReference"/>), which an
    /// emitter keeps or takes apart (<see cref="IRRefLocal.UseLowered(IRProgram, Func{IRRefLocal, bool})"/>).
    /// </summary>
    public bool HasRefLocals { get; set; }

    private IReadOnlyList<IRRefLocal>? _refLocals;

    /// <summary>
    /// The ref locals of the body, each in its direct and its lowered form, in the order they are
    /// declared. An emitter chooses between the two for each
    /// (<see cref="IRRefLocal.UseLowered(IRProgram, Func{IRRefLocal, bool})"/>). They are found when
    /// this is first read.
    /// </summary>
    public IReadOnlyList<IRRefLocal> RefLocals => _refLocals ??= IRRefLocal.Find(this);

    /// <summary>True when the body contains a using statement or declaration (<see cref="IRUsing"/>).</summary>
    public bool HasUsing { get; set; }

    /// <summary>True when the body contains a lock statement (<see cref="IRLock"/>).</summary>
    public bool HasLock { get; set; }

    /// <summary>
    /// The calls of the body whose arguments are written in another order than the parameters, each
    /// in its direct and its lowered form. An emitter chooses between the two for each call
    /// (<see cref="IRWrittenOrder.UseLowered(IRProgram, Func{IRWrittenOrder, bool})"/>).
    /// </summary>
    public List<IRWrittenOrder> WrittenOrders { get; } = new();

    /// <summary>
    /// The writes of the body through an indexer or a property with accessors that are more than
    /// one call (a compound assignment, an increment, an assignment whose value is used), each in
    /// its direct and its lowered form. An emitter chooses between the two for each write
    /// (<see cref="IRAccessorWrite.UseLowered(IRProgram, Func{IRAccessorWrite, bool})"/>).
    /// </summary>
    public List<IRAccessorWrite> AccessorWrites { get; } = new();

    /// <summary>
    /// The values of the body that are tested for null and then used (<c>??</c>, <c>?.</c>,
    /// <c>?[]</c>, <c>??=</c>) and that another thread can reach, each in its direct and its
    /// lowered form. An emitter chooses between the two for each test
    /// (<see cref="IRNullTest.UseLowered(IRProgram, Func{IRNullTest, bool})"/>).
    /// </summary>
    public List<IRNullTest> NullTests { get; } = new();

    /// <summary>
    /// The deconstructions of the body into targets that are found with something (a field of an
    /// object, an array element, an indexer, a property with accessors), each in its direct and
    /// its lowered form. An emitter chooses between the two for each deconstruction
    /// (<see cref="IRDeconstruction.UseLowered(IRProgram, Func{IRDeconstruction, bool})"/>).
    /// </summary>
    public List<IRDeconstruction> Deconstructions { get; } = new();

    /// <summary>
    /// The writes of the body to a place another thread can reach (a field, an array element,
    /// what a by-reference parameter refers to) whose value is used (assignments, and with a
    /// built-in operator compound assignments, "++" and "--"), each in its direct and its
    /// lowered form. An emitter chooses between the two for each write
    /// (<see cref="IRAssignedValue.UseLowered(IRProgram, Func{IRAssignedValue, bool})"/>).
    /// </summary>
    public List<IRAssignedValue> AssignedValues { get; } = new();

    /// <summary>
    /// The other compound assignments, "++" and "--" of the body with a built-in operator (a
    /// statement, a write to a variable of the method), each in its direct and its lowered form.
    /// An emitter chooses between the two for each write
    /// (<see cref="IRCompoundWrite.UseLowered(IRProgram, Func{IRCompoundWrite, bool})"/>).
    /// </summary>
    public List<IRCompoundWrite> CompoundWrites { get; } = new();

    private IReadOnlyList<IRJumps>? _jumps;

    /// <summary>
    /// The lists of statements of the body with labels that are jumped to, and the switches with
    /// a "goto case" or "goto default", each in its direct and its lowered form, the outer ones
    /// first. An emitter chooses between the two for each
    /// (<see cref="IRJumps.UseLowered(IRProgram, Func{IRJumps, bool})"/>). They are found when
    /// this is first read, so a target that has goto pays nothing for them.
    /// </summary>
    public IReadOnlyList<IRJumps> Jumps => _jumps ??= IRJumps.Find(this);

    /// <summary>
    /// The switches of the body, each in its direct form (the switch) and its lowered form (a
    /// chain of tests). An emitter chooses between the two for each
    /// (<see cref="IRSwitchChain.UseLowered(IRProgram, Func{IRSwitchChain, bool})"/>), after it
    /// chose for the jumps.
    /// </summary>
    public List<IRSwitchChain> SwitchChains { get; } = new();

    /// <summary>
    /// The try, using and lock statements of the body, each as the program has it and as a
    /// build without try and catch has it. An emitter for such a build takes the second form
    /// (<see cref="IRWithoutCatch.UseLowered(IRProgram, Func{IRWithoutCatch, bool})"/>), after
    /// it chose for the jumps and the switches. Every other emitter leaves them as they are.
    /// </summary>
    public List<IRWithoutCatch> WithoutCatch { get; } = new();

    /// <summary>Every place of the body that is an expression in two forms (<see cref="IRExpressionLowering"/>), of whatever kind.</summary>
    public IEnumerable<IRExpressionLowering> ExpressionLowerings =>
        WrittenOrders.Concat<IRExpressionLowering>(AccessorWrites).Concat(NullTests).Concat(Deconstructions).Concat(AssignedValues).Concat(CompoundWrites);

    /// <summary>True when the body has a place that is an expression in two forms (<see cref="IRExpressionLowering"/>), of whatever kind.</summary>
    public bool HasLowerings => WrittenOrders.Count > 0 || AccessorWrites.Count > 0 || NullTests.Count > 0 || Deconstructions.Count > 0 || AssignedValues.Count > 0 || CompoundWrites.Count > 0;

    public IRSourceLocation? Location { get; set; }

    public bool HasThis => !IsStatic && !IsNativeFactory;

    public string DisplayName => $"{DeclaringType.FullName}.{Name}({string.Join(", ", Parameters.Select(p => p.Type.FullName))})";

    public override string ToString() => DisplayName;
}
