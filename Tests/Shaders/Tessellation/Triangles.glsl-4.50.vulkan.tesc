#version 450 core
// Triangles: the hull function 'Hull' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Triangles.

struct TriangleFactors
{
    float Edges[3];
    float Inside;
    float Fade;
};

struct Control
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

struct Scene
{
    mat4 ViewProjection;
    float Level;
    float Inner;
};

layout(std140, row_major, set = 0, binding = 1) uniform Frame
{
    Scene Frame_;
};

layout(vertices = 3) out;
layout(location = 0) in vec2 io_TEXCOORD0[];
layout(location = 1) in vec4 io_COLOR0[];
layout(location = 0) out vec2 ho_TEXCOORD0[];
layout(location = 1) out vec4 ho_COLOR0[];
layout(location = 2) patch out float po_TEXCOORD3;

TriangleFactors PatchConstant(Control patch_[3], uint primitive)
{
    TriangleFactors factors;
    factors.Edges = float[3](0.0, 0.0, 0.0);
    for (int i = 0; i < 3; i++)
    {
        factors.Edges[i] = Frame_.Level;
    }
    factors.Inside = Frame_.Inner;
    factors.Fade = float(primitive) * 0.5;
    return factors;
}

Control Hull(Control patch_[3], uint index)
{
    return patch_[int(index)];
}

void main()
{
    Control stage_input[3];
    stage_input[0] = Control(gl_in[0].gl_Position, io_TEXCOORD0[0], io_COLOR0[0]);
    stage_input[1] = Control(gl_in[1].gl_Position, io_TEXCOORD0[1], io_COLOR0[1]);
    stage_input[2] = Control(gl_in[2].gl_Position, io_TEXCOORD0[2], io_COLOR0[2]);
    Control stage_output = Hull(stage_input, uint(gl_InvocationID));
    gl_out[gl_InvocationID].gl_Position = stage_output.Position;
    ho_TEXCOORD0[gl_InvocationID] = stage_output.UV;
    ho_COLOR0[gl_InvocationID] = stage_output.Color;
    if (gl_InvocationID == 0)
    {
        TriangleFactors stage_constants = PatchConstant(stage_input, uint(gl_PrimitiveID));
        gl_TessLevelOuter[0] = stage_constants.Edges[0];
        gl_TessLevelOuter[1] = stage_constants.Edges[1];
        gl_TessLevelOuter[2] = stage_constants.Edges[2];
        gl_TessLevelInner[0] = stage_constants.Inside;
        po_TEXCOORD3 = stage_constants.Fade;
    }
}
