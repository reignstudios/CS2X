#version 310 es
// Triangles: the domain function 'Domain' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Triangles.
#extension GL_EXT_tessellation_shader : require

precision highp float;
precision highp int;
precision highp sampler2D;

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Fade;
};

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

layout(std140, row_major, binding = 0) uniform Globals
{
    float Height;
};

layout(std140, row_major, binding = 1) uniform Frame
{
    Scene Frame_;
};

layout(binding = 0) uniform sampler2D Heights;

layout(triangles, fractional_odd_spacing, ccw) in;
in vec2 ho_TEXCOORD0[];
in vec4 ho_COLOR0[];
patch in float po_TEXCOORD3;
out vec2 do_TEXCOORD0;
out vec4 do_COLOR0;
out float do_TEXCOORD1;

Shaded Domain(TriangleFactors factors, vec3 location, Control patch_[3])
{
    Shaded output_;
    vec4 position = ((patch_[0].Position * location.x) + (patch_[1].Position * location.y)) + (patch_[2].Position * location.z);
    output_.UV = ((patch_[0].UV * location.x) + (patch_[1].UV * location.y)) + (patch_[2].UV * location.z);
    position.y += textureLod(Heights, output_.UV, 0.0).x * Height;
    output_.Position = Frame_.ViewProjection * position;
    output_.Color = ((patch_[0].Color * location.x) + (patch_[1].Color * location.y)) + (patch_[2].Color * location.z);
    output_.Fade = factors.Fade + (factors.Edges[1] * 0.125);
    return output_;
}

void main()
{
    Control stage_input[3];
    stage_input[0] = Control(gl_in[0].gl_Position, ho_TEXCOORD0[0], ho_COLOR0[0]);
    stage_input[1] = Control(gl_in[1].gl_Position, ho_TEXCOORD0[1], ho_COLOR0[1]);
    stage_input[2] = Control(gl_in[2].gl_Position, ho_TEXCOORD0[2], ho_COLOR0[2]);
    TriangleFactors stage_constants;
    stage_constants.Edges[0] = gl_TessLevelOuter[0];
    stage_constants.Edges[1] = gl_TessLevelOuter[1];
    stage_constants.Edges[2] = gl_TessLevelOuter[2];
    stage_constants.Inside = gl_TessLevelInner[0];
    stage_constants.Fade = po_TEXCOORD3;
    Shaded stage_output = Domain(stage_constants, gl_TessCoord, stage_input);
    gl_Position = stage_output.Position;
    do_TEXCOORD0 = stage_output.UV;
    do_COLOR0 = stage_output.Color;
    do_TEXCOORD1 = stage_output.Fade;
}
