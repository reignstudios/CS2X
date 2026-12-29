using System;

namespace CS2X
{
    // This file is part of CS2X.CoreLib.Shaders: source that CS2X.CoreLib.HLSL, CS2X.CoreLib.GLSL
    // and CS2X.CoreLib.Metal all compile, so that a shader is the same C# for every shader
    // language. A declaration of the library says what it is in each language side by side:
    //
    //     [Hlsl("lerp"), Glsl("mix"), Msl("mix")] public static extern float Lerp(float x, float y, float s);
    //     [Native("abs")] public static extern float Abs(float x);
    //
    // A build reads the attribute of its own language, [Hlsl], [Glsl] or [Msl], and where a
    // declaration has none, [Native]: what it is in every language. What a language says of
    // its versions stands beside it, and a build passes over what the other languages say.

    // ---- What a declaration is in a shader language -------------------------------------------------

    /// <summary>
    /// Says what a declaration is in every shader language, where they have one text for it:
    /// the name of a function ("abs"), an operator ("+"), the members a property reads and
    /// writes ("xyz"), "[]" on an indexer. The forms are those of [Hlsl], [Glsl] and [Msl], and
    /// an attribute of the language of the build comes before this one.
    ///
    /// A shader project uses it for its own extern members as well, inside "#if" of its language
    /// (CS2X_HLSL, CS2X_GLSL, CS2X_METAL) or with [Hlsl], [Glsl] and [Msl] side by side.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class NativeAttribute : Attribute
    {
        public NativeAttribute(string name)
        {
        }
    }

    /// <summary>
    /// Says what a declaration is in HLSL.
    ///  - On a struct: the HLSL type it is ("float4", "Texture2D").
    ///  - On a field of such a struct: the member of that type ("x").
    ///  - On an extern static method: the HLSL function it is ("lerp").
    ///  - On an extern constructor: the HLSL constructor ("float4"), or a cast when the name is
    ///    in parentheses ("(float3)").
    ///  - On an extern operator: the HLSL operator ("*"), or a cast for a conversion ("(int3)").
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer "[]".
    ///  - On an extern method of a struct: the HLSL method of that type ("Sample").
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class HlslAttribute : Attribute
    {
        public HlslAttribute(string name)
        {
        }
    }

    /// <summary>
    /// Says what a declaration is in GLSL.
    ///  - On a struct: the GLSL type it is ("vec4", "sampler2D").
    ///  - On a field of such a struct: the member of that type ("x"), or for a cell of a matrix
    ///    what finds it ("[0][1]").
    ///  - On an extern static method: the GLSL function it is ("mix"). Where GLSL has no such
    ///    function, an expression of the arguments, which are $1, $2 and so on
    ///    ("clamp($1, 0.0, 1.0)"), or, for a method that returns nothing, statements, each
    ///    ending with ";" ("$2 = sin($1); $3 = cos($1);"). An expression that names an argument
    ///    more than once, and statements, are written as a function of the shader, so that an
    ///    argument is computed once. A text has no braces: in them CS2X reads the name of a
    ///    type parameter.
    ///  - On an extern constructor: the GLSL constructor ("vec4"), or such an expression.
    ///  - On an extern operator: the GLSL operator ("*"), the function it is in GLSL
    ///    ("lessThan"), the constructor for a conversion ("ivec3"), or such an expression.
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer "[]".
    ///  - On an extern method of a texture: an expression in which $s is the texture read with
    ///    the sampler that is the first argument, and $t the texture alone
    ///    ("texture($s, $2)", "texelFetch($t, $1.xy, $1.z)").
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class GlslAttribute : Attribute
    {
        public GlslAttribute(string name)
        {
        }
    }

    /// <summary>
    /// Says what a declaration is in the Metal Shading Language (MSL).
    ///  - On a struct: the MSL type it is ("float4", "texture2d&lt;float&gt;").
    ///  - On a field of such a struct: the member of that type ("x"), or for a cell of a matrix
    ///    what finds it, its column and then its row ("[1][0]").
    ///  - On an extern static method: the MSL function it is ("mix"). Where MSL has no such
    ///    function, an expression of the arguments, which are $1, $2 and so on
    ///    ("($1 * exp2($2))"), or, for a method that returns nothing, statements, each
    ///    ending with ";" ("$2 = sin($1); $3 = cos($1);"). An expression that names an argument
    ///    more than once, and statements, are written as a function of the shader, so that an
    ///    argument is computed once. A text has no braces: in them CS2X reads the name of a
    ///    type parameter.
    ///  - On an extern constructor: the MSL constructor ("float4"), or such an expression.
    ///  - On an extern operator: the MSL operator ("*"), the function it is in MSL ("fmod"),
    ///    the constructor for a conversion ("int3"), or such an expression.
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer
    ///    "[]", and on the indexer of a matrix "row": a matrix of MSL is its columns, and a row
    ///    is put together of them.
    ///  - On an extern method of a texture: an expression in which $t is the texture; the
    ///    sampler is the first argument ("$t.sample($1, $2)", "$t.read(uint2($1.xy), uint($1.z))").
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class MslAttribute : Attribute
    {
        public MslAttribute(string name)
        {
        }
    }

    // ---- The versions of HLSL ------------------------------------------------------------------------

    /// <summary>
    /// On a type or a member of this library: the first HLSL version that has it. A program
    /// built for an older version of HLSL that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class ShaderModelAttribute : Attribute
    {
        public ShaderModelAttribute(int major, int minor)
        {
        }
    }

    /// <summary>
    /// On a member of this library that every version has in a vertex function: the first HLSL
    /// version whose pixel functions have it. The pixel shaders of HLSL 1.1 to 1.4 are much
    /// smaller than its vertex shaders (no sin, no sqrt, no division by a value). A function a
    /// [Pixel] method reaches that uses the member is refused by the analyzer for an older version.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class PixelShaderModelAttribute : Attribute
    {
        public PixelShaderModelAttribute(int major, int minor)
        {
        }

        /// <summary>The same for a version with a letter: (2, 0, "a") is HLSL 2.a, whose pixel functions have the derivatives.</summary>
        public PixelShaderModelAttribute(int major, int minor, string letter)
        {
        }
    }

    /// <summary>
    /// On a member of this library that the pixel functions have before the vertex functions do:
    /// the first HLSL version whose vertex functions have it (reading a texture with its
    /// derivatives, which a vertex function has from 4.0 on). A function a [Vertex] method
    /// reaches that uses the member is refused by the analyzer for an older version.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class VertexShaderModelAttribute : Attribute
    {
        public VertexShaderModelAttribute(int major, int minor)
        {
        }
    }

    // ---- The versions of GLSL ------------------------------------------------------------------------

    /// <summary>
    /// On a type or a member of this library that not every version of GLSL has: the first
    /// version of GLSL and the first of GLSL ES that have it, each as the number of its
    /// "#version" line (400 is GLSL 4.00, 310 is GLSL ES 3.10), and 0 for a language no version
    /// of which has it. A program built for an older version that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class GlslVersionAttribute : Attribute
    {
        public GlslVersionAttribute(int desktop, int es)
        {
        }
    }

    /// <summary>
    /// On a type or an extern member of this library that has [GlslVersion]: an extension of the
    /// target ("cs2x --target-extension gles-derivatives") that gives it to the versions the
    /// extension is for, which do not have it by themselves. The analyzer then says nothing of
    /// a use, and a build that does not name the extension refuses the use with its name.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    public sealed class GlslExtensionAttribute : Attribute
    {
        public GlslExtensionAttribute(string name)
        {
        }
    }

    /// <summary>
    /// On an extern member of this library, beside what it is in GLSL ([Glsl], or [Native]): what
    /// the member is in the versions of GLSL before <paramref name="desktop"/> and of GLSL ES
    /// before <paramref name="es"/>, each as the number of its "#version" line, where the old
    /// versions have another name or another way for it ("texture2D($s, $2)" where "texture"
    /// came with GLSL 1.30). The text has the forms of [Glsl]. 0 is a language all of whose
    /// versions have the member this way.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class GlslBeforeAttribute : Attribute
    {
        public GlslBeforeAttribute(int desktop, int es, string name)
        {
        }
    }

    // ---- The versions of the Metal Shading Language ---------------------------------------------------

    /// <summary>
    /// On a type or a member of this library that not every version of the Metal Shading
    /// Language has: the first version that has it ([MetalVersion(2, 1)] is MSL 2.1). A program
    /// built for an older version that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class MetalVersionAttribute : Attribute
    {
        public MetalVersionAttribute(int major, int minor)
        {
        }
    }

    // ---- Shaders -----------------------------------------------------------------------------------

    /// <summary>
    /// On a class that derives from Shader: the class is a shader program that is written out.
    /// A class without it is only what other shaders derive from, abstract or not: nothing is
    /// written for it by itself.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class ShaderEmitAttribute : Attribute
    {
    }

    // ---- Methods of a shader ---------------------------------------------------------------------

    /// <summary>On a method of a shader: the function of its vertex stage. A shader has at most one.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class VertexAttribute : Attribute
    {
    }

    /// <summary>On a method of a shader: the function of its pixel stage. A shader has at most one.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class PixelAttribute : Attribute
    {
    }

    /// <summary>
    /// On a method of a shader: its compute function, which draws nothing. A program dispatches
    /// groups of threads, and the function runs once for each thread of each group. The three
    /// numbers are the threads of one group in each of three directions: [Compute(8, 8, 1)] is
    /// 64 threads a group. The method returns nothing, since what it computes it writes to a
    /// buffer or a texture of the shader, and each of its parameters is one of the numbers a
    /// thread is told: [DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]. A shader
    /// with a compute function has no other stage: it is a pipeline by itself.
    ///  - HLSL: "[numthreads(x, y, z)]", from HLSL 5.0 on (Direct3D 11).
    ///  - GLSL: a compute shader with "layout(local_size_x = x, ...) in;", from GLSL 4.30 and
    ///    GLSL ES 3.10 on.
    ///  - MSL: a kernel function. Metal is told the threads of a group where a program
    ///    dispatches, so the source does not say them: the metadata of the shader does.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(5, 0), GlslVersion(430, 310)]
    public sealed class ComputeAttribute : Attribute
    {
        public ComputeAttribute(int x, int y, int z)
        {
        }
    }

    // ---- Parameters of a compute, a mesh and an amplification function -------------------------

    /// <summary>
    /// On a UInt3 parameter of a compute, a mesh or an amplification function: which thread of
    /// all the threads of the dispatch this is, counted from 0 in each direction. It is
    /// [GroupId] times the threads of a group plus [GroupThreadId]. (SV_DispatchThreadID of
    /// HLSL, gl_GlobalInvocationID of GLSL, thread_position_in_grid of MSL.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class DispatchThreadIdAttribute : Attribute
    {
    }

    /// <summary>
    /// On a UInt3 parameter of a compute, a mesh or an amplification function: which thread of
    /// its group this is, counted from 0 in each direction. (SV_GroupThreadID,
    /// gl_LocalInvocationID, thread_position_in_threadgroup.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class GroupThreadIdAttribute : Attribute
    {
    }

    /// <summary>
    /// On a UInt3 parameter of a compute, a mesh or an amplification function: which group of
    /// the dispatch the thread is in, counted from 0 in each direction. The groups of a mesh
    /// function are those its amplification function asked for (DispatchMesh), or those the
    /// program draws. (SV_GroupID, gl_WorkGroupID, threadgroup_position_in_grid.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class GroupIdAttribute : Attribute
    {
    }

    /// <summary>
    /// On a uint parameter of a compute, a mesh or an amplification function: the number of the
    /// thread in its group, where
    /// the threads of a group are counted through the three directions, the first one fastest:
    /// with [GroupThreadId] (x, y, z) in a group of (X, Y, Z) threads it is z * X * Y + y * X + x.
    /// (SV_GroupIndex, gl_LocalInvocationIndex, thread_index_in_threadgroup.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class GroupIndexAttribute : Attribute
    {
    }

#if !CS2X_METAL
    // ---- A geometry function ---------------------------------------------------------------------

    /// <summary>
    /// On a method of a shader: its geometry function, which runs once for each primitive the
    /// vertex function made the vertices of and writes the vertices of new primitives. The
    /// method returns nothing and takes:
    ///  - the vertices of the primitive it reads: an array of the struct the vertex function
    ///    returns, whose [ArrayLength] says which primitive it is: 1 is a point, 2 a line, 3
    ///    a triangle, 4 a line with the two points beside it, and 6 a triangle with the three
    ///    points beside it;
    ///  - what it writes: a <see cref="PointStream{T}"/>, a <see cref="LineStream{T}"/> or a
    ///    <see cref="TriangleStream{T}"/> of the struct the pixel function reads;
    ///  - and, where it needs it, a uint marked [PrimitiveId].
    /// MaxVertexCount is the most vertices one run appends, which every shader language needs
    /// to be told. A shader with a geometry function has a vertex function too.
    ///  - HLSL: "[maxvertexcount(n)]", from HLSL 4.0 on (Direct3D 10).
    ///  - GLSL: a geometry shader with "layout(triangles) in;" and
    ///    "layout(triangle_strip, max_vertices = n) out;", from GLSL 1.50 and GLSL ES 3.20 on.
    ///  - MSL has no geometry functions, so the Metal core library has none of this.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(4, 0), GlslVersion(150, 320), GlslExtension("gles-geometry")]
    public sealed class GeometryAttribute : Attribute
    {
        /// <summary>The most vertices one run of the function appends, 1 at least.</summary>
        public int MaxVertexCount;
    }

#endif

    /// <summary>
    /// On a uint parameter of a geometry, a hull, a patch constant or a domain function: the
    /// number of the primitive (of the patch) the function reads, counted from 0 for each
    /// instance that is drawn. (SV_PrimitiveID of HLSL; gl_PrimitiveIDIn in a geometry shader
    /// of GLSL and gl_PrimitiveID in its tessellation shaders; patch_id of MSL.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class PrimitiveIdAttribute : Attribute
    {
    }

    // ---- Tessellation: a hull function and a domain function ---------------------------------

    /// <summary>The shape a patch is tessellated as (the "domain" of HLSL).</summary>
    public enum PatchDomain
    {
        /// <summary>A triangle: a place in it is three numbers that add up to 1 (a Float3).</summary>
        Triangle = 1,

        /// <summary>A square: a place in it is two numbers from 0 to 1 (a Float2).</summary>
        Quad = 2,

#if !CS2X_METAL
        /// <summary>Lines across a square: a place is the place along a line and which line (a Float2). MSL has none.</summary>
        Isoline = 3,
#endif
    }

    /// <summary>
    /// On a method of a shader: its domain function, which runs once for each vertex the
    /// graphics hardware makes inside a patch and returns that vertex, as a vertex function
    /// does: a struct marked [VertexOutPixelIn], which the pixel function reads. The attribute
    /// says the shape of the patch. The method takes:
    ///  - where in the patch the vertex is: a Float3 for a triangle and a Float2 for a quad or
    ///    an isoline, marked [DomainLocation];
    ///  - the control points of the patch: an array with [ArrayLength(n)]. In HLSL and GLSL
    ///    they are what the hull function of the shader returns. Metal has no hull function:
    ///    there they are a struct marked [VertexIn], which Metal reads for each control point
    ///    from the vertex buffers, and the program gives Metal the tessellation factors;
    ///  - in HLSL and GLSL, where it needs them, what the patch constant function returned;
    ///  - and, where it needs it, a uint marked [PrimitiveId].
    ///  - HLSL: "[domain("tri")]", from HLSL 5.0 on (Direct3D 11).
    ///  - GLSL: a tessellation evaluation shader with "layout(triangles, ...) in;", from GLSL
    ///    4.00 and GLSL ES 3.20 on.
    ///  - MSL: a post-tessellation vertex function, "[[patch(triangle, n)]]", from MSL 1.2 on.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(5, 0), GlslVersion(400, 320), GlslExtension("gles-tessellation"), MetalVersion(1, 2)]
    public sealed class DomainAttribute : Attribute
    {
        public DomainAttribute(PatchDomain domain)
        {
        }
    }

    /// <summary>
    /// On a parameter of a domain function: where in the patch the vertex is. A Float3 for a
    /// triangle (three weights that add up to 1) and a Float2 for a quad or an isoline.
    /// (SV_DomainLocation, gl_TessCoord, position_in_patch.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class DomainLocationAttribute : Attribute
    {
    }

#if !CS2X_METAL
    /// <summary>How the edges of a patch are divided (the "partitioning" of HLSL).</summary>
    public enum Partitioning
    {
        /// <summary>Into a whole number of equal parts.</summary>
        Integer = 1,

        /// <summary>Into an even number of parts, of which two grow as the factor does.</summary>
        FractionalEven = 2,

        /// <summary>Into an odd number of parts, of which two grow as the factor does.</summary>
        FractionalOdd = 3,

        /// <summary>Into a power of two of equal parts. Direct3D alone has it.</summary>
        Pow2 = 4
    }

    /// <summary>What a patch is tessellated into (the "outputtopology" of HLSL).</summary>
    public enum OutputTopology
    {
        /// <summary>A point for each vertex.</summary>
        Point = 1,

        /// <summary>Lines: what an isoline patch is tessellated into.</summary>
        Line = 2,

        /// <summary>Triangles whose vertices go clockwise.</summary>
        TriangleCW = 3,

        /// <summary>Triangles whose vertices go counterclockwise.</summary>
        TriangleCCW = 4
    }

    /// <summary>
    /// On a method of a shader: its hull function, which runs once for each control point a
    /// patch has when it leaves the function, and returns that control point: a struct marked
    /// [VertexOutPixelIn], which the domain function reads an array of. The attribute says how
    /// the patch is tessellated, as HLSL says it; the shape of the patch is what the domain
    /// function of the shader says. The method takes:
    ///  - the control points of the patch as the vertex function returned them: an array
    ///    with [ArrayLength(n)], n from 1 to 32;
    ///  - the number of the control point it returns: a uint marked [OutputControlPointId];
    ///  - and, where it needs it, a uint marked [PrimitiveId].
    /// A shader with a hull function also has a patch constant function ([PatchConstant]), a
    /// domain function and a vertex function.
    ///  - HLSL: "[domain(...)]", "[partitioning(...)]", "[outputtopology(...)]",
    ///    "[outputcontrolpoints(n)]" and "[patchconstantfunc(...)]", from HLSL 5.0 on.
    ///  - GLSL: a tessellation control shader with "layout(vertices = n) out;", from GLSL
    ///    4.00 and GLSL ES 3.20 on.
    ///  - MSL has no hull function, so the Metal core library has none of this.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(5, 0), GlslVersion(400, 320), GlslExtension("gles-tessellation")]
    public sealed class HullAttribute : Attribute
    {
        /// <summary>How the edges of the patch are divided.</summary>
        public Partitioning Partitioning;

        /// <summary>What the patch is tessellated into.</summary>
        public OutputTopology OutputTopology;

        /// <summary>The control points the patch has when it leaves the function, 1 to 32: the function runs once for each.</summary>
        public int OutputControlPoints;
    }

    /// <summary>
    /// On a method of a shader: its patch constant function, which runs once for each patch
    /// and returns what is one for the whole patch: the tessellation factors, and any other
    /// value the domain function reads. It takes the control points of the patch as the hull
    /// function does (an array with [ArrayLength(n)]) and, where it needs it, a uint marked
    /// [PrimitiveId].
    /// On a struct: it can be what that function returns. One field is the factors of the
    /// edges ([TessFactor]); a triangle and a quad have the factors of the inside as well
    /// ([InsideTessFactor]); every other field has a semantic as in [VertexOutPixelIn].
    ///  - HLSL: the function "[patchconstantfunc(...)]" names.
    ///  - GLSL: part of the tessellation control shader: gl_TessLevelOuter, gl_TessLevelInner
    ///    and "patch out" variables.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Struct)]
    [ShaderModel(5, 0), GlslVersion(400, 320), GlslExtension("gles-tessellation")]
    public sealed class PatchConstantAttribute : Attribute
    {
    }

    /// <summary>
    /// On a uint parameter of a hull function: the number of the control point the function
    /// returns, from 0. (SV_OutputControlPointID, gl_InvocationID.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class OutputControlPointIdAttribute : Attribute
    {
    }

    /// <summary>
    /// On a field of a [PatchConstant] struct: the tessellation factors of the edges of the
    /// patch, an array of float with [ArrayLength]: 3 for a triangle, 4 for a quad, and 2 for
    /// an isoline (how many lines, and the parts of each). (SV_TessFactor, gl_TessLevelOuter.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TessFactorAttribute : Attribute
    {
    }

    /// <summary>
    /// On a field of a [PatchConstant] struct: the tessellation factors of the inside of the
    /// patch: a float for a triangle, and an array of two float with [ArrayLength(2)] for a
    /// quad. An isoline has none. (SV_InsideTessFactor, gl_TessLevelInner.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class InsideTessFactorAttribute : Attribute
    {
    }
#endif

    // ---- A mesh function and an amplification function -----------------------------------------

    /// <summary>
    /// On a method of a shader: its mesh function, which stands in place of the vertex function
    /// and of everything else in front of the pixel function. It is run in groups of threads, as
    /// a compute function is (the three numbers are the threads of one group in each direction,
    /// 128 in all at most), and one group writes the vertices and the primitives of one small
    /// mesh. The method returns nothing and takes:
    ///  - the vertices it writes: an array, with [ArrayLength] for the most a group writes
    ///    (256 at most), of what the pixel function reads, a struct marked [VertexOutPixelIn];
    ///  - the primitives it writes: an array of UInt3 for triangles or of UInt2 for lines,
    ///    with [ArrayLength] for the most a group writes (256 at most). An element is the
    ///    numbers of the vertices of one primitive;
    ///  - where it writes values that are one for a whole primitive: an array, as long as the
    ///    one of the primitives, of a struct marked [PerPrimitive];
    ///  - where the shader has an amplification function: what that function handed it, a
    ///    struct that is passed with "in";
    ///  - and the numbers a thread is told: [DispatchThreadId], [GroupThreadId], [GroupId],
    ///    [GroupIndex].
    /// The function says how many vertices and primitives its group writes
    /// (SetMeshOutputCounts) and then writes them element by element ("vertices[i] = v;").
    /// The arrays are only written: nothing reads them, and nothing else is done with them.
    ///  - HLSL: a mesh shader, "[numthreads(x, y, z)]" and "[outputtopology("triangle")]",
    ///    from HLSL 6.5 on (Direct3D 12, and Vulkan 1.2 and later).
    ///  - GLSL: a mesh shader of GL_EXT_mesh_shader, from GLSL 4.50 on, for Vulkan 1.2 and
    ///    later alone. GLSL ES has none.
    ///  - MSL: a mesh function, "[[mesh]]", from MSL 3.0 on.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 5), GlslVersion(450, 0), MetalVersion(3, 0)]
    public sealed class MeshAttribute : Attribute
    {
        public MeshAttribute(int x, int y, int z)
        {
        }
    }

    /// <summary>
    /// On a method of a shader with a mesh function: its amplification function, which runs in
    /// front of the mesh function and says how many groups of it run (DispatchMesh). It is run
    /// in groups of threads too (the three numbers are the threads of one group in each
    /// direction, 128 in all at most). The method returns nothing and takes:
    ///  - where it hands the mesh function something: a struct that is passed with "ref",
    ///    which the threads of a group share and the mesh function is given;
    ///  - and the numbers a thread is told: [DispatchThreadId], [GroupThreadId], [GroupId],
    ///    [GroupIndex].
    ///  - HLSL: an amplification shader, from HLSL 6.5 on.
    ///  - GLSL: a task shader of GL_EXT_mesh_shader, from GLSL 4.50 on, for Vulkan alone.
    ///  - MSL: an object function, "[[object]]", from MSL 3.0 on.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 5), GlslVersion(450, 0), MetalVersion(3, 0)]
    public sealed class AmplificationAttribute : Attribute
    {
        public AmplificationAttribute(int x, int y, int z)
        {
        }
    }

    // ---- Structs -----------------------------------------------------------------------------------

    /// <summary>On a struct: it can be what the vertex function reads, one vertex of the vertex stream.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class VertexInAttribute : Attribute
    {
    }

    /// <summary>On a struct: it can be what the vertex function returns and what the pixel function reads.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class VertexOutPixelInAttribute : Attribute
    {
    }

    /// <summary>On a struct: it can be what the pixel function returns.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class PixelOutAttribute : Attribute
    {
    }

    /// <summary>
    /// On a struct: it can be what a mesh function writes for a whole primitive, values that
    /// are the same at every pixel of the primitive. Its fields have semantics, as those of a
    /// struct marked [VertexOutPixelIn], and the pixel function reads each as a field with the
    /// same semantic of the struct it reads. (The "primitives" of a mesh shader of HLSL,
    /// "perprimitiveEXT" of GLSL, the primitive data of a mesh of MSL.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct)]
    [ShaderModel(6, 5), GlslVersion(450, 0), MetalVersion(3, 0)]
    public sealed class PerPrimitiveAttribute : Attribute
    {
    }

    /// <summary>
    /// On a struct: a field of a shader with this type is a constant buffer, with the fields of
    /// the struct as its constants. Without a slot the buffers of a shader are numbered in the
    /// order they are declared. Every other field of a shader that is a value is a constant that
    /// stands for itself, in no constant buffer.
    ///  - HLSL: the slot is the register of the buffer.
    ///  - GLSL: the buffer is a uniform block, and the slot its binding point. The constants that
    ///    stand for themselves are one more uniform block, the first.
    ///  - MSL: the buffer is a buffer of Metal, which the function of a stage takes as an
    ///    argument, and the slot the index Metal binds it by. The constants that stand for
    ///    themselves are one more buffer, at the first index no constant buffer asks for.
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class ConstantBufferAttribute : Attribute
    {
        public ConstantBufferAttribute()
        {
        }

        public ConstantBufferAttribute(int slot)
        {
        }
    }

    // ---- Fields of a struct a stage reads or writes ---------------------------------------------

    /// <summary>The position of a vertex. In what the vertex function returns it is the position on the screen.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class PositionAttribute : Attribute
    {
        public PositionAttribute()
        {
        }

        public PositionAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class NormalAttribute : Attribute
    {
        public NormalAttribute()
        {
        }

        public NormalAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TangentAttribute : Attribute
    {
        public TangentAttribute()
        {
        }

        public TangentAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BinormalAttribute : Attribute
    {
        public BinormalAttribute()
        {
        }

        public BinormalAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TexCoordAttribute : Attribute
    {
        public TexCoordAttribute()
        {
        }

        public TexCoordAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ColorAttribute : Attribute
    {
        public ColorAttribute()
        {
        }

        public ColorAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BlendWeightAttribute : Attribute
    {
        public BlendWeightAttribute()
        {
        }

        public BlendWeightAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BlendIndicesAttribute : Attribute
    {
        public BlendIndicesAttribute()
        {
        }

        public BlendIndicesAttribute(int index)
        {
        }
    }

    /// <summary>In what the pixel function returns: the color written to a render target.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TargetAttribute : Attribute
    {
        public TargetAttribute()
        {
        }

        public TargetAttribute(int index)
        {
        }
    }

    /// <summary>In what the pixel function returns: the depth written for the pixel.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class DepthAttribute : Attribute
    {
    }

    /// <summary>
    /// Any other semantic, by its HLSL name and index: [Semantic("SV_VertexID")], [Semantic("PSIZE")],
    /// [Semantic("FOG")]. GLSL and MSL have no semantics: there the name is what the vertex
    /// function and the pixel function hand a value over by, and it is in the metadata of the
    /// shader. A value the graphics API keeps itself is named as HLSL names it in every language:
    /// [Semantic("SV_VertexID")] is gl_VertexID in GLSL and the value MSL marks [[vertex_id]].
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SemanticAttribute : Attribute
    {
        public SemanticAttribute(string name)
        {
        }

        public SemanticAttribute(string name, int index)
        {
        }
    }

    /// <summary>
    /// On a field of a [VertexIn] struct: the stream (the vertex buffer slot) the field is read
    /// from. Without it the stream is 0. No shader language has a word for it; it is saved in the metadata of
    /// the shader, for the program that binds the vertex buffers.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class StreamAttribute : Attribute
    {
        public StreamAttribute(int slot)
        {
        }
    }

    // ---- Fields of a shader ------------------------------------------------------------------------

    /// <summary>
    /// On a field of a shader that is a texture, a sampler or a buffer of elements: the slot it
    /// is bound to. Without it the slots are numbered in the order of declaration. In HLSL the
    /// slot is the register, for OpenGL the texture unit, and for Metal the index a texture or
    /// a sampler is bound by, each counted for itself. What a shader writes is counted apart
    /// from what it reads where the graphics API does so: in HLSL a texture and a buffer that
    /// are written share the u registers, and a buffer that is read shares the t registers of
    /// the textures; for OpenGL a texture that is written has an image unit and a buffer of
    /// elements a binding point of its own kind; for Metal a buffer of elements shares the
    /// indexes of the constant buffers.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SlotAttribute : Attribute
    {
        public SlotAttribute(int slot)
        {
        }
    }

    /// <summary>
    /// On a field that is an array: the number of its elements. No shader language has an array
    /// of a shader without one. On the array a geometry function reads the vertices of its
    /// primitive from, which is a parameter: the number of those vertices. On the array a hull
    /// function, a patch constant function or a domain function reads the control points of
    /// its patch from: the number of control points a patch has. On an array a mesh function
    /// writes: the most vertices or primitives one group of it writes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ArrayLengthAttribute : Attribute
    {
        public ArrayLengthAttribute(int length)
        {
        }
    }

    /// <summary>
    /// What a texel of a texture is that a shader writes (<see cref="FormatAttribute"/>). The
    /// names say the numbers of a texel and the bits of each: Rgba16Float is four floats of 16
    /// bits. These are the formats every graphics API writes.
    /// </summary>
    public enum TextureFormat
    {
        /// <summary>Four floats of 32 bits. What a texture of Float4 is without [Format].</summary>
        Rgba32Float = 1,

        /// <summary>Four floats of 16 bits.</summary>
        Rgba16Float = 2,

        /// <summary>One float of 32 bits. What a texture of float is.</summary>
        R32Float = 3,

        /// <summary>Four bytes, each a number from 0 to 1.</summary>
        Rgba8Unorm = 4,

        /// <summary>Four bytes, each a number from -1 to 1.</summary>
        Rgba8Snorm = 5,

        /// <summary>Four signed integers of 32 bits. What a texture of Int4 is without [Format].</summary>
        Rgba32Int = 6,

        /// <summary>Four signed integers of 16 bits.</summary>
        Rgba16Int = 7,

        /// <summary>Four signed integers of 8 bits.</summary>
        Rgba8Int = 8,

        /// <summary>One signed integer of 32 bits. What a texture of int is.</summary>
        R32Int = 9,

        /// <summary>Four unsigned integers of 32 bits. What a texture of UInt4 is without [Format].</summary>
        Rgba32UInt = 10,

        /// <summary>Four unsigned integers of 16 bits.</summary>
        Rgba16UInt = 11,

        /// <summary>Four unsigned integers of 8 bits.</summary>
        Rgba8UInt = 12,

        /// <summary>One unsigned integer of 32 bits. What a texture of uint is.</summary>
        R32UInt = 13
    }

    /// <summary>
    /// On a field of a shader that is a texture the shader writes (RWTexture2D and the like):
    /// what a texel of it is, where that is not the format its element type has by itself
    /// (<see cref="TextureFormat"/>). The format has to be one of the element type: floats for
    /// Float4, signed integers for Int4, unsigned ones for UInt4. The program makes the texture
    /// with it; Vulkan and OpenGL want to know it where the shader is compiled.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class FormatAttribute : Attribute
    {
        public FormatAttribute(TextureFormat format)
        {
        }
    }

#if !CS2X_METAL
    // The six stages of ray tracing. A class that has them has no function of another stage: it
    // is one library of functions a program makes a ray tracing pipeline of. A program starts
    // rays with its ray generation functions (DispatchRays of Direct3D 12, vkCmdTraceRaysKHR),
    // and Direct3D 12 or Vulkan then calls the other functions: a miss function for a ray that
    // meets nothing, and for what a ray meets the functions of the hit group the program gave
    // that geometry. The names are those of HLSL. Metal has no such stages, so its core library
    // has none of this.

    /// <summary>
    /// On a method of a shader: a ray generation function, where rays start. It takes nothing
    /// and returns nothing; DispatchRaysIndex() says which run of the grid it is, and TraceRay
    /// sends a ray. (HLSL: [shader("raygeneration")], from HLSL 6.3 on. GLSL: a stage of its
    /// own, ".rgen", of GL_EXT_ray_tracing in GLSL 4.60 for Vulkan 1.2 and later.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class RayGenerationAttribute : Attribute
    {
    }

    /// <summary>
    /// On a method of a shader: a miss function, which runs for a ray that met nothing. It
    /// returns nothing and takes what the ray carries, a struct marked [RayPayload] that is
    /// passed with "ref". Which miss function a ray has is a number of TraceRay, and the program
    /// says which function has which number. (HLSL: [shader("miss")]. GLSL: ".rmiss".)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class MissAttribute : Attribute
    {
    }

    /// <summary>
    /// On a method of a shader: the closest hit function of a hit group, which runs once for
    /// the nearest thing a ray met. The text is the name of the hit group. The method returns
    /// nothing and takes what the ray carries (a struct marked [RayPayload], passed with "ref")
    /// and what is known of the hit (passed with "in": BuiltInTriangleIntersectionAttributes for
    /// triangles, or the struct the intersection function of the group reports).
    /// (HLSL: [shader("closesthit")]. GLSL: ".rchit".)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class ClosestHitAttribute : Attribute
    {
        public ClosestHitAttribute(string hitGroup)
        {
        }
    }

    /// <summary>
    /// On a method of a shader: the any hit function of a hit group, which runs for each thing
    /// a ray meets that is not opaque, in no order, and may leave the hit out (IgnoreHit) or end
    /// the search with it (AcceptHitAndEndSearch). The text is the name of the hit group; the
    /// parameters are those of a closest hit function. (HLSL: [shader("anyhit")]. GLSL: ".rahit".)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class AnyHitAttribute : Attribute
    {
        public AnyHitAttribute(string hitGroup)
        {
        }
    }

    /// <summary>
    /// On a method of a shader: the intersection function of a hit group, which says where a
    /// ray meets a geometry of boxes (ReportHit). A hit group without one is for triangles. The
    /// text is the name of the hit group; the method takes nothing and returns nothing.
    /// (HLSL: [shader("intersection")]. GLSL: ".rint".)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class IntersectionAttribute : Attribute
    {
        public IntersectionAttribute(string hitGroup)
        {
        }
    }

    /// <summary>
    /// On a method of a shader: a callable function, which another function of the library
    /// calls by its number (CallShader); the program says which function has which number. It
    /// returns nothing and takes one struct that is passed with "ref".
    /// (HLSL: [shader("callable")]. GLSL: ".rcall".)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class CallableAttribute : Attribute
    {
    }

    /// <summary>
    /// On a struct: what a ray carries from the function that traces it to the functions that
    /// run for it, and back (the payload of TraceRay). Its fields are numbers, vectors,
    /// matrices, and arrays and structs of those. ([raypayload] of HLSL.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct)]
    [ShaderModel(6, 3), GlslVersion(460, 0)]
    public sealed class RayPayloadAttribute : Attribute
    {
    }
#endif
}
