#version 420 core
// Simple: the pixel function 'Pixel' as GLSL 4.20 for OpenGL, written by CS2X from the class Demo.Simple.

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

layout(std140, row_major, binding = 0) uniform Globals
{
    mat4 WorldViewProjection;
    vec4 Tint;
    float Fade;
};

layout(binding = 0) uniform sampler2D Diffuse;

in vec2 io_TEXCOORD0;
in vec4 io_COLOR0;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(SimplePixel input_)
{
    vec4 color = texture(Diffuse, input_.UV) * input_.Color;
    return mix(color, Tint, Fade);
}

void main()
{
    SimplePixel stage_input = SimplePixel(gl_FragCoord, io_TEXCOORD0, io_COLOR0);
    out_Target = Pixel(stage_input);
}
