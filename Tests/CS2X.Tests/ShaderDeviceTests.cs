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
}
