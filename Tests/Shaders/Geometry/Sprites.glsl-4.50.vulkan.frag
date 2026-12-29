#version 450 core
// Sprites: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Sprites.

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Copy;
};

layout(location = 0) in vec2 go_TEXCOORD0;
layout(location = 1) in vec4 go_COLOR0;
layout(location = 2) in float go_TEXCOORD1;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(Shaded input_)
{
    return (input_.Color * (1.0 - (input_.Copy * 0.125))) + vec4(input_.UV, 0.0, 0.0);
}

void main()
{
    Shaded stage_input = Shaded(gl_FragCoord, go_TEXCOORD0, go_COLOR0, go_TEXCOORD1);
    out_Target = Pixel(stage_input);
}
