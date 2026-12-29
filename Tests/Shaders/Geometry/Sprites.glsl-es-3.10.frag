#version 310 es
// Sprites: the pixel function 'Pixel' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Sprites.

precision highp float;
precision highp int;

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Copy;
};

in vec2 go_TEXCOORD0;
in vec4 go_COLOR0;
in float go_TEXCOORD1;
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
