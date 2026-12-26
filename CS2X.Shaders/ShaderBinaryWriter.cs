using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>Writes what a <see cref="ShaderBinaryDesc"/> says as the file of a shader (<see cref="ShaderBinaryFormat"/>).</summary>
    public static class ShaderBinaryWriter
    {
        /// <summary>The bytes of the file. Needs no file system.</summary>
        /// <exception cref="ArgumentException">Two programs are for one stage, or a text or a list is longer than the format holds.</exception>
        public static byte[] Write(in ShaderBinaryDesc desc)
        {
            ShaderProgram[] programs = desc.Programs ?? Array.Empty<ShaderProgram>();
            if (programs.Length > ShaderBinaryFormat.MaxCount) throw new ArgumentException($"The file of a shader holds at most {ShaderBinaryFormat.MaxCount} programs; there are {programs.Length}.");
            for (int i = 0; i < programs.Length; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (programs[j].Stage == programs[i].Stage) throw new ArgumentException($"The file of a shader holds one program for a stage; two are for the stage {programs[i].Stage}.");
                }
            }

            var metadata = new List<byte>(512);
            WriteMetadata(metadata, desc.Metadata);

            // The header, then the metadata, then the programs, each part at a multiple of 8.
            int position = Align(ShaderBinaryFormat.HeaderSize + programs.Length * ShaderBinaryFormat.ProgramEntrySize);
            int metadataStart = position;
            position = checked(position + metadata.Count);
            var starts = new int[programs.Length];
            for (int i = 0; i < programs.Length; i++)
            {
                starts[i] = Align(position);
                position = checked(starts[i] + (programs[i].Code?.Length ?? 0));
            }

            var output = new List<byte>(position);
            output.Add(ShaderBinaryFormat.Magic0);
            output.Add(ShaderBinaryFormat.Magic1);
            output.Add(ShaderBinaryFormat.Magic2);
            output.Add(ShaderBinaryFormat.Magic3);
            WriteUInt16(output, ShaderBinaryFormat.Version);
            WriteUInt16(output, programs.Length);
            WriteInt32(output, position);
            WriteInt32(output, metadataStart);
            WriteInt32(output, metadata.Count);
            for (int i = 0; i < programs.Length; i++)
            {
                output.Add((byte)programs[i].Stage);
                output.Add(0);
                output.Add(0);
                output.Add(0);
                WriteInt32(output, starts[i]);
                WriteInt32(output, programs[i].Code?.Length ?? 0);
            }

            Fill(output, metadataStart);
            output.AddRange(metadata);
            for (int i = 0; i < programs.Length; i++)
            {
                Fill(output, starts[i]);
                if (programs[i].Code != null) output.AddRange(programs[i].Code);
            }
            return output.ToArray();
        }

        public static void Write(in ShaderBinaryDesc desc, Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            byte[] data = Write(desc);
            stream.Write(data, 0, data.Length);
        }

        public static void Write(in ShaderBinaryDesc desc, string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            File.WriteAllBytes(path, Write(desc));
        }

        private static int Align(int position)
        {
            return checked(position + ShaderBinaryFormat.Alignment - 1) / ShaderBinaryFormat.Alignment * ShaderBinaryFormat.Alignment;
        }

        private static void Fill(List<byte> output, int until)
        {
            while (output.Count < until) output.Add(0);
        }

        private static void WriteMetadata(List<byte> output, in ShaderMetadataDesc desc)
        {
            WriteText(output, desc.Name);
            WriteText(output, desc.Language);
            WriteText(output, desc.LanguageVersion);
            output.Add((byte)desc.Api);

            ShaderStageInfo[] stages = desc.Stages ?? Array.Empty<ShaderStageInfo>();
            WriteCount(output, stages.Length, "stages");
            foreach (ShaderStageInfo stage in stages)
            {
                output.Add((byte)stage.Stage);
                WriteText(output, stage.EntryPoint);
                WriteText(output, stage.Profile);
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
                WriteInt32(output, buffer.Set);
                WriteInt32(output, buffer.Binding);
                WriteConstants(output, buffer.Constants, "constants of a buffer");
            }

            WriteConstants(output, desc.Constants, "constants");
            WriteInt32(output, desc.ConstantsSlot);
            WriteInt32(output, desc.ConstantsSize);
            WriteInt32(output, desc.ConstantsSet);
            WriteInt32(output, desc.ConstantsBinding);

            ShaderTextureInfo[] textures = desc.Textures ?? Array.Empty<ShaderTextureInfo>();
            WriteCount(output, textures.Length, "textures");
            foreach (ShaderTextureInfo texture in textures)
            {
                WriteText(output, texture.Name);
                output.Add((byte)texture.Kind);
                WriteInt32(output, texture.Slot);
                output.Add((byte)texture.Stages);
                WriteInt32(output, texture.Set);
                WriteInt32(output, texture.Binding);
            }

            ShaderSamplerInfo[] samplers = desc.Samplers ?? Array.Empty<ShaderSamplerInfo>();
            WriteCount(output, samplers.Length, "samplers");
            foreach (ShaderSamplerInfo sampler in samplers)
            {
                WriteText(output, sampler.Name);
                WriteInt32(output, sampler.Slot);
                output.Add((byte)sampler.Stages);
                WriteText(output, sampler.Texture);
                WriteInt32(output, sampler.Set);
                WriteInt32(output, sampler.Binding);
            }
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
                WriteInt32(output, element.Location);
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
            if (count > ShaderBinaryFormat.MaxCount) throw new ArgumentException($"The file of a shader holds at most {ShaderBinaryFormat.MaxCount} {what}; there are {count}.");
            WriteUInt16(output, count);
        }

        private static void WriteText(List<byte> output, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
            if (bytes.Length > ShaderBinaryFormat.MaxCount) throw new ArgumentException($"A text of the file of a shader is at most {ShaderBinaryFormat.MaxCount} bytes long; one is {bytes.Length}.");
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
