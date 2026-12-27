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
    /// The functions of a shader are static methods of this class, so a shader calls them by
    /// name and anything else as Shader.Lerp. They are in Intrinsics.cs, under the names they
    /// have in CS2X.CoreLib.HLSL and CS2X.CoreLib.GLSL (Lerp, Frac, Mul), so that the source of
    /// a shader is the same for the three languages. Each is the function of the Metal Shading
    /// Language its [Native] attribute names (mix, fract), or, where the language has no such
    /// function, what the attribute writes it with.
    /// </summary>
    public abstract partial class Shader
    {
        protected Shader()
        {
        }

        /// <summary>Ends the pixel function here for this pixel, which is then not written. The function discard_fragment of the Metal Shading Language.</summary>
#if CS2X_METAL
        [Native("discard_fragment")]
        public static extern void Discard();
#else
        public static void Discard() { throw new System.NotSupportedException("Shader.Discard cannot run on the CPU."); }
#endif
    }
}
