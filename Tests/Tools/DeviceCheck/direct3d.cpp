// A program of the tests of CS2X: it creates the shaders of a built .shader file on a real Direct3D 10,
// Direct3D 10.1, Direct3D 11 or Direct3D 12 device, draws a triangle list with them into a texture and reads
// a pixel back. A job with a hull and a domain program draws a list of patches. The tests compile it with the Visual C++ of the machine and the headers of its Windows SDK
// (ShaderDevices.cs of the tests), so every struct and every method is the one of the SDK.
//
// It reads a job, a text file with one step on each line, and prints what each call of Direct3D returned
// ("<call> <HRESULT>"), the pixel ("pixel <x> <y> <r> <g> <b> <a>") and "done":
//
//   api 10 | 10.1 | 11 | 12
//   vs <file>                                      the vertex program, as the .shader file has it
//   ps <file>                                      the pixel program
//   gs <file>                                      the geometry program, where the shader has one
//   hs <file>                                      the hull program, where the shader tessellates (Direct3D 11 and 12)
//   ds <file>                                      the domain program
//   patch <control points>                         the vertices are a list of patches, each of so many control points
//   input <semantic> <index> <components> <offset> an element of the vertex stream, of 32-bit floats
//   vertices <stride> <count> <file>               the vertex buffer
//   buffer <slot> <file>                           a constant buffer (register b<slot>), for every stage
//   texture <slot> <width> <height> <file>         a texture of R8G8B8A8 (register t<slot>)
//   sampler <slot>                                 a sampler (register s<slot>): nearest texel, clamped
//   pixel <x> <y>                                  the pixel of the target to print after the draw
//
// A file name is the rest of its line. The target is 64 by 64 pixels of R8G8B8A8.
//
// A job with a mesh program draws with it in place of a vertex program, on a Direct3D 12 device that has
// mesh shaders (the program asks the device, and prints "device none: ..." where it has none). It has no
// "vs", "input" and "vertices" lines:
//
//   ms <file>                                      the mesh program
//   as <file>                                      the amplification program, where the shader has one
//   tasks <x> <y> <z>                              the groups to run in each direction: of the amplification program,
//                                                  or of the mesh program where there is no other
//
// A job with a compute program runs it in place of a draw, on a Direct3D 11 or a Direct3D 12 device, and
// prints what the program wrote ("bytes <id> <hex digits>": the elements of a buffer one after the other,
// the texels of a texture row by row), each under the number the job gave it:
//
//   cs <file>                                              the compute program
//   elements <slot> <stride> <file>                        a buffer of elements that is read (register t<slot>)
//   written <id> <slot> <stride> <file>                    a buffer of elements that is written (register u<slot>), with what it holds before
//   image <id> <slot> <width> <height> <format> <file>     a texture that is written (register u<slot>), with what it holds before:
//                                                          r32f, r32i, r32ui, rgba32f or rgba8
//   dispatch <x> <y> <z>                                   the groups to run in each direction
//
// "buffer", "texture" and "sampler" are for the compute program as they are for a draw.
//
// A job of a compute program for Direct3D 12 may have a scene that rays are traced in. The program builds it,
// on a device with DirectX Raytracing 1.1 (it asks the device, and prints "device none: ..." where it has none):
//
//   geometry <structure> triangles|boxes <opaque> <file>   one geometry of a bottom-level structure, which are counted from 0:
//                                                          a file of 32-bit floats, nine for a triangle (its three corners)
//                                                          and six for a box (its least corner and its greatest); opaque is 0 or 1
//   instance <structure> <id> <mask> <12 numbers>          an instance of a structure in the scene, in the order of the lines: the number
//                                                          the program gives it, its mask, and its matrix, three rows of four
//   scene <slot>                                           the scene (register t<slot>)
//
// A job with a library of the stages of ray tracing runs its ray generation function in place of a compute
// program, on a Direct3D 12 device with DirectX Raytracing. The program makes the state object and the
// shader tables of the lines below, in the order of the lines, and prints what was written as for a compute
// program. "buffer", "elements", "written" and "scene" are as above, and an "instance" line may end with one
// more number, which is added to the place of its hit groups in the table (0 without it):
//
//   library <file>                                         the library, as the .shader file has it
//   raygen <function>                                      the ray generation function that runs
//   miss <function>                                        a miss function: the lines are the miss table, from index 0
//   hitgroup <name> <closest hit> <any hit> <intersection> a hit group and its functions, "-" for one it has none of
//   hit <name>                                             a record of the hit table, from 0: the hit group of that name
//   callable <function>                                    a callable function: the lines are the callable table, from index 0
//   payload <bytes>                                        the most bytes a ray carries
//   attributes <bytes>                                     the most bytes that are known of a hit
//   recursion <depth>                                      how deep rays are traced from the functions of rays (1: from the ray generation function alone)
//   rays <width> <height> <depth>                          the grid of the runs of the ray generation function
//
// A job with a library of the nodes of a work graph runs the graph in place of a compute program, on a
// Direct3D 12 device with work graphs (the program asks the device, and prints "device none: ..." where it
// has none). The program makes the state object of the library with every node of it, and sends the records
// of the job to the nodes they name, in the order of the lines:
//
//   library <file>                                         the library, as the .shader file has it
//   graph <name>                                           the library is one of nodes: the name the program gives the work graph
//   records <node> <stride> <file>                         records a program sends a node the graph starts at, each of so many bytes
#include <windows.h>
#include <d3d10_1.h>
#include <d3d11.h>
#include <d3d12.h>
#include <dxgi1_4.h>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <fstream>
#include <sstream>
#include <string>
#include <vector>

#pragma comment(lib, "d3d10_1.lib")
#pragma comment(lib, "d3d10.lib")
#pragma comment(lib, "d3d11.lib")
#pragma comment(lib, "d3d12.lib")
#pragma comment(lib, "dxgi.lib")

static const UINT Size = 64;

struct Input { std::string semantic; UINT index, components, offset; };
struct Buffer { UINT slot; std::vector<BYTE> bytes; };
struct Texture { UINT slot, width, height; std::vector<BYTE> bytes; };
struct Elements { UINT slot, stride; std::vector<BYTE> bytes; };
struct Written { UINT id, slot, stride; std::vector<BYTE> bytes; };
struct Image { UINT id, slot, width, height; std::string format; std::vector<BYTE> bytes; };
struct Geometry { UINT structure; bool boxes, opaque; std::vector<BYTE> bytes; };
struct Instance { UINT structure, id, mask; float matrix[12]; UINT hitOffset; };
struct HitGroup { std::string name, closest, any, intersection; };
struct Records { std::string node; UINT stride; std::vector<BYTE> bytes; };

struct Job
{
    std::string api;
    std::vector<BYTE> vs, ps, gs, hs, ds, vertices, cs, ms, as;
    UINT tasks[3] = { 1, 1, 1 };
    UINT patch = 0;
    std::vector<Elements> elements;
    std::vector<Written> written;
    std::vector<Image> images;
    UINT groups[3] = { 1, 1, 1 };
    std::vector<Geometry> geometries;
    std::vector<Instance> instances;
    std::vector<UINT> scenes;
    std::vector<BYTE> library;
    std::string raygen;
    std::vector<std::string> misses, hits, callables;
    std::vector<HitGroup> hitGroups;
    UINT payload = 0, attributes = 0, recursion = 1;
    UINT rays[3] = { 1, 1, 1 };
    std::string graph;
    std::vector<Records> records;
    UINT stride = 0, count = 0;
    std::vector<Input> inputs;
    std::vector<Buffer> buffers;
    std::vector<Texture> textures;
    std::vector<UINT> samplers;
    bool wantsPixel = false;
    UINT pixelX = 0, pixelY = 0;
};

static bool failed = false;

// Prints what a call returned. Nothing is drawn after a call that failed, and the lines say how far it got.
static bool Say(const char* call, HRESULT result)
{
    printf("%s %08lX\n", call, (unsigned long)result);
    if (FAILED(result)) failed = true;
    return SUCCEEDED(result);
}

static std::vector<BYTE> Bytes(const std::string& file)
{
    std::ifstream stream(file, std::ios::binary);
    if (!stream) { printf("failed: cannot read %s\n", file.c_str()); exit(2); }
    return std::vector<BYTE>((std::istreambuf_iterator<char>(stream)), std::istreambuf_iterator<char>());
}

static std::string Rest(std::istringstream& line)
{
    std::string rest;
    std::getline(line, rest);
    size_t start = rest.find_first_not_of(' ');
    return start == std::string::npos ? std::string() : rest.substr(start);
}

static Job Read(const char* file)
{
    Job job;
    std::ifstream stream(file);
    if (!stream) { printf("failed: cannot read the job %s\n", file); exit(2); }
    std::string text;
    while (std::getline(stream, text))
    {
        if (!text.empty() && text.back() == '\r') text.pop_back();
        std::istringstream line(text);
        std::string word;
        if (!(line >> word)) continue;
        if (word == "api") line >> job.api;
        else if (word == "vs") job.vs = Bytes(Rest(line));
        else if (word == "ps") job.ps = Bytes(Rest(line));
        else if (word == "gs") job.gs = Bytes(Rest(line));
        else if (word == "hs") job.hs = Bytes(Rest(line));
        else if (word == "ds") job.ds = Bytes(Rest(line));
        else if (word == "patch") line >> job.patch;
        else if (word == "ms") job.ms = Bytes(Rest(line));
        else if (word == "as") job.as = Bytes(Rest(line));
        else if (word == "tasks") line >> job.tasks[0] >> job.tasks[1] >> job.tasks[2];
        else if (word == "input") { Input input; line >> input.semantic >> input.index >> input.components >> input.offset; job.inputs.push_back(input); }
        else if (word == "vertices") { line >> job.stride >> job.count; job.vertices = Bytes(Rest(line)); }
        else if (word == "buffer") { Buffer buffer; line >> buffer.slot; buffer.bytes = Bytes(Rest(line)); job.buffers.push_back(buffer); }
        else if (word == "texture") { Texture texture; line >> texture.slot >> texture.width >> texture.height; texture.bytes = Bytes(Rest(line)); job.textures.push_back(texture); }
        else if (word == "sampler") { UINT slot; line >> slot; job.samplers.push_back(slot); }
        else if (word == "pixel") { line >> job.pixelX >> job.pixelY; job.wantsPixel = true; }
        else if (word == "cs") job.cs = Bytes(Rest(line));
        else if (word == "elements") { Elements each; line >> each.slot >> each.stride; each.bytes = Bytes(Rest(line)); job.elements.push_back(each); }
        else if (word == "written") { Written each; line >> each.id >> each.slot >> each.stride; each.bytes = Bytes(Rest(line)); job.written.push_back(each); }
        else if (word == "image") { Image each; line >> each.id >> each.slot >> each.width >> each.height >> each.format; each.bytes = Bytes(Rest(line)); job.images.push_back(each); }
        else if (word == "dispatch") line >> job.groups[0] >> job.groups[1] >> job.groups[2];
        else if (word == "geometry") { Geometry each; std::string kind; UINT opaque = 0; line >> each.structure >> kind >> opaque; each.boxes = kind == "boxes"; each.opaque = opaque != 0; each.bytes = Bytes(Rest(line)); job.geometries.push_back(each); }
        else if (word == "instance") { Instance each; line >> each.structure >> each.id >> each.mask; for (float& cell : each.matrix) line >> cell; each.hitOffset = 0; line >> each.hitOffset; job.instances.push_back(each); }
        else if (word == "library") job.library = Bytes(Rest(line));
        else if (word == "raygen") line >> job.raygen;
        else if (word == "miss") { std::string name; line >> name; job.misses.push_back(name); }
        else if (word == "hitgroup") { HitGroup each; line >> each.name >> each.closest >> each.any >> each.intersection; job.hitGroups.push_back(each); }
        else if (word == "hit") { std::string name; line >> name; job.hits.push_back(name); }
        else if (word == "callable") { std::string name; line >> name; job.callables.push_back(name); }
        else if (word == "payload") line >> job.payload;
        else if (word == "attributes") line >> job.attributes;
        else if (word == "recursion") line >> job.recursion;
        else if (word == "rays") line >> job.rays[0] >> job.rays[1] >> job.rays[2];
        else if (word == "scene") { UINT slot; line >> slot; job.scenes.push_back(slot); }
        else if (word == "graph") line >> job.graph;
        else if (word == "records") { Records each; line >> each.node >> each.stride; each.bytes = Bytes(Rest(line)); job.records.push_back(each); }
        else { printf("failed: the job has the line '%s'\n", text.c_str()); exit(2); }
    }
    return job;
}

static DXGI_FORMAT FormatOf(UINT components)
{
    switch (components)
    {
        case 1: return DXGI_FORMAT_R32_FLOAT;
        case 2: return DXGI_FORMAT_R32G32_FLOAT;
        case 3: return DXGI_FORMAT_R32G32B32_FLOAT;
        default: return DXGI_FORMAT_R32G32B32A32_FLOAT;
    }
}

static void SayPixel(const Job& job, const BYTE* row0, UINT rowPitch)
{
    const BYTE* pixel = row0 + (size_t)job.pixelY * rowPitch + (size_t)job.pixelX * 4;
    printf("pixel %u %u %u %u %u %u\n", job.pixelX, job.pixelY, pixel[0], pixel[1], pixel[2], pixel[3]);
}

// The format of a texture that is written, and the bytes of one texel of it.
static DXGI_FORMAT FormatOf(const std::string& name, UINT* texel)
{
    *texel = name == "rgba32f" ? 16 : 4;
    if (name == "r32f") return DXGI_FORMAT_R32_FLOAT;
    if (name == "r32i") return DXGI_FORMAT_R32_SINT;
    if (name == "r32ui") return DXGI_FORMAT_R32_UINT;
    if (name == "rgba32f") return DXGI_FORMAT_R32G32B32A32_FLOAT;
    if (name == "rgba8") return DXGI_FORMAT_R8G8B8A8_UNORM;
    printf("failed: the job has the format '%s'\n", name.c_str());
    exit(2);
}

static void SayBytes(UINT id, const BYTE* bytes, size_t size)
{
    printf("bytes %u ", id);
    for (size_t index = 0; index < size; index++) printf("%02X", bytes[index]);
    printf("\n");
}

// The texels of a texture as the processor sees them, a row every rowPitch bytes, one row after the other.
static void SayTexels(const Image& image, const BYTE* row0, UINT rowPitch)
{
    UINT texel = 0;
    FormatOf(image.format, &texel);
    std::vector<BYTE> texels((size_t)image.width * image.height * texel);
    for (UINT row = 0; row < image.height; row++) memcpy(texels.data() + (size_t)row * image.width * texel, row0 + (size_t)row * rowPitch, (size_t)image.width * texel);
    SayBytes(image.id, texels.data(), texels.size());
}

// ------------------------------------------------------------------------------------------------
// Direct3D 10 and 10.1
// ------------------------------------------------------------------------------------------------

static void Draw10(const Job& job)
{
    ID3D10Device* device = nullptr;
    if (job.api == "10.1")
    {
        ID3D10Device1* device1 = nullptr;
        HRESULT created = D3D10CreateDevice1(nullptr, D3D10_DRIVER_TYPE_HARDWARE, nullptr, 0, D3D10_FEATURE_LEVEL_10_1, D3D10_1_SDK_VERSION, &device1);
        if (FAILED(created)) { printf("device none: D3D10CreateDevice1 returned %08lX\n", (unsigned long)created); return; }
        device = device1;
    }
    else
    {
        HRESULT created = D3D10CreateDevice(nullptr, D3D10_DRIVER_TYPE_HARDWARE, nullptr, 0, D3D10_SDK_VERSION, &device);
        if (FAILED(created)) { printf("device none: D3D10CreateDevice returned %08lX\n", (unsigned long)created); return; }
    }
    printf("device %s\n", job.api.c_str());

    D3D10_TEXTURE2D_DESC targetDesc = {};
    targetDesc.Width = Size; targetDesc.Height = Size; targetDesc.MipLevels = 1; targetDesc.ArraySize = 1;
    targetDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM; targetDesc.SampleDesc.Count = 1;
    targetDesc.Usage = D3D10_USAGE_DEFAULT; targetDesc.BindFlags = D3D10_BIND_RENDER_TARGET;
    ID3D10Texture2D* target = nullptr;
    ID3D10RenderTargetView* view = nullptr;
    if (!Say("target", device->CreateTexture2D(&targetDesc, nullptr, &target))) return;
    if (!Say("target-view", device->CreateRenderTargetView(target, nullptr, &view))) return;

    ID3D10VertexShader* vs = nullptr;
    ID3D10PixelShader* ps = nullptr;
    ID3D10GeometryShader* gs = nullptr;
    Say("vs", device->CreateVertexShader(job.vs.data(), job.vs.size(), &vs));
    Say("ps", device->CreatePixelShader(job.ps.data(), job.ps.size(), &ps));
    if (!job.gs.empty()) Say("gs", device->CreateGeometryShader(job.gs.data(), job.gs.size(), &gs));

    std::vector<D3D10_INPUT_ELEMENT_DESC> elements;
    for (const Input& input : job.inputs)
    {
        D3D10_INPUT_ELEMENT_DESC element = { input.semantic.c_str(), input.index, FormatOf(input.components), 0, input.offset, D3D10_INPUT_PER_VERTEX_DATA, 0 };
        elements.push_back(element);
    }
    ID3D10InputLayout* layout = nullptr;
    Say("layout", device->CreateInputLayout(elements.data(), (UINT)elements.size(), job.vs.data(), job.vs.size(), &layout));
    if (failed) return;

    D3D10_BUFFER_DESC vertexDesc = { (UINT)job.vertices.size(), D3D10_USAGE_DEFAULT, D3D10_BIND_VERTEX_BUFFER, 0, 0 };
    D3D10_SUBRESOURCE_DATA vertexData = { job.vertices.data(), 0, 0 };
    ID3D10Buffer* vertices = nullptr;
    if (!Say("buffer", device->CreateBuffer(&vertexDesc, &vertexData, &vertices))) return;

    for (const Buffer& each : job.buffers)
    {
        // The size of a constant buffer is a multiple of 16 bytes.
        std::vector<BYTE> bytes(each.bytes);
        bytes.resize((bytes.size() + 15) / 16 * 16);
        D3D10_BUFFER_DESC desc = { (UINT)bytes.size(), D3D10_USAGE_DEFAULT, D3D10_BIND_CONSTANT_BUFFER, 0, 0 };
        D3D10_SUBRESOURCE_DATA data = { bytes.data(), 0, 0 };
        ID3D10Buffer* buffer = nullptr;
        if (!Say("constants", device->CreateBuffer(&desc, &data, &buffer))) return;
        device->VSSetConstantBuffers(each.slot, 1, &buffer);
        device->GSSetConstantBuffers(each.slot, 1, &buffer);
        device->PSSetConstantBuffers(each.slot, 1, &buffer);
    }

    for (const Texture& each : job.textures)
    {
        D3D10_TEXTURE2D_DESC desc = {};
        desc.Width = each.width; desc.Height = each.height; desc.MipLevels = 1; desc.ArraySize = 1;
        desc.Format = DXGI_FORMAT_R8G8B8A8_UNORM; desc.SampleDesc.Count = 1;
        desc.Usage = D3D10_USAGE_DEFAULT; desc.BindFlags = D3D10_BIND_SHADER_RESOURCE;
        D3D10_SUBRESOURCE_DATA data = { each.bytes.data(), each.width * 4, 0 };
        ID3D10Texture2D* texture = nullptr;
        ID3D10ShaderResourceView* resource = nullptr;
        if (!Say("texture", device->CreateTexture2D(&desc, &data, &texture))) return;
        if (!Say("texture-view", device->CreateShaderResourceView(texture, nullptr, &resource))) return;
        device->VSSetShaderResources(each.slot, 1, &resource);
        device->PSSetShaderResources(each.slot, 1, &resource);
    }

    for (UINT slot : job.samplers)
    {
        D3D10_SAMPLER_DESC desc = {};
        desc.Filter = D3D10_FILTER_MIN_MAG_MIP_POINT;
        desc.AddressU = desc.AddressV = desc.AddressW = D3D10_TEXTURE_ADDRESS_CLAMP;
        desc.ComparisonFunc = D3D10_COMPARISON_NEVER; desc.MaxLOD = D3D10_FLOAT32_MAX;
        ID3D10SamplerState* sampler = nullptr;
        if (!Say("sampler", device->CreateSamplerState(&desc, &sampler))) return;
        device->VSSetSamplers(slot, 1, &sampler);
        device->PSSetSamplers(slot, 1, &sampler);
    }

    D3D10_RASTERIZER_DESC rasterDesc = {};
    rasterDesc.FillMode = D3D10_FILL_SOLID; rasterDesc.CullMode = D3D10_CULL_NONE; rasterDesc.DepthClipEnable = TRUE;
    ID3D10RasterizerState* raster = nullptr;
    if (!Say("raster", device->CreateRasterizerState(&rasterDesc, &raster))) return;

    const FLOAT clear[4] = { 0, 0, 0, 0 };
    D3D10_VIEWPORT viewport = { 0, 0, Size, Size, 0, 1 };
    UINT stride = job.stride, offset = 0;
    device->ClearRenderTargetView(view, clear);
    device->OMSetRenderTargets(1, &view, nullptr);
    device->RSSetViewports(1, &viewport);
    device->RSSetState(raster);
    device->IASetInputLayout(layout);
    device->IASetPrimitiveTopology(D3D10_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
    device->IASetVertexBuffers(0, 1, &vertices, &stride, &offset);
    device->VSSetShader(vs);
    device->GSSetShader(gs);
    device->PSSetShader(ps);
    device->Draw(job.count, 0);
    printf("draw 00000000\n");

    if (job.wantsPixel)
    {
        D3D10_TEXTURE2D_DESC copyDesc = targetDesc;
        copyDesc.Usage = D3D10_USAGE_STAGING; copyDesc.BindFlags = 0; copyDesc.CPUAccessFlags = D3D10_CPU_ACCESS_READ;
        ID3D10Texture2D* copy = nullptr;
        if (!Say("copy", device->CreateTexture2D(&copyDesc, nullptr, &copy))) return;
        device->CopyResource(copy, target);
        D3D10_MAPPED_TEXTURE2D mapped = {};
        if (!Say("map", copy->Map(0, D3D10_MAP_READ, 0, &mapped))) return;
        SayPixel(job, (const BYTE*)mapped.pData, mapped.RowPitch);
        copy->Unmap(0);
    }
}

// ------------------------------------------------------------------------------------------------
// Direct3D 11
// ------------------------------------------------------------------------------------------------

static void Draw11(const Job& job)
{
    ID3D11Device* device = nullptr;
    ID3D11DeviceContext* context = nullptr;
    const D3D_FEATURE_LEVEL level = D3D_FEATURE_LEVEL_11_0;
    HRESULT created = D3D11CreateDevice(nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0, &level, 1, D3D11_SDK_VERSION, &device, nullptr, &context);
    if (FAILED(created)) { printf("device none: D3D11CreateDevice returned %08lX\n", (unsigned long)created); return; }
    printf("device 11\n");

    D3D11_TEXTURE2D_DESC targetDesc = {};
    targetDesc.Width = Size; targetDesc.Height = Size; targetDesc.MipLevels = 1; targetDesc.ArraySize = 1;
    targetDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM; targetDesc.SampleDesc.Count = 1;
    targetDesc.Usage = D3D11_USAGE_DEFAULT; targetDesc.BindFlags = D3D11_BIND_RENDER_TARGET;
    ID3D11Texture2D* target = nullptr;
    ID3D11RenderTargetView* view = nullptr;
    if (!Say("target", device->CreateTexture2D(&targetDesc, nullptr, &target))) return;
    if (!Say("target-view", device->CreateRenderTargetView(target, nullptr, &view))) return;

    ID3D11VertexShader* vs = nullptr;
    ID3D11PixelShader* ps = nullptr;
    ID3D11GeometryShader* gs = nullptr;
    Say("vs", device->CreateVertexShader(job.vs.data(), job.vs.size(), nullptr, &vs));
    Say("ps", device->CreatePixelShader(job.ps.data(), job.ps.size(), nullptr, &ps));
    ID3D11HullShader* hs = nullptr;
    ID3D11DomainShader* ds = nullptr;
    if (!job.gs.empty()) Say("gs", device->CreateGeometryShader(job.gs.data(), job.gs.size(), nullptr, &gs));
    if (!job.hs.empty()) Say("hs", device->CreateHullShader(job.hs.data(), job.hs.size(), nullptr, &hs));
    if (!job.ds.empty()) Say("ds", device->CreateDomainShader(job.ds.data(), job.ds.size(), nullptr, &ds));

    std::vector<D3D11_INPUT_ELEMENT_DESC> elements;
    for (const Input& input : job.inputs)
    {
        D3D11_INPUT_ELEMENT_DESC element = { input.semantic.c_str(), input.index, FormatOf(input.components), 0, input.offset, D3D11_INPUT_PER_VERTEX_DATA, 0 };
        elements.push_back(element);
    }
    ID3D11InputLayout* layout = nullptr;
    Say("layout", device->CreateInputLayout(elements.data(), (UINT)elements.size(), job.vs.data(), job.vs.size(), &layout));
    if (failed) return;

    D3D11_BUFFER_DESC vertexDesc = { (UINT)job.vertices.size(), D3D11_USAGE_DEFAULT, D3D11_BIND_VERTEX_BUFFER, 0, 0, 0 };
    D3D11_SUBRESOURCE_DATA vertexData = { job.vertices.data(), 0, 0 };
    ID3D11Buffer* vertices = nullptr;
    if (!Say("buffer", device->CreateBuffer(&vertexDesc, &vertexData, &vertices))) return;

    for (const Buffer& each : job.buffers)
    {
        // The size of a constant buffer is a multiple of 16 bytes.
        std::vector<BYTE> bytes(each.bytes);
        bytes.resize((bytes.size() + 15) / 16 * 16);
        D3D11_BUFFER_DESC desc = { (UINT)bytes.size(), D3D11_USAGE_DEFAULT, D3D11_BIND_CONSTANT_BUFFER, 0, 0, 0 };
        D3D11_SUBRESOURCE_DATA data = { bytes.data(), 0, 0 };
        ID3D11Buffer* buffer = nullptr;
        if (!Say("constants", device->CreateBuffer(&desc, &data, &buffer))) return;
        context->VSSetConstantBuffers(each.slot, 1, &buffer);
        context->HSSetConstantBuffers(each.slot, 1, &buffer);
        context->DSSetConstantBuffers(each.slot, 1, &buffer);
        context->GSSetConstantBuffers(each.slot, 1, &buffer);
        context->PSSetConstantBuffers(each.slot, 1, &buffer);
    }

    for (const Texture& each : job.textures)
    {
        D3D11_TEXTURE2D_DESC desc = {};
        desc.Width = each.width; desc.Height = each.height; desc.MipLevels = 1; desc.ArraySize = 1;
        desc.Format = DXGI_FORMAT_R8G8B8A8_UNORM; desc.SampleDesc.Count = 1;
        desc.Usage = D3D11_USAGE_DEFAULT; desc.BindFlags = D3D11_BIND_SHADER_RESOURCE;
        D3D11_SUBRESOURCE_DATA data = { each.bytes.data(), each.width * 4, 0 };
        ID3D11Texture2D* texture = nullptr;
        ID3D11ShaderResourceView* resource = nullptr;
        if (!Say("texture", device->CreateTexture2D(&desc, &data, &texture))) return;
        if (!Say("texture-view", device->CreateShaderResourceView(texture, nullptr, &resource))) return;
        context->VSSetShaderResources(each.slot, 1, &resource);
        context->HSSetShaderResources(each.slot, 1, &resource);
        context->DSSetShaderResources(each.slot, 1, &resource);
        context->PSSetShaderResources(each.slot, 1, &resource);
    }

    for (UINT slot : job.samplers)
    {
        D3D11_SAMPLER_DESC desc = {};
        desc.Filter = D3D11_FILTER_MIN_MAG_MIP_POINT;
        desc.AddressU = desc.AddressV = desc.AddressW = D3D11_TEXTURE_ADDRESS_CLAMP;
        desc.ComparisonFunc = D3D11_COMPARISON_NEVER; desc.MaxLOD = D3D11_FLOAT32_MAX;
        ID3D11SamplerState* sampler = nullptr;
        if (!Say("sampler", device->CreateSamplerState(&desc, &sampler))) return;
        context->VSSetSamplers(slot, 1, &sampler);
        context->HSSetSamplers(slot, 1, &sampler);
        context->DSSetSamplers(slot, 1, &sampler);
        context->PSSetSamplers(slot, 1, &sampler);
    }

    D3D11_RASTERIZER_DESC rasterDesc = {};
    rasterDesc.FillMode = D3D11_FILL_SOLID; rasterDesc.CullMode = D3D11_CULL_NONE; rasterDesc.DepthClipEnable = TRUE;
    ID3D11RasterizerState* raster = nullptr;
    if (!Say("raster", device->CreateRasterizerState(&rasterDesc, &raster))) return;

    const FLOAT clear[4] = { 0, 0, 0, 0 };
    D3D11_VIEWPORT viewport = { 0, 0, (FLOAT)Size, (FLOAT)Size, 0, 1 };
    UINT stride = job.stride, offset = 0;
    context->ClearRenderTargetView(view, clear);
    context->OMSetRenderTargets(1, &view, nullptr);
    context->RSSetViewports(1, &viewport);
    context->RSSetState(raster);
    context->IASetInputLayout(layout);
    // A hull program reads patches: the topology says how many control points one has.
    context->IASetPrimitiveTopology(job.patch == 0 ? D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST : (D3D11_PRIMITIVE_TOPOLOGY)(D3D11_PRIMITIVE_TOPOLOGY_1_CONTROL_POINT_PATCHLIST + job.patch - 1));
    context->IASetVertexBuffers(0, 1, &vertices, &stride, &offset);
    context->VSSetShader(vs, nullptr, 0);
    context->HSSetShader(hs, nullptr, 0);
    context->DSSetShader(ds, nullptr, 0);
    context->GSSetShader(gs, nullptr, 0);
    context->PSSetShader(ps, nullptr, 0);
    context->Draw(job.count, 0);
    printf("draw 00000000\n");

    if (job.wantsPixel)
    {
        D3D11_TEXTURE2D_DESC copyDesc = targetDesc;
        copyDesc.Usage = D3D11_USAGE_STAGING; copyDesc.BindFlags = 0; copyDesc.CPUAccessFlags = D3D11_CPU_ACCESS_READ;
        ID3D11Texture2D* copy = nullptr;
        if (!Say("copy", device->CreateTexture2D(&copyDesc, nullptr, &copy))) return;
        context->CopyResource(copy, target);
        D3D11_MAPPED_SUBRESOURCE mapped = {};
        if (!Say("map", context->Map(copy, 0, D3D11_MAP_READ, 0, &mapped))) return;
        SayPixel(job, (const BYTE*)mapped.pData, mapped.RowPitch);
        context->Unmap(copy, 0);
    }
}

// A compute program: everything it reads and writes at the registers the job names, one dispatch, and what it wrote.
static void Compute11(const Job& job)
{
    ID3D11Device* device = nullptr;
    ID3D11DeviceContext* context = nullptr;
    const D3D_FEATURE_LEVEL level = D3D_FEATURE_LEVEL_11_0;
    HRESULT created = D3D11CreateDevice(nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0, &level, 1, D3D11_SDK_VERSION, &device, nullptr, &context);
    if (FAILED(created)) { printf("device none: D3D11CreateDevice returned %08lX\n", (unsigned long)created); return; }
    printf("device 11\n");

    ID3D11ComputeShader* cs = nullptr;
    if (!Say("cs", device->CreateComputeShader(job.cs.data(), job.cs.size(), nullptr, &cs))) return;

    for (const Buffer& each : job.buffers)
    {
        // The size of a constant buffer is a multiple of 16 bytes.
        std::vector<BYTE> bytes(each.bytes);
        bytes.resize((bytes.size() + 15) / 16 * 16);
        D3D11_BUFFER_DESC desc = { (UINT)bytes.size(), D3D11_USAGE_DEFAULT, D3D11_BIND_CONSTANT_BUFFER, 0, 0, 0 };
        D3D11_SUBRESOURCE_DATA data = { bytes.data(), 0, 0 };
        ID3D11Buffer* buffer = nullptr;
        if (!Say("constants", device->CreateBuffer(&desc, &data, &buffer))) return;
        context->CSSetConstantBuffers(each.slot, 1, &buffer);
    }

    for (const Texture& each : job.textures)
    {
        D3D11_TEXTURE2D_DESC desc = {};
        desc.Width = each.width; desc.Height = each.height; desc.MipLevels = 1; desc.ArraySize = 1;
        desc.Format = DXGI_FORMAT_R8G8B8A8_UNORM; desc.SampleDesc.Count = 1;
        desc.Usage = D3D11_USAGE_DEFAULT; desc.BindFlags = D3D11_BIND_SHADER_RESOURCE;
        D3D11_SUBRESOURCE_DATA data = { each.bytes.data(), each.width * 4, 0 };
        ID3D11Texture2D* texture = nullptr;
        ID3D11ShaderResourceView* resource = nullptr;
        if (!Say("texture", device->CreateTexture2D(&desc, &data, &texture))) return;
        if (!Say("texture-view", device->CreateShaderResourceView(texture, nullptr, &resource))) return;
        context->CSSetShaderResources(each.slot, 1, &resource);
    }

    for (UINT slot : job.samplers)
    {
        D3D11_SAMPLER_DESC desc = {};
        desc.Filter = D3D11_FILTER_MIN_MAG_MIP_POINT;
        desc.AddressU = desc.AddressV = desc.AddressW = D3D11_TEXTURE_ADDRESS_CLAMP;
        desc.ComparisonFunc = D3D11_COMPARISON_NEVER; desc.MaxLOD = D3D11_FLOAT32_MAX;
        ID3D11SamplerState* sampler = nullptr;
        if (!Say("sampler", device->CreateSamplerState(&desc, &sampler))) return;
        context->CSSetSamplers(slot, 1, &sampler);
    }

    // A buffer of elements says how far its elements are apart: the stride of the metadata.
    for (const Elements& each : job.elements)
    {
        D3D11_BUFFER_DESC desc = { (UINT)each.bytes.size(), D3D11_USAGE_DEFAULT, D3D11_BIND_SHADER_RESOURCE, 0, D3D11_RESOURCE_MISC_BUFFER_STRUCTURED, each.stride };
        D3D11_SUBRESOURCE_DATA data = { each.bytes.data(), 0, 0 };
        ID3D11Buffer* buffer = nullptr;
        if (!Say("elements", device->CreateBuffer(&desc, &data, &buffer))) return;
        D3D11_SHADER_RESOURCE_VIEW_DESC viewDesc = {};
        viewDesc.Format = DXGI_FORMAT_UNKNOWN; viewDesc.ViewDimension = D3D11_SRV_DIMENSION_BUFFER;
        viewDesc.Buffer.NumElements = (UINT)each.bytes.size() / each.stride;
        ID3D11ShaderResourceView* resource = nullptr;
        if (!Say("elements-view", device->CreateShaderResourceView(buffer, &viewDesc, &resource))) return;
        context->CSSetShaderResources(each.slot, 1, &resource);
    }

    std::vector<ID3D11Buffer*> written;
    for (const Written& each : job.written)
    {
        D3D11_BUFFER_DESC desc = { (UINT)each.bytes.size(), D3D11_USAGE_DEFAULT, D3D11_BIND_UNORDERED_ACCESS, 0, D3D11_RESOURCE_MISC_BUFFER_STRUCTURED, each.stride };
        D3D11_SUBRESOURCE_DATA data = { each.bytes.data(), 0, 0 };
        ID3D11Buffer* buffer = nullptr;
        if (!Say("written", device->CreateBuffer(&desc, &data, &buffer))) return;
        D3D11_UNORDERED_ACCESS_VIEW_DESC viewDesc = {};
        viewDesc.Format = DXGI_FORMAT_UNKNOWN; viewDesc.ViewDimension = D3D11_UAV_DIMENSION_BUFFER;
        viewDesc.Buffer.NumElements = (UINT)each.bytes.size() / each.stride;
        ID3D11UnorderedAccessView* view = nullptr;
        if (!Say("written-view", device->CreateUnorderedAccessView(buffer, &viewDesc, &view))) return;
        context->CSSetUnorderedAccessViews(each.slot, 1, &view, nullptr);
        written.push_back(buffer);
    }

    std::vector<ID3D11Texture2D*> images;
    for (const Image& each : job.images)
    {
        UINT texel = 0;
        D3D11_TEXTURE2D_DESC desc = {};
        desc.Width = each.width; desc.Height = each.height; desc.MipLevels = 1; desc.ArraySize = 1;
        desc.Format = FormatOf(each.format, &texel); desc.SampleDesc.Count = 1;
        desc.Usage = D3D11_USAGE_DEFAULT; desc.BindFlags = D3D11_BIND_UNORDERED_ACCESS;
        D3D11_SUBRESOURCE_DATA data = { each.bytes.data(), each.width * texel, 0 };
        ID3D11Texture2D* texture = nullptr;
        ID3D11UnorderedAccessView* view = nullptr;
        if (!Say("image", device->CreateTexture2D(&desc, &data, &texture))) return;
        if (!Say("image-view", device->CreateUnorderedAccessView(texture, nullptr, &view))) return;
        context->CSSetUnorderedAccessViews(each.slot, 1, &view, nullptr);
        images.push_back(texture);
    }

    context->CSSetShader(cs, nullptr, 0);
    context->Dispatch(job.groups[0], job.groups[1], job.groups[2]);
    printf("dispatch 00000000\n");

    // What was written is copied to where the processor reads it.
    for (size_t index = 0; index < job.written.size(); index++)
    {
        D3D11_BUFFER_DESC desc = { (UINT)job.written[index].bytes.size(), D3D11_USAGE_STAGING, 0, D3D11_CPU_ACCESS_READ, 0, 0 };
        ID3D11Buffer* copy = nullptr;
        if (!Say("copy", device->CreateBuffer(&desc, nullptr, &copy))) return;
        context->CopyResource(copy, written[index]);
        D3D11_MAPPED_SUBRESOURCE mapped = {};
        if (!Say("map", context->Map(copy, 0, D3D11_MAP_READ, 0, &mapped))) return;
        SayBytes(job.written[index].id, (const BYTE*)mapped.pData, job.written[index].bytes.size());
        context->Unmap(copy, 0);
    }
    for (size_t index = 0; index < job.images.size(); index++)
    {
        D3D11_TEXTURE2D_DESC desc = {};
        images[index]->GetDesc(&desc);
        desc.Usage = D3D11_USAGE_STAGING; desc.BindFlags = 0; desc.CPUAccessFlags = D3D11_CPU_ACCESS_READ;
        ID3D11Texture2D* copy = nullptr;
        if (!Say("copy", device->CreateTexture2D(&desc, nullptr, &copy))) return;
        context->CopyResource(copy, images[index]);
        D3D11_MAPPED_SUBRESOURCE mapped = {};
        if (!Say("map", context->Map(copy, 0, D3D11_MAP_READ, 0, &mapped))) return;
        SayTexels(job.images[index], (const BYTE*)mapped.pData, mapped.RowPitch);
        context->Unmap(copy, 0);
    }
}

// ------------------------------------------------------------------------------------------------
// Direct3D 12
// ------------------------------------------------------------------------------------------------

static D3D12_HEAP_PROPERTIES Heap(D3D12_HEAP_TYPE type)
{
    D3D12_HEAP_PROPERTIES heap = {};
    heap.Type = type;
    return heap;
}

static D3D12_RESOURCE_DESC BufferOf(UINT64 size)
{
    D3D12_RESOURCE_DESC desc = {};
    desc.Dimension = D3D12_RESOURCE_DIMENSION_BUFFER;
    desc.Width = size; desc.Height = 1; desc.DepthOrArraySize = 1; desc.MipLevels = 1;
    desc.SampleDesc.Count = 1; desc.Layout = D3D12_TEXTURE_LAYOUT_ROW_MAJOR;
    return desc;
}

static D3D12_RESOURCE_DESC TextureOf(UINT width, UINT height, D3D12_RESOURCE_FLAGS flags, DXGI_FORMAT format = DXGI_FORMAT_R8G8B8A8_UNORM)
{
    D3D12_RESOURCE_DESC desc = {};
    desc.Dimension = D3D12_RESOURCE_DIMENSION_TEXTURE2D;
    desc.Width = width; desc.Height = height; desc.DepthOrArraySize = 1; desc.MipLevels = 1;
    desc.Format = format; desc.SampleDesc.Count = 1; desc.Flags = flags;
    return desc;
}

static D3D12_RESOURCE_BARRIER Transition(ID3D12Resource* resource, D3D12_RESOURCE_STATES before, D3D12_RESOURCE_STATES after)
{
    D3D12_RESOURCE_BARRIER barrier = {};
    barrier.Type = D3D12_RESOURCE_BARRIER_TYPE_TRANSITION;
    barrier.Transition.pResource = resource;
    barrier.Transition.Subresource = D3D12_RESOURCE_BARRIER_ALL_SUBRESOURCES;
    barrier.Transition.StateBefore = before;
    barrier.Transition.StateAfter = after;
    return barrier;
}

// A buffer the processor writes, with the bytes in it.
static ID3D12Resource* Upload(ID3D12Device* device, const char* call, const BYTE* bytes, size_t size, UINT64 room)
{
    D3D12_HEAP_PROPERTIES heap = Heap(D3D12_HEAP_TYPE_UPLOAD);
    D3D12_RESOURCE_DESC desc = BufferOf(room);
    ID3D12Resource* buffer = nullptr;
    if (!Say(call, device->CreateCommittedResource(&heap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_GENERIC_READ, nullptr, IID_PPV_ARGS(&buffer)))) return nullptr;
    void* memory = nullptr;
    D3D12_RANGE none = { 0, 0 };
    if (FAILED(buffer->Map(0, &none, &memory))) { failed = true; return nullptr; }
    memset(memory, 0, (size_t)room);
    memcpy(memory, bytes, size);
    buffer->Unmap(0, nullptr);
    return buffer;
}

// A part of the description of a pipeline as a stream: what it is, and its value, at a multiple of the size of a pointer.
#pragma warning(push)
#pragma warning(disable: 4324) // the padding is what the stream asks for
template <typename T, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE Type>
struct alignas(void*) Part
{
    D3D12_PIPELINE_STATE_SUBOBJECT_TYPE type = Type;
    T value = {};
};

// A pipeline that draws with a mesh program: it has no vertex program and no vertex layout.
struct MeshPipeline
{
    Part<ID3D12RootSignature*, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_ROOT_SIGNATURE> root;
    Part<D3D12_SHADER_BYTECODE, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_AS> as;
    Part<D3D12_SHADER_BYTECODE, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_MS> ms;
    Part<D3D12_SHADER_BYTECODE, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_PS> ps;
    Part<D3D12_BLEND_DESC, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_BLEND> blend;
    Part<UINT, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_SAMPLE_MASK> sampleMask;
    Part<D3D12_RASTERIZER_DESC, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_RASTERIZER> rasterizer;
    Part<D3D12_DEPTH_STENCIL_DESC, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_DEPTH_STENCIL> depth;
    Part<D3D12_PRIMITIVE_TOPOLOGY_TYPE, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_PRIMITIVE_TOPOLOGY> topology;
    Part<D3D12_RT_FORMAT_ARRAY, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_RENDER_TARGET_FORMATS> targets;
    Part<DXGI_SAMPLE_DESC, D3D12_PIPELINE_STATE_SUBOBJECT_TYPE_SAMPLE_DESC> samples;
};
#pragma warning(pop)

static void Draw12(const Job& job)
{
    ID3D12Device* device = nullptr;
    HRESULT created = D3D12CreateDevice(nullptr, D3D_FEATURE_LEVEL_11_0, IID_PPV_ARGS(&device));
    if (FAILED(created)) { printf("device none: D3D12CreateDevice returned %08lX\n", (unsigned long)created); return; }
    const bool mesh = !job.ms.empty();
    if (mesh)
    {
        // A mesh program runs only on a device with mesh shaders, which a program asks the device for.
        D3D12_FEATURE_DATA_D3D12_OPTIONS7 options = {};
        HRESULT asked = device->CheckFeatureSupport(D3D12_FEATURE_D3D12_OPTIONS7, &options, sizeof(options));
        if (FAILED(asked) || options.MeshShaderTier == D3D12_MESH_SHADER_TIER_NOT_SUPPORTED)
        {
            printf("device none: the Direct3D 12 device of this machine has no mesh shaders (MeshShaderTier)\n");
            return;
        }
    }
    printf("device 12\n");

    D3D12_COMMAND_QUEUE_DESC queueDesc = {};
    queueDesc.Type = D3D12_COMMAND_LIST_TYPE_DIRECT;
    ID3D12CommandQueue* queue = nullptr;
    ID3D12CommandAllocator* allocator = nullptr;
    ID3D12GraphicsCommandList* list = nullptr;
    ID3D12Fence* fence = nullptr;
    if (!Say("queue", device->CreateCommandQueue(&queueDesc, IID_PPV_ARGS(&queue)))) return;
    if (!Say("allocator", device->CreateCommandAllocator(D3D12_COMMAND_LIST_TYPE_DIRECT, IID_PPV_ARGS(&allocator)))) return;
    if (!Say("list", device->CreateCommandList(0, D3D12_COMMAND_LIST_TYPE_DIRECT, allocator, nullptr, IID_PPV_ARGS(&list)))) return;
    if (!Say("fence", device->CreateFence(0, D3D12_FENCE_FLAG_NONE, IID_PPV_ARGS(&fence)))) return;

    // The root signature, as a program makes it of the metadata: a constant buffer is a parameter of its own,
    // every texture a table of one descriptor, and every sampler a static sampler.
    std::vector<D3D12_DESCRIPTOR_RANGE> ranges(job.textures.size());
    std::vector<D3D12_ROOT_PARAMETER> parameters;
    for (const Buffer& each : job.buffers)
    {
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_CBV;
        parameter.Descriptor.ShaderRegister = each.slot;
        parameter.ShaderVisibility = D3D12_SHADER_VISIBILITY_ALL;
        parameters.push_back(parameter);
    }
    for (size_t index = 0; index < job.textures.size(); index++)
    {
        ranges[index].RangeType = D3D12_DESCRIPTOR_RANGE_TYPE_SRV;
        ranges[index].NumDescriptors = 1;
        ranges[index].BaseShaderRegister = job.textures[index].slot;
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_DESCRIPTOR_TABLE;
        parameter.DescriptorTable.NumDescriptorRanges = 1;
        parameter.DescriptorTable.pDescriptorRanges = &ranges[index];
        parameter.ShaderVisibility = D3D12_SHADER_VISIBILITY_ALL;
        parameters.push_back(parameter);
    }
    std::vector<D3D12_STATIC_SAMPLER_DESC> samplers;
    for (UINT slot : job.samplers)
    {
        D3D12_STATIC_SAMPLER_DESC sampler = {};
        sampler.Filter = D3D12_FILTER_MIN_MAG_MIP_POINT;
        sampler.AddressU = sampler.AddressV = sampler.AddressW = D3D12_TEXTURE_ADDRESS_MODE_CLAMP;
        sampler.ComparisonFunc = D3D12_COMPARISON_FUNC_NEVER; sampler.MaxLOD = D3D12_FLOAT32_MAX;
        sampler.ShaderRegister = slot;
        sampler.ShaderVisibility = D3D12_SHADER_VISIBILITY_ALL;
        samplers.push_back(sampler);
    }
    D3D12_ROOT_SIGNATURE_DESC rootDesc = {};
    rootDesc.NumParameters = (UINT)parameters.size(); rootDesc.pParameters = parameters.data();
    rootDesc.NumStaticSamplers = (UINT)samplers.size(); rootDesc.pStaticSamplers = samplers.data();
    rootDesc.Flags = D3D12_ROOT_SIGNATURE_FLAG_ALLOW_INPUT_ASSEMBLER_INPUT_LAYOUT;
    ID3DBlob* rootBlob = nullptr;
    ID3DBlob* rootError = nullptr;
    ID3D12RootSignature* root = nullptr;
    if (!Say("root-serialize", D3D12SerializeRootSignature(&rootDesc, D3D_ROOT_SIGNATURE_VERSION_1, &rootBlob, &rootError))) return;
    if (!Say("root", device->CreateRootSignature(0, rootBlob->GetBufferPointer(), rootBlob->GetBufferSize(), IID_PPV_ARGS(&root)))) return;

    std::vector<D3D12_INPUT_ELEMENT_DESC> elements;
    for (const Input& input : job.inputs)
    {
        D3D12_INPUT_ELEMENT_DESC element = { input.semantic.c_str(), input.index, FormatOf(input.components), 0, input.offset, D3D12_INPUT_CLASSIFICATION_PER_VERTEX_DATA, 0 };
        elements.push_back(element);
    }

    ID3D12PipelineState* pipeline = nullptr;
    if (mesh)
    {
        // A pipeline with a mesh program is described as a stream, which only a later device interface takes.
        MeshPipeline stream;
        stream.root.value = root;
        if (!job.as.empty()) stream.as.value = { job.as.data(), job.as.size() };
        stream.ms.value = { job.ms.data(), job.ms.size() };
        stream.ps.value = { job.ps.data(), job.ps.size() };
        stream.blend.value.RenderTarget[0].RenderTargetWriteMask = D3D12_COLOR_WRITE_ENABLE_ALL;
        stream.sampleMask.value = UINT_MAX;
        stream.rasterizer.value.FillMode = D3D12_FILL_MODE_SOLID;
        stream.rasterizer.value.CullMode = D3D12_CULL_MODE_NONE;
        stream.rasterizer.value.DepthClipEnable = TRUE;
        stream.topology.value = D3D12_PRIMITIVE_TOPOLOGY_TYPE_TRIANGLE;
        stream.targets.value.NumRenderTargets = 1;
        stream.targets.value.RTFormats[0] = DXGI_FORMAT_R8G8B8A8_UNORM;
        stream.samples.value.Count = 1;
        D3D12_PIPELINE_STATE_STREAM_DESC streamDesc = { sizeof(stream), &stream };
        ID3D12Device2* device2 = nullptr;
        if (!Say("device-2", device->QueryInterface(IID_PPV_ARGS(&device2)))) return;
        if (!Say("pipeline", device2->CreatePipelineState(&streamDesc, IID_PPV_ARGS(&pipeline)))) return;
    }

    // The pipeline is where Direct3D 12 takes the programs: it checks them against each other, against
    // the vertex layout and against the root signature.
    D3D12_GRAPHICS_PIPELINE_STATE_DESC pipelineDesc = {};
    pipelineDesc.pRootSignature = root;
    pipelineDesc.VS = { job.vs.data(), job.vs.size() };
    pipelineDesc.PS = { job.ps.data(), job.ps.size() };
    if (!job.gs.empty()) pipelineDesc.GS = { job.gs.data(), job.gs.size() };
    if (!job.hs.empty()) pipelineDesc.HS = { job.hs.data(), job.hs.size() };
    if (!job.ds.empty()) pipelineDesc.DS = { job.ds.data(), job.ds.size() };
    pipelineDesc.BlendState.RenderTarget[0].RenderTargetWriteMask = D3D12_COLOR_WRITE_ENABLE_ALL;
    pipelineDesc.SampleMask = UINT_MAX;
    pipelineDesc.RasterizerState.FillMode = D3D12_FILL_MODE_SOLID;
    pipelineDesc.RasterizerState.CullMode = D3D12_CULL_MODE_NONE;
    pipelineDesc.RasterizerState.DepthClipEnable = TRUE;
    pipelineDesc.InputLayout = { elements.data(), (UINT)elements.size() };
    pipelineDesc.PrimitiveTopologyType = job.patch == 0 ? D3D12_PRIMITIVE_TOPOLOGY_TYPE_TRIANGLE : D3D12_PRIMITIVE_TOPOLOGY_TYPE_PATCH;
    pipelineDesc.NumRenderTargets = 1;
    pipelineDesc.RTVFormats[0] = DXGI_FORMAT_R8G8B8A8_UNORM;
    pipelineDesc.SampleDesc.Count = 1;
    if (!mesh && !Say("pipeline", device->CreateGraphicsPipelineState(&pipelineDesc, IID_PPV_ARGS(&pipeline)))) return;

    // The target and its view.
    D3D12_HEAP_PROPERTIES defaultHeap = Heap(D3D12_HEAP_TYPE_DEFAULT);
    D3D12_RESOURCE_DESC targetDesc = TextureOf(Size, Size, D3D12_RESOURCE_FLAG_ALLOW_RENDER_TARGET);
    D3D12_CLEAR_VALUE clearValue = {};
    clearValue.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
    ID3D12Resource* target = nullptr;
    if (!Say("target", device->CreateCommittedResource(&defaultHeap, D3D12_HEAP_FLAG_NONE, &targetDesc, D3D12_RESOURCE_STATE_RENDER_TARGET, &clearValue, IID_PPV_ARGS(&target)))) return;
    D3D12_DESCRIPTOR_HEAP_DESC viewHeapDesc = {};
    viewHeapDesc.Type = D3D12_DESCRIPTOR_HEAP_TYPE_RTV; viewHeapDesc.NumDescriptors = 1;
    ID3D12DescriptorHeap* viewHeap = nullptr;
    if (!Say("target-view", device->CreateDescriptorHeap(&viewHeapDesc, IID_PPV_ARGS(&viewHeap)))) return;
    D3D12_CPU_DESCRIPTOR_HANDLE view = viewHeap->GetCPUDescriptorHandleForHeapStart();
    device->CreateRenderTargetView(target, nullptr, view);

    ID3D12Resource* vertices = mesh ? nullptr : Upload(device, "buffer", job.vertices.data(), job.vertices.size(), job.vertices.size());
    if (vertices == nullptr && !mesh) return;
    std::vector<ID3D12Resource*> constants;
    for (const Buffer& each : job.buffers)
    {
        // A constant buffer view is of a multiple of 256 bytes.
        ID3D12Resource* buffer = Upload(device, "constants", each.bytes.data(), each.bytes.size(), (each.bytes.size() + 255) / 256 * 256);
        if (buffer == nullptr) return;
        constants.push_back(buffer);
    }

    // The textures: each is written by way of an upload buffer, and has its descriptor in a heap the shaders see.
    ID3D12DescriptorHeap* textureHeap = nullptr;
    UINT descriptorSize = device->GetDescriptorHandleIncrementSize(D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV);
    if (!job.textures.empty())
    {
        D3D12_DESCRIPTOR_HEAP_DESC heapDesc = {};
        heapDesc.Type = D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV; heapDesc.NumDescriptors = (UINT)job.textures.size();
        heapDesc.Flags = D3D12_DESCRIPTOR_HEAP_FLAG_SHADER_VISIBLE;
        if (!Say("texture-heap", device->CreateDescriptorHeap(&heapDesc, IID_PPV_ARGS(&textureHeap)))) return;
    }
    for (size_t index = 0; index < job.textures.size(); index++)
    {
        const Texture& each = job.textures[index];
        D3D12_RESOURCE_DESC desc = TextureOf(each.width, each.height, D3D12_RESOURCE_FLAG_NONE);
        ID3D12Resource* texture = nullptr;
        if (!Say("texture", device->CreateCommittedResource(&defaultHeap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_COPY_DEST, nullptr, IID_PPV_ARGS(&texture)))) return;
        D3D12_PLACED_SUBRESOURCE_FOOTPRINT footprint = {};
        UINT64 total = 0;
        device->GetCopyableFootprints(&desc, 0, 1, 0, &footprint, nullptr, nullptr, &total);
        std::vector<BYTE> rows((size_t)total);
        for (UINT row = 0; row < each.height; row++) memcpy(rows.data() + (size_t)footprint.Offset + (size_t)row * footprint.Footprint.RowPitch, each.bytes.data() + (size_t)row * each.width * 4, (size_t)each.width * 4);
        ID3D12Resource* upload = Upload(device, "texture-upload", rows.data(), rows.size(), total);
        if (upload == nullptr) return;
        D3D12_TEXTURE_COPY_LOCATION to = {};
        to.pResource = texture; to.Type = D3D12_TEXTURE_COPY_TYPE_SUBRESOURCE_INDEX; to.SubresourceIndex = 0;
        D3D12_TEXTURE_COPY_LOCATION from = {};
        from.pResource = upload; from.Type = D3D12_TEXTURE_COPY_TYPE_PLACED_FOOTPRINT; from.PlacedFootprint = footprint;
        list->CopyTextureRegion(&to, 0, 0, 0, &from, nullptr);
        D3D12_RESOURCE_BARRIER shown = Transition(texture, D3D12_RESOURCE_STATE_COPY_DEST, D3D12_RESOURCE_STATE_PIXEL_SHADER_RESOURCE | D3D12_RESOURCE_STATE_NON_PIXEL_SHADER_RESOURCE);
        list->ResourceBarrier(1, &shown);
        D3D12_CPU_DESCRIPTOR_HANDLE place = textureHeap->GetCPUDescriptorHandleForHeapStart();
        place.ptr += index * descriptorSize;
        device->CreateShaderResourceView(texture, nullptr, place);
    }

    const FLOAT clear[4] = { 0, 0, 0, 0 };
    D3D12_VIEWPORT viewport = { 0, 0, (FLOAT)Size, (FLOAT)Size, 0, 1 };
    D3D12_RECT scissor = { 0, 0, (LONG)Size, (LONG)Size };
    D3D12_VERTEX_BUFFER_VIEW vertexView = { mesh ? 0 : vertices->GetGPUVirtualAddress(), (UINT)job.vertices.size(), job.stride };
    list->SetGraphicsRootSignature(root);
    list->SetPipelineState(pipeline);
    if (textureHeap != nullptr) list->SetDescriptorHeaps(1, &textureHeap);
    UINT parameter = 0;
    for (ID3D12Resource* buffer : constants) list->SetGraphicsRootConstantBufferView(parameter++, buffer->GetGPUVirtualAddress());
    for (size_t index = 0; index < job.textures.size(); index++)
    {
        D3D12_GPU_DESCRIPTOR_HANDLE place = textureHeap->GetGPUDescriptorHandleForHeapStart();
        place.ptr += index * descriptorSize;
        list->SetGraphicsRootDescriptorTable(parameter++, place);
    }
    list->RSSetViewports(1, &viewport);
    list->RSSetScissorRects(1, &scissor);
    list->OMSetRenderTargets(1, &view, FALSE, nullptr);
    list->ClearRenderTargetView(view, clear, 0, nullptr);
    if (mesh)
    {
        // No vertex is given: the groups of the amplification program run, or those of the mesh program where there is no other.
        ID3D12GraphicsCommandList6* list6 = nullptr;
        if (!Say("list-6", list->QueryInterface(IID_PPV_ARGS(&list6)))) return;
        list6->DispatchMesh(job.tasks[0], job.tasks[1], job.tasks[2]);
    }
    else
    {
        list->IASetPrimitiveTopology(job.patch == 0 ? D3D_PRIMITIVE_TOPOLOGY_TRIANGLELIST : (D3D_PRIMITIVE_TOPOLOGY)(D3D_PRIMITIVE_TOPOLOGY_1_CONTROL_POINT_PATCHLIST + job.patch - 1));
        list->IASetVertexBuffers(0, 1, &vertexView);
        list->DrawInstanced(job.count, 1, 0, 0);
    }

    // The target is copied into a buffer the processor reads.
    D3D12_PLACED_SUBRESOURCE_FOOTPRINT read = {};
    UINT64 readSize = 0;
    device->GetCopyableFootprints(&targetDesc, 0, 1, 0, &read, nullptr, nullptr, &readSize);
    D3D12_HEAP_PROPERTIES readHeap = Heap(D3D12_HEAP_TYPE_READBACK);
    D3D12_RESOURCE_DESC readDesc = BufferOf(readSize);
    ID3D12Resource* copy = nullptr;
    if (!Say("copy", device->CreateCommittedResource(&readHeap, D3D12_HEAP_FLAG_NONE, &readDesc, D3D12_RESOURCE_STATE_COPY_DEST, nullptr, IID_PPV_ARGS(&copy)))) return;
    D3D12_RESOURCE_BARRIER drawn = Transition(target, D3D12_RESOURCE_STATE_RENDER_TARGET, D3D12_RESOURCE_STATE_COPY_SOURCE);
    list->ResourceBarrier(1, &drawn);
    D3D12_TEXTURE_COPY_LOCATION to = {};
    to.pResource = copy; to.Type = D3D12_TEXTURE_COPY_TYPE_PLACED_FOOTPRINT; to.PlacedFootprint = read;
    D3D12_TEXTURE_COPY_LOCATION from = {};
    from.pResource = target; from.Type = D3D12_TEXTURE_COPY_TYPE_SUBRESOURCE_INDEX; from.SubresourceIndex = 0;
    list->CopyTextureRegion(&to, 0, 0, 0, &from, nullptr);

    if (!Say("draw", list->Close())) return;
    ID3D12CommandList* lists[] = { list };
    queue->ExecuteCommandLists(1, lists);
    HANDLE finished = CreateEventW(nullptr, FALSE, FALSE, nullptr);
    if (!Say("signal", queue->Signal(fence, 1))) return;
    if (!Say("wait", fence->SetEventOnCompletion(1, finished))) return;
    if (WaitForSingleObject(finished, 60000) != WAIT_OBJECT_0) { printf("failed: the device did not finish in a minute\n"); failed = true; return; }
    // A device that was removed while it drew says why here.
    if (!Say("device-after", device->GetDeviceRemovedReason())) return;

    if (job.wantsPixel)
    {
        void* memory = nullptr;
        D3D12_RANGE all = { 0, (SIZE_T)readSize };
        if (!Say("map", copy->Map(0, &all, &memory))) return;
        SayPixel(job, (const BYTE*)memory + read.Offset, read.Footprint.RowPitch);
        copy->Unmap(0, nullptr);
    }
}

// A texture on the device with the texels the job gives it, by way of an upload buffer.
static ID3D12Resource* Texture12(ID3D12Device* device, ID3D12GraphicsCommandList* list, const char* call, const D3D12_RESOURCE_DESC& desc, const BYTE* texels, UINT texel, D3D12_RESOURCE_STATES state)
{
    D3D12_HEAP_PROPERTIES heap = Heap(D3D12_HEAP_TYPE_DEFAULT);
    ID3D12Resource* texture = nullptr;
    if (!Say(call, device->CreateCommittedResource(&heap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_COPY_DEST, nullptr, IID_PPV_ARGS(&texture)))) return nullptr;
    D3D12_PLACED_SUBRESOURCE_FOOTPRINT footprint = {};
    UINT64 total = 0;
    device->GetCopyableFootprints(&desc, 0, 1, 0, &footprint, nullptr, nullptr, &total);
    std::vector<BYTE> rows((size_t)total);
    size_t width = (size_t)desc.Width * texel;
    for (UINT row = 0; row < desc.Height; row++) memcpy(rows.data() + (size_t)footprint.Offset + (size_t)row * footprint.Footprint.RowPitch, texels + row * width, width);
    ID3D12Resource* upload = Upload(device, "upload", rows.data(), rows.size(), total);
    if (upload == nullptr) return nullptr;
    D3D12_TEXTURE_COPY_LOCATION to = {};
    to.pResource = texture; to.Type = D3D12_TEXTURE_COPY_TYPE_SUBRESOURCE_INDEX; to.SubresourceIndex = 0;
    D3D12_TEXTURE_COPY_LOCATION from = {};
    from.pResource = upload; from.Type = D3D12_TEXTURE_COPY_TYPE_PLACED_FOOTPRINT; from.PlacedFootprint = footprint;
    list->CopyTextureRegion(&to, 0, 0, 0, &from, nullptr);
    D3D12_RESOURCE_BARRIER ready = Transition(texture, D3D12_RESOURCE_STATE_COPY_DEST, state);
    list->ResourceBarrier(1, &ready);
    return texture;
}

// A compute program: a root signature made of what the job names, the pipeline, one dispatch, and what it wrote.
// One acceleration structure, built by the command list: the device says how large it is, and a buffer of that size holds it.
static ID3D12Resource* Structure12(ID3D12Device5* device, ID3D12GraphicsCommandList4* list, const char* call, const D3D12_BUILD_RAYTRACING_ACCELERATION_STRUCTURE_INPUTS& inputs)
{
    D3D12_RAYTRACING_ACCELERATION_STRUCTURE_PREBUILD_INFO sizes = {};
    device->GetRaytracingAccelerationStructurePrebuildInfo(&inputs, &sizes);
    D3D12_HEAP_PROPERTIES heap = Heap(D3D12_HEAP_TYPE_DEFAULT);
    D3D12_RESOURCE_DESC desc = BufferOf(sizes.ResultDataMaxSizeInBytes);
    desc.Flags = D3D12_RESOURCE_FLAG_ALLOW_UNORDERED_ACCESS;
    ID3D12Resource* result = nullptr;
    ID3D12Resource* scratch = nullptr;
    if (!Say(call, device->CreateCommittedResource(&heap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_RAYTRACING_ACCELERATION_STRUCTURE, nullptr, IID_PPV_ARGS(&result)))) return nullptr;
    desc = BufferOf(sizes.ScratchDataSizeInBytes);
    desc.Flags = D3D12_RESOURCE_FLAG_ALLOW_UNORDERED_ACCESS;
    if (!Say("scratch", device->CreateCommittedResource(&heap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_UNORDERED_ACCESS, nullptr, IID_PPV_ARGS(&scratch)))) return nullptr;
    D3D12_BUILD_RAYTRACING_ACCELERATION_STRUCTURE_DESC build = {};
    build.Inputs = inputs;
    build.DestAccelerationStructureData = result->GetGPUVirtualAddress();
    build.ScratchAccelerationStructureData = scratch->GetGPUVirtualAddress();
    list->BuildRaytracingAccelerationStructure(&build, 0, nullptr);
    // What is built next reads this one.
    D3D12_RESOURCE_BARRIER built = {};
    built.Type = D3D12_RESOURCE_BARRIER_TYPE_UAV;
    built.UAV.pResource = result;
    list->ResourceBarrier(1, &built);
    return result;
}

// The scene of a job: a bottom-level structure for each number the geometries name, and the top-level structure of the instances.
// Null where it was not built; "none" says that the device traces no rays.
static ID3D12Resource* Scene12(ID3D12Device* device, ID3D12GraphicsCommandList* list, const Job& job, bool* none)
{
    ID3D12Device5* tracing = nullptr;
    D3D12_FEATURE_DATA_D3D12_OPTIONS5 options = {};
    if (FAILED(device->QueryInterface(IID_PPV_ARGS(&tracing))) || FAILED(device->CheckFeatureSupport(D3D12_FEATURE_D3D12_OPTIONS5, &options, sizeof(options)))
        || options.RaytracingTier < D3D12_RAYTRACING_TIER_1_1)
    {
        printf("device none: the Direct3D 12 device has no DirectX Raytracing 1.1 (its RaytracingTier is %d)\n", (int)options.RaytracingTier);
        *none = true;
        return nullptr;
    }
    ID3D12GraphicsCommandList4* builder = nullptr;
    if (!Say("list4", list->QueryInterface(IID_PPV_ARGS(&builder)))) return nullptr;

    UINT count = 0;
    for (const Geometry& each : job.geometries) count = each.structure + 1 > count ? each.structure + 1 : count;
    std::vector<ID3D12Resource*> bottoms(count);
    for (UINT structure = 0; structure < count; structure++)
    {
        std::vector<D3D12_RAYTRACING_GEOMETRY_DESC> descs;
        for (const Geometry& each : job.geometries)
        {
            if (each.structure != structure) continue;
            ID3D12Resource* data = Upload(device, "geometry", each.bytes.data(), each.bytes.size(), each.bytes.size());
            if (data == nullptr) return nullptr;
            D3D12_RAYTRACING_GEOMETRY_DESC desc = {};
            desc.Flags = each.opaque ? D3D12_RAYTRACING_GEOMETRY_FLAG_OPAQUE : D3D12_RAYTRACING_GEOMETRY_FLAG_NONE;
            if (each.boxes)
            {
                desc.Type = D3D12_RAYTRACING_GEOMETRY_TYPE_PROCEDURAL_PRIMITIVE_AABBS;
                desc.AABBs.AABBCount = each.bytes.size() / 24;
                desc.AABBs.AABBs.StartAddress = data->GetGPUVirtualAddress();
                desc.AABBs.AABBs.StrideInBytes = 24;
            }
            else
            {
                desc.Type = D3D12_RAYTRACING_GEOMETRY_TYPE_TRIANGLES;
                desc.Triangles.VertexFormat = DXGI_FORMAT_R32G32B32_FLOAT;
                desc.Triangles.VertexCount = (UINT)(each.bytes.size() / 12);
                desc.Triangles.VertexBuffer.StartAddress = data->GetGPUVirtualAddress();
                desc.Triangles.VertexBuffer.StrideInBytes = 12;
            }
            descs.push_back(desc);
        }
        D3D12_BUILD_RAYTRACING_ACCELERATION_STRUCTURE_INPUTS inputs = {};
        inputs.Type = D3D12_RAYTRACING_ACCELERATION_STRUCTURE_TYPE_BOTTOM_LEVEL;
        inputs.DescsLayout = D3D12_ELEMENTS_LAYOUT_ARRAY;
        inputs.NumDescs = (UINT)descs.size();
        inputs.pGeometryDescs = descs.data();
        bottoms[structure] = Structure12(tracing, builder, "bottom", inputs);
        if (bottoms[structure] == nullptr) return nullptr;
    }

    std::vector<D3D12_RAYTRACING_INSTANCE_DESC> instances;
    for (const Instance& each : job.instances)
    {
        if (each.structure >= count) { printf("failed: an instance names the structure %u, and the job has %u\n", each.structure, count); failed = true; return nullptr; }
        D3D12_RAYTRACING_INSTANCE_DESC desc = {};
        memcpy(desc.Transform, each.matrix, sizeof(desc.Transform));
        desc.InstanceID = each.id;
        desc.InstanceMask = each.mask;
        desc.InstanceContributionToHitGroupIndex = each.hitOffset;
        desc.AccelerationStructure = bottoms[each.structure]->GetGPUVirtualAddress();
        instances.push_back(desc);
    }
    size_t size = instances.size() * sizeof(D3D12_RAYTRACING_INSTANCE_DESC);
    ID3D12Resource* instanceData = Upload(device, "instances", (const BYTE*)instances.data(), size, size);
    if (instanceData == nullptr) return nullptr;
    D3D12_BUILD_RAYTRACING_ACCELERATION_STRUCTURE_INPUTS inputs = {};
    inputs.Type = D3D12_RAYTRACING_ACCELERATION_STRUCTURE_TYPE_TOP_LEVEL;
    inputs.DescsLayout = D3D12_ELEMENTS_LAYOUT_ARRAY;
    inputs.NumDescs = (UINT)instances.size();
    inputs.InstanceDescs = instanceData->GetGPUVirtualAddress();
    return Structure12(tracing, builder, "top", inputs);
}

static std::wstring Wide(const std::string& text)
{
    return std::wstring(text.begin(), text.end());
}

// The state object of a library of the stages of ray tracing, as a program makes it of the metadata: the library with
// everything it exports, each hit group with its functions, the sizes of what a ray carries and of what is known of a
// hit, the root signature every function reads its resources by, and how deep rays are traced.
static ID3D12StateObject* Tracing12(ID3D12Device5* device, const Job& job, ID3D12RootSignature* root)
{
    D3D12_DXIL_LIBRARY_DESC library = {};
    library.DXILLibrary.pShaderBytecode = job.library.data();
    library.DXILLibrary.BytecodeLength = job.library.size();

    // The names are read by the state object while it is made, so they stay where they are until then.
    std::vector<std::wstring> names;
    names.reserve(job.hitGroups.size() * 4);
    std::vector<D3D12_HIT_GROUP_DESC> groups(job.hitGroups.size());
    for (size_t index = 0; index < groups.size(); index++)
    {
        const HitGroup& each = job.hitGroups[index];
        auto named = [&](const std::string& name) -> LPCWSTR
        {
            if (name == "-") return nullptr;
            names.push_back(Wide(name));
            return names.back().c_str();
        };
        groups[index].HitGroupExport = named(each.name);
        groups[index].ClosestHitShaderImport = named(each.closest);
        groups[index].AnyHitShaderImport = named(each.any);
        groups[index].IntersectionShaderImport = named(each.intersection);
        // A hit group with an intersection function is for boxes, and one without for triangles.
        groups[index].Type = each.intersection == "-" ? D3D12_HIT_GROUP_TYPE_TRIANGLES : D3D12_HIT_GROUP_TYPE_PROCEDURAL_PRIMITIVE;
    }
    D3D12_RAYTRACING_SHADER_CONFIG sizes = {};
    sizes.MaxPayloadSizeInBytes = job.payload;
    sizes.MaxAttributeSizeInBytes = job.attributes;
    D3D12_GLOBAL_ROOT_SIGNATURE global = {};
    global.pGlobalRootSignature = root;
    D3D12_RAYTRACING_PIPELINE_CONFIG depth = {};
    depth.MaxTraceRecursionDepth = job.recursion;

    std::vector<D3D12_STATE_SUBOBJECT> parts;
    parts.push_back({ D3D12_STATE_SUBOBJECT_TYPE_DXIL_LIBRARY, &library });
    for (D3D12_HIT_GROUP_DESC& group : groups) parts.push_back({ D3D12_STATE_SUBOBJECT_TYPE_HIT_GROUP, &group });
    parts.push_back({ D3D12_STATE_SUBOBJECT_TYPE_RAYTRACING_SHADER_CONFIG, &sizes });
    parts.push_back({ D3D12_STATE_SUBOBJECT_TYPE_GLOBAL_ROOT_SIGNATURE, &global });
    parts.push_back({ D3D12_STATE_SUBOBJECT_TYPE_RAYTRACING_PIPELINE_CONFIG, &depth });
    D3D12_STATE_OBJECT_DESC desc = {};
    desc.Type = D3D12_STATE_OBJECT_TYPE_RAYTRACING_PIPELINE;
    desc.NumSubobjects = (UINT)parts.size();
    desc.pSubobjects = parts.data();
    ID3D12StateObject* state = nullptr;
    if (!Say("state-object", device->CreateStateObject(&desc, IID_PPV_ARGS(&state)))) return nullptr;
    return state;
}

// A shader table: the identifiers of the functions or hit groups of the names, one record after the other.
static ID3D12Resource* Table12(ID3D12Device* device, ID3D12StateObjectProperties* properties, const char* call, const std::vector<std::string>& names)
{
    std::vector<BYTE> records(names.size() * D3D12_SHADER_IDENTIFIER_SIZE_IN_BYTES);
    for (size_t index = 0; index < names.size(); index++)
    {
        const void* identifier = properties->GetShaderIdentifier(Wide(names[index]).c_str());
        if (identifier == nullptr) { printf("failed: the state object has no function or hit group '%s'\n", names[index].c_str()); failed = true; return nullptr; }
        memcpy(&records[index * D3D12_SHADER_IDENTIFIER_SIZE_IN_BYTES], identifier, D3D12_SHADER_IDENTIFIER_SIZE_IN_BYTES);
    }
    return Upload(device, call, records.data(), records.size(), records.size());
}

// A work graph as a program runs it: the state object, the name Direct3D knows the graph by, the memory the
// graph keeps its records in while it runs, and the list that runs it.
struct Graph12
{
    bool made = false;
#ifdef __ID3D12WorkGraphProperties_INTERFACE_DEFINED__
    ID3D12StateObject* state = nullptr;
    ID3D12WorkGraphProperties* properties = nullptr;
    ID3D12GraphicsCommandList10* list = nullptr;
    ID3D12Resource* memory = nullptr;
    UINT64 memorySize = 0;
    D3D12_PROGRAM_IDENTIFIER program = {};
    UINT index = 0;
#endif
};

// The state object of a library of nodes, as a program makes it of the metadata: the library with everything it
// exports, a work graph of every node the library has, and the root signature every node reads its resources by.
// Direct3D checks here that each node a node sends records to is there and is sent that record.
static bool MakeGraph12(ID3D12Device* device, ID3D12GraphicsCommandList* list, const Job& job, ID3D12RootSignature* root, Graph12* graph)
{
#ifndef __ID3D12WorkGraphProperties_INTERFACE_DEFINED__
    (void)device; (void)list; (void)job; (void)root; (void)graph;
    printf("device none: the Windows SDK this program was compiled with has no work graphs\n");
    return false;
#else
    ID3D12Device5* maker = nullptr;
    D3D12_FEATURE_DATA_D3D12_OPTIONS21 options = {};
    if (FAILED(device->QueryInterface(IID_PPV_ARGS(&maker))) || FAILED(device->CheckFeatureSupport(D3D12_FEATURE_D3D12_OPTIONS21, &options, sizeof(options)))
        || options.WorkGraphsTier < D3D12_WORK_GRAPHS_TIER_1_0)
    {
        printf("device none: the Direct3D 12 device has no work graphs (its WorkGraphsTier is %d)\n", (int)options.WorkGraphsTier);
        return false;
    }
    if (FAILED(list->QueryInterface(IID_PPV_ARGS(&graph->list))))
    {
        printf("device none: the Direct3D 12 of this Windows has no command list that runs a work graph\n");
        return false;
    }

    D3D12_DXIL_LIBRARY_DESC library = {};
    library.DXILLibrary.pShaderBytecode = job.library.data();
    library.DXILLibrary.BytecodeLength = job.library.size();
    std::wstring name = Wide(job.graph);
    D3D12_WORK_GRAPH_DESC work = {};
    work.ProgramName = name.c_str();
    work.Flags = D3D12_WORK_GRAPH_FLAG_INCLUDE_ALL_AVAILABLE_NODES;
    D3D12_GLOBAL_ROOT_SIGNATURE global = {};
    global.pGlobalRootSignature = root;

    D3D12_STATE_SUBOBJECT parts[3] = {};
    parts[0] = { D3D12_STATE_SUBOBJECT_TYPE_DXIL_LIBRARY, &library };
    parts[1] = { D3D12_STATE_SUBOBJECT_TYPE_WORK_GRAPH, &work };
    parts[2] = { D3D12_STATE_SUBOBJECT_TYPE_GLOBAL_ROOT_SIGNATURE, &global };
    D3D12_STATE_OBJECT_DESC desc = {};
    desc.Type = D3D12_STATE_OBJECT_TYPE_EXECUTABLE;
    desc.NumSubobjects = 3;
    desc.pSubobjects = parts;
    if (!Say("state-object", maker->CreateStateObject(&desc, IID_PPV_ARGS(&graph->state)))) return false;

    ID3D12StateObjectProperties1* named = nullptr;
    if (!Say("state-properties", graph->state->QueryInterface(IID_PPV_ARGS(&named)))) return false;
    if (!Say("graph-properties", graph->state->QueryInterface(IID_PPV_ARGS(&graph->properties)))) return false;
    graph->program = named->GetProgramIdentifier(name.c_str());
    graph->index = graph->properties->GetWorkGraphIndex(name.c_str());
    if (graph->index == (UINT)-1) { printf("failed: the state object has no work graph '%s'\n", job.graph.c_str()); failed = true; return false; }
    printf("nodes %u entries %u\n", graph->properties->GetNumNodes(graph->index), graph->properties->GetNumEntrypoints(graph->index));

    // The memory the graph keeps the records in that are on their way: Direct3D says how much, and the program gives it.
    D3D12_WORK_GRAPH_MEMORY_REQUIREMENTS needs = {};
    graph->properties->GetWorkGraphMemoryRequirements(graph->index, &needs);
    graph->memorySize = needs.MaxSizeInBytes;
    if (graph->memorySize > 0)
    {
        D3D12_HEAP_PROPERTIES heap = Heap(D3D12_HEAP_TYPE_DEFAULT);
        D3D12_RESOURCE_DESC memory = BufferOf(graph->memorySize);
        memory.Flags = D3D12_RESOURCE_FLAG_ALLOW_UNORDERED_ACCESS;
        if (!Say("graph-memory", device->CreateCommittedResource(&heap, D3D12_HEAP_FLAG_NONE, &memory, D3D12_RESOURCE_STATE_COMMON, nullptr, IID_PPV_ARGS(&graph->memory)))) return false;
    }
    graph->made = true;
    return true;
#endif
}

// Runs the graph: the program is set with its memory, and each "records" line of the job is one dispatch to the node it names.
static bool RunGraph12(const Job& job, Graph12* graph)
{
#ifndef __ID3D12WorkGraphProperties_INTERFACE_DEFINED__
    (void)job; (void)graph;
    return false;
#else
    D3D12_SET_PROGRAM_DESC set = {};
    set.Type = D3D12_PROGRAM_TYPE_WORK_GRAPH;
    set.WorkGraph.ProgramIdentifier = graph->program;
    set.WorkGraph.Flags = D3D12_SET_WORK_GRAPH_FLAG_INITIALIZE;
    if (graph->memory != nullptr)
    {
        set.WorkGraph.BackingMemory.StartAddress = graph->memory->GetGPUVirtualAddress();
        set.WorkGraph.BackingMemory.SizeInBytes = graph->memorySize;
    }
    graph->list->SetProgram(&set);
    for (const Records& each : job.records)
    {
        std::wstring node = Wide(each.node);
        D3D12_NODE_ID id = {};
        id.Name = node.c_str();
        UINT entry = graph->properties->GetEntrypointIndex(graph->index, id);
        if (entry == (UINT)-1) { printf("failed: the work graph starts at no node '%s'\n", each.node.c_str()); failed = true; return false; }
        UINT size = graph->properties->GetEntrypointRecordSizeInBytes(graph->index, entry);
        printf("entry %s record %u\n", each.node.c_str(), size);
        if (size != each.stride || each.stride == 0 || each.bytes.size() % each.stride != 0)
        {
            printf("failed: a record of the node '%s' has %u bytes, and the job gives records of %u\n", each.node.c_str(), size, each.stride);
            failed = true;
            return false;
        }
        D3D12_DISPATCH_GRAPH_DESC dispatch = {};
        dispatch.Mode = D3D12_DISPATCH_MODE_NODE_CPU_INPUT;
        dispatch.NodeCPUInput.EntrypointIndex = entry;
        dispatch.NodeCPUInput.NumRecords = (UINT)(each.bytes.size() / each.stride);
        dispatch.NodeCPUInput.pRecords = each.bytes.data();
        dispatch.NodeCPUInput.RecordStrideInBytes = each.stride;
        graph->list->DispatchGraph(&dispatch);
    }
    return true;
#endif
}

static void Compute12(const Job& job)
{
    ID3D12Device* device = nullptr;
    HRESULT created = D3D12CreateDevice(nullptr, D3D_FEATURE_LEVEL_11_0, IID_PPV_ARGS(&device));
    if (FAILED(created)) { printf("device none: D3D12CreateDevice returned %08lX\n", (unsigned long)created); return; }
    printf("device 12\n");

    D3D12_COMMAND_QUEUE_DESC queueDesc = {};
    queueDesc.Type = D3D12_COMMAND_LIST_TYPE_DIRECT;
    ID3D12CommandQueue* queue = nullptr;
    ID3D12CommandAllocator* allocator = nullptr;
    ID3D12GraphicsCommandList* list = nullptr;
    ID3D12Fence* fence = nullptr;
    if (!Say("queue", device->CreateCommandQueue(&queueDesc, IID_PPV_ARGS(&queue)))) return;
    if (!Say("allocator", device->CreateCommandAllocator(D3D12_COMMAND_LIST_TYPE_DIRECT, IID_PPV_ARGS(&allocator)))) return;
    if (!Say("list", device->CreateCommandList(0, D3D12_COMMAND_LIST_TYPE_DIRECT, allocator, nullptr, IID_PPV_ARGS(&list)))) return;
    if (!Say("fence", device->CreateFence(0, D3D12_FENCE_FLAG_NONE, IID_PPV_ARGS(&fence)))) return;

    // The root signature, as a program makes it of the metadata: a constant buffer and a buffer of elements are
    // each a parameter of their own, every texture is a table of one descriptor, and every sampler a static sampler.
    std::vector<D3D12_DESCRIPTOR_RANGE> ranges(job.textures.size() + job.images.size());
    std::vector<D3D12_ROOT_PARAMETER> parameters;
    for (const Buffer& each : job.buffers)
    {
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_CBV;
        parameter.Descriptor.ShaderRegister = each.slot;
        parameters.push_back(parameter);
    }
    for (size_t index = 0; index < ranges.size(); index++)
    {
        bool image = index >= job.textures.size();
        ranges[index].RangeType = image ? D3D12_DESCRIPTOR_RANGE_TYPE_UAV : D3D12_DESCRIPTOR_RANGE_TYPE_SRV;
        ranges[index].NumDescriptors = 1;
        ranges[index].BaseShaderRegister = image ? job.images[index - job.textures.size()].slot : job.textures[index].slot;
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_DESCRIPTOR_TABLE;
        parameter.DescriptorTable.NumDescriptorRanges = 1;
        parameter.DescriptorTable.pDescriptorRanges = &ranges[index];
        parameters.push_back(parameter);
    }
    for (const Elements& each : job.elements)
    {
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_SRV;
        parameter.Descriptor.ShaderRegister = each.slot;
        parameters.push_back(parameter);
    }
    for (const Written& each : job.written)
    {
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_UAV;
        parameter.Descriptor.ShaderRegister = each.slot;
        parameters.push_back(parameter);
    }
    // The scene rays are traced in is a parameter of its own too: a program gives the address of the top-level structure.
    for (UINT slot : job.scenes)
    {
        D3D12_ROOT_PARAMETER parameter = {};
        parameter.ParameterType = D3D12_ROOT_PARAMETER_TYPE_SRV;
        parameter.Descriptor.ShaderRegister = slot;
        parameters.push_back(parameter);
    }
    std::vector<D3D12_STATIC_SAMPLER_DESC> samplers;
    for (UINT slot : job.samplers)
    {
        D3D12_STATIC_SAMPLER_DESC sampler = {};
        sampler.Filter = D3D12_FILTER_MIN_MAG_MIP_POINT;
        sampler.AddressU = sampler.AddressV = sampler.AddressW = D3D12_TEXTURE_ADDRESS_MODE_CLAMP;
        sampler.ComparisonFunc = D3D12_COMPARISON_FUNC_NEVER; sampler.MaxLOD = D3D12_FLOAT32_MAX;
        sampler.ShaderRegister = slot;
        samplers.push_back(sampler);
    }
    D3D12_ROOT_SIGNATURE_DESC rootDesc = {};
    rootDesc.NumParameters = (UINT)parameters.size(); rootDesc.pParameters = parameters.data();
    rootDesc.NumStaticSamplers = (UINT)samplers.size(); rootDesc.pStaticSamplers = samplers.data();
    ID3DBlob* rootBlob = nullptr;
    ID3DBlob* rootError = nullptr;
    ID3D12RootSignature* root = nullptr;
    if (!Say("root-serialize", D3D12SerializeRootSignature(&rootDesc, D3D_ROOT_SIGNATURE_VERSION_1, &rootBlob, &rootError))) return;
    if (!Say("root", device->CreateRootSignature(0, rootBlob->GetBufferPointer(), rootBlob->GetBufferSize(), IID_PPV_ARGS(&root)))) return;

    ID3D12Resource* scene = nullptr;
    if (!job.scenes.empty())
    {
        bool none = false;
        scene = Scene12(device, list, job, &none);
        if (scene == nullptr) return;
    }

    // The pipeline is where Direct3D 12 takes the program and checks it against the root signature.
    ID3D12PipelineState* pipeline = nullptr;
    ID3D12StateObject* state = nullptr;
    ID3D12GraphicsCommandList4* tracer = nullptr;
    ID3D12Resource* tables[4] = {};
    Graph12 graph;
    if (!job.graph.empty())
    {
        // A library of nodes: the state object takes the place of the pipeline, and the graph runs for the records of the job.
        if (!MakeGraph12(device, list, job, root, &graph)) return;
    }
    else if (job.library.empty())
    {
        D3D12_COMPUTE_PIPELINE_STATE_DESC pipelineDesc = {};
        pipelineDesc.pRootSignature = root;
        pipelineDesc.CS = { job.cs.data(), job.cs.size() };
        if (!Say("pipeline", device->CreateComputePipelineState(&pipelineDesc, IID_PPV_ARGS(&pipeline)))) return;
    }
    else
    {
        // A library of the stages of ray tracing: the state object takes the place of the pipeline, and the tables say which
        // function runs for a ray that starts, misses, hits a geometry or calls.
        ID3D12Device5* tracing = nullptr;
        D3D12_FEATURE_DATA_D3D12_OPTIONS5 options = {};
        if (FAILED(device->QueryInterface(IID_PPV_ARGS(&tracing))) || FAILED(device->CheckFeatureSupport(D3D12_FEATURE_D3D12_OPTIONS5, &options, sizeof(options)))
            || options.RaytracingTier < D3D12_RAYTRACING_TIER_1_0)
        {
            printf("device none: the Direct3D 12 device has no DirectX Raytracing (its RaytracingTier is %d)\n", (int)options.RaytracingTier);
            return;
        }
        if (!Say("list4", list->QueryInterface(IID_PPV_ARGS(&tracer)))) return;
        state = Tracing12(tracing, job, root);
        if (state == nullptr) return;
        ID3D12StateObjectProperties* properties = nullptr;
        if (!Say("state-properties", state->QueryInterface(IID_PPV_ARGS(&properties)))) return;
        const std::vector<std::string> start = { job.raygen };
        const std::vector<std::string>* names[4] = { &start, &job.misses, &job.hits, &job.callables };
        const char* calls[4] = { "raygen-table", "miss-table", "hit-table", "callable-table" };
        for (int index = 0; index < 4; index++)
        {
            if (names[index]->empty()) continue;
            tables[index] = Table12(device, properties, calls[index], *names[index]);
            if (tables[index] == nullptr) return;
        }
    }

    std::vector<ID3D12Resource*> constants;
    for (const Buffer& each : job.buffers)
    {
        // A constant buffer view is of a multiple of 256 bytes.
        ID3D12Resource* buffer = Upload(device, "constants", each.bytes.data(), each.bytes.size(), (each.bytes.size() + 255) / 256 * 256);
        if (buffer == nullptr) return;
        constants.push_back(buffer);
    }

    // The textures, read and written, have their descriptors in one heap the program sees, in the order of the tables.
    ID3D12DescriptorHeap* heap = nullptr;
    UINT descriptorSize = device->GetDescriptorHandleIncrementSize(D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV);
    if (!ranges.empty())
    {
        D3D12_DESCRIPTOR_HEAP_DESC heapDesc = {};
        heapDesc.Type = D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV; heapDesc.NumDescriptors = (UINT)ranges.size();
        heapDesc.Flags = D3D12_DESCRIPTOR_HEAP_FLAG_SHADER_VISIBLE;
        if (!Say("texture-heap", device->CreateDescriptorHeap(&heapDesc, IID_PPV_ARGS(&heap)))) return;
    }
    for (size_t index = 0; index < job.textures.size(); index++)
    {
        const Texture& each = job.textures[index];
        ID3D12Resource* texture = Texture12(device, list, "texture", TextureOf(each.width, each.height, D3D12_RESOURCE_FLAG_NONE), each.bytes.data(), 4, D3D12_RESOURCE_STATE_NON_PIXEL_SHADER_RESOURCE);
        if (texture == nullptr) return;
        D3D12_CPU_DESCRIPTOR_HANDLE place = heap->GetCPUDescriptorHandleForHeapStart();
        place.ptr += index * descriptorSize;
        device->CreateShaderResourceView(texture, nullptr, place);
    }
    std::vector<ID3D12Resource*> images;
    for (size_t index = 0; index < job.images.size(); index++)
    {
        const Image& each = job.images[index];
        UINT texel = 0;
        DXGI_FORMAT format = FormatOf(each.format, &texel);
        ID3D12Resource* texture = Texture12(device, list, "image", TextureOf(each.width, each.height, D3D12_RESOURCE_FLAG_ALLOW_UNORDERED_ACCESS, format), each.bytes.data(), texel, D3D12_RESOURCE_STATE_UNORDERED_ACCESS);
        if (texture == nullptr) return;
        D3D12_CPU_DESCRIPTOR_HANDLE place = heap->GetCPUDescriptorHandleForHeapStart();
        place.ptr += (job.textures.size() + index) * descriptorSize;
        device->CreateUnorderedAccessView(texture, nullptr, nullptr, place);
        images.push_back(texture);
    }

    // A buffer that is read stays where the processor wrote it. One that is written lies on the device and starts with a copy.
    std::vector<ID3D12Resource*> elements;
    for (const Elements& each : job.elements)
    {
        ID3D12Resource* buffer = Upload(device, "elements", each.bytes.data(), each.bytes.size(), each.bytes.size());
        if (buffer == nullptr) return;
        elements.push_back(buffer);
    }
    D3D12_HEAP_PROPERTIES defaultHeap = Heap(D3D12_HEAP_TYPE_DEFAULT);
    std::vector<ID3D12Resource*> written;
    for (const Written& each : job.written)
    {
        D3D12_RESOURCE_DESC desc = BufferOf(each.bytes.size());
        desc.Flags = D3D12_RESOURCE_FLAG_ALLOW_UNORDERED_ACCESS;
        ID3D12Resource* buffer = nullptr;
        if (!Say("written", device->CreateCommittedResource(&defaultHeap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_COMMON, nullptr, IID_PPV_ARGS(&buffer)))) return;
        ID3D12Resource* upload = Upload(device, "upload", each.bytes.data(), each.bytes.size(), each.bytes.size());
        if (upload == nullptr) return;
        // A buffer in the common state takes a copy as it is, and is one a copy was made to from then on.
        list->CopyBufferRegion(buffer, 0, upload, 0, each.bytes.size());
        D3D12_RESOURCE_BARRIER ready = Transition(buffer, D3D12_RESOURCE_STATE_COPY_DEST, D3D12_RESOURCE_STATE_UNORDERED_ACCESS);
        list->ResourceBarrier(1, &ready);
        written.push_back(buffer);
    }

    list->SetComputeRootSignature(root);
    if (pipeline != nullptr) list->SetPipelineState(pipeline);
    if (heap != nullptr) list->SetDescriptorHeaps(1, &heap);
    UINT parameter = 0;
    for (ID3D12Resource* buffer : constants) list->SetComputeRootConstantBufferView(parameter++, buffer->GetGPUVirtualAddress());
    for (size_t index = 0; index < ranges.size(); index++)
    {
        D3D12_GPU_DESCRIPTOR_HANDLE place = heap->GetGPUDescriptorHandleForHeapStart();
        place.ptr += index * descriptorSize;
        list->SetComputeRootDescriptorTable(parameter++, place);
    }
    for (ID3D12Resource* buffer : elements) list->SetComputeRootShaderResourceView(parameter++, buffer->GetGPUVirtualAddress());
    for (ID3D12Resource* buffer : written) list->SetComputeRootUnorderedAccessView(parameter++, buffer->GetGPUVirtualAddress());
    for (size_t index = 0; index < job.scenes.size(); index++) list->SetComputeRootShaderResourceView(parameter++, scene->GetGPUVirtualAddress());
    if (graph.made)
    {
        if (!RunGraph12(job, &graph)) return;
    }
    else if (state == nullptr) list->Dispatch(job.groups[0], job.groups[1], job.groups[2]);
    else
    {
        const UINT64 record = D3D12_SHADER_IDENTIFIER_SIZE_IN_BYTES;
        D3D12_DISPATCH_RAYS_DESC rays = {};
        rays.RayGenerationShaderRecord.StartAddress = tables[0]->GetGPUVirtualAddress();
        rays.RayGenerationShaderRecord.SizeInBytes = record;
        if (tables[1] != nullptr) { rays.MissShaderTable.StartAddress = tables[1]->GetGPUVirtualAddress(); rays.MissShaderTable.SizeInBytes = record * job.misses.size(); rays.MissShaderTable.StrideInBytes = record; }
        if (tables[2] != nullptr) { rays.HitGroupTable.StartAddress = tables[2]->GetGPUVirtualAddress(); rays.HitGroupTable.SizeInBytes = record * job.hits.size(); rays.HitGroupTable.StrideInBytes = record; }
        if (tables[3] != nullptr) { rays.CallableShaderTable.StartAddress = tables[3]->GetGPUVirtualAddress(); rays.CallableShaderTable.SizeInBytes = record * job.callables.size(); rays.CallableShaderTable.StrideInBytes = record; }
        rays.Width = job.rays[0]; rays.Height = job.rays[1]; rays.Depth = job.rays[2];
        tracer->SetPipelineState1(state);
        tracer->DispatchRays(&rays);
    }

    // What was written is copied into buffers the processor reads.
    D3D12_HEAP_PROPERTIES readHeap = Heap(D3D12_HEAP_TYPE_READBACK);
    std::vector<ID3D12Resource*> copies;
    std::vector<D3D12_PLACED_SUBRESOURCE_FOOTPRINT> footprints(job.images.size());
    for (size_t index = 0; index < job.written.size(); index++)
    {
        UINT64 size = job.written[index].bytes.size();
        D3D12_RESOURCE_DESC desc = BufferOf(size);
        ID3D12Resource* copy = nullptr;
        if (!Say("copy", device->CreateCommittedResource(&readHeap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_COPY_DEST, nullptr, IID_PPV_ARGS(&copy)))) return;
        D3D12_RESOURCE_BARRIER done = Transition(written[index], D3D12_RESOURCE_STATE_UNORDERED_ACCESS, D3D12_RESOURCE_STATE_COPY_SOURCE);
        list->ResourceBarrier(1, &done);
        list->CopyBufferRegion(copy, 0, written[index], 0, size);
        copies.push_back(copy);
    }
    for (size_t index = 0; index < job.images.size(); index++)
    {
        D3D12_RESOURCE_DESC imageDesc = images[index]->GetDesc();
        UINT64 size = 0;
        device->GetCopyableFootprints(&imageDesc, 0, 1, 0, &footprints[index], nullptr, nullptr, &size);
        D3D12_RESOURCE_DESC desc = BufferOf(size);
        ID3D12Resource* copy = nullptr;
        if (!Say("copy", device->CreateCommittedResource(&readHeap, D3D12_HEAP_FLAG_NONE, &desc, D3D12_RESOURCE_STATE_COPY_DEST, nullptr, IID_PPV_ARGS(&copy)))) return;
        D3D12_RESOURCE_BARRIER done = Transition(images[index], D3D12_RESOURCE_STATE_UNORDERED_ACCESS, D3D12_RESOURCE_STATE_COPY_SOURCE);
        list->ResourceBarrier(1, &done);
        D3D12_TEXTURE_COPY_LOCATION to = {};
        to.pResource = copy; to.Type = D3D12_TEXTURE_COPY_TYPE_PLACED_FOOTPRINT; to.PlacedFootprint = footprints[index];
        D3D12_TEXTURE_COPY_LOCATION from = {};
        from.pResource = images[index]; from.Type = D3D12_TEXTURE_COPY_TYPE_SUBRESOURCE_INDEX; from.SubresourceIndex = 0;
        list->CopyTextureRegion(&to, 0, 0, 0, &from, nullptr);
        copies.push_back(copy);
    }

    if (!Say("dispatch", list->Close())) return;
    ID3D12CommandList* lists[] = { list };
    queue->ExecuteCommandLists(1, lists);
    HANDLE finished = CreateEventW(nullptr, FALSE, FALSE, nullptr);
    if (!Say("signal", queue->Signal(fence, 1))) return;
    if (!Say("wait", fence->SetEventOnCompletion(1, finished))) return;
    if (WaitForSingleObject(finished, 60000) != WAIT_OBJECT_0) { printf("failed: the device did not finish in a minute\n"); failed = true; return; }
    // A device that was removed while it ran says why here.
    if (!Say("device-after", device->GetDeviceRemovedReason())) return;

    for (size_t index = 0; index < copies.size(); index++)
    {
        void* memory = nullptr;
        if (!Say("map", copies[index]->Map(0, nullptr, &memory))) return;
        if (index < job.written.size()) SayBytes(job.written[index].id, (const BYTE*)memory, job.written[index].bytes.size());
        else
        {
            const D3D12_PLACED_SUBRESOURCE_FOOTPRINT& footprint = footprints[index - job.written.size()];
            SayTexels(job.images[index - job.written.size()], (const BYTE*)memory + footprint.Offset, footprint.Footprint.RowPitch);
        }
        copies[index]->Unmap(0, nullptr);
    }
}

int main(int argc, char** argv)
{
    if (argc != 2) { printf("failed: the program takes the file of a job\n"); return 2; }
    Job job = Read(argv[1]);
    if (!job.ms.empty() && job.api != "12") { printf("failed: a mesh program is for Direct3D 12, and the job names the API '%s'\n", job.api.c_str()); return 2; }
    else if (!job.cs.empty() && job.api == "11") Compute11(job);
    else if ((!job.cs.empty() || !job.library.empty()) && job.api == "12") Compute12(job);
    else if (job.api == "10" || job.api == "10.1") Draw10(job);
    else if (job.api == "11") Draw11(job);
    else if (job.api == "12") Draw12(job);
    else { printf("failed: the job names the API '%s'\n", job.api.c_str()); return 2; }
    if (!failed) printf("done\n");
    fflush(stdout);
    // The objects are given back by the end of the process.
    return 0;
}
