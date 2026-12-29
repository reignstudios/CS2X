#version 450 core
// Twice: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Twice.

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Copy;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    vec4 Tint;
};

layout(set = 0, binding = 2) uniform texture2D Diffuse;
layout(set = 0, binding = 3) uniform sampler Linear;

layout(location = 0) in vec2 go_TEXCOORD0;
layout(location = 1) in vec4 go_COLOR0;
layout(location = 2) in float go_TEXCOORD1;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(Shaded input_)
{
    vec4 color = texture(sampler2D(Diffuse, Linear), input_.UV) * input_.Color;
    return mix(color, Tint, input_.Copy * 0.5);
}

void main()
{
    Shaded stage_input = Shaded(gl_FragCoord, go_TEXCOORD0, go_COLOR0, go_TEXCOORD1);
    out_Target = Pixel(stage_input);
}
