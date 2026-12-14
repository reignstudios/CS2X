namespace CS2X.Shaders
{
    /// <summary>
    /// What is saved about a shader: everything a program needs to know to use it, and where each
    /// part lies (slots, offsets, sizes). Whoever compiles a shader fills one in and gives it to
    /// <see cref="ShaderMetadataWriter"/>. Nothing here belongs to one shader language.
    ///
    /// An array that is left null is saved as an empty one, and so is a text.
    /// </summary>
    public struct ShaderMetadataDesc
    {
        /// <summary>The name of the shader.</summary>
        public string Name;

        /// <summary>The language the shader was written to, in lower case: "hlsl".</summary>
        public string Language;

        /// <summary>The version of that language: "5.0".</summary>
        public string LanguageVersion;

        public ShaderStageInfo[] Stages;

        /// <summary>The vertex stream: what the vertex stage reads for each vertex.</summary>
        public ShaderElement[] VertexInputs;

        /// <summary>What the vertex stage writes and the pixel stage reads.</summary>
        public ShaderElement[] VertexOutputs;

        /// <summary>What the pixel stage writes.</summary>
        public ShaderElement[] PixelOutputs;

        public ShaderConstantBuffer[] ConstantBuffers;
        public ShaderTextureInfo[] Textures;
        public ShaderSamplerInfo[] Samplers;
    }
}
