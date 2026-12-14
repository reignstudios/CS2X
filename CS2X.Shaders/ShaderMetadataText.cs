using System.Globalization;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>
    /// The metadata of a shader as text a person reads: one line for each stage, element,
    /// constant buffer, constant, texture and sampler. It is for tools, logs and tests. The
    /// metadata file itself is binary (<see cref="ShaderMetadataFormat"/>), and nothing reads
    /// this text back.
    /// </summary>
    public static class ShaderMetadataText
    {
        public static string Describe(in ShaderMetadata metadata)
        {
            var text = new StringBuilder();
            text.Append("shader ").Append(metadata.Name).Append(" (").Append(metadata.Language).Append(' ').Append(metadata.LanguageVersion);
            text.Append(", format ").Append(Number(metadata.FormatVersion)).Append(")\n");

            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                text.Append("stage ").Append(stage.Stage == ShaderStage.Vertex ? "vertex" : "pixel").Append(": ").Append(stage.EntryPoint);
                if (stage.Profile.Length > 0) text.Append(", ").Append(stage.Profile);
                if (stage.SourceFile.Length > 0) text.Append(", source ").Append(stage.SourceFile);
                if (stage.CompiledFile.Length > 0) text.Append(", compiled ").Append(stage.CompiledFile);
                text.Append('\n');
            }

            Elements(text, "vertex input", metadata.VertexInputs, streams: true);
            Elements(text, "vertex output", metadata.VertexOutputs, streams: false);
            Elements(text, "pixel output", metadata.PixelOutputs, streams: false);

            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
            {
                text.Append("constant buffer ").Append(buffer.Name).Append(": ");
                text.Append(buffer.Slot >= 0 ? "slot " + Number(buffer.Slot) : "register " + Number(buffer.Register));
                text.Append(", ").Append(Number(buffer.Size)).Append(" bytes, ").Append(Stages(buffer.Stages)).Append('\n');
                foreach (ShaderConstant constant in buffer.Constants) Constant(text, "  ", constant);
            }

            if (metadata.Constants.Length > 0)
            {
                text.Append("constants: ");
                text.Append(metadata.ConstantsSlot >= 0 ? "slot " + Number(metadata.ConstantsSlot) + ", " + Number(metadata.ConstantsSize) + " bytes" : "set by register");
                text.Append('\n');
                foreach (ShaderConstant constant in metadata.Constants) Constant(text, "  ", constant);
            }

            foreach (ShaderTextureInfo texture in metadata.Textures)
            {
                text.Append("texture ").Append(texture.Name).Append(": ").Append(texture.Kind.ToString()).Append(", slot ").Append(Number(texture.Slot));
                text.Append(", ").Append(Stages(texture.Stages)).Append('\n');
            }
            foreach (ShaderSamplerInfo sampler in metadata.Samplers)
            {
                text.Append("sampler ").Append(sampler.Name).Append(": slot ").Append(Number(sampler.Slot)).Append(", ").Append(Stages(sampler.Stages));
                if (sampler.Texture.Length > 0) text.Append(", of texture ").Append(sampler.Texture);
                text.Append('\n');
            }
            return text.ToString();
        }

        private static void Elements(StringBuilder text, string kind, ShaderElement[] elements, bool streams)
        {
            foreach (ShaderElement element in elements)
            {
                text.Append(kind).Append(' ').Append(element.Name).Append(": ").Append(element.Type.ToString()).Append(' ');
                text.Append(element.Semantic).Append(Number(element.SemanticIndex));
                if (streams) text.Append(", stream ").Append(Number(element.Stream));
                text.Append(", offset ").Append(Number(element.Offset)).Append('\n');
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
