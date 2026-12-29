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
    [Hlsl("RaytracingAccelerationStructure"), Glsl("accelerationStructureEXT"), Msl("raytracing::instance_acceleration_structure"), ShaderModel(6, 5), GlslVersion(460, 0), MetalVersion(2, 4)]
    public struct RaytracingAccelerationStructure
    {
    }

    /// <summary>
    /// A ray: where it starts, the direction it goes in, and the part of it that counts, from
    /// TMin to TMax in lengths of the direction. RayDesc in HLSL, which has the type itself; the
    /// two other languages are given a struct of the same fields.
    /// </summary>
    [Hlsl("RayDesc"), ShaderModel(6, 5), GlslVersion(460, 0), MetalVersion(2, 4)]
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
}
