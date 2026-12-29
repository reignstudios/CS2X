namespace CS2X.Shaders
{
    /// <summary>
    /// What is saved about a shader: everything a program needs to know to use it, and where each
    /// part lies (slots, offsets, sizes). Whoever compiles a shader fills one in and gives it,
    /// with the compiled programs, to <see cref="ShaderBinaryWriter"/> (<see cref="ShaderBinaryDesc"/>).
    /// Nothing here belongs to one shader language.
    ///
    /// An array that is left null is saved as an empty one, and so is a text.
    /// </summary>
    public struct ShaderMetadataDesc
    {
        /// <summary>The name of the shader.</summary>
        public string Name;

        /// <summary>The language the shader was written to, in lower case: "hlsl".</summary>
        public string Language;

        /// <summary>
        /// The version of that language: "5.0". Where the stages were built for different
        /// versions it is the lower of them, what every stage has, and each stage says its own
        /// (<see cref="ShaderStageInfo.LanguageVersion"/>).
        /// </summary>
        public string LanguageVersion;

        /// <summary>
        /// The graphics API the shader was built for. It says what a program of the file is
        /// (<see cref="ShaderProgram.Code"/>) and which of the numbers here the API goes by:
        /// slots and semantics for Direct3D, sets, bindings and locations for Vulkan, slots
        /// (the binding points of uniform blocks and the texture units), locations and names
        /// for OpenGL and OpenGL ES, slots (the index of a buffer, a texture and a sampler) for Metal.
        /// </summary>
        public ShaderApi Api;

        /// <summary>The major version of that API the shader was built for: 9 for Direct3D 9, 3 for OpenGL 3.3.</summary>
        public int ApiMajor;

        /// <summary>The minor version of that API: 0 for Direct3D 9, 1 for Direct3D 10.1, 3 for OpenGL 3.3.</summary>
        public int ApiMinor;

        public ShaderStageInfo[] Stages;

        /// <summary>The vertex stream: what the vertex stage reads for each vertex.</summary>
        public ShaderElement[] VertexInputs;

        /// <summary>What the vertex stage writes and the pixel stage reads.</summary>
        public ShaderElement[] VertexOutputs;

        /// <summary>What the pixel stage writes.</summary>
        public ShaderElement[] PixelOutputs;

        /// <summary>The constant buffers: each is given to the shader as one piece of memory.</summary>
        public ShaderConstantBuffer[] ConstantBuffers;

        /// <summary>The constants that are in no constant buffer: a program sets each by itself.</summary>
        public ShaderConstant[] Constants;

        /// <summary>
        /// Where the platform keeps the constants of <see cref="Constants"/> in a buffer of its
        /// own all the same (Direct3D 10 and later: "$Globals"; GLSL: the uniform block
        /// "Globals"), the slot of that buffer; -1 where there is none.
        /// </summary>
        public int ConstantsSlot;

        /// <summary>The size of that buffer in bytes, or 0.</summary>
        public int ConstantsSize;

        /// <summary>The descriptor set of that buffer, where the graphics API has them (Vulkan), or -1.</summary>
        public int ConstantsSet;

        /// <summary>The binding of that buffer in <see cref="ConstantsSet"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int ConstantsBinding;

        public ShaderTextureInfo[] Textures;
        public ShaderSamplerInfo[] Samplers;

        /// <summary>The buffers of values of one type the shader reads or writes element by element.</summary>
        public ShaderBufferInfo[] Buffers;

        /// <summary>The scenes the shader traces rays in.</summary>
        public ShaderAccelerationStructureInfo[] AccelerationStructures;

        /// <summary>The hit groups of a shader with the stages of ray tracing.</summary>
        public ShaderHitGroup[] HitGroups;

        /// <summary>
        /// The bytes of the largest value a ray carries from stage to stage (its payload) in a
        /// shader with the stages of ray tracing; in a shader with an amplification function the
        /// bytes of what that function hands the mesh function, as the language of the shader
        /// lays it out; else 0.
        /// </summary>
        public int MaxPayloadSize;

        /// <summary>The bytes of the largest value an intersection hands to the hit stages in a shader with the stages of ray tracing, or 0.</summary>
        public int MaxAttributeSize;
    }
}
