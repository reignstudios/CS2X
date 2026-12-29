#version 450 core
// Quads: the hull function 'Hull' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Quads.

struct QuadFactors
{
    vec4 Tint;
    float Edges[4];
    float Inside[2];
    vec2 Bias;
};

struct Lifted
{
    vec3 World;
    vec4 Color;
};

struct Pinned
{
    vec3 World;
    vec4 Color;
    float Weight;
};

struct Scene
{
    mat4 ViewProjection;
    float Level;
    float Inner;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    vec4 Tint;
};

layout(std140, row_major, set = 0, binding = 1) uniform Frame
{
    Scene Frame_;
};

layout(vertices = 4) out;
layout(location = 0) in vec3 io_WORLD[];
layout(location = 1) in vec4 io_COLOR0[];
layout(location = 0) out vec3 ho_WORLD[];
layout(location = 1) out vec4 ho_COLOR0[];
layout(location = 2) out float ho_TEXCOORD2[];
layout(location = 3) patch out vec4 po_COLOR1;
layout(location = 4) patch out vec2 po_TEXCOORD4;

QuadFactors PatchConstant(Lifted patch_[4])
{
    QuadFactors factors;
    factors.Edges = float[4](0.0, 0.0, 0.0, 0.0);
    factors.Inside = float[2](0.0, 0.0);
    factors.Edges[0] = Frame_.Level;
    factors.Edges[1] = Frame_.Level * 2.0;
    factors.Edges[2] = Frame_.Level;
    factors.Edges[3] = Frame_.Level * 2.0;
    factors.Inside[0] = Frame_.Inner;
    factors.Inside[1] = Frame_.Inner * 2.0;
    factors.Tint = Tint * patch_[0].Color;
    factors.Bias = vec2(0.125, 0.25);
    return factors;
}

Pinned Hull(Lifted patch_[4], uint index, uint primitive)
{
    Pinned output_;
    output_.World = patch_[int(index)].World;
    output_.Color = patch_[int(index)].Color;
    output_.Weight = float(index) + float(primitive);
    return output_;
}

void main()
{
    Lifted stage_input[4];
    stage_input[0] = Lifted(io_WORLD[0], io_COLOR0[0]);
    stage_input[1] = Lifted(io_WORLD[1], io_COLOR0[1]);
    stage_input[2] = Lifted(io_WORLD[2], io_COLOR0[2]);
    stage_input[3] = Lifted(io_WORLD[3], io_COLOR0[3]);
    Pinned stage_output = Hull(stage_input, uint(gl_InvocationID), uint(gl_PrimitiveID));
    ho_WORLD[gl_InvocationID] = stage_output.World;
    ho_COLOR0[gl_InvocationID] = stage_output.Color;
    ho_TEXCOORD2[gl_InvocationID] = stage_output.Weight;
    if (gl_InvocationID == 0)
    {
        QuadFactors stage_constants = PatchConstant(stage_input);
        gl_TessLevelOuter[0] = stage_constants.Edges[0];
        gl_TessLevelOuter[1] = stage_constants.Edges[1];
        gl_TessLevelOuter[2] = stage_constants.Edges[2];
        gl_TessLevelOuter[3] = stage_constants.Edges[3];
        gl_TessLevelInner[0] = stage_constants.Inside[0];
        gl_TessLevelInner[1] = stage_constants.Inside[1];
        po_COLOR1 = stage_constants.Tint;
        po_TEXCOORD4 = stage_constants.Bias;
    }
}
