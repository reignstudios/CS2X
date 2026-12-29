using System.Runtime.InteropServices;
using System.Text;
using CS2X.Shaders;

namespace CS2X.Tests;

/// <summary>What a test hands the driver to run a compute function with (<see cref="GlDriver.Compute"/>).</summary>
internal sealed class GlComputeRequest
{
    public string Source { get; init; } = "";

    /// <summary>The uniform blocks: the binding point of each, which the source says, and its bytes.</summary>
    public List<(int Slot, byte[] Bytes)> Blocks { get; } = new();

    /// <summary>The textures the function reads, of R8G8B8A8: the texture unit of each, which the source says, and the texels.</summary>
    public List<(int Slot, int Width, int Height, byte[] Texels)> Textures { get; } = new();

    /// <summary>The buffers of elements, which are shader storage blocks: the name, the binding point, the bytes it starts with, and whether its bytes are read back.</summary>
    public List<(string Name, int Slot, byte[] Bytes, bool Written)> Buffers { get; } = new();

    /// <summary>The textures the function writes: the name, the image unit, the size, the format, whether the function also reads it, and the texels it starts with.</summary>
    public List<(string Name, int Slot, int Width, int Height, ShaderTextureFormat Format, bool Reads, byte[] Texels)> Images { get; } = new();

    public int GroupsX { get; init; } = 1;
    public int GroupsY { get; init; } = 1;
    public int GroupsZ { get; init; } = 1;
}

/// <summary>What the driver made of a <see cref="GlComputeRequest"/>.</summary>
internal sealed class GlComputeResult
{
    /// <summary>What went wrong, or null: a stage the driver refused, an error of OpenGL.</summary>
    public string? Error { get; init; }

    /// <summary>Why this context cannot run the function or read back what it wrote, or null.</summary>
    public string? Unavailable { get; init; }

    /// <summary>What the function wrote, by the name of the buffer or the texture: the elements one after the other, the texels row by row.</summary>
    public Dictionary<string, byte[]> Written { get; } = new(StringComparer.Ordinal);
}

/// <summary>
/// Running a compute function the driver compiled, the way a program that loads a .shader file
/// for OpenGL does it: everything at the binding point, the texture unit or the image unit the
/// metadata has as its slot, which the source of a version with compute functions says itself.
/// </summary>
internal sealed partial class GlDriver
{
    private const int ShaderStorageBuffer = 0x90D2;

    /// <summary>The internal format of a texture that is written, the format and the type its texels are given and read in, and the numbers of a texel.</summary>
    private static (int Internal, int Format, int Type, int ReadFormat, int Numbers) FormatOf(ShaderTextureFormat format) => format switch
    {
        ShaderTextureFormat.R32Float => (0x822E, 0x1903, Float, Rgba, 1), // GL_R32F, GL_RED
        ShaderTextureFormat.Rgba32Float => (0x8814, Rgba, Float, Rgba, 4), // GL_RGBA32F
        ShaderTextureFormat.R32UInt => (0x8236, 0x8D94, 0x1405, 0x8D99, 1), // GL_R32UI, GL_RED_INTEGER, GL_UNSIGNED_INT, GL_RGBA_INTEGER
        ShaderTextureFormat.R32Int => (0x8235, 0x8D94, 0x1404, 0x8D99, 1), // GL_R32I, GL_RED_INTEGER, GL_INT
        _ => throw new NotSupportedException("The test has no texture of the format " + format + ".")
    };

    /// <summary>
    /// Compiles and links the compute stage, gives the program what the request names, runs
    /// the groups once and reads back every buffer and texture the function wrote.
    /// </summary>
    public GlComputeResult Compute(GlComputeRequest request)
    {
        uint shader = 0;
        uint program = 0;
        try
        {
            shader = _createShader(ComputeShader);
            if (shader == 0) return new GlComputeResult { Unavailable = $"the OpenGL context ({Version}) makes no compute shader" };
            byte[] source = Encoding.UTF8.GetBytes(request.Source);
            GCHandle pinned = GCHandle.Alloc(source, GCHandleType.Pinned);
            try
            {
                _shaderSource(shader, 1, new[] { pinned.AddrOfPinnedObject() }, new[] { source.Length });
            }
            finally
            {
                pinned.Free();
            }
            _compileShader(shader);
            _getShaderiv(shader, CompileStatus, out int compiled);
            if (compiled == 0) return new GlComputeResult { Error = "the compute stage was not compiled:\n" + Log(shader, _getShaderiv, _getShaderInfoLog) };
            program = _createProgram();
            _attachShader(program, shader);
            _linkProgram(program);
            _getProgramiv(program, LinkStatus, out int linked);
            if (linked == 0) return new GlComputeResult { Error = "the program was not linked:\n" + Log(program, _getProgramiv, _getProgramInfoLog) };
            glGetError();
            Function<Item>("glUseProgram")(program);

            Names genBuffers = Function<Names>("glGenBuffers");
            Bind bindBuffer = Function<Bind>("glBindBuffer");
            BufferData bufferData = Function<BufferData>("glBufferData");
            BindBase bindBase = Function<BindBase>("glBindBufferBase");
            foreach ((int slot, byte[] bytes) in request.Blocks)
            {
                var buffer = new uint[1];
                genBuffers(1, buffer);
                bindBuffer(UniformBuffer, buffer[0]);
                bufferData(UniformBuffer, (IntPtr)bytes.Length, bytes, StaticDraw);
                bindBase(UniformBuffer, (uint)slot, buffer[0]);
            }
            if (Wrong("the uniform blocks", out GlComputeResult? failure)) return failure!;

            foreach ((int slot, int width, int height, byte[] texels) in request.Textures)
            {
                var texture = new uint[1];
                glGenTextures(1, texture);
                Function<Enum>("glActiveTexture")(0x84C0 + slot); // GL_TEXTURE0
                glBindTexture(Texture2D, texture[0]);
                glTexImage2D(Texture2D, 0, 0x8058, width, height, 0, Rgba, UnsignedByte, texels); // GL_RGBA8
                glTexParameteri(Texture2D, 0x2801, 0x2600); // GL_TEXTURE_MIN_FILTER, GL_NEAREST
                glTexParameteri(Texture2D, 0x2800, 0x2600); // GL_TEXTURE_MAG_FILTER
                glTexParameteri(Texture2D, 0x2802, 0x812F); // GL_TEXTURE_WRAP_S, GL_CLAMP_TO_EDGE
                glTexParameteri(Texture2D, 0x2803, 0x812F); // GL_TEXTURE_WRAP_T
            }
            if (Wrong("the textures", out failure)) return failure!;

            var storage = new List<(string Name, uint Buffer, int Size)>();
            foreach ((string name, int slot, byte[] bytes, bool written) in request.Buffers)
            {
                var buffer = new uint[1];
                genBuffers(1, buffer);
                bindBuffer(ShaderStorageBuffer, buffer[0]);
                bufferData(ShaderStorageBuffer, (IntPtr)bytes.Length, bytes, 0x88EA); // GL_DYNAMIC_COPY
                bindBase(ShaderStorageBuffer, (uint)slot, buffer[0]);
                if (written) storage.Add((name, buffer[0], bytes.Length));
            }
            if (Wrong("the buffers of elements", out failure)) return failure!;

            // A texture a function writes has a fixed size and format (glTexStorage2D): OpenGL ES binds no other as an image.
            glPixelStorei(0x0CF5, 1); // GL_UNPACK_ALIGNMENT
            var images = new List<(string Name, uint Texture, int Width, int Height, ShaderTextureFormat Format)>();
            Function<Enum>("glActiveTexture")(0x84C0 + 31);
            foreach ((string name, int slot, int width, int height, ShaderTextureFormat format, bool reads, byte[] texels) in request.Images)
            {
                (int internalFormat, int given, int type, _, _) = FormatOf(format);
                var texture = new uint[1];
                glGenTextures(1, texture);
                glBindTexture(Texture2D, texture[0]);
                Function<TexStorage>("glTexStorage2D")(Texture2D, 1, internalFormat, width, height);
                glTexSubImage2D(Texture2D, 0, 0, 0, width, height, given, type, texels);
                glTexParameteri(Texture2D, 0x2801, 0x2600); // GL_TEXTURE_MIN_FILTER, GL_NEAREST
                glTexParameteri(Texture2D, 0x2800, 0x2600); // GL_TEXTURE_MAG_FILTER
                Function<BindImage>("glBindImageTexture")((uint)slot, texture[0], 0, 0, 0, reads ? 0x88BA : 0x88B9, internalFormat); // GL_READ_WRITE, GL_WRITE_ONLY
                images.Add((name, texture[0], width, height, format));
            }
            if (Wrong("the textures that are written", out failure)) return failure!;

            Function<Dispatch>("glDispatchCompute")((uint)request.GroupsX, (uint)request.GroupsY, (uint)request.GroupsZ);
            Function<Barrier>("glMemoryBarrier")(0xFFFFFFFF); // GL_ALL_BARRIER_BITS
            if (Wrong("the dispatch", out failure)) return failure!;

            var result = new GlComputeResult();
            foreach ((string name, uint buffer, int size) in storage)
            {
                bindBuffer(ShaderStorageBuffer, buffer);
                IntPtr mapped = Function<MapRange>("glMapBufferRange")(ShaderStorageBuffer, IntPtr.Zero, (IntPtr)size, 0x0001); // GL_MAP_READ_BIT
                if (mapped == IntPtr.Zero) return new GlComputeResult { Error = $"the buffer '{name}' was not mapped: OpenGL reports the error 0x{glGetError():X4}" };
                var bytes = new byte[size];
                Marshal.Copy(mapped, bytes, 0, size);
                Function<Unmap>("glUnmapBuffer")(ShaderStorageBuffer);
                result.Written.Add(name, bytes);
            }
            if (Wrong("reading the buffers", out failure)) return failure!;

            // A texture is read through a framebuffer, which OpenGL ES has no other way for. Four numbers come back for each
            // texel, of which the texture has the first ones.
            var framebuffer = new uint[1];
            Function<Names>("glGenFramebuffers")(1, framebuffer);
            Function<Bind>("glBindFramebuffer")(Framebuffer, framebuffer[0]);
            glPixelStorei(0x0D05, 1); // GL_PACK_ALIGNMENT
            foreach ((string name, uint texture, int width, int height, ShaderTextureFormat format) in images)
            {
                (_, _, int type, int readFormat, int numbers) = FormatOf(format);
                Function<FramebufferTexture>("glFramebufferTexture2D")(Framebuffer, ColorAttachment0, Texture2D, texture, 0);
                int status = Function<Status>("glCheckFramebufferStatus")(Framebuffer);
                if (status != FramebufferComplete)
                {
                    return new GlComputeResult { Unavailable = $"the OpenGL context ({Version}) reads no texture of the format {format} back through a framebuffer (status 0x{status:X4})" };
                }
                var all = new byte[width * height * 16];
                glReadPixels(0, 0, width, height, readFormat, type, all);
                if (Wrong($"reading the texture '{name}'", out failure)) return failure!;
                var texels = new byte[width * height * numbers * 4];
                for (int texel = 0; texel < width * height; texel++) Array.Copy(all, texel * 16, texels, texel * numbers * 4, numbers * 4);
                result.Written.Add(name, texels);
            }
            return result;
        }
        finally
        {
            // The textures and the buffers are given back with the context, which lives for one call of Run.
            if (program != 0) _deleteProgram(program);
            if (shader != 0) _deleteShader(shader);
        }
    }

    private static bool Wrong(string step, out GlComputeResult? failure)
    {
        int error = glGetError();
        failure = error == 0 ? null : new GlComputeResult { Error = $"OpenGL reports the error 0x{error:X4} after {step}" };
        return error != 0;
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void TexStorage(int target, int levels, int internalFormat, int width, int height);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void BindImage(uint unit, uint texture, int level, byte layered, int layer, int access, int format);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Dispatch(uint x, uint y, uint z);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Barrier(uint bits);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate IntPtr MapRange(int target, IntPtr offset, IntPtr length, int access);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate byte Unmap(int target);

    [DllImport("opengl32.dll")] private static extern void glTexSubImage2D(int target, int level, int x, int y, int width, int height, int format, int type, byte[] texels);
}
