// The program the Metal tests of CS2X draw with (MetalDeviceTests). It is compiled by a test
// on a Mac ("xcrun clang -fobjc-arc -framework Metal -framework Foundation") and is no part
// of CS2X itself.
//
// It reads a list of what to draw with (the file its one argument names), loads the library
// of each stage as a program would (newLibraryWithData), makes a render pipeline of the two
// functions, draws one triangle into a texture of 4 by 4 pixels, and prints what Metal
// reports about the functions (the attributes of a vertex, the buffers with the place of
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
// What it prints is lines of the same kind, and "done" as the last one. An error is a line
// "error <text>" and exit code 1.

#import <Foundation/Foundation.h>
#import <Metal/Metal.h>

static void Fail(NSString *text)
{
    printf("error\t%s\n", [[text stringByReplacingOccurrencesOfString:@"\n" withString:@" "] UTF8String]);
    exit(1);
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

// A texture a function writes: of the format the shader names, which a program reads from the
// file of the shader, and made to be read and written by a shader. Nothing is put into it.
static id<MTLTexture> WrittenTexture(id<MTLDevice> device, NSString *kind, NSString *format)
{
    NSDictionary<NSString *, NSNumber *> *formats = @{
        @"Rgba32Float": @(MTLPixelFormatRGBA32Float), @"Rgba16Float": @(MTLPixelFormatRGBA16Float), @"R32Float": @(MTLPixelFormatR32Float),
        @"Rgba8Unorm": @(MTLPixelFormatRGBA8Unorm), @"Rgba8Snorm": @(MTLPixelFormatRGBA8Snorm),
        @"Rgba32Int": @(MTLPixelFormatRGBA32Sint), @"Rgba16Int": @(MTLPixelFormatRGBA16Sint), @"Rgba8Int": @(MTLPixelFormatRGBA8Sint), @"R32Int": @(MTLPixelFormatR32Sint),
        @"Rgba32UInt": @(MTLPixelFormatRGBA32Uint), @"Rgba16UInt": @(MTLPixelFormatRGBA16Uint), @"Rgba8UInt": @(MTLPixelFormatRGBA8Uint), @"R32UInt": @(MTLPixelFormatR32Uint) };
    NSNumber *pixelFormat = formats[format];
    if (pixelFormat == nil) Fail([@"unknown format of a texture " stringByAppendingString:format]);
    const NSUInteger size = 4;
    MTLTextureDescriptor *descriptor = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:(MTLPixelFormat)pixelFormat.unsignedIntegerValue width:size height:size mipmapped:NO];
    if ([kind isEqualToString:@"3d"]) { descriptor.textureType = MTLTextureType3D; descriptor.depth = size; }
    else if ([kind isEqualToString:@"2darray"]) { descriptor.textureType = MTLTextureType2DArray; descriptor.arrayLength = 2; }
    else if (![kind isEqualToString:@"2d"]) Fail([@"unknown kind of texture " stringByAppendingString:kind]);
    descriptor.usage = MTLTextureUsageShaderRead | MTLTextureUsageShaderWrite;
    descriptor.storageMode = MTLStorageModePrivate;
    id<MTLTexture> texture = [device newTextureWithDescriptor:descriptor];
    if (texture == nil) Fail(@"no texture to write to was made");
    return texture;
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
        NSUInteger colors = 1;
        BOOL depth = NO;
        MTLVertexDescriptor *vertexDescriptor = nil;
        NSMutableArray<NSArray<NSString *> *> *resources = [NSMutableArray array];

        for (NSString *line in [list componentsSeparatedByString:@"\n"])
        {
            NSArray<NSString *> *fields = [[line stringByTrimmingCharactersInSet:[NSCharacterSet characterSetWithCharactersInString:@"\r"]] componentsSeparatedByString:@"\t"];
            NSString *kind = fields[0];
            if (kind.length == 0) continue;
            if ([kind isEqualToString:@"library"])
            {
                id<MTLFunction> function = Load(device, fields[2], fields[3]);
                if ([fields[1] isEqualToString:@"vertex"]) vertexFunction = function; else fragmentFunction = function;
                if (function.functionType != ([fields[1] isEqualToString:@"vertex"] ? MTLFunctionTypeVertex : MTLFunctionTypeFragment)) Fail([NSString stringWithFormat:@"%@ is no %@ function", fields[3], fields[1]]);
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
            else if ([kind isEqualToString:@"buffer"] || [kind isEqualToString:@"texture"] || [kind isEqualToString:@"written"] || [kind isEqualToString:@"sampler"]) [resources addObject:fields];
            else Fail([@"unknown line of the list: " stringByAppendingString:line]);
        }
        if (vertexFunction == nil) Fail(@"the list names no vertex function");

        // What Metal says a vertex is made of.
        for (MTLVertexAttribute *attribute in vertexFunction.vertexAttributes)
        {
            printf("attribute\t%s\t%lu\t%s\t%d\n", attribute.name.UTF8String, (unsigned long)attribute.attributeIndex, TypeName(attribute.attributeType).UTF8String, attribute.active ? 1 : 0);
        }

        // A shader with a vertex function alone is loaded and described, and not drawn with.
        if (fragmentFunction == nil)
        {
            printf("done\n");
            return 0;
        }

        const NSUInteger size = 4;
        MTLRenderPipelineDescriptor *descriptor = [[MTLRenderPipelineDescriptor alloc] init];
        descriptor.vertexFunction = vertexFunction;
        descriptor.fragmentFunction = fragmentFunction;
        descriptor.vertexDescriptor = vertexDescriptor;
        for (NSUInteger color = 0; color < colors; color++) descriptor.colorAttachments[color].pixelFormat = MTLPixelFormatRGBA32Float;
        if (depth) descriptor.depthAttachmentPixelFormat = MTLPixelFormatDepth32Float;

        NSError *error = nil;
        MTLRenderPipelineReflection *reflection = nil;
        id<MTLRenderPipelineState> pipeline = [device newRenderPipelineStateWithDescriptor:descriptor options:MTLPipelineOptionBindingInfo | MTLPipelineOptionBufferTypeInfo reflection:&reflection error:&error];
        if (pipeline == nil) Fail([@"Metal makes no render pipeline of the two functions: " stringByAppendingString:error.localizedDescription]);
        printf("pipeline\n");
        PrintBindings(@"vertex", reflection.vertexBindings);
        PrintBindings(@"fragment", reflection.fragmentBindings);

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
            NSUInteger index = (NSUInteger)resource[2].integerValue;
            if ([resource[0] isEqualToString:@"buffer"])
            {
                NSData *bytes = [NSData dataWithContentsOfFile:resource[3]];
                if (bytes == nil || bytes.length == 0) Fail([@"cannot read the bytes of a buffer: " stringByAppendingString:resource[3]]);
                id<MTLBuffer> buffer = [device newBufferWithBytes:bytes.bytes length:bytes.length options:MTLResourceStorageModeShared];
                if (ofVertex) [encoder setVertexBuffer:buffer offset:0 atIndex:index]; else [encoder setFragmentBuffer:buffer offset:0 atIndex:index];
            }
            else if ([resource[0] isEqualToString:@"written"])
            {
                id<MTLTexture> texture = WrittenTexture(device, resource[3], resource[4]);
                if (ofVertex) [encoder setVertexTexture:texture atIndex:index]; else [encoder setFragmentTexture:texture atIndex:index];
            }
            else if ([resource[0] isEqualToString:@"texture"])
            {
                id<MTLTexture> texture = SolidTexture(device, resource[3], [resource subarrayWithRange:NSMakeRange(4, 4)]);
                if (ofVertex) [encoder setVertexTexture:texture atIndex:index]; else [encoder setFragmentTexture:texture atIndex:index];
            }
            else
            {
                MTLSamplerDescriptor *plain = [[MTLSamplerDescriptor alloc] init];
                id<MTLSamplerState> sampler = [device newSamplerStateWithDescriptor:plain];
                if (ofVertex) [encoder setVertexSamplerState:sampler atIndex:index]; else [encoder setFragmentSamplerState:sampler atIndex:index];
            }
        }
        [encoder drawPrimitives:MTLPrimitiveTypeTriangle vertexStart:0 vertexCount:3];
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
