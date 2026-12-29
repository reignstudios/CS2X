#version 430 core
// BuffersWritten: the pixel function 'Pixel' as GLSL 4.30 for OpenGL, written by CS2X from the class Demo.BuffersWritten.

struct PixelInput
{
    vec4 Position;
    vec2 UV;
};

struct Hit
{
    vec3 Color;
    float Depth;
    ivec2 Place;
    uint Count;
};

layout(std140, row_major, binding = 0) uniform Globals
{
    mat4 Transform;
    vec4 Tint;
};

layout(std430, row_major, binding = 0) readonly buffer Before
{
    Hit Before_[];
};

layout(std430, row_major, binding = 1) buffer Hits
{
    Hit Hits_[];
};

layout(rgba16f, binding = 0) uniform writeonly image2D Half;
layout(r32f, binding = 1) uniform image2D Depths;
layout(r32ui, binding = 2) uniform uimage2D Counts;
layout(rgba16i, binding = 3) uniform writeonly iimage2D Places;
layout(rgba32f, binding = 4) uniform writeonly image3D Volume;
layout(r32i, binding = 5) uniform iimage2DArray Layers;

in vec2 io_TEXCOORD0;
layout(location = 0) out vec4 out_Target;

void Count(uvec2 place)
{
    imageStore(Counts, ivec2(place), uvec4(imageLoad(Counts, ivec2(place)).x + 1u, 0u, 0u, 1u));
}

vec4 Pixel(PixelInput input_)
{
    ivec2 place = ivec2(int(input_.Position.x), int(input_.Position.y));
    Hit hit = Before_[place.x];
    hit.Color = hit.Color * Tint.xyz;
    hit.Depth = min(hit.Depth, imageLoad(Depths, place).x);
    hit.Place = place;
    hit.Count = hit.Count + 1u;
    Hits_[place.x] = hit;
    Hit old = Hits_[0u];
    imageStore(Depths, place, vec4(hit.Depth, 0.0, 0.0, 1.0));
    imageStore(Half, place, vec4(old.Color, hit.Depth));
    imageStore(Places, ivec2(uvec2(1u, 2u)), ivec4(1, 2, 3, 4));
    imageStore(Places, place, ivec4(place.x, place.y, old.Place.x, old.Place.y));
    imageStore(Volume, ivec3(place.x, place.y, 0), Tint * hit.Depth);
    imageStore(Layers, ivec3(place.x, place.y, 1), ivec4(imageLoad(Layers, ivec3(place.x, place.y, 0)).x + 1, 0, 0, 1));
    Count(uvec2(uint(place.x), uint(place.y)));
    return vec4(hit.Color, hit.Depth);
}

void main()
{
    PixelInput stage_input = PixelInput(gl_FragCoord, io_TEXCOORD0);
    out_Target = Pixel(stage_input);
}
