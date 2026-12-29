#version 450 core
// Buffers: the pixel function 'Pixel' as GLSL 4.50 for Vulkan, written by CS2X from the class Demo.Buffers.

struct PixelInput
{
    vec4 Position;
    vec2 UV;
};

struct Glow
{
    float Strength;
    vec3 Color;
};

struct Particle
{
    vec3 Position;
    float Life;
    vec2 UV;
    vec3 Velocity;
    float Mass;
    mat4 World;
    mat3x2 Small;
    float Weights[3];
    Glow Inside;
    Glow Many[2];
    int Count;
    uint Flags;
    vec3 Tail;
    vec3 Points[2];
    mat2 Turn;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 Transform;
    int First;
};

layout(set = 0, binding = 1) uniform texture2D Diffuse;
layout(set = 0, binding = 2) uniform sampler Linear;

layout(std430, row_major, set = 0, binding = 3) readonly buffer Particles
{
    Particle Particles_[];
};

layout(std430, row_major, set = 0, binding = 6) readonly buffer Directions
{
    vec3 Directions_[];
};

layout(std430, row_major, set = 0, binding = 4) readonly buffer Bones
{
    mat4 Bones_[];
};

layout(std430, row_major, set = 0, binding = 5) readonly buffer Heights
{
    float Heights_[];
};

layout(location = 0) in vec2 io_TEXCOORD0;
layout(location = 0) out vec4 out_Target;

vec3 Lit(Particle particle, int direction)
{
    return (particle.Inside.Color * particle.Inside.Strength) + (Directions_[direction] * particle.Weights[1]);
}

vec4 Pixel(PixelInput input_)
{
    Particle first = Particles_[First];
    Particle next = Particles_[First + 1];
    uint last = uint(first.Count) + first.Flags;
    vec3 color = ((Lit(first, 2) + next.Many[1].Color) + next.Points[1]) + Particles_[last].Tail;
    vec4 moved = Bones_[next.Count] * vec4(first.Position + first.Velocity, 1.0);
    vec2 turned = (next.Turn * first.UV) + first.Small[2];
    float height = ((Heights_[3] + first.Life) + first.Mass) + first.World[3][2];
    return texture(sampler2D(Diffuse, Linear), input_.UV + turned) * vec4(color + moved.xyz, height);
}

void main()
{
    PixelInput stage_input = PixelInput(gl_FragCoord, io_TEXCOORD0);
    out_Target = Pixel(stage_input);
}
