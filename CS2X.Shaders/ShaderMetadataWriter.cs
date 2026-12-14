using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>Writes what a <see cref="ShaderMetadataDesc"/> says as a metadata file (<see cref="ShaderMetadataFormat"/>).</summary>
    public static class ShaderMetadataWriter
    {
        /// <summary>The bytes of the metadata file. Needs no file system.</summary>
        public static byte[] Write(in ShaderMetadataDesc desc)
        {
            var output = new List<byte>(512);
            output.Add(ShaderMetadataFormat.Magic0);
            output.Add(ShaderMetadataFormat.Magic1);
            output.Add(ShaderMetadataFormat.Magic2);
            output.Add(ShaderMetadataFormat.Magic3);
            WriteUInt16(output, ShaderMetadataFormat.Version);

            WriteText(output, desc.Name);
            WriteText(output, desc.Language);
            WriteText(output, desc.LanguageVersion);

            ShaderStageInfo[] stages = desc.Stages ?? Array.Empty<ShaderStageInfo>();
            WriteCount(output, stages.Length, "stages");
            foreach (ShaderStageInfo stage in stages)
            {
                output.Add((byte)stage.Stage);
                WriteText(output, stage.EntryPoint);
                WriteText(output, stage.Profile);
                WriteText(output, stage.SourceFile);
                WriteText(output, stage.CompiledFile);
            }

            WriteElements(output, desc.VertexInputs, "vertex inputs");
            WriteElements(output, desc.VertexOutputs, "vertex outputs");
            WriteElements(output, desc.PixelOutputs, "pixel outputs");

            ShaderConstantBuffer[] buffers = desc.ConstantBuffers ?? Array.Empty<ShaderConstantBuffer>();
            WriteCount(output, buffers.Length, "constant buffers");
            foreach (ShaderConstantBuffer buffer in buffers)
            {
                WriteText(output, buffer.Name);
                WriteInt32(output, buffer.Slot);
                WriteInt32(output, buffer.Register);
                WriteInt32(output, buffer.Size);
                output.Add((byte)buffer.Stages);
                WriteConstants(output, buffer.Constants, "constants of a buffer");
            }

            WriteConstants(output, desc.Constants, "constants");
            WriteInt32(output, desc.ConstantsSlot);
            WriteInt32(output, desc.ConstantsSize);

            ShaderTextureInfo[] textures = desc.Textures ?? Array.Empty<ShaderTextureInfo>();
            WriteCount(output, textures.Length, "textures");
            foreach (ShaderTextureInfo texture in textures)
            {
                WriteText(output, texture.Name);
                output.Add((byte)texture.Kind);
                WriteInt32(output, texture.Slot);
                output.Add((byte)texture.Stages);
            }

            ShaderSamplerInfo[] samplers = desc.Samplers ?? Array.Empty<ShaderSamplerInfo>();
            WriteCount(output, samplers.Length, "samplers");
            foreach (ShaderSamplerInfo sampler in samplers)
            {
                WriteText(output, sampler.Name);
                WriteInt32(output, sampler.Slot);
                output.Add((byte)sampler.Stages);
                WriteText(output, sampler.Texture);
            }

            return output.ToArray();
        }

        public static void Write(in ShaderMetadataDesc desc, Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            byte[] data = Write(desc);
            stream.Write(data, 0, data.Length);
        }

        public static void Write(in ShaderMetadataDesc desc, string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            File.WriteAllBytes(path, Write(desc));
        }

        private static void WriteElements(List<byte> output, ShaderElement[] elements, string what)
        {
            elements ??= Array.Empty<ShaderElement>();
            WriteCount(output, elements.Length, what);
            foreach (ShaderElement element in elements)
            {
                WriteText(output, element.Name);
                WriteText(output, element.Semantic);
                WriteInt32(output, element.SemanticIndex);
                WriteType(output, element.Type);
                WriteInt32(output, element.Stream);
                WriteInt32(output, element.Offset);
            }
        }

        private static void WriteConstants(List<byte> output, ShaderConstant[] constants, string what)
        {
            constants ??= Array.Empty<ShaderConstant>();
            WriteCount(output, constants.Length, what);
            foreach (ShaderConstant constant in constants)
            {
                WriteText(output, constant.Name);
                WriteType(output, constant.Type);
                WriteInt32(output, constant.Offset);
                WriteInt32(output, constant.Size);
                WriteInt32(output, constant.ArrayLength);
                WriteInt32(output, constant.Register);
                WriteInt32(output, constant.RegisterCount);
                output.Add((byte)constant.Stages);
                byte[] value = constant.DefaultValue ?? Array.Empty<byte>();
                WriteInt32(output, value.Length);
                output.AddRange(value);
            }
        }

        private static void WriteType(List<byte> output, ShaderValueType type)
        {
            output.Add((byte)type.Scalar);
            output.Add(type.Rows);
            output.Add(type.Columns);
        }

        private static void WriteCount(List<byte> output, int count, string what)
        {
            if (count > ShaderMetadataFormat.MaxCount) throw new ArgumentException($"A shader metadata file holds at most {ShaderMetadataFormat.MaxCount} {what}; there are {count}.");
            WriteUInt16(output, count);
        }

        private static void WriteText(List<byte> output, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
            if (bytes.Length > ShaderMetadataFormat.MaxCount) throw new ArgumentException($"A text of a shader metadata file is at most {ShaderMetadataFormat.MaxCount} bytes long; one is {bytes.Length}.");
            WriteUInt16(output, bytes.Length);
            output.AddRange(bytes);
        }

        private static void WriteUInt16(List<byte> output, int value)
        {
            output.Add((byte)value);
            output.Add((byte)(value >> 8));
        }

        private static void WriteInt32(List<byte> output, int value)
        {
            output.Add((byte)value);
            output.Add((byte)(value >> 8));
            output.Add((byte)(value >> 16));
            output.Add((byte)(value >> 24));
        }
    }
}
