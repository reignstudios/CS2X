using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace CS2X.Tests;

/// <summary>What a driver said about the stages of one shader.</summary>
internal sealed class GlProgramResult
{
    /// <summary>Null when every stage was compiled and the program was linked; else what the driver said.</summary>
    public string? Error { get; init; }

    /// <summary>The uniform blocks of the linked program, by name: the size of each, and where each of its members lies.</summary>
    public Dictionary<string, GlBlock> Blocks { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// The shader storage blocks of the linked program, by name: where each is bound, how far
    /// one element of its array is from the next, and where each value of an element lies.
    /// Empty where the API has no such blocks (before OpenGL 4.3 and OpenGL ES 3.1).
    /// </summary>
    public Dictionary<string, GlStorageBlock> StorageBlocks { get; } = new(StringComparer.Ordinal);

    /// <summary>The uniforms of the linked program that are in no block, by name: the textures, and in a version of the language without blocks every constant the program reads.</summary>
    public List<string> Uniforms { get; } = new();

    /// <summary>The inputs of the vertex stage the linked program reads, by name: the number the program has each at.</summary>
    public Dictionary<string, int> Attributes { get; } = new(StringComparer.Ordinal);

    /// <summary>The colors the pixel stage writes that were asked about, by name: the number of the target of each, -1 for one the program does not have. Empty where the API cannot say.</summary>
    public Dictionary<string, int> Outputs { get; } = new(StringComparer.Ordinal);

    /// <summary>The threads of one group of a compute stage in each of three directions (GL_COMPUTE_WORK_GROUP_SIZE), or null for a program without one.</summary>
    public int[]? WorkGroupSize { get; set; }
}

internal sealed class GlStorageBlock
{
    /// <summary>The binding point the source gives the block.</summary>
    public int Binding { get; set; }

    /// <summary>How far one element of the array of the block is from the next, in bytes.</summary>
    public int Stride { get; set; }

    /// <summary>The variables the driver lists, by the name it gives each ("Particles_[0].Inside.Color", "Heights_[0]"): offset in bytes.</summary>
    public Dictionary<string, int> Offsets { get; } = new(StringComparer.Ordinal);
}

internal sealed class GlBlock
{
    public int Size { get; init; }

    /// <summary>The members the driver lists, by the name it gives each ("World", "Scene_.Sun.Color", "Points[0]"): offset in bytes.</summary>
    public Dictionary<string, int> Offsets { get; } = new(StringComparer.Ordinal);
}

/// <summary>
/// The OpenGL driver of this machine as a compiler of GLSL: a context of OpenGL or of OpenGL ES
/// on a window that is never shown, in which the stages of a shader are compiled and linked
/// as a program draws with them would, and with which a triangle is drawn into a texture
/// (GlDriver.Draw.cs). The context is made through WGL, so on
/// a system that is not Windows <see cref="Run"/> says that there is none.
///
/// A context belongs to the thread that made it, so one is made, used and given up within one
/// call of <see cref="Run"/>.
/// </summary>
internal sealed partial class GlDriver : IDisposable
{
    private readonly IntPtr _window;
    private readonly IntPtr _deviceContext;
    private readonly IntPtr _context;

    private readonly bool _hasBlocks;
    private readonly bool _hasStorageBlocks;
    private readonly bool _hasNamedOutputs;
    private readonly bool _bindsOutputs;

    // OpenGL ES 2.0 takes a matrix only as OpenGL keeps it, by columns (GlDriver.Draw.cs).
    private readonly bool _es2;

    private GlDriver(IntPtr window, IntPtr deviceContext, IntPtr context, bool es, int major, int minor)
    {
        _window = window;
        _deviceContext = deviceContext;
        _context = context;

        // Uniform blocks are of OpenGL 3.1 and OpenGL ES 3.0, outputs with names of OpenGL 3.0 and OpenGL ES 3.0,
        // and only OpenGL lets a program give such an output its number.
        _hasBlocks = es ? major >= 3 : major > 3 || (major == 3 && minor >= 1);
        // Shader storage blocks, and the questions a program asks about them, are of OpenGL 4.3 and OpenGL ES 3.1.
        _hasStorageBlocks = es ? major > 3 || (major == 3 && minor >= 1) : major > 4 || (major == 4 && minor >= 3);
        _hasNamedOutputs = major >= 3;
        _bindsOutputs = !es && major >= 3;
        _es2 = es && major == 2;
    }

    /// <summary>"4.6.0 NVIDIA 566.36": the version of the context, as the driver names it.</summary>
    public string Version { get; private set; } = "";

    /// <summary>"NVIDIA GeForce RTX 3060/PCIe/SSE2": the graphics hardware the driver is for.</summary>
    public string Renderer { get; private set; } = "";

    /// <summary>"4.60 NVIDIA": the newest version of the language the context compiles.</summary>
    public string LanguageVersion { get; private set; } = "";

    /// <summary>
    /// The extensions of the context ("GL_EXT_frag_depth GL_OES_texture_3D ..."), where it is
    /// asked for a version that lists them as one text: OpenGL ES 2.0 and OpenGL before 3.0.
    /// Empty for a context of a later version, which lists them one by one.
    /// </summary>
    public string Extensions { get; private set; } = "";

    /// <summary>True when the context names an extension, and when it has no list to say.</summary>
    public bool Has(string extension) => Extensions.Length == 0 || Extensions.Split(' ').Contains(extension);

    /// <summary>
    /// Makes a context and runs <paramref name="work"/> in it, on a thread of its own. A
    /// context of OpenGL is of the core profile from OpenGL 3.2 on, which is the first that has
    /// profiles; before it a driver gives the version asked for or a later one that still has
    /// all of it. A context of OpenGL ES is one of that API, which a driver for a desktop
    /// offers through WGL_EXT_create_context_es2_profile.
    /// Returns null with <paramref name="unavailable"/> set when this machine has no such
    /// context: no graphics hardware with a driver, a session without a desktop, or a driver
    /// without that version.
    /// </summary>
    private static readonly object ContextGate = new();

    public static T? Run<T>(bool es, int major, int minor, Func<GlDriver, T> work, out string? unavailable) where T : class
    {
        if (!OperatingSystem.IsWindows())
        {
            unavailable = "the test makes its context through WGL, which is Windows";
            return null;
        }

        T? result = null;
        string? reason = null;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                // One context is made, and one is given back, at a time: the test classes run side by side, and the driver was seen to
                // end the whole test run with an access violation in ChoosePixelFormat when two threads made their first context at once.
                GlDriver? driver;
                lock (ContextGate) driver = Create(es, major, minor, out reason);
                try
                {
                    if (driver != null) result = work(driver);
                }
                finally
                {
                    if (driver != null)
                    {
                        lock (ContextGate) driver.Dispose();
                    }
                }
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        thread.Start();
        thread.Join();
        if (failure != null) throw new InvalidOperationException("The OpenGL driver test failed: " + failure.Message, failure);
        unavailable = reason;
        return result;
    }

    // ---------------------------------------------------------------------------------------------
    // The context
    // ---------------------------------------------------------------------------------------------

    private static GlDriver? Create(bool es, int major, int minor, out string? unavailable)
    {
        string api = (es ? "OpenGL ES " : "OpenGL ") + major + "." + minor;
        IntPtr window = CreateWindowExW(0, "STATIC", "CS2X", 0, 0, 0, 16, 16, IntPtr.Zero, IntPtr.Zero, GetModuleHandleW(null), IntPtr.Zero);
        if (window == IntPtr.Zero)
        {
            unavailable = $"no window could be made for a context of {api}: {new Win32Exception(Marshal.GetLastWin32Error()).Message}";
            return null;
        }
        IntPtr deviceContext = GetDC(window);
        IntPtr first = IntPtr.Zero;
        IntPtr context = IntPtr.Zero;
        try
        {
            var format = new PixelFormatDescriptor
            {
                Size = (ushort)Marshal.SizeOf<PixelFormatDescriptor>(),
                Version = 1,
                Flags = 0x4 | 0x20 | 0x1, // PFD_DRAW_TO_WINDOW | PFD_SUPPORT_OPENGL | PFD_DOUBLEBUFFER
                ColorBits = 32,
                DepthBits = 24
            };
            int chosen = ChoosePixelFormat(deviceContext, ref format);
            if (chosen == 0 || !SetPixelFormat(deviceContext, chosen, ref format))
            {
                unavailable = $"this session has no pixel format for OpenGL, so no context of {api}";
                return null;
            }

            // The first context is the one every driver has; only it can ask for a context of a version and a profile.
            first = wglCreateContext(deviceContext);
            if (first == IntPtr.Zero || !wglMakeCurrent(deviceContext, first))
            {
                unavailable = $"this session has no OpenGL context, so none of {api}";
                return null;
            }
            IntPtr create = wglGetProcAddress("wglCreateContextAttribsARB");
            string extensions = WglExtensions(deviceContext);
            if (create == IntPtr.Zero)
            {
                unavailable = $"the OpenGL of this session ({Text(glGetString(0x1F01))}) cannot make a context of a version (WGL_ARB_create_context), so none of {api}";
                return null;
            }
            if (es && !extensions.Contains("WGL_EXT_create_context_es2_profile", StringComparison.Ordinal))
            {
                unavailable = $"the OpenGL driver of this machine ({Text(glGetString(0x1F01))}) makes no context of OpenGL ES (WGL_EXT_create_context_es2_profile)";
                return null;
            }

            // OpenGL has profiles from 3.2 on: a context of an older version is asked for without one.
            bool hasProfiles = es || major > 3 || (major == 3 && minor >= 2);
            int[] attributes =
            {
                0x2091, major, // WGL_CONTEXT_MAJOR_VERSION_ARB
                0x2092, minor, // WGL_CONTEXT_MINOR_VERSION_ARB
                hasProfiles ? 0x9126 : 0, es ? 0x4 : 0x1, // WGL_CONTEXT_PROFILE_MASK_ARB: ES2_PROFILE_BIT_EXT or CORE_PROFILE_BIT_ARB
                0
            };
            context = Marshal.GetDelegateForFunctionPointer<CreateContextAttribs>(create)(deviceContext, IntPtr.Zero, attributes);
            wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
            wglDeleteContext(first);
            first = IntPtr.Zero;
            if (context == IntPtr.Zero || !wglMakeCurrent(deviceContext, context))
            {
                unavailable = $"the OpenGL driver of this machine makes no context of {api}";
                return null;
            }

            var driver = new GlDriver(window, deviceContext, context, es, major, minor)
            {
                Version = Text(glGetString(0x1F02)),
                Renderer = Text(glGetString(0x1F01)),
                LanguageVersion = Text(glGetString(0x8B8C)),
                // GL_EXTENSIONS is no name a core profile takes: OpenGL 3.2 and later say nothing here.
                Extensions = major < 3 ? Text(glGetString(0x1F03)) : ""
            };
            driver.Load();
            window = IntPtr.Zero;
            context = IntPtr.Zero;
            unavailable = null;
            return driver;
        }
        finally
        {
            if (first != IntPtr.Zero)
            {
                wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
                wglDeleteContext(first);
            }
            if (context != IntPtr.Zero)
            {
                wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
                wglDeleteContext(context);
            }
            if (window != IntPtr.Zero)
            {
                ReleaseDC(window, deviceContext);
                DestroyWindow(window);
            }
        }
    }

    private static string WglExtensions(IntPtr deviceContext)
    {
        IntPtr get = wglGetProcAddress("wglGetExtensionsStringARB");
        return get == IntPtr.Zero ? "" : Text(Marshal.GetDelegateForFunctionPointer<GetExtensionsString>(get)(deviceContext));
    }

    public void Dispose()
    {
        wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
        wglDeleteContext(_context);
        ReleaseDC(_window, _deviceContext);
        DestroyWindow(_window);
    }

    private static string Text(IntPtr text) => text == IntPtr.Zero ? "" : Marshal.PtrToStringAnsi(text) ?? "";

    // ---------------------------------------------------------------------------------------------
    // Compiling
    // ---------------------------------------------------------------------------------------------

    private const int VertexShader = 0x8B31;
    private const int FragmentShader = 0x8B30;
    private const int ComputeShader = 0x91B9;
    private const int GeometryShader = 0x8DD9;
    private const int TessControlShader = 0x8E88;
    private const int TessEvaluationShader = 0x8E87;
    private const int CompileStatus = 0x8B81;
    private const int LinkStatus = 0x8B82;
    private const int InfoLogLength = 0x8B84;

    /// <summary>
    /// Compiles the two stages and links them, as a program that draws with the shader does.
    /// Either source may be null: a shader with one stage is compiled and not linked.
    /// <paramref name="inputs"/> are the inputs of the vertex stage a program gives their
    /// numbers before it links (glBindAttribLocation), <paramref name="outputs"/> the colors
    /// of the pixel stage it does the same for (glBindFragDataLocation), as a program does
    /// for a version of the language whose source cannot say them.
    /// <paramref name="asked"/> are the colors whose targets the result says.
    /// A compute stage (<paramref name="computeSource"/>) is a program by itself, and is
    /// linked as one. A geometry stage (<paramref name="geometrySource"/>) is linked
    /// between the two others, and so are a hull stage (<paramref name="hullSource"/>, a
    /// tessellation control shader) and a domain stage (<paramref name="domainSource"/>, a
    /// tessellation evaluation shader).
    /// </summary>
    public GlProgramResult Build(string? vertexSource, string? fragmentSource, IReadOnlyList<(string Name, int Location)>? inputs = null, IReadOnlyList<(string Name, int Location)>? outputs = null,
        IReadOnlyList<string>? asked = null, string? computeSource = null, string? geometrySource = null, string? hullSource = null, string? domainSource = null)
    {
        var shaders = new List<uint>();
        uint program = 0;
        try
        {
            foreach ((string? source, int kind, string name) in new[] { (vertexSource, VertexShader, "vertex"), (hullSource, TessControlShader, "hull"), (domainSource, TessEvaluationShader, "domain"), (geometrySource, GeometryShader, "geometry"), (fragmentSource, FragmentShader, "fragment"), (computeSource, ComputeShader, "compute") })
            {
                if (source == null) continue;
                uint shader = _createShader(kind);
                if (shader == 0) return new GlProgramResult { Error = $"the context ({Version}) makes no {name} shader" };
                shaders.Add(shader);
                byte[] bytes = Encoding.UTF8.GetBytes(source);
                GCHandle pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
                try
                {
                    IntPtr[] strings = { pinned.AddrOfPinnedObject() };
                    int[] lengths = { bytes.Length };
                    _shaderSource(shader, 1, strings, lengths);
                }
                finally
                {
                    pinned.Free();
                }
                _compileShader(shader);
                _getShaderiv(shader, CompileStatus, out int compiled);
                string log = Log(shader, _getShaderiv, _getShaderInfoLog);
                if (compiled == 0) return new GlProgramResult { Error = $"the {name} stage was not compiled:\n{log}" };

                // What a driver only remarks: a strict source has nothing to remark.
                if (log.Contains("warning", StringComparison.OrdinalIgnoreCase)) return new GlProgramResult { Error = $"the driver remarks on the {name} stage:\n{log}" };
            }
            if (shaders.Count < 2 && computeSource == null) return new GlProgramResult();

            program = _createProgram();
            foreach (uint shader in shaders) _attachShader(program, shader);
            foreach ((string name, int location) in inputs ?? Array.Empty<(string, int)>()) _bindAttribLocation(program, (uint)location, name);
            if (outputs is { Count: > 0 })
            {
                if (!_bindsOutputs) return new GlProgramResult { Error = "this API gives no output of a pixel stage a number by its name" };
                foreach ((string name, int location) in outputs) _bindFragDataLocation!(program, (uint)location, name);
            }
            _linkProgram(program);
            _getProgramiv(program, LinkStatus, out int linked);
            if (linked == 0) return new GlProgramResult { Error = "the program was not linked:\n" + Log(program, _getProgramiv, _getProgramInfoLog) };

            var result = new GlProgramResult();
            Describe(program, result);
            if (computeSource != null)
            {
                result.WorkGroupSize = new int[3];
                Function<GetIvs>("glGetProgramiv")(program, 0x8267, result.WorkGroupSize); // GL_COMPUTE_WORK_GROUP_SIZE
            }
            if (_hasNamedOutputs)
            {
                foreach (string name in asked ?? Array.Empty<string>()) result.Outputs[name] = _getFragDataLocation!(program, name);
            }
            return result;
        }
        finally
        {
            if (program != 0) _deleteProgram(program);
            foreach (uint shader in shaders) _deleteShader(shader);
        }
    }

    private static string Log(uint item, GetIv getIv, GetInfoLog getLog)
    {
        getIv(item, InfoLogLength, out int length);
        if (length <= 1) return "";
        var buffer = new byte[length];
        getLog(item, length, out int written, buffer);
        return Encoding.UTF8.GetString(buffer, 0, Math.Max(0, Math.Min(written, length))).Trim();
    }

    /// <summary>Reads what the linked program has: its uniform blocks, with the offset of every member, and its other uniforms.</summary>
    private void Describe(uint program, GlProgramResult result)
    {
        var name = new byte[512];
        _getProgramiv(program, 0x8B89, out int attributeCount); // GL_ACTIVE_ATTRIBUTES
        for (uint i = 0; i < attributeCount; i++)
        {
            _getActiveAttrib(program, i, name.Length, out int length, out _, out _, name);
            string attribute = Encoding.ASCII.GetString(name, 0, length);
            if (!attribute.StartsWith("gl_", StringComparison.Ordinal)) result.Attributes[attribute] = _getAttribLocation(program, attribute);
        }

        if (!_hasBlocks)
        {
            // OpenGL 2.0, 2.1 and 3.0 and OpenGL ES 2.0: every uniform is one of the program by its name.
            _getProgramiv(program, 0x8B86, out int count); // GL_ACTIVE_UNIFORMS
            for (uint i = 0; i < count; i++)
            {
                _getActiveUniform(program, i, name.Length, out int length, out _, out _, name);
                result.Uniforms.Add(Encoding.ASCII.GetString(name, 0, length));
            }
            return;
        }

        _getProgramiv(program, 0x8A36, out int blockCount); // GL_ACTIVE_UNIFORM_BLOCKS
        var blocks = new List<GlBlock>();
        for (uint i = 0; i < blockCount; i++)
        {
            _getActiveUniformBlockName!(program, i, name.Length, out int length, name);
            _getActiveUniformBlockiv!(program, i, 0x8A40, out int size); // GL_UNIFORM_BLOCK_DATA_SIZE
            var block = new GlBlock { Size = size };
            blocks.Add(block);
            result.Blocks[Encoding.ASCII.GetString(name, 0, length)] = block;
        }

        _getProgramiv(program, 0x8B86, out int uniformCount); // GL_ACTIVE_UNIFORMS
        for (uint i = 0; i < uniformCount; i++)
        {
            _getActiveUniformName!(program, i, name.Length, out int length, name);
            string uniform = Encoding.ASCII.GetString(name, 0, length);
            uint[] index = { i };
            var value = new int[1];
            _getActiveUniformsiv!(program, 1, index, 0x8A3A, value); // GL_UNIFORM_BLOCK_INDEX
            if (value[0] < 0)
            {
                result.Uniforms.Add(uniform);
                continue;
            }
            GlBlock block = blocks[value[0]];
            _getActiveUniformsiv!(program, 1, index, 0x8A3B, value); // GL_UNIFORM_OFFSET
            block.Offsets[uniform] = value[0];
        }
        if (_hasStorageBlocks) DescribeStorage(program, result);
    }

    /// <summary>Reads the shader storage blocks of the linked program, and the variables of each.</summary>
    private void DescribeStorage(uint program, GlProgramResult result)
    {
        const int StorageBlock = 0x92E6; // GL_SHADER_STORAGE_BLOCK
        const int BufferVariable = 0x92E5; // GL_BUFFER_VARIABLE
        const int ActiveResources = 0x92F5; // GL_ACTIVE_RESOURCES
        var name = new byte[512];
        var value = new int[1];
        var blocks = new List<GlStorageBlock>();
        _getProgramInterfaceiv!(program, StorageBlock, ActiveResources, out int blockCount);
        for (uint i = 0; i < blockCount; i++)
        {
            _getProgramResourceName!(program, StorageBlock, i, name.Length, out int length, name);
            _getProgramResourceiv!(program, StorageBlock, i, 1, new[] { 0x9302 }, 1, out _, value); // GL_BUFFER_BINDING
            var block = new GlStorageBlock { Binding = value[0] };
            blocks.Add(block);
            result.StorageBlocks[Encoding.ASCII.GetString(name, 0, length)] = block;
        }

        _getProgramInterfaceiv(program, BufferVariable, ActiveResources, out int variableCount);
        for (uint i = 0; i < variableCount; i++)
        {
            _getProgramResourceName!(program, BufferVariable, i, name.Length, out int length, name);
            var values = new int[4];
            _getProgramResourceiv!(program, BufferVariable, i, 4, new[] { 0x92FD, 0x92FC, 0x930D, 0x92FE }, 4, out _, values); // GL_BLOCK_INDEX, GL_OFFSET, GL_TOP_LEVEL_ARRAY_STRIDE, GL_ARRAY_STRIDE
            GlStorageBlock block = blocks[values[0]];
            block.Offsets[Encoding.ASCII.GetString(name, 0, length)] = values[1];

            // An array of structs is the "top level array" of its members. An array of numbers, vectors or matrices is
            // itself the variable, and has the distance of its elements as its own stride.
            block.Stride = values[2] != 0 ? values[2] : values[3];
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The functions of OpenGL 2.0, 3.0 and 3.1, which a context gives by name
    // ---------------------------------------------------------------------------------------------

    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate IntPtr CreateContextAttribs(IntPtr deviceContext, IntPtr share, int[] attributes);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate IntPtr GetExtensionsString(IntPtr deviceContext);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint CreateShader(int kind);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void ShaderSource(uint shader, int count, IntPtr[] strings, int[] lengths);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void Item(uint item);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetIv(uint item, int name, out int value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetIvs(uint item, int name, [In, Out] int[] values);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetInfoLog(uint item, int size, out int length, byte[] log);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint CreateProgram();
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void AttachShader(uint program, uint shader);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetName(uint program, uint index, int size, out int length, byte[] name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetBlockIv(uint program, uint index, int name, out int value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetInterfaceIv(uint program, int kind, int name, out int value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetResourceName(uint program, int kind, uint index, int size, out int length, byte[] name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetResourceIv(uint program, int kind, uint index, int count, int[] properties, int size, out int length, int[] values);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetUniformsIv(uint program, int count, uint[] indices, int name, int[] values);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate void GetActive(uint program, uint index, int size, out int length, out int count, out int type, byte[] name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Ansi, BestFitMapping = false)] private delegate void BindLocation(uint program, uint location, string name);
    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Ansi, BestFitMapping = false)] private delegate int GetLocation(uint program, string name);

    private CreateShader _createShader = null!;
    private ShaderSource _shaderSource = null!;
    private Item _compileShader = null!;
    private Item _deleteShader = null!;
    private Item _linkProgram = null!;
    private Item _deleteProgram = null!;
    private GetIv _getShaderiv = null!;
    private GetIv _getProgramiv = null!;
    private GetInfoLog _getShaderInfoLog = null!;
    private GetInfoLog _getProgramInfoLog = null!;
    private CreateProgram _createProgram = null!;
    private AttachShader _attachShader = null!;
    private GetActive _getActiveUniform = null!;
    private GetActive _getActiveAttrib = null!;
    private BindLocation _bindAttribLocation = null!;
    private GetLocation _getAttribLocation = null!;
    private BindLocation? _bindFragDataLocation;
    private GetLocation? _getFragDataLocation;
    private GetName? _getActiveUniformBlockName;
    private GetName? _getActiveUniformName;
    private GetBlockIv? _getActiveUniformBlockiv;
    private GetUniformsIv? _getActiveUniformsiv;

    // What a program asks about its shader storage blocks: OpenGL 4.3 and OpenGL ES 3.1.
    private GetInterfaceIv? _getProgramInterfaceiv;
    private GetResourceName? _getProgramResourceName;
    private GetResourceIv? _getProgramResourceiv;

    private void Load()
    {
        _createShader = Function<CreateShader>("glCreateShader");
        _shaderSource = Function<ShaderSource>("glShaderSource");
        _compileShader = Function<Item>("glCompileShader");
        _deleteShader = Function<Item>("glDeleteShader");
        _linkProgram = Function<Item>("glLinkProgram");
        _deleteProgram = Function<Item>("glDeleteProgram");
        _getShaderiv = Function<GetIv>("glGetShaderiv");
        _getProgramiv = Function<GetIv>("glGetProgramiv");
        _getShaderInfoLog = Function<GetInfoLog>("glGetShaderInfoLog");
        _getProgramInfoLog = Function<GetInfoLog>("glGetProgramInfoLog");
        _createProgram = Function<CreateProgram>("glCreateProgram");
        _attachShader = Function<AttachShader>("glAttachShader");
        _getActiveUniform = Function<GetActive>("glGetActiveUniform");
        _getActiveAttrib = Function<GetActive>("glGetActiveAttrib");
        _bindAttribLocation = Function<BindLocation>("glBindAttribLocation");
        _getAttribLocation = Function<GetLocation>("glGetAttribLocation");
        if (_bindsOutputs) _bindFragDataLocation = Function<BindLocation>("glBindFragDataLocation");
        if (_hasNamedOutputs) _getFragDataLocation = Function<GetLocation>("glGetFragDataLocation");
        if (!_hasBlocks) return;
        _getActiveUniformBlockName = Function<GetName>("glGetActiveUniformBlockName");
        _getActiveUniformName = Function<GetName>("glGetActiveUniformName");
        _getActiveUniformBlockiv = Function<GetBlockIv>("glGetActiveUniformBlockiv");
        _getActiveUniformsiv = Function<GetUniformsIv>("glGetActiveUniformsiv");
        if (!_hasStorageBlocks) return;
        _getProgramInterfaceiv = Function<GetInterfaceIv>("glGetProgramInterfaceiv");
        _getProgramResourceName = Function<GetResourceName>("glGetProgramResourceName");
        _getProgramResourceiv = Function<GetResourceIv>("glGetProgramResourceiv");
    }

    private static T Function<T>(string name) where T : Delegate
    {
        IntPtr address = wglGetProcAddress(name);
        if (address == IntPtr.Zero) throw new InvalidOperationException($"the OpenGL driver has no function '{name}'");
        return Marshal.GetDelegateForFunctionPointer<T>(address);
    }

    // ---------------------------------------------------------------------------------------------
    // Windows
    // ---------------------------------------------------------------------------------------------

    [StructLayout(LayoutKind.Sequential)]
    private struct PixelFormatDescriptor
    {
        public ushort Size;
        public ushort Version;
        public uint Flags;
        public byte PixelType;
        public byte ColorBits;
        public byte RedBits, RedShift, GreenBits, GreenShift, BlueBits, BlueShift, AlphaBits, AlphaShift;
        public byte AccumBits, AccumRedBits, AccumGreenBits, AccumBlueBits, AccumAlphaBits;
        public byte DepthBits;
        public byte StencilBits;
        public byte AuxBuffers;
        public byte LayerType;
        public byte Reserved;
        public uint LayerMask, VisibleMask, DamageMask;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint extendedStyle, string className, string windowName, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr parameter);

    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr window);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr window, IntPtr deviceContext);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandleW(string? name);
    [DllImport("gdi32.dll")] private static extern int ChoosePixelFormat(IntPtr deviceContext, ref PixelFormatDescriptor format);
    [DllImport("gdi32.dll")] private static extern bool SetPixelFormat(IntPtr deviceContext, int format, ref PixelFormatDescriptor descriptor);
    [DllImport("opengl32.dll")] private static extern IntPtr wglCreateContext(IntPtr deviceContext);
    [DllImport("opengl32.dll")] private static extern bool wglMakeCurrent(IntPtr deviceContext, IntPtr context);
    [DllImport("opengl32.dll")] private static extern bool wglDeleteContext(IntPtr context);
    [DllImport("opengl32.dll", CharSet = CharSet.Ansi, BestFitMapping = false)] private static extern IntPtr wglGetProcAddress(string name);
    [DllImport("opengl32.dll")] private static extern IntPtr glGetString(int name);
}
