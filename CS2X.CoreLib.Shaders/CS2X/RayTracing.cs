namespace CS2X
{
    // A ray that a shader traces itself, from a function of any stage: an inline ray query. The
    // scene is a field of the shader, which a program gives it as it gives it a texture, with
    // [Slot(n)]; the query is a local of a function. The types and their members are those of
    // HLSL, under its names, and each member says what it is in the two other languages:
    //
    // The scene. HLSL: RaytracingAccelerationStructure. GLSL: accelerationStructureEXT. MSL:
    // raytracing::instance_acceleration_structure, an acceleration structure of instances.
    //
    // The query. HLSL: RayQuery<RAY_FLAG_NONE>, from HLSL 6.5 on. GLSL: rayQueryEXT with the
    // functions of GL_EXT_ray_query, in GLSL 4.60 for Vulkan. MSL: raytracing::intersection_query
    // with the tags instancing and triangle_data, from MSL 2.4 on.
    //
    // Only what all three languages have is here. So a query cannot say its flags again, and has
    // no flag that skips a kind of primitive (a device of Vulkan has those by a feature alone).

    /// <summary>
    /// The scene a shader traces rays in: the acceleration structure of instances a program
    /// builds and gives the shader. A field of a shader, with [Slot(n)].
    /// RaytracingAccelerationStructure in HLSL.
    /// </summary>
    [Hlsl("RaytracingAccelerationStructure"), Glsl("accelerationStructureEXT"), Msl("raytracing::instance_acceleration_structure"), ShaderModel(6, 3), GlslVersion(460, 0), MetalVersion(2, 4)]
    public struct RaytracingAccelerationStructure
    {
    }

    /// <summary>
    /// A ray: where it starts, the direction it goes in, and the part of it that counts, from
    /// TMin to TMax in lengths of the direction. RayDesc in HLSL, which has the type itself; the
    /// two other languages are given a struct of the same fields.
    /// </summary>
    [Hlsl("RayDesc"), ShaderModel(6, 3), GlslVersion(460, 0), MetalVersion(2, 4)]
    public struct RayDesc
    {
        public Float3 Origin;
        public float TMin;
        public Float3 Direction;
        public float TMax;
    }

    /// <summary>
    /// What a ray takes and leaves out of what it meets (the RAY_FLAG values of HLSL that every
    /// language has). The values may be combined, but of ForceOpaque, ForceNonOpaque, CullOpaque
    /// and CullNonOpaque a ray has one at most: Direct3D and Vulkan do not allow two of them
    /// together, and what such a ray finds differs between devices. Nothing checks it.
    /// </summary>
    [System.Flags]
    public enum RayFlags
    {
        None = 0,

        /// <summary>Everything the ray meets is opaque: nothing is a candidate the shader has to decide on.</summary>
        ForceOpaque = 1,

        /// <summary>Nothing the ray meets is opaque: everything is a candidate the shader decides on.</summary>
        ForceNonOpaque = 2,

        /// <summary>The first hit ends the search, which is all a ray that asks "is anything there" needs.</summary>
        AcceptFirstHitAndEndSearch = 4,

#if !CS2X_METAL
        /// <summary>No closest hit function runs for what the ray hits: for a ray of the stages of ray tracing (TraceRay) that only asks whether anything is there. A ray query has no such function, and the value does nothing there.</summary>
        SkipClosestHitShader = 8,
#endif

        /// <summary>Triangles that face away from the ray are left out.</summary>
        CullBackFacingTriangles = 16,

        /// <summary>Triangles that face the ray are left out.</summary>
        CullFrontFacingTriangles = 32,

        /// <summary>What is opaque is left out.</summary>
        CullOpaque = 64,

        /// <summary>What is not opaque is left out.</summary>
        CullNonOpaque = 128
    }

    /// <summary>What a query stopped at while it proceeds (the CANDIDATE_TYPE of HLSL).</summary>
    public enum CandidateType
    {
        /// <summary>A triangle that is not opaque: the shader takes it with CommitNonOpaqueTriangleHit, or goes on.</summary>
        NonOpaqueTriangle = 0,

        /// <summary>A box of a primitive the shader intersects itself: it says where with CommitProceduralPrimitiveHit, or goes on.</summary>
        ProceduralPrimitive = 1
    }

    /// <summary>What a query has hit so far (the COMMITTED_STATUS of HLSL).</summary>
    public enum CommittedStatus
    {
        Nothing = 0,
        TriangleHit = 1,
        ProceduralPrimitiveHit = 2
    }

    /// <summary>
    /// One ray that a function traces through a scene itself. It is a local of a function:
    /// TraceRayInline starts it, Proceed goes on until it answers false, and the Committed
    /// members then say what the ray hit. While Proceed answers true the query stopped at
    /// something the shader has to decide on, which the Candidate members describe.
    /// RayQuery in HLSL.
    /// </summary>
    [Hlsl("RayQuery<RAY_FLAG_NONE>"), Glsl("rayQueryEXT"), Msl("raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data>"), ShaderModel(6, 5), GlslVersion(460, 0), MetalVersion(2, 4)]
    public struct RayQuery
    {
#if CS2X_SHADER
        /// <summary>Starts the ray. The mask is compared with the mask of each instance: an instance without a bit of it is left out.</summary>
        [Hlsl("TraceRayInline"), Glsl("rayQueryInitializeEXT($t, $1, uint($2), $3, $4.Origin, $4.TMin, $4.Direction, $4.TMax);"),
         Msl("raytracing::intersection_params p; p.force_opacity(($2 & 1) != 0 ? raytracing::forced_opacity::opaque : ($2 & 2) != 0 ? raytracing::forced_opacity::non_opaque : raytracing::forced_opacity::none); p.accept_any_intersection(($2 & 4) != 0); p.set_triangle_cull_mode(($2 & 16) != 0 ? raytracing::triangle_cull_mode::back : ($2 & 32) != 0 ? raytracing::triangle_cull_mode::front : raytracing::triangle_cull_mode::none); p.set_opacity_cull_mode(($2 & 64) != 0 ? raytracing::opacity_cull_mode::opaque : ($2 & 128) != 0 ? raytracing::opacity_cull_mode::non_opaque : raytracing::opacity_cull_mode::none); $t.reset(raytracing::ray($4.Origin, $4.Direction, $4.TMin, $4.TMax), $1, $3, p);")]
        public extern void TraceRayInline(RaytracingAccelerationStructure scene, RayFlags flags, uint mask, RayDesc ray);

        /// <summary>Goes on with the ray. True: the query stopped at a candidate. False: the ray is done.</summary>
        [Hlsl("Proceed"), Glsl("rayQueryProceedEXT($t)"), Msl("$t.next()")] public extern bool Proceed();

        /// <summary>Ends the ray where it is: Proceed then answers false.</summary>
        [Hlsl("Abort"), Glsl("rayQueryTerminateEXT($t)"), Msl("$t.abort()")] public extern void Abort();

        /// <summary>What the query stopped at.</summary>
        [Hlsl("CandidateType"), Glsl("int(rayQueryGetIntersectionTypeEXT($t, false))"), Msl("($t.get_candidate_intersection_type() == raytracing::intersection_type::triangle ? 0 : 1)")] public extern CandidateType CandidateType();

        /// <summary>What the ray has hit so far.</summary>
        [Hlsl("CommittedStatus"), Glsl("int(rayQueryGetIntersectionTypeEXT($t, true))"), Msl("($t.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : $t.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0)")] public extern CommittedStatus CommittedStatus();

        /// <summary>Takes the triangle the query stopped at as a hit.</summary>
        [Hlsl("CommitNonOpaqueTriangleHit"), Glsl("rayQueryConfirmIntersectionEXT($t)"), Msl("$t.commit_triangle_intersection()")] public extern void CommitNonOpaqueTriangleHit();

        /// <summary>Says that the ray hits the primitive the query stopped at, at this distance.</summary>
        [Hlsl("CommitProceduralPrimitiveHit"), Glsl("rayQueryGenerateIntersectionEXT($t, $1)"), Msl("$t.commit_bounding_box_intersection($1)")] public extern void CommitProceduralPrimitiveHit(float t);

        /// <summary>True where the primitive the query stopped at is not opaque.</summary>
        [Hlsl("CandidateProceduralPrimitiveNonOpaque"), Glsl("(!rayQueryGetIntersectionCandidateAABBOpaqueEXT($t))"), Msl("$t.is_candidate_non_opaque_bounding_box()")] public extern bool CandidateProceduralPrimitiveNonOpaque();

        // The ray itself.

        /// <summary>Where the ray starts, in the space of the scene.</summary>
        [Hlsl("WorldRayOrigin"), Glsl("rayQueryGetWorldRayOriginEXT($t)"), Msl("$t.get_world_space_ray_origin()")] public extern Float3 WorldRayOrigin();

        /// <summary>The direction of the ray, in the space of the scene.</summary>
        [Hlsl("WorldRayDirection"), Glsl("rayQueryGetWorldRayDirectionEXT($t)"), Msl("$t.get_world_space_ray_direction()")] public extern Float3 WorldRayDirection();

        /// <summary>The TMin the ray was started with.</summary>
        [Hlsl("RayTMin"), Glsl("rayQueryGetRayTMinEXT($t)"), Msl("$t.get_ray_min_distance()")] public extern float RayTMin();

        // What the query stopped at.

        /// <summary>The distance of the triangle the query stopped at, in lengths of the direction.</summary>
        [Hlsl("CandidateTriangleRayT"), Glsl("rayQueryGetIntersectionTEXT($t, false)"), Msl("$t.get_candidate_triangle_distance()")] public extern float CandidateTriangleRayT();

        /// <summary>The number of the instance among the instances of the scene, from 0.</summary>
        [Hlsl("CandidateInstanceIndex"), Glsl("uint(rayQueryGetIntersectionInstanceIdEXT($t, false))"), Msl("$t.get_candidate_instance_id()")] public extern uint CandidateInstanceIndex();

        /// <summary>The number the program gave the instance.</summary>
        [Hlsl("CandidateInstanceID"), Glsl("uint(rayQueryGetIntersectionInstanceCustomIndexEXT($t, false))"), Msl("$t.get_candidate_user_instance_id()")] public extern uint CandidateInstanceID();

        /// <summary>The number of the geometry in its instance, from 0.</summary>
        [Hlsl("CandidateGeometryIndex"), Glsl("uint(rayQueryGetIntersectionGeometryIndexEXT($t, false))"), Msl("$t.get_candidate_geometry_id()")] public extern uint CandidateGeometryIndex();

        /// <summary>The number of the primitive in its geometry, from 0.</summary>
        [Hlsl("CandidatePrimitiveIndex"), Glsl("uint(rayQueryGetIntersectionPrimitiveIndexEXT($t, false))"), Msl("$t.get_candidate_primitive_id()")] public extern uint CandidatePrimitiveIndex();

        /// <summary>Where the ray starts, in the space of the instance.</summary>
        [Hlsl("CandidateObjectRayOrigin"), Glsl("rayQueryGetIntersectionObjectRayOriginEXT($t, false)"), Msl("$t.get_candidate_ray_origin()")] public extern Float3 CandidateObjectRayOrigin();

        /// <summary>The direction of the ray, in the space of the instance.</summary>
        [Hlsl("CandidateObjectRayDirection"), Glsl("rayQueryGetIntersectionObjectRayDirectionEXT($t, false)"), Msl("$t.get_candidate_ray_direction()")] public extern Float3 CandidateObjectRayDirection();

        /// <summary>The matrix that takes a place of the instance to the scene: three rows of four.</summary>
        [Hlsl("CandidateObjectToWorld3x4"), Glsl("transpose(rayQueryGetIntersectionObjectToWorldEXT($t, false))"), Msl("$t.get_candidate_object_to_world_transform()")] public extern Float3x4 CandidateObjectToWorld3x4();

        /// <summary>The matrix that takes a place of the scene to the instance: three rows of four.</summary>
        [Hlsl("CandidateWorldToObject3x4"), Glsl("transpose(rayQueryGetIntersectionWorldToObjectEXT($t, false))"), Msl("$t.get_candidate_world_to_object_transform()")] public extern Float3x4 CandidateWorldToObject3x4();

        /// <summary>Where in the triangle the ray meets it: the weights of its second and its third corner. The first has what is left to 1.</summary>
        [Hlsl("CandidateTriangleBarycentrics"), Glsl("rayQueryGetIntersectionBarycentricsEXT($t, false)"), Msl("$t.get_candidate_triangle_barycentric_coord()")] public extern Float2 CandidateTriangleBarycentrics();

        /// <summary>True where the triangle faces the ray.</summary>
        [Hlsl("CandidateTriangleFrontFace"), Glsl("rayQueryGetIntersectionFrontFaceEXT($t, false)"), Msl("$t.is_candidate_triangle_front_facing()")] public extern bool CandidateTriangleFrontFace();

        // What the ray has hit.

        /// <summary>The distance of the hit, in lengths of the direction.</summary>
        [Hlsl("CommittedRayT"), Glsl("rayQueryGetIntersectionTEXT($t, true)"), Msl("$t.get_committed_distance()")] public extern float CommittedRayT();

        /// <summary>The number of the instance among the instances of the scene, from 0.</summary>
        [Hlsl("CommittedInstanceIndex"), Glsl("uint(rayQueryGetIntersectionInstanceIdEXT($t, true))"), Msl("$t.get_committed_instance_id()")] public extern uint CommittedInstanceIndex();

        /// <summary>The number the program gave the instance.</summary>
        [Hlsl("CommittedInstanceID"), Glsl("uint(rayQueryGetIntersectionInstanceCustomIndexEXT($t, true))"), Msl("$t.get_committed_user_instance_id()")] public extern uint CommittedInstanceID();

        /// <summary>The number of the geometry in its instance, from 0.</summary>
        [Hlsl("CommittedGeometryIndex"), Glsl("uint(rayQueryGetIntersectionGeometryIndexEXT($t, true))"), Msl("$t.get_committed_geometry_id()")] public extern uint CommittedGeometryIndex();

        /// <summary>The number of the primitive in its geometry, from 0.</summary>
        [Hlsl("CommittedPrimitiveIndex"), Glsl("uint(rayQueryGetIntersectionPrimitiveIndexEXT($t, true))"), Msl("$t.get_committed_primitive_id()")] public extern uint CommittedPrimitiveIndex();

        /// <summary>Where the ray starts, in the space of the instance.</summary>
        [Hlsl("CommittedObjectRayOrigin"), Glsl("rayQueryGetIntersectionObjectRayOriginEXT($t, true)"), Msl("$t.get_committed_ray_origin()")] public extern Float3 CommittedObjectRayOrigin();

        /// <summary>The direction of the ray, in the space of the instance.</summary>
        [Hlsl("CommittedObjectRayDirection"), Glsl("rayQueryGetIntersectionObjectRayDirectionEXT($t, true)"), Msl("$t.get_committed_ray_direction()")] public extern Float3 CommittedObjectRayDirection();

        /// <summary>The matrix that takes a place of the instance to the scene: three rows of four.</summary>
        [Hlsl("CommittedObjectToWorld3x4"), Glsl("transpose(rayQueryGetIntersectionObjectToWorldEXT($t, true))"), Msl("$t.get_committed_object_to_world_transform()")] public extern Float3x4 CommittedObjectToWorld3x4();

        /// <summary>The matrix that takes a place of the scene to the instance: three rows of four.</summary>
        [Hlsl("CommittedWorldToObject3x4"), Glsl("transpose(rayQueryGetIntersectionWorldToObjectEXT($t, true))"), Msl("$t.get_committed_world_to_object_transform()")] public extern Float3x4 CommittedWorldToObject3x4();

        /// <summary>Where in the triangle the ray hit it: the weights of its second and its third corner. The first has what is left to 1.</summary>
        [Hlsl("CommittedTriangleBarycentrics"), Glsl("rayQueryGetIntersectionBarycentricsEXT($t, true)"), Msl("$t.get_committed_triangle_barycentric_coord()")] public extern Float2 CommittedTriangleBarycentrics();

        /// <summary>True where the triangle that was hit faces the ray.</summary>
        [Hlsl("CommittedTriangleFrontFace"), Glsl("rayQueryGetIntersectionFrontFaceEXT($t, true)"), Msl("$t.is_committed_triangle_front_facing()")] public extern bool CommittedTriangleFrontFace();
#else
        private const string NotOnTheCpu = "A ray cannot be traced on the CPU.";

        public void TraceRayInline(RaytracingAccelerationStructure scene, RayFlags flags, uint mask, RayDesc ray) { throw new System.NotSupportedException(NotOnTheCpu); }
        public bool Proceed() { throw new System.NotSupportedException(NotOnTheCpu); }
        public void Abort() { throw new System.NotSupportedException(NotOnTheCpu); }
        public CandidateType CandidateType() { throw new System.NotSupportedException(NotOnTheCpu); }
        public CommittedStatus CommittedStatus() { throw new System.NotSupportedException(NotOnTheCpu); }
        public void CommitNonOpaqueTriangleHit() { throw new System.NotSupportedException(NotOnTheCpu); }
        public void CommitProceduralPrimitiveHit(float t) { throw new System.NotSupportedException(NotOnTheCpu); }
        public bool CandidateProceduralPrimitiveNonOpaque() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 WorldRayOrigin() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 WorldRayDirection() { throw new System.NotSupportedException(NotOnTheCpu); }
        public float RayTMin() { throw new System.NotSupportedException(NotOnTheCpu); }
        public float CandidateTriangleRayT() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CandidateInstanceIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CandidateInstanceID() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CandidateGeometryIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CandidatePrimitiveIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 CandidateObjectRayOrigin() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 CandidateObjectRayDirection() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3x4 CandidateObjectToWorld3x4() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3x4 CandidateWorldToObject3x4() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float2 CandidateTriangleBarycentrics() { throw new System.NotSupportedException(NotOnTheCpu); }
        public bool CandidateTriangleFrontFace() { throw new System.NotSupportedException(NotOnTheCpu); }
        public float CommittedRayT() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CommittedInstanceIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CommittedInstanceID() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CommittedGeometryIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public uint CommittedPrimitiveIndex() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 CommittedObjectRayOrigin() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3 CommittedObjectRayDirection() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3x4 CommittedObjectToWorld3x4() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float3x4 CommittedWorldToObject3x4() { throw new System.NotSupportedException(NotOnTheCpu); }
        public Float2 CommittedTriangleBarycentrics() { throw new System.NotSupportedException(NotOnTheCpu); }
        public bool CommittedTriangleFrontFace() { throw new System.NotSupportedException(NotOnTheCpu); }
#endif
    }

#if !CS2X_METAL
    /// <summary>
    /// What is known of the place a ray met a triangle, which a closest hit and an any hit
    /// function of a hit group for triangles are given: the weights of the second and the third
    /// corner (the first has what is left of 1). BuiltInTriangleIntersectionAttributes in HLSL,
    /// which has the type itself; GLSL is given a struct of the same field.
    /// </summary>
    [Hlsl("BuiltInTriangleIntersectionAttributes"), ShaderModel(6, 3), GlslVersion(460, 0)]
    public struct BuiltInTriangleIntersectionAttributes
    {
        [Hlsl("barycentrics"), Glsl("Barycentrics")] public Float2 Barycentrics;
    }

    // The functions of the stages of ray tracing, under the names of HLSL. Which function of
    // which stage may call each is what HLSL says; CS2X refuses a call anywhere else.
    public abstract partial class Shader
    {
        /// <summary>What HitKind() is for a triangle that was met from its front (HIT_KIND_TRIANGLE_FRONT_FACE).</summary>
        public const uint HitKindTriangleFrontFace = 254;

        /// <summary>What HitKind() is for a triangle that was met from its back (HIT_KIND_TRIANGLE_BACK_FACE).</summary>
        public const uint HitKindTriangleBackFace = 255;

#if CS2X_SHADER
        /// <summary>
        /// Sends a ray into a scene and returns when the functions that ran for it have. In a ray
        /// generation, a closest hit and a miss function. The scene is a field of the shader; the
        /// mask chooses instances; the two numbers behind it and the hit group of the geometry
        /// the program gave say which hit group runs (the first is added, the second multiplied
        /// by the index of the geometry); the next is the number of the miss function; the
        /// payload is a local whose struct is marked [RayPayload], and holds what those
        /// functions wrote when the call returns. (TraceRay of HLSL, traceRayEXT of GLSL.)
        /// </summary>
        [Hlsl("TraceRay"), Glsl("traceRayEXT"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern void TraceRay<T>(RaytracingAccelerationStructure scene, RayFlags flags, uint instanceInclusionMask, uint rayContributionToHitGroupIndex, uint multiplierForGeometryContributionToHitGroupIndex, uint missShaderIndex, RayDesc ray, ref T payload) where T : struct;

        /// <summary>
        /// Calls the callable function with this number and returns when it has. In a ray
        /// generation, a closest hit, a miss and a callable function. The struct is a local, and
        /// holds what the function wrote when the call returns. (CallShader of HLSL,
        /// executeCallableEXT of GLSL.)
        /// </summary>
        [Hlsl("CallShader"), Glsl("executeCallableEXT"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern void CallShader<T>(uint shaderIndex, ref T parameter) where T : struct;

        /// <summary>
        /// In an intersection function: the ray meets the geometry at this distance, with this
        /// kind of hit (0 to 127) and these attributes, which the any hit and the closest hit
        /// function of the hit group are given. True when the hit was taken: it lies in the part
        /// of the ray that counts and the any hit function did not leave it out.
        /// (ReportHit of HLSL, reportIntersectionEXT of GLSL.)
        /// </summary>
        [Hlsl("ReportHit"), Glsl("reportIntersectionEXT"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern bool ReportHit<T>(float distance, uint hitKind, T attributes) where T : struct;

        /// <summary>
        /// In an any hit function itself: leaves this hit out and ends the function. What the
        /// function wrote into the payload stays. (IgnoreHit of HLSL, ignoreIntersectionEXT of GLSL.)
        /// </summary>
        [Hlsl("IgnoreHit"), Glsl("ignoreIntersectionEXT"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern void IgnoreHit();

        /// <summary>
        /// In an any hit function itself: takes this hit, ends the function and the search for
        /// nearer ones. What the function wrote into the payload stays.
        /// (AcceptHitAndEndSearch of HLSL, terminateRayEXT of GLSL.)
        /// </summary>
        [Hlsl("AcceptHitAndEndSearch"), Glsl("terminateRayEXT"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern void AcceptHitAndEndSearch();

        /// <summary>Which run of the grid of ray generation functions this is. In every stage of ray tracing.</summary>
        [Hlsl("DispatchRaysIndex"), Glsl("uvec3(gl_LaunchIDEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern UInt3 DispatchRaysIndex();

        /// <summary>How many runs the grid has in each direction. In every stage of ray tracing.</summary>
        [Hlsl("DispatchRaysDimensions"), Glsl("uvec3(gl_LaunchSizeEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern UInt3 DispatchRaysDimensions();

        /// <summary>Where the ray starts, in the space of the scene. In an intersection, an any hit, a closest hit and a miss function.</summary>
        [Hlsl("WorldRayOrigin"), Glsl("vec3(gl_WorldRayOriginEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3 WorldRayOrigin();

        /// <summary>The direction of the ray, in the space of the scene. In an intersection, an any hit, a closest hit and a miss function.</summary>
        [Hlsl("WorldRayDirection"), Glsl("vec3(gl_WorldRayDirectionEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3 WorldRayDirection();

        /// <summary>Where the part of the ray that counts begins. In an intersection, an any hit, a closest hit and a miss function.</summary>
        [Hlsl("RayTMin"), Glsl("float(gl_RayTminEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern float RayTMin();

        /// <summary>
        /// Where the part of the ray that counts ends now: in an intersection function the
        /// nearest hit so far, in an any hit function the hit it is asked about, in a closest hit
        /// function the hit, in a miss function the end the ray was given.
        /// </summary>
        [Hlsl("RayTCurrent"), Glsl("float(gl_RayTmaxEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern float RayTCurrent();

        /// <summary>
        /// The flags the ray was traced with, as a number (RayFlags() of HLSL, which a method of
        /// C# cannot be named beside the enum). In an intersection, an any hit, a closest hit and
        /// a miss function.
        /// </summary>
        [Hlsl("RayFlags"), Glsl("uint(gl_IncomingRayFlagsEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern uint IncomingRayFlags();

        /// <summary>The place of the instance in the order the program gave the scene. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("InstanceIndex"), Glsl("uint(gl_InstanceID)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern uint InstanceIndex();

        /// <summary>The number the program gave the instance. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("InstanceID"), Glsl("uint(gl_InstanceCustomIndexEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern uint InstanceID();

        /// <summary>The place of the geometry in its structure. In an intersection, an any hit and a closest hit function. From HLSL 6.5 on.</summary>
        [Hlsl("GeometryIndex"), Glsl("uint(gl_GeometryIndexEXT)"), ShaderModel(6, 5), GlslVersion(460, 0)]
        public static extern uint GeometryIndex();

        /// <summary>The place of the triangle or the box in its geometry. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("PrimitiveIndex"), Glsl("uint(gl_PrimitiveID)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern uint PrimitiveIndex();

        /// <summary>Where the ray starts, in the space of the instance. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("ObjectRayOrigin"), Glsl("vec3(gl_ObjectRayOriginEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3 ObjectRayOrigin();

        /// <summary>The direction of the ray, in the space of the instance. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("ObjectRayDirection"), Glsl("vec3(gl_ObjectRayDirectionEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3 ObjectRayDirection();

        /// <summary>The matrix from the space of the instance to the space of the scene. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("ObjectToWorld3x4"), Glsl("transpose(gl_ObjectToWorldEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3x4 ObjectToWorld3x4();

        /// <summary>The matrix from the space of the scene to the space of the instance. In an intersection, an any hit and a closest hit function.</summary>
        [Hlsl("WorldToObject3x4"), Glsl("transpose(gl_WorldToObjectEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern Float3x4 WorldToObject3x4();

        /// <summary>
        /// The kind of the hit: HitKindTriangleFrontFace or HitKindTriangleBackFace for a
        /// triangle, and for a box the number its intersection function reported. In an any hit
        /// and a closest hit function.
        /// </summary>
        [Hlsl("HitKind"), Glsl("uint(gl_HitKindEXT)"), ShaderModel(6, 3), GlslVersion(460, 0)]
        public static extern uint HitKind();
#else
        private const string StagesNotOnTheCpu = "The stages of ray tracing cannot run on the CPU.";

        public static void TraceRay<T>(RaytracingAccelerationStructure scene, RayFlags flags, uint instanceInclusionMask, uint rayContributionToHitGroupIndex, uint multiplierForGeometryContributionToHitGroupIndex, uint missShaderIndex, RayDesc ray, ref T payload) where T : struct { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static void CallShader<T>(uint shaderIndex, ref T parameter) where T : struct { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static bool ReportHit<T>(float distance, uint hitKind, T attributes) where T : struct { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static void IgnoreHit() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static void AcceptHitAndEndSearch() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static UInt3 DispatchRaysIndex() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static UInt3 DispatchRaysDimensions() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3 WorldRayOrigin() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3 WorldRayDirection() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static float RayTMin() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static float RayTCurrent() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint IncomingRayFlags() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint InstanceIndex() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint InstanceID() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint GeometryIndex() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint PrimitiveIndex() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3 ObjectRayOrigin() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3 ObjectRayDirection() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3x4 ObjectToWorld3x4() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static Float3x4 WorldToObject3x4() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
        public static uint HitKind() { throw new System.NotSupportedException(StagesNotOnTheCpu); }
#endif
    }
#endif
}
