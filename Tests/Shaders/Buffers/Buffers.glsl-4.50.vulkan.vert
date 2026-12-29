#version 450 core
// Buffers: the vertex function 'Vertex' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Buffers.

struct PixelInput
{
    vec4 Position;
    vec2 UV;
};

struct VertexInput
{
    vec3 Position;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 Transform;
    int First;
};

layout(location = 0) in vec3 in_Position;
layout(location = 0) out vec2 io_TEXCOORD0;

PixelInput Vertex(VertexInput input_)
{
    PixelInput output_;
    output_.Position = Transform * vec4(input_.Position, 1.0);
    output_.UV = input_.Position.xy;
    return output_;
}

void main()
{
    VertexInput stage_input = VertexInput(in_Position);
    PixelInput stage_output = Vertex(stage_input);
    gl_Position = stage_output.Position;
    io_TEXCOORD0 = stage_output.UV;
}
