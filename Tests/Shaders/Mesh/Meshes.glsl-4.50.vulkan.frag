#version 450 core
// Meshes: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Meshes.
#extension GL_EXT_mesh_shader : require

struct Seen
{
    vec4 Position;
    vec4 Color;
    float Fade;
    uint Id;
};

layout(location = 0) in vec4 mo_COLOR0;
layout(location = 1) perprimitiveEXT in float mp_TEXCOORD3;
layout(location = 2) perprimitiveEXT flat in uint mp_TEXCOORD4;
layout(location = 0) out vec4 out_Target;

vec4 Pixel(Seen input_)
{
    return (input_.Color * input_.Fade) + vec4(float(input_.Id), 0.0, 0.0, 0.0);
}

void main()
{
    Seen stage_input = Seen(gl_FragCoord, mo_COLOR0, mp_TEXCOORD3, mp_TEXCOORD4);
    out_Target = Pixel(stage_input);
}
