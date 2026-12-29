#version 310 es
// Quads: the pixel function 'Pixel' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Quads.

precision highp float;
precision highp int;

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Fade;
};

in vec2 do_TEXCOORD0;
in vec4 do_COLOR0;
in float do_TEXCOORD1;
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
