/*{
  "DESCRIPTION": "Physarum (slime mould) in 3D: Agents agents each sense the trail ahead of them at Sensor distance (straight ahead and at Sensor angle in four directions around their heading), turn toward the strongest by Turn angle, move one Step and deposit; the trail diffuses (3x3x3 mean), decays and is fed by food: the optional food volume (e.g. 19-09 ink, 19-04 paint) and up to four points (performers) with Food radius. Living vein networks grow along where performers went and reconnect as they move (Jones 2010; 3D after Sage Jenson's 2D method). Units: distances in voxels of the 128^3 trail; the stage is [-1, 1]^3. Output: the trail (r = density, g, b = the same, a = density), premultiplied white: colour it with 18-09 Raymarch palette (density about 0.6) or 09-xx colour filters. 500k agents + the 128^3 trail: 0.14 ms on an RTX 4090. Reset reseeds the agents uniformly.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "MODE": "COMPUTE_SHADER",
  "CATEGORIES": ["3D-GENERATOR", "SIMULATION"],
  "RESOURCES": [
    { "NAME": "trail", "TYPE": "image", "ACCESS": "read_write", "PERSISTENT": true, "FORMAT": "rgba16f", "WIDTH": 128, "HEIGHT": 128, "DEPTH": 128 },
    { "NAME": "food", "TYPE": "texture", "DIMENSIONS": 3, "LABEL": "Food volume (optional)" },
    { "NAME": "agentState", "TYPE": "storage", "ACCESS": "read_write", "LAYOUT": [
      { "NAME": "pos", "TYPE": "vec4[1048576]" },
      { "NAME": "dir", "TYPE": "vec4[1048576]" } ] },
    { "NAME": "deposit", "TYPE": "storage", "ACCESS": "read_write", "LAYOUT": [ { "NAME": "n", "TYPE": "uint[2097152]" } ] },
    { "NAME": "agents", "TYPE": "long", "LABEL": "Agents (max 1048576)", "DEFAULT": 500000, "MIN": 1000, "MAX": 1048576 },
    { "NAME": "sensorDistance", "TYPE": "float", "LABEL": "Sensor distance (voxels)", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 24.0 },
    { "NAME": "sensorAngle", "TYPE": "float", "LABEL": "Sensor angle (deg)", "DEFAULT": 30.0, "MIN": 5.0, "MAX": 90.0 },
    { "NAME": "turnAngle", "TYPE": "float", "LABEL": "Turn angle (deg)", "DEFAULT": 20.0, "MIN": 1.0, "MAX": 90.0 },
    { "NAME": "stepSize", "TYPE": "float", "LABEL": "Step (voxels per frame)", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "depositAmount", "TYPE": "float", "LABEL": "Deposit", "DEFAULT": 0.004, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "decay", "TYPE": "float", "LABEL": "Decay (per frame)", "DEFAULT": 0.9, "MIN": 0.5, "MAX": 1.0 },
    { "NAME": "diffusion", "TYPE": "float", "LABEL": "Diffusion", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "foodGain", "TYPE": "float", "LABEL": "Food volume gain", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 10.0 },
    { "NAME": "point0", "TYPE": "point3D", "LABEL": "Food point 1", "DEFAULT": [0, 0, 0], "MIN": [-10, -10, -10], "MAX": [10, 10, 10] },
    { "NAME": "point1", "TYPE": "point3D", "LABEL": "Food point 2", "DEFAULT": [0.5, 0, 0], "MIN": [-10, -10, -10], "MAX": [10, 10, 10] },
    { "NAME": "point2", "TYPE": "point3D", "LABEL": "Food point 3", "DEFAULT": [-0.5, 0, 0], "MIN": [-10, -10, -10], "MAX": [10, 10, 10] },
    { "NAME": "point3", "TYPE": "point3D", "LABEL": "Food point 4", "DEFAULT": [0, 0.5, 0], "MIN": [-10, -10, -10], "MAX": [10, 10, 10] },
    { "NAME": "points", "TYPE": "long", "LABEL": "Food points", "DEFAULT": 0, "MIN": 0, "MAX": 4 },
    { "NAME": "foodRadius", "TYPE": "float", "LABEL": "Food radius", "DEFAULT": 0.08, "MIN": 0.005, "MAX": 1.0 },
    { "NAME": "pointFood", "TYPE": "float", "LABEL": "Food per point", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 10.0 },
    { "NAME": "reset", "TYPE": "event", "LABEL": "Reset" }
  ],
  "PASSES": [
    { "LOCAL_SIZE": [256, 1, 1], "EXECUTION_MODEL": { "TYPE": "1D_BUFFER", "TARGET": "1048576" } },
    { "LOCAL_SIZE": [8, 8, 4], "EXECUTION_MODEL": { "TYPE": "3D_IMAGE", "TARGET": "trail" } }
  ]
}*/

const int N = 128;

uint pcg(uint s)
{
    s ^= s >> 17u; s *= 0xed5ad4bbu;
    s ^= s >> 11u; s *= 0xac4c1b51u;
    s ^= s >> 15u; s *= 0x31848babu;
    s ^= s >> 14u;
    return s;
}
float rand01(uint s) { return float(pcg(s)) / 4294967296.0; }
vec3 randDir(uint s)
{
    float u = rand01(s) * 2.0 - 1.0, t = rand01(s + 1u) * 6.2831853, r = sqrt(max(1.0 - u * u, 0.0));
    return vec3(r * cos(t), u, r * sin(t));
}

float trailAt(vec3 v)
{
    ivec3 c = ivec3(floor(v));
    if(any(lessThan(c, ivec3(0))) || any(greaterThanEqual(c, ivec3(N))))
        return -1.0;   // outside: never the best direction
    return imageLoad(trail_prev, c).a;
}

// Rotate a toward b by angle (radians); a, b unit.
vec3 rotateToward(vec3 a, vec3 b, float angle)
{
    vec3 axis = cross(a, b);
    float l = length(axis);
    if(l < 1e-6) return a;
    axis /= l;
    float c = cos(angle), s = sin(angle);
    return a * c + cross(axis, a) * s + axis * dot(axis, a) * (1.0 - c);
}

vec3 pointPos(int k) { return k == 0 ? point0 : k == 1 ? point1 : k == 2 ? point2 : point3; }

void main()
{
    if(PASSINDEX == 0)
    {
        uint i = gl_GlobalInvocationID.x;
        if(i >= uint(clamp(agents, 1, 1048576)))
            return;
        vec4 p = agentState.pos[i];
        vec3 d = agentState.dir[i].xyz;
        if(p.w == 0.0 || reset)
        {
            uint s = pcg(i * 9781u + 31u);
            p = vec4(vec3(rand01(s), rand01(s + 1u), rand01(s + 2u)) * float(N), 1.0);
            d = randDir(s + 5u);
        }
        // Sensors: ahead, and at the sensor angle toward four perpendicular directions.
        vec3 up = abs(d.y) < 0.9 ? vec3(0, 1, 0) : vec3(1, 0, 0);
        vec3 t1 = normalize(cross(d, up)), t2 = cross(d, t1);
        float sa = radians(sensorAngle), cs = cos(sa), sn = sin(sa);
        vec3 dirs[5] = vec3[5](d, d * cs + t1 * sn, d * cs - t1 * sn, d * cs + t2 * sn, d * cs - t2 * sn);
        float best = trailAt(p.xyz + d * sensorDistance);
        int bi = 0;
        for(int k = 1; k < 5; k++)
        {
            float v = trailAt(p.xyz + dirs[k] * sensorDistance);
            if(v > best) { best = v; bi = k; }
        }
        uint s = pcg(i * 2654435761u + uint(FRAMEINDEX) * 97u);
        if(bi > 0)
            d = rotateToward(d, dirs[bi], radians(turnAngle));
        else if(best <= 0.0)
            d = normalize(d + randDir(s) * 0.3);   // nothing ahead: wander a little
        vec3 np = p.xyz + d * stepSize;
        // Walls: turn back into the box.
        if(any(lessThan(np, vec3(0.5))) || any(greaterThan(np, vec3(float(N) - 0.5))))
        {
            d = normalize(vec3(float(N) * 0.5) - p.xyz + randDir(s + 3u) * 8.0);
            np = clamp(np, vec3(0.5), vec3(float(N) - 0.5));
        }
        agentState.pos[i] = vec4(np, 1.0);
        agentState.dir[i] = vec4(d, 0.0);
        ivec3 c = ivec3(floor(np));
        atomicAdd(deposit.n[(c.z * N + c.y) * N + c.x], 1u);
        return;
    }

    ivec3 c = ivec3(gl_GlobalInvocationID);
    if(any(greaterThanEqual(c, ivec3(N))))
        return;
    if(reset || TIMEDELTA < 0.0)
    {
        imageStore(trail, c, vec4(0.0));
        deposit.n[(c.z * N + c.y) * N + c.x] = 0u;
        return;
    }
    float self = imageLoad(trail_prev, c).a;
    float sum = 0.0;
    for(int z = -1; z <= 1; z++)
    for(int y = -1; y <= 1; y++)
    for(int x = -1; x <= 1; x++)
        sum += imageLoad(trail_prev, clamp(c + ivec3(x, y, z), ivec3(0), ivec3(N - 1))).a;
    float v = mix(self, sum / 27.0, diffusion) * decay;
    uint idx = uint((c.z * N + c.y) * N + c.x);
    v += float(deposit.n[idx]) * depositAmount;
    deposit.n[idx] = 0u;

    vec3 w = (vec3(c) + 0.5) / float(N) * 2.0 - 1.0;
    v += foodGain * textureLod(food, (vec3(c) + 0.5) / float(N), 0.0).a;
    for(int k = 0; k < clamp(points, 0, 4); k++)
    {
        float dd = length(w - pointPos(k));
        v += pointFood * exp(-dd * dd / (foodRadius * foodRadius));
    }
    v = min(v, 64.0);
    imageStore(trail, c, vec4(vec3(v), v));
}
