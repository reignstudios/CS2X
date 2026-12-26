#version 100
// Simple: the vertex function 'Vertex' as GLSL ES 1.00 for OpenGL, written by CS2X from the class Demo.Simple.

#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
precision highp int;
#else
precision mediump float;
precision mediump int;
#endif

struct SimplePixel
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

struct SimpleVertex
{
    vec3 Position;
    vec2 UV;
    vec4 Color;
};

uniform mat4 WorldViewProjection;

attribute vec3 in_Position;
attribute vec2 in_UV;
attribute vec4 in_Color;
varying vec2 io_TEXCOORD0;
varying vec4 io_COLOR0;

SimplePixel Vertex(SimpleVertex input_)
{
    SimplePixel output_;
    output_.Position = WorldViewProjection * vec4(input_.Position, 1.0);
    output_.UV = input_.UV;
    output_.Color = input_.Color;
    return output_;
}

void main()
{
    SimpleVertex stage_input = SimpleVertex(in_Position, in_UV, in_Color);
    SimplePixel stage_output = Vertex(stage_input);
    gl_Position = stage_output.Position;
    io_TEXCOORD0 = stage_output.UV;
    io_COLOR0 = stage_output.Color;
}
