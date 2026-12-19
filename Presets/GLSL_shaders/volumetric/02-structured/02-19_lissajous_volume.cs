/*{
  "DESCRIPTION": "3D Lissajous volume: density is distance to a parametric Lissajous space curve. Twisted ribbons.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "MODE": "COMPUTE_SHADER",
  "CATEGORIES": [
    "3D-GENERATOR",
    "STRUCTURED"
  ],
  "RESOURCES": [
    {
      "NAME": "a",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 12.0,
      "LABEL": "a"
    },
    {
      "NAME": "b",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0,
      "LABEL": "b"
    },
    {
      "NAME": "c",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 1.0,
      "MAX": 12.0,
      "LABEL": "c"
    },
    {
      "NAME": "radius",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.01,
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
// radius * 1.2 from every voxel of the block, where the falloff is already 0, so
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
    for(uint i = gl_LocalInvocationIndex; i <= uint(N); i += threads){
        float t = 6.2831853 * float(i)/float(N) + TIME*0.1;
        curve[i] = 0.9*vec3(sin(a*t), sin(b*t+1.5), sin(c*t+0.7));
    }
    if(gl_LocalInvocationIndex == 0u) nearCount = 0u;
    barrier();
    // Bounding sphere of this workgroup's voxel centres, in the [-1,1]^3 frame.
    vec3 blockLo = vec3(gl_WorkGroupID * gl_WorkGroupSize);
    vec3 blockHi = blockLo + vec3(gl_WorkGroupSize) - 1.0;
    vec3 blockC = ((blockLo + blockHi) * 0.5 + 0.5) / vec3(size) * 2.0 - 1.0;
    float blockR = length((blockHi - blockLo) / vec3(size));
    float reach = blockR + radius * 1.2;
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
    // distance, not point distance: sampled points alone leave the tube as a
    // string of separate beads once a*b*c is large).
    float dmin = 1e9;
    uint count = nearCount;
    for(uint k = 0u; k < count; k++){
        uint i = nearSeg[k];
        vec3 prevC = curve[i];
        vec3 ab = curve[i + 1u] - prevC;
        float h = clamp(dot(pc - prevC, ab) / max(dot(ab, ab), 1e-8), 0.0, 1.0);
        dmin = min(dmin, length(pc - prevC - ab * h));
    }
    float v = 1.0 - smoothstep(radius*0.8, radius*1.2, dmin);
    imageStore(volume, pos, vec4(vec3(v), 1.0));
}
