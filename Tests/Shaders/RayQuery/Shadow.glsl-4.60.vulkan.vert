#version 460 core
// Shadow: the vertex function 'Vs' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Shadow.

struct Seen
{
    vec4 Position;
    vec3 World;
};

struct Vertex
{
    vec4 Position;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 Transform;
    vec3 Light;
};

layout(location = 0) in vec4 in_Position;
layout(location = 0) out vec3 io_TEXCOORD0;

Seen Vs(Vertex input_)
{
    Seen output_ = Seen(vec4(0.0), vec3(0.0));
    output_.Position = Transform * input_.Position;
    output_.World = input_.Position.xyz;
    return output_;
}

void main()
{
    Vertex stage_input = Vertex(in_Position);
    Seen stage_output = Vs(stage_input);
    gl_Position = stage_output.Position;
    io_TEXCOORD0 = stage_output.World;
}
