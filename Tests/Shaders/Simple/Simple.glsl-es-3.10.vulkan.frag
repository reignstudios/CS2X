#version 310 es
// Simple: the pixel function 'Pixel' as GLSL ES 3.10 for Vulkan, written by CS2X from the class Demo.Simple.

precision highp float;
precision highp int;
precision highp sampler;
precision highp texture2D;

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 WorldViewProjection;
    vec4 Tint;
    float Fade;
};

layout(set = 0, binding = 1) uniform texture2D Diffuse;
layout(set = 0, binding = 2) uniform sampler Linear;

layout(location = 0) in vec2 io_TEXCOORD0;
layout(location = 1) in vec4 io_COLOR0;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(SimplePixel input_)
{
    vec4 color = texture(sampler2D(Diffuse, Linear), input_.UV) * input_.Color;
    return mix(color, Tint, Fade);
}

void main()
{
    SimplePixel stage_input = SimplePixel(gl_FragCoord, io_TEXCOORD0, io_COLOR0);
    out_Target = Pixel(stage_input);
}
