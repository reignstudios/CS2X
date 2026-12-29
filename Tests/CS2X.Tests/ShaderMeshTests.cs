using CS2X.Core;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Mesh and amplification functions. A mesh function ([Mesh]) stands in place of everything in
/// front of the pixel function: the threads of a group write the vertices and the primitives of
/// a small mesh to arrays. An amplification function ([Amplification]) runs before it, says how
/// many groups of the mesh function run (DispatchMesh) and hands them a struct. HLSL has both
/// from 6.5 on, for Direct3D 12 and for Vulkan 1.2 and later; GLSL from 4.50 on, for Vulkan
/// alone (CS2X writes none for OpenGL, and GLSL ES has none); the Metal Shading Language from
/// 3.0 on, as a mesh function and an object function. Direct3D 12 and Vulkan run them only on a
/// device that has the feature, so a build has them only with the extension of the target.
///
/// Tests/Shaders/Mesh has four shaders: Meshes (an amplification function that hands on a
/// struct, a mesh function that writes triangles with a value for each primitive, and a pixel
/// function that reads it), Wider (an override of the amplification function), Wires (a mesh
/// function alone that writes lines) and Grid (a group of threads in two directions, all four
/// numbers of a thread, a buffer of elements read in a function the mesh function calls).
/// Tests/Shaders/Diagnostics/Mesh is what the analyzers refuse, the same lines for the three
/// targets. Tests/Shaders/MeshDraw is the shader the devices draw with (<see cref="ShaderDeviceTests"/>).
/// </summary>
public class ShaderMeshTests
{
    private const string Project = "Mesh";
    private const string Hlsl = HlslTestEnvironment.MeshStandardName;
    private const string Glsl = "glsl-4.50";
    private const string Msl = "msl-3.0";
    private const ShaderApi Vulkan = ShaderApi.Vulkan;

    private sealed record Shape(string Shader, bool Amplified, int X, int Y, int Z, int Vertices, int Primitives, ShaderPrimitive Writes, params string[] OfAPrimitive);

    private static readonly Shape[] All =
    {
        new("Meshes", true, 4, 1, 1, 64, 126, ShaderPrimitive.Triangles, "TEXCOORD3", "TEXCOORD4"),
        new("Wider", true, 4, 1, 1, 64, 126, ShaderPrimitive.Triangles, "TEXCOORD3", "TEXCOORD4"),
        new("Wires", false, 1, 1, 1, 2, 1, ShaderPrimitive.Lines),
        new("Grid", false, 2, 2, 1, 4, 2, ShaderPrimitive.Triangles)
    };

    private static Shape Find(string shader) => All.Single(each => each.Shader == shader);

    private static ShaderStage[] StagesOf(Shape shape)
    {
        return shape.Amplified ? new[] { ShaderStage.Amplification, ShaderStage.Mesh, ShaderStage.Pixel } : new[] { ShaderStage.Mesh, ShaderStage.Pixel };
    }

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    /// <summary>The shaders whose sources and metadata are held to files of the project.</summary>
    public static IEnumerable<TheoryDataRow<string>> Written()
    {
        foreach (string shader in new[] { "Meshes", "Wires" }) yield return new TheoryDataRow<string>(shader);
    }

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    /// <summary>The metadata of a shader in each language and for each graphics API it is written for.</summary>
    private static IEnumerable<(string Build, ShaderMetadata Metadata)> Builds(string shader)
    {
        yield return ("HLSL for Direct3D 12", HlslTestEnvironment.Metadata(Project, shader, Hlsl));
        yield return ("HLSL for Vulkan", HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan));
        yield return ("GLSL for Vulkan", GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan));
        yield return ("Metal", MetalTestEnvironment.Metadata(Project, shader, Msl));
    }

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL: the functions have the threads of a group in front of them, the mesh function what
    /// it writes ("out vertices", "out indices", "out primitives") and what it is handed ("in
    /// payload"), and the amplification function hands on a variable the threads of its group
    /// share. For Vulkan the pixel function says which of its values are of a primitive, in the
    /// words dxc has for it.
    /// </summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_HLSL_of_a_shader_with_a_mesh_function_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.5.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl));
        Assert.Equal(Expected($"{shader}.hlsl-6.5.vulkan.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl, Vulkan));
    }

    /// <summary>GLSL: two sources of their own, "&lt;Class&gt;.task" with the amplification function and "&lt;Class&gt;.mesh" with the mesh function, and the pixel stage reads the names the mesh stage writes.</summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_GLSL_of_a_shader_with_a_mesh_function_is_the_expected_one(string shader)
    {
        string name = $"{shader}.{Glsl}.vulkan";
        if (Find(shader).Amplified) Assert.Equal(Expected(name + ".task"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Amplification, Glsl, Vulkan));
        Assert.Equal(Expected(name + ".mesh"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Mesh, Glsl, Vulkan));
        Assert.Equal(Expected(name + ".frag"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Pixel, Glsl, Vulkan));
    }

    /// <summary>The Metal Shading Language: "&lt;Class&gt;.object.metal" with the amplification function, which is an object function to Metal, and "&lt;Class&gt;.mesh.metal".</summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_Metal_source_of_a_shader_with_a_mesh_function_is_the_expected_one(string shader)
    {
        if (Find(shader).Amplified) Assert.Equal(Expected($"{shader}.{Msl}.object.metal"), MetalTestEnvironment.Source(Project, shader, ShaderStage.Amplification, Msl));
        Assert.Equal(Expected($"{shader}.{Msl}.mesh.metal"), MetalTestEnvironment.Source(Project, shader, ShaderStage.Mesh, Msl));
        Assert.Equal(Expected($"{shader}.{Msl}.frag.metal"), MetalTestEnvironment.Source(Project, shader, ShaderStage.Pixel, Msl));
    }

    [Theory]
    [MemberData(nameof(Written))]
    public void The_metadata_says_what_the_mesh_stages_are(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.5.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl)));
        Assert.Equal(Expected($"{shader}.hlsl-6.5.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan)));
        Assert.Equal(Expected($"{shader}.{Glsl}.vulkan.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan)));
        Assert.Equal(Expected($"{shader}.{Msl}.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(Project, shader, Msl)));
    }

    /// <summary>
    /// A shader with a mesh function has the amplification stage, where it has that function,
    /// the mesh stage and the pixel stage, in that order, and no vertex stage. Both stages say
    /// the threads of a group, and the mesh stage the most vertices and primitives a group
    /// writes and whether they are triangles or lines: in every language, for every graphics
    /// API. What the vertex stream of the pixel function is made of are the values of a vertex
    /// and those of a primitive.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_has_the_mesh_in_every_language(string shader)
    {
        Shape shape = Find(shader);
        foreach ((string build, ShaderMetadata metadata) in Builds(shader))
        {
            Assert.Equal(StagesOf(shape), metadata.Stages.Select(stage => stage.Stage));
            Assert.False(metadata.TryGetStage(ShaderStage.Vertex, out _));
            Assert.Empty(metadata.VertexInputs);

            Assert.True(metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo mesh), build);
            Assert.Equal((shape.X, shape.Y, shape.Z), (mesh.GroupSizeX, mesh.GroupSizeY, mesh.GroupSizeZ));
            Assert.Equal((shape.Vertices, shape.Primitives, shape.Writes), (mesh.MaxVertices, mesh.MaxPrimitives, mesh.OutputPrimitive));
            Assert.Equal(ShaderPrimitive.None, mesh.InputPrimitive);

            Assert.Equal(shape.Amplified, metadata.TryGetStage(ShaderStage.Amplification, out ShaderStageInfo amplification));
            if (shape.Amplified)
            {
                Assert.Equal((4, 1, 1), (amplification.GroupSizeX, amplification.GroupSizeY, amplification.GroupSizeZ));
                Assert.Equal((0, 0, ShaderPrimitive.None), (amplification.MaxVertices, amplification.MaxPrimitives, amplification.OutputPrimitive));
            }

            // What is handed on is a Float4, four numbers and one more: 36 bytes as HLSL and GLSL count them, and 48 as a struct of Metal lies.
            Assert.Equal(shape.Amplified ? (build == "Metal" ? 48 : 36) : 0, metadata.MaxPayloadSize);

            string[] written = metadata.VertexOutputs.Select(element => element.Semantic + element.SemanticIndex.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            Assert.Equal(new[] { "SV_Position0", "COLOR0" }.Concat(shape.OfAPrimitive), written);
        }
    }

    /// <summary>
    /// Each language has its own words for the same mesh: what the function writes, the most
    /// of it, triangles or lines, the threads of a group, and what a thread is told.
    /// </summary>
    [Fact]
    public void Each_language_says_the_mesh_in_its_own_words()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Meshes", Hlsl);
        Assert.Contains("groupshared Meshlets meshlets;\n\n[numthreads(4, 1, 1)]\nvoid Amplify(uint index : SV_GroupIndex, uint3 group : SV_GroupID)\n{\n", hlsl);
        Assert.Contains("    DispatchMesh(1u, 1u, 1u, meshlets);\n}\n", hlsl);
        Assert.Contains("[numthreads(4, 1, 1)]\n[outputtopology(\"triangle\")]\nvoid Mesh(uint index : SV_GroupIndex, uint3 thread : SV_GroupThreadID, in payload Meshlets meshlets_2, " +
            "out vertices MeshVertex vertices[64], out indices uint3 triangles[126], out primitives Flat primitives[126])\n{\n    SetMeshOutputCounts(3u, 1u);\n", hlsl);
        Assert.Contains("        vertices[(int)(index)] = vertex;\n", hlsl);
        Assert.Contains("        triangles[0] = uint3(0u, 1u, 2u);\n", hlsl);
        Assert.Contains("        primitives[0] = flat;\n", hlsl);
        Assert.Contains("[numthreads(1, 1, 1)]\n[outputtopology(\"line\")]\nvoid Mesh(out vertices MeshVertex vertices[2], out indices uint2 lines[1])\n", HlslTestEnvironment.Source(Project, "Wires", Hlsl));
        Assert.Contains("void Mesh(uint3 id : SV_DispatchThreadID, uint3 group : SV_GroupID, uint3 thread : SV_GroupThreadID, uint index : SV_GroupIndex, out vertices MeshVertex vertices[4], out indices uint3 triangles[2])\n",
            HlslTestEnvironment.Source(Project, "Grid", Hlsl));

        string task = GlslTestEnvironment.Source(Project, "Meshes", ShaderStage.Amplification, Glsl, Vulkan);
        Assert.StartsWith("#version 450 core\n// Meshes: the amplification function 'Amplify' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Meshes.\n#extension GL_EXT_mesh_shader : require\n", task);
        Assert.Contains("layout(local_size_x = 4, local_size_y = 1, local_size_z = 1) in;\n", task);
        Assert.Contains("taskPayloadSharedEXT Meshlets meshlets;\n", task);
        Assert.Contains("    EmitMeshTasksEXT(1u, 1u, 1u);\n}\n", task);
        Assert.Contains("void main()\n{\n    Amplify(gl_LocalInvocationIndex, gl_WorkGroupID);\n}\n", task);

        string mesh = GlslTestEnvironment.Source(Project, "Meshes", ShaderStage.Mesh, Glsl, Vulkan);
        Assert.Contains("#extension GL_EXT_mesh_shader : require\n", mesh);
        Assert.Contains("layout(local_size_x = 4, local_size_y = 1, local_size_z = 1) in;\nlayout(triangles, max_vertices = 64, max_primitives = 126) out;\n", mesh);
        Assert.Contains("layout(location = 0) out vec4 mo_COLOR0[];\nlayout(location = 1) perprimitiveEXT out float mp_TEXCOORD3[];\nlayout(location = 2) perprimitiveEXT flat out uint mp_TEXCOORD4[];\n", mesh);
        Assert.Contains("taskPayloadSharedEXT Meshlets meshlets;\n", mesh);
        Assert.Contains("void cs2x_set_vertex(int index, MeshVertex value)\n{\n    gl_MeshVerticesEXT[index].gl_Position = value.Position;\n    mo_COLOR0[index] = value.Color;\n}\n", mesh);
        Assert.Contains("void cs2x_set_primitive(int index, Flat value)\n{\n    mp_TEXCOORD3[index] = value.Fade;\n    mp_TEXCOORD4[index] = value.Id;\n}\n", mesh);
        Assert.Contains("    SetMeshOutputsEXT(3u, 1u);\n", mesh);
        Assert.Contains("        cs2x_set_vertex(int(index), vertex);\n", mesh);
        Assert.Contains("        gl_PrimitiveTriangleIndicesEXT[0] = uvec3(0u, 1u, 2u);\n", mesh);
        Assert.Contains("        cs2x_set_primitive(0, flat_);\n", mesh);
        Assert.Contains("void main()\n{\n    Mesh(gl_LocalInvocationIndex, gl_LocalInvocationID);\n}\n", mesh);

        // The pixel stage reads the values of a primitive as such, and asks for the extension that has the word.
        string pixel = GlslTestEnvironment.Source(Project, "Meshes", ShaderStage.Pixel, Glsl, Vulkan);
        Assert.Equal(new[] { "GL_EXT_mesh_shader" }, GlslTestEnvironment.Asks(pixel));
        Assert.Contains("layout(location = 0) in vec4 mo_COLOR0;\nlayout(location = 1) perprimitiveEXT in float mp_TEXCOORD3;\nlayout(location = 2) perprimitiveEXT flat in uint mp_TEXCOORD4;\n", pixel);
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Wires", ShaderStage.Pixel, Glsl, Vulkan)));

        string lines = GlslTestEnvironment.Source(Project, "Wires", ShaderStage.Mesh, Glsl, Vulkan);
        Assert.Contains("layout(lines, max_vertices = 2, max_primitives = 1) out;\n", lines);
        Assert.Contains("    gl_PrimitiveLineIndicesEXT[0] = uvec2(0u, 1u);\n", lines);
        string grid = GlslTestEnvironment.Source(Project, "Grid", ShaderStage.Mesh, Glsl, Vulkan);
        Assert.Contains("layout(local_size_x = 2, local_size_y = 2, local_size_z = 1) in;\n", grid);
        Assert.Contains("    cs2x_set_vertex(int(index), vertex);\n", grid);
        Assert.Contains("            gl_PrimitiveTriangleIndicesEXT[int(i)] = uvec3(i, i + 1u, i + 2u);\n", grid);
        Assert.Contains("void main()\n{\n    Mesh(gl_GlobalInvocationID, gl_WorkGroupID, gl_LocalInvocationID, gl_LocalInvocationIndex);\n}\n", grid);

        // Metal: the three arrays are one object, which is what the vertices, the numbers of a primitive and its values are handed to.
        string metal = MetalTestEnvironment.Source(Project, "Meshes", ShaderStage.Mesh, Msl);
        Assert.Contains("struct mesh_vertex\n{\n    float4 Position [[position]];\n    float4 Color [[user(COLOR0)]];\n};\n\nstruct mesh_primitive\n{\n    float Fade [[user(TEXCOORD3)]];\n    uint Id [[user(TEXCOORD4)]];\n};\n\n" +
            "using cs2x_mesh_type = metal::mesh<mesh_vertex, mesh_primitive, 64, 126, metal::topology::triangle>;\n", metal);
        Assert.Contains("static void cs2x_set_vertex(cs2x_mesh_type cs2x_mesh, int index, MeshVertex value)\n{\n    mesh_vertex written;\n    written.Position = value.Position;\n    written.Color = value.Color;\n    cs2x_mesh.set_vertex(uint(index), written);\n}\n", metal);
        Assert.Contains("static void cs2x_set_triangle(cs2x_mesh_type cs2x_mesh, int index, uint3 value)\n{\n    cs2x_mesh.set_index((uint(index) * 3u) + 0u, value.x);\n    cs2x_mesh.set_index((uint(index) * 3u) + 1u, value.y);\n    cs2x_mesh.set_index((uint(index) * 3u) + 2u, value.z);\n}\n", metal);
        Assert.Contains("static void Mesh(constant Globals& globals, constant Scene& Frame, uint index, uint3 thread_, const object_data Meshlets& meshlets, cs2x_mesh_type cs2x_mesh)\n{\n    cs2x_mesh.set_primitive_count(1u);\n", metal);
        Assert.Contains("        cs2x_set_vertex(cs2x_mesh, int(index), vertex_);\n", metal);
        Assert.Contains("        cs2x_set_triangle(cs2x_mesh, 0, uint3(0u, 1u, 2u));\n", metal);
        Assert.Contains("        cs2x_set_primitive(cs2x_mesh, 0, flat);\n", metal);
        Assert.Contains("[[mesh, max_total_threads_per_threadgroup(4)]]\nvoid mesh_main(cs2x_mesh_type cs2x_mesh, ", metal);
        Assert.Contains(" [[thread_index_in_threadgroup]], uint3 thread_ [[thread_position_in_threadgroup]], const object_data Meshlets& ", metal);
        Assert.Contains(" [[payload]], constant Globals& globals [[buffer(0)]], constant Scene& Frame [[buffer(1)]])\n", metal);

        string wires = MetalTestEnvironment.Source(Project, "Wires", ShaderStage.Mesh, Msl);
        Assert.Contains("using cs2x_mesh_type = metal::mesh<mesh_vertex, void, 2, 1, metal::topology::line>;\n", wires);
        Assert.Contains("static void cs2x_set_line(cs2x_mesh_type cs2x_mesh, int index, uint2 value)\n{\n    cs2x_mesh.set_index((uint(index) * 2u) + 0u, value.x);\n    cs2x_mesh.set_index((uint(index) * 2u) + 1u, value.y);\n}\n", wires);
        Assert.Contains("[[mesh, max_total_threads_per_threadgroup(1)]]\nvoid mesh_main(cs2x_mesh_type cs2x_mesh)\n{\n    Mesh(cs2x_mesh);\n}\n", wires);

        // The language has no place for the shape of a group: it takes the number of its threads, and the metadata has the shape.
        string gridOfMetal = MetalTestEnvironment.Source(Project, "Grid", ShaderStage.Mesh, Msl);
        Assert.Contains("[[mesh, max_total_threads_per_threadgroup(4)]]\nvoid mesh_main(cs2x_mesh_type cs2x_mesh, uint3 id [[thread_position_in_grid]], uint3 group [[threadgroup_position_in_grid]], " +
            "uint3 thread_ [[thread_position_in_threadgroup]], uint index [[thread_index_in_threadgroup]], constant Globals& globals [[buffer(0)]], const device float4* Corners [[buffer(1)]])\n", gridOfMetal);

        string objects = MetalTestEnvironment.Source(Project, "Meshes", ShaderStage.Amplification, Msl);
        Assert.Contains("static void Amplify(uint index, uint3 group, object_data Meshlets& meshlets, mesh_grid_properties cs2x_grid)\n{\n", objects);
        Assert.Contains("    cs2x_grid.set_threadgroups_per_grid(uint3(1u, 1u, 1u));\n}\n", objects);
        Assert.Contains("[[object, max_total_threads_per_threadgroup(4)]]\nvoid object_main(uint index [[thread_index_in_threadgroup]], uint3 group [[threadgroup_position_in_grid]], object_data Meshlets& meshlets [[payload]], mesh_grid_properties cs2x_grid)\n" +
            "{\n    Amplify(index, group, meshlets, cs2x_grid);\n}\n", objects);

        // The pixel function finds a value of a primitive as it finds one of a vertex, by its name.
        Assert.Contains("struct fragment_in\n{\n    float4 Position [[position]];\n    float4 Color [[user(COLOR0)]];\n    float Fade [[user(TEXCOORD3)]];\n    uint Id [[user(TEXCOORD4)]];\n};\n", MetalTestEnvironment.Source(Project, "Meshes", ShaderStage.Pixel, Msl));
    }

    /// <summary>
    /// The HLSL of a build for Vulkan is the one of Direct3D but for what says that a value the
    /// pixel function reads is of a primitive: dxc has no word of HLSL for it, so the fields
    /// have the decoration of SPIR-V and the function names the extension and the capability.
    /// A shader without such a value is the same text for both.
    /// </summary>
    [Fact]
    public void The_HLSL_for_Vulkan_differs_only_in_what_says_a_value_is_of_a_primitive()
    {
        string[] direct3D = HlslTestEnvironment.Source(Project, "Meshes", Hlsl).Split('\n');
        string[] vulkan = HlslTestEnvironment.Source(Project, "Meshes", Hlsl, Vulkan).Split('\n');
        string[] added = vulkan.Where(line => !direct3D.Contains(line)).ToArray();
        Assert.Equal(new[]
        {
            "    [[vk::ext_decorate(5271)]] float Fade : TEXCOORD3;",
            "    [[vk::ext_decorate(5271)]] uint Id : TEXCOORD4;",
            "[[vk::ext_extension(\"SPV_EXT_mesh_shader\")]]",
            "[[vk::ext_capability(5283)]]"
        }, added);
        Assert.Empty(direct3D.Where(line => !vulkan.Contains(line)));
        Assert.Equal(direct3D.Length + 2, vulkan.Length);

        // The fields of the struct the mesh function writes for a primitive are not marked: "out primitives" says it for them.
        Assert.Contains("struct Flat\n{\n    float Fade : TEXCOORD3;\n    uint Id : TEXCOORD4;\n};\n", string.Join("\n", vulkan));
        foreach (string shader in new[] { "Wires", "Grid" }) Assert.Equal(HlslTestEnvironment.Source(Project, shader, Hlsl), HlslTestEnvironment.Source(Project, shader, Hlsl, Vulkan));
    }

    /// <summary>
    /// An override is the amplification function of what it overrides: it has the threads of a
    /// group and what its parameters are from the method that is marked, and it is the one
    /// that is written.
    /// </summary>
    [Fact]
    public void An_override_is_the_amplification_function_of_what_it_overrides()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Wider", Hlsl);
        Assert.Contains("[numthreads(4, 1, 1)]\nvoid Amplify(uint index : SV_GroupIndex, uint3 group : SV_GroupID)\n{\n    meshlets.First[(int)(index)] = index;\n", hlsl);
        Assert.Contains("    DispatchMesh(2u, 1u, 1u, meshlets);\n", hlsl);
        Assert.DoesNotContain("DispatchMesh(1u, 1u, 1u", hlsl);

        string glsl = GlslTestEnvironment.Source(Project, "Wider", ShaderStage.Amplification, Glsl, Vulkan);
        Assert.Contains("layout(local_size_x = 4, local_size_y = 1, local_size_z = 1) in;\n", glsl);
        Assert.Contains("    EmitMeshTasksEXT(2u, 1u, 1u);\n", glsl);
        Assert.Contains("    Amplify(gl_LocalInvocationIndex, gl_WorkGroupID);\n", glsl);

        string metal = MetalTestEnvironment.Source(Project, "Wider", ShaderStage.Amplification, Msl);
        Assert.Contains("    cs2x_grid.set_threadgroups_per_grid(uint3(2u, 1u, 1u));\n", metal);
        Assert.Contains("[[object, max_total_threads_per_threadgroup(4)]]\nvoid object_main(uint index [[thread_index_in_threadgroup]], uint3 group [[threadgroup_position_in_grid]], object_data Meshlets& meshlets [[payload]], mesh_grid_properties cs2x_grid)\n", metal);
    }

    /// <summary>
    /// The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: every
    /// buffer at the same binding, every value the mesh function writes at the same location,
    /// and the same mesh.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_shader_with_a_mesh_function_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan);
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (glsl.Api, (int)glsl.ApiMajor, (int)glsl.ApiMinor));
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (hlsl.Api, (int)hlsl.ApiMajor, (int)hlsl.ApiMinor));
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)));
        Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Set, buffer.Binding, buffer.Stages)), glsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)), glsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)));
        Assert.Equal(hlsl.PixelOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)), glsl.PixelOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)));
        Assert.Equal(hlsl.MaxPayloadSize, glsl.MaxPayloadSize);
        for (int stage = 0; stage < hlsl.Stages.Length; stage++)
        {
            ShaderStageInfo one = hlsl.Stages[stage];
            ShaderStageInfo other = glsl.Stages[stage];
            Assert.Equal((one.Stage, one.GroupSizeX, one.GroupSizeY, one.GroupSizeZ, one.MaxVertices, one.MaxPrimitives, one.OutputPrimitive),
                (other.Stage, other.GroupSizeX, other.GroupSizeY, other.GroupSizeZ, other.MaxVertices, other.MaxPrimitives, other.OutputPrimitive));
        }

        // A stage of a mesh shader is marked as such on what it reads: the buffer of Grid is read by the mesh function alone.
        if (shader == "Grid") Assert.Equal(ShaderStages.Mesh, Assert.Single(hlsl.Buffers).Stages);
        if (shader == "Meshes") Assert.Equal(ShaderStages.Mesh, Assert.Single(hlsl.ConstantBuffers).Stages);
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach (Shape shape in All)
        {
            foreach (string standard in new[] { "hlsl-6.5", "hlsl-6.6" }) yield return new TheoryDataRow<string, string>(shape.Shader, standard);
        }
    }

    /// <summary>
    /// dxc compiles the amplification, the mesh and the pixel function for Direct3D 12, each to
    /// a program of its own in the file of the shader (a DXIL container), with the profiles
    /// "as", "ms" and "ps" of the version.
    /// </summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compiler_of_Direct3D_12_takes_a_mesh_and_an_amplification_function(string shader, string standard)
    {
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Shape shape = Find(shader);
        Assert.Equal((ShaderApi.Direct3D, 12), (binary.Metadata.Api, (int)binary.Metadata.ApiMajor));
        Assert.Equal(StagesOf(shape), binary.Metadata.Stages.Select(stage => stage.Stage));
        string version = standard.Substring("hlsl-".Length).Replace('.', '_');
        Assert.Equal(StagesOf(shape).Select(stage => (stage == ShaderStage.Amplification ? "as_" : stage == ShaderStage.Mesh ? "ms_" : "ps_") + version), binary.Metadata.Stages.Select(stage => stage.Profile));
        foreach (ShaderStage stage in StagesOf(shape))
        {
            Assert.True(binary.TryGetProgram(stage, out byte[] code));
            Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(code, 0, 4));
        }
    }

    public static IEnumerable<TheoryDataRow<string, bool>> ForVulkan()
    {
        foreach (Shape shape in All)
        {
            yield return new TheoryDataRow<string, bool>(shape.Shader, true);
            yield return new TheoryDataRow<string, bool>(shape.Shader, false);
        }
    }

    /// <summary>
    /// Vulkan, from both languages: the modules of the amplification and the mesh function are a
    /// task and a mesh stage of SPV_EXT_mesh_shader, written for Vulkan 1.2 (SPIR-V 1.5), and
    /// they say what the metadata says: the threads of a group, the most vertices and primitives
    /// of the mesh, and triangles or lines. Every value the mesh function writes and the pixel
    /// function reads has the location of the metadata, and the values of a primitive are
    /// marked as such in both modules. spirv-val takes each module for Vulkan 1.2.
    /// </summary>
    [Theory]
    [MemberData(nameof(ForVulkan))]
    public void The_SPIR_V_of_a_mesh_shader_says_what_the_metadata_says(string shader, bool hlsl)
    {
        ShaderBinary binary;
        string folder;
        if (hlsl)
        {
            HlslTestEnvironment.SkipWithoutCompiler(Hlsl, Vulkan);
            binary = HlslTestEnvironment.Binary(Project, shader, Hlsl, Vulkan);
            folder = Path.GetDirectoryName(HlslTestEnvironment.Shader(Project, shader, Hlsl, Vulkan).BinaryFile)!;
        }
        else
        {
            GlslTestEnvironment.SkipWithoutGlslc();
            binary = GlslTestEnvironment.Binary(Project, shader, Glsl, Vulkan);
            folder = Path.GetDirectoryName(GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).BinaryFile)!;
        }
        Shape shape = Find(shader);
        ShaderMetadata metadata = binary.Metadata;
        Assert.Equal(StagesOf(shape), metadata.Stages.Select(stage => stage.Stage));

        // The names of what a stage reads and writes are in a module only when it was compiled with them: dxc keeps them, and glslc as a build runs it does not,
        // so the sources of the GLSL are compiled once more with them, for the locations alone.
        var modules = new Dictionary<ShaderStage, SpirvModule>();
        var named = new Dictionary<ShaderStage, SpirvModule>();
        string? validator = GlslTestEnvironment.SdkTool("spirv-val");
        foreach (ShaderStageInfo stage in metadata.Stages)
        {
            Assert.True(binary.TryGetProgram(stage.Stage, out byte[] code));
            var module = new SpirvModule(code);
            modules.Add(stage.Stage, module);
            if (hlsl)
            {
                named.Add(stage.Stage, module);
            }
            else
            {
                string source = GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).Sources.Single(each => each.Stage == stage.Stage).File;
                string withNames = Path.Combine(folder, shader + "." + stage.Stage + ".named.spv");
                ProcessResult compiled = GlslToolchain.Compile(GlslToolchain.FindGlslc()!, stage.Stage, source, withNames, debug: true, vulkanMinor: 2);
                Assert.True(compiled.Success, compiled.Output);
                named.Add(stage.Stage, new SpirvModule(File.ReadAllBytes(withNames)));
            }
            Assert.Equal((SpirvModule.ExecutionModelOf(stage.Stage), stage.EntryPoint), Assert.Single(module.EntryPoints));
            Assert.Equal(0x00010500u, module.Version);
            if (stage.Stage != ShaderStage.Pixel)
            {
                Assert.Contains(SpirvModule.CapabilityMeshShading, module.Capabilities);
                Assert.Equal((stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ), module.LocalSize);
            }
            if (validator == null) continue;
            string file = Path.Combine(folder, shader + "." + stage.Stage + ".spv");
            File.WriteAllBytes(file, code);
            ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.2", file }, null, null, TimeSpan.FromMinutes(1));
            Assert.True(valid.Success, $"{shader}, {stage.Stage}: spirv-val says\n{valid.Output}");
        }

        SpirvModule mesh = modules[ShaderStage.Mesh];
        Assert.True(metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo info));
        Assert.Equal(info.MaxVertices, mesh.OutputVertices);
        Assert.Equal(info.MaxPrimitives, mesh.OutputPrimitives);
        Assert.Contains(info.OutputPrimitive == ShaderPrimitive.Lines ? SpirvModule.ModeOutputLinesOfMesh : SpirvModule.ModeOutputTrianglesOfMesh, mesh.Modes);
        Assert.DoesNotContain(info.OutputPrimitive == ShaderPrimitive.Lines ? SpirvModule.ModeOutputTrianglesOfMesh : SpirvModule.ModeOutputLinesOfMesh, mesh.Modes);

        // Every value with a location is one of the metadata, at that location, in the mesh stage and in the pixel stage.
        ShaderElement Of(string name) => Assert.Single(metadata.VertexOutputs, element => element.Location >= 0 && name.EndsWith(element.Semantic + element.SemanticIndex.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal));
        SpirvModule pixel = named[ShaderStage.Pixel];
        Dictionary<string, int> written = named[ShaderStage.Mesh].Outputs();
        Assert.Equal(metadata.VertexOutputs.Count(element => element.Location >= 0), written.Count);
        foreach ((string name, int location) in written) Assert.Equal(Of(name).Location, location);
        foreach ((string name, int location) in pixel.Inputs()) Assert.Equal(Of(name).Location, location);

        // What is one for a primitive is marked in the stage that writes it and in the stage that reads it.
        string[] Semantics(IEnumerable<string> names) => names.Select(name => Of(name)).OrderBy(element => element.Location).Select(element => element.Semantic + element.SemanticIndex.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Assert.Equal(shape.OfAPrimitive, Semantics(named[ShaderStage.Mesh].PerPrimitive()));
        Assert.Equal(shape.OfAPrimitive, Semantics(pixel.PerPrimitive()));
        if (shape.OfAPrimitive.Length > 0) Assert.Contains(SpirvModule.CapabilityMeshShading, modules[ShaderStage.Pixel].Capabilities);
    }

    /// <summary>
    /// The command line builds the shaders of a project with mesh functions for each language:
    /// "&lt;Class&gt;.hlsl" has the functions, GLSL has "&lt;Class&gt;.task" and
    /// "&lt;Class&gt;.mesh", and Metal "&lt;Class&gt;.object.metal" and "&lt;Class&gt;.mesh.metal".
    /// </summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.5 --target-extension d3d-mesh-shader", "Meshes.hlsl", "Grid.hlsl", 4)]
    [InlineData("dxc", "--arch hlsl-6.6 --target d3d-12 --target-extension D3D-Mesh-Shader", "Meshes.hlsl", "Grid.hlsl", 4)]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.2 --target-extension vulkan-mesh-shader", "Meshes.hlsl", "Grid.hlsl", 4)]
    [InlineData("dxc", "--arch hlsl-6.6 --target vulkan-1.3 --target-extension vulkan-mesh-shader", "Meshes.hlsl", "Grid.hlsl", 4)]
    [InlineData("glslc", "--target vulkan-1.2 --target-extension vulkan-mesh-shader", "Meshes.task", "Meshes.mesh", 10)]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.4 --target-extension vulkan-mesh-shader", "Meshes.task", "Wires.mesh", 10)]
    [InlineData("metal", "--arch msl-3.0", "Meshes.object.metal", "Meshes.mesh.metal", 10)]
    [InlineData("metal", "--target metal-3.1", "Wider.object.metal", "Wires.mesh.metal", 10)]
    public void The_command_line_writes_the_sources_of_a_shader_with_a_mesh_function(string compiler, string more, string one, string other, int files)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "mesh-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        string written = string.Join(", ", Directory.GetFiles(output).Select(Path.GetFileName));
        Assert.True(File.Exists(Path.Combine(output, one)), written);
        Assert.True(File.Exists(Path.Combine(output, other)), written);
        Assert.Equal(files, Directory.GetFiles(output).Length);
    }

    /// <summary>
    /// What the command line refuses: a build without the extension of its graphics API, the
    /// extension of another API or of a version without mesh functions, a Vulkan before 1.2,
    /// and OpenGL, for which CS2X writes no mesh functions.
    /// </summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.5",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'). Direct3D 12 runs one only on a device that has mesh shaders (MeshShaderTier of D3D12_FEATURE_D3D12_OPTIONS7), which not all graphics hardware has. " +
        "Draw with a vertex function, or add '--target-extension d3d-mesh-shader', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.2",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'). Vulkan runs one only on a device that has the extension VK_EXT_mesh_shader, which not all graphics hardware has. " +
        "Draw with a vertex function, or add '--target-extension vulkan-mesh-shader', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.1 --target-extension vulkan-mesh-shader",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for Vulkan 1.1. dxc writes a mesh function for Vulkan 1.2 and later (--target vulkan-1.2).")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.0 --target-extension vulkan-mesh-shader",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for Vulkan 1.0. dxc writes a mesh function for Vulkan 1.2 and later (--target vulkan-1.2).")]
    [InlineData("dxc", "--arch hlsl-6.4 --target-extension d3d-mesh-shader",
        "extension 'd3d-mesh-shader' (--target-extension) is for hlsl-6.5 and later alone, and the build is for hlsl-6.4. It allows a mesh function and an amplification function ([Mesh], [Amplification]), " +
        "which a Direct3D 12 device runs only where it has mesh shaders (MeshShaderTier): HLSL has no mesh function before 6.5, and the name for Vulkan is vulkan-mesh-shader.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target-extension vulkan-mesh-shader",
        "extension 'vulkan-mesh-shader' (--target-extension) is for Vulkan alone, and the build is for d3d-12 (Direct3D 12). It allows a mesh function and an amplification function ([Mesh], [Amplification]), " +
        "which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader: HLSL has no mesh function before 6.5, and the name for Direct3D is d3d-mesh-shader.")]
    [InlineData("glslc", "--target vulkan-1.2",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'). Vulkan runs one only on a device that has the extension VK_EXT_mesh_shader, which not all graphics hardware has. " +
        "Draw with a vertex function, or add '--target-extension vulkan-mesh-shader', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("glslc", "--target-extension vulkan-mesh-shader",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for Vulkan 1.0. A mesh function is written for Vulkan 1.2 and later (--target vulkan-1.2).")]
    [InlineData("glslc", "--target vulkan-1.1 --target-extension vulkan-mesh-shader",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for Vulkan 1.1. A mesh function is written for Vulkan 1.2 and later (--target vulkan-1.2).")]
    [InlineData("glslc", "--arch glsl-4.40 --target vulkan-1.2 --target-extension vulkan-mesh-shader",
        "extension 'vulkan-mesh-shader' (--target-extension) is for glsl-4.50 and glsl-4.60 alone, and the build is for glsl-4.40. It allows a mesh function and an amplification function ([Mesh], [Amplification]), " +
        "which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader: GLSL has mesh functions from 4.50 on and GLSL ES has none, and CS2X writes none for OpenGL and OpenGL ES.")]
    [InlineData("driver", "--target opengl-4.6",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for OpenGL, which has none in any version. CS2X writes the mesh functions of GLSL for Vulkan (--compiler glslc --target vulkan-1.2).")]
    [InlineData("driver", "--arch glsl-4.50",
        "Shader 'Demo.Meshes': it has a mesh function ('Mesh'), and the build is for OpenGL, which has none in any version. CS2X writes the mesh functions of GLSL for Vulkan (--compiler glslc --target vulkan-1.2).")]
    [InlineData("driver", "--target opengl-4.6 --target-extension vulkan-mesh-shader",
        "extension 'vulkan-mesh-shader' (--target-extension) is for Vulkan alone, and the build is for opengl-4.6 (OpenGL 4.6). It allows a mesh function and an amplification function ([Mesh], [Amplification]), " +
        "which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader: GLSL has mesh functions from 4.50 on and GLSL ES has none, and CS2X writes none for OpenGL and OpenGL ES.")]
    [InlineData("metal", "--target-extension vulkan-mesh-shader", "option '--target-extension vulkan-mesh-shader' is not for the target 'metal', which has no extensions")]
    public void The_command_line_refuses_a_mesh_function_where_the_build_has_none(string compiler, string more, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "mesh-refused-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.Output + result.Error);
        Assert.False(Directory.Exists(output) && Directory.GetFiles(output).Length > 0, "something was written");
    }

    // ---------------------------------------------------------------------------------------------
    // The versions and the graphics APIs with mesh functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL 6.5 is the first with a mesh and an amplification function, GLSL 4.50 (and no
    /// version of GLSL ES), and the Metal Shading Language 3.0: an older version is an error
    /// that says so, where each function stands, where a struct is marked as what is one for a
    /// primitive, and where the two calls are made.
    /// </summary>
    [Fact]
    public void A_version_without_mesh_functions_is_refused_with_the_first_that_has_them()
    {
        // Meshes has both functions and the override of Wider has no attribute of its own; Wires and Grid have a mesh function alone.
        string[] functions = { "A mesh function ([Mesh])", "An amplification function ([Amplification])", "What a mesh function writes for a primitive ([PerPrimitive])", "'Shader.SetMeshOutputCounts(uint, uint)'", "'Shader.DispatchMesh(uint, uint, uint)'" };
        int[] counts = { 3, 1, 1, 3, 2 };

        void Check(IEnumerable<CompilerDiagnostic> diagnostics, string needs)
        {
            CompilerDiagnostic[] errors = diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
            Assert.All(errors, error => Assert.Equal("CS2X1054", error.Id));
            for (int i = 0; i < functions.Length; i++)
            {
                Assert.True(counts[i] == errors.Count(error => error.Message.Contains(functions[i] + needs, StringComparison.Ordinal)), functions[i] + needs + "\n" + string.Join("\n", errors.Select(error => error.Message)));
            }
            Assert.Equal(counts.Sum(), errors.Length);
        }

        // (The versions here have everything else the project uses, so the errors are those of the mesh functions alone.)
        foreach (string standard in new[] { "hlsl-6.0", "hlsl-6.3", "hlsl-6.4" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            Check(hlsl.Diagnostics, " needs HLSL 6.5, and the shaders are built for HLSL " + standard.Substring(5));
        }
        foreach ((string version, string name) in new[] { ("glsl-4.30", "GLSL 4.30"), ("glsl-4.40", "GLSL 4.40"), ("glsl-es-3.10", "GLSL ES 3.10"), ("glsl-es-3.20", "GLSL ES 3.20") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version, version is "glsl-es-3.10" or "glsl-4.40" ? Vulkan : ShaderApi.OpenGL);
            Assert.Null(glsl.Emit);
            Check(glsl.Diagnostics, " needs GLSL 4.50 (no version of GLSL ES has it), and the shaders are built for " + name);
        }
        foreach (string version in new[] { "msl-1.1", "msl-2.3", "msl-2.4" })
        {
            var metal = MetalTestEnvironment.Transpile(Project, version);
            Assert.Null(metal.Emit);
            Check(metal.Diagnostics, " needs MSL 3.0, and the shaders are built for MSL " + version.Substring(4));
        }
    }

    /// <summary>
    /// Every version of the three languages with mesh functions writes the shaders, for every
    /// graphics API that has them: HLSL 6.5 and later for Direct3D 12 and for Vulkan 1.2 and
    /// 1.3, GLSL 4.50 and 4.60 for Vulkan 1.2 to 1.4, and MSL 3.0 and later. The versions
    /// differ in nothing a mesh function is written with.
    /// </summary>
    [Fact]
    public void Every_version_with_mesh_functions_writes_the_shaders()
    {
        string[] names = All.Select(each => each.Shader).ToArray();
        Assert.Equal(new[] { "hlsl-6.5", "hlsl-6.6", "hlsl-6.7", "hlsl-6.8", "hlsl-6.9" }, HlslTestEnvironment.StandardsFrom(6, 5));
        foreach (string standard in HlslTestEnvironment.StandardsFrom(6, 5))
        {
            HlslCompileResult direct3D = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(direct3D.Success, standard + "\n" + string.Join("\n", direct3D.Diagnostics));
            Assert.Equal(names, direct3D.Emit!.Shaders.Select(shader => shader.Name));
            Assert.Equal(HlslTestEnvironment.Source(Project, "Meshes", Hlsl).Replace("HLSL 6.5", "HLSL " + standard.Substring(5)).Replace("_6_5)", "_" + standard.Substring(5).Replace('.', '_') + ")"), HlslTestEnvironment.Source(Project, "Meshes", standard));

            foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3" })
            {
                var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard), ApiVersion = HlslCompiler.GraphicsApis.Single(each => each.Name == api) };
                options.Extensions.Add(HlslExtensions.VulkanMeshShader);
                HlslCompileResult vulkan = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, $"Mesh-{standard}-{api}"), options);
                Assert.True(vulkan.Success, standard + ", " + api + "\n" + string.Join("\n", vulkan.Diagnostics));
                Assert.Equal(names, vulkan.Emit!.Shaders.Select(shader => shader.Name));
            }
        }

        Assert.Equal(new[] { "glsl-4.50", "glsl-4.60" }, GlslVersion.All.Where(version => version.HasMesh).Select(version => version.Name));
        foreach (string version in new[] { "glsl-4.50", "glsl-4.60" })
        {
            foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3", "vulkan-1.4" })
            {
                var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(version), ApiVersion = GlslCompiler.GraphicsApis.Single(each => each.Name == api) };
                options.Extensions.Add(GlslExtensions.VulkanMeshShader);
                GlslCompileResult glsl = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(GlslTestEnvironment.ArtifactsDirectory, $"Mesh-{version}-{api}"), options);
                Assert.True(glsl.Emit != null, version + ", " + api + "\n" + string.Join("\n", glsl.Diagnostics));
                Assert.Equal(names, glsl.Emit!.Shaders.Select(shader => shader.Name));
                Assert.All(glsl.Emit.Shaders, shader => Assert.Equal(StagesOf(Find(shader.Name)), shader.Sources.Select(source => source.Stage)));
            }
        }

        Assert.Equal(new[] { "msl-3.0", "msl-3.1", "msl-3.2", "msl-4.0", "msl-4.1" }, MetalVersion.All.Where(version => version.IsAtLeast(3, 0)).Select(version => version.Name));
        foreach (MetalVersion version in MetalVersion.All.Where(each => each.IsAtLeast(3, 0)))
        {
            var metal = MetalTestEnvironment.Transpile(Project, version.Name);
            Assert.True(metal.Emit != null, version.Name + "\n" + string.Join("\n", metal.Diagnostics));
            Assert.Equal(names, metal.Emit!.Shaders.Select(shader => shader.Name));
            Assert.All(metal.Emit.Shaders, shader => Assert.Equal(StagesOf(Find(shader.Name)), shader.Sources.Select(source => source.Stage)));
            Assert.Equal(new[] { "Meshes.object.metal", "Meshes.mesh.metal", "Meshes.frag.metal" }, metal.Emit.Shaders[0].Sources.Select(source => Path.GetFileName(source.File)));
            Assert.Equal(MetalTestEnvironment.Source(Project, "Meshes", ShaderStage.Mesh, Msl), MetalTestEnvironment.Source(Project, "Meshes", ShaderStage.Mesh, version.Name));
        }
    }

    /// <summary>
    /// A mesh and an amplification function may write a buffer of elements, which a vertex
    /// function may not for Vulkan and for Metal: Vulkan asks a device for the feature
    /// vertexPipelineStoresAndAtomics for the vertex, the tessellation and the geometry stages
    /// alone, Direct3D 12 lets every stage write, and a mesh function of Metal returns nothing,
    /// which is what lets a function of Metal write. The compilers take it; no device has run
    /// one.
    /// </summary>
    [Theory]
    [InlineData("hlsl")]
    [InlineData("hlsl-vulkan")]
    [InlineData("glsl-vulkan")]
    [InlineData("metal")]
    public void A_mesh_and_an_amplification_function_may_write_a_buffer_of_elements(string build)
    {
        const string source = "using CS2X;\n\nnamespace Demo\n{\n" +
            "    [VertexOutPixelIn] public struct Corner { [Position] public Float4 Position; [Color] public Float4 Color; }\n" +
            "    public struct Handed { public uint Seen; }\n\n" +
            "    [ShaderEmit]\n    public class Counted : Shader\n    {\n" +
            "        public RWStructuredBuffer<uint> Counts;\n\n" +
            "        [Amplification(1, 1, 1)]\n        public void Amplify([GroupIndex] uint index, ref Handed handed)\n        {\n            Counts[0] = index + 1u;\n            handed.Seen = Counts[0];\n            DispatchMesh(1u, 1u, 1u);\n        }\n\n" +
            "        [Mesh(1, 1, 1)]\n        public void Mesh(in Handed handed, [ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles)\n        {\n            SetMeshOutputCounts(3u, 1u);\n            Counts[1] = handed.Seen;\n" +
            "            Corner corner;\n            corner.Position = new Float4(0f, 0f, 0.5f, 1f);\n            corner.Color = new Float4(1f, 1f, 1f, 1f);\n" +
            "            vertices[0] = corner;\n            vertices[1] = corner;\n            vertices[2] = corner;\n            triangles[0] = new UInt3(0u, 1u, 2u);\n        }\n\n" +
            "        [Pixel] public Float4 Pixel(Corner input) { return input.Color; }\n    }\n}\n";
        const string project = "Mesh-writes";
        HlslTestEnvironment.WrittenProject(project, source);
        ShaderBinary binary = build switch
        {
            "hlsl" => HlslTestEnvironment.Binary(project, "Counted", Hlsl),
            "hlsl-vulkan" => HlslTestEnvironment.Binary(project, "Counted", Hlsl, Vulkan),
            "glsl-vulkan" => GlslTestEnvironment.Binary(project, "Counted", Glsl, Vulkan),
            _ => MetalTestEnvironment.Binary(project, "Counted", Msl)
        };
        ShaderBufferInfo counts = Assert.Single(binary.Metadata.Buffers);
        Assert.Equal(("Counts", ShaderAccess.ReadWrite, ShaderStages.Amplification | ShaderStages.Mesh), (counts.Name, counts.Access, counts.Stages));
        Assert.Equal(new[] { ShaderStage.Amplification, ShaderStage.Mesh, ShaderStage.Pixel }, binary.Metadata.Stages.Select(stage => stage.Stage));
        Assert.All(binary.Metadata.Stages, stage => Assert.True(binary.TryGetProgram(stage.Stage, out byte[] code) && code.Length > 0));
    }

    // ---------------------------------------------------------------------------------------------
    // What the emitters refuse
    // ---------------------------------------------------------------------------------------------

    private const string Common = "using CS2X;\n\nnamespace Refused\n{\n" +
        "    [VertexOutPixelIn] public struct Corner { [Position] public Float4 Position; [Color] public Float4 Color; }\n" +
        "    public struct Handed { public Float4 Tint; }\n";

    private const string PixelOfCorner = "        [Pixel] public Float4 Pixel(Corner input) { return input.Color; }\n";

    /// <summary>A shader project of one shader, "Shown", that a test writes: the types it adds to the common ones, and the members of the shader.</summary>
    private static string Shown(string name, string types, string members)
    {
        string project = "Mesh-" + name;
        HlslTestEnvironment.WrittenProject(project, Common + types + "\n    [ShaderEmit]\n    public class Shown : Shader\n    {\n" + members + "    }\n}\n");
        return project;
    }

    /// <summary>The one error each of the three emitters has for a project, after its message was seen to be the emitter's own.</summary>
    private static (string Hlsl, string Glsl, string Metal) Refusals(string project)
    {
        HlslCompileResult hlsl = HlslTestEnvironment.Transpile(project, Hlsl);
        Assert.False(hlsl.Success, project + " was written as HLSL");
        CompilerDiagnostic ofHlsl = Assert.Single(hlsl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(HlslCompiler.EmitErrorId, ofHlsl.Id);

        GlslCompileResult glsl = GlslTestEnvironment.Transpile(project, Glsl, Vulkan);
        Assert.True(glsl.Emit == null, project + " was written as GLSL");
        CompilerDiagnostic ofGlsl = Assert.Single(glsl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, ofGlsl.Id);

        var metal = MetalTestEnvironment.Transpile(project, Msl);
        Assert.True(metal.Emit == null, project + " was written for Metal");
        CompilerDiagnostic ofMetal = Assert.Single(metal.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(MetalCompiler.EmitErrorId, ofMetal.Id);
        return (ofHlsl.Message, ofGlsl.Message, ofMetal.Message);
    }

    private static void AssertAllRefuse(string project, string expected)
    {
        (string hlsl, string glsl, string metal) = Refusals(project);
        Assert.Equal(expected, hlsl);
        Assert.Equal(expected, glsl);
        Assert.Equal(expected, metal);
    }

    private const string PlainMesh = "        [Mesh(1, 1, 1)]\n        public void Mesh([ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles)\n        {\n            SetMeshOutputCounts(3u, 1u);\n        }\n";

    /// <summary>A vertex that is drawn has a position: the struct of the vertices of a mesh function has a field marked [Position].</summary>
    [Fact]
    public void A_vertex_of_a_mesh_function_has_a_position()
    {
        string project = Shown("no-position", "    [VertexOutPixelIn] public struct Bare { [Color] public Float4 Color; }\n",
            "        [Mesh(1, 1, 1)]\n        public void Mesh([ArrayLength(3)] Bare[] vertices, [ArrayLength(1)] UInt3[] triangles)\n        {\n            SetMeshOutputCounts(3u, 1u);\n        }\n" +
            "        [Pixel] public Float4 Pixel(Bare input) { return input.Color; }\n");
        AssertAllRefuse(project, "Shader 'Refused.Shown': a vertex of the mesh function 'Mesh' ('Bare') has no position. A vertex that is drawn has one: a field marked [Position].");
    }

    /// <summary>A value the pixel function reads is written once: for a vertex or for a primitive, not for both.</summary>
    [Fact]
    public void A_value_is_of_a_vertex_or_of_a_primitive()
    {
        string project = Shown("twice", "    [PerPrimitive] public struct Flat { [Color] public Float4 Shade; }\n",
            "        [Mesh(1, 1, 1)]\n        public void Mesh([ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles, [ArrayLength(1)] Flat[] primitives)\n        {\n            SetMeshOutputCounts(3u, 1u);\n        }\n" + PixelOfCorner);
        (string hlsl, string glsl, string metal) = Refusals(project);
        Assert.Equal("Shader 'Refused.Shown': the mesh function 'Mesh' writes COLOR0 for a vertex (field 'Color' of 'Corner') and for a primitive (field 'Shade' of 'Flat'). A value the pixel function reads is written once.", hlsl);
        Assert.Equal(hlsl, glsl);
        Assert.Equal("Shader 'Refused.Shown': the fields 'Color' and 'Shade' of 'Corner' and 'Flat', which the mesh function writes, are both 'COLOR0'. The pixel function finds a value by that name, so each has its own.", metal);
    }

    /// <summary>What a mesh function is handed is what the amplification function of its shader hands on: there is one, it hands on a struct, and it is the same struct.</summary>
    [Fact]
    public void What_a_mesh_function_is_handed_is_what_the_amplification_function_hands_on()
    {
        const string given = "        [Mesh(1, 1, 1)]\n        public void Mesh([ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles, in Handed handed)\n        {\n            SetMeshOutputCounts(3u, 1u);\n        }\n";
        AssertAllRefuse(Shown("handed-by-no-one", "", given + PixelOfCorner),
            "Shader 'Refused.Shown': parameter 'handed' of the mesh function 'Mesh' is what an amplification function hands it, and the shader has no amplification function ([Amplification]).");

        AssertAllRefuse(Shown("handed-nothing", "", "        [Amplification(1, 1, 1)]\n        public void Amplify()\n        {\n            DispatchMesh(1u, 1u, 1u);\n        }\n" + given + PixelOfCorner),
            "Shader 'Refused.Shown': parameter 'handed' of the mesh function 'Mesh' is what the amplification function hands it, and the amplification function 'Amplify' hands on nothing: it has no struct that is passed with 'ref'.");

        AssertAllRefuse(Shown("handed-another", "    public struct Other { public float Level; }\n",
            "        [Amplification(1, 1, 1)]\n        public void Amplify(ref Other other)\n        {\n            other.Level = 1f;\n            DispatchMesh(1u, 1u, 1u);\n        }\n" + given + PixelOfCorner),
            "Shader 'Refused.Shown': the mesh function 'Mesh' is given a 'Handed' and the amplification function 'Amplify' hands on a 'Other'. The two are one struct.");
    }

    /// <summary>What an amplification function hands on is 16384 bytes at most, which is what Direct3D 12 and Vulkan take.</summary>
    [Fact]
    public void What_is_handed_on_is_16384_bytes_at_most()
    {
        string Large(int length) => Shown("handed-" + length, "    public struct Large { [ArrayLength(" + length + ")] public Float4[] Values; }\n",
            "        [Amplification(1, 1, 1)]\n        public void Amplify(ref Large large)\n        {\n            large.Values[0] = new Float4(1f, 1f, 1f, 1f);\n            DispatchMesh(1u, 1u, 1u);\n        }\n" + PlainMesh + PixelOfCorner);

        AssertAllRefuse(Large(1025), "Shader 'Refused.Shown': what the amplification function 'Amplify' hands the mesh function ('Large') is 16400 bytes. It is 16384 bytes at most.");

        string most = Large(1024);
        Assert.Equal(16384, HlslTestEnvironment.Metadata(most, "Shown", Hlsl).MaxPayloadSize);
        Assert.Equal(16384, GlslTestEnvironment.Metadata(most, "Shown", Glsl, Vulkan).MaxPayloadSize);
        Assert.Equal(16384, MetalTestEnvironment.Metadata(most, "Shown", Msl).MaxPayloadSize);
    }

    /// <summary>The pixel function reads what the mesh function writes, for a vertex or for a primitive, as the type it was written as.</summary>
    [Fact]
    public void The_pixel_function_reads_what_the_mesh_function_writes()
    {
        string more = Shown("reads-more", "    [VertexOutPixelIn] public struct Seen { [Position] public Float4 Position; [Color] public Float4 Color; [TexCoord(1)] public Float2 UV; }\n",
            PlainMesh + "        [Pixel] public Float4 Pixel(Seen input) { return input.Color + new Float4(input.UV, 0f, 0f); }\n");
        (string hlsl, string glsl, string metal) = Refusals(more);
        Assert.Equal("Shader 'Refused.Shown': the pixel function reads 'UV' (TEXCOORD1), which the mesh function does not write.", hlsl);
        Assert.Equal(hlsl, glsl);
        Assert.Equal("Shader 'Refused.Shown': the pixel function reads 'UV' of 'Seen' (TEXCOORD1), which the mesh function does not write: 'Corner' has no field with that semantic.", metal);

        string other = Shown("reads-another-type", "    [VertexOutPixelIn] public struct Seen { [Position] public Float4 Position; [Color] public Float3 Color; }\n",
            PlainMesh + "        [Pixel] public Float4 Pixel(Seen input) { return new Float4(input.Color, 1f); }\n");
        (hlsl, glsl, metal) = Refusals(other);
        Assert.Equal("Shader 'Refused.Shown': the pixel function reads 'Color' (COLOR0) as float3, and the mesh function writes it as float4.", hlsl);
        Assert.Equal(hlsl, glsl);
        Assert.Equal("Shader 'Refused.Shown': the pixel function reads 'Color' of 'Seen' (COLOR0) as float3, and the mesh function writes it as float4 ('Color' of 'Corner'). Metal hands a value on only as the type it was written as.", metal);
    }
}
