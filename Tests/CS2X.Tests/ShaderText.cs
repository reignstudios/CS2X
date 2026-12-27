using System.Globalization;
using System.Text;
using CS2X.Shaders;

namespace CS2X.Tests
{
    /// <summary>
    /// A shader as text a person reads: one line for each stage, element, constant buffer,
    /// constant, texture and sampler, and for the file of a shader one more for each compiled
    /// program. The tests compare it with the expected metadata of a shader project
    /// (<c>*.metadata.txt</c>). It is no format: <c>CS2X.Shaders</c> saves and loads a shader
    /// as its binary file alone (<see cref="ShaderBinaryFormat"/>) and has no text form, so
    /// this lives with the tests, and nothing reads the text back.
    /// </summary>
    internal static class ShaderText
    {
        /// <summary>The file of a shader: its format version, its metadata, and the stage and the size of each compiled program.</summary>
        public static string Describe(in ShaderBinary binary)
        {
            var text = new StringBuilder();
            text.Append("shader file, format ").Append(Number(binary.FormatVersion)).Append('\n');
            text.Append(Describe(binary.Metadata));
            foreach (ShaderProgram program in binary.Programs)
            {
                text.Append("program ").Append(StageName(program.Stage)).Append(": ").Append(Number(program.Code.Length)).Append(" bytes\n");
            }
            return text.ToString();
        }

        /// <summary>What a shader exposes.</summary>
        public static string Describe(in ShaderMetadata metadata)
        {
            var text = new StringBuilder();
            text.Append("shader ").Append(metadata.Name).Append(" (").Append(metadata.Language).Append(' ').Append(metadata.LanguageVersion).Append(", ").Append(ApiName(metadata.Api, metadata.ApiMajor, metadata.ApiMinor)).Append(")\n");

            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                text.Append("stage ").Append(StageName(stage.Stage)).Append(": ").Append(stage.EntryPoint);
                if (stage.Profile.Length > 0) text.Append(", ").Append(stage.Profile);
                // The version of a stage is written where it is another than the one of the shader (Direct3D 9: --arch-vs, --arch-ps).
                if (stage.LanguageVersion != metadata.LanguageVersion) text.Append(", ").Append(metadata.Language).Append(' ').Append(stage.LanguageVersion);
                text.Append('\n');
                // The numbers the program has to put into constant registers for the stage (Direct3D 8: a vertex shader).
                foreach (ShaderLiteral literal in stage.Literals)
                {
                    text.Append("  literal: register ").Append(Number(literal.Register));
                    foreach (float each in new[] { literal.X, literal.Y, literal.Z, literal.W }) text.Append(' ').Append(each.ToString("R", CultureInfo.InvariantCulture));
                    text.Append('\n');
                }
            }

            // Direct3D has no sets, bindings or locations: what the fields hold there is not written.
            bool bound = metadata.Api != ShaderApi.Direct3D;
            Elements(text, "vertex input", metadata.VertexInputs, streams: true, bound, registers: metadata.Api == ShaderApi.Direct3D && metadata.ApiMajor == 8);
            Elements(text, "vertex output", metadata.VertexOutputs, streams: false, bound);
            Elements(text, "pixel output", metadata.PixelOutputs, streams: false, bound);

            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
            {
                text.Append("constant buffer ").Append(buffer.Name).Append(": ");
                text.Append(buffer.Slot >= 0 ? "slot " + Number(buffer.Slot) : "register " + Number(buffer.Register));
                if (bound) Binding(text, buffer.Set, buffer.Binding);
                text.Append(", ").Append(Number(buffer.Size)).Append(" bytes, ").Append(Stages(buffer.Stages)).Append('\n');
                foreach (ShaderConstant constant in buffer.Constants) Constant(text, "  ", constant);
            }

            if (metadata.Constants.Length > 0)
            {
                text.Append("constants: ");
                if (metadata.ConstantsSlot >= 0)
                {
                    text.Append("slot ").Append(Number(metadata.ConstantsSlot));
                    if (bound) Binding(text, metadata.ConstantsSet, metadata.ConstantsBinding);
                    text.Append(", ").Append(Number(metadata.ConstantsSize)).Append(" bytes");
                }
                else
                {
                    text.Append("set by register");
                }
                text.Append('\n');
                foreach (ShaderConstant constant in metadata.Constants) Constant(text, "  ", constant);
            }

            foreach (ShaderTextureInfo texture in metadata.Textures)
            {
                text.Append("texture ").Append(texture.Name).Append(": ").Append(texture.Kind.ToString()).Append(", slot ").Append(Number(texture.Slot));
                if (bound) Binding(text, texture.Set, texture.Binding);
                text.Append(", ").Append(Stages(texture.Stages)).Append('\n');
            }
            foreach (ShaderSamplerInfo sampler in metadata.Samplers)
            {
                text.Append("sampler ").Append(sampler.Name).Append(": slot ").Append(Number(sampler.Slot));
                if (bound) Binding(text, sampler.Set, sampler.Binding);
                text.Append(", ").Append(Stages(sampler.Stages));
                if (sampler.Texture.Length > 0) text.Append(", of texture ").Append(sampler.Texture);
                text.Append('\n');
            }
            return text.ToString();
        }

        private static void Elements(StringBuilder text, string kind, ShaderElement[] elements, bool streams, bool bound, bool registers = false)
        {
            foreach (ShaderElement element in elements)
            {
                text.Append(kind).Append(' ').Append(element.Name).Append(": ").Append(element.Type.ToString()).Append(' ');
                text.Append(element.Semantic).Append(Number(element.SemanticIndex));
                if (streams) text.Append(", stream ").Append(Number(element.Stream));
                text.Append(", offset ").Append(Number(element.Offset));
                if (bound && element.Location >= 0) text.Append(", location ").Append(Number(element.Location));
                // Direct3D 8: the input register the vertex program reads the element from.
                if (registers && element.Location >= 0) text.Append(", register ").Append(Number(element.Location));
                text.Append('\n');
            }
        }

        /// <summary>", set 0 binding 3" where the graphics API binds by them.</summary>
        private static void Binding(StringBuilder text, int set, int binding)
        {
            if (binding >= 0) text.Append(", set ").Append(Number(set)).Append(" binding ").Append(Number(binding));
        }

        /// <summary>"Direct3D 11", "Direct3D 10.1", "Vulkan 1.2", "OpenGL 3.3", "OpenGL ES 3.0".</summary>
        private static string ApiName(ShaderApi api, int major, int minor)
        {
            string version = Number(major) + "." + Number(minor);
            switch (api)
            {
                case ShaderApi.Direct3D: return "Direct3D " + (minor == 0 ? Number(major) : version);
                case ShaderApi.Vulkan: return "Vulkan " + version;
                case ShaderApi.OpenGL: return "OpenGL " + version;
                case ShaderApi.OpenGLES: return "OpenGL ES " + version;
                case ShaderApi.Metal: return "Metal " + version;
                default: return "graphics API " + Number((int)api) + " " + version;
            }
        }

        private static void Constant(StringBuilder text, string indent, ShaderConstant constant)
        {
            text.Append(indent).Append(constant.Name).Append(": ").Append(constant.Type.ToString());
            if (constant.ArrayLength > 0) text.Append('[').Append(Number(constant.ArrayLength)).Append(']');
            if (constant.Register >= 0)
            {
                text.Append(", register ").Append(Number(constant.Register));
                if (constant.RegisterCount > 1) text.Append(" to ").Append(Number(constant.Register + constant.RegisterCount - 1));
            }
            else
            {
                text.Append(", offset ").Append(Number(constant.Offset));
            }
            text.Append(", ").Append(Number(constant.Size)).Append(" bytes, ").Append(Stages(constant.Stages));
            if (constant.DefaultValue.Length > 0)
            {
                text.Append(", default");
                foreach (byte each in constant.DefaultValue) text.Append(' ').Append(each.ToString("X2", CultureInfo.InvariantCulture));
            }
            text.Append('\n');
        }

        private static string StageName(ShaderStage stage) => stage == ShaderStage.Vertex ? "vertex" : "pixel";

        private static string Stages(ShaderStages stages)
        {
            switch (stages)
            {
                case ShaderStages.Vertex: return "vertex";
                case ShaderStages.Pixel: return "pixel";
                case ShaderStages.All: return "vertex and pixel";
                default: return "unused";
            }
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
