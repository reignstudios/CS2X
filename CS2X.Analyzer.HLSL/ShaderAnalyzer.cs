using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.Analyzer.HLSL;

/// <summary>
/// The rules only a shader has (CS2X1050 to CS2X1058). HLSL has functions, structs and numbers
/// and nothing else, so beyond what every target leaves out a shader project has:
///
///   Classes only as shaders (a class that derives from CS2X.Shader) and as static classes.
///   No objects: no class is the type of a value, nothing is made with "new" but a struct.
///   No exceptions, no delegates, no strings, no arrays made in a function, no jumps.
///   No recursion: HLSL writes every call into the function that makes it.
///   Only the types HLSL has: bool, int, uint, float, the vectors and matrices of CS2X,
///   enums, and structs of those.
///   A stage function ([Vertex], [Pixel]) that reads and returns the structs of its stage, and
///   structs of a stage whose fields say what they are ([Position], [TexCoord(0)]).
///   Fields of a shader that are constants, constant buffers, textures and samplers, which a
///   shader reads and never writes.
///   What the version of HLSL the project is built for has (<see cref="ShaderVersion"/>).
///
/// The core library is not checked: it is the declarations of HLSL itself. It is the project
/// that declares System.Object.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ShaderAnalyzer : DiagnosticAnalyzer
{
    private static readonly string[] Semantics =
    {
        "Position", "Normal", "Tangent", "Binormal", "TexCoord", "Color", "BlendWeight", "BlendIndices", "Target", "Depth", "Semantic"
    };

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(
        Rules.ShaderClass, Rules.ClassValue, Rules.ShaderFeature, Rules.Recursion, Rules.ShaderVersion, Rules.PixelVersion,
        Rules.ShaderType, Rules.StageMethod, Rules.StageStruct, Rules.ShaderMember);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol objectType = start.Compilation.GetSpecialType(SpecialType.System_Object);
            if (SymbolEqualityComparer.Default.Equals(objectType.ContainingAssembly, start.Compilation.Assembly)) return;

            var state = new State(start.Compilation);
            start.RegisterSymbolAction(state.Type, SymbolKind.NamedType);
            start.RegisterSymbolAction(state.Field, SymbolKind.Field);
            start.RegisterSymbolAction(state.Method, SymbolKind.Method);
            start.RegisterSymbolAction(state.Property, SymbolKind.Property);
            start.RegisterOperationAction(state.Operation,
                OperationKind.VariableDeclarator, OperationKind.ObjectCreation, OperationKind.ArrayCreation, OperationKind.Try, OperationKind.Throw,
                OperationKind.Lock, OperationKind.Using, OperationKind.UsingDeclaration, OperationKind.Branch, OperationKind.Labeled, OperationKind.Loop,
                OperationKind.DelegateCreation, OperationKind.LocalFunction, OperationKind.IsType, OperationKind.InterpolatedString, OperationKind.Literal,
                OperationKind.InstanceReference, OperationKind.SimpleAssignment, OperationKind.CompoundAssignment, OperationKind.Increment,
                OperationKind.Decrement, OperationKind.Argument, OperationKind.FieldInitializer, OperationKind.Invocation, OperationKind.PropertyReference,
                OperationKind.FieldReference, OperationKind.Binary, OperationKind.Unary, OperationKind.Conversion, OperationKind.ArrayElementReference,
                OperationKind.ParameterReference);
            start.RegisterCompilationEndAction(state.End);
        });
    }

    private sealed class State
    {
        private readonly ShaderVersion _version;

        /// <summary>The calls each method of the project makes: the method called, and whether the call is virtual.</summary>
        private readonly ConcurrentDictionary<IMethodSymbol, ConcurrentBag<(IMethodSymbol Target, bool IsVirtual)>> _calls = new(SymbolEqualityComparer.Default);

        /// <summary>What each method uses that the version of one stage does not have: reported where a function of that stage reaches the method.</summary>
        private readonly ConcurrentDictionary<IMethodSymbol, ConcurrentBag<(Location Location, string What, string Needs, bool InPixel)>> _stageUses = new(SymbolEqualityComparer.Default);

        private readonly ConcurrentBag<IMethodSymbol> _methods = new();

        public State(Compilation compilation)
        {
            _version = ShaderVersion.Of(compilation);
        }

        // -----------------------------------------------------------------------------------------
        // What the types of the core library (CS2X.CoreLib.Shaders, compiled by CS2X.CoreLib.HLSL) are
        // -----------------------------------------------------------------------------------------

        private static bool InCS2X(ISymbol symbol) => symbol.ContainingNamespace is { Name: "CS2X", ContainingNamespace.IsGlobalNamespace: true };

        private static AttributeData? Attribute(ISymbol symbol, string name)
        {
            foreach (AttributeData attribute in symbol.GetAttributes())
            {
                if (attribute.AttributeClass is { } type && type.Name == name + "Attribute" && InCS2X(type)) return attribute;
            }
            return null;
        }

        private static bool Has(ISymbol symbol, string name) => Attribute(symbol, name) != null;

        private static bool IsShader(ITypeSymbol? type)
        {
            for (ITypeSymbol? each = type; each != null; each = each.BaseType)
            {
                if (each.Name == "Shader" && InCS2X(each)) return true;
            }
            return false;
        }

        private static bool IsAttribute(ITypeSymbol? type)
        {
            for (ITypeSymbol? each = type?.BaseType; each != null; each = each.BaseType)
            {
                if (each.Name == "Attribute" && each.ContainingNamespace is { Name: "System" }) return true;
            }
            return false;
        }

        private static bool IsTexture(ITypeSymbol type) => InCS2X(type) && type.Name is "Texture2D" or "Texture3D" or "TextureCube" or "Texture2DArray";

        private static bool IsSampler(ITypeSymbol type) => InCS2X(type) && type.Name == "SamplerState";

        /// <summary>A buffer of elements: StructuredBuffer&lt;T&gt;, RWStructuredBuffer&lt;T&gt;.</summary>
        private static bool IsBuffer(ITypeSymbol type) => InCS2X(type) && type.Name is "StructuredBuffer" or "RWStructuredBuffer";

        /// <summary>A texture a shader writes: RWTexture2D&lt;T&gt; and the like.</summary>
        private static bool IsWrittenTexture(ITypeSymbol type) => InCS2X(type) && type.Name is "RWTexture2D" or "RWTexture3D" or "RWTexture2DArray";

        /// <summary>What a program gives a shader that is no constant: a texture, a sampler, a buffer of elements.</summary>
        private static bool IsResource(ITypeSymbol type) => IsTexture(type) || IsSampler(type) || IsBuffer(type) || IsWrittenTexture(type) || IsScene(type);

        /// <summary>The scene a shader traces rays in, which a program gives it: RaytracingAccelerationStructure.</summary>
        private static bool IsScene(ITypeSymbol type) => InCS2X(type) && type.Name == "RaytracingAccelerationStructure";

        /// <summary>A ray a function traces itself: RayQuery.</summary>
        private static bool IsRayQuery(ITypeSymbol? type) => type != null && InCS2X(type) && type.Name == "RayQuery";

        /// <summary>What a geometry function writes its vertices to: a parameter of that function and nothing else.</summary>
        private static bool IsStream(ITypeSymbol type) => InCS2X(type) && type.Name is "PointStream" or "LineStream" or "TriangleStream";

        /// <summary>The attributes of the six stages of ray tracing, with each stage in words.</summary>
        private static readonly (string Attribute, string Words)[] RayStages =
        {
            ("RayGeneration", "ray generation function"), ("Intersection", "intersection function"), ("AnyHit", "any hit function"),
            ("ClosestHit", "closest hit function"), ("Miss", "miss function"), ("Callable", "callable function")
        };

        // ---- Work graphs, which only HLSL has ----------------------------------------------------

        /// <summary>What a node is sent: a parameter of a node function.</summary>
        private static bool IsNodeInput(ITypeSymbol? type) => type != null && InCS2X(type) && type.Name is "DispatchNodeInputRecord" or "ThreadNodeInputRecord" or "GroupNodeInputRecords" or "EmptyNodeInput";

        /// <summary>A node a node sends records to: a parameter of a node function.</summary>
        private static bool IsNodeOutput(ITypeSymbol? type) => type != null && InCS2X(type) && type.Name is "NodeOutput" or "EmptyNodeOutput";

        /// <summary>Records a node sends: a local of the function that sends them.</summary>
        private static bool IsNodeRecords(ITypeSymbol? type) => type != null && InCS2X(type) && type.Name is "ThreadNodeOutputRecords" or "GroupNodeOutputRecords";

        private static readonly string[] NodeLaunches = { "Broadcasting", "Coalescing", "Thread" };

        /// <summary>The most of a dispatch grid in one direction and of the three together, and the most records one run of a coalescing node is given: what Direct3D 12 takes.</summary>
        private const int MostGridGroups = 65535;

        private const int MostGridGroupsTogether = 1 << 24;

        private const int MostInputRecords = 256;

        /// <summary>
        /// A node of a work graph returns nothing, says the threads of a group where its launch
        /// has groups and a dispatch grid where it is a broadcasting node, and takes what it is
        /// sent, the nodes it sends to and the numbers of its thread, in that order. Which
        /// node a parameter sends to, and that it is sent that struct, is what the build sees.
        /// </summary>
        private void CheckNode(SymbolAnalysisContext context, IMethodSymbol method, Location location, bool another)
        {
            string name = method.Name;
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, name, problem));
            AttributeData attribute = Attribute(method, "Node")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A node of a work graph ([Node])");
            if (another)
            {
                Report("a method is the function of one stage of a shader: a node of a work graph is no other function as well");
                return;
            }
            if (!IsShader(method.ContainingType) || method.IsStatic)
            {
                Report("[Node] is for a method of a shader (a class that derives from Shader), not a static one");
                return;
            }
            if (method.IsGenericMethod)
            {
                Report("a stage function cannot be generic");
                return;
            }
            if (!method.ReturnsVoid) Report("a node returns nothing: what it makes it sends to other nodes or writes to a buffer or a texture");

            var arguments = attribute.ConstructorArguments;
            int launch = arguments.Length > 0 && arguments[0].Value is int number ? number : -1;
            if (launch < 0 || launch >= NodeLaunches.Length)
            {
                Report("the launch of a node is NodeLaunch.Broadcasting, NodeLaunch.Coalescing or NodeLaunch.Thread");
                return;
            }
            string words = NodeLaunches[launch].ToLowerInvariant();
            if (launch == 2)
            {
                if (arguments.Length == 4) Report("a thread node runs one thread for each record and has no groups of threads: write [Node(NodeLaunch.Thread)]");
            }
            else if (arguments.Length != 4)
            {
                Report($"a {words} node says the threads of a group behind its launch: [Node(NodeLaunch.{NodeLaunches[launch]}, x, y, z)]");
            }
            else
            {
                long together = 1;
                for (int i = 0; i < 3; i++)
                {
                    int size = arguments[i + 1].Value is int given ? given : 0;
                    int most = i == 2 ? MostThreadsDeep : MostThreads;
                    if (size < 1 || size > most) Report($"a group of a node has 1 to {most} threads in the {"xyz"[i]} direction, and [Node] says {size}");
                    together *= Math.Max(size, 1);
                }
                if (together > MostThreads) Report($"a group of a node has {MostThreads} threads at most, and [Node] says {together}");
            }
            foreach (var named in attribute.NamedArguments)
            {
                if (named.Key == "MaxRecursionDepth" && named.Value.Value is int depth && depth < 0) Report($"MaxRecursionDepth is 0 or more, and [Node] says {depth}");
            }

            AttributeData? grid = Attribute(method, "NodeDispatchGrid");
            AttributeData? maxGrid = Attribute(method, "NodeMaxDispatchGrid");
            foreach ((AttributeData? each, string gridName) in new[] { (grid, "NodeDispatchGrid"), (maxGrid, "NodeMaxDispatchGrid") })
            {
                if (each == null) continue;
                if (each.AttributeClass is { } gridClass) Requires(context.ReportDiagnostic, gridClass, location, $"[{gridName}]");
                long groups = 1;
                for (int i = 0; i < 3 && i < each.ConstructorArguments.Length; i++)
                {
                    int size = each.ConstructorArguments[i].Value is int given ? given : 0;
                    if (size < 1 || size > MostGridGroups) Report($"a dispatch grid has 1 to {MostGridGroups} groups in the {"xyz"[i]} direction, and [{gridName}] says {size}");
                    groups *= Math.Max(size, 1);
                }
                if (groups > MostGridGroupsTogether) Report($"a dispatch grid has {MostGridGroupsTogether} groups at most, and [{gridName}] says {groups}");
            }
            if (launch != 0 && (grid != null || maxGrid != null)) Report($"only a broadcasting node has a dispatch grid: its record starts a grid of groups. A {words} node has none");
            if (launch == 0 && grid == null && maxGrid == null)
            {
                Report("a broadcasting node says its dispatch grid: [NodeDispatchGrid(x, y, z)] for one grid for every record, or [NodeMaxDispatchGrid(x, y, z)] where the record says its grid ([DispatchGrid])");
            }
            if (grid != null && maxGrid != null) Report("a broadcasting node has [NodeDispatchGrid] or [NodeMaxDispatchGrid], not both");

            // The parameters, in their order: what the node is sent, the nodes it sends to, the numbers of its thread.
            int stage = 0;
            bool sent = false;
            ITypeSymbol? record = null;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                if (parameter.Locations.Length == 0) continue;
                void Of(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name, problem));
                if (parameter.RefKind != RefKind.None)
                {
                    Of("a parameter of a node is passed by value");
                    continue;
                }
                ITypeSymbol type = parameter.Type;
                ITypeSymbol? made = type is INamedTypeSymbol { TypeArguments.Length: 1 } generic ? generic.TypeArguments[0] : null;
                if (IsNodeInput(type))
                {
                    Requires(context.ReportDiagnostic, type.OriginalDefinition, parameter.Locations[0], $"'{type.Name}'");
                    if (stage > 0 || sent) Of("what a node is sent is its first parameter, and a node has one");
                    sent = true;
                    string wanted = launch == 0 ? "DispatchNodeInputRecord" : launch == 2 ? "ThreadNodeInputRecord" : "GroupNodeInputRecords";
                    bool empty = type.Name == "EmptyNodeInput";
                    if (empty ? launch != 1 : type.Name != wanted)
                    {
                        Of($"a {words} node is sent a {wanted}{(launch == 1 ? " or an EmptyNodeInput" : "")}, not {(type.Name[0] == 'E' ? "an" : "a")} {type.Name}");
                    }
                    if (made != null)
                    {
                        if (!IsOwnStruct(made)) Of($"a record of a work graph is a struct of the shader, not '{made.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}'");
                        else record = made;
                    }
                    if (Attribute(parameter, "MaxRecords") is { } mostGiven)
                    {
                        int count = mostGiven.ConstructorArguments.Length > 0 && mostGiven.ConstructorArguments[0].Value is int given ? given : 0;
                        if (launch != 1) Of($"[MaxRecords] on what a node is sent is for a coalescing node, which is given several records a run; a {words} node is given one");
                        else if (count < 1 || count > MostInputRecords) Of($"a coalescing node is given 1 to {MostInputRecords} records a run, and [MaxRecords] says {count}");
                    }
                    continue;
                }
                if (IsNodeOutput(type))
                {
                    Requires(context.ReportDiagnostic, type.OriginalDefinition, parameter.Locations[0], $"'{type.Name}'");
                    if (stage > 1) Of("the nodes a node sends to stand in front of the numbers of its thread");
                    stage = Math.Max(stage, 1);
                    if (made != null && !IsOwnStruct(made)) Of($"a record of a work graph is a struct of the shader, not '{made.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}'");
                    AttributeData? most = Attribute(parameter, "MaxRecords");
                    int count = most != null && most.ConstructorArguments.Length > 0 && most.ConstructorArguments[0].Value is int given ? given : 0;
                    if (count < 1) Of("a node says how many records one run sends to each node it sends to: [MaxRecords(n)], with n from 1 on");
                    if (Attribute(parameter, "NodeId") is { } id && (id.ConstructorArguments.Length < 1 || id.ConstructorArguments[0].Value is not string text || string.IsNullOrWhiteSpace(text)))
                    {
                        Of("[NodeId(\"...\")] names the node the records go to, and the text is empty");
                    }
                    continue;
                }

                stage = 2;
                string? value = ThreadValues.FirstOrDefault(each => Has(parameter, each));
                if (value == null)
                {
                    Of("a node is given what it is sent (its first parameter), the nodes it sends records to (NodeOutput, EmptyNodeOutput) and the numbers of its thread ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]), and nothing else");
                    continue;
                }
                bool isNumber = value == "GroupIndex";
                bool right = isNumber ? type.SpecialType == SpecialType.System_UInt32 : InCS2X(type) && type.Name == "UInt3";
                if (!right) Of($"[{value}] is a {(isNumber ? "uint" : "UInt3")}");
                if (launch == 2) Of($"[{value}] is a number of a thread of a group, and a thread node has no groups of threads");
                else if (launch == 1 && value is "DispatchThreadId" or "GroupId") Of($"[{value}] is a number of the grid of groups, and a coalescing node runs one group: it is told [GroupThreadId] and [GroupIndex]");
                if (!seen.Add(value)) Of($"[{value}] is on more than one parameter of the node");
            }
            if (maxGrid != null && (record == null || !record.GetMembers().OfType<IFieldSymbol>().Any(field => !field.IsStatic && Has(field, "DispatchGrid"))))
            {
                Report("a node with [NodeMaxDispatchGrid] is sent a record that says the grid it starts: a DispatchNodeInputRecord of a struct with a field marked [DispatchGrid]");
            }
        }

        /// <summary>What is for a node alone and stands on something else.</summary>
        private static void CheckNodeAttributes(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            if (IsOrOverrides(method, "Node")) return;
            foreach (string each in new[] { "NodeDispatchGrid", "NodeMaxDispatchGrid" })
            {
                if (Has(method, each)) context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, $"[{each}] is for a broadcasting node of a work graph, a method marked [Node(NodeLaunch.Broadcasting, x, y, z)]"));
            }
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                if (parameter.Locations.Length == 0) continue;
                foreach (string each in new[] { "MaxRecords", "NodeId" })
                {
                    if (Has(parameter, each)) context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name, $"[{each}] is for a parameter of a node of a work graph, a method marked [Node]"));
                }
            }
        }

        /// <summary>A stage in words with its article: "an any hit function".</summary>
        private static string A(string words) => ("aeiou".IndexOf(words[0]) >= 0 ? "an " : "a ") + words;

        /// <summary>A struct the shader declares: no number (which is a struct to C#) and no type of the core library.</summary>
        private static bool IsOwnStruct(ITypeSymbol type) => type.TypeKind == TypeKind.Struct && type.SpecialType == SpecialType.None && !InCS2X(type);

        /// <summary>What a ray carries: a struct of the shader that is marked [RayPayload].</summary>
        private static bool IsPayload(ITypeSymbol type) => IsOwnStruct(type) && Has(type, "RayPayload");

        /// <summary>
        /// A function of a stage of ray tracing returns nothing and takes what its stage is
        /// given: nothing (ray generation, intersection), what the ray carries (miss), that and
        /// what is known of the hit (closest hit, any hit), or one struct (callable).
        /// </summary>
        private void CheckRayFunction(SymbolAnalysisContext context, IMethodSymbol method, Location location, string[] kinds, bool another)
        {
            string name = method.Name;
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, name, problem));
            string words = RayStages.First(stage => stage.Attribute == kinds[0]).Words;
            foreach (string kind in kinds)
            {
                string stage = A(RayStages.First(each => each.Attribute == kind).Words);
                if (Attribute(method, kind)!.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, char.ToUpperInvariant(stage[0]) + stage.Substring(1) + $" ([{kind}])");
            }
            if (kinds.Length > 1 || another)
            {
                Report($"a method is the function of one stage of a shader: {A(words)} is no other function as well");
                return;
            }
            if (!IsShader(method.ContainingType) || method.IsStatic)
            {
                Report($"[{kinds[0]}] is for a method of a shader (a class that derives from Shader), not a static one");
                return;
            }
            if (method.IsGenericMethod)
            {
                Report("a stage function cannot be generic");
                return;
            }
            if (!method.ReturnsVoid) Report($"{A(words)} returns nothing");
            if (kinds[0] is "Intersection" or "AnyHit" or "ClosestHit")
            {
                AttributeData attribute = Attribute(method, kinds[0])!;
                if (attribute.ConstructorArguments.Length < 1 || attribute.ConstructorArguments[0].Value is not string group || string.IsNullOrWhiteSpace(group))
                {
                    Report($"[{kinds[0]}(\"...\")] names the hit group the function belongs to, and the text is empty");
                }
            }
            var parameters = method.Parameters;
            bool carried = parameters.Length > 0 && parameters[0].RefKind == RefKind.Ref && IsPayload(parameters[0].Type);
            switch (kinds[0])
            {
                case "RayGeneration":
                    if (parameters.Length > 0) Report("a ray generation function takes nothing: DispatchRaysIndex() says which run of the grid it is");
                    break;
                case "Intersection":
                    if (parameters.Length > 0) Report("an intersection function takes nothing: the functions of a ray say what it is asked about (ObjectRayOrigin(), ObjectRayDirection(), PrimitiveIndex())");
                    break;
                case "Miss":
                    if (parameters.Length != 1 || !carried) Report("a miss function takes what the ray carries and nothing else: one struct marked [RayPayload] that is passed with 'ref'");
                    break;
                case "Callable":
                    if (parameters.Length != 1 || parameters[0].RefKind != RefKind.Ref || !IsOwnStruct(parameters[0].Type))
                    {
                        Report("a callable function takes one struct that is passed with 'ref', which the function that calls it gives it (CallShader), and nothing else");
                    }
                    break;
                default:
                    bool known = parameters.Length == 2 && parameters[1].RefKind == RefKind.In
                        && (IsOwnStruct(parameters[1].Type) || (InCS2X(parameters[1].Type) && parameters[1].Type.Name == "BuiltInTriangleIntersectionAttributes"));
                    if (!carried || !known)
                    {
                        Report($"{A(words)} takes what the ray carries (a struct marked [RayPayload] that is passed with 'ref') and then what is known of the hit (a struct that is passed with 'in': BuiltInTriangleIntersectionAttributes for triangles, or what the intersection function of the hit group reports), and nothing else");
                    }
                    break;
            }
        }

        /// <summary>
        /// The calls of the stages of ray tracing that have a rule of their own: a ray carries a
        /// struct marked [RayPayload], and IgnoreHit and AcceptHitAndEndSearch are called in an
        /// any hit function itself, which they end.
        /// </summary>
        private static void CheckRayCall(OperationAnalysisContext context, IInvocationOperation invocation)
        {
            IMethodSymbol target = invocation.TargetMethod;
            if (!IsShader(target.ContainingType) || !InCS2X(target.ContainingType)) return;
            if (target.Name == "TraceRay" && target.TypeArguments.Length == 1 && !IsPayload(target.TypeArguments[0]))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, invocation.Syntax.GetLocation(), target.Name,
                    $"a ray is traced that carries a '{target.TypeArguments[0].Name}'. What a ray carries is a struct marked [RayPayload]"));
            }
            if (target.Name is "CallShader" or "ReportHit" && target.TypeArguments.Length == 1 && !IsOwnStruct(target.TypeArguments[0]))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, invocation.Syntax.GetLocation(), target.Name, target.Name == "CallShader"
                    ? $"a callable function is given a '{target.TypeArguments[0].Name}'. What it is given is a struct of the shader"
                    : $"a hit is reported with a '{target.TypeArguments[0].Name}'. What is known of a hit is a struct of the shader"));
            }
            if (target.Name is not ("IgnoreHit" or "AcceptHitAndEndSearch")) return;
            if (context.ContainingSymbol is IMethodSymbol { MethodKind: not (MethodKind.LocalFunction or MethodKind.AnonymousFunction) } caller && IsOrOverrides(caller.OriginalDefinition, "AnyHit")) return;
            context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, invocation.Syntax.GetLocation(), target.Name,
                $"{target.Name} is called in an any hit function itself (a method marked [AnyHit]), which it ends, and in no function that one calls"));
        }

        /// <summary>True for a method that is marked with a stage, or overrides one that is: an override may leave the attributes to what it overrides.</summary>
        private static bool IsOrOverrides(IMethodSymbol method, string stage)
        {
            for (IMethodSymbol? each = method; each != null; each = each.OverriddenMethod)
            {
                if (Has(each, stage)) return true;
            }
            return false;
        }

        /// <summary>What a texel of a texture that is written is to a shader: four numbers, or one.</summary>
        private static bool IsTexel(ITypeSymbol type)
        {
            return type.SpecialType is SpecialType.System_Single or SpecialType.System_Int32 or SpecialType.System_UInt32
                || (InCS2X(type) && type.Name is "Float4" or "Int4" or "UInt4");
        }

        /// <summary>
        /// Whether a format of [Format] holds what a texel of the type is to a shader. The
        /// name of a format says it: "R32..." is one number and every other four, "...UInt"
        /// unsigned integers, "...Int" signed ones, and every other floats.
        /// </summary>
        private static bool FormatHolds(TypedConstant format, ITypeSymbol texel)
        {
            string? name = null;
            if (format.Type is INamedTypeSymbol { TypeKind: TypeKind.Enum } formats)
            {
                foreach (IFieldSymbol member in formats.GetMembers().OfType<IFieldSymbol>())
                {
                    if (member.HasConstantValue && Equals(member.ConstantValue, format.Value)) name = member.Name;
                }
            }
            if (name == null) return false;
            bool one = name.StartsWith("R32", System.StringComparison.Ordinal);
            string numbers = name.EndsWith("UInt", System.StringComparison.Ordinal) ? "UInt" : name.EndsWith("Int", System.StringComparison.Ordinal) ? "Int" : "Float";
            bool texelIsOne = texel.SpecialType != SpecialType.None;
            string texelNumbers = texel.SpecialType == SpecialType.System_UInt32 || texel.Name == "UInt4" ? "UInt" : texel.SpecialType == SpecialType.System_Int32 || texel.Name == "Int4" ? "Int" : "Float";
            return one == texelIsOne && numbers == texelNumbers;
        }

        /// <summary>A number, or a vector of the core library (Float3, Int2, Bool4).</summary>
        private static bool IsScalarOrVector(ITypeSymbol type)
        {
            if (type.SpecialType is SpecialType.System_Boolean or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single) return true;
            if (!InCS2X(type) || type.TypeKind != TypeKind.Struct) return false;
            string name = type.Name;
            foreach (string scalar in new[] { "Float", "UInt", "Int", "Bool" })
            {
                if (name.Length == scalar.Length + 1 && name.StartsWith(scalar, StringComparison.Ordinal) && name[name.Length - 1] is >= '2' and <= '4') return true;
            }
            return false;
        }

        /// <summary>A number, a vector or a matrix: what one constant is.</summary>
        private static bool IsValue(ITypeSymbol type)
        {
            if (IsScalarOrVector(type) || type.TypeKind == TypeKind.Enum) return true;
            if (type.SpecialType is SpecialType.System_Double or SpecialType.System_Int64 or SpecialType.System_UInt64) return true;
            return InCS2X(type) && type.TypeKind == TypeKind.Struct && type.Name.StartsWith("Float", StringComparison.Ordinal) && type.Name.Contains("x");
        }

        /// <summary>What an array can be made of: a value, or a struct of the program (not a texture, a sampler or another type of the core library).</summary>
        private static bool IsElement(ITypeSymbol type)
        {
            if (IsValue(type)) return true;
            return type.TypeKind == TypeKind.Struct && !InCS2X(type) && type.SpecialType == SpecialType.None
                && type is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
        }

        /// <summary>
        /// True where a struct holds <paramref name="target"/> through its fields. C# refuses a
        /// struct that has itself as a field and takes one that has an array of itself, since an
        /// array of C# is a reference. An array of HLSL is the elements themselves.
        /// </summary>
        private static bool Holds(ITypeSymbol type, ITypeSymbol target, HashSet<ITypeSymbol> seen)
        {
            while (type is IArrayTypeSymbol array) type = array.ElementType;
            if (SymbolEqualityComparer.Default.Equals(type, target)) return true;
            if (type.TypeKind != TypeKind.Struct || InCS2X(type) || type.SpecialType != SpecialType.None || !seen.Add(type)) return false;
            foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
            {
                if (!field.IsStatic && !field.IsConst && Holds(field.Type, target, seen)) return true;
            }
            return false;
        }

        // -----------------------------------------------------------------------------------------
        // Types
        // -----------------------------------------------------------------------------------------

        /// <summary>Reports a type that nothing in a shader can have. <paramref name="role"/> is what it is the type of.</summary>
        private void CheckType(Action<Diagnostic> report, ITypeSymbol? type, Location location, string role, bool arrayAllowed = false, bool resourceAllowed = false, bool streamAllowed = false)
        {
            if (type == null || type.TypeKind is TypeKind.TypeParameter or TypeKind.Error) return;
            string name = type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);

            switch (type.SpecialType)
            {
                case SpecialType.System_Void:
                case SpecialType.System_Boolean:
                case SpecialType.System_Int32:
                case SpecialType.System_Single:
                    return;
                case SpecialType.System_UInt32:
                    if (!_version.IsAtLeast(4, 0)) report(Diagnostic.Create(Rules.ShaderVersion, location, "'uint'", "4.0", _version.ToString(), " (before it HLSL has no unsigned integer)"));
                    return;
                case SpecialType.System_Double:
                    if (!_version.IsAtLeast(5, 0)) report(Diagnostic.Create(Rules.ShaderVersion, location, "'double'", "5.0", _version.ToString(), ""));
                    return;
                case SpecialType.System_Int64:
                case SpecialType.System_UInt64:
                    // int64_t and uint64_t: dxc has them, and fxc has no version that does.
                    if (!_version.IsAtLeast(6, 0)) report(Diagnostic.Create(Rules.ShaderVersion, location, $"'{name}'", "6.0", _version.ToString(), " (before it the integers of HLSL are int and uint, of 32 bits)"));
                    return;
                case SpecialType.System_Byte:
                case SpecialType.System_SByte:
                case SpecialType.System_Int16:
                case SpecialType.System_UInt16:
                    report(Diagnostic.Create(Rules.ShaderType, location, name, "HLSL has no integer smaller than 32 bits; use int or uint"));
                    return;
                case SpecialType.System_Char:
                case SpecialType.System_String:
                    report(Diagnostic.Create(Rules.ShaderType, location, name, "HLSL has no text"));
                    return;
                case SpecialType.System_Object:
                    report(Diagnostic.Create(Rules.ClassValue, location, name, role));
                    return;
                case SpecialType.System_Decimal:
                case SpecialType.System_IntPtr:
                case SpecialType.System_UIntPtr:
                    report(Diagnostic.Create(Rules.ShaderType, location, name, "a shader has bool, int, uint, float, the vectors and matrices of CS2X, enums and structs of those"));
                    return;
            }

            switch (type.TypeKind)
            {
                case TypeKind.Array:
                    if (!arrayAllowed)
                    {
                        report(Diagnostic.Create(Rules.ShaderType, location, name, $"an array cannot be the type of a {role}: HLSL has no array without a length, so an array is a local made where it is declared ('float[] w = new float[3];'), or a field of a shader or of a struct with [ArrayLength(n)]"));
                    }
                    else if (!IsElement(((IArrayTypeSymbol)type).ElementType) || ((IArrayTypeSymbol)type).Rank != 1)
                    {
                        report(Diagnostic.Create(Rules.ShaderType, location, name, "an array of a shader has one dimension and is an array of numbers, vectors, matrices or structs of those"));
                    }
                    else
                    {
                        CheckType(report, ((IArrayTypeSymbol)type).ElementType, location, role);
                    }
                    return;
                case TypeKind.Class:
                    report(Diagnostic.Create(Rules.ClassValue, location, name, role));
                    return;
                case TypeKind.Delegate:
                    report(Diagnostic.Create(Rules.ShaderFeature, location, "A delegate", "HLSL has no value that is a function"));
                    return;
                case TypeKind.Pointer:
                case TypeKind.Dynamic:
                case TypeKind.Interface:
                    // The rules every target has report these.
                    return;
                case TypeKind.Enum:
                    return;
            }

            if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T })
            {
                report(Diagnostic.Create(Rules.ShaderType, location, name, "HLSL has no value that may be missing"));
                return;
            }
            if (IsStream(type))
            {
                if (!streamAllowed)
                {
                    report(Diagnostic.Create(Rules.ShaderMember, location, name, $"what a geometry function writes its vertices to cannot be the type of a {role}: it is a parameter of the geometry function, a method marked [Geometry], and nothing else"));
                    return;
                }
                if (type is INamedTypeSymbol { TypeArguments.Length: 1 } stream && stream.TypeArguments[0] is { TypeKind: not (TypeKind.TypeParameter or TypeKind.Error) } vertex
                    && !(vertex.TypeKind == TypeKind.Struct && Has(vertex, "VertexOutPixelIn")))
                {
                    report(Diagnostic.Create(Rules.ShaderType, location, vertex.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                        "a vertex a geometry function writes is what the pixel function reads: a struct marked [VertexOutPixelIn]"));
                }
                Requires(report, type, location, $"'{name}'");
                return;
            }
            if (IsNodeInput(type) || IsNodeOutput(type))
            {
                report(Diagnostic.Create(Rules.ShaderMember, location, name, $"{(IsNodeInput(type) ? "what a node of a work graph is sent" : "a node a node sends records to")} cannot be the type of a {role}: it is a parameter of a node, a method marked [Node], and nothing else"));
                return;
            }
            if (IsNodeRecords(type))
            {
                if (role != "local")
                {
                    report(Diagnostic.Create(Rules.ShaderMember, location, name, $"the records a node sends cannot be the type of a {role}: they are a local of the node that sends them, and nothing else"));
                    return;
                }
                Requires(report, type.OriginalDefinition, location, $"'{type.Name}'");
                return;
            }
            if (IsRayQuery(type) && role != "local")
            {
                report(Diagnostic.Create(Rules.ShaderMember, location, name, $"a ray query cannot be the type of a {role}: it is a local of the function that traces the ray, and nothing else"));
                return;
            }
            if (IsResource(type) && !resourceAllowed)
            {
                report(Diagnostic.Create(Rules.ShaderMember, location, name, $"a texture, a sampler, a buffer or a scene cannot be the type of a {role}: it is what a program gives the shader, so it is a field of the shader and nothing else"));
                return;
            }
            if (type is INamedTypeSymbol { TypeArguments.Length: 1 } generic && (IsBuffer(type) || IsWrittenTexture(type)))
            {
                // What a buffer or a texture that is written is made of.
                ITypeSymbol element = generic.TypeArguments[0];
                string elementName = element.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
                if (element.TypeKind is TypeKind.TypeParameter or TypeKind.Error)
                {
                }
                else if (IsWrittenTexture(type) && !IsTexel(element))
                {
                    report(Diagnostic.Create(Rules.ShaderType, location, elementName, "a texel of a texture that is written is Float4, Int4 or UInt4, or float, int or uint for a texture of one number"));
                }
                else if (IsBuffer(type) && !IsElement(element))
                {
                    report(Diagnostic.Create(Rules.ShaderType, location, elementName, "an element of a buffer is a number, a vector, a matrix or a struct of those"));
                }
                else
                {
                    CheckType(report, element, location, role);
                }
            }
            Requires(report, type, location, $"'{name}'");
        }

        public void Type(SymbolAnalysisContext context)
        {
            var type = (INamedTypeSymbol)context.Symbol;
            if (type.IsImplicitlyDeclared || type.Locations.Length == 0) return;
            Location location = type.Locations[0];

            if (Has(type, "ShaderEmit") && (!IsShader(type) || type.IsAbstract))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, type.Name,
                    type.IsAbstract ? "an abstract class cannot be marked [ShaderEmit]: a shader that is written out has every function it calls" : "only a class that derives from CS2X.Shader can be marked [ShaderEmit]"));
            }

            switch (type.TypeKind)
            {
                case TypeKind.Class:
                    if (type.IsStatic || IsAttribute(type)) return;
                    if (!IsShader(type))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderClass, location, type.Name));
                        return;
                    }
                    if (type.IsGenericType)
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, type.Name, "a shader cannot be generic: it is written out as one program"));
                    }
                    if (Has(type, "ShaderEmit") && !type.IsAbstract) CheckStages(context, type, location);
                    break;
                case TypeKind.Struct:
                    CheckStageStruct(context, type);
                    break;
                case TypeKind.Delegate:
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderFeature, location, "A delegate", "HLSL has no value that is a function"));
                    break;
                case TypeKind.Enum:
                    if (type.EnumUnderlyingType is { SpecialType: not (SpecialType.System_Int32 or SpecialType.System_UInt32) } underlying)
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderType, location, underlying.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                            $"an enum is an int or a uint in HLSL, so '{type.Name}' cannot have another type under it"));
                    }
                    else if (type.EnumUnderlyingType?.SpecialType == SpecialType.System_UInt32)
                    {
                        CheckType(context.ReportDiagnostic, type.EnumUnderlyingType, location, "enum");
                    }
                    break;
            }
        }

        /// <summary>
        /// A shader that is written out has a vertex function or a pixel function, or a compute
        /// function and nothing else, and one of a kind at most.
        /// </summary>
        private static void CheckStages(SymbolAnalysisContext context, INamedTypeSymbol type, Location location)
        {
            var marked = new HashSet<string>(StringComparer.Ordinal);
            foreach (string stage in new[] { "Vertex", "Pixel", "Compute", "Geometry", "Hull", "PatchConstant", "Domain", "Mesh", "Amplification" })
            {
                var found = new List<IMethodSymbol>();
                for (INamedTypeSymbol? each = type; each != null; each = each.BaseType)
                {
                    foreach (IMethodSymbol method in each.GetMembers().OfType<IMethodSymbol>())
                    {
                        if (!Has(method, stage)) continue;

                        // A method and what it overrides are one function.
                        IMethodSymbol first = method;
                        while (first.OverriddenMethod != null) first = first.OverriddenMethod;
                        if (!found.Any(other => SymbolEqualityComparer.Default.Equals(other, first))) found.Add(first);
                    }
                }
                if (found.Count > 0) marked.Add(stage);
                if (found.Count > 1)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        $"the shader has more than one method marked [{stage}] ({string.Join(", ", found.Select(method => method.Name))}); a shader has one {(stage == "PatchConstant" ? "patch constant" : stage.ToLowerInvariant())} function"));
                }
            }

            // The stages of ray tracing: a shader has several functions of a kind, and no function of another stage beside them.
            var rays = new List<(string Kind, IMethodSymbol Method)>();
            for (INamedTypeSymbol? each = type; each != null; each = each.BaseType)
            {
                foreach (IMethodSymbol method in each.GetMembers().OfType<IMethodSymbol>())
                {
                    IMethodSymbol first = method;
                    while (first.OverriddenMethod != null) first = first.OverriddenMethod;
                    foreach ((string attribute, _) in RayStages)
                    {
                        if (Has(method, attribute) && !rays.Any(other => other.Kind == attribute && SymbolEqualityComparer.Default.Equals(other.Method, first))) rays.Add((attribute, first));
                    }
                }
            }
            // A work graph: a shader has several nodes, and no function of another stage beside them.
            bool hasNodes = false;
            for (INamedTypeSymbol? each = type; each != null && !hasNodes; each = each.BaseType) hasNodes = each.GetMembers().OfType<IMethodSymbol>().Any(method => Has(method, "Node"));
            if (hasNodes)
            {
                if (marked.Count > 0 || rays.Count > 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        "the shader has a node of a work graph and the function of another stage. A work graph is a pipeline by itself: write its nodes in a shader of their own"));
                }
                return;
            }
            if (rays.Count > 0)
            {
                if (marked.Count > 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        "the shader has a function of a stage of ray tracing and the function of another stage. The stages of ray tracing are a pipeline by themselves: write them in a shader of their own"));
                }
                if (!rays.Any(each => each.Kind == "RayGeneration"))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        "the shader has functions of the stages of ray tracing and no ray generation function. Rays start in a ray generation function: write one in the shader too ([RayGeneration])"));
                }
                foreach (var group in rays.Where(each => each.Kind is "Intersection" or "AnyHit" or "ClosestHit")
                    .GroupBy(each => (each.Kind, Group: Attribute(each.Method, each.Kind)?.ConstructorArguments.FirstOrDefault().Value as string ?? "")).Where(each => each.Count() > 1))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        $"the hit group '{group.Key.Group}' has more than one {RayStages.First(stage => stage.Attribute == group.Key.Kind).Words} ({string.Join(", ", group.Select(each => each.Method.Name))}); a hit group has one function of a kind"));
                }
                return;
            }

            if (marked.Count == 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                    "the shader is marked [ShaderEmit] and has no method marked [Vertex], [Pixel], [Compute] or [Mesh] and no function of a stage of ray tracing, so there is nothing to write"));
            }
            if (marked.Contains("Amplification") && !marked.Contains("Mesh"))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                    "the shader has an amplification function and no mesh function. An amplification function says how many groups of the mesh function of its shader run: write that function in the shader too ([Mesh])"));
            }
            if (marked.Contains("Mesh") && marked.Any(stage => stage is not ("Mesh" or "Amplification" or "Pixel")))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                    "the shader has a mesh function and the function of another stage. A mesh function stands in place of everything in front of the pixel function: a shader with one has an amplification function and a pixel function beside it, and nothing else"));
            }
            if (marked.Contains("Geometry") && !marked.Contains("Vertex") && !marked.Contains("Compute"))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                    "the shader has a geometry function and no vertex function. A geometry function reads the vertices the vertex function of its shader returns: write that function in the shader too"));
            }
            bool tessellates = marked.Contains("Hull") || marked.Contains("PatchConstant") || marked.Contains("Domain");
            if (tessellates && !marked.Contains("Compute"))
            {
                var missing = new List<string>();
                if (!marked.Contains("Hull")) missing.Add("no hull function ([Hull])");
                if (!marked.Contains("PatchConstant")) missing.Add("no patch constant function ([PatchConstant])");
                if (!marked.Contains("Domain")) missing.Add("no domain function ([Domain])");
                if (missing.Count > 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        $"the shader has {string.Join(" and ", missing)}. A shader that tessellates has the three together: the hull function returns the control points of a patch, the patch constant function its tessellation factors, and the domain function the vertices"));
                }
                if (!marked.Contains("Vertex"))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                        "the shader tessellates and has no vertex function. A hull function reads the control points the vertex function of its shader returns: write that function in the shader too"));
                }
            }
            if (marked.Contains("Compute") && marked.Count > 1)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, type.Name,
                    "the shader has a compute function and a vertex or a pixel function. A compute function draws nothing and is a pipeline by itself: write it in a shader of its own"));
            }
        }

        // ---- Tessellation: the hull function, the patch constant function and the domain function ----

        /// <summary>The most control points a patch has: what every graphics API takes.</summary>
        private const int MostControlPoints = 32;

        /// <summary>The control points a function of the tessellation stages reads: an array, passed by value, that says how many they are.</summary>
        private static void CheckControlPoints(SymbolAnalysisContext context, IParameterSymbol parameter, IArrayTypeSymbol array, Location at, string reader, string source)
        {
            void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

            if (parameter.RefKind != RefKind.None || array.Rank != 1 || array.ElementType.TypeKind != TypeKind.Struct || !Has(array.ElementType, "VertexOutPixelIn"))
            {
                ReportParameter($"the control points a {reader} reads are an array, passed by value, of what the {source} returns: a struct marked [VertexOutPixelIn]");
            }
            if (Attribute(parameter, "ArrayLength") is not { ConstructorArguments.Length: 1 } length || length.ConstructorArguments[0].Value is not int n || n < 1 || n > MostControlPoints)
            {
                ReportParameter($"the array of the control points says how many a patch has, by its length: [ArrayLength(n)], with n 1 at least and {MostControlPoints} at most");
            }
        }

        /// <summary>
        /// A hull function returns one control point, says how its patch is tessellated, and
        /// takes the control points of the patch as the vertex function returned them and,
        /// where it wants them, the number of the control point it returns and of the patch.
        /// </summary>
        private void CheckHull(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Hull")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A hull function ([Hull])");
            if (method.ReturnType.TypeKind != TypeKind.Struct || !Has(method.ReturnType, "VertexOutPixelIn"))
            {
                Report("a hull function returns one control point of its patch, which the domain function reads: a struct marked [VertexOutPixelIn]");
            }

            object? partitioning = null;
            object? topology = null;
            object? points = null;
            foreach (KeyValuePair<string, TypedConstant> argument in attribute.NamedArguments)
            {
                if (argument.Key == "Partitioning") partitioning = argument.Value.Value;
                if (argument.Key == "OutputTopology") topology = argument.Value.Value;
                if (argument.Key == "OutputControlPoints") points = argument.Value.Value;
            }
            if (partitioning is not int divided || divided < 1 || divided > 4)
            {
                Report("a hull function says how the edges of its patch are divided: [Hull(Partitioning = Partitioning.Integer, ...)], or FractionalEven, FractionalOdd or Pow2");
            }
            if (topology is not int made || made < 1 || made > 4)
            {
                Report("a hull function says what its patch is tessellated into: [Hull(OutputTopology = OutputTopology.TriangleCW, ...)], or TriangleCCW, Line or Point");
            }
            if (points is not int count)
            {
                Report("a hull function says the control points its patch has when it leaves the function: [Hull(OutputControlPoints = n, ...)]");
            }
            else if (count < 1 || count > MostControlPoints)
            {
                Report($"[Hull(OutputControlPoints = {count})] is not a number of control points a patch can have: it is 1 at least and {MostControlPoints} at most");
            }

            int patches = 0;
            int ids = 0;
            int numbers = 0;
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (parameter.Type is IArrayTypeSymbol array)
                {
                    patches++;
                    CheckControlPoints(context, parameter, array, at, "hull function", "vertex function");
                }
                else if (Has(parameter, "OutputControlPointId"))
                {
                    ids++;
                    if (parameter.RefKind != RefKind.None || parameter.Type.SpecialType != SpecialType.System_UInt32) ReportParameter("[OutputControlPointId] is for a uint that is passed by value");
                }
                else if (Has(parameter, "PrimitiveId"))
                {
                    numbers++;
                    if (parameter.RefKind != RefKind.None || parameter.Type.SpecialType != SpecialType.System_UInt32) ReportParameter("[PrimitiveId] is for a uint that is passed by value");
                }
                else
                {
                    ReportParameter("a parameter of a hull function is the control points it reads (an array with [ArrayLength]), a uint marked [OutputControlPointId] or a uint marked [PrimitiveId]");
                }
            }
            if (patches != 1) Report("a hull function reads the control points of one patch: one parameter that is an array of what the vertex function returns, with [ArrayLength]");
            if (ids > 1) Report("more than one parameter of the function is [OutputControlPointId]");
            if (numbers > 1) Report("more than one parameter of the function is [PrimitiveId]");
        }

        /// <summary>
        /// A patch constant function returns what is one for the whole patch and takes, where
        /// it wants them, the control points of the patch and its number.
        /// </summary>
        private void CheckPatchConstant(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "PatchConstant")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A patch constant function ([PatchConstant])");
            if (method.ReturnType.TypeKind != TypeKind.Struct || !Has(method.ReturnType, "PatchConstant"))
            {
                Report("a patch constant function returns what is one for the whole patch, the tessellation factors first of all: a struct marked [PatchConstant]");
            }

            int patches = 0;
            int numbers = 0;
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (parameter.Type is IArrayTypeSymbol array)
                {
                    patches++;
                    CheckControlPoints(context, parameter, array, at, "patch constant function", "vertex function");
                }
                else if (Has(parameter, "PrimitiveId"))
                {
                    numbers++;
                    if (parameter.RefKind != RefKind.None || parameter.Type.SpecialType != SpecialType.System_UInt32) ReportParameter("[PrimitiveId] is for a uint that is passed by value");
                }
                else
                {
                    ReportParameter("a parameter of a patch constant function is the control points it reads (an array with [ArrayLength]) or a uint marked [PrimitiveId]");
                }
            }
            if (patches > 1) Report("a patch constant function reads the control points of one patch: one parameter that is an array of what the vertex function returns, with [ArrayLength]");
            if (numbers > 1) Report("more than one parameter of the function is [PrimitiveId]");
        }

        /// <summary>
        /// A domain function returns a vertex, says the shape of its patch, and takes, where it
        /// wants them, the place of the vertex in the patch, the control points the hull
        /// function returned, what the patch constant function returned and the number of the patch.
        /// </summary>
        private void CheckDomain(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Domain")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A domain function ([Domain])");
            if (method.ReturnType.TypeKind != TypeKind.Struct || !Has(method.ReturnType, "VertexOutPixelIn"))
            {
                Report("a domain function returns the vertex, as a vertex function does: a struct marked [VertexOutPixelIn], which the pixel function reads");
            }
            int domain = attribute.ConstructorArguments.Length == 1 && attribute.ConstructorArguments[0].Value is int shape ? shape : 0;
            if (domain < 1 || domain > 3) Report("a domain function says the shape of its patch: [Domain(PatchDomain.Triangle)], or Quad or Isoline");

            int patches = 0;
            int places = 0;
            int constants = 0;
            int numbers = 0;
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (parameter.Type is IArrayTypeSymbol array)
                {
                    patches++;
                    CheckControlPoints(context, parameter, array, at, "domain function", "hull function");
                }
                else if (Has(parameter, "DomainLocation"))
                {
                    places++;
                    string wanted = domain == 1 ? "Float3" : "Float2";
                    if (domain != 0 && (parameter.RefKind != RefKind.None || !InCS2X(parameter.Type) || parameter.Type.Name != wanted))
                    {
                        ReportParameter("[DomainLocation] is where in the patch the vertex is: a Float3 in a triangle (the weights of its three corners) and a Float2 in a quad or an isoline, passed by value");
                    }
                }
                else if (Has(parameter, "PrimitiveId"))
                {
                    numbers++;
                    if (parameter.RefKind != RefKind.None || parameter.Type.SpecialType != SpecialType.System_UInt32) ReportParameter("[PrimitiveId] is for a uint that is passed by value");
                }
                else if (parameter.Type.TypeKind == TypeKind.Struct && Has(parameter.Type, "PatchConstant"))
                {
                    constants++;
                    if (parameter.RefKind != RefKind.None) ReportParameter("what the patch constant function returned is passed by value");
                }
                else
                {
                    ReportParameter("a parameter of a domain function is where in the patch the vertex is ([DomainLocation]), the control points of the patch (an array with [ArrayLength]), what the patch constant function returned (a struct marked [PatchConstant]) or a uint marked [PrimitiveId]");
                }
            }
            if (patches > 1) Report("a domain function reads the control points of one patch: one parameter that is an array of what the hull function returns, with [ArrayLength]");
            if (places > 1) Report("more than one parameter of the function is [DomainLocation]");
            if (constants > 1) Report("more than one parameter of the function is what the patch constant function returned");
            if (numbers > 1) Report("more than one parameter of the function is [PrimitiveId]");
        }

        /// <summary>
        /// A struct marked [PatchConstant] is what a patch constant function returns: the
        /// tessellation factors of the edges, those of the inside where the patch has an
        /// inside, and values with a semantic.
        /// </summary>
        private static void CheckPatchConstantStruct(SymbolAnalysisContext context, INamedTypeSymbol type)
        {
            if (Has(type, "VertexIn") || Has(type, "VertexOutPixelIn") || Has(type, "PixelOut"))
            {
                if (type.Locations.Length > 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, type.Locations[0], type.Name,
                        "a struct marked [PatchConstant] is what is one for a whole patch, and no vertex and no pixel: it is not marked [VertexIn], [VertexOutPixelIn] or [PixelOut] as well"));
                }
                return;
            }

            int edges = 0;
            int insides = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
            {
                if (field.IsStatic || field.IsConst) continue;
                ISymbol declared = field.AssociatedSymbol ?? field;
                if (declared.Locations.Length == 0) continue;
                Location location = declared.Locations[0];
                void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, problem));

                bool ofEdges = Has(declared, "TessFactor");
                bool ofInside = Has(declared, "InsideTessFactor");
                var semantics = new List<AttributeData>();
                foreach (string name in Semantics)
                {
                    if (Attribute(declared, name) is { } attribute) semantics.Add(attribute);
                }
                int length = Attribute(declared, "ArrayLength") is { ConstructorArguments.Length: 1 } sized && sized.ConstructorArguments[0].Value is int n ? n : 0;
                bool floats = field.Type is IArrayTypeSymbol { Rank: 1, ElementType.SpecialType: SpecialType.System_Single };

                if (ofEdges || ofInside)
                {
                    if (ofEdges && ofInside)
                    {
                        Report("the field is the tessellation factors of the edges of the patch or those of its inside, not both");
                        continue;
                    }
                    if (semantics.Count > 0) Report($"the field is the tessellation factors of the patch, which is what [{(ofEdges ? "TessFactor" : "InsideTessFactor")}] says: it has no other semantic");
                    if (ofEdges)
                    {
                        edges++;
                        if (!floats || length < 2 || length > 4)
                        {
                            Report("[TessFactor] is the tessellation factors of the edges of a patch: an array of float with [ArrayLength(3)] for a triangle, 4 for a quad and 2 for an isoline");
                        }
                    }
                    else
                    {
                        insides++;
                        if (field.Type.SpecialType != SpecialType.System_Single && !(floats && length == 2))
                        {
                            Report("[InsideTessFactor] is the tessellation factors of the inside of a patch: a float for a triangle, and an array of float with [ArrayLength(2)] for a quad");
                        }
                    }
                    continue;
                }

                if (!IsScalarOrVector(field.Type))
                {
                    Report("a field of a struct marked [PatchConstant] that is no tessellation factor is a number or a vector (float, Float4, Int2), not '" + field.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat) + "'");
                }
                if (semantics.Count == 0)
                {
                    Report("the field does not say what it is: a field of a struct marked [PatchConstant] is the tessellation factors ([TessFactor], [InsideTessFactor]) or has a semantic, such as [TexCoord(0)], [Color] or [Semantic(\"NAME\")]");
                    continue;
                }
                if (semantics.Count > 1)
                {
                    Report("the field has more than one semantic; it is one thing");
                    continue;
                }
                AttributeData semantic = semantics[0];
                string kind = semantic.AttributeClass!.Name.Substring(0, semantic.AttributeClass.Name.Length - "Attribute".Length);
                if (kind is "Target" or "Depth")
                {
                    Report($"[{kind}] is what a pixel function writes: it is for a field of a struct marked [PixelOut]");
                }
                else if (kind == "Position")
                {
                    Report("[Position] is the position of a vertex, and a field of a struct marked [PatchConstant] is one value for a whole patch: give it another semantic, such as [TexCoord(0)]");
                }
                string key = kind + "/" + string.Join("/", semantic.ConstructorArguments.Select(argument => argument.Value?.ToString() ?? ""));
                if (kind != "Semantic" && semantic.ConstructorArguments.Length == 0) key = kind + "/0";
                if (!seen.Add(key)) Report($"another field of '{type.Name}' has the same semantic; give one of them another index, such as [{kind}(1)]");
            }
            if (type.Locations.Length == 0) return;
            if (edges != 1)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, type.Locations[0], type.Name,
                    "a struct marked [PatchConstant] has the tessellation factors of the edges of its patch: one field marked [TessFactor], an array of float with [ArrayLength]"));
            }
            if (insides > 1)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, type.Locations[0], type.Name,
                    "more than one field of the struct is marked [InsideTessFactor]: a patch has the factors of its inside once"));
            }
        }

        /// <summary>The attributes that say which number of a thread a parameter of a compute function is.</summary>
        private static readonly string[] ThreadValues = { "DispatchThreadId", "GroupThreadId", "GroupId", "GroupIndex" };

        /// <summary>The most threads a group of a compute function has in the first two directions and in all, and in the third direction: what no graphics API goes beyond.</summary>
        private const int MostThreads = 1024;

        private const int MostThreadsDeep = 64;

        /// <summary>
        /// A compute function returns nothing, its group has threads the graphics APIs have,
        /// and each of its parameters is one number a thread is told, once.
        /// </summary>
        private void CheckCompute(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Compute")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A compute function ([Compute])");
            if (!method.ReturnsVoid) Report("a compute function returns nothing: what it computes it writes to a buffer or a texture of the shader");

            if (attribute.ConstructorArguments.Length == 3 && attribute.ConstructorArguments.All(argument => argument.Value is int))
            {
                int x = (int)attribute.ConstructorArguments[0].Value!;
                int y = (int)attribute.ConstructorArguments[1].Value!;
                int z = (int)attribute.ConstructorArguments[2].Value!;
                if (x < 1 || y < 1 || z < 1)
                {
                    Report($"[Compute({x}, {y}, {z})] names a group without threads: the three numbers are the threads of a group in each direction, 1 at least, as in [Compute(8, 8, 1)]");
                }
                else if (x > MostThreads || y > MostThreads || z > MostThreadsDeep || (long)x * y * z > MostThreads)
                {
                    Report($"[Compute({x}, {y}, {z})] is a group of {(long)x * y * z} threads. No graphics API has a group of more than {MostThreads} threads, of more than {MostThreads} in one of the first two directions, or of more than {MostThreadsDeep} in the third");
                }
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                string[] kinds = ThreadValues.Where(value => Has(parameter, value)).ToArray();
                if (kinds.Length != 1)
                {
                    ReportParameter("a parameter of a compute function is one of the numbers a thread is told: mark it [DispatchThreadId], [GroupThreadId], [GroupId] or [GroupIndex], and with one of them");
                    continue;
                }
                string kind = kinds[0];
                bool isNumber = kind == "GroupIndex";
                bool right = parameter.RefKind == RefKind.None
                    && (isNumber ? parameter.Type.SpecialType == SpecialType.System_UInt32 : InCS2X(parameter.Type) && parameter.Type.Name == "UInt3");
                if (!right) ReportParameter(isNumber ? "[GroupIndex] is for a uint that is passed by value" : $"[{kind}] is for a UInt3 that is passed by value");
                if (!seen.Add(kind)) ReportParameter($"another parameter of the function is [{kind}] already");
            }
        }

        /// <summary>How many vertices the primitive has that a geometry function reads, which the length of its array says: a point, a line, a triangle, a line with the two points beside it, a triangle with the three points beside it.</summary>
        private static readonly int[] PrimitiveVertices = { 1, 2, 3, 4, 6 };

        /// <summary>The most vertices one run of a geometry function appends: no graphics API takes more numbers than this from one run, and a vertex is one number at least.</summary>
        private const int MostVertices = 1024;

        /// <summary>
        /// A geometry function returns nothing, says the most vertices one run appends, and
        /// takes the vertices of one primitive, the stream it writes to and, where it wants it,
        /// the number of the primitive.
        /// </summary>
        private void CheckGeometry(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Geometry")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A geometry function ([Geometry])");
            if (!method.ReturnsVoid) Report("a geometry function returns nothing: the vertices it makes it appends to its stream");

            object? most = null;
            foreach (KeyValuePair<string, TypedConstant> argument in attribute.NamedArguments)
            {
                if (argument.Key == "MaxVertexCount") most = argument.Value.Value;
            }
            if (most is not int count)
            {
                Report("a geometry function says the most vertices one run of it appends: [Geometry(MaxVertexCount = n)]");
            }
            else if (count < 1 || count > MostVertices)
            {
                Report($"[Geometry(MaxVertexCount = {count})] is not a number of vertices a run can append: it is 1 at least and {MostVertices} at most, which is more than any graphics API takes from one run of a function that writes more than a position");
            }

            int vertices = 0;
            int streams = 0;
            int numbers = 0;
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (parameter.Type is IArrayTypeSymbol array)
                {
                    vertices++;
                    if (parameter.RefKind != RefKind.None || array.Rank != 1 || array.ElementType.TypeKind != TypeKind.Struct || !Has(array.ElementType, "VertexOutPixelIn"))
                    {
                        ReportParameter("the vertices a geometry function reads are an array, passed by value, of what the vertex function returns: a struct marked [VertexOutPixelIn]");
                    }
                    if (Attribute(parameter, "ArrayLength") is not { ConstructorArguments.Length: 1 } length || length.ConstructorArguments[0].Value is not int n || System.Array.IndexOf(PrimitiveVertices, n) < 0)
                    {
                        ReportParameter("the array of the vertices says which primitive the geometry function reads, by its length: [ArrayLength(1)] is a point, 2 a line, 3 a triangle, 4 a line with the two points beside it and 6 a triangle with the three points beside it");
                    }
                }
                else if (IsStream(parameter.Type))
                {
                    streams++;
                    if (parameter.RefKind != RefKind.None) ReportParameter("what a geometry function writes its vertices to is passed by value");
                    CheckType(context.ReportDiagnostic, parameter.Type, at, "parameter", streamAllowed: true);
                }
                else if (Has(parameter, "PrimitiveId"))
                {
                    numbers++;
                    if (parameter.RefKind != RefKind.None || parameter.Type.SpecialType != SpecialType.System_UInt32) ReportParameter("[PrimitiveId] is for a uint that is passed by value");
                }
                else
                {
                    ReportParameter("a parameter of a geometry function is the vertices it reads (an array with [ArrayLength]), what it writes to (a PointStream, a LineStream or a TriangleStream) or a uint marked [PrimitiveId]");
                }
            }
            if (vertices != 1) Report("a geometry function reads the vertices of one primitive: one parameter that is an array of what the vertex function returns, with [ArrayLength]");
            if (streams != 1) Report("a geometry function writes to one stream: one parameter that is a PointStream, a LineStream or a TriangleStream");
            if (numbers > 1) Report("more than one parameter of the function is [PrimitiveId]");
        }

        private void CheckStageStruct(SymbolAnalysisContext context, INamedTypeSymbol type)
        {
            if (Has(type, "RayPayload") && type.Locations.Length > 0 && Attribute(type, "RayPayload")!.AttributeClass is { } carried)
            {
                Requires(context.ReportDiagnostic, carried, type.Locations[0], "What a ray carries ([RayPayload])");
            }
            if (Has(type, "PerPrimitive"))
            {
                CheckPerPrimitiveStruct(context, type);
                return;
            }
            if (Has(type, "PatchConstant"))
            {
                CheckPatchConstantStruct(context, type);
                return;
            }
            foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
            {
                // The tessellation factors are fields of what the patch constant function returns.
                ISymbol declared = field.AssociatedSymbol ?? field;
                if (declared.Locations.Length == 0) continue;
                foreach (string factor in new[] { "TessFactor", "InsideTessFactor" })
                {
                    if (!Has(declared, factor)) continue;
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, declared.Locations[0], declared.Name,
                        $"[{factor}] is for a field of what a patch constant function returns: a struct marked [PatchConstant]"));
                }
            }

            bool vertexIn = Has(type, "VertexIn");
            bool interstage = Has(type, "VertexOutPixelIn");
            bool pixelOut = Has(type, "PixelOut");
            if (!vertexIn && !interstage && !pixelOut) return;

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
            {
                if (field.IsStatic || field.IsConst) continue;
                ISymbol declared = field.AssociatedSymbol ?? field;
                if (declared.Locations.Length == 0) continue;
                Location location = declared.Locations[0];

                if (!IsScalarOrVector(field.Type))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name,
                        "a field of a struct a stage reads or writes is a number or a vector (float, Float4, Int2), not '" + field.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat) + "'"));
                }

                var semantics = new List<AttributeData>();
                foreach (string name in Semantics)
                {
                    if (Attribute(declared, name) is { } attribute) semantics.Add(attribute);
                }
                if (semantics.Count == 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name,
                        "the field does not say what it is: a field of a struct a stage reads or writes has a semantic, such as [Position], [Normal], [TexCoord(0)], [Color], [Target] or [Semantic(\"NAME\")]"));
                    continue;
                }
                if (semantics.Count > 1)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, "the field has more than one semantic; it is one thing"));
                    continue;
                }

                AttributeData semantic = semantics[0];
                string kind = semantic.AttributeClass!.Name.Substring(0, semantic.AttributeClass.Name.Length - "Attribute".Length);
                bool output = kind is "Target" or "Depth";
                if (output && !pixelOut)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, $"[{kind}] is what a pixel function writes: it is for a field of a struct marked [PixelOut]"));
                }
                else if (!output && pixelOut && !vertexIn && !interstage)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, $"a struct marked [PixelOut] is what a pixel function writes: its fields are [Target] and [Depth], not [{kind}]"));
                }

                string key = kind + "/" + string.Join("/", semantic.ConstructorArguments.Select(argument => argument.Value?.ToString() ?? ""));
                if (kind != "Semantic" && semantic.ConstructorArguments.Length == 0) key = kind + "/0";
                if (!seen.Add(key))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, $"another field of '{type.Name}' has the same semantic; give one of them another index, such as [{kind}(1)]"));
                }

                if (Has(declared, "Stream") && !vertexIn)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declared.Name, "[Stream] names the vertex buffer a field is read from: it is for a field of a struct marked [VertexIn]"));
                }
            }
        }

        // -----------------------------------------------------------------------------------------
        // Members
        // -----------------------------------------------------------------------------------------

        public void Field(SymbolAnalysisContext context)
        {
            var field = (IFieldSymbol)context.Symbol;
            if (field.ContainingType.TypeKind == TypeKind.Enum) return;
            ISymbol declared = field.AssociatedSymbol ?? field;
            if (declared.Locations.Length == 0 || (field.IsImplicitlyDeclared && field.AssociatedSymbol == null)) return;
            Location location = declared.Locations[0];

            bool ofShader = IsShader(field.ContainingType) && !field.IsStatic && !field.IsConst;
            bool ofStruct = field.ContainingType.TypeKind == TypeKind.Struct && !field.IsStatic && !field.IsConst;
            bool isArray = field.Type.TypeKind == TypeKind.Array;
            AttributeData? length = Attribute(declared, "ArrayLength");

            if (isArray && (ofShader || ofStruct))
            {
                if (length == null || length.ConstructorArguments.Length != 1 || length.ConstructorArguments[0].Value is not int count || count <= 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                        "an array needs its length: HLSL has no array without one. Write [ArrayLength(n)] on the field, with n greater than 0"));
                }
            }
            else if (length != null)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name, "[ArrayLength] is for a field that is an array"));
            }

            if (isArray && (ofShader || ofStruct) && ((IArrayTypeSymbol)field.Type).ElementType is { TypeKind: TypeKind.Struct } element)
            {
                if (ofShader && Has(element, "ConstantBuffer"))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                        $"'{element.Name}' is marked [ConstantBuffer], and a constant buffer is one buffer: a shader has no array of them. An array of a struct that is not marked is an array of constants"));
                }
                if (ofStruct && Holds(element, field.ContainingType, new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default)))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                        $"struct '{field.ContainingType.Name}' holds itself through this array: an array of HLSL is its elements themselves, not a reference to them, so such a struct would have no end"));
                }
            }

            CheckType(context.ReportDiagnostic, field.Type, location, "field", arrayAllowed: ofShader || ofStruct, resourceAllowed: ofShader);

            if (Has(declared, "Slot") && !(ofShader && IsResource(field.Type)))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                    "[Slot] is for a texture, a sampler, a buffer of elements or a scene of a shader. The slot of a constant buffer is on its struct: [ConstantBuffer(n)]"));
            }
            if (Has(declared, "Format") && !(ofShader && IsWrittenTexture(field.Type)))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                    "[Format] is for a texture of a shader that the shader writes (RWTexture2D and the like): it says what a texel of it is"));
            }
            else if (Attribute(declared, "Format") is { ConstructorArguments.Length: 1 } format && field.Type is INamedTypeSymbol { TypeArguments.Length: 1 } written
                && IsTexel(written.TypeArguments[0]) && !FormatHolds(format.ConstructorArguments[0], written.TypeArguments[0]))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, declared.Name,
                    $"the format is not one of a texture of '{written.TypeArguments[0].ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}': a format holds what a texel is to the shader, floats for Float4 and float, signed integers for Int4 and int, unsigned ones for UInt4 and uint, four numbers for a vector and one for a number"));
            }
        }

        public void Property(SymbolAnalysisContext context)
        {
            var property = (IPropertySymbol)context.Symbol;
            if (property.Locations.Length == 0) return;

            // A property that is a field ("{ get; set; }") is checked as its field.
            bool isField = property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));
            if (!isField) CheckType(context.ReportDiagnostic, property.Type, property.Locations[0], "property");
        }

        public void Method(SymbolAnalysisContext context)
        {
            var method = (IMethodSymbol)context.Symbol;
            _methods.Add(method);
            if (method.Locations.Length == 0) return;
            Location location = method.Locations[0];

            if (method.MethodKind == MethodKind.StaticConstructor && !method.IsImplicitlyDeclared)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, method.ContainingType.Name,
                    "a static constructor cannot be written: nothing of a shader runs before its stage function. Give a static field its value where it is declared"));
            }
            if (method.MethodKind == MethodKind.Constructor && !method.IsImplicitlyDeclared && IsShader(method.ContainingType))
            {
                // A constructor that only passes on to the base class does nothing and is let through.
                bool empty = method.Parameters.Length == 0 && method.DeclaringSyntaxReferences.All(reference =>
                    reference.GetSyntax(context.CancellationToken) is Microsoft.CodeAnalysis.CSharp.Syntax.ConstructorDeclarationSyntax { Body.Statements.Count: 0, ExpressionBody: null });
                if (!empty)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, location, method.ContainingType.Name,
                        "a shader has no constructor: nothing makes a shader, a program sets its fields. Give a constant its value where it is declared"));
                }
            }

            if (method.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet) return;
            if (!method.IsImplicitlyDeclared)
            {
                if (!method.ReturnsVoid) CheckType(context.ReportDiagnostic, method.ReturnType, location, "return value");
                bool ofGeometry = IsOrOverrides(method, "Geometry");
                bool ofPatch = IsOrOverrides(method, "Hull") || IsOrOverrides(method, "PatchConstant") || IsOrOverrides(method, "Domain");
                bool writesMesh = IsOrOverrides(method, "Mesh");
                bool ofNode = IsOrOverrides(method, "Node");
                foreach (IParameterSymbol parameter in method.Parameters)
                {
                    if (parameter.Locations.Length == 0) continue;

                    // The arrays a mesh function writes are checked with the function.
                    if (writesMesh && parameter.Type.TypeKind == TypeKind.Array) continue;

                    // The vertices a geometry function reads and what it writes to are checked with the function.
                    if (ofGeometry && (parameter.Type.TypeKind == TypeKind.Array || IsStream(parameter.Type))) continue;

                    // So are the control points of a patch.
                    if (ofPatch && parameter.Type.TypeKind == TypeKind.Array) continue;

                    // What a node is sent and the nodes it sends to are checked with the node.
                    if (ofNode && (IsNodeInput(parameter.Type) || IsNodeOutput(parameter.Type))) continue;
                    CheckType(context.ReportDiagnostic, parameter.Type, parameter.Locations[0], "parameter");
                }
            }

            bool vertex = Has(method, "Vertex");
            bool pixel = Has(method, "Pixel");
            bool compute = Has(method, "Compute");
            bool overridesCompute = false;
            for (IMethodSymbol? overridden = method.OverriddenMethod; overridden != null && !overridesCompute; overridden = overridden.OverriddenMethod) overridesCompute = Has(overridden, "Compute");
            bool mesh = Has(method, "Mesh");
            bool amplification = Has(method, "Amplification");
            bool ofMesh = IsOrOverrides(method, "Mesh");
            bool ofAmplification = IsOrOverrides(method, "Amplification");
            if ((ofMesh || ofAmplification) && !method.IsAbstract) CheckMeshCalls(context, method, location, ofMesh);
            CheckNodeAttributes(context, method, location);
            if (!compute && !overridesCompute && !ofMesh && !ofAmplification && !IsOrOverrides(method, "Node"))
            {
                // The numbers a thread is told are for the functions that run in groups of threads.
                foreach (IParameterSymbol parameter in method.Parameters)
                {
                    if (parameter.Locations.Length == 0) continue;
                    foreach (string value in ThreadValues)
                    {
                        if (!Has(parameter, value)) continue;
                        context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name,
                            $"[{value}] is for a parameter of a compute function, a mesh function, an amplification function or a node of a work graph"));
                    }
                }
            }
            bool geometry = Has(method, "Geometry");
            bool hull = Has(method, "Hull");
            bool patchConstant = Has(method, "PatchConstant");
            bool domain = Has(method, "Domain");
            bool tessellates = IsOrOverrides(method, "Hull") || IsOrOverrides(method, "PatchConstant") || IsOrOverrides(method, "Domain");
            if (!IsOrOverrides(method, "Geometry") && !tessellates && !ofMesh)
            {
                // What only a geometry function and the functions of the tessellation stages are told and read.
                foreach (IParameterSymbol parameter in method.Parameters)
                {
                    if (parameter.Locations.Length == 0) continue;
                    if (Has(parameter, "PrimitiveId"))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name,
                            "[PrimitiveId] is for a parameter of a geometry function, a hull function, a patch constant function or a domain function"));
                    }
                    if (Has(parameter, "ArrayLength"))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name,
                            "[ArrayLength] on a parameter is for the vertices a geometry function reads, for the control points of a patch, which a hull function, a patch constant function and a domain function read, and for the arrays a mesh function writes"));
                    }
                }
            }
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                if (parameter.Locations.Length == 0) continue;
                if (Has(parameter, "OutputControlPointId") && !IsOrOverrides(method, "Hull"))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name,
                        "[OutputControlPointId] is for a parameter of a hull function, a method marked [Hull]"));
                }
                if (Has(parameter, "DomainLocation") && !IsOrOverrides(method, "Domain"))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, parameter.Locations[0], parameter.Name,
                        "[DomainLocation] is for a parameter of a domain function, a method marked [Domain]"));
                }
            }
            string[] rayKinds = RayStages.Where(stage => Has(method, stage.Attribute)).Select(stage => stage.Attribute).ToArray();
            if (Has(method, "Node"))
            {
                CheckNode(context, method, location, rayKinds.Length > 0 || vertex || pixel || compute || geometry || hull || patchConstant || domain || mesh || amplification);
                return;
            }
            if (rayKinds.Length > 0)
            {
                CheckRayFunction(context, method, location, rayKinds, vertex || pixel || compute || geometry || hull || patchConstant || domain || mesh || amplification);
                return;
            }
            if (!vertex && !pixel && !compute && !geometry && !hull && !patchConstant && !domain && !mesh && !amplification) return;
            string name = method.Name;
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, name, problem));

            if (vertex && pixel)
            {
                Report("a method is the vertex function or the pixel function of a shader, not both");
                return;
            }
            if (geometry && (vertex || pixel || compute))
            {
                Report("a method is the function of one stage of a shader: a geometry function is no other function as well");
                return;
            }
            int patchKinds = (hull ? 1 : 0) + (patchConstant ? 1 : 0) + (domain ? 1 : 0);
            if (patchKinds > 1 || (patchKinds == 1 && (vertex || pixel || compute || geometry)))
            {
                Report("a method is the function of one stage of a shader: a hull function, a patch constant function or a domain function is no other function as well");
                return;
            }
            if (compute && (vertex || pixel))
            {
                Report("a method is the function of one stage of a shader: a compute function is neither a vertex function nor a pixel function");
                return;
            }
            if ((mesh || amplification) && (mesh && amplification || vertex || pixel || compute || geometry || hull || patchConstant || domain))
            {
                Report("a method is the function of one stage of a shader: a mesh function or an amplification function is no other function as well");
                return;
            }
            if (!IsShader(method.ContainingType) || method.IsStatic)
            {
                Report($"[{(vertex ? "Vertex" : pixel ? "Pixel" : compute ? "Compute" : geometry ? "Geometry" : hull ? "Hull" : patchConstant ? "PatchConstant" : domain ? "Domain" : mesh ? "Mesh" : "Amplification")}] is for a method of a shader (a class that derives from CS2X.Shader) that is not static");
                return;
            }
            if (method.IsGenericMethod)
            {
                Report("a stage function cannot be generic");
                return;
            }
            if (mesh)
            {
                CheckMesh(context, method, location);
                return;
            }
            if (amplification)
            {
                CheckAmplification(context, method, location);
                return;
            }
            if (compute)
            {
                CheckCompute(context, method, location);
                return;
            }
            if (geometry)
            {
                CheckGeometry(context, method, location);
                return;
            }
            if (hull)
            {
                CheckHull(context, method, location);
                return;
            }
            if (patchConstant)
            {
                CheckPatchConstant(context, method, location);
                return;
            }
            if (domain)
            {
                CheckDomain(context, method, location);
                return;
            }

            string reads = vertex ? "VertexIn" : "VertexOutPixelIn";
            if (method.Parameters.Length != 1 || method.Parameters[0].RefKind != RefKind.None || method.Parameters[0].Type.TypeKind != TypeKind.Struct || !Has(method.Parameters[0].Type, reads))
            {
                Report(vertex
                    ? "a vertex function takes one parameter, the vertex it reads: a struct marked [VertexIn]"
                    : "a pixel function takes one parameter, what the vertex function returned: a struct marked [VertexOutPixelIn]");
            }
            if (vertex)
            {
                if (method.ReturnType.TypeKind != TypeKind.Struct || !Has(method.ReturnType, "VertexOutPixelIn"))
                {
                    Report("a vertex function returns what the pixel function reads: a struct marked [VertexOutPixelIn]");
                }
            }
            else if (!(method.ReturnType.TypeKind == TypeKind.Struct && Has(method.ReturnType, "PixelOut")) && !(InCS2X(method.ReturnType) && method.ReturnType.Name == "Float4"))
            {
                Report("a pixel function returns what it writes: a struct marked [PixelOut], or the color itself as a Float4");
            }
        }

        // ---- A mesh function and an amplification function --------------------------------------------

        /// <summary>The most threads a group of a mesh or an amplification function has, and the most vertices and primitives one group of a mesh function writes: what every graphics API with mesh functions takes.</summary>
        private const int MostMeshThreads = 128;

        private const int MostMeshElements = 256;

        /// <summary>The threads of a group of a mesh or an amplification function: three numbers, 1 at least each, and no more threads than a group has.</summary>
        private static void CheckMeshGroup(Action<string> report, AttributeData attribute, string name)
        {
            if (attribute.ConstructorArguments.Length != 3 || !attribute.ConstructorArguments.All(argument => argument.Value is int)) return;
            int x = (int)attribute.ConstructorArguments[0].Value!;
            int y = (int)attribute.ConstructorArguments[1].Value!;
            int z = (int)attribute.ConstructorArguments[2].Value!;
            if (x < 1 || y < 1 || z < 1)
            {
                report($"[{name}({x}, {y}, {z})] names a group without threads: the three numbers are the threads of a group in each direction, 1 at least, as in [{name}(32, 1, 1)]");
            }
            else if ((long)x * y * z > MostMeshThreads)
            {
                report($"[{name}({x}, {y}, {z})] is a group of {(long)x * y * z} threads. A group of {(name == "Mesh" ? "a mesh" : "an amplification")} function has {MostMeshThreads} threads at most");
            }
        }

        /// <summary>A parameter that is a number a thread is told: one of the four, of the right type, and each once. False for a parameter that is none.</summary>
        private static bool CheckThreadValue(IParameterSymbol parameter, HashSet<string> seen, Action<string> report)
        {
            string[] kinds = ThreadValues.Where(value => Has(parameter, value)).ToArray();
            if (kinds.Length == 0) return false;
            if (kinds.Length > 1)
            {
                report("a parameter is one of the numbers a thread is told: [DispatchThreadId], [GroupThreadId], [GroupId] or [GroupIndex], and not two of them");
                return true;
            }
            string kind = kinds[0];
            bool isNumber = kind == "GroupIndex";
            bool right = parameter.RefKind == RefKind.None
                && (isNumber ? parameter.Type.SpecialType == SpecialType.System_UInt32 : InCS2X(parameter.Type) && parameter.Type.Name == "UInt3");
            if (!right) report(isNumber ? "[GroupIndex] is for a uint that is passed by value" : $"[{kind}] is for a UInt3 that is passed by value");
            if (!seen.Add(kind)) report($"another parameter of the function is [{kind}] already");
            return true;
        }

        /// <summary>True for a struct that is nothing a stage reads or writes by itself: what an amplification function can hand a mesh function.</summary>
        private static bool IsPlainStruct(ITypeSymbol type)
        {
            return type.TypeKind == TypeKind.Struct && type.SpecialType == SpecialType.None && !InCS2X(type) && !type.ContainingNamespace.ToDisplayString().StartsWith("System", StringComparison.Ordinal)
                && !Has(type, "VertexIn") && !Has(type, "VertexOutPixelIn") && !Has(type, "PixelOut") && !Has(type, "PerPrimitive") && !Has(type, "PatchConstant") && !Has(type, "ConstantBuffer");
        }

        /// <summary>
        /// A mesh function returns nothing, its group has threads the graphics APIs have, and
        /// it takes the arrays it writes (the vertices, the primitives, and what is one for a
        /// primitive), what the amplification function hands it, and numbers a thread is told.
        /// </summary>
        private void CheckMesh(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Mesh")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "A mesh function ([Mesh])");
            if (!method.ReturnsVoid) Report("a mesh function returns nothing: it writes its vertices and primitives to the arrays it is given");
            CheckMeshGroup(Report, attribute, "Mesh");

            int vertices = 0;
            int indices = 0;
            int primitives = 0;
            int handed = 0;
            int indexLength = 0;
            int primitiveLength = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (parameter.Type is IArrayTypeSymbol array)
                {
                    int length = Attribute(parameter, "ArrayLength") is { ConstructorArguments.Length: 1 } sized && sized.ConstructorArguments[0].Value is int n ? n : 0;
                    if (parameter.RefKind != RefKind.None || array.Rank != 1 || length < 1 || length > MostMeshElements)
                    {
                        ReportParameter($"an array a mesh function writes is passed by value and says the most elements one group writes: [ArrayLength(n)], with n from 1 to {MostMeshElements}");
                    }
                    ITypeSymbol element = array.ElementType;
                    if (element.TypeKind == TypeKind.Struct && Has(element, "VertexOutPixelIn"))
                    {
                        vertices++;
                    }
                    else if (element.TypeKind == TypeKind.Struct && Has(element, "PerPrimitive"))
                    {
                        primitives++;
                        primitiveLength = length;
                    }
                    else if (InCS2X(element) && element.Name is "UInt3" or "UInt2")
                    {
                        indices++;
                        indexLength = length;
                    }
                    else
                    {
                        ReportParameter("an array of a mesh function is something it writes: the vertices (an array of a struct marked [VertexOutPixelIn]), the primitives (an array of UInt3 for triangles or of UInt2 for lines), or what is one for a primitive (an array of a struct marked [PerPrimitive])");
                    }
                }
                else if (CheckThreadValue(parameter, seen, ReportParameter))
                {
                }
                else if (IsPlainStruct(parameter.Type) && parameter.RefKind == RefKind.In)
                {
                    handed++;
                }
                else
                {
                    ReportParameter("a parameter of a mesh function is an array it writes (with [ArrayLength]), what the amplification function hands it (a struct that is passed with 'in'), or a number a thread is told ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex])");
                }
            }
            if (vertices != 1) Report("a mesh function writes the vertices of one mesh: one parameter that is an array of what the pixel function reads, a struct marked [VertexOutPixelIn], with [ArrayLength]");
            if (indices != 1) Report("a mesh function writes the primitives of one mesh: one parameter that is an array of UInt3 (triangles) or of UInt2 (lines), with [ArrayLength]");
            if (primitives > 1) Report("more than one parameter of the function is an array of a struct marked [PerPrimitive]");
            if (handed > 1) Report("more than one parameter of the function is a struct: a mesh function is given one thing by the amplification function");
            if (primitives == 1 && indices == 1 && primitiveLength != indexLength)
            {
                Report($"the array of the primitives has {indexLength} elements and the array of what is one for a primitive {primitiveLength}: the two are as long as each other");
            }
        }

        /// <summary>
        /// An amplification function returns nothing, its group has threads the graphics APIs
        /// have, and it takes what it hands the mesh function and numbers a thread is told.
        /// </summary>
        private void CheckAmplification(SymbolAnalysisContext context, IMethodSymbol method, Location location)
        {
            void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, problem));

            AttributeData attribute = Attribute(method, "Amplification")!;
            if (attribute.AttributeClass is { } declared) Requires(context.ReportDiagnostic, declared, location, "An amplification function ([Amplification])");
            if (!method.ReturnsVoid) Report("an amplification function returns nothing: it says how many groups of the mesh function run (DispatchMesh)");
            CheckMeshGroup(Report, attribute, "Amplification");

            int handed = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                Location at = parameter.Locations.Length > 0 ? parameter.Locations[0] : location;
                void ReportParameter(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, at, parameter.Name, problem));

                if (CheckThreadValue(parameter, seen, ReportParameter)) continue;
                if (IsPlainStruct(parameter.Type) && parameter.RefKind == RefKind.Ref)
                {
                    handed++;
                    continue;
                }
                ReportParameter("a parameter of an amplification function is what it hands the mesh function (a struct that is passed with 'ref'), or a number a thread is told ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex])");
            }
            if (handed > 1) Report("more than one parameter of the function is a struct that is passed with 'ref': an amplification function hands the mesh function one thing");
        }

        /// <summary>
        /// A struct marked [PerPrimitive] is what a mesh function writes for a whole primitive:
        /// numbers and vectors with a semantic, and no position.
        /// </summary>
        private void CheckPerPrimitiveStruct(SymbolAnalysisContext context, INamedTypeSymbol type)
        {
            if (type.Locations.Length > 0 && Attribute(type, "PerPrimitive")!.AttributeClass is { } declared)
            {
                Requires(context.ReportDiagnostic, declared, type.Locations[0], "What a mesh function writes for a primitive ([PerPrimitive])");
            }
            if (Has(type, "VertexIn") || Has(type, "VertexOutPixelIn") || Has(type, "PixelOut"))
            {
                if (type.Locations.Length > 0)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, type.Locations[0], type.Name,
                        "a struct marked [PerPrimitive] is what is one for a whole primitive, and no vertex and no pixel: it is not marked [VertexIn], [VertexOutPixelIn] or [PixelOut] as well"));
                }
                return;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
            {
                if (field.IsStatic || field.IsConst) continue;
                ISymbol declaredField = field.AssociatedSymbol ?? field;
                if (declaredField.Locations.Length == 0) continue;
                Location location = declaredField.Locations[0];
                void Report(string problem) => context.ReportDiagnostic(Diagnostic.Create(Rules.StageStruct, location, declaredField.Name, problem));

                if (!IsScalarOrVector(field.Type))
                {
                    Report("a field of a struct marked [PerPrimitive] is a number or a vector (float, Float4, Int2), not '" + field.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat) + "'");
                }
                var semantics = new List<AttributeData>();
                foreach (string name in Semantics)
                {
                    if (Attribute(declaredField, name) is { } attribute) semantics.Add(attribute);
                }
                if (semantics.Count == 0)
                {
                    Report("the field does not say what it is: a field of a struct marked [PerPrimitive] has a semantic, such as [TexCoord(0)], [Color] or [Semantic(\"NAME\")]");
                    continue;
                }
                if (semantics.Count > 1)
                {
                    Report("the field has more than one semantic; it is one thing");
                    continue;
                }
                AttributeData semantic = semantics[0];
                string kind = semantic.AttributeClass!.Name.Substring(0, semantic.AttributeClass.Name.Length - "Attribute".Length);
                if (kind is "Target" or "Depth")
                {
                    Report($"[{kind}] is what a pixel function writes: it is for a field of a struct marked [PixelOut]");
                }
                else if (kind == "Position")
                {
                    Report("[Position] is the position of a vertex, and a field of a struct marked [PerPrimitive] is one value for a whole primitive: give it another semantic, such as [TexCoord(0)]");
                }
                else if (kind == "Semantic" && semantic.ConstructorArguments.Length > 0 && semantic.ConstructorArguments[0].Value is string text && text.StartsWith("SV_", StringComparison.OrdinalIgnoreCase))
                {
                    Report($"'{text}' is a value of the graphics API, and CS2X writes none of them for a primitive yet: a field of a struct marked [PerPrimitive] is a value of the program, such as [TexCoord(0)] or [Semantic(\"NAME\")]");
                }
                string key = kind + "/" + string.Join("/", semantic.ConstructorArguments.Select(argument => argument.Value?.ToString() ?? ""));
                if (kind != "Semantic" && semantic.ConstructorArguments.Length == 0) key = kind + "/0";
                if (!seen.Add(key)) Report($"another field of '{type.Name}' has the same semantic; give one of them another index, such as [{kind}(1)]");
            }
        }

        /// <summary>
        /// What a mesh function writes is only written, element by element, and what an
        /// amplification function hands on is no argument that is passed by reference: the
        /// shader languages have each as something of its own, which is no variable.
        /// </summary>
        private static void CheckMeshParameter(OperationAnalysisContext context, IParameterReferenceOperation reference)
        {
            if (reference.Parameter.ContainingSymbol is not IMethodSymbol method) return;
            if (reference.Parameter.Type is IArrayTypeSymbol && IsOrOverrides(method, "Mesh"))
            {
                bool written = reference.Parent is IArrayElementReferenceOperation element && ReferenceEquals(element.ArrayReference, reference)
                    && element.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, element) && assignment.Parent is IExpressionStatementOperation;
                if (!written)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, reference.Syntax.GetLocation(), reference.Parameter.Name,
                        $"what a mesh function writes is only written, one whole element at a time ('{reference.Parameter.Name}[i] = value;'): nothing reads the array, writes a part of an element, or passes the array on"));
                }
                return;
            }
            bool handsOn = reference.Parameter.RefKind == RefKind.Ref && IsOrOverrides(method, "Amplification");
            bool handed = reference.Parameter.RefKind == RefKind.In && IsOrOverrides(method, "Mesh");
            if ((handsOn || handed) && reference.Parameter.Type.TypeKind == TypeKind.Struct)
            {
                // "ref meshlets", "ref meshlets.Count", "out meshlets.First[2]": the argument is the parameter or a part of it.
                IOperation each = reference;
                while (each.Parent is IFieldReferenceOperation or IArrayElementReferenceOperation or IPropertyReferenceOperation or IParenthesizedOperation) each = each.Parent;
                if (each.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out or RefKind.In or RefKind.RefReadOnlyParameter })
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, reference.Syntax.GetLocation(), reference.Parameter.Name,
                        "what an amplification function hands the mesh function is read and written where it is, and neither it nor a part of it is passed with 'ref', 'out' or 'in': the threads of a group share it, and a shader language has it as no variable of the function. Pass a copy, or the values that are needed"));
                }
            }
        }

        /// <summary>
        /// A mesh function says once how many vertices and primitives it writes, and an
        /// amplification function ends by saying how many groups of the mesh function run: one
        /// call, as a statement of the body of the function itself. That is what every shader
        /// language takes (Direct3D refuses a second call of either, and a DispatchMesh that
        /// some way through the function passes by).
        /// </summary>
        private static void CheckMeshCalls(SymbolAnalysisContext context, IMethodSymbol method, Location location, bool ofMesh)
        {
            string name = ofMesh ? "SetMeshOutputCounts" : "DispatchMesh";
            foreach (SyntaxReference reference in method.DeclaringSyntaxReferences)
            {
                if (reference.GetSyntax(context.CancellationToken) is not Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax { Body: { } body }) continue;
                static bool Calls(SyntaxNode node, string called) => node is Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax invocation
                    && (invocation.Expression is Microsoft.CodeAnalysis.CSharp.Syntax.IdentifierNameSyntax identifier && identifier.Identifier.ValueText == called
                        || invocation.Expression is Microsoft.CodeAnalysis.CSharp.Syntax.MemberAccessExpressionSyntax member && member.Name.Identifier.ValueText == called);

                int all = body.DescendantNodes().Count(node => Calls(node, name));
                var own = body.Statements.Where(statement => statement is Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionStatementSyntax expression && Calls(expression.Expression, name)).ToList();
                bool right = all == 1 && own.Count == 1 && (ofMesh || ReferenceEquals(own[0], body.Statements[body.Statements.Count - 1]));
                if (right) continue;
                context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, location, method.Name, ofMesh
                    ? "a mesh function says once how many vertices and primitives its group writes: it calls SetMeshOutputCounts one time, as a statement of its own body (not inside 'if' or a loop), before it writes an element"
                    : "an amplification function ends by saying how many groups of the mesh function run: it calls DispatchMesh one time, as the last statement of its own body (not inside 'if' or a loop)"));
            }
        }

        /// <summary>SetMeshOutputCounts is called in the mesh function itself, and DispatchMesh in the amplification function itself.</summary>
        private static void CheckMeshCall(OperationAnalysisContext context, IInvocationOperation invocation)
        {
            IMethodSymbol target = invocation.TargetMethod;
            if (!IsShader(target.ContainingType) || !InCS2X(target.ContainingType) || target.Name is not ("SetMeshOutputCounts" or "DispatchMesh")) return;
            bool isCounts = target.Name == "SetMeshOutputCounts";
            if (Containing(context) is { } caller && IsOrOverrides(caller, isCounts ? "Mesh" : "Amplification")) return;
            context.ReportDiagnostic(Diagnostic.Create(Rules.StageMethod, invocation.Syntax.GetLocation(), target.Name, isCounts
                ? "SetMeshOutputCounts is called in the mesh function of a shader itself (a method marked [Mesh]), and in no function that one calls"
                : "DispatchMesh is called in the amplification function of a shader itself (a method marked [Amplification]), which it ends, and in no function that one calls"));
        }

        // -----------------------------------------------------------------------------------------
        // Code
        // -----------------------------------------------------------------------------------------

        private static IMethodSymbol? Containing(OperationAnalysisContext context)
        {
            ISymbol? symbol = context.ContainingSymbol;
            while (symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction }) symbol = symbol.ContainingSymbol;
            return (symbol as IMethodSymbol)?.OriginalDefinition;
        }

        private static void Feature(OperationAnalysisContext context, string feature, string reason)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderFeature, context.Operation.Syntax.GetLocation(), feature, reason));
        }

        public void Operation(OperationAnalysisContext context)
        {
            IOperation operation = context.Operation;
            Location location = operation.Syntax.GetLocation();
            switch (operation)
            {
                case IVariableDeclaratorOperation declarator:
                    {
                        Location declared = declarator.Symbol.Locations.Length > 0 ? declarator.Symbol.Locations[0] : location;
                        if (declarator.Symbol.Type is IArrayTypeSymbol array) CheckLocalArray(context, declarator, array, declared);
                        else CheckType(context.ReportDiagnostic, declarator.Symbol.Type, declared, "local");
                        if (IsNodeRecords(declarator.Symbol.Type) && !(declarator.GetVariableInitializer()?.Value is { } asked && Unwrapped(asked) is IInvocationOperation { TargetMethod.Name: "GetThreadNodeOutputRecords" or "GetGroupNodeOutputRecords" }))
                        {
                            Feature(context, "Records without a node they go to", "the records a node sends are asked of the node they go to where they are declared: 'var records = output.GetThreadNodeOutputRecords(n);'");
                        }
                        if (IsRayQuery(declarator.Symbol.Type) && declarator.GetVariableInitializer()?.Value is { } started && Unwrapped(started) is not (IObjectCreationOperation { Arguments.Length: 0 } or IDefaultValueOperation))
                        {
                            Feature(context, "Giving a ray query a value", "a ray query is a local that TraceRayInline starts, and no value that is copied; declare it without a value");
                        }
                        break;
                    }
                case IObjectCreationOperation creation:
                    if (IsAttribute(creation.Type)) break;
                    if (creation.Type is { TypeKind: TypeKind.Class } made)
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.ClassValue, location, made.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat), "new object"));
                    }
                    else if (creation.Constructor != null)
                    {
                        Uses(context, creation.Constructor, location);
                    }
                    break;
                case IArrayCreationOperation creation:
                    CheckArrayCreation(context, creation);
                    break;
                case IArrayElementReferenceOperation element:
                    // A pixel shader before 1.4 has no way to choose between values: it reads an array only where the compiler knows the index.
                    if (!_version.Pixel.IsAtLeast(1, 4) && Containing(context) is { } reader && element.Indices.Any(index => !IsKnownIndex(index)))
                    {
                        StageUse(reader, location, "An array element at an index that is computed when the shader runs", "1.4", inPixel: true);
                    }
                    break;
                case ITryOperation:
                    Feature(context, "'try'", "a shader has no exceptions");
                    break;
                case IThrowOperation:
                    Feature(context, "'throw'", "a shader has no exceptions");
                    break;
                case ILockOperation:
                    Feature(context, "'lock'", "a shader has no threads");
                    break;
                case IUsingOperation:
                case IUsingDeclarationOperation:
                    Feature(context, "'using' of a value", "a shader has nothing to dispose");
                    break;
                case IBranchOperation { BranchKind: BranchKind.GoTo }:
                case ILabeledOperation { IsImplicit: false }:
                    Feature(context, "'goto'", "HLSL has no jump");
                    break;
                case IForEachLoopOperation:
                    Feature(context, "'foreach'", "a shader has no collections; count through an array with 'for'");
                    break;
                case IDelegateCreationOperation:
                    Feature(context, "A delegate", "HLSL has no value that is a function");
                    break;
                case ILocalFunctionOperation:
                    Feature(context, "A local function", "HLSL has no function inside a function; write a method");
                    break;
                case IIsTypeOperation:
                    Feature(context, "'is'", "a shader has no objects whose type could be asked");
                    break;
                case IInterpolatedStringOperation:
                    Feature(context, "A string", "HLSL has no text");
                    break;
                case ILiteralOperation literal:
                    if (literal.Type?.SpecialType is SpecialType.System_String or SpecialType.System_Char && !InAttribute(literal))
                    {
                        Feature(context, literal.Type.SpecialType == SpecialType.System_String ? "A string" : "A char", "HLSL has no text");
                    }
                    else if (literal.Type?.SpecialType is SpecialType.System_Int64 or SpecialType.System_UInt64 && !InAttribute(literal))
                    {
                        // "5L" where nothing is declared a long: the number itself is one.
                        CheckType(context.ReportDiagnostic, literal.Type, location, "number");
                    }
                    break;
                case IInstanceReferenceOperation instance:
                    CheckThis(context, instance);
                    break;
                case ISimpleAssignmentOperation assignment:
                    CheckWrite(context, assignment.Target);
                    CheckElementWrite(context, assignment.Target);
                    if (assignment.Target.Type is IArrayTypeSymbol && Unwrapped(assignment.Value) is not IArrayCreationOperation)
                    {
                        Feature(context, "Storing an array in a variable", "an array of C# is a reference and an array of HLSL is a value, so the two would not do the same; copy the elements");
                    }
                    if (IsNodeRecords(assignment.Target.Type))
                    {
                        Feature(context, "Giving the records a node sends a value", "the records a node sends are asked of the node they go to where they are declared, and are no value that is copied; declare another local");
                    }
                    if (IsRayQuery(assignment.Target.Type))
                    {
                        Feature(context, "Giving a ray query a value", "a ray query is a local that TraceRayInline starts, and no value that is copied; start it again with TraceRayInline, or declare another one");
                    }
                    break;
                case ICompoundAssignmentOperation compound:
                    CheckWrite(context, compound.Target);
                    CheckElementWrite(context, compound.Target);
                    if (compound.OperatorMethod != null) Uses(context, compound.OperatorMethod, location);
                    else CheckBitwise(context, compound.OperatorKind, compound.Target.Type);
                    break;
                case IIncrementOrDecrementOperation step:
                    CheckWrite(context, step.Target);
                    CheckElementWrite(context, step.Target);
                    break;
                case IArgumentOperation argument:
                    if (argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out })
                    {
                        CheckWrite(context, argument.Value);
                        CheckElementWrite(context, argument.Value);
                    }
                    break;
                case IFieldInitializerOperation initializer:
                    foreach (IFieldSymbol field in initializer.InitializedFields)
                    {
                        if (field.IsConst || IsConstant(initializer.Value)) continue;
                        if (!field.IsStatic && !IsShader(field.ContainingType)) continue;
                        context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, initializer.Value.Syntax.GetLocation(), field.Name,
                            "the value a " + (field.IsStatic ? "static field" : "constant") + " starts with is a constant: numbers, and vectors and matrices made of numbers. Nothing is computed before a shader runs"));
                    }
                    break;
                case IParameterReferenceOperation parameterReference:
                    CheckMeshParameter(context, parameterReference);
                    break;
                case IInvocationOperation invocation:
                    CheckMeshCall(context, invocation);
                    CheckRayCall(context, invocation);
                    Uses(context, invocation.TargetMethod, location);
                    Calls(context, invocation.TargetMethod, invocation.IsVirtual);
                    break;
                case IPropertyReferenceOperation property:
                    Uses(context, property.Property, location);
                    if (property.Property.GetMethod != null) Calls(context, property.Property.GetMethod, false);
                    if (property.Property.SetMethod != null) Calls(context, property.Property.SetMethod, false);
                    break;
                case IFieldReferenceOperation field:
                    Uses(context, field.Field, location);
                    break;
                case IBinaryOperation binary:
                    if (binary.OperatorMethod != null)
                    {
                        Uses(context, binary.OperatorMethod, location);
                        Calls(context, binary.OperatorMethod, false);
                    }
                    else if (Unwrapped(binary.LeftOperand).Type is IArrayTypeSymbol || Unwrapped(binary.RightOperand).Type is IArrayTypeSymbol)
                    {
                        Feature(context, "Comparing arrays", "an array of C# is a reference and an array of HLSL is a value; compare the elements");
                    }
                    else
                    {
                        CheckBitwise(context, binary.OperatorKind, binary.LeftOperand.Type);
                    }
                    break;
                case IUnaryOperation unary:
                    if (unary.OperatorMethod != null)
                    {
                        Uses(context, unary.OperatorMethod, location);
                        Calls(context, unary.OperatorMethod, false);
                    }
                    else if (unary.OperatorKind == UnaryOperatorKind.BitwiseNegation)
                    {
                        CheckBitwise(context, BinaryOperatorKind.And, unary.Operand.Type);
                    }
                    break;
                case IConversionOperation conversion:
                    if (conversion.OperatorMethod != null)
                    {
                        Uses(context, conversion.OperatorMethod, location);
                        Calls(context, conversion.OperatorMethod, false);
                    }
                    else if (!conversion.IsImplicit && conversion.Type != null)
                    {
                        CheckType(context.ReportDiagnostic, conversion.Type, location, "cast");
                    }
                    break;
            }
        }

        // -----------------------------------------------------------------------------------------
        // Arrays that are locals
        // -----------------------------------------------------------------------------------------

        private static IOperation Unwrapped(IOperation operation)
        {
            while (true)
            {
                switch (operation)
                {
                    case IParenthesizedOperation parenthesized:
                        operation = parenthesized.Operand;
                        break;
                    case IConversionOperation { OperatorMethod: null } conversion:
                        operation = conversion.Operand;
                        break;
                    default:
                        return operation;
                }
            }
        }

        /// <summary>
        /// The length a new array is made with where it is one constant greater than 0, or 0.
        /// The length of another array is such a constant: "new float[Table.Length]".
        /// </summary>
        private static int MadeLength(IArrayCreationOperation creation, int depth = 0)
        {
            if (creation.DimensionSizes.Length != 1) return 0;
            IOperation size = Unwrapped(creation.DimensionSizes[0]);
            if (size.ConstantValue is { HasValue: true, Value: int length }) return length > 0 ? length : 0;
            if (!IsArrayLength(size) || depth > 8) return 0;

            switch (Unwrapped(((IPropertyReferenceOperation)size).Instance!))
            {
                case IFieldReferenceOperation { Field: var field }:
                    return Attribute(field, "ArrayLength") is { ConstructorArguments.Length: 1 } attribute && attribute.ConstructorArguments[0].Value is int count && count > 0 ? count : 0;
                case ILocalReferenceOperation { Local: var local }:
                    {
                        IOperation root = size;
                        while (root.Parent != null) root = root.Parent;
                        foreach (IOperation each in root.DescendantsAndSelf())
                        {
                            if (each is IVariableDeclaratorOperation declarator && SymbolEqualityComparer.Default.Equals(declarator.Symbol, local))
                            {
                                return declarator.GetVariableInitializer()?.Value is { } value && Unwrapped(value) is IArrayCreationOperation made ? MadeLength(made, depth + 1) : 0;
                            }
                        }
                        return 0;
                    }
                default:
                    return 0;
            }
        }

        /// <summary>True for "array.Length", which is a constant in HLSL.</summary>
        private static bool IsArrayLength(IOperation operation)
        {
            return operation is IPropertyReferenceOperation { Property: { Name: "Length", ContainingType.SpecialType: SpecialType.System_Array }, Instance: not null };
        }

        /// <summary>
        /// An array that is a local: "float[] w = new float[3];" or "float[] w = { 1f, 2f, 3f };",
        /// which is "float w[3]" in HLSL. The length is in the type there, so it is a constant
        /// and the array is made where it is declared.
        /// </summary>
        private void CheckLocalArray(OperationAnalysisContext context, IVariableDeclaratorOperation declarator, IArrayTypeSymbol array, Location location)
        {
            string name = array.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
            if (!IsElement(array.ElementType) || array.Rank != 1)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderType, location, name, "an array of a shader has one dimension and is an array of numbers, vectors, matrices or structs of those"));
                return;
            }
            CheckType(context.ReportDiagnostic, array.ElementType, location, "local");

            IOperation? value = declarator.GetVariableInitializer()?.Value;
            if (value == null || Unwrapped(value) is not IArrayCreationOperation creation || MadeLength(creation) == 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderType, location, name,
                    $"an array that is a local is made where it is declared, with a length that is a constant: '{array.ElementType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}[] {declarator.Symbol.Name} = new {array.ElementType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}[3];'. HLSL has the length of an array in its type, and its array is a value, not a reference"));
            }
        }

        /// <summary>
        /// "new float[3]" stands where a local is declared, or sets the array of a struct that
        /// is a local to zeros ("kernel.Weights = new float[3];", with the length of the field).
        /// Nowhere else: HLSL makes no array when the shader runs.
        /// </summary>
        private static void CheckArrayCreation(OperationAnalysisContext context, IArrayCreationOperation creation)
        {
            if (InAttribute(creation)) return;
            IOperation value = creation;
            while (value.Parent is IParenthesizedOperation or IConversionOperation { OperatorMethod: null }) value = value.Parent;

            // The declaration reports what is wrong with the array it makes.
            if (value.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation or IVariableDeclarationOperation }) return;

            if (value.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Value, value) && Unwrapped(assignment.Target) is IFieldReferenceOperation { Field: { IsStatic: false } field }
                && Attribute(field, "ArrayLength") is { ConstructorArguments.Length: 1 } length && length.ConstructorArguments[0].Value is int count)
            {
                if (creation.Initializer != null || MadeLength(creation) != count)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, creation.Syntax.GetLocation(), field.Name,
                        $"the array of the field has {count} elements and is part of the struct. 'new' can only set it to zeros, with that length and no values: '= new {((IArrayTypeSymbol)field.Type).ElementType.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}[{count}]'"));
                }
                return;
            }
            Feature(context, "An array made here", "HLSL has no array that is made when the shader runs; an array is a local that is made where it is declared ('float[] w = new float[3];'), or a field of a shader or of a struct with [ArrayLength(n)]");
        }

        /// <summary>
        /// True for an index the compiler of HLSL knows without running the shader: a constant,
        /// a local that only ever holds such values (the counter of a loop), and arithmetic of
        /// those. A parameter, a field, an element and the result of a call are not known.
        /// </summary>
        private static bool IsKnownIndex(IOperation? value) => IsKnownIndex(value, new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default));

        private static bool IsKnownIndex(IOperation? value, HashSet<ILocalSymbol> pending)
        {
            switch (value)
            {
                case null:
                    return false;
                case { ConstantValue.HasValue: true }:
                    return true;
                case IPropertyReferenceOperation length when IsArrayLength(length):
                    return true;
                case IParenthesizedOperation parenthesized:
                    return IsKnownIndex(parenthesized.Operand, pending);
                case IConversionOperation { OperatorMethod: null } conversion:
                    return IsKnownIndex(conversion.Operand, pending);
                case IUnaryOperation { OperatorMethod: null } unary:
                    return IsKnownIndex(unary.Operand, pending);
                case IBinaryOperation { OperatorMethod: null } binary:
                    return IsKnownIndex(binary.LeftOperand, pending) && IsKnownIndex(binary.RightOperand, pending);
                case IConditionalOperation { WhenFalse: not null } conditional:
                    return IsKnownIndex(conditional.Condition, pending) && IsKnownIndex(conditional.WhenTrue, pending) && IsKnownIndex(conditional.WhenFalse, pending);
                case IIncrementOrDecrementOperation step:
                    return IsKnownIndex(step.Target, pending);
                case ILocalReferenceOperation local:
                    return IsKnownLocal(local, pending);
                default:
                    return false;
            }
        }

        /// <summary>
        /// True where every value the local is ever given is known, and none is given under a
        /// test of something that is not: "if (input.X > 0) i++;" makes i a value of the run.
        /// A loop is no such test: the compiler unrolls it.
        /// </summary>
        private static bool IsKnownLocal(ILocalReferenceOperation reference, HashSet<ILocalSymbol> pending)
        {
            ILocalSymbol local = reference.Local;
            if (!pending.Add(local)) return true;

            IOperation root = reference;
            while (root.Parent != null) root = root.Parent;
            bool declared = false;
            bool known = true;
            foreach (IOperation each in root.DescendantsAndSelf())
            {
                switch (each)
                {
                    case IVariableDeclaratorOperation declarator when SymbolEqualityComparer.Default.Equals(declarator.Symbol, local):
                        declared = true;
                        if (declarator.GetVariableInitializer()?.Value is { } start && !IsKnownIndex(start, pending)) known = false;
                        break;
                    case ISimpleAssignmentOperation assignment when IsLocal(assignment.Target, local):
                        if (!IsKnownIndex(assignment.Value, pending) || !IsUnderKnownTests(assignment, pending)) known = false;
                        break;
                    case ICompoundAssignmentOperation compound when IsLocal(compound.Target, local):
                        if (compound.OperatorMethod != null || !IsKnownIndex(compound.Value, pending) || !IsUnderKnownTests(compound, pending)) known = false;
                        break;
                    case IIncrementOrDecrementOperation step when IsLocal(step.Target, local):
                        if (!IsUnderKnownTests(step, pending)) known = false;
                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument when IsLocal(argument.Value, local):
                        known = false;
                        break;
                }
                if (!known) break;
            }
            pending.Remove(local);
            return known && declared;
        }

        private static bool IsLocal(IOperation target, ILocalSymbol local)
        {
            return Unwrapped(target) is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local);
        }

        private static bool IsUnderKnownTests(IOperation operation, HashSet<ILocalSymbol> pending)
        {
            IOperation child = operation;
            for (IOperation? parent = operation.Parent; parent != null; child = parent, parent = parent.Parent)
            {
                switch (parent)
                {
                    case IConditionalOperation conditional when !ReferenceEquals(child, conditional.Condition):
                        if (!IsKnownIndex(conditional.Condition, pending)) return false;
                        break;
                    case ISwitchOperation choice when !ReferenceEquals(child, choice.Value):
                        if (!IsKnownIndex(choice.Value, pending)) return false;
                        break;
                }
            }
            return true;
        }

        /// <summary>
        /// A write to an element at an index that is computed when the shader runs. What the
        /// compilers take was measured: fxc for a version before 4.0 takes none ("array reference
        /// cannot be used as an l-value; not natively addressable"), fxc for 4.0 to 5.1 takes it
        /// where the variable itself is an array and not where the array is part of a struct or
        /// the element a component of a vector, and dxc (6.0) takes all of them.
        /// </summary>
        private void CheckElementWrite(OperationAnalysisContext context, IOperation target)
        {
            if (_version.IsAtLeast(6, 0)) return;
            bool element = false;
            bool component = false;
            IOperation? each = target;
            IOperation? root = null;
            while (each != null && root == null)
            {
                switch (each)
                {
                    case IParenthesizedOperation parenthesized:
                        each = parenthesized.Operand;
                        break;
                    case IConversionOperation conversion:
                        each = conversion.Operand;
                        break;
                    case IArrayElementReferenceOperation reference:
                        if (reference.Indices.Any(index => !IsKnownIndex(index))) element = true;
                        each = reference.ArrayReference;
                        break;
                    case IPropertyReferenceOperation property:
                        // (An element of a buffer and a texel of a texture are written at any index: they are no component of a value.)
                        if (property.Property.IsIndexer && (IsBuffer(property.Property.ContainingType) || IsWrittenTexture(property.Property.ContainingType))) return;
                        if (property.Property.IsIndexer && InCS2X(property.Property.ContainingType) && property.Arguments.Any(argument => !IsKnownIndex(argument.Value))) component = true;
                        if (property.Instance == null) root = property;
                        each = property.Instance;
                        break;
                    case IFieldReferenceOperation field:
                        // A field of the shader is a constant, and a write to it is reported as that.
                        if (field.Instance != null && !field.Field.IsStatic && IsShader(field.Field.ContainingType)) return;
                        if (field.Instance == null) root = field;
                        each = field.Instance;
                        break;
                    default:
                        root = each;
                        break;
                }
            }
            if (!element && !component) return;

            Location location = target.Syntax.GetLocation();
            if (component)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderVersion, location, "Writing a component of a vector or a row of a matrix at an index that is computed when the shader runs", "6.0", _version.ToString(),
                    " (before it the compiler takes only an index it knows: a constant or the counter of a loop. Name the component, or test the index)"));
            }
            else if (!_version.IsAtLeast(4, 0))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderVersion, location, "Writing an element of an array at an index that is computed when the shader runs", "4.0", _version.ToString(),
                    " (before it the compiler takes only an index it knows: a constant or the counter of a loop)"));
            }
            else if (root?.Type is not IArrayTypeSymbol)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderVersion, location, "Writing an element of an array that is part of a struct at an index that is computed when the shader runs", "6.0", _version.ToString(),
                    " (before it the compiler takes that only for an array that is itself a local: copy the array to one, or use an index the compiler knows)"));
            }
        }

        private static bool InAttribute(IOperation operation)
        {
            for (SyntaxNode? node = operation.Syntax; node != null; node = node.Parent)
            {
                if (node is Microsoft.CodeAnalysis.CSharp.Syntax.AttributeSyntax) return true;
            }
            return false;
        }

        /// <summary>The bitwise operators of integers, which HLSL has from 4.0 on.</summary>
        private void CheckBitwise(OperationAnalysisContext context, BinaryOperatorKind kind, ITypeSymbol? type)
        {
            if (_version.IsAtLeast(4, 0) || type == null) return;
            if (kind is not (BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift)) return;
            bool integer = type.TypeKind == TypeKind.Enum || type.SpecialType is SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;
            if (!integer) return;
            context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderVersion, context.Operation.Syntax.GetLocation(),
                "A bitwise operator (&, |, ^, ~, <<, >>)", "4.0", _version.ToString(), " (before it the integers of HLSL are numbers without bits)"));
        }

        /// <summary>"this" names the shader for its fields and methods. It is no value: a shader is not an object in HLSL.</summary>
        private static void CheckThis(OperationAnalysisContext context, IInstanceReferenceOperation instance)
        {
            if (instance.ReferenceKind != InstanceReferenceKind.ContainingTypeInstance || !IsShader(instance.Type)) return;
            IOperation value = instance;
            while (value.Parent is IConversionOperation { IsImplicit: true } or IParenthesizedOperation) value = value.Parent;
            bool names = value.Parent switch
            {
                IMemberReferenceOperation member => ReferenceEquals(member.Instance, value),
                IInvocationOperation invocation => ReferenceEquals(invocation.Instance, value),
                _ => false
            };
            if (names) return;
            context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, instance.Syntax.GetLocation(), "this",
                "the shader itself is not a value: its fields and methods can be named, the shader cannot be passed, stored or compared"));
        }

        /// <summary>A field of a shader is what a program sets. A shader reads it and never writes it.</summary>
        private static void CheckWrite(OperationAnalysisContext context, IOperation target)
        {
            IOperation? each = target;
            while (each != null)
            {
                switch (each)
                {
                    case IFieldReferenceOperation field:
                        if (field.Instance != null && !field.Field.IsStatic && IsShader(field.Field.ContainingType))
                        {
                            Report(field.Field.Name);
                            return;
                        }
                        each = field.Instance;
                        break;
                    case IPropertyReferenceOperation property:
                        // An element of a buffer and a texel of a texture the shader writes: that is what they are for, and no write to the field.
                        if (property.Property.IsIndexer && (IsBuffer(property.Property.ContainingType) || IsWrittenTexture(property.Property.ContainingType))) return;
                        if (property.Instance != null && !property.Property.IsStatic && IsShader(property.Property.ContainingType))
                        {
                            Report(property.Property.Name);
                            return;
                        }
                        each = property.Instance;
                        break;
                    case IArrayElementReferenceOperation element:
                        each = element.ArrayReference;
                        break;
                    case IConversionOperation conversion:
                        each = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        each = parenthesized.Operand;
                        break;
                    default:
                        return;
                }
            }

            void Report(string name)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.ShaderMember, target.Syntax.GetLocation(), name,
                    "a field of a shader cannot be written by the shader: it is a constant, which the program that draws with the shader sets. Use a local, or a static field"));
            }
        }

        private static bool IsConstant(IOperation? value)
        {
            switch (value)
            {
                case null:
                    return false;
                case { ConstantValue.HasValue: true }:
                    return true;
                case IDefaultValueOperation:
                    return true;
                case IParenthesizedOperation parenthesized:
                    return IsConstant(parenthesized.Operand);
                case IConversionOperation conversion:
                    return IsConstant(conversion.Operand);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus } unary:
                    return IsConstant(unary.Operand);
                case IObjectCreationOperation creation:
                    return creation.Type != null && InCS2X(creation.Type) && creation.Initializer == null && creation.Arguments.All(argument => IsConstant(argument.Value));
                default:
                    return false;
            }
        }

        // -----------------------------------------------------------------------------------------
        // Versions, and what a method calls
        // -----------------------------------------------------------------------------------------

        /// <summary>The version an attribute of the core library names: [ShaderModel(3, 0)], and [PixelShaderModel(2, 0, "a")] for 2.a.</summary>
        private static bool Model(ISymbol symbol, string attributeName, out ShaderLevel level)
        {
            level = default;
            AttributeData? attribute = Attribute(symbol, attributeName);
            if (attribute == null && symbol is IMethodSymbol { AssociatedSymbol: { } associated }) attribute = Attribute(associated, attributeName);
            if (attribute == null || attribute.ConstructorArguments.Length is not (2 or 3)) return false;
            if (attribute.ConstructorArguments[0].Value is not int major || attribute.ConstructorArguments[1].Value is not int minor) return false;
            int step = attribute.ConstructorArguments.Length == 3 ? attribute.ConstructorArguments[2].Value switch { "a" => 2, "b" => 1, _ => 0 } : 0;
            level = new ShaderLevel(major, minor, step);
            return true;
        }

        /// <summary>Reports something of the core library that only a later version of HLSL has ([ShaderModel]), where no stage of the build has it.</summary>
        private void Requires(Action<Diagnostic> report, ISymbol symbol, Location location, string what)
        {
            if (!Model(symbol, "ShaderModel", out ShaderLevel level) || _version.Higher.IsAtLeast(level)) return;
            report(Diagnostic.Create(Rules.ShaderVersion, location, what, level.ToString(), _version.ToString(), ""));
        }

        private void StageUse(IMethodSymbol method, Location location, string what, string needs, bool inPixel)
        {
            _stageUses.GetOrAdd(method, _ => new ConcurrentBag<(Location, string, string, bool)>()).Add((location, what, needs, inPixel));
        }

        private void Uses(OperationAnalysisContext context, ISymbol symbol, Location location)
        {
            ISymbol definition = symbol.OriginalDefinition;
            string what = "'" + definition.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat) + "'";
            Requires(context.ReportDiagnostic, definition, location, what);
            if (Containing(context) is not { } method) return;

            // What the version of one stage lacks is reported once the calls of the [Vertex] and the [Pixel] methods are known:
            // what only the functions of one stage have in a later version ([PixelShaderModel], [VertexShaderModel]), and, in
            // a build with a version for each stage, what the stage with the lower version lacks ([ShaderModel]).
            if (Model(definition, "ShaderModel", out ShaderLevel both) && _version.Higher.IsAtLeast(both))
            {
                if (!_version.Vertex.IsAtLeast(both)) StageUse(method, location, what, both.ToString(), inPixel: false);
                if (!_version.Pixel.IsAtLeast(both)) StageUse(method, location, what, both.ToString(), inPixel: true);
            }
            if (Model(definition, "PixelShaderModel", out ShaderLevel pixel) && !_version.Pixel.IsAtLeast(pixel)) StageUse(method, location, what, pixel.ToString(), inPixel: true);
            if (Model(definition, "VertexShaderModel", out ShaderLevel vertex) && !_version.Vertex.IsAtLeast(vertex)) StageUse(method, location, what, vertex.ToString(), inPixel: false);
        }

        private void Calls(OperationAnalysisContext context, IMethodSymbol target, bool isVirtual)
        {
            if (Containing(context) is not { } method) return;
            IMethodSymbol called = target.OriginalDefinition;
            if (called.IsExtern || called.IsAbstract && !isVirtual) return;
            if (!SymbolEqualityComparer.Default.Equals(called.ContainingAssembly, method.ContainingAssembly)) return;
            _calls.GetOrAdd(method, _ => new ConcurrentBag<(IMethodSymbol, bool)>()).Add((called, isVirtual && (called.IsVirtual || called.IsAbstract || called.IsOverride)));
        }

        /// <summary>Once every method of the project is read: the methods that call themselves, and what the pixel functions reach.</summary>
        public void End(CompilationAnalysisContext context)
        {
            // What a virtual call can run: the method, and every method of the project that overrides it.
            var overrides = new Dictionary<IMethodSymbol, List<IMethodSymbol>>(SymbolEqualityComparer.Default);
            foreach (IMethodSymbol method in _methods)
            {
                for (IMethodSymbol? overridden = method.OverriddenMethod; overridden != null; overridden = overridden.OverriddenMethod)
                {
                    IMethodSymbol key = overridden.OriginalDefinition;
                    if (!overrides.TryGetValue(key, out List<IMethodSymbol>? list)) overrides.Add(key, list = new List<IMethodSymbol>());
                    list.Add(method.OriginalDefinition);
                }
            }

            var edges = new Dictionary<IMethodSymbol, List<IMethodSymbol>>(SymbolEqualityComparer.Default);
            foreach (KeyValuePair<IMethodSymbol, ConcurrentBag<(IMethodSymbol Target, bool IsVirtual)>> pair in _calls)
            {
                var targets = new List<IMethodSymbol>();
                foreach ((IMethodSymbol target, bool isVirtual) in pair.Value)
                {
                    if (!target.IsAbstract) Add(targets, target);
                    if (isVirtual && overrides.TryGetValue(target, out List<IMethodSymbol>? overriding))
                    {
                        foreach (IMethodSymbol each in overriding) Add(targets, each);
                    }
                }
                edges[pair.Key] = targets;
            }

            ReportRecursion(context, edges);
            ReportStageUses(context, edges, overrides, inPixel: false);
            ReportStageUses(context, edges, overrides, inPixel: true);

            static void Add(List<IMethodSymbol> list, IMethodSymbol method)
            {
                if (!list.Any(other => SymbolEqualityComparer.Default.Equals(other, method))) list.Add(method);
            }
        }

        private static void ReportRecursion(CompilationAnalysisContext context, Dictionary<IMethodSymbol, List<IMethodSymbol>> edges)
        {
            foreach (IMethodSymbol start in edges.Keys.OrderBy(method => method.Locations.FirstOrDefault()?.SourceSpan.Start ?? 0))
            {
                // The shortest way from the method back to itself.
                var from = new Dictionary<IMethodSymbol, IMethodSymbol>(SymbolEqualityComparer.Default);
                var pending = new Queue<IMethodSymbol>();
                pending.Enqueue(start);
                IMethodSymbol? last = null;
                while (pending.Count > 0 && last == null)
                {
                    IMethodSymbol method = pending.Dequeue();
                    if (!edges.TryGetValue(method, out List<IMethodSymbol>? targets)) continue;
                    foreach (IMethodSymbol target in targets)
                    {
                        if (SymbolEqualityComparer.Default.Equals(target, start))
                        {
                            last = method;
                            break;
                        }
                        if (from.ContainsKey(target)) continue;
                        from.Add(target, method);
                        pending.Enqueue(target);
                    }
                }
                if (last == null || start.Locations.Length == 0) continue;

                var way = new List<string>();
                for (IMethodSymbol each = last; !SymbolEqualityComparer.Default.Equals(each, start); each = from[each]) way.Insert(0, each.Name);
                string through = way.Count == 0 ? "directly" : "through " + string.Join(", ", way);
                context.ReportDiagnostic(Diagnostic.Create(Rules.Recursion, start.Locations[0], start.Name, through));
            }
        }

        /// <summary>Reports what the functions of one stage reach that the version of that stage does not have.</summary>
        private void ReportStageUses(CompilationAnalysisContext context, Dictionary<IMethodSymbol, List<IMethodSymbol>> edges, Dictionary<IMethodSymbol, List<IMethodSymbol>> overrides, bool inPixel)
        {
            if (_stageUses.IsEmpty) return;
            // In a build with a version for each stage the message says which of the two it is about.
            string built = (inPixel ? _version.Pixel : _version.Vertex) + (_version.IsMixed ? (inPixel ? " in pixel functions (--arch-ps)" : " in vertex functions (--arch-vs)") : "");
            var reached = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<IMethodSymbol>();
            foreach (IMethodSymbol method in _methods)
            {
                if (!Has(method, inPixel ? "Pixel" : "Vertex")) continue;
                IMethodSymbol definition = method.OriginalDefinition;
                if (reached.Add(definition)) pending.Push(definition);
                if (!overrides.TryGetValue(definition, out List<IMethodSymbol>? overriding)) continue;
                foreach (IMethodSymbol each in overriding)
                {
                    if (reached.Add(each)) pending.Push(each);
                }
            }
            while (pending.Count > 0)
            {
                IMethodSymbol method = pending.Pop();
                if (_stageUses.TryGetValue(method, out ConcurrentBag<(Location Location, string What, string Needs, bool InPixel)>? uses))
                {
                    foreach ((Location location, string what, string needs, bool _) in uses.Where(use => use.InPixel == inPixel).OrderBy(use => use.Location.SourceSpan.Start))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rules.PixelVersion, location, what, needs, built, inPixel ? " in a pixel function" : " in a vertex function"));
                    }
                }
                if (!edges.TryGetValue(method, out List<IMethodSymbol>? targets)) continue;
                foreach (IMethodSymbol target in targets)
                {
                    if (reached.Add(target)) pending.Push(target);
                }
            }
        }
    }
}
