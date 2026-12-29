// A program of the tests of CS2X: it creates the shaders of a built .shader file on a real Vulkan device,
// draws a triangle list with them into an image and reads a pixel back. A job with a hull and a domain
// program draws a list of patches. The tests compile it with the
// Visual C++ of the machine and the headers and the loader library of the Vulkan SDK (ShaderDevices.cs of
// the tests).
//
// It reads a job, a text file with one step on each line, and prints what each call of Vulkan returned
// ("<call> <VkResult>", 0 for success), the pixel ("pixel <x> <y> <r> <g> <b> <a>") and "done":
//
//   api <major> <minor>                             the Vulkan the shader was built for: the instance asks for it
//   vs <entry point> <file>                         the vertex program (SPIR-V), as the .shader file has it
//   ps <entry point> <file>                         the pixel program
//   gs <entry point> <file>                         the geometry program, where the shader has one: the device is one
//                                                   with the feature geometryShader, which the program turns on
//   hs <entry point> <file>                         the hull program (a tessellation control shader), where the shader
//                                                   tessellates: the device is one with the feature tessellationShader
//   ds <entry point> <file>                         the domain program (a tessellation evaluation shader)
//   patch <control points>                          the vertices are a list of patches, each of so many control points
//   input <location> <components> <offset>          an element of the vertex stream, of 32-bit floats
//   vertices <stride> <count> <file>                the vertex buffer
//   buffer <set> <binding> <file>                   a uniform buffer, for every stage
//   texture <set> <binding> <width> <height> <file> a sampled image of R8G8B8A8
//   sampler <set> <binding>                         a sampler: nearest texel, clamped
//   pixel <x> <y>                                   the pixel of the target to print after the draw
//
// A file name is the rest of its line. The target is 64 by 64 pixels of R8G8B8A8.
//
// A job with a mesh program draws with it in place of a vertex program, on a device that has the extension
// VK_EXT_mesh_shader with the feature meshShader (and taskShader for an amplification program), which the
// program turns on, with the feature maintenance4 for a job for Vulkan 1.3 or later. It has no "vs", "input"
// and "vertices" lines:
//
//   ms <entry point> <file>                         the mesh program
//   as <entry point> <file>                         the amplification program (a task shader), where the shader has one
//   tasks <x> <y> <z>                               the groups to run in each direction: of the amplification program,
//                                                   or of the mesh program where there is no other
//
// A job with a compute program runs it in place of a draw and prints what the program wrote
// ("bytes <id> <hex digits>": the elements of a buffer one after the other, the texels of an image row by
// row), each under the number the job gave it:
//
//   cs <entry point> <file>                                        the compute program (SPIR-V)
//   elements <set> <binding> <file>                                a storage buffer that is read
//   written <id> <set> <binding> <file>                            a storage buffer that is written, with what it holds before
//   image <id> <set> <binding> <width> <height> <format> <file>    a storage image, with what it holds before:
//                                                                  r32f, r32i, r32ui, rgba32f or rgba8
//   dispatch <x> <y> <z>                                           the groups to run in each direction
//
// "buffer", "texture" and "sampler" are for the compute program as they are for a draw.
//
// A job of a compute program may have a scene that rays are traced in. The program builds it, on a device
// with the extensions VK_KHR_acceleration_structure and VK_KHR_ray_query and their features, which it turns
// on with bufferDeviceAddress (it prints "device none: ..." where no device has them):
//
//   geometry <structure> triangles|boxes <opaque> <file>   one geometry of a bottom-level structure, which are counted from 0:
//                                                          a file of 32-bit floats, nine for a triangle (its three corners)
//                                                          and six for a box (its least corner and its greatest); opaque is 0 or 1
//   instance <structure> <id> <mask> <12 numbers>          an instance of a structure in the scene, in the order of the lines: the number
//                                                          the program gives it, its mask, and its matrix, three rows of four
//   scene <set> <binding>                                  the scene: the top-level structure
//
// A job with the stages of ray tracing runs its ray generation function in place of a compute program, on a
// device with the extension VK_KHR_ray_tracing_pipeline and its feature, which the program turns on. It makes
// the pipeline and the shader binding tables of the lines below, in the order of the lines, and prints what
// was written as for a compute program. "buffer", "elements", "written" and "scene" are as above, and an
// "instance" line may end with one more number, which is added to the place of its hit groups in the table
// (0 without it):
//
//   stage raygen|miss|closest|any|intersection|callable <name> <entry point> <file>
//                                                          a function of a stage: the name the lines below call it by, and its
//                                                          program (SPIR-V) with the entry point (several may name one file)
//   queries                                                the programs name ray queries too (dxc writes that into every program of
//                                                          ray tracing that names a scene), so the device has VK_KHR_ray_query
//   raygen <name>                                          the ray generation function that runs
//   miss <name>                                            a miss function: the lines are the miss table, from index 0
//   hitgroup <name> <closest hit> <any hit> <intersection> a hit group and its functions, "-" for one it has none of
//   hit <name>                                             a record of the hit table, from 0: the hit group of that name
//   callable <name>                                        a callable function: the lines are the callable table, from index 0
//   recursion <depth>                                      how deep rays are traced from the functions of rays
//   rays <width> <height> <depth>                          the grid of the runs of the ray generation function
//
// Where the machine has the validation layer of the SDK, the program turns it on and prints every message
// of it as "validation <text>": a shader whose interface is not what the program was told (a binding of
// another type, a location the vertex stream does not have) draws on most drivers all the same, and the
// layer is what says so.
#include <vulkan/vulkan.h>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <fstream>
#include <sstream>
#include <string>
#include <vector>

static const uint32_t Size = 64;

struct Input { uint32_t location, components, offset; };
struct Buffer { uint32_t set, binding; std::vector<unsigned char> bytes; };
struct Texture { uint32_t set, binding, width, height; std::vector<unsigned char> bytes; };
struct Sampler { uint32_t set, binding; };
struct Elements { uint32_t set, binding; std::vector<unsigned char> bytes; };
struct Written { uint32_t id, set, binding; std::vector<unsigned char> bytes; };
struct StorageImage { uint32_t id, set, binding, width, height; std::string format; std::vector<unsigned char> bytes; };
struct Geometry { uint32_t structure; bool boxes, opaque; std::vector<unsigned char> bytes; };
struct Instance { uint32_t structure, id, mask; float matrix[12]; uint32_t hitOffset; };
struct Stage { std::string kind, name, entry, file; std::vector<unsigned char> code; };
struct HitGroup { std::string name, closest, any, intersection; };
struct Scene { uint32_t set, binding; };

struct Job
{
    uint32_t major = 1, minor = 0;
    std::string vsEntry, psEntry, csEntry, gsEntry, hsEntry, dsEntry, msEntry, asEntry;
    std::vector<unsigned char> hs, ds, ms, as;
    uint32_t tasks[3] = { 1, 1, 1 };
    uint32_t patch = 0;
    std::vector<unsigned char> vs, ps, gs, vertices, cs;
    std::vector<Elements> elements;
    std::vector<Written> written;
    std::vector<StorageImage> images;
    uint32_t groups[3] = { 1, 1, 1 };
    std::vector<Geometry> geometries;
    std::vector<Instance> instances;
    std::vector<Scene> scenes;
    std::vector<Stage> stages;
    bool queries = false;
    std::string raygen;
    std::vector<std::string> misses, hits, callables;
    std::vector<HitGroup> hitGroups;
    uint32_t recursion = 1;
    uint32_t rays[3] = { 1, 1, 1 };
    uint32_t stride = 0, count = 0;
    std::vector<Input> inputs;
    std::vector<Buffer> buffers;
    std::vector<Texture> textures;
    std::vector<Sampler> samplers;
    bool wantsPixel = false;
    uint32_t pixelX = 0, pixelY = 0;
};

static bool failed = false;

static bool Say(const char* call, VkResult result)
{
    printf("%s %d\n", call, (int)result);
    if (result != VK_SUCCESS) failed = true;
    return result == VK_SUCCESS;
}

static std::vector<unsigned char> Bytes(const std::string& file)
{
    std::ifstream stream(file, std::ios::binary);
    if (!stream) { printf("failed: cannot read %s\n", file.c_str()); exit(2); }
    return std::vector<unsigned char>((std::istreambuf_iterator<char>(stream)), std::istreambuf_iterator<char>());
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
        if (word == "api") line >> job.major >> job.minor;
        else if (word == "vs") { line >> job.vsEntry; job.vs = Bytes(Rest(line)); }
        else if (word == "ps") { line >> job.psEntry; job.ps = Bytes(Rest(line)); }
        else if (word == "gs") { line >> job.gsEntry; job.gs = Bytes(Rest(line)); }
        else if (word == "hs") { line >> job.hsEntry; job.hs = Bytes(Rest(line)); }
        else if (word == "ds") { line >> job.dsEntry; job.ds = Bytes(Rest(line)); }
        else if (word == "patch") line >> job.patch;
        else if (word == "ms") { line >> job.msEntry; job.ms = Bytes(Rest(line)); }
        else if (word == "as") { line >> job.asEntry; job.as = Bytes(Rest(line)); }
        else if (word == "tasks") line >> job.tasks[0] >> job.tasks[1] >> job.tasks[2];
        else if (word == "input") { Input input; line >> input.location >> input.components >> input.offset; job.inputs.push_back(input); }
        else if (word == "vertices") { line >> job.stride >> job.count; job.vertices = Bytes(Rest(line)); }
        else if (word == "buffer") { Buffer buffer; line >> buffer.set >> buffer.binding; buffer.bytes = Bytes(Rest(line)); job.buffers.push_back(buffer); }
        else if (word == "texture") { Texture texture; line >> texture.set >> texture.binding >> texture.width >> texture.height; texture.bytes = Bytes(Rest(line)); job.textures.push_back(texture); }
        else if (word == "sampler") { Sampler sampler; line >> sampler.set >> sampler.binding; job.samplers.push_back(sampler); }
        else if (word == "pixel") { line >> job.pixelX >> job.pixelY; job.wantsPixel = true; }
        else if (word == "cs") { line >> job.csEntry; job.cs = Bytes(Rest(line)); }
        else if (word == "elements") { Elements each; line >> each.set >> each.binding; each.bytes = Bytes(Rest(line)); job.elements.push_back(each); }
        else if (word == "written") { Written each; line >> each.id >> each.set >> each.binding; each.bytes = Bytes(Rest(line)); job.written.push_back(each); }
        else if (word == "image") { StorageImage each; line >> each.id >> each.set >> each.binding >> each.width >> each.height >> each.format; each.bytes = Bytes(Rest(line)); job.images.push_back(each); }
        else if (word == "dispatch") line >> job.groups[0] >> job.groups[1] >> job.groups[2];
        else if (word == "geometry") { Geometry each; std::string kind; uint32_t opaque = 0; line >> each.structure >> kind >> opaque; each.boxes = kind == "boxes"; each.opaque = opaque != 0; each.bytes = Bytes(Rest(line)); job.geometries.push_back(each); }
        else if (word == "instance") { Instance each; line >> each.structure >> each.id >> each.mask; for (float& cell : each.matrix) line >> cell; each.hitOffset = 0; line >> each.hitOffset; job.instances.push_back(each); }
        else if (word == "stage") { Stage each; line >> each.kind >> each.name >> each.entry; each.file = Rest(line); each.code = Bytes(each.file); job.stages.push_back(each); }
        else if (word == "queries") job.queries = true;
        else if (word == "raygen") line >> job.raygen;
        else if (word == "miss") { std::string name; line >> name; job.misses.push_back(name); }
        else if (word == "hitgroup") { HitGroup each; line >> each.name >> each.closest >> each.any >> each.intersection; job.hitGroups.push_back(each); }
        else if (word == "hit") { std::string name; line >> name; job.hits.push_back(name); }
        else if (word == "callable") { std::string name; line >> name; job.callables.push_back(name); }
        else if (word == "recursion") line >> job.recursion;
        else if (word == "rays") line >> job.rays[0] >> job.rays[1] >> job.rays[2];
        else if (word == "scene") { Scene each; line >> each.set >> each.binding; job.scenes.push_back(each); }
        else { printf("failed: the job has the line '%s'\n", text.c_str()); exit(2); }
    }
    return job;
}

static VkFormat FormatOf(uint32_t components)
{
    switch (components)
    {
        case 1: return VK_FORMAT_R32_SFLOAT;
        case 2: return VK_FORMAT_R32G32_SFLOAT;
        case 3: return VK_FORMAT_R32G32B32_SFLOAT;
        default: return VK_FORMAT_R32G32B32A32_SFLOAT;
    }
}

// The format of an image that is written, and the bytes of one texel of it.
static VkFormat FormatOf(const std::string& name, uint32_t* texel)
{
    *texel = name == "rgba32f" ? 16 : 4;
    if (name == "r32f") return VK_FORMAT_R32_SFLOAT;
    if (name == "r32i") return VK_FORMAT_R32_SINT;
    if (name == "r32ui") return VK_FORMAT_R32_UINT;
    if (name == "rgba32f") return VK_FORMAT_R32G32B32A32_SFLOAT;
    if (name == "rgba8") return VK_FORMAT_R8G8B8A8_UNORM;
    printf("failed: the job has the format '%s'\n", name.c_str());
    exit(2);
}

static void SayBytes(uint32_t id, const unsigned char* bytes, size_t size)
{
    printf("bytes %u ", id);
    for (size_t index = 0; index < size; index++) printf("%02X", bytes[index]);
    printf("\n");
}

static VKAPI_ATTR VkBool32 VKAPI_CALL Validation(VkDebugUtilsMessageSeverityFlagBitsEXT severity, VkDebugUtilsMessageTypeFlagsEXT, const VkDebugUtilsMessengerCallbackDataEXT* data, void*)
{
    if ((severity & (VK_DEBUG_UTILS_MESSAGE_SEVERITY_WARNING_BIT_EXT | VK_DEBUG_UTILS_MESSAGE_SEVERITY_ERROR_BIT_EXT)) != 0)
    {
        // One line for each message.
        std::string text = data->pMessage != nullptr ? data->pMessage : "";
        for (char& each : text) if (each == '\n' || each == '\r') each = ' ';
        printf("validation %s\n", text.c_str());
    }
    return VK_FALSE;
}

static VkPhysicalDevice physical = VK_NULL_HANDLE;
static VkDevice device = VK_NULL_HANDLE;

// Memory of a kind the resource can lie in, with the properties asked for.
static VkDeviceMemory Memory(const char* call, const VkMemoryRequirements& needs, VkMemoryPropertyFlags properties)
{
    VkPhysicalDeviceMemoryProperties memory;
    vkGetPhysicalDeviceMemoryProperties(physical, &memory);
    for (uint32_t index = 0; index < memory.memoryTypeCount; index++)
    {
        if ((needs.memoryTypeBits & (1u << index)) == 0 || (memory.memoryTypes[index].propertyFlags & properties) != properties) continue;
        VkMemoryAllocateInfo info = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO };
        info.allocationSize = needs.size;
        info.memoryTypeIndex = index;
        VkDeviceMemory allocated = VK_NULL_HANDLE;
        if (!Say(call, vkAllocateMemory(device, &info, nullptr, &allocated))) return VK_NULL_HANDLE;
        return allocated;
    }
    printf("failed: the device has no memory of the kind %s needs\n", call);
    failed = true;
    return VK_NULL_HANDLE;
}

// A buffer the processor reads and writes, with the bytes in it.
static VkBuffer HostBuffer(const char* call, VkBufferUsageFlags usage, const unsigned char* bytes, size_t size, VkDeviceSize room, VkDeviceMemory* memoryOut)
{
    VkBufferCreateInfo info = { VK_STRUCTURE_TYPE_BUFFER_CREATE_INFO };
    info.size = room; info.usage = usage; info.sharingMode = VK_SHARING_MODE_EXCLUSIVE;
    VkBuffer buffer = VK_NULL_HANDLE;
    if (!Say(call, vkCreateBuffer(device, &info, nullptr, &buffer))) return VK_NULL_HANDLE;
    VkMemoryRequirements needs;
    vkGetBufferMemoryRequirements(device, buffer, &needs);
    VkDeviceMemory memory = Memory(call, needs, VK_MEMORY_PROPERTY_HOST_VISIBLE_BIT | VK_MEMORY_PROPERTY_HOST_COHERENT_BIT);
    if (memory == VK_NULL_HANDLE) return VK_NULL_HANDLE;
    if (!Say(call, vkBindBufferMemory(device, buffer, memory, 0))) return VK_NULL_HANDLE;
    void* mapped = nullptr;
    if (!Say(call, vkMapMemory(device, memory, 0, room, 0, &mapped))) return VK_NULL_HANDLE;
    memset(mapped, 0, (size_t)room);
    if (bytes != nullptr) memcpy(mapped, bytes, size);
    vkUnmapMemory(device, memory);
    *memoryOut = memory;
    return buffer;
}

static VkImage Image(const char* call, uint32_t width, uint32_t height, VkImageUsageFlags usage, VkImageView* view, VkFormat format = VK_FORMAT_R8G8B8A8_UNORM)
{
    VkImageCreateInfo info = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO };
    info.imageType = VK_IMAGE_TYPE_2D; info.format = format;
    info.extent = { width, height, 1 }; info.mipLevels = 1; info.arrayLayers = 1;
    info.samples = VK_SAMPLE_COUNT_1_BIT; info.tiling = VK_IMAGE_TILING_OPTIMAL; info.usage = usage;
    info.sharingMode = VK_SHARING_MODE_EXCLUSIVE; info.initialLayout = VK_IMAGE_LAYOUT_UNDEFINED;
    VkImage image = VK_NULL_HANDLE;
    if (!Say(call, vkCreateImage(device, &info, nullptr, &image))) return VK_NULL_HANDLE;
    VkMemoryRequirements needs;
    vkGetImageMemoryRequirements(device, image, &needs);
    VkDeviceMemory memory = Memory(call, needs, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT);
    if (memory == VK_NULL_HANDLE) return VK_NULL_HANDLE;
    if (!Say(call, vkBindImageMemory(device, image, memory, 0))) return VK_NULL_HANDLE;
    VkImageViewCreateInfo viewInfo = { VK_STRUCTURE_TYPE_IMAGE_VIEW_CREATE_INFO };
    viewInfo.image = image; viewInfo.viewType = VK_IMAGE_VIEW_TYPE_2D; viewInfo.format = format;
    viewInfo.subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 1, 0, 1 };
    if (!Say(call, vkCreateImageView(device, &viewInfo, nullptr, view))) return VK_NULL_HANDLE;
    return image;
}

static void Layout(VkCommandBuffer commands, VkImage image, VkImageLayout from, VkImageLayout to, VkAccessFlags before, VkAccessFlags after, VkPipelineStageFlags source, VkPipelineStageFlags destination)
{
    VkImageMemoryBarrier barrier = { VK_STRUCTURE_TYPE_IMAGE_MEMORY_BARRIER };
    barrier.srcAccessMask = before; barrier.dstAccessMask = after;
    barrier.oldLayout = from; barrier.newLayout = to;
    barrier.srcQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED; barrier.dstQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED;
    barrier.image = image;
    barrier.subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 1, 0, 1 };
    vkCmdPipelineBarrier(commands, source, destination, 0, 0, nullptr, 0, nullptr, 1, &barrier);
}

// The instance, the device and its queue. False where the machine gave none ("device none: ...") or a call failed.
static bool Open(const Job& job, uint32_t& family, VkQueue& queue)
{
    // The instance, with the validation layer where the machine has it.
    uint32_t layerCount = 0;
    vkEnumerateInstanceLayerProperties(&layerCount, nullptr);
    std::vector<VkLayerProperties> layers(layerCount);
    vkEnumerateInstanceLayerProperties(&layerCount, layers.data());
    bool validation = false;
    for (const VkLayerProperties& layer : layers) if (strcmp(layer.layerName, "VK_LAYER_KHRONOS_validation") == 0) validation = true;
    const char* layerNames[] = { "VK_LAYER_KHRONOS_validation" };
    const char* extensionNames[] = { VK_EXT_DEBUG_UTILS_EXTENSION_NAME };

    VkApplicationInfo application = { VK_STRUCTURE_TYPE_APPLICATION_INFO };
    application.pApplicationName = "CS2X shader test";
    application.apiVersion = VK_MAKE_VERSION(job.major, job.minor, 0);
    VkDebugUtilsMessengerCreateInfoEXT messenger = { VK_STRUCTURE_TYPE_DEBUG_UTILS_MESSENGER_CREATE_INFO_EXT };
    messenger.messageSeverity = VK_DEBUG_UTILS_MESSAGE_SEVERITY_WARNING_BIT_EXT | VK_DEBUG_UTILS_MESSAGE_SEVERITY_ERROR_BIT_EXT;
    // Only what the layer says about the calls: the general messages are those of the loader about the machine
    // (the file of a layer of another program that is no longer there).
    messenger.messageType = VK_DEBUG_UTILS_MESSAGE_TYPE_VALIDATION_BIT_EXT;
    messenger.pfnUserCallback = Validation;
    VkInstanceCreateInfo instanceInfo = { VK_STRUCTURE_TYPE_INSTANCE_CREATE_INFO };
    instanceInfo.pApplicationInfo = &application;
    if (validation)
    {
        instanceInfo.enabledLayerCount = 1; instanceInfo.ppEnabledLayerNames = layerNames;
        instanceInfo.enabledExtensionCount = 1; instanceInfo.ppEnabledExtensionNames = extensionNames;
        instanceInfo.pNext = &messenger;
    }
    VkInstance instance = VK_NULL_HANDLE;
    VkResult made = vkCreateInstance(&instanceInfo, nullptr, &instance);
    if (made != VK_SUCCESS) { printf("device none: vkCreateInstance returned %d for Vulkan %u.%u\n", (int)made, job.major, job.minor); return false; }
    printf("layer %s\n", validation ? "validation" : "none");
    if (validation)
    {
        auto create = (PFN_vkCreateDebugUtilsMessengerEXT)vkGetInstanceProcAddr(instance, "vkCreateDebugUtilsMessengerEXT");
        VkDebugUtilsMessengerEXT handle = VK_NULL_HANDLE;
        if (create != nullptr) create(instance, &messenger, nullptr, &handle);
    }

    // The first device with a queue that draws (and computes, for a compute program), of the Vulkan the shader was built for or a later one.
    uint32_t deviceCount = 0;
    vkEnumeratePhysicalDevices(instance, &deviceCount, nullptr);
    std::vector<VkPhysicalDevice> devices(deviceCount);
    vkEnumeratePhysicalDevices(instance, &deviceCount, devices.data());
    std::string seen;
    for (VkPhysicalDevice each : devices)
    {
        VkPhysicalDeviceProperties properties;
        vkGetPhysicalDeviceProperties(each, &properties);
        seen += std::string(seen.empty() ? "" : ", ") + properties.deviceName + " with Vulkan " + std::to_string(VK_VERSION_MAJOR(properties.apiVersion)) + "." + std::to_string(VK_VERSION_MINOR(properties.apiVersion));
        if (properties.apiVersion < VK_MAKE_VERSION(job.major, job.minor, 0)) continue;
        if (!job.gs.empty() || !job.hs.empty())
        {
            // A geometry program, and a hull and a domain program, run only on a device with the feature for them.
            VkPhysicalDeviceFeatures has;
            vkGetPhysicalDeviceFeatures(each, &has);
            if (!job.gs.empty() && !has.geometryShader) { seen += " without the feature geometryShader"; continue; }
            if (!job.hs.empty() && !has.tessellationShader) { seen += " without the feature tessellationShader"; continue; }
        }
        if (!job.ms.empty())
        {
            // A mesh program runs only on a device with the extension for it and its features.
            uint32_t extensionCount = 0;
            vkEnumerateDeviceExtensionProperties(each, nullptr, &extensionCount, nullptr);
            std::vector<VkExtensionProperties> extensions(extensionCount);
            vkEnumerateDeviceExtensionProperties(each, nullptr, &extensionCount, extensions.data());
            bool named = false;
            for (const VkExtensionProperties& extension : extensions) if (strcmp(extension.extensionName, VK_EXT_MESH_SHADER_EXTENSION_NAME) == 0) named = true;
            if (!named) { seen += " without the extension VK_EXT_mesh_shader"; continue; }
            VkPhysicalDeviceMeshShaderFeaturesEXT has = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_MESH_SHADER_FEATURES_EXT };
            VkPhysicalDeviceFeatures2 asked = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_FEATURES_2 };
            asked.pNext = &has;
            vkGetPhysicalDeviceFeatures2(each, &asked);
            if (!has.meshShader || (!job.as.empty() && !has.taskShader)) { seen += " without the feature meshShader or taskShader"; continue; }
        }
        if (!job.scenes.empty())
        {
            // Rays are traced only on a device with the extensions for it and their features.
            uint32_t extensionCount = 0;
            vkEnumerateDeviceExtensionProperties(each, nullptr, &extensionCount, nullptr);
            std::vector<VkExtensionProperties> extensions(extensionCount);
            vkEnumerateDeviceExtensionProperties(each, nullptr, &extensionCount, extensions.data());
            bool structures = false, queries = false, deferred = false, pipelines = false;
            for (const VkExtensionProperties& extension : extensions)
            {
                if (strcmp(extension.extensionName, VK_KHR_ACCELERATION_STRUCTURE_EXTENSION_NAME) == 0) structures = true;
                if (strcmp(extension.extensionName, VK_KHR_RAY_QUERY_EXTENSION_NAME) == 0) queries = true;
                if (strcmp(extension.extensionName, VK_KHR_DEFERRED_HOST_OPERATIONS_EXTENSION_NAME) == 0) deferred = true;
                if (strcmp(extension.extensionName, VK_KHR_RAY_TRACING_PIPELINE_EXTENSION_NAME) == 0) pipelines = true;
            }
            // A compute program traces with ray queries; the stages of ray tracing are a pipeline, and need ray queries only where their programs name them.
            const bool wantsQueries = job.stages.empty() || job.queries;
            const bool wantsPipelines = !job.stages.empty();
            if (!structures || !deferred || (wantsQueries && !queries) || (wantsPipelines && !pipelines) || properties.apiVersion < VK_MAKE_VERSION(1, 2, 0))
            {
                seen += wantsPipelines ? " without the extensions VK_KHR_acceleration_structure and VK_KHR_ray_tracing_pipeline" : " without the extensions VK_KHR_acceleration_structure and VK_KHR_ray_query";
                continue;
            }
            VkPhysicalDeviceBufferDeviceAddressFeatures hasAddresses = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_BUFFER_DEVICE_ADDRESS_FEATURES };
            VkPhysicalDeviceRayQueryFeaturesKHR hasQueries = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_RAY_QUERY_FEATURES_KHR };
            VkPhysicalDeviceRayTracingPipelineFeaturesKHR hasPipelines = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_RAY_TRACING_PIPELINE_FEATURES_KHR };
            VkPhysicalDeviceAccelerationStructureFeaturesKHR hasStructures = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_ACCELERATION_STRUCTURE_FEATURES_KHR };
            // A device is asked only about the extensions it names.
            void* chain = &hasAddresses;
            if (queries) { hasQueries.pNext = chain; chain = &hasQueries; }
            if (pipelines) { hasPipelines.pNext = chain; chain = &hasPipelines; }
            hasStructures.pNext = chain;
            VkPhysicalDeviceFeatures2 asked = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_FEATURES_2 };
            asked.pNext = &hasStructures;
            vkGetPhysicalDeviceFeatures2(each, &asked);
            if (!hasStructures.accelerationStructure || !hasAddresses.bufferDeviceAddress || (wantsQueries && !hasQueries.rayQuery) || (wantsPipelines && !hasPipelines.rayTracingPipeline))
            {
                seen += wantsPipelines ? " without the feature accelerationStructure, rayTracingPipeline or bufferDeviceAddress" : " without the feature accelerationStructure, rayQuery or bufferDeviceAddress";
                continue;
            }
        }
        const VkQueueFlags needed = job.cs.empty() && job.stages.empty() ? (VkQueueFlags)VK_QUEUE_GRAPHICS_BIT : (VkQueueFlags)(VK_QUEUE_GRAPHICS_BIT | VK_QUEUE_COMPUTE_BIT);
        uint32_t familyCount = 0;
        vkGetPhysicalDeviceQueueFamilyProperties(each, &familyCount, nullptr);
        std::vector<VkQueueFamilyProperties> families(familyCount);
        vkGetPhysicalDeviceQueueFamilyProperties(each, &familyCount, families.data());
        for (uint32_t index = 0; index < familyCount && physical == VK_NULL_HANDLE; index++)
        {
            if ((families[index].queueFlags & needed) == needed) { physical = each; family = index; }
        }
        if (physical != VK_NULL_HANDLE)
        {
            printf("device %s, Vulkan %u.%u\n", properties.deviceName, VK_VERSION_MAJOR(properties.apiVersion), VK_VERSION_MINOR(properties.apiVersion));
            break;
        }
    }
    if (physical == VK_NULL_HANDLE)
    {
        printf("device none: no device of this machine has Vulkan %u.%u%s (%s)\n", job.major, job.minor,
            !job.stages.empty() ? " and the stages of ray tracing (VK_KHR_ray_tracing_pipeline)" : !job.scenes.empty() ? " and ray queries (VK_KHR_ray_query)" : !job.ms.empty() ? " and mesh shaders (VK_EXT_mesh_shader)" : job.hs.empty() ? (job.gs.empty() ? "" : " and the feature geometryShader") : " and the feature tessellationShader",
            seen.empty() ? "it has no Vulkan device" : seen.c_str());
        return false;
    }

    float priority = 1;
    VkDeviceQueueCreateInfo queueInfo = { VK_STRUCTURE_TYPE_DEVICE_QUEUE_CREATE_INFO };
    queueInfo.queueFamilyIndex = family; queueInfo.queueCount = 1; queueInfo.pQueuePriorities = &priority;
    VkDeviceCreateInfo deviceInfo = { VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO };
    deviceInfo.queueCreateInfoCount = 1; deviceInfo.pQueueCreateInfos = &queueInfo;
    // The features a program asks the device for are what the shader says it needs, and no other.
    VkPhysicalDeviceFeatures features = {};
    features.geometryShader = job.gs.empty() ? VK_FALSE : VK_TRUE;
    features.tessellationShader = job.hs.empty() ? VK_FALSE : VK_TRUE;
    deviceInfo.pEnabledFeatures = &features;
    // A mesh program: the extension, and its features in the chain of what the device is made with.
    const char* meshExtension[] = { VK_EXT_MESH_SHADER_EXTENSION_NAME };
    VkPhysicalDeviceMeshShaderFeaturesEXT meshFeatures = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_MESH_SHADER_FEATURES_EXT };
    meshFeatures.meshShader = VK_TRUE;
    meshFeatures.taskShader = job.as.empty() ? VK_FALSE : VK_TRUE;
    // glslc names the threads of a group of a mesh and a task program by constants (LocalSizeId) in the SPIR-V it writes for
    // Vulkan 1.3 and later, which a device takes with the feature maintenance4: every device of Vulkan 1.3 has it, and a program turns it on.
    VkPhysicalDeviceVulkan13Features later = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_3_FEATURES };
    later.maintenance4 = VK_TRUE;
    if (!job.ms.empty())
    {
        deviceInfo.enabledExtensionCount = 1; deviceInfo.ppEnabledExtensionNames = meshExtension;
        deviceInfo.pNext = &meshFeatures;
        if (job.major > 1 || job.minor >= 3) meshFeatures.pNext = &later;
    }
    // A scene rays are traced in: the extensions, and their features in the chain, with the addresses of buffers the structures are built from.
    // The stages of ray tracing: the extension of the pipeline and its feature, and ray queries only where the programs name them.
    std::vector<const char*> rayExtensions = { VK_KHR_ACCELERATION_STRUCTURE_EXTENSION_NAME, VK_KHR_DEFERRED_HOST_OPERATIONS_EXTENSION_NAME };
    VkPhysicalDeviceBufferDeviceAddressFeatures addresses = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_BUFFER_DEVICE_ADDRESS_FEATURES };
    addresses.bufferDeviceAddress = VK_TRUE;
    VkPhysicalDeviceRayQueryFeaturesKHR queries = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_RAY_QUERY_FEATURES_KHR };
    queries.rayQuery = VK_TRUE;
    VkPhysicalDeviceRayTracingPipelineFeaturesKHR pipelines = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_RAY_TRACING_PIPELINE_FEATURES_KHR };
    pipelines.rayTracingPipeline = VK_TRUE;
    VkPhysicalDeviceAccelerationStructureFeaturesKHR structures = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_ACCELERATION_STRUCTURE_FEATURES_KHR };
    structures.accelerationStructure = VK_TRUE;
    if (!job.scenes.empty())
    {
        void* chain = &addresses;
        if (job.stages.empty() || job.queries) { rayExtensions.push_back(VK_KHR_RAY_QUERY_EXTENSION_NAME); queries.pNext = chain; chain = &queries; }
        if (!job.stages.empty()) { rayExtensions.push_back(VK_KHR_RAY_TRACING_PIPELINE_EXTENSION_NAME); pipelines.pNext = chain; chain = &pipelines; }
        structures.pNext = chain;
        deviceInfo.enabledExtensionCount = (uint32_t)rayExtensions.size(); deviceInfo.ppEnabledExtensionNames = rayExtensions.data();
        deviceInfo.pNext = &structures;
    }
    if (!Say("device-create", vkCreateDevice(physical, &deviceInfo, nullptr, &device))) return false;
    vkGetDeviceQueue(device, family, 0, &queue);
    return true;
}

static void Draw(const Job& job)
{
    uint32_t family = 0;
    VkQueue queue = VK_NULL_HANDLE;
    if (!Open(job, family, queue)) return;

    // The target, its render pass and its framebuffer.
    VkImageView targetView = VK_NULL_HANDLE;
    VkImage target = Image("target", Size, Size, VK_IMAGE_USAGE_COLOR_ATTACHMENT_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT, &targetView);
    if (target == VK_NULL_HANDLE) return;
    VkAttachmentDescription attachment = {};
    attachment.format = VK_FORMAT_R8G8B8A8_UNORM; attachment.samples = VK_SAMPLE_COUNT_1_BIT;
    attachment.loadOp = VK_ATTACHMENT_LOAD_OP_CLEAR; attachment.storeOp = VK_ATTACHMENT_STORE_OP_STORE;
    attachment.stencilLoadOp = VK_ATTACHMENT_LOAD_OP_DONT_CARE; attachment.stencilStoreOp = VK_ATTACHMENT_STORE_OP_DONT_CARE;
    attachment.initialLayout = VK_IMAGE_LAYOUT_UNDEFINED; attachment.finalLayout = VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL;
    VkAttachmentReference color = { 0, VK_IMAGE_LAYOUT_COLOR_ATTACHMENT_OPTIMAL };
    VkSubpassDescription subpass = {};
    subpass.pipelineBindPoint = VK_PIPELINE_BIND_POINT_GRAPHICS; subpass.colorAttachmentCount = 1; subpass.pColorAttachments = &color;
    VkRenderPassCreateInfo passInfo = { VK_STRUCTURE_TYPE_RENDER_PASS_CREATE_INFO };
    passInfo.attachmentCount = 1; passInfo.pAttachments = &attachment; passInfo.subpassCount = 1; passInfo.pSubpasses = &subpass;
    VkRenderPass pass = VK_NULL_HANDLE;
    if (!Say("pass", vkCreateRenderPass(device, &passInfo, nullptr, &pass))) return;
    VkFramebufferCreateInfo framebufferInfo = { VK_STRUCTURE_TYPE_FRAMEBUFFER_CREATE_INFO };
    framebufferInfo.renderPass = pass; framebufferInfo.attachmentCount = 1; framebufferInfo.pAttachments = &targetView;
    framebufferInfo.width = Size; framebufferInfo.height = Size; framebufferInfo.layers = 1;
    VkFramebuffer framebuffer = VK_NULL_HANDLE;
    if (!Say("framebuffer", vkCreateFramebuffer(device, &framebufferInfo, nullptr, &framebuffer))) return;

    // The two programs.
    VkShaderModuleCreateInfo vsInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    vsInfo.codeSize = job.vs.size(); vsInfo.pCode = (const uint32_t*)job.vs.data();
    VkShaderModuleCreateInfo psInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    psInfo.codeSize = job.ps.size(); psInfo.pCode = (const uint32_t*)job.ps.data();
    VkShaderModuleCreateInfo gsInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    gsInfo.codeSize = job.gs.size(); gsInfo.pCode = (const uint32_t*)job.gs.data();
    VkShaderModuleCreateInfo hsInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    hsInfo.codeSize = job.hs.size(); hsInfo.pCode = (const uint32_t*)job.hs.data();
    VkShaderModuleCreateInfo dsInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    dsInfo.codeSize = job.ds.size(); dsInfo.pCode = (const uint32_t*)job.ds.data();
    const bool mesh = !job.ms.empty();
    VkShaderModuleCreateInfo msInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    msInfo.codeSize = job.ms.size(); msInfo.pCode = (const uint32_t*)job.ms.data();
    VkShaderModuleCreateInfo asInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
    asInfo.codeSize = job.as.size(); asInfo.pCode = (const uint32_t*)job.as.data();
    VkShaderModule vs = VK_NULL_HANDLE, ps = VK_NULL_HANDLE, gs = VK_NULL_HANDLE, hs = VK_NULL_HANDLE, ds = VK_NULL_HANDLE, ms = VK_NULL_HANDLE, as = VK_NULL_HANDLE;
    if (mesh) Say("ms", vkCreateShaderModule(device, &msInfo, nullptr, &ms));
    else Say("vs", vkCreateShaderModule(device, &vsInfo, nullptr, &vs));
    if (!job.as.empty()) Say("as", vkCreateShaderModule(device, &asInfo, nullptr, &as));
    Say("ps", vkCreateShaderModule(device, &psInfo, nullptr, &ps));
    if (!job.gs.empty()) Say("gs", vkCreateShaderModule(device, &gsInfo, nullptr, &gs));
    if (!job.hs.empty()) Say("hs", vkCreateShaderModule(device, &hsInfo, nullptr, &hs));
    if (!job.ds.empty()) Say("ds", vkCreateShaderModule(device, &dsInfo, nullptr, &ds));
    if (failed) return;

    // The descriptor sets, as a program makes them of the metadata: every buffer, texture and sampler by its set and binding.
    uint32_t setCount = 0;
    for (const Buffer& each : job.buffers) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Texture& each : job.textures) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Sampler& each : job.samplers) if (each.set + 1 > setCount) setCount = each.set + 1;
    std::vector<std::vector<VkDescriptorSetLayoutBinding>> bindings(setCount);
    const VkShaderStageFlags both = mesh
        ? (VkShaderStageFlags)(VK_SHADER_STAGE_MESH_BIT_EXT | VK_SHADER_STAGE_FRAGMENT_BIT | (job.as.empty() ? 0 : VK_SHADER_STAGE_TASK_BIT_EXT))
        : (VkShaderStageFlags)(VK_SHADER_STAGE_VERTEX_BIT | VK_SHADER_STAGE_FRAGMENT_BIT | (job.gs.empty() ? 0 : VK_SHADER_STAGE_GEOMETRY_BIT)
            | (job.hs.empty() ? 0 : VK_SHADER_STAGE_TESSELLATION_CONTROL_BIT | VK_SHADER_STAGE_TESSELLATION_EVALUATION_BIT));
    for (const Buffer& each : job.buffers) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, both, nullptr });
    for (const Texture& each : job.textures) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, 1, both, nullptr });
    for (const Sampler& each : job.samplers) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_SAMPLER, 1, both, nullptr });
    std::vector<VkDescriptorSetLayout> setLayouts(setCount);
    for (uint32_t set = 0; set < setCount; set++)
    {
        VkDescriptorSetLayoutCreateInfo info = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO };
        info.bindingCount = (uint32_t)bindings[set].size(); info.pBindings = bindings[set].data();
        if (!Say("set-layout", vkCreateDescriptorSetLayout(device, &info, nullptr, &setLayouts[set]))) return;
    }
    VkPipelineLayoutCreateInfo layoutInfo = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO };
    layoutInfo.setLayoutCount = setCount; layoutInfo.pSetLayouts = setLayouts.data();
    VkPipelineLayout layout = VK_NULL_HANDLE;
    if (!Say("layout", vkCreatePipelineLayout(device, &layoutInfo, nullptr, &layout))) return;

    // The pipeline is where Vulkan takes the programs with the vertex stream and the layout.
    VkPipelineShaderStageCreateInfo stages[5] = {};
    uint32_t stageCount = 2;
    stages[0].sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; stages[0].stage = VK_SHADER_STAGE_VERTEX_BIT; stages[0].module = vs; stages[0].pName = job.vsEntry.c_str();
    if (mesh)
    {
        // The mesh program stands in place of the vertex program, and the amplification program runs before it.
        stages[0].stage = VK_SHADER_STAGE_MESH_BIT_EXT; stages[0].module = ms; stages[0].pName = job.msEntry.c_str();
        if (!job.as.empty())
        {
            VkPipelineShaderStageCreateInfo& task = stages[stageCount++];
            task.sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; task.stage = VK_SHADER_STAGE_TASK_BIT_EXT; task.module = as; task.pName = job.asEntry.c_str();
        }
    }
    stages[1].sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; stages[1].stage = VK_SHADER_STAGE_FRAGMENT_BIT; stages[1].module = ps; stages[1].pName = job.psEntry.c_str();
    if (!job.gs.empty())
    {
        VkPipelineShaderStageCreateInfo& stage = stages[stageCount++];
        stage.sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; stage.stage = VK_SHADER_STAGE_GEOMETRY_BIT; stage.module = gs; stage.pName = job.gsEntry.c_str();
    }
    if (!job.hs.empty())
    {
        VkPipelineShaderStageCreateInfo& control = stages[stageCount++];
        control.sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; control.stage = VK_SHADER_STAGE_TESSELLATION_CONTROL_BIT; control.module = hs; control.pName = job.hsEntry.c_str();
        VkPipelineShaderStageCreateInfo& evaluation = stages[stageCount++];
        evaluation.sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO; evaluation.stage = VK_SHADER_STAGE_TESSELLATION_EVALUATION_BIT; evaluation.module = ds; evaluation.pName = job.dsEntry.c_str();
    }
    VkVertexInputBindingDescription stream = { 0, job.stride, VK_VERTEX_INPUT_RATE_VERTEX };
    std::vector<VkVertexInputAttributeDescription> attributes;
    for (const Input& input : job.inputs) attributes.push_back({ input.location, 0, FormatOf(input.components), input.offset });
    VkPipelineVertexInputStateCreateInfo vertexInput = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO };
    vertexInput.vertexBindingDescriptionCount = 1; vertexInput.pVertexBindingDescriptions = &stream;
    vertexInput.vertexAttributeDescriptionCount = (uint32_t)attributes.size(); vertexInput.pVertexAttributeDescriptions = attributes.data();
    VkPipelineInputAssemblyStateCreateInfo assembly = { VK_STRUCTURE_TYPE_PIPELINE_INPUT_ASSEMBLY_STATE_CREATE_INFO };
    assembly.topology = job.patch == 0 ? VK_PRIMITIVE_TOPOLOGY_TRIANGLE_LIST : VK_PRIMITIVE_TOPOLOGY_PATCH_LIST;
    // A hull program reads patches, and the pipeline says how many control points one has. The origin of the
    // domain is the one Vulkan has by itself, the upper left.
    VkPipelineTessellationStateCreateInfo tessellation = { VK_STRUCTURE_TYPE_PIPELINE_TESSELLATION_STATE_CREATE_INFO };
    tessellation.patchControlPoints = job.patch;
    VkViewport viewport = { 0, 0, (float)Size, (float)Size, 0, 1 };
    VkRect2D scissor = { { 0, 0 }, { Size, Size } };
    VkPipelineViewportStateCreateInfo viewportState = { VK_STRUCTURE_TYPE_PIPELINE_VIEWPORT_STATE_CREATE_INFO };
    viewportState.viewportCount = 1; viewportState.pViewports = &viewport; viewportState.scissorCount = 1; viewportState.pScissors = &scissor;
    VkPipelineRasterizationStateCreateInfo raster = { VK_STRUCTURE_TYPE_PIPELINE_RASTERIZATION_STATE_CREATE_INFO };
    raster.polygonMode = VK_POLYGON_MODE_FILL; raster.cullMode = VK_CULL_MODE_NONE; raster.frontFace = VK_FRONT_FACE_CLOCKWISE; raster.lineWidth = 1;
    VkPipelineMultisampleStateCreateInfo multisample = { VK_STRUCTURE_TYPE_PIPELINE_MULTISAMPLE_STATE_CREATE_INFO };
    multisample.rasterizationSamples = VK_SAMPLE_COUNT_1_BIT;
    VkPipelineColorBlendAttachmentState blendAttachment = {};
    blendAttachment.colorWriteMask = VK_COLOR_COMPONENT_R_BIT | VK_COLOR_COMPONENT_G_BIT | VK_COLOR_COMPONENT_B_BIT | VK_COLOR_COMPONENT_A_BIT;
    VkPipelineColorBlendStateCreateInfo blend = { VK_STRUCTURE_TYPE_PIPELINE_COLOR_BLEND_STATE_CREATE_INFO };
    blend.attachmentCount = 1; blend.pAttachments = &blendAttachment;
    VkGraphicsPipelineCreateInfo pipelineInfo = { VK_STRUCTURE_TYPE_GRAPHICS_PIPELINE_CREATE_INFO };
    pipelineInfo.stageCount = stageCount; pipelineInfo.pStages = stages;
    if (job.patch != 0) pipelineInfo.pTessellationState = &tessellation;
    // A pipeline with a mesh program has no vertex stream and nothing that puts vertices together.
    if (!mesh) { pipelineInfo.pVertexInputState = &vertexInput; pipelineInfo.pInputAssemblyState = &assembly; }
    pipelineInfo.pViewportState = &viewportState; pipelineInfo.pRasterizationState = &raster;
    pipelineInfo.pMultisampleState = &multisample; pipelineInfo.pColorBlendState = &blend;
    pipelineInfo.layout = layout; pipelineInfo.renderPass = pass; pipelineInfo.subpass = 0;
    VkPipeline pipeline = VK_NULL_HANDLE;
    if (!Say("pipeline", vkCreateGraphicsPipelines(device, VK_NULL_HANDLE, 1, &pipelineInfo, nullptr, &pipeline))) return;

    // What the draw reads.
    VkDeviceMemory unused = VK_NULL_HANDLE;
    VkBuffer vertices = mesh ? VK_NULL_HANDLE : HostBuffer("buffer", VK_BUFFER_USAGE_VERTEX_BUFFER_BIT, job.vertices.data(), job.vertices.size(), job.vertices.size(), &unused);
    if (vertices == VK_NULL_HANDLE && !mesh) return;
    std::vector<VkBuffer> constants;
    for (const Buffer& each : job.buffers)
    {
        VkBuffer buffer = HostBuffer("constants", VK_BUFFER_USAGE_UNIFORM_BUFFER_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (buffer == VK_NULL_HANDLE) return;
        constants.push_back(buffer);
    }
    std::vector<VkImage> images;
    std::vector<VkImageView> imageViews;
    std::vector<VkBuffer> uploads;
    for (const Texture& each : job.textures)
    {
        VkImageView view = VK_NULL_HANDLE;
        VkImage image = Image("texture", each.width, each.height, VK_IMAGE_USAGE_SAMPLED_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT, &view);
        if (image == VK_NULL_HANDLE) return;
        VkBuffer upload = HostBuffer("texture-upload", VK_BUFFER_USAGE_TRANSFER_SRC_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (upload == VK_NULL_HANDLE) return;
        images.push_back(image); imageViews.push_back(view); uploads.push_back(upload);
    }
    std::vector<VkSampler> samplers;
    for (size_t index = 0; index < job.samplers.size(); index++)
    {
        VkSamplerCreateInfo info = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO };
        info.magFilter = VK_FILTER_NEAREST; info.minFilter = VK_FILTER_NEAREST; info.mipmapMode = VK_SAMPLER_MIPMAP_MODE_NEAREST;
        info.addressModeU = info.addressModeV = info.addressModeW = VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
        info.maxLod = VK_LOD_CLAMP_NONE;
        VkSampler sampler = VK_NULL_HANDLE;
        if (!Say("sampler", vkCreateSampler(device, &info, nullptr, &sampler))) return;
        samplers.push_back(sampler);
    }

    std::vector<VkDescriptorSet> sets(setCount);
    if (setCount > 0)
    {
        std::vector<VkDescriptorPoolSize> sizes;
        if (!job.buffers.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, (uint32_t)job.buffers.size() });
        if (!job.textures.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, (uint32_t)job.textures.size() });
        if (!job.samplers.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_SAMPLER, (uint32_t)job.samplers.size() });
        VkDescriptorPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO };
        poolInfo.maxSets = setCount; poolInfo.poolSizeCount = (uint32_t)sizes.size(); poolInfo.pPoolSizes = sizes.data();
        VkDescriptorPool pool = VK_NULL_HANDLE;
        if (!Say("pool", vkCreateDescriptorPool(device, &poolInfo, nullptr, &pool))) return;
        VkDescriptorSetAllocateInfo allocate = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_ALLOCATE_INFO };
        allocate.descriptorPool = pool; allocate.descriptorSetCount = setCount; allocate.pSetLayouts = setLayouts.data();
        if (!Say("sets", vkAllocateDescriptorSets(device, &allocate, sets.data()))) return;

        for (size_t index = 0; index < job.buffers.size(); index++)
        {
            VkDescriptorBufferInfo info = { constants[index], 0, VK_WHOLE_SIZE };
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.dstSet = sets[job.buffers[index].set]; write.dstBinding = job.buffers[index].binding;
            write.descriptorCount = 1; write.descriptorType = VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER; write.pBufferInfo = &info;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        }
        for (size_t index = 0; index < job.textures.size(); index++)
        {
            VkDescriptorImageInfo info = { VK_NULL_HANDLE, imageViews[index], VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL };
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.dstSet = sets[job.textures[index].set]; write.dstBinding = job.textures[index].binding;
            write.descriptorCount = 1; write.descriptorType = VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE; write.pImageInfo = &info;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        }
        for (size_t index = 0; index < job.samplers.size(); index++)
        {
            VkDescriptorImageInfo info = { samplers[index], VK_NULL_HANDLE, VK_IMAGE_LAYOUT_UNDEFINED };
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.dstSet = sets[job.samplers[index].set]; write.dstBinding = job.samplers[index].binding;
            write.descriptorCount = 1; write.descriptorType = VK_DESCRIPTOR_TYPE_SAMPLER; write.pImageInfo = &info;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        }
    }

    // The buffer the target is copied into.
    VkDeviceMemory readMemory = VK_NULL_HANDLE;
    VkBuffer read = HostBuffer("copy", VK_BUFFER_USAGE_TRANSFER_DST_BIT, nullptr, 0, (VkDeviceSize)Size * Size * 4, &readMemory);
    if (read == VK_NULL_HANDLE) return;

    VkCommandPoolCreateInfo commandPoolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO };
    commandPoolInfo.queueFamilyIndex = family;
    VkCommandPool commandPool = VK_NULL_HANDLE;
    if (!Say("commands", vkCreateCommandPool(device, &commandPoolInfo, nullptr, &commandPool))) return;
    VkCommandBufferAllocateInfo commandInfo = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO };
    commandInfo.commandPool = commandPool; commandInfo.level = VK_COMMAND_BUFFER_LEVEL_PRIMARY; commandInfo.commandBufferCount = 1;
    VkCommandBuffer commands = VK_NULL_HANDLE;
    if (!Say("commands", vkAllocateCommandBuffers(device, &commandInfo, &commands))) return;
    VkCommandBufferBeginInfo begin = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO };
    if (!Say("begin", vkBeginCommandBuffer(commands, &begin))) return;

    for (size_t index = 0; index < job.textures.size(); index++)
    {
        Layout(commands, images[index], VK_IMAGE_LAYOUT_UNDEFINED, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 0, VK_ACCESS_TRANSFER_WRITE_BIT, VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_TRANSFER_BIT);
        VkBufferImageCopy region = {};
        region.imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
        region.imageExtent = { job.textures[index].width, job.textures[index].height, 1 };
        vkCmdCopyBufferToImage(commands, uploads[index], images[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 1, &region);
        Layout(commands, images[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL, VK_ACCESS_TRANSFER_WRITE_BIT, VK_ACCESS_SHADER_READ_BIT,
            VK_PIPELINE_STAGE_TRANSFER_BIT, VK_PIPELINE_STAGE_VERTEX_SHADER_BIT | VK_PIPELINE_STAGE_FRAGMENT_SHADER_BIT);
    }

    VkClearValue clear = {};
    VkRenderPassBeginInfo passBegin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO };
    passBegin.renderPass = pass; passBegin.framebuffer = framebuffer; passBegin.renderArea = scissor;
    passBegin.clearValueCount = 1; passBegin.pClearValues = &clear;
    vkCmdBeginRenderPass(commands, &passBegin, VK_SUBPASS_CONTENTS_INLINE);
    vkCmdBindPipeline(commands, VK_PIPELINE_BIND_POINT_GRAPHICS, pipeline);
    if (setCount > 0) vkCmdBindDescriptorSets(commands, VK_PIPELINE_BIND_POINT_GRAPHICS, layout, 0, setCount, sets.data(), 0, nullptr);
    if (mesh)
    {
        // No vertex is given: the groups of the amplification program run, or those of the mesh program where there is no other.
        auto drawTasks = (PFN_vkCmdDrawMeshTasksEXT)vkGetDeviceProcAddr(device, "vkCmdDrawMeshTasksEXT");
        if (drawTasks == nullptr) { printf("failed: the device has no vkCmdDrawMeshTasksEXT\n"); failed = true; return; }
        drawTasks(commands, job.tasks[0], job.tasks[1], job.tasks[2]);
    }
    else
    {
        VkDeviceSize none = 0;
        vkCmdBindVertexBuffers(commands, 0, 1, &vertices, &none);
        vkCmdDraw(commands, job.count, 1, 0, 0);
    }
    vkCmdEndRenderPass(commands);

    // The render pass leaves the target as the source of a copy.
    VkBufferImageCopy whole = {};
    whole.imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
    whole.imageExtent = { Size, Size, 1 };
    vkCmdCopyImageToBuffer(commands, target, VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL, read, 1, &whole);
    if (!Say("end", vkEndCommandBuffer(commands))) return;

    VkSubmitInfo submit = { VK_STRUCTURE_TYPE_SUBMIT_INFO };
    submit.commandBufferCount = 1; submit.pCommandBuffers = &commands;
    if (!Say("draw", vkQueueSubmit(queue, 1, &submit, VK_NULL_HANDLE))) return;
    if (!Say("wait", vkQueueWaitIdle(queue))) return;

    if (job.wantsPixel)
    {
        void* mapped = nullptr;
        if (!Say("map", vkMapMemory(device, readMemory, 0, VK_WHOLE_SIZE, 0, &mapped))) return;
        const unsigned char* pixel = (const unsigned char*)mapped + ((size_t)job.pixelY * Size + job.pixelX) * 4;
        printf("pixel %u %u %u %u %u %u\n", job.pixelX, job.pixelY, pixel[0], pixel[1], pixel[2], pixel[3]);
        vkUnmapMemory(device, readMemory);
    }
}

// A compute program: the descriptor sets made of what the job names, the pipeline, one dispatch, and what it wrote.
// A buffer the device gives an address of, with the bytes in it: what an acceleration structure is built from, and what it lies in.
static VkBuffer AddressBuffer(const char* call, VkBufferUsageFlags usage, const unsigned char* bytes, size_t size, VkDeviceSize room, VkDeviceAddress* address, VkDeviceMemory* memoryOut = nullptr)
{
    VkBufferCreateInfo info = { VK_STRUCTURE_TYPE_BUFFER_CREATE_INFO };
    info.size = room; info.usage = usage | VK_BUFFER_USAGE_SHADER_DEVICE_ADDRESS_BIT; info.sharingMode = VK_SHARING_MODE_EXCLUSIVE;
    VkBuffer buffer = VK_NULL_HANDLE;
    if (!Say(call, vkCreateBuffer(device, &info, nullptr, &buffer))) return VK_NULL_HANDLE;
    VkMemoryRequirements needs;
    vkGetBufferMemoryRequirements(device, buffer, &needs);
    const VkMemoryPropertyFlags properties = VK_MEMORY_PROPERTY_HOST_VISIBLE_BIT | VK_MEMORY_PROPERTY_HOST_COHERENT_BIT;
    VkPhysicalDeviceMemoryProperties kinds;
    vkGetPhysicalDeviceMemoryProperties(physical, &kinds);
    VkDeviceMemory memory = VK_NULL_HANDLE;
    for (uint32_t index = 0; index < kinds.memoryTypeCount && memory == VK_NULL_HANDLE; index++)
    {
        if ((needs.memoryTypeBits & (1u << index)) == 0 || (kinds.memoryTypes[index].propertyFlags & properties) != properties) continue;
        // Memory of a buffer with an address says so when it is allocated.
        VkMemoryAllocateFlagsInfo flags = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_FLAGS_INFO };
        flags.flags = VK_MEMORY_ALLOCATE_DEVICE_ADDRESS_BIT;
        VkMemoryAllocateInfo allocate = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO };
        allocate.pNext = &flags;
        allocate.allocationSize = needs.size;
        allocate.memoryTypeIndex = index;
        if (!Say(call, vkAllocateMemory(device, &allocate, nullptr, &memory))) return VK_NULL_HANDLE;
    }
    if (memory == VK_NULL_HANDLE) { printf("failed: the device has no memory of the kind %s needs\n", call); failed = true; return VK_NULL_HANDLE; }
    if (!Say(call, vkBindBufferMemory(device, buffer, memory, 0))) return VK_NULL_HANDLE;
    void* mapped = nullptr;
    if (!Say(call, vkMapMemory(device, memory, 0, room, 0, &mapped))) return VK_NULL_HANDLE;
    memset(mapped, 0, (size_t)room);
    if (bytes != nullptr) memcpy(mapped, bytes, size);
    vkUnmapMemory(device, memory);
    VkBufferDeviceAddressInfo where = { VK_STRUCTURE_TYPE_BUFFER_DEVICE_ADDRESS_INFO };
    where.buffer = buffer;
    *address = vkGetBufferDeviceAddress(device, &where);
    if (memoryOut != nullptr) *memoryOut = memory;
    return buffer;
}

// The scene of a job: a bottom-level structure for each number the geometries name, and the top-level structure of the instances,
// built by commands of their own before the program runs. VK_NULL_HANDLE where it was not built.
static VkAccelerationStructureKHR BuildScene(const Job& job, uint32_t family, VkQueue queue)
{
    auto sizesOf = (PFN_vkGetAccelerationStructureBuildSizesKHR)vkGetDeviceProcAddr(device, "vkGetAccelerationStructureBuildSizesKHR");
    auto create = (PFN_vkCreateAccelerationStructureKHR)vkGetDeviceProcAddr(device, "vkCreateAccelerationStructureKHR");
    auto build = (PFN_vkCmdBuildAccelerationStructuresKHR)vkGetDeviceProcAddr(device, "vkCmdBuildAccelerationStructuresKHR");
    auto addressOf = (PFN_vkGetAccelerationStructureDeviceAddressKHR)vkGetDeviceProcAddr(device, "vkGetAccelerationStructureDeviceAddressKHR");
    if (sizesOf == nullptr || create == nullptr || build == nullptr || addressOf == nullptr) { printf("failed: the device has no functions of VK_KHR_acceleration_structure\n"); failed = true; return VK_NULL_HANDLE; }

    VkPhysicalDeviceAccelerationStructurePropertiesKHR limits = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_ACCELERATION_STRUCTURE_PROPERTIES_KHR };
    VkPhysicalDeviceProperties2 properties = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PROPERTIES_2 };
    properties.pNext = &limits;
    vkGetPhysicalDeviceProperties2(physical, &properties);
    const VkDeviceSize alignment = limits.minAccelerationStructureScratchOffsetAlignment == 0 ? 1 : limits.minAccelerationStructureScratchOffsetAlignment;

    // The one command buffer builds each structure in turn, so beginning it again has to reset it.
    VkCommandPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO };
    poolInfo.flags = VK_COMMAND_POOL_CREATE_RESET_COMMAND_BUFFER_BIT;
    poolInfo.queueFamilyIndex = family;
    VkCommandPool pool = VK_NULL_HANDLE;
    if (!Say("scene-commands", vkCreateCommandPool(device, &poolInfo, nullptr, &pool))) return VK_NULL_HANDLE;
    VkCommandBufferAllocateInfo commandInfo = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO };
    commandInfo.commandPool = pool; commandInfo.level = VK_COMMAND_BUFFER_LEVEL_PRIMARY; commandInfo.commandBufferCount = 1;
    VkCommandBuffer commands = VK_NULL_HANDLE;
    if (!Say("scene-commands", vkAllocateCommandBuffers(device, &commandInfo, &commands))) return VK_NULL_HANDLE;

    // One structure: the device says how large it is, a buffer of that size holds it, and the commands build it. The queue has built it when this returns.
    auto structure = [&](const char* call, VkAccelerationStructureTypeKHR type, const std::vector<VkAccelerationStructureGeometryKHR>& geometries, const std::vector<uint32_t>& counts) -> VkAccelerationStructureKHR
    {
        VkAccelerationStructureBuildGeometryInfoKHR info = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_BUILD_GEOMETRY_INFO_KHR };
        info.type = type;
        info.flags = VK_BUILD_ACCELERATION_STRUCTURE_PREFER_FAST_TRACE_BIT_KHR;
        info.mode = VK_BUILD_ACCELERATION_STRUCTURE_MODE_BUILD_KHR;
        info.geometryCount = (uint32_t)geometries.size();
        info.pGeometries = geometries.data();
        VkAccelerationStructureBuildSizesInfoKHR sizes = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_BUILD_SIZES_INFO_KHR };
        sizesOf(device, VK_ACCELERATION_STRUCTURE_BUILD_TYPE_DEVICE_KHR, &info, counts.data(), &sizes);

        VkDeviceAddress unused = 0, scratchAddress = 0;
        VkBuffer storage = AddressBuffer(call, VK_BUFFER_USAGE_ACCELERATION_STRUCTURE_STORAGE_BIT_KHR, nullptr, 0, sizes.accelerationStructureSize, &unused);
        if (storage == VK_NULL_HANDLE) return VK_NULL_HANDLE;
        VkAccelerationStructureCreateInfoKHR createInfo = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_CREATE_INFO_KHR };
        createInfo.buffer = storage; createInfo.size = sizes.accelerationStructureSize; createInfo.type = type;
        VkAccelerationStructureKHR made = VK_NULL_HANDLE;
        if (!Say(call, create(device, &createInfo, nullptr, &made))) return VK_NULL_HANDLE;
        VkBuffer scratch = AddressBuffer("scratch", VK_BUFFER_USAGE_STORAGE_BUFFER_BIT, nullptr, 0, sizes.buildScratchSize + alignment, &scratchAddress);
        if (scratch == VK_NULL_HANDLE) return VK_NULL_HANDLE;
        info.dstAccelerationStructure = made;
        info.scratchData.deviceAddress = (scratchAddress + alignment - 1) / alignment * alignment;

        std::vector<VkAccelerationStructureBuildRangeInfoKHR> ranges(counts.size());
        for (size_t index = 0; index < counts.size(); index++) ranges[index].primitiveCount = counts[index];
        const VkAccelerationStructureBuildRangeInfoKHR* rangesOf = ranges.data();
        VkCommandBufferBeginInfo begin = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO };
        if (!Say("scene-begin", vkBeginCommandBuffer(commands, &begin))) return VK_NULL_HANDLE;
        build(commands, 1, &info, &rangesOf);
        if (!Say("scene-end", vkEndCommandBuffer(commands))) return VK_NULL_HANDLE;
        VkSubmitInfo submit = { VK_STRUCTURE_TYPE_SUBMIT_INFO };
        submit.commandBufferCount = 1; submit.pCommandBuffers = &commands;
        if (!Say("scene-build", vkQueueSubmit(queue, 1, &submit, VK_NULL_HANDLE))) return VK_NULL_HANDLE;
        if (!Say("scene-wait", vkQueueWaitIdle(queue))) return VK_NULL_HANDLE;
        return made;
    };

    uint32_t count = 0;
    for (const Geometry& each : job.geometries) count = each.structure + 1 > count ? each.structure + 1 : count;
    std::vector<VkDeviceAddress> bottoms(count);
    for (uint32_t number = 0; number < count; number++)
    {
        std::vector<VkAccelerationStructureGeometryKHR> geometries;
        std::vector<uint32_t> counts;
        for (const Geometry& each : job.geometries)
        {
            if (each.structure != number) continue;
            VkDeviceAddress data = 0;
            if (AddressBuffer("geometry", VK_BUFFER_USAGE_ACCELERATION_STRUCTURE_BUILD_INPUT_READ_ONLY_BIT_KHR, each.bytes.data(), each.bytes.size(), each.bytes.size(), &data) == VK_NULL_HANDLE) return VK_NULL_HANDLE;
            VkAccelerationStructureGeometryKHR geometry = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_GEOMETRY_KHR };
            geometry.flags = each.opaque ? (VkGeometryFlagsKHR)VK_GEOMETRY_OPAQUE_BIT_KHR : 0;
            if (each.boxes)
            {
                geometry.geometryType = VK_GEOMETRY_TYPE_AABBS_KHR;
                geometry.geometry.aabbs.sType = VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_GEOMETRY_AABBS_DATA_KHR;
                geometry.geometry.aabbs.data.deviceAddress = data;
                geometry.geometry.aabbs.stride = 24;
                counts.push_back((uint32_t)(each.bytes.size() / 24));
            }
            else
            {
                geometry.geometryType = VK_GEOMETRY_TYPE_TRIANGLES_KHR;
                geometry.geometry.triangles.sType = VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_GEOMETRY_TRIANGLES_DATA_KHR;
                geometry.geometry.triangles.vertexFormat = VK_FORMAT_R32G32B32_SFLOAT;
                geometry.geometry.triangles.vertexData.deviceAddress = data;
                geometry.geometry.triangles.vertexStride = 12;
                geometry.geometry.triangles.maxVertex = (uint32_t)(each.bytes.size() / 12) - 1;
                geometry.geometry.triangles.indexType = VK_INDEX_TYPE_NONE_KHR;
                counts.push_back((uint32_t)(each.bytes.size() / 36));
            }
            geometries.push_back(geometry);
        }
        VkAccelerationStructureKHR bottom = structure("bottom", VK_ACCELERATION_STRUCTURE_TYPE_BOTTOM_LEVEL_KHR, geometries, counts);
        if (bottom == VK_NULL_HANDLE) return VK_NULL_HANDLE;
        VkAccelerationStructureDeviceAddressInfoKHR where = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_DEVICE_ADDRESS_INFO_KHR };
        where.accelerationStructure = bottom;
        bottoms[number] = addressOf(device, &where);
    }

    std::vector<VkAccelerationStructureInstanceKHR> instances;
    for (const Instance& each : job.instances)
    {
        if (each.structure >= count) { printf("failed: an instance names the structure %u, and the job has %u\n", each.structure, count); failed = true; return VK_NULL_HANDLE; }
        VkAccelerationStructureInstanceKHR instance = {};
        memcpy(instance.transform.matrix, each.matrix, sizeof(instance.transform.matrix));
        instance.instanceCustomIndex = each.id;
        instance.mask = each.mask;
        instance.instanceShaderBindingTableRecordOffset = each.hitOffset;
        instance.accelerationStructureReference = bottoms[each.structure];
        instances.push_back(instance);
    }
    VkDeviceAddress instanceData = 0;
    size_t size = instances.size() * sizeof(VkAccelerationStructureInstanceKHR);
    if (AddressBuffer("instances", VK_BUFFER_USAGE_ACCELERATION_STRUCTURE_BUILD_INPUT_READ_ONLY_BIT_KHR, (const unsigned char*)instances.data(), size, size, &instanceData) == VK_NULL_HANDLE) return VK_NULL_HANDLE;
    VkAccelerationStructureGeometryKHR all = { VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_GEOMETRY_KHR };
    all.geometryType = VK_GEOMETRY_TYPE_INSTANCES_KHR;
    all.geometry.instances.sType = VK_STRUCTURE_TYPE_ACCELERATION_STRUCTURE_GEOMETRY_INSTANCES_DATA_KHR;
    all.geometry.instances.data.deviceAddress = instanceData;
    return structure("top", VK_ACCELERATION_STRUCTURE_TYPE_TOP_LEVEL_KHR, { all }, { (uint32_t)instances.size() });
}

// The pipeline of the stages of ray tracing of a job, as a program makes it of the metadata: a stage for each function, a group
// for the ray generation function, for each miss function, for each hit group and for each callable function, in that
// order. The places of the groups by their names are handed back, for the shader binding tables.
static VkPipeline TracingPipeline(const Job& job, VkPipelineLayout layout, std::vector<std::string>* groupNames)
{
    auto create = (PFN_vkCreateRayTracingPipelinesKHR)vkGetDeviceProcAddr(device, "vkCreateRayTracingPipelinesKHR");
    if (create == nullptr) { printf("failed: the device has no functions of VK_KHR_ray_tracing_pipeline\n"); failed = true; return VK_NULL_HANDLE; }

    // Several stages may be functions of one program (a library dxc wrote): a module is made once for each file.
    std::vector<VkShaderModule> modules(job.stages.size(), VK_NULL_HANDLE);
    std::vector<VkPipelineShaderStageCreateInfo> stages(job.stages.size());
    for (size_t index = 0; index < job.stages.size(); index++)
    {
        const Stage& each = job.stages[index];
        for (size_t earlier = 0; earlier < index && modules[index] == VK_NULL_HANDLE; earlier++) if (job.stages[earlier].file == each.file) modules[index] = modules[earlier];
        if (modules[index] == VK_NULL_HANDLE)
        {
            VkShaderModuleCreateInfo info = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
            info.codeSize = each.code.size(); info.pCode = (const uint32_t*)each.code.data();
            if (!Say("module", vkCreateShaderModule(device, &info, nullptr, &modules[index]))) return VK_NULL_HANDLE;
        }
        stages[index] = { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO };
        stages[index].stage = each.kind == "raygen" ? VK_SHADER_STAGE_RAYGEN_BIT_KHR : each.kind == "miss" ? VK_SHADER_STAGE_MISS_BIT_KHR : each.kind == "closest" ? VK_SHADER_STAGE_CLOSEST_HIT_BIT_KHR
            : each.kind == "any" ? VK_SHADER_STAGE_ANY_HIT_BIT_KHR : each.kind == "intersection" ? VK_SHADER_STAGE_INTERSECTION_BIT_KHR : VK_SHADER_STAGE_CALLABLE_BIT_KHR;
        stages[index].module = modules[index];
        stages[index].pName = each.entry.c_str();
    }
    auto stageOf = [&](const std::string& name) -> uint32_t
    {
        if (name == "-") return VK_SHADER_UNUSED_KHR;
        for (size_t index = 0; index < job.stages.size(); index++) if (job.stages[index].name == name) return (uint32_t)index;
        printf("failed: the job has no stage '%s'\n", name.c_str());
        failed = true;
        return VK_SHADER_UNUSED_KHR;
    };

    std::vector<VkRayTracingShaderGroupCreateInfoKHR> groups;
    auto general = [&](const std::string& name)
    {
        VkRayTracingShaderGroupCreateInfoKHR group = { VK_STRUCTURE_TYPE_RAY_TRACING_SHADER_GROUP_CREATE_INFO_KHR };
        group.type = VK_RAY_TRACING_SHADER_GROUP_TYPE_GENERAL_KHR;
        group.generalShader = stageOf(name);
        group.closestHitShader = group.anyHitShader = group.intersectionShader = VK_SHADER_UNUSED_KHR;
        groups.push_back(group);
        groupNames->push_back(name);
    };
    general(job.raygen);
    for (const std::string& name : job.misses) general(name);
    for (const HitGroup& each : job.hitGroups)
    {
        VkRayTracingShaderGroupCreateInfoKHR group = { VK_STRUCTURE_TYPE_RAY_TRACING_SHADER_GROUP_CREATE_INFO_KHR };
        // A hit group with an intersection function is for boxes, and one without for triangles.
        group.type = each.intersection == "-" ? VK_RAY_TRACING_SHADER_GROUP_TYPE_TRIANGLES_HIT_GROUP_KHR : VK_RAY_TRACING_SHADER_GROUP_TYPE_PROCEDURAL_HIT_GROUP_KHR;
        group.generalShader = VK_SHADER_UNUSED_KHR;
        group.closestHitShader = stageOf(each.closest);
        group.anyHitShader = stageOf(each.any);
        group.intersectionShader = stageOf(each.intersection);
        groups.push_back(group);
        groupNames->push_back(each.name);
    }
    for (const std::string& name : job.callables) general(name);
    if (failed) return VK_NULL_HANDLE;

    VkRayTracingPipelineCreateInfoKHR info = { VK_STRUCTURE_TYPE_RAY_TRACING_PIPELINE_CREATE_INFO_KHR };
    info.stageCount = (uint32_t)stages.size(); info.pStages = stages.data();
    info.groupCount = (uint32_t)groups.size(); info.pGroups = groups.data();
    info.maxPipelineRayRecursionDepth = job.recursion;
    info.layout = layout;
    VkPipeline pipeline = VK_NULL_HANDLE;
    if (!Say("pipeline", create(device, VK_NULL_HANDLE, VK_NULL_HANDLE, 1, &info, nullptr, &pipeline))) return VK_NULL_HANDLE;
    return pipeline;
}

// The shader binding tables of a pipeline of ray tracing, in one buffer: the handle of the ray generation group, then those
// of the miss table, the hit table and the callable table, each table at an address the device asks for.
static bool TracingTables(const Job& job, VkPipeline pipeline, const std::vector<std::string>& groupNames, VkStridedDeviceAddressRegionKHR regions[4])
{
    auto handlesOf = (PFN_vkGetRayTracingShaderGroupHandlesKHR)vkGetDeviceProcAddr(device, "vkGetRayTracingShaderGroupHandlesKHR");
    if (handlesOf == nullptr) { printf("failed: the device has no functions of VK_KHR_ray_tracing_pipeline\n"); failed = true; return false; }
    VkPhysicalDeviceRayTracingPipelinePropertiesKHR limits = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_RAY_TRACING_PIPELINE_PROPERTIES_KHR };
    VkPhysicalDeviceProperties2 properties = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PROPERTIES_2 };
    properties.pNext = &limits;
    vkGetPhysicalDeviceProperties2(physical, &properties);
    auto up = [](VkDeviceSize value, VkDeviceSize alignment) { return (value + alignment - 1) / alignment * alignment; };
    const VkDeviceSize handle = limits.shaderGroupHandleSize;
    const VkDeviceSize stride = up(handle, limits.shaderGroupHandleAlignment);
    const VkDeviceSize base = limits.shaderGroupBaseAlignment;

    std::vector<unsigned char> handles(groupNames.size() * (size_t)handle);
    if (!Say("group-handles", handlesOf(device, pipeline, 0, (uint32_t)groupNames.size(), handles.size(), handles.data()))) return false;

    const std::vector<std::string> start = { job.raygen };
    const std::vector<std::string>* tables[4] = { &start, &job.misses, &job.hits, &job.callables };
    VkDeviceSize room = base;
    for (const std::vector<std::string>* table : tables) room += up(stride * table->size(), base);
    VkDeviceAddress address = 0;
    VkDeviceMemory memory = VK_NULL_HANDLE;
    VkBuffer buffer = AddressBuffer("tables", VK_BUFFER_USAGE_SHADER_BINDING_TABLE_BIT_KHR, nullptr, 0, room, &address, &memory);
    if (buffer == VK_NULL_HANDLE) return false;

    // The records are written where the buffer lies, once its address is known.
    std::vector<unsigned char> bytes((size_t)room);
    VkDeviceSize offset = up(address, base) - address;
    for (int index = 0; index < 4; index++)
    {
        regions[index] = {};
        if (tables[index]->empty()) continue;
        regions[index].deviceAddress = address + offset;
        regions[index].stride = stride;
        regions[index].size = stride * tables[index]->size();
        for (size_t record = 0; record < tables[index]->size(); record++)
        {
            size_t group = groupNames.size();
            for (size_t each = 0; each < groupNames.size(); each++) if (groupNames[each] == (*tables[index])[record]) { group = each; break; }
            if (group == groupNames.size()) { printf("failed: the pipeline has no function or hit group '%s'\n", (*tables[index])[record].c_str()); failed = true; return false; }
            memcpy(&bytes[(size_t)(offset + stride * record)], &handles[group * (size_t)handle], (size_t)handle);
        }
        offset += up(regions[index].size, base);
    }
    void* mapped = nullptr;
    if (!Say("tables-map", vkMapMemory(device, memory, 0, room, 0, &mapped))) return false;
    memcpy(mapped, bytes.data(), bytes.size());
    vkUnmapMemory(device, memory);
    return true;
}

static void Compute(const Job& job)
{
    uint32_t family = 0;
    VkQueue queue = VK_NULL_HANDLE;
    if (!Open(job, family, queue)) return;
    const bool tracing = !job.stages.empty();

    VkShaderModule cs = VK_NULL_HANDLE;
    if (!tracing)
    {
        VkShaderModuleCreateInfo csInfo = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO };
        csInfo.codeSize = job.cs.size(); csInfo.pCode = (const uint32_t*)job.cs.data();
        if (!Say("cs", vkCreateShaderModule(device, &csInfo, nullptr, &cs))) return;
    }

    // The descriptor sets, as a program makes them of the metadata: everything by its set and binding.
    uint32_t setCount = 0;
    for (const Buffer& each : job.buffers) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Texture& each : job.textures) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Sampler& each : job.samplers) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Elements& each : job.elements) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Written& each : job.written) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const StorageImage& each : job.images) if (each.set + 1 > setCount) setCount = each.set + 1;
    for (const Scene& each : job.scenes) if (each.set + 1 > setCount) setCount = each.set + 1;
    std::vector<std::vector<VkDescriptorSetLayoutBinding>> bindings(setCount);
    const VkShaderStageFlags stage = !tracing ? (VkShaderStageFlags)VK_SHADER_STAGE_COMPUTE_BIT : (VkShaderStageFlags)(VK_SHADER_STAGE_RAYGEN_BIT_KHR | VK_SHADER_STAGE_MISS_BIT_KHR
        | VK_SHADER_STAGE_CLOSEST_HIT_BIT_KHR | VK_SHADER_STAGE_ANY_HIT_BIT_KHR | VK_SHADER_STAGE_INTERSECTION_BIT_KHR | VK_SHADER_STAGE_CALLABLE_BIT_KHR);
    const VkPipelineBindPoint bindPoint = tracing ? VK_PIPELINE_BIND_POINT_RAY_TRACING_KHR : VK_PIPELINE_BIND_POINT_COMPUTE;
    const VkPipelineStageFlags shaderStage = tracing ? (VkPipelineStageFlags)VK_PIPELINE_STAGE_RAY_TRACING_SHADER_BIT_KHR : (VkPipelineStageFlags)VK_PIPELINE_STAGE_COMPUTE_SHADER_BIT;
    for (const Scene& each : job.scenes) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_ACCELERATION_STRUCTURE_KHR, 1, stage, nullptr });
    for (const Buffer& each : job.buffers) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, stage, nullptr });
    for (const Texture& each : job.textures) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, 1, stage, nullptr });
    for (const Sampler& each : job.samplers) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_SAMPLER, 1, stage, nullptr });
    for (const Elements& each : job.elements) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, 1, stage, nullptr });
    for (const Written& each : job.written) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, 1, stage, nullptr });
    for (const StorageImage& each : job.images) bindings[each.set].push_back({ each.binding, VK_DESCRIPTOR_TYPE_STORAGE_IMAGE, 1, stage, nullptr });
    std::vector<VkDescriptorSetLayout> setLayouts(setCount);
    for (uint32_t set = 0; set < setCount; set++)
    {
        VkDescriptorSetLayoutCreateInfo info = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO };
        info.bindingCount = (uint32_t)bindings[set].size(); info.pBindings = bindings[set].data();
        if (!Say("set-layout", vkCreateDescriptorSetLayout(device, &info, nullptr, &setLayouts[set]))) return;
    }
    VkPipelineLayoutCreateInfo layoutInfo = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO };
    layoutInfo.setLayoutCount = setCount; layoutInfo.pSetLayouts = setLayouts.data();
    VkPipelineLayout layout = VK_NULL_HANDLE;
    if (!Say("layout", vkCreatePipelineLayout(device, &layoutInfo, nullptr, &layout))) return;

    // The pipeline is where Vulkan takes the program with the layout.
    VkPipeline pipeline = VK_NULL_HANDLE;
    VkStridedDeviceAddressRegionKHR tables[4] = {};
    if (!tracing)
    {
        VkComputePipelineCreateInfo pipelineInfo = { VK_STRUCTURE_TYPE_COMPUTE_PIPELINE_CREATE_INFO };
        pipelineInfo.stage.sType = VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO;
        pipelineInfo.stage.stage = VK_SHADER_STAGE_COMPUTE_BIT; pipelineInfo.stage.module = cs; pipelineInfo.stage.pName = job.csEntry.c_str();
        pipelineInfo.layout = layout;
        if (!Say("pipeline", vkCreateComputePipelines(device, VK_NULL_HANDLE, 1, &pipelineInfo, nullptr, &pipeline))) return;
    }
    else
    {
        std::vector<std::string> groupNames;
        pipeline = TracingPipeline(job, layout, &groupNames);
        if (pipeline == VK_NULL_HANDLE) return;
        if (!TracingTables(job, pipeline, groupNames, tables)) return;
    }

    // What the program reads and writes.
    VkDeviceMemory unused = VK_NULL_HANDLE;
    std::vector<VkBuffer> constants;
    for (const Buffer& each : job.buffers)
    {
        VkBuffer buffer = HostBuffer("constants", VK_BUFFER_USAGE_UNIFORM_BUFFER_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (buffer == VK_NULL_HANDLE) return;
        constants.push_back(buffer);
    }
    std::vector<VkImage> textures;
    std::vector<VkImageView> textureViews;
    std::vector<VkBuffer> textureUploads;
    for (const Texture& each : job.textures)
    {
        VkImageView view = VK_NULL_HANDLE;
        VkImage image = Image("texture", each.width, each.height, VK_IMAGE_USAGE_SAMPLED_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT, &view);
        if (image == VK_NULL_HANDLE) return;
        VkBuffer upload = HostBuffer("texture-upload", VK_BUFFER_USAGE_TRANSFER_SRC_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (upload == VK_NULL_HANDLE) return;
        textures.push_back(image); textureViews.push_back(view); textureUploads.push_back(upload);
    }
    std::vector<VkSampler> samplers;
    for (size_t index = 0; index < job.samplers.size(); index++)
    {
        VkSamplerCreateInfo info = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO };
        info.magFilter = VK_FILTER_NEAREST; info.minFilter = VK_FILTER_NEAREST; info.mipmapMode = VK_SAMPLER_MIPMAP_MODE_NEAREST;
        info.addressModeU = info.addressModeV = info.addressModeW = VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
        info.maxLod = VK_LOD_CLAMP_NONE;
        VkSampler sampler = VK_NULL_HANDLE;
        if (!Say("sampler", vkCreateSampler(device, &info, nullptr, &sampler))) return;
        samplers.push_back(sampler);
    }
    std::vector<VkBuffer> elements;
    for (const Elements& each : job.elements)
    {
        VkBuffer buffer = HostBuffer("elements", VK_BUFFER_USAGE_STORAGE_BUFFER_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (buffer == VK_NULL_HANDLE) return;
        elements.push_back(buffer);
    }
    std::vector<VkBuffer> written;
    std::vector<VkDeviceMemory> writtenMemory;
    for (const Written& each : job.written)
    {
        VkDeviceMemory memory = VK_NULL_HANDLE;
        VkBuffer buffer = HostBuffer("written", VK_BUFFER_USAGE_STORAGE_BUFFER_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &memory);
        if (buffer == VK_NULL_HANDLE) return;
        written.push_back(buffer); writtenMemory.push_back(memory);
    }
    std::vector<VkImage> images;
    std::vector<VkImageView> imageViews;
    std::vector<VkBuffer> imageUploads, imageCopies;
    std::vector<VkDeviceMemory> imageMemory;
    for (const StorageImage& each : job.images)
    {
        uint32_t texel = 0;
        VkFormat format = FormatOf(each.format, &texel);
        VkImageView view = VK_NULL_HANDLE;
        VkImage image = Image("image", each.width, each.height, VK_IMAGE_USAGE_STORAGE_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT, &view, format);
        if (image == VK_NULL_HANDLE) return;
        VkBuffer upload = HostBuffer("image-upload", VK_BUFFER_USAGE_TRANSFER_SRC_BIT, each.bytes.data(), each.bytes.size(), each.bytes.size(), &unused);
        if (upload == VK_NULL_HANDLE) return;
        VkDeviceMemory memory = VK_NULL_HANDLE;
        VkBuffer copy = HostBuffer("copy", VK_BUFFER_USAGE_TRANSFER_DST_BIT, nullptr, 0, (VkDeviceSize)each.width * each.height * texel, &memory);
        if (copy == VK_NULL_HANDLE) return;
        images.push_back(image); imageViews.push_back(view); imageUploads.push_back(upload); imageCopies.push_back(copy); imageMemory.push_back(memory);
    }
    VkAccelerationStructureKHR scene = VK_NULL_HANDLE;
    if (!job.scenes.empty())
    {
        scene = BuildScene(job, family, queue);
        if (scene == VK_NULL_HANDLE) return;
    }

    std::vector<VkDescriptorSet> sets(setCount);
    if (setCount > 0)
    {
        std::vector<VkDescriptorPoolSize> sizes;
        if (!job.buffers.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, (uint32_t)job.buffers.size() });
        if (!job.textures.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, (uint32_t)job.textures.size() });
        if (!job.samplers.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_SAMPLER, (uint32_t)job.samplers.size() });
        if (!job.elements.empty() || !job.written.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, (uint32_t)(job.elements.size() + job.written.size()) });
        if (!job.images.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_STORAGE_IMAGE, (uint32_t)job.images.size() });
        if (!job.scenes.empty()) sizes.push_back({ VK_DESCRIPTOR_TYPE_ACCELERATION_STRUCTURE_KHR, (uint32_t)job.scenes.size() });
        VkDescriptorPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO };
        poolInfo.maxSets = setCount; poolInfo.poolSizeCount = (uint32_t)sizes.size(); poolInfo.pPoolSizes = sizes.data();
        VkDescriptorPool pool = VK_NULL_HANDLE;
        if (!Say("pool", vkCreateDescriptorPool(device, &poolInfo, nullptr, &pool))) return;
        VkDescriptorSetAllocateInfo allocate = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_ALLOCATE_INFO };
        allocate.descriptorPool = pool; allocate.descriptorSetCount = setCount; allocate.pSetLayouts = setLayouts.data();
        if (!Say("sets", vkAllocateDescriptorSets(device, &allocate, sets.data()))) return;

        auto bufferAt = [&](uint32_t set, uint32_t binding, VkDescriptorType type, VkBuffer buffer)
        {
            VkDescriptorBufferInfo info = { buffer, 0, VK_WHOLE_SIZE };
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.dstSet = sets[set]; write.dstBinding = binding; write.descriptorCount = 1; write.descriptorType = type; write.pBufferInfo = &info;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        };
        auto imageAt = [&](uint32_t set, uint32_t binding, VkDescriptorType type, VkSampler sampler, VkImageView view, VkImageLayout imageLayout)
        {
            VkDescriptorImageInfo info = { sampler, view, imageLayout };
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.dstSet = sets[set]; write.dstBinding = binding; write.descriptorCount = 1; write.descriptorType = type; write.pImageInfo = &info;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        };
        for (size_t index = 0; index < job.buffers.size(); index++) bufferAt(job.buffers[index].set, job.buffers[index].binding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, constants[index]);
        for (size_t index = 0; index < job.elements.size(); index++) bufferAt(job.elements[index].set, job.elements[index].binding, VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, elements[index]);
        for (size_t index = 0; index < job.written.size(); index++) bufferAt(job.written[index].set, job.written[index].binding, VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, written[index]);
        for (size_t index = 0; index < job.textures.size(); index++) imageAt(job.textures[index].set, job.textures[index].binding, VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, VK_NULL_HANDLE, textureViews[index], VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL);
        for (size_t index = 0; index < job.samplers.size(); index++) imageAt(job.samplers[index].set, job.samplers[index].binding, VK_DESCRIPTOR_TYPE_SAMPLER, samplers[index], VK_NULL_HANDLE, VK_IMAGE_LAYOUT_UNDEFINED);
        for (size_t index = 0; index < job.images.size(); index++) imageAt(job.images[index].set, job.images[index].binding, VK_DESCRIPTOR_TYPE_STORAGE_IMAGE, VK_NULL_HANDLE, imageViews[index], VK_IMAGE_LAYOUT_GENERAL);
        for (const Scene& each : job.scenes)
        {
            // The structure is named in the chain of the write, not in the write itself.
            VkWriteDescriptorSetAccelerationStructureKHR named = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET_ACCELERATION_STRUCTURE_KHR };
            named.accelerationStructureCount = 1; named.pAccelerationStructures = &scene;
            VkWriteDescriptorSet write = { VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET };
            write.pNext = &named;
            write.dstSet = sets[each.set]; write.dstBinding = each.binding; write.descriptorCount = 1; write.descriptorType = VK_DESCRIPTOR_TYPE_ACCELERATION_STRUCTURE_KHR;
            vkUpdateDescriptorSets(device, 1, &write, 0, nullptr);
        }
    }

    VkCommandPoolCreateInfo commandPoolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO };
    commandPoolInfo.queueFamilyIndex = family;
    VkCommandPool commandPool = VK_NULL_HANDLE;
    if (!Say("commands", vkCreateCommandPool(device, &commandPoolInfo, nullptr, &commandPool))) return;
    VkCommandBufferAllocateInfo commandInfo = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO };
    commandInfo.commandPool = commandPool; commandInfo.level = VK_COMMAND_BUFFER_LEVEL_PRIMARY; commandInfo.commandBufferCount = 1;
    VkCommandBuffer commands = VK_NULL_HANDLE;
    if (!Say("commands", vkAllocateCommandBuffers(device, &commandInfo, &commands))) return;
    VkCommandBufferBeginInfo begin = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO };
    if (!Say("begin", vkBeginCommandBuffer(commands, &begin))) return;

    for (size_t index = 0; index < job.textures.size(); index++)
    {
        Layout(commands, textures[index], VK_IMAGE_LAYOUT_UNDEFINED, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 0, VK_ACCESS_TRANSFER_WRITE_BIT, VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_TRANSFER_BIT);
        VkBufferImageCopy region = {};
        region.imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
        region.imageExtent = { job.textures[index].width, job.textures[index].height, 1 };
        vkCmdCopyBufferToImage(commands, textureUploads[index], textures[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 1, &region);
        Layout(commands, textures[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL, VK_ACCESS_TRANSFER_WRITE_BIT, VK_ACCESS_SHADER_READ_BIT,
            VK_PIPELINE_STAGE_TRANSFER_BIT, shaderStage);
    }
    // An image the program writes is in the general layout while it runs.
    for (size_t index = 0; index < job.images.size(); index++)
    {
        Layout(commands, images[index], VK_IMAGE_LAYOUT_UNDEFINED, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 0, VK_ACCESS_TRANSFER_WRITE_BIT, VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_TRANSFER_BIT);
        VkBufferImageCopy region = {};
        region.imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
        region.imageExtent = { job.images[index].width, job.images[index].height, 1 };
        vkCmdCopyBufferToImage(commands, imageUploads[index], images[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 1, &region);
        Layout(commands, images[index], VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, VK_IMAGE_LAYOUT_GENERAL, VK_ACCESS_TRANSFER_WRITE_BIT, VK_ACCESS_SHADER_READ_BIT | VK_ACCESS_SHADER_WRITE_BIT,
            VK_PIPELINE_STAGE_TRANSFER_BIT, shaderStage);
    }

    vkCmdBindPipeline(commands, bindPoint, pipeline);
    if (setCount > 0) vkCmdBindDescriptorSets(commands, bindPoint, layout, 0, setCount, sets.data(), 0, nullptr);
    if (!tracing) vkCmdDispatch(commands, job.groups[0], job.groups[1], job.groups[2]);
    else
    {
        auto trace = (PFN_vkCmdTraceRaysKHR)vkGetDeviceProcAddr(device, "vkCmdTraceRaysKHR");
        if (trace == nullptr) { printf("failed: the device has no functions of VK_KHR_ray_tracing_pipeline\n"); failed = true; return; }
        trace(commands, &tables[0], &tables[1], &tables[2], &tables[3], job.rays[0], job.rays[1], job.rays[2]);
    }

    for (size_t index = 0; index < job.images.size(); index++)
    {
        Layout(commands, images[index], VK_IMAGE_LAYOUT_GENERAL, VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL, VK_ACCESS_SHADER_WRITE_BIT, VK_ACCESS_TRANSFER_READ_BIT,
            shaderStage, VK_PIPELINE_STAGE_TRANSFER_BIT);
        VkBufferImageCopy whole = {};
        whole.imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
        whole.imageExtent = { job.images[index].width, job.images[index].height, 1 };
        vkCmdCopyImageToBuffer(commands, images[index], VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL, imageCopies[index], 1, &whole);
    }
    if (!Say("end", vkEndCommandBuffer(commands))) return;

    VkSubmitInfo submit = { VK_STRUCTURE_TYPE_SUBMIT_INFO };
    submit.commandBufferCount = 1; submit.pCommandBuffers = &commands;
    if (!Say("dispatch", vkQueueSubmit(queue, 1, &submit, VK_NULL_HANDLE))) return;
    if (!Say("wait", vkQueueWaitIdle(queue))) return;

    for (size_t index = 0; index < job.written.size(); index++)
    {
        void* mapped = nullptr;
        if (!Say("map", vkMapMemory(device, writtenMemory[index], 0, VK_WHOLE_SIZE, 0, &mapped))) return;
        SayBytes(job.written[index].id, (const unsigned char*)mapped, job.written[index].bytes.size());
        vkUnmapMemory(device, writtenMemory[index]);
    }
    for (size_t index = 0; index < job.images.size(); index++)
    {
        void* mapped = nullptr;
        if (!Say("map", vkMapMemory(device, imageMemory[index], 0, VK_WHOLE_SIZE, 0, &mapped))) return;
        SayBytes(job.images[index].id, (const unsigned char*)mapped, job.images[index].bytes.size());
        vkUnmapMemory(device, imageMemory[index]);
    }
}

int main(int argc, char** argv)
{
    if (argc != 2) { printf("failed: the program takes the file of a job\n"); return 2; }
    Job job = Read(argv[1]);
    if (!job.cs.empty() || !job.stages.empty()) Compute(job);
    else Draw(job);
    if (!failed) printf("done\n");
    fflush(stdout);
    // The objects are given back by the end of the process.
    return 0;
}
