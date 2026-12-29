using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CS2X.Shaders;

namespace CS2X.Tests
{
    /// <summary>
    /// A shader as text a person reads: one line for each stage, element, constant buffer,
    /// constant, texture, sampler, buffer, acceleration structure and hit group, and for the
    /// file of a shader one more for each compiled program. The tests compare it with the expected metadata of a shader project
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
            for (int i = 0; i < binary.Programs.Length; i++)
            {
                // A program is named by the stages it is the program of.
                var stages = new List<string>();
                foreach (ShaderStageInfo stage in binary.Metadata.Stages)
                {
                    if (stage.Program == i) stages.Add(StageName(stage.Stage));
                }
                text.Append("program ").Append(stages.Count > 0 ? string.Join(", ", stages) : "of no stage").Append(": ").Append(Number(binary.Programs[i].Code.Length)).Append(" bytes\n");
            }
            return text.ToString();
        }

        /// <summary>
        /// The file of a shader that has its metadata and no program: what a test writes of a
        /// shader no compiler has compiled. Its stages name no program.
        /// </summary>
        public static byte[] MetadataAlone(ShaderMetadataDesc metadata)
        {
            if (metadata.Stages != null)
            {
                metadata.Stages = (ShaderStageInfo[])metadata.Stages.Clone();
                for (int i = 0; i < metadata.Stages.Length; i++) metadata.Stages[i].Program = -1;
            }
            return ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = metadata });
        }

        /// <summary>What a shader exposes.</summary>
        public static string Describe(in ShaderMetadata metadata)
        {
            var text = new StringBuilder();
            text.Append("shader ").Append(metadata.Name).Append(" (").Append(metadata.Language).Append(' ').Append(metadata.LanguageVersion).Append(", ").Append(ApiName(metadata.Api, metadata.ApiMajor, metadata.ApiMinor)).Append(")\n");

            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                text.Append("stage ").Append(StageName(stage.Stage)).Append(": ").Append(stage.EntryPoint);
                // The method of C#, for a stage a shader has several of and whose source starts somewhere else ("main").
                // A stage of ray tracing is one function of several of its kind, so the text says which where the entry point does not.
                if (stage.Stage >= ShaderStage.RayGeneration && !string.IsNullOrEmpty(stage.Name) && stage.Name != stage.EntryPoint) text.Append(" of ").Append(stage.Name);
                if (stage.Profile.Length > 0) text.Append(", ").Append(stage.Profile);
                // The version of a stage is written where it is another than the one of the shader (Direct3D 9: --arch-vs, --arch-ps).
                if (stage.LanguageVersion != metadata.LanguageVersion) text.Append(", ").Append(metadata.Language).Append(' ').Append(stage.LanguageVersion);
                if (stage.GroupSizeX != 0 || stage.GroupSizeY != 0 || stage.GroupSizeZ != 0)
                {
                    text.Append(", groups of ").Append(Number(stage.GroupSizeX)).Append(" by ").Append(Number(stage.GroupSizeY)).Append(" by ").Append(Number(stage.GroupSizeZ));
                }
                if (stage.InputPrimitive != ShaderPrimitive.None) text.Append(", reads ").Append(stage.InputPrimitive.ToString());
                if (stage.InputControlPoints != 0) text.Append(" of ").Append(Number(stage.InputControlPoints)).Append(" control points");
                if (stage.OutputPrimitive != ShaderPrimitive.None) text.Append(", writes ").Append(stage.OutputPrimitive.ToString());
                if (stage.OutputControlPoints != 0) text.Append(", ").Append(Number(stage.OutputControlPoints)).Append(" control points written");
                if (stage.MaxVertices != 0) text.Append(", at most ").Append(Number(stage.MaxVertices)).Append(" vertices");
                if (stage.MaxPrimitives != 0) text.Append(", at most ").Append(Number(stage.MaxPrimitives)).Append(" primitives");
                if (stage.PatchDomain != ShaderPatchDomain.None) text.Append(", domain ").Append(stage.PatchDomain.ToString());
                if (stage.Partitioning != ShaderPartitioning.None) text.Append(", partitioning ").Append(stage.Partitioning.ToString());
                if (stage.Clockwise) text.Append(", clockwise");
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
                text.Append("texture ").Append(texture.Name).Append(": ").Append(texture.Kind.ToString());
                // A texture that is only read says nothing more: that is every texture of a shader that writes none.
                if (texture.Access != ShaderAccess.Read) text.Append(", ").Append(Access(texture.Access)).Append(", ").Append(texture.Format.ToString());
                text.Append(", slot ").Append(Number(texture.Slot));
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
            foreach (ShaderBufferInfo buffer in metadata.Buffers)
            {
                text.Append("buffer ").Append(buffer.Name).Append(": ").Append(Access(buffer.Access)).Append(", slot ").Append(Number(buffer.Slot));
                if (bound) Binding(text, buffer.Set, buffer.Binding);
                text.Append(", ").Append(Number(buffer.Stride)).Append(" bytes an element, ").Append(Stages(buffer.Stages)).Append('\n');
                foreach (ShaderConstant field in buffer.Fields) Constant(text, "  ", field);
            }
            foreach (ShaderAccelerationStructureInfo scene in metadata.AccelerationStructures)
            {
                text.Append("acceleration structure ").Append(scene.Name).Append(": slot ").Append(Number(scene.Slot));
                if (bound) Binding(text, scene.Set, scene.Binding);
                text.Append(", ").Append(Stages(scene.Stages)).Append('\n');
            }
            foreach (ShaderHitGroup group in metadata.HitGroups)
            {
                text.Append("hit group ").Append(group.Name).Append(':');
                foreach ((string word, int stage) in new[] { ("closest hit", group.ClosestHit), ("any hit", group.AnyHit), ("intersection", group.Intersection) })
                {
                    if (stage >= 0) text.Append(' ').Append(word).Append(' ').Append(string.IsNullOrEmpty(metadata.Stages[stage].Name) ? metadata.Stages[stage].EntryPoint : metadata.Stages[stage].Name).Append(',');
                }
                text.Length--;
                text.Append('\n');
            }
            // The size of a payload is what an amplification function hands the mesh function in a shader with one, and what rays carry in a shader of ray tracing functions.
            if (metadata.MaxPayloadSize != 0 && metadata.TryGetStage(ShaderStage.Amplification, out _) && !metadata.TryGetStage(ShaderStage.RayGeneration, out _))
            {
                text.Append("handed to the mesh function: ").Append(Number(metadata.MaxPayloadSize)).Append(" bytes\n");
            }
            else if (metadata.MaxPayloadSize != 0 || metadata.MaxAttributeSize != 0)
            {
                text.Append("rays: payload of at most ").Append(Number(metadata.MaxPayloadSize)).Append(" bytes, attributes of at most ").Append(Number(metadata.MaxAttributeSize)).Append(" bytes\n");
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
            text.Append(indent).Append(constant.Name.Length > 0 ? constant.Name : "(the element)").Append(": ").Append(constant.Type.ToString());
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

        /// <summary>The name of a stage in lower case, with a space where it has two words: "vertex", "closest hit".</summary>
        public static string StageName(ShaderStage stage)
        {
            switch (stage)
            {
                case ShaderStage.RayGeneration: return "ray generation";
                case ShaderStage.AnyHit: return "any hit";
                case ShaderStage.ClosestHit: return "closest hit";
                default: return stage.ToString().ToLowerInvariant();
            }
        }

        private static string Access(ShaderAccess access)
        {
            switch (access)
            {
                case ShaderAccess.Read: return "read";
                case ShaderAccess.Write: return "written";
                default: return "read and written";
            }
        }

        /// <summary>The stages that use something: "vertex", "vertex and pixel", "vertex, pixel and compute", and "unused" for none.</summary>
        private static string Stages(ShaderStages stages)
        {
            var names = new List<string>();
            for (int stage = 0; stage < 32; stage++)
            {
                if (((uint)stages & (1u << stage)) != 0) names.Add(StageName((ShaderStage)stage));
            }
            if (names.Count == 0) return "unused";
            if (names.Count == 1) return names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
