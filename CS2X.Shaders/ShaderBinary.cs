using System;

namespace CS2X.Shaders
{
    /// <summary>
    /// A compiled program of a shader: the bytes the compiler of the shader language wrote,
    /// which the graphics API of the platform takes to create a stage. The stages of the
    /// metadata say which program is theirs (<see cref="ShaderStageInfo.Program"/>): a program
    /// is that of one stage, but where the compiler writes several stages as one (a library
    /// of Direct3D 12 with the stages of ray tracing).
    /// </summary>
    public struct ShaderProgram
    {
        /// <summary>The compiled program. Null is saved as no bytes; a program that was read is never null.</summary>
        public byte[] Code;
    }

    /// <summary>
    /// What is saved as the file of a shader (<see cref="ShaderBinaryFormat"/>): its metadata
    /// and the compiled program of each stage. Whoever compiles a shader fills one in and gives
    /// it to <see cref="ShaderBinaryWriter"/>.
    /// </summary>
    public struct ShaderBinaryDesc
    {
        public ShaderMetadataDesc Metadata;

        /// <summary>
        /// The compiled programs, which the stages of the metadata name by their index here
        /// (<see cref="ShaderStageInfo.Program"/>). Null is saved as none.
        /// </summary>
        public ShaderProgram[] Programs;
    }

    /// <summary>
    /// A shader as <see cref="ShaderBinaryReader"/> read it from its file: what it exposes and
    /// the compiled program of each stage. No array and no text of it is null.
    /// </summary>
    public struct ShaderBinary
    {
        /// <summary>The version of the file format the shader was read from.</summary>
        public int FormatVersion;

        /// <summary>What the shader exposes.</summary>
        public ShaderMetadata Metadata;

        /// <summary>
        /// The compiled programs, in the order of the file. The stages of the metadata name
        /// them by their index here (<see cref="ShaderStageInfo.Program"/>); a stage that was
        /// not compiled has none.
        /// </summary>
        public ShaderProgram[] Programs;

        /// <summary>
        /// True when the file has the compiled program of the stage; <paramref name="code"/>
        /// is then that program. Where the shader has several stages of the kind, it is the
        /// program of the first.
        /// </summary>
        public bool TryGetProgram(ShaderStage stage, out byte[] code)
        {
            ShaderStageInfo[] stages = Metadata.Stages;
            for (int i = 0; stages != null && i < stages.Length; i++)
            {
                if (stages[i].Stage == stage && stages[i].Program >= 0)
                {
                    code = Programs[stages[i].Program].Code;
                    return true;
                }
            }
            code = null;
            return false;
        }
    }

    /// <summary>What <see cref="ShaderBinaryReader"/> throws for data that is no file of a shader, or that it cannot read.</summary>
    public sealed class ShaderBinaryException : Exception
    {
        public ShaderBinaryException(string message) : base(message)
        {
        }
    }
}
