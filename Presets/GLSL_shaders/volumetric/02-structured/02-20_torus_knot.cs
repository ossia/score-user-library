/*{
  "DESCRIPTION": "(p,q) torus knot as a tube density: the curve winds p times around the central (Z) axis and q times around the torus tube, i.e. q times through the hole. p and q with no common factor give a single knot (2,3 = trefoil); otherwise the curve closes early into a torus link. Major radius sets the ring size, Tube radius the thickness of the drawn tube.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "MODE": "COMPUTE_SHADER",
  "CATEGORIES": [
    "3D-GENERATOR",
    "STRUCTURED"
  ],
  "RESOURCES": [
    {
      "NAME": "pWind",
      "TYPE": "long",
      "DEFAULT": 2,
      "MIN": 2,
      "MAX": 7,
      "LABEL": "p"
    },
    {
      "NAME": "qWind",
      "TYPE": "long",
      "DEFAULT": 3,
      "MIN": 2,
      "MAX": 7,
      "LABEL": "q"
    },
    {
      "NAME": "R",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.2,
      "MAX": 0.9,
      "LABEL": "Major radius"
    },
    {
      "NAME": "rad",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.02,
      "MAX": 0.3,
      "LABEL": "Tube radius"
    },
    {
      "NAME": "volume",
      "TYPE": "image",
      "ACCESS": "write_only",
      "WIDTH": "64",
      "HEIGHT": "64",
      "DEPTH": "64"
    }
  ],
  "PASSES": [
    {
      "LOCAL_SIZE": [
        4,
        4,
        4
      ],
      "EXECUTION_MODEL": {
        "TYPE": "3D_IMAGE",
        "TARGET": "volume"
      }
    }
  ]
}*/

// The N + 1 curve points are the same for every voxel: the workgroup computes
// them once into shared memory, keeps the segments that come within the tube's
// reach of its block of voxels, then each voxel only measures its distance to
// those (no early return before the barriers). A dropped segment is at least
// rad * 1.2 from every voxel of the block, where the falloff is already 0, so
// the result is the same as testing all N.
const int N = 256;
shared vec3 curve[N + 1];
shared uint nearCount;
shared uint nearSeg[N];

void main()
{
    ivec3 pos = ivec3(gl_GlobalInvocationID.xyz);
    ivec3 size = imageSize(volume);
    const uint threads = gl_WorkGroupSize.x * gl_WorkGroupSize.y * gl_WorkGroupSize.z;
    float P = float(pWind), Q = float(qWind);
    for(uint i = gl_LocalInvocationIndex; i <= uint(N); i += threads){
        float t = 6.2831853 * float(i)/float(N);
        curve[i] = vec3((R + 0.3*cos(Q*t))*cos(P*t),
                        (R + 0.3*cos(Q*t))*sin(P*t),
                        0.3*sin(Q*t));
    }
    if(gl_LocalInvocationIndex == 0u) nearCount = 0u;
    barrier();
    // Bounding sphere of this workgroup's voxel centres, in the [-1,1]^3 frame.
    vec3 blockLo = vec3(gl_WorkGroupID * gl_WorkGroupSize);
    vec3 blockHi = blockLo + vec3(gl_WorkGroupSize) - 1.0;
    vec3 blockC = ((blockLo + blockHi) * 0.5 + 0.5) / vec3(size) * 2.0 - 1.0;
    float blockR = length((blockHi - blockLo) / vec3(size));
    float reach = blockR + rad * 1.2;
    for(uint i = gl_LocalInvocationIndex; i < uint(N); i += threads){
        vec3 s0 = curve[i], ab = curve[i + 1u] - s0;
        float h = clamp(dot(blockC - s0, ab) / max(dot(ab, ab), 1e-8), 0.0, 1.0);
        if(length(blockC - s0 - ab * h) <= reach)
            nearSeg[atomicAdd(nearCount, 1u)] = i;
    }
    barrier();
    if(any(greaterThanEqual(pos, size))) return;
    vec3 p  = (vec3(pos) + 0.5) / vec3(size);   // [0,1]^3
    vec3 pc = p * 2.0 - 1.0;                     // [-1,1]^3

    // Distance to the closed polyline through the N + 1 samples (segment
    // distance, so the tube stays continuous at high windings).
    float dmin = 1e9;
    uint count = nearCount;
    for(uint k = 0u; k < count; k++){
        uint i = nearSeg[k];
        vec3 prevC = curve[i];
        vec3 ab = curve[i + 1u] - prevC;
        float h = clamp(dot(pc - prevC, ab) / max(dot(ab, ab), 1e-8), 0.0, 1.0);
        dmin = min(dmin, length(pc - prevC - ab * h));
    }
    float v = 1.0 - smoothstep(rad*0.8, rad*1.2, dmin);
    imageStore(volume, pos, vec4(vec3(v), 1.0));
}
