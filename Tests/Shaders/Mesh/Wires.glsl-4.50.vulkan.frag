#version 450 core
// Wires: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Wires.

struct MeshVertex
{
    vec4 Position;
    vec4 Color;
};

layout(location = 0) in vec4 mo_COLOR0;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(MeshVertex input_)
{
    return input_.Color;
}

void main()
{
    MeshVertex stage_input = MeshVertex(gl_FragCoord, mo_COLOR0);
    out_Target = Pixel(stage_input);
}
