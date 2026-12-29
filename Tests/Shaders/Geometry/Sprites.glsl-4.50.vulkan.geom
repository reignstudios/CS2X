#version 450 core
// Sprites: the geometry function 'Geometry' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Sprites.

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

layout(std140, row_major, set = 0, binding = 0) uniform Frame
{
    Scene Frame_;
};

layout(points) in;
layout(triangle_strip, max_vertices = 4) out;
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

Shaded Corner(Moved center, vec2 corner, uint primitive)
{
    Shaded vertex;
    vertex.Position = center.Position + vec4(corner * Frame_.Size, 0.0, 0.0);
    vertex.UV = (corner * 0.5) + vec2(0.5, 0.5);
    vertex.Color = center.Color;
    vertex.Copy = float(primitive % 4u);
    return vertex;
}

void Geometry(Moved input_[1], uint primitive)
{
    cs2x_append(Corner(input_[0], vec2(-1.0, -1.0), primitive));
    cs2x_append(Corner(input_[0], vec2(-1.0, 1.0), primitive));
    cs2x_append(Corner(input_[0], vec2(1.0, -1.0), primitive));
    cs2x_append(Corner(input_[0], vec2(1.0, 1.0), primitive));
}

void main()
{
    Moved stage_input[1];
    stage_input[0] = Moved(gl_in[0].gl_Position, io_TEXCOORD0[0], io_COLOR0[0]);
    Geometry(stage_input, uint(gl_PrimitiveIDIn));
}
