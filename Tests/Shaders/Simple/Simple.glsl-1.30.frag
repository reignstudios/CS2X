#version 130
// Simple: the pixel function 'Pixel' as GLSL 1.30 for OpenGL, written by CS2X from the class Demo.Simple.

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

uniform vec4 Tint;
uniform float Fade;

uniform sampler2D Diffuse;

in vec2 io_TEXCOORD0;
in vec4 io_COLOR0;
out vec4 out_Target;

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
