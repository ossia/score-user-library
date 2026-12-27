/*{
  "DESCRIPTION": "Points to volume: voxelizes a point cloud or a POP pool (position, optional colour and lifetime) into a 128^3 premultiplied rgba16f volume that keeps a fading trail. Every point is splatted trilinearly into its 8 nearest voxels with integer atomics (16.16 fixed point, so millions of points cost a few hundredths of a millisecond); then each voxel becomes previous x 2^(-dt / Half-life) + Exposure x deposit. Dead particles (lifetime <= 0) are skipped. Box min .. Box max maps onto the volume (default the [-1, 1] stage). Colour: the point's colour x Tint (white when the geometry has none); Exposure is per frame, or per second with Per second. Feed a blur (06-02) for softer smoke, then a raymarch viewer (18-06) or 18-12 Layer Slabs.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "MODE": "COMPUTE_SHADER",
  "CATEGORIES": ["3D-GENERATOR", "PROJECTION"],
  "RESOURCES": [
    { "NAME": "points", "TYPE": "geometry", "RUNTIME": true, "ATTRIBUTES": [
      { "NAME": "position", "SEMANTIC": "position", "TYPE": "vec4", "ACCESS": "read_only" },
      { "NAME": "color", "SEMANTIC": "color", "TYPE": "vec4", "ACCESS": "read_only", "REQUIRED": false },
      { "NAME": "life", "SEMANTIC": "lifetime", "TYPE": "float", "ACCESS": "read_only", "REQUIRED": false }
    ] },
    { "NAME": "volOut", "TYPE": "image", "ACCESS": "read_write", "PERSISTENT": true, "FORMAT": "rgba16f", "WIDTH": 128, "HEIGHT": 128, "DEPTH": 128 },
    { "NAME": "accum", "TYPE": "storage", "ACCESS": "read_write", "LAYOUT": [ { "NAME": "v", "TYPE": "uint[8388608]" } ] },
    { "NAME": "boxMin", "TYPE": "point3D", "LABEL": "Box min", "DEFAULT": [-1, -1, -1], "MIN": [-100, -100, -100], "MAX": [100, 100, 100] },
    { "NAME": "boxMax", "TYPE": "point3D", "LABEL": "Box max", "DEFAULT": [1, 1, 1], "MIN": [-100, -100, -100], "MAX": [100, 100, 100] },
    { "NAME": "tint", "TYPE": "color", "LABEL": "Tint", "DEFAULT": [1, 1, 1, 1] },
    { "NAME": "exposure", "TYPE": "float", "LABEL": "Exposure", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 16.0 },
    { "NAME": "perSecond", "TYPE": "bool", "LABEL": "Per second", "DEFAULT": false },
    { "NAME": "halfLife", "TYPE": "float", "LABEL": "Half-life (s, 0 = no trail)", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 60.0 },
    { "NAME": "clear", "TYPE": "event", "LABEL": "Clear" }
  ],
  "PASSES": [
    { "LOCAL_SIZE": [128, 1, 1], "EXECUTION_MODEL": { "TYPE": "PER_VERTEX", "TARGET": "points" } },
    { "LOCAL_SIZE": [8, 8, 4], "EXECUTION_MODEL": { "TYPE": "3D_IMAGE", "TARGET": "volOut" } }
  ]
}*/

// accum holds 4 uint channels per voxel (r, g, b, a), 16.16 fixed point.
// Pass 0 adds every point into it; pass 1 resolves into the trail and clears it.

const int N = 128;
const float FIX = 65536.0;

uint voxelIndex(ivec3 c) { return uint((c.z * N + c.y) * N + c.x) * 4u; }

void deposit(ivec3 c, vec4 v)
{
    if(any(lessThan(c, ivec3(0))) || any(greaterThanEqual(c, ivec3(N))))
        return;
    uint b = voxelIndex(c);
    uvec4 q = uvec4(v * FIX + 0.5);
    if(q.a == 0u)
        return;
    atomicAdd(accum.v[b + 0u], q.r);
    atomicAdd(accum.v[b + 1u], q.g);
    atomicAdd(accum.v[b + 2u], q.b);
    atomicAdd(accum.v[b + 3u], q.a);
}

void main()
{
    if(PASSINDEX == 0)
    {
        uint i = gl_GlobalInvocationID.x;
        if(i >= uint(ISF_READ(points, position).length()) || clear)
            return;
        float lifeLeft = 1.0;
        if(ISF_HAS_ATTRIBUTE(points, life) && i < uint(ISF_READ(points, life).length()))
            lifeLeft = ISF_READ(points, life)[i];
        if(lifeLeft <= 0.0)
            return;
        vec3 tc = (ISF_READ(points, position)[i].xyz - boxMin) / max(boxMax - boxMin, vec3(1e-6));
        vec3 t = tc * float(N) - 0.5;
        if(any(lessThan(t, vec3(-1.0))) || any(greaterThan(t, vec3(float(N)))))
            return;
        vec4 col = tint;
        if(ISF_HAS_ATTRIBUTE(points, color) && i < uint(ISF_READ(points, color).length()))
            col *= ISF_READ(points, color)[i];
        float e = perSecond ? exposure * clamp(TIMEDELTA, 0.0, 0.1) : exposure;
        vec4 v = vec4(col.rgb * col.a, col.a) * e;
        ivec3 c0 = ivec3(floor(t));
        vec3 f = t - vec3(c0);
        for(int k = 0; k < 8; k++)
        {
            ivec3 o = ivec3(k & 1, (k >> 1) & 1, (k >> 2) & 1);
            vec3 w3 = mix(1.0 - f, f, vec3(o));
            deposit(c0 + o, v * (w3.x * w3.y * w3.z));
        }
        return;
    }

    ivec3 c = ivec3(gl_GlobalInvocationID);
    if(any(greaterThanEqual(c, ivec3(N))))
        return;
    uint b = voxelIndex(c);
    vec4 d = vec4(accum.v[b], accum.v[b + 1u], accum.v[b + 2u], accum.v[b + 3u]) / FIX;
    accum.v[b] = 0u; accum.v[b + 1u] = 0u; accum.v[b + 2u] = 0u; accum.v[b + 3u] = 0u;
    float keep = halfLife > 0.0 ? exp2(-clamp(TIMEDELTA, 0.0, 0.1) / halfLife) : 0.0;
    vec4 prev = clear || TIMEDELTA < 0.0 ? vec4(0.0) : imageLoad(volOut_prev, c);
    imageStore(volOut, c, prev * keep + d);
}
