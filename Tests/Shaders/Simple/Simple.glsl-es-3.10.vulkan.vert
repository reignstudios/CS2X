#version 310 es
// Simple: the vertex function 'Vertex' as GLSL ES 3.10 for Vulkan, written by CS2X from the class Demo.Simple.

precision highp float;
precision highp int;

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

struct SimpleVertex
{
    vec3 Position;
    vec2 UV;
    vec4 Color;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 WorldViewProjection;
    vec4 Tint;
    float Fade;
};

layout(location = 0) in vec3 in_Position;
layout(location = 1) in vec2 in_UV;
layout(location = 2) in vec4 in_Color;
layout(location = 0) out vec2 io_TEXCOORD0;
layout(location = 1) out vec4 io_COLOR0;

SimplePixel Vertex(SimpleVertex input_)
{
    SimplePixel output_;
    output_.Position = WorldViewProjection * vec4(input_.Position, 1.0);
    output_.UV = input_.UV;
    output_.Color = input_.Color;
    return output_;
}

void main()
{
    SimpleVertex stage_input = SimpleVertex(in_Position, in_UV, in_Color);
    SimplePixel stage_output = Vertex(stage_input);
    gl_Position = stage_output.Position;
    io_TEXCOORD0 = stage_output.UV;
    io_COLOR0 = stage_output.Color;
}
