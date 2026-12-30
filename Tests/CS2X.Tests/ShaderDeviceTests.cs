using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shaders of a build on a real device of the graphics API they were built for: Direct3D 10,
/// 10.1, 11 and 12, Vulkan, OpenGL and OpenGL ES (<see cref="ShaderDevices"/>). Each test builds
/// the shader <c>Simple</c> as a build of CS2X does, reads its file as a program does
/// (CS2X.Shaders), creates both stages on a device, draws a triangle with them and reads a pixel
/// back. The pixel is a color the test computes by itself, and it is only that color when the
/// vertex stream, the constants of both stages, the texture and its sampler all reached the
/// shader where the metadata says they are.
///
/// A compute function is run the same way (<see cref="ComputeRun"/>): the shader <c>Run</c> is
/// built, read and created on a device, 32 threads of it run, and what they wrote into two
/// buffers and three textures is read back and compared with what the test computes.
///
/// A hull and a domain function are drawn with the same way, with a patch in place of the triangle
/// (Tests/Shaders/TessellationDraw), and the pixel also shows which way the triangles of the patch turn.
/// A geometry function is drawn with the same way: the shader <c>Draw</c> of
/// Tests/Shaders/GeometryDraw has one between its two other functions, and the pixel is only the
/// expected color when the geometry function ran, with its constants and the number of its
/// primitive, and the pixel function read what it appended.
/// A mesh function is drawn with without any vertex (Tests/Shaders/MeshDraw): the threads of one
/// group write the triangle, with and without an amplification function in front of them, and
/// the pixel is only the expected color when what was handed on arrived and the values of the
/// primitive reached the pixel function.
///
/// Direct3D 8 and 9 have the same test in <see cref="HlslTargetTests"/>, and Metal in
/// <see cref="MetalDeviceTests"/>. A test that could not draw is skipped with a reason that
/// begins with "NOT DRAWN".
/// </summary>
public sealed class ShaderDeviceTests
{
    [Theory]
    // Direct3D 10 and 10.1, each on a device of its own.
    [InlineData("fxc", "d3d-10", "hlsl-4.0")]
    [InlineData("fxc", "d3d-10.1", "hlsl-4.0")]
    [InlineData("fxc", "d3d-10.1", "hlsl-4.1")]
    // Direct3D 11: every version it takes.
    [InlineData("fxc", "d3d-11", "hlsl-4.0")]
    [InlineData("fxc", "d3d-11", "hlsl-4.1")]
    [InlineData("fxc", "d3d-11", "hlsl-5.0")]
    // The fxc of the DirectX SDK of June 2010, named by its version, where the machine has it: the programs of another compiler from the same HLSL.
    [InlineData("fxc-9.29", "d3d-10", "hlsl-4.0")]
    [InlineData("fxc-9.29", "d3d-11", "hlsl-5.0")]
    // Direct3D 12: the programs of fxc and the ones of dxc.
    [InlineData("fxc", "d3d-12", "hlsl-5.0")]
    [InlineData("fxc", "d3d-12", "hlsl-5.1")]
    [InlineData("dxc", "d3d-12", "hlsl-6.0")]
    [InlineData("dxc", "d3d-12", "hlsl-6.2")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    // Vulkan: HLSL by dxc, for every Vulkan dxc builds for.
    [InlineData("dxc", "vulkan-1.0", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.1", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.2")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.6")]
    // Vulkan: GLSL by glslc, for every Vulkan, with GLSL and with GLSL ES.
    [InlineData("glslc", "vulkan-1.0", "glsl-4.20")]
    [InlineData("glslc", "vulkan-1.0", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.1", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.2", "glsl-es-3.10")]
    [InlineData("glslc", "vulkan-1.3", "glsl-es-3.20")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    // OpenGL: every version of the API with the newest GLSL it takes, in a context of that version.
    [InlineData("driver", "opengl-2.0", null)]
    [InlineData("driver", "opengl-2.1", null)]
    [InlineData("driver", "opengl-3.0", null)]
    [InlineData("driver", "opengl-3.1", null)]
    [InlineData("driver", "opengl-3.2", null)]
    [InlineData("driver", "opengl-3.3", null)]
    [InlineData("driver", "opengl-4.0", null)]
    [InlineData("driver", "opengl-4.1", null)]
    [InlineData("driver", "opengl-4.2", null)]
    [InlineData("driver", "opengl-4.3", null)]
    [InlineData("driver", "opengl-4.4", null)]
    [InlineData("driver", "opengl-4.5", null)]
    [InlineData("driver", "opengl-4.6", null)]
    // An older GLSL in a newer OpenGL: constants a program sets by name, and blocks it gives their binding points.
    [InlineData("driver", "opengl-3.0", "glsl-1.10")]
    [InlineData("driver", "opengl-3.3", "glsl-1.40")]
    [InlineData("driver", "opengl-4.6", "glsl-1.50")]
    [InlineData("driver", "opengl-4.6", "glsl-3.30")]
    // OpenGL ES: every version, and the first GLSL ES in the newest one.
    [InlineData("driver", "gles-2.0", null)]
    [InlineData("driver", "gles-3.0", null)]
    [InlineData("driver", "gles-3.1", null)]
    [InlineData("driver", "gles-3.2", null)]
    [InlineData("driver", "gles-3.2", "glsl-es-1.00")]
    [InlineData("driver", "gles-3.2", "glsl-es-3.00")]
    public void A_shader_draws_on_a_device_of_the_graphics_API_it_was_built_for(string compiler, string target, string? version)
    {
        string name = $"{compiler}-{target}-{version ?? "default"}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, "--compiler", compiler, "--target", target };
        if (version != null) arguments.AddRange(new[] { "--arch", version });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());

        // A machine without the compiler builds nothing to draw with.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));

        // The triangle lies five units to the left of the target and the matrix moves it back, so the
        // matrix and the 1 of the position show; the texture and the color of the vertices are multiplied
        // and faded to the tint, which is the default value of two constants of the pixel stage.
        var scene = new ShaderDevices.Scene { PositionOffset = 5f, VertexColor = new[] { 1f, 0.5f, 1f, 1f }, Texel = new byte[] { 128, 255, 64, 255 } };
        scene.Constants["WorldViewProjection"] = new[] { 1f, 0f, 0f, 5f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f };

        ShaderDevices.Drawn drawn;
        string[] calls;
        switch (shader.Metadata.Api)
        {
            case ShaderApi.Direct3D:
                drawn = ShaderDevices.Direct3D(shader, Path.Combine(output, "device"), scene);
                // Direct3D 12 takes the two programs when the pipeline is made, with the vertex layout and the root signature.
                calls = shader.Metadata.ApiMajor >= 12
                    ? new[] { "root", "pipeline", "target", "buffer", "constants", "texture", "draw", "device-after", "map" }
                    : new[] { "vs", "ps", "layout", "buffer", "constants", "texture", "texture-view", "sampler", "draw", "map" };
                break;
            case ShaderApi.Vulkan:
                drawn = ShaderDevices.Vulkan(shader, Path.Combine(output, "device"), scene);
                calls = new[] { "vs", "ps", "set-layout", "layout", "pipeline", "buffer", "constants", "texture", "sampler", "sets", "draw", "wait", "map" };
                break;
            default:
                drawn = ShaderDevices.OpenGL(shader, scene);
                calls = new[] { "draw" };
                break;
        }
        foreach (string call in calls) Assert.True(drawn.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + drawn.Log);

        // The texel (128, 255, 64) times the vertex color (1, 0.5, 1) is (128, 128, 64) of 255, and a
        // quarter of the way to the tint (1, 0.5, 0.25) that is (160, 128, 64).
        Assert.True(drawn.Pixel != null, drawn.Log);
        byte[] pixel = drawn.Pixel!;
        int[] expected = { 160, 128, 64 };
        for (int channel = 0; channel < 3; channel++)
        {
            Assert.True(Math.Abs(pixel[channel] - expected[channel]) <= 2, $"The pixel is ({pixel[0]}, {pixel[1]}, {pixel[2]}) on {drawn.Device}, expected about (160, 128, 64).\n" + drawn.Log);
        }
    }

    /// <summary>
    /// The shader the devices draw with a geometry function: Tests/Shaders/GeometryDraw. Its
    /// vertex function hands the position on as it is, five units to the left of the target; the
    /// geometry function moves each vertex back by a constant of a constant buffer, multiplies the
    /// color by another, and appends two numbers with it: a loose constant, and the number of the
    /// primitive and 0.75; the pixel function makes the color of all of them.
    /// </summary>
    [Theory]
    // Direct3D 10 and 10.1, the first with geometry functions, each on a device of its own.
    [InlineData("fxc", "d3d-10", "hlsl-4.0")]
    [InlineData("fxc", "d3d-10.1", "hlsl-4.1")]
    // Direct3D 11: every version it takes, and the programs of both fxc.
    [InlineData("fxc", "d3d-11", "hlsl-4.0")]
    [InlineData("fxc", "d3d-11", "hlsl-4.1")]
    [InlineData("fxc", "d3d-11", "hlsl-5.0")]
    [InlineData("fxc-9.29", "d3d-10", "hlsl-4.0")]
    [InlineData("fxc-9.29", "d3d-11", "hlsl-5.0")]
    // Direct3D 12: the programs of fxc and the ones of dxc.
    [InlineData("fxc", "d3d-12", "hlsl-5.0")]
    [InlineData("fxc", "d3d-12", "hlsl-5.1")]
    [InlineData("dxc", "d3d-12", "hlsl-6.0")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    // Vulkan, on a device with the feature geometryShader: HLSL by dxc, for every Vulkan dxc builds for.
    [InlineData("dxc", "vulkan-1.0", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.1", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.2")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.6")]
    // Vulkan: GLSL by glslc, with GLSL and with GLSL ES (3.10 with the extension of GLSL that has the words).
    [InlineData("glslc", "vulkan-1.0", "glsl-4.20")]
    [InlineData("glslc", "vulkan-1.0", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.1", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.2", "glsl-es-3.10")]
    [InlineData("glslc", "vulkan-1.3", "glsl-es-3.20")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    // OpenGL: every version with geometry functions, each with its own GLSL, in a context of that version, and the first GLSL in the newest one.
    [InlineData("driver", "opengl-3.2", null)]
    [InlineData("driver", "opengl-3.3", null)]
    [InlineData("driver", "opengl-4.0", null)]
    [InlineData("driver", "opengl-4.1", null)]
    [InlineData("driver", "opengl-4.2", null)]
    [InlineData("driver", "opengl-4.3", null)]
    [InlineData("driver", "opengl-4.4", null)]
    [InlineData("driver", "opengl-4.5", null)]
    [InlineData("driver", "opengl-4.6", null)]
    [InlineData("driver", "opengl-4.6", "glsl-1.50")]
    // OpenGL ES 3.2, and OpenGL ES 3.1 by its extension.
    [InlineData("driver", "gles-3.2", null)]
    [InlineData("driver", "gles-3.1", null)]
    [InlineData("driver", "gles-3.2", "glsl-es-3.10")]
    public void A_geometry_function_draws_on_a_device_of_the_graphics_API_it_was_built_for(string compiler, string target, string? version)
    {
        string name = $"{compiler}-{target}-{version ?? "default"}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-geometry", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("GeometryDraw"), "-o", output, "--compiler", compiler, "--target", target };
        if (version != null) arguments.AddRange(new[] { "--arch", version });
        // What a build has to name: the feature of a Vulkan device, and the extension GLSL ES 3.10 has geometry shaders by.
        if (target.StartsWith("vulkan-", StringComparison.Ordinal)) arguments.AddRange(new[] { "--target-extension", "vulkan-geometry" });
        else if (version == "glsl-es-3.10" || (target == "gles-3.1" && version == null)) arguments.AddRange(new[] { "--target-extension", "gles-geometry" });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());

        // A machine without the compiler builds nothing to draw with.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Draw.shader"));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Geometry, out ShaderStageInfo stage));
        Assert.Equal((ShaderPrimitive.Triangles, ShaderPrimitive.TriangleStrip, 3), (stage.InputPrimitive, stage.OutputPrimitive, stage.MaxVertices));

        // Every number is a small multiple of 1/8, so a product is exact.
        float[] vertexColor = { 1f, 0.5f, 1f, 1f };
        float[] shift = { 5f, 0f, 0f, 0f };
        float[] tint = { 0.5f, 2f, 1f, 1f };
        var scene = new ShaderDevices.Scene { PositionOffset = shift[0], VertexColor = vertexColor };
        scene.Constants["Shift"] = shift;
        scene.Constants["Tint"] = tint;

        ShaderDevices.Drawn drawn;
        string[] calls;
        switch (shader.Metadata.Api)
        {
            case ShaderApi.Direct3D:
                drawn = ShaderDevices.Direct3D(shader, Path.Combine(output, "device"), scene);
                // Direct3D 12 takes the three programs when the pipeline is made.
                calls = shader.Metadata.ApiMajor >= 12
                    ? new[] { "root", "pipeline", "target", "buffer", "constants", "draw", "device-after", "map" }
                    : new[] { "vs", "gs", "ps", "layout", "buffer", "constants", "draw", "map" };
                break;
            case ShaderApi.Vulkan:
                drawn = ShaderDevices.Vulkan(shader, Path.Combine(output, "device"), scene);
                calls = new[] { "vs", "gs", "ps", "set-layout", "layout", "pipeline", "buffer", "constants", "sets", "draw", "wait", "map" };
                break;
            default:
                drawn = ShaderDevices.OpenGL(shader, scene);
                calls = new[] { "draw" };
                break;
        }
        foreach (string call in calls) Assert.True(drawn.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + drawn.Log);

        // What the shader computes, from its C# alone. The two loose constants keep the values the class gives them,
        // and the one triangle that is drawn is the primitive 0.
        const float scale = 0.5f, fade = 0.5f, primitive = 0f;
        float[] color =
        {
            vertexColor[0] * tint[0],
            vertexColor[1] * tint[1] * scale * fade,
            primitive + 0.75f
        };
        int[] expected = color.Select(number => (int)Math.Round(number * 255f)).ToArray();
        Assert.Equal(new[] { 128, 64, 191 }, expected);
        Assert.True(drawn.Pixel != null, drawn.Log);
        byte[] pixel = drawn.Pixel!;
        for (int channel = 0; channel < 3; channel++)
        {
            Assert.True(Math.Abs(pixel[channel] - expected[channel]) <= 2, $"The pixel is ({pixel[0]}, {pixel[1]}, {pixel[2]}) on {drawn.Device}, expected about ({expected[0]}, {expected[1]}, {expected[2]}).\n" + drawn.Log);
        }
    }

    /// <summary>
    /// The shaders the devices draw with a mesh function: Tests/Shaders/MeshDraw. No vertex is
    /// given to them. The three threads of one group of the mesh function each write a corner
    /// of a triangle that lies five units to the left of the target and move it back by a
    /// constant of a constant buffer. In Draw an amplification function runs first: it reads
    /// the tint of the buffer and a loose constant and hands both to the mesh function with a
    /// number, and the mesh function writes two values for the primitive, which the pixel
    /// function reads beside the color of a vertex. Alone is the mesh function without an
    /// amplification function, whose groups the program names itself.
    ///
    /// A device runs them only where it has mesh shaders, which the programs of the tests ask
    /// it for; the test is skipped, with the reason, where it has none.
    /// </summary>
    [Theory]
    // Direct3D 12, the only Direct3D with mesh functions: every version of HLSL that has them.
    [InlineData("dxc", "d3d-12", "hlsl-6.5")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    [InlineData("dxc", "d3d-12", "hlsl-6.7")]
    [InlineData("dxc", "d3d-12", "hlsl-6.8")]
    // Vulkan 1.2 and later, on a device with VK_EXT_mesh_shader: HLSL by dxc, for every Vulkan dxc builds for.
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.5")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.5")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.8")]
    // Vulkan: GLSL by glslc, both versions with mesh functions.
    [InlineData("glslc", "vulkan-1.2", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.2", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.3", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.3", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    public void A_mesh_function_draws_on_a_device_of_the_graphics_API_it_was_built_for(string compiler, string target, string version)
    {
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-mesh", $"{compiler}-{target}-{version}");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        // What a build has to name: the feature of the device.
        string extension = target.StartsWith("vulkan-", StringComparison.Ordinal) ? "vulkan-mesh-shader" : "d3d-mesh-shader";
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("MeshDraw"), "-o", output, "--compiler", compiler, "--target", target, "--arch", version, "--target-extension", extension);

        // A machine without the compiler builds nothing to draw with.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);

        // Every number is a small multiple of 1/8, so a product is exact.
        float[] shift = { 5f, 0f, 0f, 0f };
        float[] tint = { 0.5f, 2f, 1f, 1f };
        var scene = new ShaderDevices.Scene();
        scene.Constants["Shift"] = shift;
        scene.Constants["Tint"] = tint;

        // What the shaders compute, from their C# alone. The two loose constants keep the values the class gives them. One group runs,
        // the group 0, and the thread 1 of it writes the primitive: its number is what the amplification function handed on (the group and 5),
        // the thread and the group in Draw, and 3 in Alone.
        float[] vertexColor = { 1f, 0.5f, 1f, 1f };
        const float scale = 0.5f, fade = 0.5f;
        float red = vertexColor[0] * tint[0];
        float green = vertexColor[1] * tint[1] * scale * fade;
        var colors = new Dictionary<string, int[]>
        {
            ["Draw"] = new[] { red, green, (0f + 5f + 1f + 0f) / 8f }.Select(number => (int)Math.Round(number * 255f)).ToArray(),
            ["Alone"] = new[] { red, green, 3f / 8f }.Select(number => (int)Math.Round(number * 255f)).ToArray()
        };
        Assert.Equal(new[] { 128, 64, 191 }, colors["Draw"]);
        Assert.Equal(new[] { 128, 64, 96 }, colors["Alone"]);

        foreach ((string name, int[] expected) in colors)
        {
            ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, name + ".shader"));
            bool amplified = name == "Draw";
            Assert.True(shader.Metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo stage));
            Assert.Equal((3, 1, 1, 3, 1, ShaderPrimitive.Triangles), (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ, stage.MaxVertices, stage.MaxPrimitives, stage.OutputPrimitive));
            Assert.Equal(amplified, shader.Metadata.TryGetStage(ShaderStage.Amplification, out ShaderStageInfo _));
            Assert.False(shader.Metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo _));

            ShaderDevices.Drawn drawn;
            string[] calls;
            if (shader.Metadata.Api == ShaderApi.Direct3D)
            {
                drawn = ShaderDevices.Direct3D(shader, Path.Combine(output, "device-" + name), scene);
                calls = new[] { "root", "device-2", "pipeline", "target", "constants", "list-6", "draw", "device-after", "map" };
            }
            else
            {
                drawn = ShaderDevices.Vulkan(shader, Path.Combine(output, "device-" + name), scene);
                calls = amplified
                    ? new[] { "ms", "as", "ps", "set-layout", "layout", "pipeline", "constants", "sets", "draw", "wait", "map" }
                    : new[] { "ms", "ps", "set-layout", "layout", "pipeline", "constants", "sets", "draw", "wait", "map" };
                Assert.DoesNotContain("as", amplified ? Array.Empty<string>() : drawn.Calls);
            }
            foreach (string call in calls) Assert.True(drawn.Calls.Contains(call), name + ": the device was not asked for '" + call + "'.\n" + drawn.Log);
            Assert.DoesNotContain("vs", drawn.Calls);

            Assert.True(drawn.Pixel != null, drawn.Log);
            byte[] pixel = drawn.Pixel!;
            for (int channel = 0; channel < 3; channel++)
            {
                Assert.True(Math.Abs(pixel[channel] - expected[channel]) <= 2, $"{name}: the pixel is ({pixel[0]}, {pixel[1]}, {pixel[2]}) on {drawn.Device}, expected about ({expected[0]}, {expected[1]}, {expected[2]}).\n" + drawn.Log);
            }
        }
    }

    /// <summary>
    /// The shaders the devices draw a patch with: Tests/Shaders/TessellationDraw. The patch lies
    /// five units to the left of the target, and only the domain function moves its vertices
    /// there. The hull function multiplies the color of each control point by a constant of a
    /// constant buffer, the patch constant function writes factors that all differ and a
    /// number that is one for the patch, and the domain function hands on two of the factors,
    /// that number and a loose constant; the pixel function makes the color of all of them,
    /// and halves the blue number on the back of a triangle.
    ///
    /// Four shaders are drawn in each row. Plain does not tessellate: it shows which side of
    /// the triangle of the test the graphics API takes for its front (Direct3D the side from
    /// which it turns clockwise, OpenGL the other one, and Vulkan, whose target has its y the
    /// other way up, the side the program of the test names, which is the other one here as
    /// well). Draw is that triangle as a patch with OutputTopology.TriangleCW, whose triangles
    /// turn as the control points of the patch do, so its pixel is on the same side as the
    /// one of Plain, on every graphics API. Reversed has TriangleCCW, and its pixel is on the
    /// other side. Squares is a patch of four control points with TriangleCW, whose corners
    /// turn as the triangle does.
    /// </summary>
    [Theory]
    // Direct3D 11, the first that tessellates: the programs of both fxc.
    [InlineData("fxc", "d3d-11", "hlsl-5.0")]
    [InlineData("fxc-9.29", "d3d-11", "hlsl-5.0")]
    // Direct3D 12: the programs of fxc and the ones of dxc.
    [InlineData("fxc", "d3d-12", "hlsl-5.0")]
    [InlineData("fxc", "d3d-12", "hlsl-5.1")]
    [InlineData("dxc", "d3d-12", "hlsl-6.0")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    // Vulkan, on a device with the feature tessellationShader: HLSL by dxc, for every Vulkan dxc builds for.
    [InlineData("dxc", "vulkan-1.0", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.1", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.2")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.6")]
    // Vulkan: GLSL by glslc, with GLSL and with GLSL ES (3.10 with the extension of GLSL that has the words).
    [InlineData("glslc", "vulkan-1.0", "glsl-4.20")]
    [InlineData("glslc", "vulkan-1.0", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.1", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.2", "glsl-es-3.10")]
    [InlineData("glslc", "vulkan-1.3", "glsl-es-3.20")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    // OpenGL: every version that tessellates, each with its own GLSL, in a context of that version, and the first GLSL in the newest one.
    [InlineData("driver", "opengl-4.0", null)]
    [InlineData("driver", "opengl-4.1", null)]
    [InlineData("driver", "opengl-4.2", null)]
    [InlineData("driver", "opengl-4.3", null)]
    [InlineData("driver", "opengl-4.4", null)]
    [InlineData("driver", "opengl-4.5", null)]
    [InlineData("driver", "opengl-4.6", null)]
    [InlineData("driver", "opengl-4.6", "glsl-4.00")]
    // OpenGL ES 3.2, and OpenGL ES 3.1 by its extension.
    [InlineData("driver", "gles-3.2", null)]
    [InlineData("driver", "gles-3.1", null)]
    [InlineData("driver", "gles-3.2", "glsl-es-3.10")]
    public void A_hull_and_a_domain_function_draw_on_a_device_of_the_graphics_API_they_were_built_for(string compiler, string target, string? version)
    {
        string name = $"{compiler}-{target}-{version ?? "default"}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-tessellation", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("TessellationDraw"), "-o", output, "--compiler", compiler, "--target", target };
        if (version != null) arguments.AddRange(new[] { "--arch", version });
        // What a build has to name: the feature of a Vulkan device, and the extension GLSL ES 3.10 tessellates by.
        if (target.StartsWith("vulkan-", StringComparison.Ordinal)) arguments.AddRange(new[] { "--target-extension", "vulkan-tessellation" });
        else if (version == "glsl-es-3.10" || (target == "gles-3.1" && version == null)) arguments.AddRange(new[] { "--target-extension", "gles-tessellation" });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());

        // A machine without the compiler builds nothing to draw with.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);

        // Every number is a small multiple of 1/16, so a product is exact.
        float[] vertexColor = { 1f, 0.5f, 1f, 1f };
        float[] shift = { 5f, 0f, 0f, 0f };
        float[] tint = { 0.25f, 2f, 1f, 1f };
        const float level = 2f, lift = 0.375f;
        var scene = new ShaderDevices.Scene { PositionOffset = shift[0], VertexColor = vertexColor };
        scene.Constants["Shift"] = shift;
        scene.Constants["Tint"] = tint;
        scene.Constants["Level"] = new[] { level };
        scene.Constants["Lift"] = new[] { lift };

        // What the shaders compute, from their C# alone. The two loose constants keep the values the class gives them,
        // and the one patch that is drawn is the patch 0.
        const float scale = 0.5f, fade = 2f, patch = 0f;
        float red = vertexColor[0] * tint[0];
        float green = vertexColor[1] * tint[1];
        (float Green, float Blue) plain = (green * (scale * 0.75f) * fade, lift + 0.25f);
        (float Green, float Blue) triangle = (green * (scale * (level + 1f) * 0.25f) * fade, lift + patch + ((level + 3f) * 0.0625f));
        (float Green, float Blue) quad = (green * (scale * (level + 3f) * 0.125f) * fade, lift + patch + ((level + 4f) * 0.0625f));

        // The side of the triangle of the test (lower left, upper left, lower right) that each API takes for its front, as the
        // programs of the test set it up: Direct3D the side from which a triangle turns clockwise, which this one does. OpenGL
        // the side from which it turns the other way. Vulkan has the y of its target the other way up, so the triangle turns
        // the other way there, and the pipeline of the test says that the front is the side from which a triangle turns clockwise.
        ShaderBinary first = ShaderBinaryReader.Read(Path.Combine(output, "Plain.shader"));
        bool plainFront = first.Metadata.Api == ShaderApi.Direct3D;

        foreach ((string shader, int controlPoints, (float Green, float Blue) numbers, bool front) in new[]
        {
            ("Plain", 0, plain, plainFront),
            ("Draw", 3, triangle, plainFront),
            ("Reversed", 3, triangle, !plainFront),
            ("Squares", 4, quad, plainFront)
        })
        {
            ShaderBinary binary = ShaderBinaryReader.Read(Path.Combine(output, shader + ".shader"));
            Assert.Equal(controlPoints, ShaderDevices.PatchControlPoints(binary.Metadata));
            Assert.Equal(controlPoints != 0, binary.Metadata.TryGetStage(ShaderStage.Hull, out ShaderStageInfo hull));
            if (controlPoints != 0) Assert.Equal((controlPoints, controlPoints, shader != "Reversed"), (hull.InputControlPoints, hull.OutputControlPoints, hull.Clockwise));

            ShaderDevices.Drawn drawn;
            string[] calls;
            switch (binary.Metadata.Api)
            {
                case ShaderApi.Direct3D:
                    drawn = ShaderDevices.Direct3D(binary, Path.Combine(output, "device-" + shader), scene);
                    // Direct3D 12 takes the programs when the pipeline is made.
                    calls = binary.Metadata.ApiMajor >= 12 ? new[] { "root", "pipeline", "target", "buffer", "constants", "draw", "device-after", "map" }
                        : controlPoints != 0 ? new[] { "vs", "hs", "ds", "ps", "layout", "buffer", "constants", "draw", "map" } : new[] { "vs", "ps", "layout", "buffer", "constants", "draw", "map" };
                    break;
                case ShaderApi.Vulkan:
                    drawn = ShaderDevices.Vulkan(binary, Path.Combine(output, "device-" + shader), scene);
                    calls = controlPoints != 0
                        ? new[] { "vs", "hs", "ds", "ps", "set-layout", "layout", "pipeline", "buffer", "constants", "sets", "draw", "wait", "map" }
                        : new[] { "vs", "ps", "set-layout", "layout", "pipeline", "buffer", "constants", "sets", "draw", "wait", "map" };
                    break;
                default:
                    drawn = ShaderDevices.OpenGL(binary, scene);
                    calls = new[] { "draw" };
                    break;
            }
            foreach (string call in calls) Assert.True(drawn.Calls.Contains(call), shader + ": the device was not asked for '" + call + "'.\n" + drawn.Log);

            float[] color = { red, numbers.Green, numbers.Blue * (front ? 1f : 0.5f) };
            int[] expected = color.Select(number => (int)Math.Round(number * 255f)).ToArray();
            Assert.True(drawn.Pixel != null, shader + "\n" + drawn.Log);
            byte[] pixel = drawn.Pixel!;
            for (int channel = 0; channel < 3; channel++)
            {
                Assert.True(Math.Abs(pixel[channel] - expected[channel]) <= 2,
                    $"{shader}: the pixel is ({pixel[0]}, {pixel[1]}, {pixel[2]}) on {drawn.Device}, expected about ({expected[0]}, {expected[1]}, {expected[2]}), on the {(front ? "front" : "back")} of a triangle.\n" + drawn.Log);
            }
        }

        // The colors the shaders make of the scene: the same red in all, and no two of the others alike.
        Assert.Equal((0.25f, 0.75f, 0.625f), (red, plain.Green, plain.Blue));
        Assert.Equal((0.75f, 0.6875f), triangle);
        Assert.Equal((0.625f, 0.75f), quad);
    }

    [Theory]
    // Direct3D 11: the programs of both fxc.
    [InlineData("fxc", "d3d-11", "hlsl-5.0")]
    [InlineData("fxc-9.29", "d3d-11", "hlsl-5.0")]
    // Direct3D 12: the programs of fxc and the ones of dxc.
    [InlineData("fxc", "d3d-12", "hlsl-5.0")]
    [InlineData("fxc", "d3d-12", "hlsl-5.1")]
    [InlineData("dxc", "d3d-12", "hlsl-6.0")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    // Vulkan: HLSL by dxc, for every Vulkan dxc builds for.
    [InlineData("dxc", "vulkan-1.0", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.1", "hlsl-6.0")]
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.2")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.6")]
    // Vulkan: GLSL by glslc, with GLSL and with GLSL ES.
    [InlineData("glslc", "vulkan-1.0", "glsl-4.30")]
    [InlineData("glslc", "vulkan-1.0", "glsl-4.50")]
    [InlineData("glslc", "vulkan-1.1", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.2", "glsl-es-3.10")]
    [InlineData("glslc", "vulkan-1.3", "glsl-es-3.20")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    // OpenGL and OpenGL ES: every version with compute functions, each with its own GLSL, in a context of that version.
    [InlineData("driver", "opengl-4.3", null)]
    [InlineData("driver", "opengl-4.4", null)]
    [InlineData("driver", "opengl-4.5", null)]
    [InlineData("driver", "opengl-4.6", null)]
    [InlineData("driver", "opengl-4.6", "glsl-4.30")]
    [InlineData("driver", "gles-3.1", null)]
    [InlineData("driver", "gles-3.2", null)]
    [InlineData("driver", "gles-3.2", "glsl-es-3.10")]
    public void A_compute_function_runs_on_a_device_of_the_graphics_API_it_was_built_for(string compiler, string target, string? version)
    {
        string name = $"{compiler}-{target}-{version ?? "default"}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-compute", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(ComputeRun.Project), "-o", output, "--compiler", compiler, "--target", target };
        if (version != null) arguments.AddRange(new[] { "--arch", version });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());

        // A machine without the compiler builds nothing to run.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, ComputeRun.Shader + ".shader"));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
        Assert.Equal((4, 2, 1), (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ));

        ShaderDevices.ComputeScene scene = ComputeRun.Scene(shader.Metadata);
        ShaderDevices.Computed computed;
        string[] calls;
        switch (shader.Metadata.Api)
        {
            case ShaderApi.Direct3D:
                computed = ShaderDevices.Direct3DCompute(shader, Path.Combine(output, "device"), scene);
                // Direct3D 12 takes the program when the pipeline is made, with the root signature.
                calls = shader.Metadata.ApiMajor >= 12
                    ? new[] { "root", "pipeline", "constants", "texture", "image", "elements", "written", "dispatch", "device-after", "map" }
                    : new[] { "cs", "constants", "texture", "elements", "written", "image", "dispatch", "map" };
                break;
            case ShaderApi.Vulkan:
                computed = ShaderDevices.VulkanCompute(shader, Path.Combine(output, "device"), scene);
                calls = new[] { "cs", "set-layout", "layout", "pipeline", "constants", "texture", "elements", "written", "image", "sets", "dispatch", "wait", "map" };
                break;
            default:
                computed = ShaderDevices.OpenGLCompute(shader, scene);
                calls = new[] { "dispatch" };
                break;
        }
        foreach (string call in calls) Assert.True(computed.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + computed.Log);
        ComputeRun.Check(shader.Metadata, computed.Written, $"{name} on {computed.Device}\n{computed.Log}");
    }

    /// <summary>
    /// A ray a function traces itself (an inline ray query) finds what the test computes. The
    /// compute function of Tests/Shaders/RayQueryRun traces 32 rays through a scene the
    /// program that calls the device builds, of the triangles, the boxes and the instances
    /// <see cref="RayQueryRun"/> describes, and writes everything the query says of each ray:
    /// what was hit and where, the numbers of the instance, the geometry and the primitive,
    /// the weights in a triangle and the side that was hit, the ray in the space of the
    /// instance, both matrices of the instance, and what the query stopped at for the function
    /// to decide. The same scene, moved by a unit, has to be reported as wrong.
    /// </summary>
    [Theory]
    // Direct3D 12: HLSL 6.5 is the first with ray queries.
    [InlineData("dxc", "d3d-12", "hlsl-6.5")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    [InlineData("dxc", "d3d-12", "hlsl-6.8")]
    // Vulkan from HLSL.
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.5")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.6")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.8")]
    // Vulkan from GLSL.
    [InlineData("glslc", "vulkan-1.2", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.3", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    public void A_ray_a_function_traces_finds_on_a_device_what_the_test_computes(string compiler, string target, string version)
    {
        string name = $"{compiler}-{target}-{version}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-rays", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        string extension = target.StartsWith("vulkan", StringComparison.Ordinal) ? "vulkan-ray-query" : "d3d-ray-tracing";
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(
            HlslTestEnvironment.ProjectDirectory(RayQueryRun.Project), "-o", output, "--compiler", compiler, "--target", target, "--arch", version, "--target-extension", extension);

        // A machine without the compiler builds nothing to run.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, RayQueryRun.Shader + ".shader"));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
        Assert.Equal((RayQueryRun.GroupSize, 1, 1), (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ));
        ShaderAccelerationStructureInfo traced = Assert.Single(shader.Metadata.AccelerationStructures);
        Assert.Equal("Scene", traced.Name);
        Assert.Equal(ShaderStages.Compute, traced.Stages);
        Assert.True(RayQueryRun.Hits >= 12, "Too few rays of the test hit anything.");

        ShaderDevices.Computed Run(ShaderDevices.ComputeScene scene, string directory)
        {
            return shader.Metadata.Api == ShaderApi.Direct3D
                ? ShaderDevices.Direct3DCompute(shader, Path.Combine(output, directory), scene)
                : ShaderDevices.VulkanCompute(shader, Path.Combine(output, directory), scene);
        }

        ShaderDevices.Computed computed = Run(RayQueryRun.Given(shader.Metadata), "device");
        string[] calls = shader.Metadata.Api == ShaderApi.Direct3D
            ? new[] { "root", "bottom", "top", "pipeline", "constants", "elements", "written", "dispatch", "device-after", "map" }
            : new[] { "cs", "set-layout", "layout", "pipeline", "constants", "elements", "written", "bottom", "top", "sets", "dispatch", "wait", "map" };
        foreach (string call in calls) Assert.True(computed.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + computed.Log);
        RayQueryRun.Check(shader.Metadata, computed.Written, $"{name} on {computed.Device}\n{computed.Log}");

        // The scene somewhere else: the rays hit other things, and the check has to say so.
        ShaderDevices.Computed elsewhere = Run(RayQueryRun.Given(shader.Metadata, moved: 1f), "device-moved");
        Assert.True(RayQueryRun.Wrong(shader.Metadata, elsewhere.Written, name) != null, "The rays found the same in a scene that was moved: nothing shows that the scene of the job is what they are traced in.");
    }

    /// <summary>
    /// The stages of ray tracing of a shader run on a device, and the rays find what the test
    /// computes. The program makes the pipeline of Tests/Shaders/RayTracingRun of nothing but
    /// the file of the shader: the functions of its stages, its hit groups, and the sizes of
    /// what a ray carries. The ray generation function then traces the 32 rays of
    /// <see cref="RayQueryRun"/> through its scene, and every function that runs for a ray
    /// writes what it is told: a closest hit function for a triangle and one for a ball, the
    /// any hit function that decides on a triangle that is not opaque, the intersection
    /// function of the ball, one of two miss functions, and a callable function. The same
    /// scene, moved by a unit, has to be reported as wrong.
    /// </summary>
    [Theory]
    // Direct3D 12: HLSL 6.3 is the first with the stages of ray tracing.
    [InlineData("dxc", "d3d-12", "hlsl-6.3")]
    [InlineData("dxc", "d3d-12", "hlsl-6.5")]
    [InlineData("dxc", "d3d-12", "hlsl-6.6")]
    [InlineData("dxc", "d3d-12", "hlsl-6.8")]
    // Vulkan from HLSL: one program with an entry point for each function.
    [InlineData("dxc", "vulkan-1.2", "hlsl-6.3")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.5")]
    [InlineData("dxc", "vulkan-1.3", "hlsl-6.8")]
    // Vulkan from GLSL: a program for each function.
    [InlineData("glslc", "vulkan-1.2", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.3", "glsl-4.60")]
    [InlineData("glslc", "vulkan-1.4", "glsl-4.60")]
    public void The_stages_of_ray_tracing_find_on_a_device_what_the_test_computes(string compiler, string target, string version)
    {
        string name = $"{compiler}-{target}-{version}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-ray-tracing", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(RayTracingRun.Project), "-o", output, "--compiler", compiler, "--target", target, "--arch", version };
        bool vulkan = target.StartsWith("vulkan", StringComparison.Ordinal);
        // dxc names ray queries in every program of ray tracing that names a scene, so a build of HLSL for Vulkan names both extensions.
        foreach (string extension in !vulkan ? new[] { "d3d-ray-tracing" } : compiler == "dxc" ? new[] { "vulkan-ray-tracing", "vulkan-ray-query" } : new[] { "vulkan-ray-tracing" })
        {
            arguments.AddRange(new[] { "--target-extension", extension });
        }
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());

        // A machine without the compiler builds nothing to run.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, RayTracingRun.Shader + ".shader"));
        Assert.Equal(8, shader.Metadata.Stages.Length);
        Assert.Equal(new[] { "Triangles", "Balls" }, shader.Metadata.HitGroups.Select(group => group.Name));
        // HLSL is one library for all the functions, and GLSL a program for each.
        Assert.Equal(compiler == "dxc" ? 1 : 8, shader.Programs.Length);
        ShaderAccelerationStructureInfo traced = Assert.Single(shader.Metadata.AccelerationStructures);
        Assert.Equal("Scene", traced.Name);
        Assert.Equal(ShaderStages.RayGeneration, traced.Stages);
        (int triangles, int balls, int misses) = RayTracingRun.Kinds;
        Assert.True(triangles >= 10 && balls >= 2 && misses >= 6, $"The rays of the test hit {triangles} triangles and {balls} balls, and {misses} hit nothing: too few of a kind.");

        ShaderDevices.Computed Run(ShaderDevices.ComputeScene scene, string directory)
        {
            return shader.Metadata.Api == ShaderApi.Direct3D
                ? ShaderDevices.Direct3DCompute(shader, Path.Combine(output, directory), scene)
                : ShaderDevices.VulkanCompute(shader, Path.Combine(output, directory), scene);
        }

        ShaderDevices.Computed computed = Run(RayTracingRun.Given(shader.Metadata), "device");
        string[] calls = shader.Metadata.Api == ShaderApi.Direct3D
            ? new[] { "root", "bottom", "top", "state-object", "raygen-table", "miss-table", "hit-table", "callable-table", "constants", "elements", "written", "dispatch", "device-after", "map" }
            : new[] { "module", "set-layout", "layout", "pipeline", "group-handles", "tables", "constants", "elements", "written", "bottom", "top", "sets", "dispatch", "wait", "map" };
        foreach (string call in calls) Assert.True(computed.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + computed.Log);
        RayTracingRun.Check(shader.Metadata, computed.Written, $"{name} on {computed.Device}\n{computed.Log}");

        // The scene somewhere else: the rays hit other things, and the check has to say so.
        ShaderDevices.Computed elsewhere = Run(RayTracingRun.Given(shader.Metadata, moved: 1f), "device-moved");
        Assert.True(RayTracingRun.Wrong(shader.Metadata, elsewhere.Written, name) != null, "The rays found the same in a scene that was moved: nothing shows that the scene of the job is what they are traced in.");
    }

    /// <summary>
    /// A work graph runs on a Direct3D 12 device, and its nodes write what the test computes.
    /// The program makes the state object of Tests/Shaders/WorkGraphRun of nothing but the
    /// file of the shader: the library, every node of it, and the registers of the metadata.
    /// It then sends the node the graph starts at two records, and the nodes of every launch
    /// run: a broadcasting node for each record, a thread node that sends records to itself, a
    /// coalescing node, and a node that is sent records without values. Direct3D says how
    /// long a record of the first node is, which has to be what the test sends. The same
    /// records with another scale have to be reported as wrong.
    /// </summary>
    [Theory]
    [InlineData("hlsl-6.8")]
    public void A_work_graph_writes_on_a_device_what_the_test_computes(string version)
    {
        string name = $"dxc-d3d-12-{version}";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-devices-work-graph", name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory(WorkGraphRun.Project), "-o", output,
            "--compiler", "dxc", "--target", "d3d-12", "--arch", version, "--target-extension", "d3d-work-graphs");

        // A machine without the compiler builds nothing to run.
        Assert.SkipWhen(built.ExitCode != 0 && built.Error.Contains(" was not found", StringComparison.Ordinal), built.Error);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, WorkGraphRun.Shader + ".shader"));
        Assert.Equal(new[] { "Entry", "Leaf", "Gather", "Mark" }, shader.Metadata.Stages.Select(stage => stage.Name));
        Assert.All(shader.Metadata.Stages, stage => Assert.Equal(ShaderStage.Node, stage.Stage));
        Assert.Single(shader.Programs);
        (int leaf, int again, int gather, int mark) = WorkGraphRun.Kinds;
        Assert.True(leaf >= 8 && again >= 8 && gather >= 8 && mark >= 1, $"The records of the test go {leaf} times to Leaf, {again} times from Leaf to itself, {gather} times to Gather and {mark} times to Mark: too few of a kind.");

        ShaderDevices.Computed computed = ShaderDevices.Direct3DCompute(shader, Path.Combine(output, "device"), WorkGraphRun.Given(shader.Metadata));
        foreach (string call in new[] { "root", "state-object", "state-properties", "graph-properties", "constants", "written", "dispatch", "device-after", "map" })
        {
            Assert.True(computed.Calls.Contains(call), "The device was not asked for '" + call + "'.\n" + computed.Log);
        }
        // Direct3D found the four nodes in the library, starts the graph at the one no node sends to, and has a record of it as long as the test sends it.
        Assert.Contains("nodes 4 entries 1", computed.Log.Split('\n'));
        Assert.Contains($"entry Entry record {WorkGraphRun.RecordStride}", computed.Log.Split('\n'));
        WorkGraphRun.Check(shader.Metadata, computed.Written, $"{name} on {computed.Device}\n{computed.Log}");

        // Other records: the nodes write other values, and the check has to say so.
        ShaderDevices.Computed other = ShaderDevices.Direct3DCompute(shader, Path.Combine(output, "device-moved"), WorkGraphRun.Given(shader.Metadata, moved: 0.125f));
        Assert.True(WorkGraphRun.Wrong(shader.Metadata, other.Written, name) != null, "The nodes wrote the same for other records: nothing shows that the records of the job are what the graph runs for.");
    }
}
