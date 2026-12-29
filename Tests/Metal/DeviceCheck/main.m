// The program the Metal tests of CS2X draw with (MetalDeviceTests). It is compiled by a test
// on a Mac ("xcrun clang -fobjc-arc -framework Metal -framework Foundation") and is no part
// of CS2X itself.
//
// It reads a list of what to draw with (the file its one argument names), loads the library
// of each stage as a program would (newLibraryWithData), makes a render pipeline of the two
// functions, draws one triangle into a texture of 4 by 4 pixels, and prints what Metal
// reports about the functions (the attributes of a vertex, what an object function hands a mesh function, the buffers with the place of
// each member, the buffers of elements with the place of each value of an element, the
// textures with what a function does with each, and the samplers) and the pixel in the
// middle of each color.
//
// A line of the list is fields with a tab between them:
//
//   library    vertex|fragment  <file of the library>  <name of the function>
//   attribute  <index>  <format>  <offset>  <buffer index>     one value of a vertex
//   vertices   <buffer index>  <stride>  <file of the bytes>   the vertices of one stream
//   buffer     vertex|fragment  <index>  <file of the bytes>
//   texture    vertex|fragment  <index>  2d|3d|cube|2darray  <r> <g> <b> <a>   bytes, 0 to 255
//   written    vertex|fragment  <index>  2d|3d|2darray  <format>       a texture a function writes
//   sampler    vertex|fragment  <index>
//   colors     <count>
//   depth                                                      the pixel function writes a depth
//
// A vertex function that is the domain function of a patch (Metal says so of the function
// itself) is drawn with one patch in place of the triangle: the vertices are the control
// points of the patch, as many as the function says, and the program gives Metal the factors
// the patch is divided by, as a program does. It prints "patch <triangle|quad> <control points>".
//
//   factors    <edge> ... <inside> ...                         the factors of the patch, three and one for a triangle, four and
//                                                              two for a quad (all 1 without the line)
//   winding    cw|ccw                                          the way the triangles of the patch turn (cw without the line)
//   partition  integer|pow2|odd|even                           how an edge is divided (integer without the line)
//
// A list with a mesh function has no vertex function: the program makes a mesh render pipeline of the
// mesh function, the object function where the list has one, and the fragment function, and draws by
// running groups of threads in place of giving vertices. On a device without mesh shaders (one that is
// not of the family Metal 3) it prints "none <reason>" and draws nothing.
//
//   library      mesh|object  <file of the library>  <name of the function>
//   meshthreads    <x> <y> <z>                                 the threads of a group of the mesh function, which the file of a shader has
//   objectthreads  <x> <y> <z>                                 the threads of a group of the object function
//   payload      <bytes>                                       the size of what the object function hands the mesh function
//   tasks        <x> <y> <z>                                   the groups that run: of the object function, or of the mesh function
//                                                              where there is no other (1 1 1 without the line)
//   buffer, texture, written, sampler                          with "mesh" or "object" as for "vertex"
//
// A list with a compute function has that function alone. The program makes a compute
// pipeline of it, prints what Metal reports about it, gives it what the list names, runs the
// groups of threads the list asks for, and prints what the function wrote:
//
//   library    compute  <file of the library>  <name of the function>
//   threads    <x> <y> <z>                                     the threads of a group, which the file of a shader has
//   buffer     compute  <index>  <file of the bytes>           a buffer the function reads
//   elements   compute  <index>  <id>  <file of the bytes>     a buffer the function writes, printed as "bytes <id> <hex>"
//   texels     compute  <index>  <width>  <height>  <file>     a texture the function reads, of four bytes a texel
//   image      compute  <index>  <id>  2d|3d|2darray  <format>  <width>  <height>  <depth>  <file or ->
//                                                              a texture the function writes: what it starts with (zeros for -),
//                                                              and printed as "bytes <id> <hex>", row by row, layer by layer
//   sampler    compute  <index>
//   dispatch   <x> <y> <z>                                     the groups that run
//
// A list may have a scene that rays are traced in. The program builds it, a primitive acceleration
// structure for each number the geometries name and the instance acceleration structure of the
// instances, and gives it to the function at the index of a buffer. On a device that traces no
// rays it prints "none <reason>" and runs nothing.
//
//   geometry   <structure>  triangles|boxes  <opaque>  <file>  one geometry of a primitive structure, which are counted from 0: a file
//                                                              of 32-bit floats, nine for a triangle (its three corners) and six for a
//                                                              box (its least corner and its greatest); opaque is 0 or 1
//   instance   <structure>  <id>  <mask>  <12 numbers>         an instance of a structure in the scene, in the order of the lines: the number
//                                                              the program gives it, its mask, and its matrix, three rows of four
//   scene      compute|vertex|fragment  <index>                the scene, for a function
//
// What it prints is lines of the same kind, and "done" as the last one. An error is a line
// "error <text>" and exit code 1.

#import <Foundation/Foundation.h>
#import <Metal/Metal.h>

static void Fail(NSString *text)
{
    printf("error\t%s\n", [[text stringByReplacingOccurrencesOfString:@"\n" withString:@" "] UTF8String]);
    exit(1);
}

/// The 16 bits of a float of half the size, which is how Metal reads the factors of a patch. (For the numbers a factor can be.)
static uint16_t Half(float value)
{
    uint32_t bits;
    memcpy(&bits, &value, sizeof bits);
    uint32_t sign = (bits >> 16) & 0x8000u;
    int32_t exponent = (int32_t)((bits >> 23) & 0xFFu) - 127 + 15;
    if (exponent <= 0) return (uint16_t)sign;
    if (exponent >= 31) return (uint16_t)(sign | 0x7C00u);
    return (uint16_t)(sign | ((uint32_t)exponent << 10) | ((bits & 0x7FFFFFu) >> 13));
}

static NSString *TypeName(MTLDataType type)
{
    switch (type)
    {
        case MTLDataTypeStruct: return @"struct";
        case MTLDataTypeArray: return @"array";
        case MTLDataTypeFloat: return @"float";
        case MTLDataTypeFloat2: return @"float2";
        case MTLDataTypeFloat3: return @"float3";
        case MTLDataTypeFloat4: return @"float4";
        case MTLDataTypeFloat2x2: return @"float2x2";
        case MTLDataTypeFloat2x3: return @"float2x3";
        case MTLDataTypeFloat2x4: return @"float2x4";
        case MTLDataTypeFloat3x2: return @"float3x2";
        case MTLDataTypeFloat3x3: return @"float3x3";
        case MTLDataTypeFloat3x4: return @"float3x4";
        case MTLDataTypeFloat4x2: return @"float4x2";
        case MTLDataTypeFloat4x3: return @"float4x3";
        case MTLDataTypeFloat4x4: return @"float4x4";
        case MTLDataTypeInt: return @"int";
        case MTLDataTypeInt2: return @"int2";
        case MTLDataTypeInt3: return @"int3";
        case MTLDataTypeInt4: return @"int4";
        case MTLDataTypeUInt: return @"uint";
        case MTLDataTypeUInt2: return @"uint2";
        case MTLDataTypeUInt3: return @"uint3";
        case MTLDataTypeUInt4: return @"uint4";
        case MTLDataTypeBool: return @"bool";
        case MTLDataTypeBool2: return @"bool2";
        case MTLDataTypeBool3: return @"bool3";
        case MTLDataTypeBool4: return @"bool4";
        case MTLDataTypeLong: return @"long";
        case MTLDataTypeLong2: return @"long2";
        case MTLDataTypeLong3: return @"long3";
        case MTLDataTypeLong4: return @"long4";
        case MTLDataTypeULong: return @"ulong";
        case MTLDataTypeULong2: return @"ulong2";
        case MTLDataTypeULong3: return @"ulong3";
        case MTLDataTypeULong4: return @"ulong4";
        default: return [NSString stringWithFormat:@"type%lu", (unsigned long)type];
    }
}

static NSString *TextureTypeName(MTLTextureType type)
{
    switch (type)
    {
        case MTLTextureType1D: return @"1d";
        case MTLTextureType2D: return @"2d";
        case MTLTextureType3D: return @"3d";
        case MTLTextureTypeCube: return @"cube";
        case MTLTextureType2DArray: return @"2darray";
        default: return [NSString stringWithFormat:@"texture%lu", (unsigned long)type];
    }
}

// The members of a struct of a buffer, each with the place it has in the buffer. A struct in
// a struct is written as its members ("Sun.Color"), and an array of structs as the members
// of each element ("Lights[1].Color").
static void PrintMembers(NSString *stage, NSString *buffer, NSString *prefix, NSUInteger base, MTLStructType *type)
{
    for (MTLStructMember *member in type.members)
    {
        NSString *path = [prefix stringByAppendingString:member.name];
        NSUInteger offset = base + member.offset;
        if (member.dataType == MTLDataTypeStruct)
        {
            PrintMembers(stage, buffer, [path stringByAppendingString:@"."], offset, member.structType);
        }
        else if (member.dataType == MTLDataTypeArray)
        {
            MTLArrayType *array = member.arrayType;
            if (array.elementType == MTLDataTypeStruct)
            {
                for (NSUInteger index = 0; index < array.arrayLength; index++)
                {
                    PrintMembers(stage, buffer, [NSString stringWithFormat:@"%@[%lu].", path, (unsigned long)index], offset + index * array.stride, array.elementStructType);
                }
            }
            else
            {
                printf("member\t%s\t%s\t%s\t%lu\t%s\t%lu\t%lu\n", stage.UTF8String, buffer.UTF8String, path.UTF8String, (unsigned long)offset,
                    TypeName(array.elementType).UTF8String, (unsigned long)array.arrayLength, (unsigned long)array.stride);
            }
        }
        else
        {
            printf("member\t%s\t%s\t%s\t%lu\t%s\t0\t0\n", stage.UTF8String, buffer.UTF8String, path.UTF8String, (unsigned long)offset, TypeName(member.dataType).UTF8String);
        }
    }
}

// What a function does with a buffer or a texture, as Metal reports it.
static const char *AccessName(MTLBindingAccess access)
{
    switch (access)
    {
        case MTLBindingAccessReadOnly: return "read";
        case MTLBindingAccessReadWrite: return "readwrite";
        case MTLBindingAccessWriteOnly: return "write";
        default: return "unknown";
    }
}

static void PrintBindings(NSString *stage, NSArray<id<MTLBinding>> *bindings)
{
    for (id<MTLBinding> binding in bindings)
    {
        switch (binding.type)
        {
            case MTLBindingTypeBuffer:
            {
                id<MTLBufferBinding> buffer = (id<MTLBufferBinding>)binding;

                // Metal reports what a buffer points to: the struct of a constant buffer, or one element of a buffer of
                // elements, with its size and the place of each of its values. An element that is one value is one member without a name.
                MTLDataType type = buffer.bufferDataType;
                MTLStructType *members = buffer.bufferStructType;
                NSUInteger size = buffer.bufferDataSize;
                NSUInteger alignment = buffer.bufferAlignment;
                MTLPointerType *pointer = buffer.bufferPointerType;
                if (type == MTLDataTypePointer && pointer != nil)
                {
                    type = pointer.elementType;
                    members = pointer.elementStructType;
                    size = pointer.dataSize;
                    alignment = pointer.alignment;
                }
                printf("binding\t%s\tbuffer\t%s\t%lu\t%d\t%lu\t%lu\t%s\n", stage.UTF8String, binding.name.UTF8String, (unsigned long)binding.index, binding.used ? 1 : 0,
                    (unsigned long)size, (unsigned long)alignment, AccessName(binding.access));
                if (type == MTLDataTypeStruct && members != nil) PrintMembers(stage, binding.name, @"", 0, members);
                else printf("member\t%s\t%s\t\t0\t%s\t0\t0\n", stage.UTF8String, binding.name.UTF8String, TypeName(type).UTF8String);
                break;
            }
            case MTLBindingTypeTexture:
            {
                id<MTLTextureBinding> texture = (id<MTLTextureBinding>)binding;
                printf("binding\t%s\ttexture\t%s\t%lu\t%d\t%s\t%s\t%s\n", stage.UTF8String, binding.name.UTF8String, (unsigned long)binding.index, binding.used ? 1 : 0,
                    TextureTypeName(texture.textureType).UTF8String, AccessName(binding.access), TypeName(texture.textureDataType).UTF8String);
                break;
            }
            case MTLBindingTypeSampler:
                printf("binding\t%s\tsampler\t%s\t%lu\t%d\n", stage.UTF8String, binding.name.UTF8String, (unsigned long)binding.index, binding.used ? 1 : 0);
                break;
            case MTLBindingTypeObjectPayload:
            {
                // What an object function hands the mesh function: it has no index, and Metal reports its size.
                id<MTLObjectPayloadBinding> handed = (id<MTLObjectPayloadBinding>)binding;
                printf("binding\t%s\tpayload\t%s\t0\t%d\t%lu\t%lu\t%s\n", stage.UTF8String, binding.name.UTF8String, binding.used ? 1 : 0,
                    (unsigned long)handed.objectPayloadDataSize, (unsigned long)handed.objectPayloadAlignment, AccessName(binding.access));
                break;
            }
            case MTLBindingTypeInstanceAccelerationStructure:
                // The scene rays are traced in has the index of a buffer.
                printf("binding\t%s\tscene\t%s\t%lu\t%d\n", stage.UTF8String, binding.name.UTF8String, (unsigned long)binding.index, binding.used ? 1 : 0);
                break;
            default:
                printf("binding\t%s\tother\t%s\t%lu\t%d\n", stage.UTF8String, binding.name.UTF8String, (unsigned long)binding.index, binding.used ? 1 : 0);
                break;
        }
    }
}

static MTLVertexFormat FormatOf(NSString *name)
{
    NSDictionary<NSString *, NSNumber *> *formats = @{
        @"float": @(MTLVertexFormatFloat), @"float2": @(MTLVertexFormatFloat2), @"float3": @(MTLVertexFormatFloat3), @"float4": @(MTLVertexFormatFloat4),
        @"int": @(MTLVertexFormatInt), @"int2": @(MTLVertexFormatInt2), @"int3": @(MTLVertexFormatInt3), @"int4": @(MTLVertexFormatInt4),
        @"uint": @(MTLVertexFormatUInt), @"uint2": @(MTLVertexFormatUInt2), @"uint3": @(MTLVertexFormatUInt3), @"uint4": @(MTLVertexFormatUInt4) };
    NSNumber *format = formats[name];
    if (format == nil) Fail([@"unknown vertex format " stringByAppendingString:name]);
    return (MTLVertexFormat)format.unsignedIntegerValue;
}

static id<MTLFunction> Load(id<MTLDevice> device, NSString *file, NSString *name)
{
    NSData *bytes = [NSData dataWithContentsOfFile:file];
    if (bytes == nil) Fail([@"cannot read " stringByAppendingString:file]);
    dispatch_data_t data = dispatch_data_create(bytes.bytes, bytes.length, nil, DISPATCH_DATA_DESTRUCTOR_DEFAULT);
    NSError *error = nil;
    id<MTLLibrary> library = [device newLibraryWithData:data error:&error];
    if (library == nil) Fail([NSString stringWithFormat:@"Metal does not load the library %@: %@", file, error.localizedDescription]);
    id<MTLFunction> function = [library newFunctionWithName:name];
    if (function == nil) Fail([NSString stringWithFormat:@"the library %@ has no function %@; it has %@", file, name, [library.functionNames componentsJoinedByString:@", "]]);
    return function;
}

static id<MTLTexture> SolidTexture(id<MTLDevice> device, NSString *kind, NSArray<NSString *> *color)
{
    const NSUInteger size = 2;
    MTLTextureDescriptor *descriptor = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatRGBA8Unorm width:size height:size mipmapped:NO];
    NSUInteger slices = 1;
    NSUInteger depth = 1;
    if ([kind isEqualToString:@"3d"]) { descriptor.textureType = MTLTextureType3D; descriptor.depth = size; depth = size; }
    else if ([kind isEqualToString:@"cube"]) { descriptor.textureType = MTLTextureTypeCube; slices = 6; }
    else if ([kind isEqualToString:@"2darray"]) { descriptor.textureType = MTLTextureType2DArray; descriptor.arrayLength = 2; slices = 2; }
    else if (![kind isEqualToString:@"2d"]) Fail([@"unknown kind of texture " stringByAppendingString:kind]);
    descriptor.usage = MTLTextureUsageShaderRead;
    id<MTLTexture> texture = [device newTextureWithDescriptor:descriptor];
    if (texture == nil) Fail(@"no texture was made");

    uint8_t pixels[2 * 2 * 2 * 4];
    for (NSUInteger pixel = 0; pixel < size * size * depth; pixel++)
    {
        for (NSUInteger channel = 0; channel < 4; channel++) pixels[pixel * 4 + channel] = (uint8_t)[color[channel] intValue];
    }
    for (NSUInteger slice = 0; slice < slices; slice++)
    {
        [texture replaceRegion:MTLRegionMake3D(0, 0, 0, size, size, depth) mipmapLevel:0 slice:slice withBytes:pixels bytesPerRow:size * 4 bytesPerImage:size * size * 4];
    }
    return texture;
}

// The format of a texture a function writes, by the name the file of a shader has for it.
static MTLPixelFormat PixelFormatOf(NSString *format)
{
    NSDictionary<NSString *, NSNumber *> *formats = @{
        @"Rgba32Float": @(MTLPixelFormatRGBA32Float), @"Rgba16Float": @(MTLPixelFormatRGBA16Float), @"R32Float": @(MTLPixelFormatR32Float),
        @"Rgba8Unorm": @(MTLPixelFormatRGBA8Unorm), @"Rgba8Snorm": @(MTLPixelFormatRGBA8Snorm),
        @"Rgba32Int": @(MTLPixelFormatRGBA32Sint), @"Rgba16Int": @(MTLPixelFormatRGBA16Sint), @"Rgba8Int": @(MTLPixelFormatRGBA8Sint), @"R32Int": @(MTLPixelFormatR32Sint),
        @"Rgba32UInt": @(MTLPixelFormatRGBA32Uint), @"Rgba16UInt": @(MTLPixelFormatRGBA16Uint), @"Rgba8UInt": @(MTLPixelFormatRGBA8Uint), @"R32UInt": @(MTLPixelFormatR32Uint) };
    NSNumber *pixelFormat = formats[format];
    if (pixelFormat == nil) Fail([@"unknown format of a texture " stringByAppendingString:format]);
    return (MTLPixelFormat)pixelFormat.unsignedIntegerValue;
}

// The bytes of one texel of such a format.
static NSUInteger TexelBytes(MTLPixelFormat format)
{
    switch (format)
    {
        case MTLPixelFormatRGBA32Float: case MTLPixelFormatRGBA32Sint: case MTLPixelFormatRGBA32Uint: return 16;
        case MTLPixelFormatRGBA16Float: case MTLPixelFormatRGBA16Sint: case MTLPixelFormatRGBA16Uint: return 8;
        default: return 4;
    }
}

// A texture a function writes: of the format the shader names, which a program reads from the
// file of the shader, and made to be read and written by a shader. Nothing is put into it.
static id<MTLTexture> WrittenTexture(id<MTLDevice> device, NSString *kind, NSString *format)
{
    const NSUInteger size = 4;
    MTLTextureDescriptor *descriptor = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:PixelFormatOf(format) width:size height:size mipmapped:NO];
    if ([kind isEqualToString:@"3d"]) { descriptor.textureType = MTLTextureType3D; descriptor.depth = size; }
    else if ([kind isEqualToString:@"2darray"]) { descriptor.textureType = MTLTextureType2DArray; descriptor.arrayLength = 2; }
    else if (![kind isEqualToString:@"2d"]) Fail([@"unknown kind of texture " stringByAppendingString:kind]);
    descriptor.usage = MTLTextureUsageShaderRead | MTLTextureUsageShaderWrite;
    descriptor.storageMode = MTLStorageModePrivate;
    id<MTLTexture> texture = [device newTextureWithDescriptor:descriptor];
    if (texture == nil) Fail(@"no texture to write to was made");
    return texture;
}

static void PrintBytes(NSString *number, const uint8_t *bytes, NSUInteger length)
{
    printf("bytes\t%s\t", number.UTF8String);
    for (NSUInteger index = 0; index < length; index++) printf("%02x", bytes[index]);
    printf("\n");
}

// A texture of a compute function with what it starts with, which a copy from a buffer puts
// into it, and with the buffer its texels are copied into when the function has run. The
// layers of a texture of three dimensions and of an array lie one after the other.
@interface Image : NSObject
@property id<MTLTexture> texture;
@property id<MTLBuffer> start;
@property id<MTLBuffer> readBack;
@property NSString *number;
@property NSUInteger width, height, depth, layers, texel;
@end

@implementation Image
@end

static Image *MakeImage(id<MTLDevice> device, NSString *kind, MTLPixelFormat format, NSUInteger width, NSUInteger height, NSUInteger depth, BOOL written, NSString *file)
{
    Image *image = [[Image alloc] init];
    image.width = width;
    image.height = height;
    image.depth = 1;
    image.layers = 1;
    image.texel = TexelBytes(format);
    MTLTextureDescriptor *descriptor = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:format width:width height:height mipmapped:NO];
    if ([kind isEqualToString:@"3d"]) { descriptor.textureType = MTLTextureType3D; descriptor.depth = depth; image.depth = depth; }
    else if ([kind isEqualToString:@"2darray"]) { descriptor.textureType = MTLTextureType2DArray; descriptor.arrayLength = depth; image.layers = depth; }
    else if (![kind isEqualToString:@"2d"]) Fail([@"unknown kind of texture " stringByAppendingString:kind]);
    descriptor.usage = written ? MTLTextureUsageShaderRead | MTLTextureUsageShaderWrite : MTLTextureUsageShaderRead;
    descriptor.storageMode = MTLStorageModePrivate;
    image.texture = [device newTextureWithDescriptor:descriptor];
    if (image.texture == nil) Fail(@"no texture was made for the compute function");

    NSUInteger length = width * height * image.depth * image.layers * image.texel;
    image.start = [device newBufferWithLength:length options:MTLResourceStorageModeShared];
    memset(image.start.contents, 0, length);
    if (![file isEqualToString:@"-"])
    {
        NSData *bytes = [NSData dataWithContentsOfFile:file];
        if (bytes == nil || bytes.length != length) Fail([NSString stringWithFormat:@"the texels of %@ are not the %lu bytes of the texture", file, (unsigned long)length]);
        memcpy(image.start.contents, bytes.bytes, length);
    }
    if (written) image.readBack = [device newBufferWithLength:length options:MTLResourceStorageModeShared];
    return image;
}

// One acceleration structure: the device says how large it is, and a command of its own builds it.
static id<MTLAccelerationStructure> BuildStructure(id<MTLDevice> device, id<MTLCommandQueue> queue, MTLAccelerationStructureDescriptor *descriptor)
{
    MTLAccelerationStructureSizes sizes = [device accelerationStructureSizesWithDescriptor:descriptor];
    id<MTLAccelerationStructure> structure = [device newAccelerationStructureWithSize:sizes.accelerationStructureSize];
    id<MTLBuffer> scratch = [device newBufferWithLength:MAX(sizes.buildScratchBufferSize, (NSUInteger)16) options:MTLResourceStorageModePrivate];
    if (structure == nil || scratch == nil) Fail(@"Metal makes no acceleration structure of the size it named");
    id<MTLCommandBuffer> commands = [queue commandBuffer];
    id<MTLAccelerationStructureCommandEncoder> encoder = [commands accelerationStructureCommandEncoder];
    [encoder buildAccelerationStructure:structure descriptor:descriptor scratchBuffer:scratch scratchBufferOffset:0];
    [encoder endEncoding];
    [commands commit];
    [commands waitUntilCompleted];
    if (commands.status != MTLCommandBufferStatusCompleted) Fail([@"Metal did not build an acceleration structure: " stringByAppendingString:commands.error.localizedDescription ?: @"no reason given"]);
    return structure;
}

// The scene of a list: the primitive structures, which a function that traces has to be told it uses, and the structure of the
// instances, which is what the function is given. Nil, with a line "none", on a device that traces no rays.
static id<MTLAccelerationStructure> BuildScene(id<MTLDevice> device, NSArray<NSArray<NSString *> *> *geometries, NSArray<NSArray<NSString *> *> *instances, NSMutableArray<id<MTLAccelerationStructure>> *primitives)
{
    if (!device.supportsRaytracing)
    {
        printf("none\tthe Metal device of this Mac traces no rays\n");
        return nil;
    }
    id<MTLCommandQueue> queue = [device newCommandQueue];
    NSInteger count = 0;
    for (NSArray<NSString *> *geometry in geometries) count = MAX(count, geometry[1].integerValue + 1);
    for (NSInteger number = 0; number < count; number++)
    {
        NSMutableArray<MTLAccelerationStructureGeometryDescriptor *> *descriptors = [NSMutableArray array];
        for (NSArray<NSString *> *geometry in geometries)
        {
            if (geometry[1].integerValue != number) continue;
            NSData *bytes = [NSData dataWithContentsOfFile:geometry[4]];
            if (bytes == nil || bytes.length == 0) Fail([@"cannot read the numbers of a geometry: " stringByAppendingString:geometry[4]]);
            id<MTLBuffer> data = [device newBufferWithBytes:bytes.bytes length:bytes.length options:MTLResourceStorageModeShared];
            const BOOL opaque = geometry[3].integerValue != 0;
            if ([geometry[2] isEqualToString:@"boxes"])
            {
                MTLAccelerationStructureBoundingBoxGeometryDescriptor *boxes = [MTLAccelerationStructureBoundingBoxGeometryDescriptor descriptor];
                boxes.boundingBoxBuffer = data;
                boxes.boundingBoxStride = 24;
                boxes.boundingBoxCount = bytes.length / 24;
                boxes.opaque = opaque;
                [descriptors addObject:boxes];
            }
            else
            {
                MTLAccelerationStructureTriangleGeometryDescriptor *triangles = [MTLAccelerationStructureTriangleGeometryDescriptor descriptor];
                triangles.vertexBuffer = data;
                triangles.vertexStride = 12;
                triangles.triangleCount = bytes.length / 36;
                triangles.opaque = opaque;
                [descriptors addObject:triangles];
            }
        }
        MTLPrimitiveAccelerationStructureDescriptor *descriptor = [MTLPrimitiveAccelerationStructureDescriptor descriptor];
        descriptor.geometryDescriptors = descriptors;
        [primitives addObject:BuildStructure(device, queue, descriptor)];
        printf("bottom\n");
    }

    NSMutableData *described = [NSMutableData dataWithLength:MAX(instances.count, (NSUInteger)1) * sizeof(MTLAccelerationStructureUserIDInstanceDescriptor)];
    MTLAccelerationStructureUserIDInstanceDescriptor *each = (MTLAccelerationStructureUserIDInstanceDescriptor *)described.mutableBytes;
    for (NSUInteger index = 0; index < instances.count; index++)
    {
        NSArray<NSString *> *instance = instances[index];
        if (instance.count != 16) Fail(@"an instance of the list has no matrix of twelve numbers");
        if (instance[1].integerValue >= count) Fail(@"an instance names a structure the list does not have");
        // The matrix of the list is three rows of four, and Metal takes four columns of three.
        for (NSUInteger column = 0; column < 4; column++)
        {
            for (NSUInteger row = 0; row < 3; row++) each[index].transformationMatrix.columns[column].elements[row] = instance[4 + (row * 4) + column].floatValue;
        }
        each[index].options = MTLAccelerationStructureInstanceOptionNone;
        each[index].mask = (uint32_t)instance[3].integerValue;
        each[index].accelerationStructureIndex = (uint32_t)instance[1].integerValue;
        each[index].userID = (uint32_t)instance[2].integerValue;
    }
    MTLInstanceAccelerationStructureDescriptor *descriptor = [MTLInstanceAccelerationStructureDescriptor descriptor];
    descriptor.instancedAccelerationStructures = primitives;
    descriptor.instanceCount = instances.count;
    descriptor.instanceDescriptorBuffer = [device newBufferWithBytes:described.bytes length:described.length options:MTLResourceStorageModeShared];
    descriptor.instanceDescriptorType = MTLAccelerationStructureInstanceDescriptorTypeUserID;
    id<MTLAccelerationStructure> scene = BuildStructure(device, queue, descriptor);
    printf("top\n");
    return scene;
}

// Runs a compute function: the pipeline, what Metal reports about the function, what the list gives it, the groups, and what it wrote.
static void Compute(id<MTLDevice> device, id<MTLFunction> function, NSArray<NSArray<NSString *> *> *resources, MTLSize threads, MTLSize groups,
    NSArray<NSArray<NSString *> *> *geometries, NSArray<NSArray<NSString *> *> *instances)
{
    // A device that traces no rays is asked for no pipeline of a function that traces: Metal does not refuse one there, its compiler ends
    // ("Compilation failed due to an interrupted connection", on an AMD Radeon Pro 580X).
    for (NSArray<NSString *> *resource in resources)
    {
        if ([resource[0] isEqualToString:@"scene"] && !device.supportsRaytracing)
        {
            printf("none\tthe Metal device of this Mac traces no rays\n");
            return;
        }
    }

    NSError *error = nil;
    MTLComputePipelineReflection *reflection = nil;
    id<MTLComputePipelineState> pipeline = [device newComputePipelineStateWithFunction:function options:MTLPipelineOptionBindingInfo | MTLPipelineOptionBufferTypeInfo reflection:&reflection error:&error];
    if (pipeline == nil) Fail([@"Metal makes no compute pipeline of the function: " stringByAppendingString:error.localizedDescription]);
    printf("pipeline\n");
    printf("limit\t%lu\n", (unsigned long)pipeline.maxTotalThreadsPerThreadgroup);
    PrintBindings(@"compute", reflection.bindings);
    if (threads.width * threads.height * threads.depth > pipeline.maxTotalThreadsPerThreadgroup) Fail(@"the group has more threads than Metal runs in one group of this function");

    id<MTLCommandQueue> queue = [device newCommandQueue];
    id<MTLCommandBuffer> commands = [queue commandBuffer];
    NSMutableArray<Image *> *images = [NSMutableArray array];
    NSMutableArray<NSArray *> *bound = [NSMutableArray array];
    NSMutableArray<NSArray *> *written = [NSMutableArray array];
    NSMutableArray<id<MTLAccelerationStructure>> *primitives = [NSMutableArray array];
    for (NSArray<NSString *> *resource in resources)
    {
        NSString *kind = resource[0];
        NSNumber *index = @(resource[2].integerValue);
        if ([kind isEqualToString:@"scene"])
        {
            id<MTLAccelerationStructure> scene = BuildScene(device, geometries, instances, primitives);
            if (scene == nil) return;
            [bound addObject:@[ @"scene", index, scene ]];
        }
        else if ([kind isEqualToString:@"buffer"] || [kind isEqualToString:@"elements"])
        {
            BOOL read = [kind isEqualToString:@"buffer"];
            NSString *file = resource[read ? 3 : 4];
            NSData *bytes = [NSData dataWithContentsOfFile:file];
            if (bytes == nil || bytes.length == 0) Fail([@"cannot read the bytes of a buffer: " stringByAppendingString:file]);
            id<MTLBuffer> buffer = [device newBufferWithBytes:bytes.bytes length:bytes.length options:MTLResourceStorageModeShared];
            [bound addObject:@[ @"buffer", index, buffer ]];
            if (!read) [written addObject:@[ resource[3], buffer ]];
        }
        else if ([kind isEqualToString:@"texels"])
        {
            Image *image = MakeImage(device, @"2d", MTLPixelFormatRGBA8Unorm, (NSUInteger)resource[3].integerValue, (NSUInteger)resource[4].integerValue, 1, NO, resource[5]);
            [images addObject:image];
            [bound addObject:@[ @"texture", index, image.texture ]];
        }
        else if ([kind isEqualToString:@"image"])
        {
            Image *image = MakeImage(device, resource[4], PixelFormatOf(resource[5]), (NSUInteger)resource[6].integerValue, (NSUInteger)resource[7].integerValue, (NSUInteger)resource[8].integerValue, YES, resource[9]);
            image.number = resource[3];
            [images addObject:image];
            [bound addObject:@[ @"texture", index, image.texture ]];
        }
        else if ([kind isEqualToString:@"sampler"])
        {
            MTLSamplerDescriptor *plain = [[MTLSamplerDescriptor alloc] init];
            [bound addObject:@[ @"sampler", index, [device newSamplerStateWithDescriptor:plain] ]];
        }
        else Fail([@"a compute function is given no " stringByAppendingString:kind]);
    }

    // What the textures start with.
    id<MTLBlitCommandEncoder> fill = [commands blitCommandEncoder];
    for (Image *image in images)
    {
        NSUInteger layer = image.width * image.height * image.depth * image.texel;
        for (NSUInteger slice = 0; slice < image.layers; slice++)
        {
            [fill copyFromBuffer:image.start sourceOffset:slice * layer sourceBytesPerRow:image.width * image.texel sourceBytesPerImage:image.width * image.height * image.texel
                sourceSize:MTLSizeMake(image.width, image.height, image.depth) toTexture:image.texture destinationSlice:slice destinationLevel:0 destinationOrigin:MTLOriginMake(0, 0, 0)];
        }
    }
    [fill endEncoding];

    id<MTLComputeCommandEncoder> encoder = [commands computeCommandEncoder];
    [encoder setComputePipelineState:pipeline];
    for (NSArray *each in bound)
    {
        NSUInteger index = [each[1] unsignedIntegerValue];
        if ([each[0] isEqualToString:@"buffer"]) [encoder setBuffer:each[2] offset:0 atIndex:index];
        else if ([each[0] isEqualToString:@"texture"]) [encoder setTexture:each[2] atIndex:index];
        else if ([each[0] isEqualToString:@"scene"]) [encoder setAccelerationStructure:each[2] atBufferIndex:index];
        else [encoder setSamplerState:each[2] atIndex:index];
    }
    // The function reads the primitive structures through the scene, and Metal is told so.
    for (id<MTLAccelerationStructure> primitive in primitives) [encoder useResource:primitive usage:MTLResourceUsageRead];
    [encoder dispatchThreadgroups:groups threadsPerThreadgroup:threads];
    [encoder endEncoding];

    id<MTLBlitCommandEncoder> blit = [commands blitCommandEncoder];
    for (Image *image in images)
    {
        if (image.readBack == nil) continue;
        NSUInteger layer = image.width * image.height * image.depth * image.texel;
        for (NSUInteger slice = 0; slice < image.layers; slice++)
        {
            [blit copyFromTexture:image.texture sourceSlice:slice sourceLevel:0 sourceOrigin:MTLOriginMake(0, 0, 0) sourceSize:MTLSizeMake(image.width, image.height, image.depth)
                toBuffer:image.readBack destinationOffset:slice * layer destinationBytesPerRow:image.width * image.texel destinationBytesPerImage:image.width * image.height * image.texel];
        }
    }
    [blit endEncoding];
    [commands commit];
    [commands waitUntilCompleted];
    if (commands.status != MTLCommandBufferStatusCompleted) Fail([@"Metal did not run the compute function: " stringByAppendingString:commands.error.localizedDescription ?: @"no reason given"]);
    printf("dispatch\n");

    for (NSArray *each in written)
    {
        id<MTLBuffer> buffer = each[1];
        PrintBytes(each[0], (const uint8_t *)buffer.contents, buffer.length);
    }
    for (Image *image in images)
    {
        if (image.readBack != nil) PrintBytes(image.number, (const uint8_t *)image.readBack.contents, image.readBack.length);
    }
}

int main(int argc, const char **argv)
{
    @autoreleasepool
    {
        if (argc != 2) Fail(@"usage: devicecheck <list>");
        NSString *list = [NSString stringWithContentsOfFile:[NSString stringWithUTF8String:argv[1]] encoding:NSUTF8StringEncoding error:nil];
        if (list == nil) Fail(@"cannot read the list");

        id<MTLDevice> device = MTLCreateSystemDefaultDevice();
        if (device == nil)
        {
            NSArray<id<MTLDevice>> *devices = MTLCopyAllDevices();
            if (devices.count > 0) device = devices[0];
        }
        if (device == nil) Fail(@"this Mac gives the program no Metal device");
        printf("device\t%s\n", device.name.UTF8String);

        id<MTLFunction> vertexFunction = nil;
        id<MTLFunction> fragmentFunction = nil;
        id<MTLFunction> computeFunction = nil;
        id<MTLFunction> meshFunction = nil;
        id<MTLFunction> objectFunction = nil;
        MTLSize meshThreads = MTLSizeMake(1, 1, 1);
        MTLSize objectThreads = MTLSizeMake(1, 1, 1);
        MTLSize tasks = MTLSizeMake(1, 1, 1);
        NSUInteger payload = 0;
        MTLSize threads = MTLSizeMake(1, 1, 1);
        MTLSize groups = MTLSizeMake(1, 1, 1);
        NSUInteger colors = 1;
        BOOL depth = NO;
        MTLVertexDescriptor *vertexDescriptor = nil;
        NSMutableArray<NSArray<NSString *> *> *resources = [NSMutableArray array];
        NSMutableArray<NSArray<NSString *> *> *geometries = [NSMutableArray array];
        NSMutableArray<NSArray<NSString *> *> *instances = [NSMutableArray array];
        NSArray<NSString *> *factors = nil;
        NSString *winding = @"cw";
        NSString *partition = @"integer";

        for (NSString *line in [list componentsSeparatedByString:@"\n"])
        {
            NSArray<NSString *> *fields = [[line stringByTrimmingCharactersInSet:[NSCharacterSet characterSetWithCharactersInString:@"\r"]] componentsSeparatedByString:@"\t"];
            NSString *kind = fields[0];
            if (kind.length == 0) continue;
            if ([kind isEqualToString:@"library"])
            {
                id<MTLFunction> function = Load(device, fields[2], fields[3]);
                MTLFunctionType type = MTLFunctionTypeFragment;
                if ([fields[1] isEqualToString:@"vertex"]) { vertexFunction = function; type = MTLFunctionTypeVertex; }
                else if ([fields[1] isEqualToString:@"compute"]) { computeFunction = function; type = MTLFunctionTypeKernel; }
                else if ([fields[1] isEqualToString:@"mesh"]) { meshFunction = function; type = MTLFunctionTypeMesh; }
                else if ([fields[1] isEqualToString:@"object"]) { objectFunction = function; type = MTLFunctionTypeObject; }
                else fragmentFunction = function;
                if (function.functionType != type) Fail([NSString stringWithFormat:@"%@ is no %@ function", fields[3], fields[1]]);
                printf("function\t%s\t%s\n", fields[1].UTF8String, function.name.UTF8String);
            }
            else if ([kind isEqualToString:@"attribute"])
            {
                if (vertexDescriptor == nil) vertexDescriptor = [MTLVertexDescriptor vertexDescriptor];
                NSUInteger index = (NSUInteger)fields[1].integerValue;
                vertexDescriptor.attributes[index].format = FormatOf(fields[2]);
                vertexDescriptor.attributes[index].offset = (NSUInteger)fields[3].integerValue;
                vertexDescriptor.attributes[index].bufferIndex = (NSUInteger)fields[4].integerValue;
            }
            else if ([kind isEqualToString:@"vertices"])
            {
                if (vertexDescriptor == nil) vertexDescriptor = [MTLVertexDescriptor vertexDescriptor];
                NSUInteger index = (NSUInteger)fields[1].integerValue;
                vertexDescriptor.layouts[index].stride = (NSUInteger)fields[2].integerValue;
                vertexDescriptor.layouts[index].stepFunction = MTLVertexStepFunctionPerVertex;
                [resources addObject:@[ @"buffer", @"vertex", fields[1], fields[3] ]];
            }
            else if ([kind isEqualToString:@"colors"]) colors = (NSUInteger)fields[1].integerValue;
            else if ([kind isEqualToString:@"depth"]) depth = YES;
            else if ([kind isEqualToString:@"factors"]) factors = [fields subarrayWithRange:NSMakeRange(1, fields.count - 1)];
            else if ([kind isEqualToString:@"winding"]) winding = fields[1];
            else if ([kind isEqualToString:@"partition"]) partition = fields[1];
            else if ([kind isEqualToString:@"meshthreads"]) meshThreads = MTLSizeMake((NSUInteger)fields[1].integerValue, (NSUInteger)fields[2].integerValue, (NSUInteger)fields[3].integerValue);
            else if ([kind isEqualToString:@"objectthreads"]) objectThreads = MTLSizeMake((NSUInteger)fields[1].integerValue, (NSUInteger)fields[2].integerValue, (NSUInteger)fields[3].integerValue);
            else if ([kind isEqualToString:@"tasks"]) tasks = MTLSizeMake((NSUInteger)fields[1].integerValue, (NSUInteger)fields[2].integerValue, (NSUInteger)fields[3].integerValue);
            else if ([kind isEqualToString:@"payload"]) payload = (NSUInteger)fields[1].integerValue;
            else if ([kind isEqualToString:@"threads"]) threads = MTLSizeMake((NSUInteger)fields[1].integerValue, (NSUInteger)fields[2].integerValue, (NSUInteger)fields[3].integerValue);
            else if ([kind isEqualToString:@"dispatch"]) groups = MTLSizeMake((NSUInteger)fields[1].integerValue, (NSUInteger)fields[2].integerValue, (NSUInteger)fields[3].integerValue);
            else if ([kind isEqualToString:@"buffer"] || [kind isEqualToString:@"texture"] || [kind isEqualToString:@"written"] || [kind isEqualToString:@"sampler"]
                || [kind isEqualToString:@"elements"] || [kind isEqualToString:@"texels"] || [kind isEqualToString:@"image"] || [kind isEqualToString:@"scene"]) [resources addObject:fields];
            else if ([kind isEqualToString:@"geometry"]) [geometries addObject:fields];
            else if ([kind isEqualToString:@"instance"]) [instances addObject:fields];
            else Fail([@"unknown line of the list: " stringByAppendingString:line]);
        }

        // A compute function is a pipeline of its own.
        if (computeFunction != nil)
        {
            if (vertexFunction != nil || fragmentFunction != nil || meshFunction != nil || objectFunction != nil) Fail(@"the list names a compute function and another one");
            Compute(device, computeFunction, resources, threads, groups, geometries, instances);
            printf("done\n");
            return 0;
        }
        // A mesh function stands in place of the vertex function, and an object function runs before it.
        const BOOL mesh = meshFunction != nil;
        if (mesh && vertexFunction != nil) Fail(@"the list names a mesh function and a vertex function");
        if (objectFunction != nil && !mesh) Fail(@"the list names an object function and no mesh function");
        if (mesh && fragmentFunction == nil) Fail(@"the list names a mesh function and no fragment function");
        if (mesh && ![device supportsFamily:MTLGPUFamilyMetal3])
        {
            // A device has mesh shaders where it is of the family Metal 3: nothing is drawn on another one.
            printf("none\tthe Metal device of this Mac has no mesh shaders: it is no device of the family Metal 3\n");
            printf("done\n");
            return 0;
        }
        if (vertexFunction == nil && !mesh) Fail(@"the list names no vertex function");

        // What Metal says a vertex is made of.
        for (MTLVertexAttribute *attribute in vertexFunction.vertexAttributes)
        {
            printf("attribute\t%s\t%lu\t%s\t%d\n", attribute.name.UTF8String, (unsigned long)attribute.attributeIndex, TypeName(attribute.attributeType).UTF8String, attribute.active ? 1 : 0);
        }

        // The domain function of a patch: Metal knows the shape of the patch and its control points from the function.
        const BOOL patch = !mesh && vertexFunction.patchType != MTLPatchTypeNone;
        const BOOL quad = !mesh && vertexFunction.patchType == MTLPatchTypeQuad;
        if (patch)
        {
            printf("patch\t%s\t%ld\n", quad ? "quad" : "triangle", (long)vertexFunction.patchControlPointCount);
            if (vertexFunction.patchControlPointCount < 1) Fail(@"the domain function does not say how many control points its patch has");
        }

        // A shader with a vertex function alone is loaded and described, and not drawn with.
        if (fragmentFunction == nil)
        {
            printf("done\n");
            return 0;
        }

        // The scene rays are traced in, where a function has one: on a device that traces none nothing is drawn.
        NSMutableArray<id<MTLAccelerationStructure>> *primitives = [NSMutableArray array];
        id<MTLAccelerationStructure> scene = nil;
        for (NSArray<NSString *> *resource in resources)
        {
            if (![resource[0] isEqualToString:@"scene"] || scene != nil) continue;
            scene = BuildScene(device, geometries, instances, primitives);
            if (scene == nil)
            {
                printf("done\n");
                return 0;
            }
        }

        const NSUInteger size = 4;
        MTLRenderPipelineDescriptor *descriptor = [[MTLRenderPipelineDescriptor alloc] init];
        descriptor.vertexFunction = vertexFunction;
        descriptor.fragmentFunction = fragmentFunction;
        if (patch)
        {
            // The values of a vertex are those of a control point, and one set of factors is for every patch.
            for (NSUInteger index = 0; index < 31; index++)
            {
                if (vertexDescriptor != nil && vertexDescriptor.layouts[index].stride != 0) vertexDescriptor.layouts[index].stepFunction = MTLVertexStepFunctionPerPatchControlPoint;
            }
            descriptor.tessellationFactorFormat = MTLTessellationFactorFormatHalf;
            descriptor.tessellationFactorStepFunction = MTLTessellationFactorStepFunctionConstant;
            descriptor.tessellationControlPointIndexType = MTLTessellationControlPointIndexTypeNone;
            descriptor.maxTessellationFactor = 16;
            if ([winding isEqualToString:@"cw"]) descriptor.tessellationOutputWindingOrder = MTLWindingClockwise;
            else if ([winding isEqualToString:@"ccw"]) descriptor.tessellationOutputWindingOrder = MTLWindingCounterClockwise;
            else Fail([@"unknown winding " stringByAppendingString:winding]);
            if ([partition isEqualToString:@"integer"]) descriptor.tessellationPartitionMode = MTLTessellationPartitionModeInteger;
            else if ([partition isEqualToString:@"pow2"]) descriptor.tessellationPartitionMode = MTLTessellationPartitionModePow2;
            else if ([partition isEqualToString:@"odd"]) descriptor.tessellationPartitionMode = MTLTessellationPartitionModeFractionalOdd;
            else if ([partition isEqualToString:@"even"]) descriptor.tessellationPartitionMode = MTLTessellationPartitionModeFractionalEven;
            else Fail([@"unknown partition " stringByAppendingString:partition]);
        }
        descriptor.vertexDescriptor = vertexDescriptor;
        for (NSUInteger color = 0; color < colors; color++) descriptor.colorAttachments[color].pixelFormat = MTLPixelFormatRGBA32Float;
        if (depth) descriptor.depthAttachmentPixelFormat = MTLPixelFormatDepth32Float;

        NSError *error = nil;
        MTLRenderPipelineReflection *reflection = nil;
        id<MTLRenderPipelineState> pipeline = nil;
        if (mesh)
        {
            // The pipeline of a mesh function: the threads of a group of each function and the size of what one hands the other
            // are what the file of a shader says, since a program names them here.
            MTLMeshRenderPipelineDescriptor *meshDescriptor = [[MTLMeshRenderPipelineDescriptor alloc] init];
            meshDescriptor.objectFunction = objectFunction;
            meshDescriptor.meshFunction = meshFunction;
            meshDescriptor.fragmentFunction = fragmentFunction;
            meshDescriptor.payloadMemoryLength = payload;
            if (objectFunction != nil) meshDescriptor.maxTotalThreadsPerObjectThreadgroup = objectThreads.width * objectThreads.height * objectThreads.depth;
            meshDescriptor.maxTotalThreadsPerMeshThreadgroup = meshThreads.width * meshThreads.height * meshThreads.depth;
            for (NSUInteger color = 0; color < colors; color++) meshDescriptor.colorAttachments[color].pixelFormat = MTLPixelFormatRGBA32Float;
            if (depth) meshDescriptor.depthAttachmentPixelFormat = MTLPixelFormatDepth32Float;
            pipeline = [device newRenderPipelineStateWithMeshDescriptor:meshDescriptor options:MTLPipelineOptionBindingInfo | MTLPipelineOptionBufferTypeInfo reflection:&reflection error:&error];
            if (pipeline == nil) Fail([@"Metal makes no mesh render pipeline of the functions: " stringByAppendingString:error.localizedDescription]);
            printf("pipeline\n");
            printf("meshpipeline\t%lu\t%lu\t%lu\n", (unsigned long)pipeline.maxTotalThreadsPerObjectThreadgroup, (unsigned long)pipeline.maxTotalThreadsPerMeshThreadgroup, (unsigned long)pipeline.meshThreadExecutionWidth);
            if (objectFunction != nil) PrintBindings(@"object", reflection.objectBindings);
            PrintBindings(@"mesh", reflection.meshBindings);
            PrintBindings(@"fragment", reflection.fragmentBindings);
        }
        else
        {
            pipeline = [device newRenderPipelineStateWithDescriptor:descriptor options:MTLPipelineOptionBindingInfo | MTLPipelineOptionBufferTypeInfo reflection:&reflection error:&error];
            if (pipeline == nil) Fail([@"Metal makes no render pipeline of the two functions: " stringByAppendingString:error.localizedDescription]);
            printf("pipeline\n");
            PrintBindings(@"vertex", reflection.vertexBindings);
            PrintBindings(@"fragment", reflection.fragmentBindings);
        }

        MTLRenderPassDescriptor *pass = [MTLRenderPassDescriptor renderPassDescriptor];
        NSMutableArray<id<MTLTexture>> *targets = [NSMutableArray array];
        for (NSUInteger color = 0; color < colors; color++)
        {
            MTLTextureDescriptor *target = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatRGBA32Float width:size height:size mipmapped:NO];
            target.usage = MTLTextureUsageRenderTarget;
            target.storageMode = MTLStorageModePrivate;
            id<MTLTexture> texture = [device newTextureWithDescriptor:target];
            if (texture == nil) Fail(@"no texture to draw into was made");
            [targets addObject:texture];
            pass.colorAttachments[color].texture = texture;
            pass.colorAttachments[color].loadAction = MTLLoadActionClear;
            pass.colorAttachments[color].storeAction = MTLStoreActionStore;

            // A color no shader of the tests computes: a pixel that still has it was not drawn.
            pass.colorAttachments[color].clearColor = MTLClearColorMake(-1.0, -2.0, -3.0, -4.0);
        }
        if (depth)
        {
            MTLTextureDescriptor *target = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatDepth32Float width:size height:size mipmapped:NO];
            target.usage = MTLTextureUsageRenderTarget;
            target.storageMode = MTLStorageModePrivate;
            pass.depthAttachment.texture = [device newTextureWithDescriptor:target];
            pass.depthAttachment.loadAction = MTLLoadActionClear;
            pass.depthAttachment.storeAction = MTLStoreActionDontCare;
            pass.depthAttachment.clearDepth = 1.0;
        }

        id<MTLCommandQueue> queue = [device newCommandQueue];
        id<MTLCommandBuffer> commands = [queue commandBuffer];
        id<MTLRenderCommandEncoder> encoder = [commands renderCommandEncoderWithDescriptor:pass];
        [encoder setRenderPipelineState:pipeline];
        [encoder setCullMode:MTLCullModeNone];
        if (depth)
        {
            MTLDepthStencilDescriptor *always = [[MTLDepthStencilDescriptor alloc] init];
            always.depthCompareFunction = MTLCompareFunctionAlways;
            always.depthWriteEnabled = YES;
            [encoder setDepthStencilState:[device newDepthStencilStateWithDescriptor:always]];
        }
        for (NSArray<NSString *> *resource in resources)
        {
            BOOL ofVertex = [resource[1] isEqualToString:@"vertex"];
            BOOL ofMesh = [resource[1] isEqualToString:@"mesh"];
            BOOL ofObject = [resource[1] isEqualToString:@"object"];
            NSUInteger index = (NSUInteger)resource[2].integerValue;
            if ([resource[0] isEqualToString:@"scene"])
            {
                if (ofMesh || ofObject) Fail(@"the program gives a mesh and an object function no scene");
                if (ofVertex) [encoder setVertexAccelerationStructure:scene atBufferIndex:index];
                else [encoder setFragmentAccelerationStructure:scene atBufferIndex:index];
                for (id<MTLAccelerationStructure> primitive in primitives) [encoder useResource:primitive usage:MTLResourceUsageRead stages:ofVertex ? MTLRenderStageVertex : MTLRenderStageFragment];
            }
            else if ([resource[0] isEqualToString:@"buffer"])
            {
                NSData *bytes = [NSData dataWithContentsOfFile:resource[3]];
                if (bytes == nil || bytes.length == 0) Fail([@"cannot read the bytes of a buffer: " stringByAppendingString:resource[3]]);
                id<MTLBuffer> buffer = [device newBufferWithBytes:bytes.bytes length:bytes.length options:MTLResourceStorageModeShared];
                if (ofVertex) [encoder setVertexBuffer:buffer offset:0 atIndex:index];
                else if (ofMesh) [encoder setMeshBuffer:buffer offset:0 atIndex:index];
                else if (ofObject) [encoder setObjectBuffer:buffer offset:0 atIndex:index];
                else [encoder setFragmentBuffer:buffer offset:0 atIndex:index];
            }
            else if ([resource[0] isEqualToString:@"written"] || [resource[0] isEqualToString:@"texture"])
            {
                id<MTLTexture> texture = [resource[0] isEqualToString:@"written"] ? WrittenTexture(device, resource[3], resource[4]) : SolidTexture(device, resource[3], [resource subarrayWithRange:NSMakeRange(4, 4)]);
                if (ofVertex) [encoder setVertexTexture:texture atIndex:index];
                else if (ofMesh) [encoder setMeshTexture:texture atIndex:index];
                else if (ofObject) [encoder setObjectTexture:texture atIndex:index];
                else [encoder setFragmentTexture:texture atIndex:index];
            }
            else
            {
                MTLSamplerDescriptor *plain = [[MTLSamplerDescriptor alloc] init];
                id<MTLSamplerState> sampler = [device newSamplerStateWithDescriptor:plain];
                if (ofVertex) [encoder setVertexSamplerState:sampler atIndex:index];
                else if (ofMesh) [encoder setMeshSamplerState:sampler atIndex:index];
                else if (ofObject) [encoder setObjectSamplerState:sampler atIndex:index];
                else [encoder setFragmentSamplerState:sampler atIndex:index];
            }
        }
        if (mesh)
        {
            // No vertex is given: the groups of the object function run, or those of the mesh function where there is no other.
            [encoder drawMeshThreadgroups:tasks threadsPerObjectThreadgroup:objectThreads threadsPerMeshThreadgroup:meshThreads];
        }
        else if (patch)
        {
            // The factors: for a triangle three of its edges and one of its inside, for a quad four and two, each a float of half the size.
            const NSUInteger count = quad ? 6 : 4;
            if (factors != nil && factors.count != count) Fail(@"the list has another number of factors than the patch has");
            uint16_t halves[6];
            for (NSUInteger index = 0; index < count; index++) halves[index] = Half(factors == nil ? 1.0f : factors[index].floatValue);
            id<MTLBuffer> factorBuffer = [device newBufferWithBytes:halves length:count * sizeof(uint16_t) options:MTLResourceStorageModeShared];
            [encoder setTessellationFactorBuffer:factorBuffer offset:0 instanceStride:0];
            [encoder drawPatches:(NSUInteger)vertexFunction.patchControlPointCount patchStart:0 patchCount:1 patchIndexBuffer:nil patchIndexBufferOffset:0 instanceCount:1 baseInstance:0];
        }
        else
        {
            [encoder drawPrimitives:MTLPrimitiveTypeTriangle vertexStart:0 vertexCount:3];
        }
        [encoder endEncoding];

        // The pixels are copied into memory the program can read, which works on every Mac.
        NSMutableArray<id<MTLBuffer>> *copies = [NSMutableArray array];
        id<MTLBlitCommandEncoder> blit = [commands blitCommandEncoder];
        for (id<MTLTexture> texture in targets)
        {
            id<MTLBuffer> copy = [device newBufferWithLength:size * size * 16 options:MTLResourceStorageModeShared];
            [blit copyFromTexture:texture sourceSlice:0 sourceLevel:0 sourceOrigin:MTLOriginMake(0, 0, 0) sourceSize:MTLSizeMake(size, size, 1)
                toBuffer:copy destinationOffset:0 destinationBytesPerRow:size * 16 destinationBytesPerImage:size * size * 16];
            [copies addObject:copy];
        }
        [blit endEncoding];
        [commands commit];
        [commands waitUntilCompleted];
        if (commands.status != MTLCommandBufferStatusCompleted) Fail([@"Metal did not draw: " stringByAppendingString:commands.error.localizedDescription ?: @"no reason given"]);

        for (NSUInteger color = 0; color < colors; color++)
        {
            const float *pixels = (const float *)copies[color].contents;
            const float *middle = pixels + ((size / 2) * size + (size / 2)) * 4;
            printf("pixel\t%lu\t%.9g\t%.9g\t%.9g\t%.9g\n", (unsigned long)color, middle[0], middle[1], middle[2], middle[3]);
        }
        printf("done\n");
    }
    return 0;
}
