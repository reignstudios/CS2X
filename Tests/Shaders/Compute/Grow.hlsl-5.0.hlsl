// Grow: HLSL 5.0, written by CS2X from the class Demo.Grow.
// Compute function: Fill (cs_5_0).

float Scale = 2.0;

RWTexture3D<float> Cells : register(u0);
RWTexture2DArray<int> Slices : register(u1);

static float Total = 0.0;

void Add(float value)
{
    Total = Total + value;
}

void Volume_Fill(uint3 cell, uint index)
{
    Cells[cell] = 0.0;
}

[numthreads(4, 4, 4)]
void Fill(uint3 cell : SV_DispatchThreadID, uint index : SV_GroupIndex)
{
    Total = 0.0;
    for (int i = 0; i < 3; i++)
    {
        Add(Cells[cell] * Scale);
    }
    Volume_Fill(cell, index);
    Cells[cell] = Total + ((float)(index));
    Slices[cell] = Slices[cell] + ((int)(cell.z));
}
