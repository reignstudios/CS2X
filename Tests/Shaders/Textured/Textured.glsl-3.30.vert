#version 330 core
// Textured: the vertex function 'Vertex' as GLSL 3.30 for OpenGL, written by CS2X from the class Demo.Textured.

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

layout(std140, row_major) uniform Globals
{
    mat4 World;
    vec4 Tint;
    int FogMode;
    float FogDensity;
};

layout(std140, row_major) uniform Frame
{
    PerFrame Frame_;
};

layout(location = 0) in vec3 in_Position;
layout(location = 1) in vec3 in_Normal;
layout(location = 2) in vec2 in_UV;
layout(location = 3) in vec4 in_Color;
out vec2 io_TEXCOORD0;
out vec3 io_TEXCOORD1;
out vec4 io_COLOR0;

PixelInput Vertex(VertexInput input_)
{
    PixelInput output_;
    vec4 world = World * vec4(input_.Position, 1.0);
    output_.Position = Frame_.ViewProjection * world;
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
