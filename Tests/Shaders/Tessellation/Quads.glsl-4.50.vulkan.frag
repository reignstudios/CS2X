#version 450 core
// Quads: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Quads.

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Fade;
};

layout(location = 0) in vec2 do_TEXCOORD0;
layout(location = 1) in vec4 do_COLOR0;
layout(location = 2) in float do_TEXCOORD1;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(Shaded input_)
{
    return (input_.Color * (1.0 - input_.Fade)) + vec4(input_.UV, 0.0, 0.0);
}

void main()
{
    Shaded stage_input = Shaded(gl_FragCoord, do_TEXCOORD0, do_COLOR0, do_TEXCOORD1);
    out_Target = Pixel(stage_input);
}
