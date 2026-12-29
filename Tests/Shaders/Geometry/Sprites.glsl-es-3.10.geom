#version 310 es
// Sprites: the geometry function 'Geometry' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Sprites.
#extension GL_EXT_geometry_shader : require

precision highp float;
precision highp int;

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

layout(std140, row_major, binding = 0) uniform Frame
{
    Scene Frame_;
};

layout(points) in;
layout(triangle_strip, max_vertices = 4) out;
in vec2 io_TEXCOORD0[];
in vec4 io_COLOR0[];
out vec2 go_TEXCOORD0;
out vec4 go_COLOR0;
out float go_TEXCOORD1;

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
