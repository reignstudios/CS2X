namespace CS2X
{
    /// <summary>
    /// What every shader derives from. A class that derives from it and is marked [ShaderEmit]
    /// is one shader program: its method marked [Vertex] is the function of the vertex stage,
    /// its method marked [Pixel] the function of the pixel stage, its fields are the constants,
    /// textures and samplers the program is given, and its other methods are functions of the
    /// program. A shader can derive from another shader: the program is then the class with
    /// everything of the classes it derives from, as if it were written in one class. A virtual
    /// method is the override of the class that is written out, and base.Method() is the method
    /// of the base class; there is no table of methods in a shader.
    ///
    /// The functions of a shader are static methods of this class, under the names of HLSL in
    /// C# case (lerp is Lerp, frac is Frac, mul is Mul), so a shader calls them by name and
    /// anything else as Shader.Lerp, and its source is the same for every shader language. They
    /// are in Intrinsics.cs. In HLSL each is the function itself: CS2X writes the call and adds
    /// nothing. In GLSL and in the Metal Shading Language each is the function its attribute
    /// names (mix, fract), or, where the language has no such function, what the attribute
    /// writes it with.
    /// </summary>
    public abstract partial class Shader
    {
        protected Shader()
        {
        }

        /// <summary>
        /// Ends the pixel function here for this pixel, which is then not written: the statement
        /// discard of HLSL and of GLSL, the function discard_fragment of the Metal Shading Language.
        /// </summary>
#if CS2X_SHADER
        [Hlsl("discard"), Glsl("discard"), Msl("discard_fragment")]
        public static extern void Discard();
#else
        public static void Discard() { throw new System.NotSupportedException("Shader.Discard cannot run on the CPU."); }
#endif

        /// <summary>
        /// In a mesh function: how many vertices and how many primitives its group writes, which
        /// it says before it writes one. Called in the mesh function itself, once at most on any
        /// way through it. (SetMeshOutputCounts of HLSL, SetMeshOutputsEXT of GLSL; MSL is told
        /// the primitives alone, set_primitive_count.)
        /// </summary>
#if CS2X_SHADER
        [Hlsl("SetMeshOutputCounts"), Glsl("SetMeshOutputsEXT"), Msl("cs2x_mesh.set_primitive_count($2)")]
        [ShaderModel(6, 5), GlslVersion(450, 0), MetalVersion(3, 0)]
        public static extern void SetMeshOutputCounts(uint vertices, uint primitives);
#else
        public static void SetMeshOutputCounts(uint vertices, uint primitives) { throw new System.NotSupportedException("Shader.SetMeshOutputCounts cannot run on the CPU."); }
#endif

        /// <summary>
        /// In an amplification function: how many groups of the mesh function run, in each of
        /// three directions, which also ends the amplification function for the thread. Called in
        /// the amplification function itself, by every thread of the group with the same numbers
        /// and once on any way through it. The mesh function is given what the amplification
        /// function wrote into its "ref" struct. (DispatchMesh of HLSL, EmitMeshTasksEXT of GLSL,
        /// set_threadgroups_per_grid of MSL.)
        /// </summary>
#if CS2X_SHADER
        [Hlsl("DispatchMesh"), Glsl("EmitMeshTasksEXT"), Msl("cs2x_grid.set_threadgroups_per_grid(uint3($1, $2, $3))")]
        [ShaderModel(6, 5), GlslVersion(450, 0), MetalVersion(3, 0)]
        public static extern void DispatchMesh(uint x, uint y, uint z);
#else
        public static void DispatchMesh(uint x, uint y, uint z) { throw new System.NotSupportedException("Shader.DispatchMesh cannot run on the CPU."); }
#endif
    }
}
