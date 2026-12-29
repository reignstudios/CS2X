#include <metal_stdlib>

using namespace metal;

struct Globals
{
    float Scale;
};

static void Add(thread float& Total, float value)
{
    Total = Total + value;
}

static void Volume_Fill(texture3d<float, access::read_write> Cells, uint3 cell, uint index)
{
    Cells.write(float4(0.0f, 0.0f, 0.0f, 1.0f), cell);
}

static int4 cs2x_read_layer(texture2d_array<int, access::read_write> image, uint3 place)
{
    return image.read(place.xy, place.z);
}

static void cs2x_write_layer(texture2d_array<int, access::read_write> image, int4 value, uint3 place)
{
    image.write(value, place.xy, place.z);
}

static void Fill(constant Globals& globals, texture3d<float, access::read_write> Cells, texture2d_array<int, access::read_write> Slices, thread float& Total, uint3 cell, uint index)
{
    Total = 0.0f;
    for (int i = 0; i < 3; i++)
    {
        Add(Total, Cells.read(cell).x * globals.Scale);
    }
    Volume_Fill(Cells, cell, index);
    Cells.write(float4(Total + float(index), 0.0f, 0.0f, 1.0f), cell);
    cs2x_write_layer(Slices, int4(cs2x_read_layer(Slices, cell).x + int(cell.z), 0, 0, 1), cell);
}

kernel void compute_main(uint3 cell [[thread_position_in_grid]], uint index [[thread_index_in_threadgroup]], constant Globals& globals [[buffer(0)]], texture3d<float, access::read_write> Cells [[texture(0)]], texture2d_array<int, access::read_write> Slices [[texture(1)]])
{
    float Total = 0.0f;
    Fill(globals, Cells, Slices, Total, cell, index);
}
