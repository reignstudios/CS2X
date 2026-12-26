#version 100
// Simple: the pixel function 'Pixel' as GLSL ES 1.00 for OpenGL, written by CS2X from the class Demo.Simple.

#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
precision highp int;
precision highp sampler2D;
#else
precision mediump float;
precision mediump int;
precision mediump sampler2D;
#endif

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

uniform vec4 Tint;
uniform float Fade;

uniform sampler2D Diffuse;

varying vec2 io_TEXCOORD0;
varying vec4 io_COLOR0;

vec4 Pixel(SimplePixel input_)
{
    vec4 color = texture2D(Diffuse, input_.UV) * input_.Color;
    return mix(color, Tint, Fade);
}

void main()
{
    SimplePixel stage_input = SimplePixel(gl_FragCoord, io_TEXCOORD0, io_COLOR0);
    gl_FragColor = Pixel(stage_input);
}
