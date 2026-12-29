#version 450 core
// Twice: the geometry function 'Geometry' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Twice.

struct Moved
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
};

struct Shaded
{
    vec4 Position;
    vec2 UV;
    vec4 Color;
    float Copy;
};

struct Scene
{
    mat4 ViewProjection;
    vec2 Spread;
    float Size;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    vec4 Tint;
};

layout(std140, row_major, set = 0, binding = 1) uniform Frame
{
    Scene Frame_;
};

layout(triangles) in;
layout(triangle_strip, max_vertices = 6) out;
layout(location = 0) in vec2 io_TEXCOORD0[];
layout(location = 1) in vec4 io_COLOR0[];
layout(location = 0) out vec2 go_TEXCOORD0;
layout(location = 1) out vec4 go_COLOR0;
layout(location = 2) out float go_TEXCOORD1;

void cs2x_append(Shaded vertex)
{
    gl_Position = vertex.Position;
    go_TEXCOORD0 = vertex.UV;
    go_COLOR0 = vertex.Color;
    go_TEXCOORD1 = vertex.Copy;
    EmitVertex();
}

void Geometry(Moved input_[3])
{
    for (int copy = 0; copy < 2; copy++)
    {
        for (int i = 0; i < 3; i++)
        {
            Shaded vertex;
            vertex.Position = input_[i].Position + vec4(Frame_.Spread * float(copy), 0.0, 0.0);
            vertex.UV = input_[i].UV;
            vertex.Color = (copy == 0) ? input_[i].Color : (input_[i].Color * Tint);
            vertex.Copy = float(copy);
            cs2x_append(vertex);
        }
        EndPrimitive();
    }
}

void main()
{
    Moved stage_input[3];
    stage_input[0] = Moved(gl_in[0].gl_Position, io_TEXCOORD0[0], io_COLOR0[0]);
    stage_input[1] = Moved(gl_in[1].gl_Position, io_TEXCOORD0[1], io_COLOR0[1]);
    stage_input[2] = Moved(gl_in[2].gl_Position, io_TEXCOORD0[2], io_COLOR0[2]);
    Geometry(stage_input);
}
