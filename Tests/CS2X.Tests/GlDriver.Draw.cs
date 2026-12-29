using System.Runtime.InteropServices;
using System.Text;

namespace CS2X.Tests;

/// <summary>What a test hands the driver to draw one triangle list with a shader (<see cref="GlDriver.Draw"/>).</summary>
internal sealed class GlDrawRequest
{
    public string Vertex { get; init; } = "";
    public string Fragment { get; init; } = "";

    /// <summary>The source of the geometry stage, where the shader has one.</summary>
    public string? Geometry { get; init; }

    /// <summary>The sources of the hull and the domain stage, where the shader tessellates.</summary>
    public string? Hull { get; init; }
    public string? Domain { get; init; }

    /// <summary>The control points of a patch, where the vertices are patches and not triangles; 0 otherwise.</summary>
    public int PatchControlPoints { get; init; }

    /// <summary>The elements of the vertex stream, of 32-bit floats: the name of the input, its number, its components and where it starts.</summary>
    public List<(string Name, int Location, int Components, int Offset)> Inputs { get; } = new();

    /// <summary>The colors of the pixel stage a program gives their numbers before it links, where the source cannot say them.</summary>
    public List<(string Name, int Location)> Outputs { get; } = new();

    public int Stride { get; init; }
    public byte[] Vertices { get; init; } = Array.Empty<byte>();
    public int Count { get; init; }

    /// <summary>The uniform blocks: the name of each, the binding point a program gives it, and its bytes.</summary>
    public List<(string Name, int Slot, byte[] Bytes)> Blocks { get; } = new();

    /// <summary>The uniforms a program sets by name where the language has no blocks: floats, a matrix by its rows.</summary>
    public List<(string Name, int Rows, int Columns, float[] Values)> Uniforms { get; } = new();

    /// <summary>The textures of R8G8B8A8: the name of the uniform, the texture unit a program gives it, and the texels.</summary>
    public List<(string Name, int Slot, int Width, int Height, byte[] Texels)> Textures { get; } = new();

    /// <summary>The width and the height of the target.</summary>
    public int Size { get; init; } = 64;

    public int PixelX { get; init; }
    public int PixelY { get; init; }
}

/// <summary>What the driver made of a <see cref="GlDrawRequest"/>.</summary>
internal sealed class GlDrawResult
{
    /// <summary>What went wrong, or null: a stage the driver refused, a name the linked program does not have, an error of OpenGL.</summary>
    public string? Error { get; init; }

    /// <summary>Why this context cannot draw into a texture, or null.</summary>
    public string? Unavailable { get; init; }

    /// <summary>The pixel that was asked for: red, green, blue, alpha.</summary>
    public byte[]? Pixel { get; init; }
}

/// <summary>
/// Drawing with the shaders the driver compiled: the way a program that loads a .shader file for
/// OpenGL does it, with the names and the numbers of the metadata (DOCS.md, "GLSL").
/// </summary>
internal sealed partial class GlDriver
{
    private const int ArrayBuffer = 0x8892;
    private const int UniformBuffer = 0x8A11;
    private const int StaticDraw = 0x88E4;
    private const int Float = 0x1406;
    private const int Texture2D = 0x0DE1;
    private const int Rgba = 0x1908;
    private const int UnsignedByte = 0x1401;
    private const int Framebuffer = 0x8D40;
    private const int ColorAttachment0 = 0x8CE0;
    private const int FramebufferComplete = 0x8CD5;

    /// <summary>
    /// Compiles and links the two stages, gives the program what the request names, draws the
    /// vertices as a triangle list into a texture and reads one pixel back.
    /// </summary>
    public GlDrawResult Draw(GlDrawRequest request)
    {
        IntPtr genFramebuffers = wglGetProcAddress("glGenFramebuffers");
        if (genFramebuffers == IntPtr.Zero) return new GlDrawResult { Unavailable = $"the OpenGL context ({Version}) has no framebuffer objects to draw into" };

        var shaders = new List<uint>();
        uint program = 0;
        try
        {
            foreach ((string? source, int kind, string name) in new[] { (request.Vertex, VertexShader, "vertex"), (request.Hull, TessControlShader, "hull"), (request.Domain, TessEvaluationShader, "domain"),
                (request.Geometry, GeometryShader, "geometry"), (request.Fragment, FragmentShader, "fragment") })
            {
                if (source == null) continue;
                uint shader = _createShader(kind);
                if (shader == 0) return new GlDrawResult { Unavailable = $"the OpenGL context ({Version}) makes no {name} shader" };
                shaders.Add(shader);
                byte[] bytes = Encoding.UTF8.GetBytes(source);
                GCHandle pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
                try
                {
                    _shaderSource(shader, 1, new[] { pinned.AddrOfPinnedObject() }, new[] { bytes.Length });
                }
                finally
                {
                    pinned.Free();
                }
                _compileShader(shader);
                _getShaderiv(shader, CompileStatus, out int compiled);
                if (compiled == 0) return new GlDrawResult { Error = $"the {name} stage was not compiled:\n{Log(shader, _getShaderiv, _getShaderInfoLog)}" };
            }

            program = _createProgram();
            foreach (uint shader in shaders) _attachShader(program, shader);
            // The numbers of the inputs and of the colors, which a program gives before it links where the source does not say them.
            foreach ((string name, int location, _, _) in request.Inputs) _bindAttribLocation(program, (uint)location, name);
            if (_bindsOutputs)
            {
                foreach ((string name, int location) in request.Outputs) _bindFragDataLocation!(program, (uint)location, name);
            }
            _linkProgram(program);
            _getProgramiv(program, LinkStatus, out int linked);
            if (linked == 0) return new GlDrawResult { Error = "the program was not linked:\n" + Log(program, _getProgramiv, _getProgramInfoLog) };
            glGetError();

            Function<Item>("glUseProgram")(program);

            // The target: a texture of the size asked for.
            var target = new uint[1];
            var framebuffer = new uint[1];
            glGenTextures(1, target);
            glBindTexture(Texture2D, target[0]);
            glTexImage2D(Texture2D, 0, Rgba, request.Size, request.Size, 0, Rgba, UnsignedByte, null);
            glTexParameteri(Texture2D, 0x2801, 0x2600); // GL_TEXTURE_MIN_FILTER, GL_NEAREST
            glTexParameteri(Texture2D, 0x2800, 0x2600); // GL_TEXTURE_MAG_FILTER
            Marshal.GetDelegateForFunctionPointer<Names>(genFramebuffers)(1, framebuffer);
            Function<Bind>("glBindFramebuffer")(Framebuffer, framebuffer[0]);
            Function<FramebufferTexture>("glFramebufferTexture2D")(Framebuffer, ColorAttachment0, Texture2D, target[0], 0);
            int status = Function<Status>("glCheckFramebufferStatus")(Framebuffer);
            if (status != FramebufferComplete) return new GlDrawResult { Error = "the framebuffer is not complete: 0x" + status.ToString("X4") };
            if (Failed("the target", out GlDrawResult? failure)) return failure!;

            // The vertices. A core profile and OpenGL ES 3.0 draw only with a vertex array object.
            IntPtr genVertexArrays = wglGetProcAddress("glGenVertexArrays");
            if (genVertexArrays != IntPtr.Zero && !_es2)
            {
                var array = new uint[1];
                Marshal.GetDelegateForFunctionPointer<Names>(genVertexArrays)(1, array);
                Function<Item>("glBindVertexArray")(array[0]);
            }
            Names genBuffers = Function<Names>("glGenBuffers");
            Bind bindBuffer = Function<Bind>("glBindBuffer");
            BufferData bufferData = Function<BufferData>("glBufferData");
            var vertices = new uint[1];
            genBuffers(1, vertices);
            bindBuffer(ArrayBuffer, vertices[0]);
            bufferData(ArrayBuffer, (IntPtr)request.Vertices.Length, request.Vertices, StaticDraw);
            foreach ((_, int location, int components, int offset) in request.Inputs)
            {
                Function<AttribPointer>("glVertexAttribPointer")((uint)location, components, Float, 0, request.Stride, (IntPtr)offset);
                Function<Item>("glEnableVertexAttribArray")((uint)location);
            }
            if (Failed("the vertices", out failure)) return failure!;

            // The uniform blocks, each at the binding point the metadata names.
            foreach ((string name, int slot, byte[] bytes) in request.Blocks)
            {
                uint index = Function<BlockIndex>("glGetUniformBlockIndex")(program, name);
                if (index == 0xFFFFFFFF) return new GlDrawResult { Error = $"the linked program has no uniform block '{name}'" };
                Function<BlockBinding>("glUniformBlockBinding")(program, index, (uint)slot);
                var buffer = new uint[1];
                genBuffers(1, buffer);
                bindBuffer(UniformBuffer, buffer[0]);
                bufferData(UniformBuffer, (IntPtr)bytes.Length, bytes, StaticDraw);
                Function<BindBase>("glBindBufferBase")(UniformBuffer, (uint)slot, buffer[0]);
            }
            if (Failed("the uniform blocks", out failure)) return failure!;

            // The uniforms a program sets by name.
            GetLocation uniformLocation = Function<GetLocation>("glGetUniformLocation");
            foreach ((string name, int rows, int columns, float[] values) in request.Uniforms)
            {
                int location = uniformLocation(program, name);
                if (location < 0) return new GlDrawResult { Error = $"the linked program has no uniform '{name}'" };
                if (rows == 1)
                {
                    Function<UniformFloats>("glUniform" + columns + "fv")(location, 1, values);
                    continue;
                }
                if (rows != columns) return new GlDrawResult { Error = $"the test sets no uniform of {rows} rows and {columns} columns ('{name}')" };

                // A matrix is kept by rows: OpenGL takes it with transpose set, and OpenGL ES 2.0, which wants it clear, with rows and columns exchanged.
                float[] matrix = values;
                if (_es2)
                {
                    matrix = new float[rows * columns];
                    for (int row = 0; row < rows; row++)
                    {
                        for (int column = 0; column < columns; column++) matrix[(column * rows) + row] = values[(row * columns) + column];
                    }
                }
                Function<UniformMatrix>("glUniformMatrix" + rows + "fv")(location, 1, (byte)(_es2 ? 0 : 1), matrix);
            }
            if (Failed("the uniforms", out failure)) return failure!;

            // The textures, each at the texture unit the metadata names.
            foreach ((string name, int slot, int width, int height, byte[] texels) in request.Textures)
            {
                int location = uniformLocation(program, name);
                if (location < 0) return new GlDrawResult { Error = $"the linked program has no uniform '{name}' for the texture" };
                Function<UniformInt>("glUniform1i")(location, slot);
                var texture = new uint[1];
                glGenTextures(1, texture);
                Function<Enum>("glActiveTexture")(0x84C0 + slot); // GL_TEXTURE0
                glBindTexture(Texture2D, texture[0]);
                glTexImage2D(Texture2D, 0, Rgba, width, height, 0, Rgba, UnsignedByte, texels);
                glTexParameteri(Texture2D, 0x2801, 0x2600); // GL_TEXTURE_MIN_FILTER, GL_NEAREST
                glTexParameteri(Texture2D, 0x2800, 0x2600); // GL_TEXTURE_MAG_FILTER
                glTexParameteri(Texture2D, 0x2802, 0x812F); // GL_TEXTURE_WRAP_S, GL_CLAMP_TO_EDGE
                glTexParameteri(Texture2D, 0x2803, 0x812F); // GL_TEXTURE_WRAP_T
            }
            if (Failed("the textures", out failure)) return failure!;

            glViewport(0, 0, request.Size, request.Size);
            glDisable(0x0B44); // GL_CULL_FACE
            glDisable(0x0B71); // GL_DEPTH_TEST
            glClearColor(0, 0, 0, 0);
            glClear(0x4000); // GL_COLOR_BUFFER_BIT
            if (request.PatchControlPoints > 0)
            {
                // A hull stage reads patches. OpenGL ES 3.1 has the function by the extension the shader asks for, under the name of that extension.
                IntPtr patchParameter = new[] { "glPatchParameteri", "glPatchParameteriEXT", "glPatchParameteriOES" }.Select(wglGetProcAddress).FirstOrDefault(address => address != IntPtr.Zero);
                if (patchParameter == IntPtr.Zero) return new GlDrawResult { Unavailable = $"the OpenGL context ({Version}) draws no patches" };
                Marshal.GetDelegateForFunctionPointer<UniformInt>(patchParameter)(0x8E72, request.PatchControlPoints); // GL_PATCH_VERTICES
                glDrawArrays(0x000E, 0, request.Count); // GL_PATCHES
            }
            else
            {
                glDrawArrays(0x0004, 0, request.Count); // GL_TRIANGLES
            }
            if (Failed("the draw", out failure)) return failure!;

            var pixel = new byte[4];
            glPixelStorei(0x0D05, 1); // GL_PACK_ALIGNMENT
            glReadPixels(request.PixelX, request.PixelY, 1, 1, Rgba, UnsignedByte, pixel);
            if (Failed("reading the pixel", out failure)) return failure!;
            return new GlDrawResult { Pixel = pixel };
        }
        finally
        {
            // The textures, buffers and the framebuffer are given back with the context, which lives for one call of Run.
            if (program != 0) _deleteProgram(program);
            foreach (uint shader in shaders) _deleteShader(shader);
        }
    }

    private static bool Failed(string step, out GlDrawResult? failure)
    {
        int error = glGetError();
        failure = error == 0 ? null : new GlDrawResult { Error = $"OpenGL reports the error 0x{error:X4} after {step}" };
        return error != 0;
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Names(int count, uint[] names);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Bind(int target, uint name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Enum(int value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void BufferData(int target, IntPtr size, byte[] data, int usage);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void AttribPointer(uint index, int size, int type, byte normalized, int stride, IntPtr pointer);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void FramebufferTexture(int target, int attachment, int textureTarget, uint texture, int level);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate int Status(int target);
    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Ansi, BestFitMapping = false)] private delegate uint BlockIndex(uint program, string name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void BlockBinding(uint program, uint index, uint binding);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void BindBase(int target, uint index, uint buffer);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void UniformInt(int location, int value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void UniformFloats(int location, int count, float[] values);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void UniformMatrix(int location, int count, byte transpose, float[] values);

    [DllImport("opengl32.dll")] private static extern int glGetError();
    [DllImport("opengl32.dll")] private static extern void glGenTextures(int count, uint[] names);
    [DllImport("opengl32.dll")] private static extern void glBindTexture(int target, uint texture);
    [DllImport("opengl32.dll")] private static extern void glTexImage2D(int target, int level, int internalFormat, int width, int height, int border, int format, int type, byte[]? texels);
    [DllImport("opengl32.dll")] private static extern void glTexParameteri(int target, int name, int value);
    [DllImport("opengl32.dll")] private static extern void glViewport(int x, int y, int width, int height);
    [DllImport("opengl32.dll")] private static extern void glDisable(int what);
    [DllImport("opengl32.dll")] private static extern void glClearColor(float red, float green, float blue, float alpha);
    [DllImport("opengl32.dll")] private static extern void glClear(int mask);
    [DllImport("opengl32.dll")] private static extern void glDrawArrays(int mode, int first, int count);
    [DllImport("opengl32.dll")] private static extern void glPixelStorei(int name, int value);
    [DllImport("opengl32.dll")] private static extern void glReadPixels(int x, int y, int width, int height, int format, int type, byte[] pixels);
}
