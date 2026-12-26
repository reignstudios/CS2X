#version 100
// Textured: the vertex function 'Vertex' as GLSL ES 1.00 for OpenGL, written by CS2X from the class Demo.Textured.

#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
precision highp int;
#else
precision mediump float;
precision mediump int;
#endif

struct PixelInput
{
    vec4 Position;
    vec2 UV;
    vec3 Normal;
    vec4 Color;
};

struct VertexInput
{
    vec3 Position;
    vec3 Normal;
    vec2 UV;
    vec4 Color;
};

struct PerFrame
{
    mat4 ViewProjection;
    vec3 LightDirection;
    float Ambient;
};

uniform PerFrame Frame;
uniform mat4 World;
uniform vec4 Tint;

attribute vec3 in_Position;
attribute vec3 in_Normal;
attribute vec2 in_UV;
attribute vec4 in_Color;
varying vec2 io_TEXCOORD0;
varying vec3 io_TEXCOORD1;
varying vec4 io_COLOR0;

PixelInput Vertex(VertexInput input_)
{
    PixelInput output_;
    vec4 world = World * vec4(input_.Position, 1.0);
    output_.Position = Frame.ViewProjection * world;
    output_.UV = input_.UV;
    output_.Normal = mat3(World) * input_.Normal;
    output_.Color = input_.Color * Tint;
    return output_;
}

void main()
{
    VertexInput stage_input = VertexInput(in_Position, in_Normal, in_UV, in_Color);
    PixelInput stage_output = Vertex(stage_input);
    gl_Position = stage_output.Position;
    io_TEXCOORD0 = stage_output.UV;
    io_TEXCOORD1 = stage_output.Normal;
    io_COLOR0 = stage_output.Color;
}
