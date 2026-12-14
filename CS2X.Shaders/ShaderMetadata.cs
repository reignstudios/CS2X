using System;

namespace CS2X.Shaders
{
    /// <summary>
    /// What a shader exposes, as <see cref="ShaderMetadataReader"/> read it from a metadata file.
    /// No array and no text of it is null.
    /// </summary>
    public struct ShaderMetadata
    {
        /// <summary>The version of the file format the metadata was read from.</summary>
        public int FormatVersion;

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

        /// <summary>True when the shader has the stage; <paramref name="info"/> is then that stage.</summary>
        public bool TryGetStage(ShaderStage stage, out ShaderStageInfo info)
        {
            for (int i = 0; i < Stages.Length; i++)
            {
                if (Stages[i].Stage == stage)
                {
                    info = Stages[i];
                    return true;
                }
            }
            info = default;
            return false;
        }

        /// <summary>The index of the constant buffer with this name in <see cref="ConstantBuffers"/>, or -1.</summary>
        public int FindConstantBuffer(string name)
        {
            for (int i = 0; i < ConstantBuffers.Length; i++)
            {
                if (string.Equals(ConstantBuffers[i].Name, name, StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Finds a constant by name in every constant buffer. True when there is one:
        /// <paramref name="buffer"/> is then the index of its buffer in <see cref="ConstantBuffers"/>.
        /// </summary>
        public bool TryGetConstant(string name, out int buffer, out ShaderConstant constant)
        {
            for (int i = 0; i < ConstantBuffers.Length; i++)
            {
                ShaderConstant[] constants = ConstantBuffers[i].Constants;
                for (int j = 0; j < constants.Length; j++)
                {
                    if (string.Equals(constants[j].Name, name, StringComparison.Ordinal))
                    {
                        buffer = i;
                        constant = constants[j];
                        return true;
                    }
                }
            }
            buffer = -1;
            constant = default;
            return false;
        }

        /// <summary>The index of the texture with this name in <see cref="Textures"/>, or -1.</summary>
        public int FindTexture(string name)
        {
            for (int i = 0; i < Textures.Length; i++)
            {
                if (string.Equals(Textures[i].Name, name, StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        /// <summary>The index of the sampler with this name in <see cref="Samplers"/>, or -1.</summary>
        public int FindSampler(string name)
        {
            for (int i = 0; i < Samplers.Length; i++)
            {
                if (string.Equals(Samplers[i].Name, name, StringComparison.Ordinal)) return i;
            }
            return -1;
        }
    }

    /// <summary>What <see cref="ShaderMetadataReader"/> throws for data that is no shader metadata, or that it cannot read.</summary>
    public sealed class ShaderMetadataException : Exception
    {
        public ShaderMetadataException(string message) : base(message)
        {
        }
    }
}
