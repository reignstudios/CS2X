#version 450 core
// Quads: the domain function 'Domain' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Quads.

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Fade;
};

struct Pinned
{
    vec3 World;
    vec4 Color;
    float Weight;
};

struct QuadFactors
{
    vec4 Tint;
    float Edges[4];
    float Inside[2];
    vec2 Bias;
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

layout(quads, equal_spacing, ccw) in;
layout(location = 0) in vec3 ho_WORLD[];
layout(location = 1) in vec4 ho_COLOR0[];
layout(location = 2) in float ho_TEXCOORD2[];
layout(location = 3) patch in vec4 po_COLOR1;
layout(location = 4) patch in vec2 po_TEXCOORD4;
layout(location = 0) out vec2 do_TEXCOORD0;
layout(location = 1) out vec4 do_COLOR0;
layout(location = 2) out float do_TEXCOORD1;

Shaded Domain(Pinned patch_[4], QuadFactors factors, vec2 location, uint primitive)
{
    Shaded output_;
    vec3 low = mix(patch_[0].World, patch_[1].World, location.x);
    vec3 high = mix(patch_[3].World, patch_[2].World, location.x);
    output_.Position = Frame_.ViewProjection * vec4(mix(low, high, location.y), 1.0);
    output_.UV = location + factors.Bias;
    output_.Color = mix(patch_[0].Color, patch_[2].Color, location.x) * factors.Tint;
    output_.Fade = ((patch_[1].Weight * 0.125) + (factors.Inside[1] * 0.0625)) + float(primitive);
    return output_;
}

void main()
{
    Pinned stage_input[4];
    stage_input[0] = Pinned(ho_WORLD[0], ho_COLOR0[0], ho_TEXCOORD2[0]);
    stage_input[1] = Pinned(ho_WORLD[1], ho_COLOR0[1], ho_TEXCOORD2[1]);
    stage_input[2] = Pinned(ho_WORLD[2], ho_COLOR0[2], ho_TEXCOORD2[2]);
    stage_input[3] = Pinned(ho_WORLD[3], ho_COLOR0[3], ho_TEXCOORD2[3]);
    QuadFactors stage_constants;
    stage_constants.Edges[0] = gl_TessLevelOuter[0];
    stage_constants.Edges[1] = gl_TessLevelOuter[1];
    stage_constants.Edges[2] = gl_TessLevelOuter[2];
    stage_constants.Edges[3] = gl_TessLevelOuter[3];
    stage_constants.Inside[0] = gl_TessLevelInner[0];
    stage_constants.Inside[1] = gl_TessLevelInner[1];
    stage_constants.Tint = po_COLOR1;
    stage_constants.Bias = po_TEXCOORD4;
    Shaded stage_output = Domain(stage_input, stage_constants, gl_TessCoord.xy, uint(gl_PrimitiveID));
    gl_Position = stage_output.Position;
    do_TEXCOORD0 = stage_output.UV;
    do_COLOR0 = stage_output.Color;
    do_TEXCOORD1 = stage_output.Fade;
}
