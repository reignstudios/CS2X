#version 150 core
// Twice: the pixel function 'Pixel' as GLSL 1.50 for OpenGL, written by CS2X from the class Demo.Twice.

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Copy;
};

layout(std140, row_major) uniform Globals
{
    vec4 Tint;
};

uniform sampler2D Diffuse;

in vec2 go_TEXCOORD0;
in vec4 go_COLOR0;
in float go_TEXCOORD1;
out vec4 out_Target;

vec4 Pixel(Shaded input_)
{
    vec4 color = texture(Diffuse, input_.UV) * input_.Color;
    return mix(color, Tint, input_.Copy * 0.5);
}

void main()
{
    Shaded stage_input = Shaded(gl_FragCoord, go_TEXCOORD0, go_COLOR0, go_TEXCOORD1);
    out_Target = Pixel(stage_input);
}
