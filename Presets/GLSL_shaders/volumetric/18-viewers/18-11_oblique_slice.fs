/*{
  "DESCRIPTION": "Oblique slice: resample the 3D volume on an arbitrary plane and display it across the frame. The plane goes through Centre (volume coordinates, 0..1), moved by Offset along its normal; its orientation comes from Yaw / Pitch (the plane's normal, starting from +Z), from a Normal vector, or from one of the three axis-aligned presets, which lay the slice out like 18-01. Roll turns the slice in its plane, Pan and Zoom frame it (Zoom 1 shows one volume width across the shorter side of the frame). Proportions: Unit cube stretches the volume to a cube whatever its voxel counts; Cubic voxels gives it the shape of its voxel counts; Spacing scales the axes further, e.g. for anisotropic scans. Filtering: Trilinear (hardware), Nearest (the voxel each point falls in), or Cubic B-spline (Sigg & Hadwiger 2005, eight trilinear taps; smooth but slightly blurring). Slab: average, maximum or minimum over Slab samples spread across Slab thickness along the normal (thick-slab MIP / MinIP). Show picks the colour, or one channel or the luminance as grey; Range min / max remap that value (window / level). Outside the volume the frame shows Background (set its alpha to 0 for a transparent output), or the edge voxels with Clamp to edge. By default the stored (premultiplied) colour is shown opaque, as in 18-01; Use volume alpha composites it over Background instead. Show outline draws where the plane crosses the volume's faces.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "3D-VIEWER"
  ],
  "INPUTS": [
    { "NAME": "volume", "TYPE": "image", "DIMENSIONS": 3, "LABEL": "Volume" },
    { "NAME": "orientation", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1, 2, 3, 4], "LABELS": ["Yaw / pitch", "Normal vector", "X slice (YZ plane)", "Y slice (XZ plane)", "Z slice (XY plane)"], "LABEL": "Orientation" },
    { "NAME": "center", "TYPE": "point3D", "DEFAULT": [0.5, 0.5, 0.5], "MIN": [0, 0, 0], "MAX": [1, 1, 1], "LABEL": "Centre" },
    { "NAME": "offset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0, "LABEL": "Offset along normal" },
    { "NAME": "yaw", "TYPE": "float", "DEFAULT": 30.0, "MIN": -180.0, "MAX": 180.0, "LABEL": "Yaw (°, about Y)" },
    { "NAME": "pitch", "TYPE": "float", "DEFAULT": 20.0, "MIN": -90.0, "MAX": 90.0, "LABEL": "Pitch (°, about X)" },
    { "NAME": "normal", "TYPE": "point3D", "DEFAULT": [0.0, 0.0, 1.0], "MIN": [-1, -1, -1], "MAX": [1, 1, 1], "LABEL": "Normal vector" },
    { "NAME": "roll", "TYPE": "float", "DEFAULT": 0.0, "MIN": -180.0, "MAX": 180.0, "LABEL": "Roll (°, in plane)" },
    { "NAME": "pan", "TYPE": "point2D", "DEFAULT": [0.0, 0.0], "MIN": [-1, -1], "MAX": [1, 1], "LABEL": "Pan (in plane)" },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 20.0, "LABEL": "Zoom" },
    { "NAME": "keepAspect", "TYPE": "bool", "DEFAULT": true, "LABEL": "Square pixels (keep aspect)" },
    { "NAME": "flipX", "TYPE": "bool", "DEFAULT": false, "LABEL": "Flip horizontally" },
    { "NAME": "flipY", "TYPE": "bool", "DEFAULT": false, "LABEL": "Flip vertically" },
    { "NAME": "proportions", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1], "LABELS": ["Unit cube", "Cubic voxels"], "LABEL": "Proportions" },
    { "NAME": "spacing", "TYPE": "point3D", "DEFAULT": [1.0, 1.0, 1.0], "MIN": [0.01, 0.01, 0.01], "MAX": [10, 10, 10], "LABEL": "Spacing (x, y, z)" },
    { "NAME": "filtering", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1, 2], "LABELS": ["Trilinear", "Nearest", "Cubic B-spline"], "LABEL": "Filtering" },
    { "NAME": "slabMode", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1, 2, 3], "LABELS": ["Single plane", "Average", "Maximum (MIP)", "Minimum (MinIP)"], "LABEL": "Slab" },
    { "NAME": "slabThickness", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0, "LABEL": "Slab thickness" },
    { "NAME": "slabSamples", "TYPE": "long", "DEFAULT": 16, "MIN": 2, "MAX": 128, "LABEL": "Slab samples" },
    { "NAME": "channel", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1, 2, 3, 4, 5], "LABELS": ["Colour", "Alpha", "Red", "Green", "Blue", "Luminance"], "LABEL": "Show" },
    { "NAME": "rangeMin", "TYPE": "float", "DEFAULT": 0.0, "MIN": -10.0, "MAX": 10.0, "LABEL": "Range min" },
    { "NAME": "rangeMax", "TYPE": "float", "DEFAULT": 1.0, "MIN": -10.0, "MAX": 10.0, "LABEL": "Range max" },
    { "NAME": "outside", "TYPE": "long", "DEFAULT": 0, "VALUES": [0, 1], "LABELS": ["Background", "Clamp to edge"], "LABEL": "Outside the volume" },
    { "NAME": "useAlpha", "TYPE": "bool", "DEFAULT": false, "LABEL": "Use volume alpha" },
    { "NAME": "background", "TYPE": "color", "DEFAULT": [0.0, 0.0, 0.0, 1.0], "LABEL": "Background" },
    { "NAME": "showOutline", "TYPE": "bool", "DEFAULT": true, "LABEL": "Show outline" },
    { "NAME": "outlineColor", "TYPE": "color", "DEFAULT": [1.0, 0.75, 0.2, 1.0], "LABEL": "Outline colour" }
  ]
}*/

// Column-major rotations: column i is the image of axis i.
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1, 0, 0, 0, c, s, 0, -s, c); }
mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c, 0, -s, 0, 1, 0, s, 0, c); }

// The slice's in-plane axes u (frame x), v (frame y) and its normal n, in
// volume space. Every mode gives u = +X, v = +Y for the plane z = const.
void planeBasis(out vec3 u, out vec3 v, out vec3 n)
{
    if(orientation == 0)
    {
        mat3 R = rotY(radians(yaw)) * rotX(radians(pitch));
        u = R[0]; v = R[1]; n = R[2];
    }
    else if(orientation == 1)
    {
        n = length(normal) > 1e-6 ? normalize(normal) : vec3(0, 0, 1);
        // u horizontal (no Y component) unless the plane is horizontal.
        u = abs(n.y) > 0.9999 ? vec3(1, 0, 0) : normalize(cross(vec3(0, 1, 0), n));
        v = cross(n, u);
    }
    // The axis presets match 18-01's layout.
    else if(orientation == 2) { u = vec3(0, 1, 0); v = vec3(0, 0, 1); n = vec3(1, 0, 0); }
    else if(orientation == 3) { u = vec3(1, 0, 0); v = vec3(0, 0, 1); n = vec3(0, -1, 0); }
    else                      { u = vec3(1, 0, 0); v = vec3(0, 1, 0); n = vec3(0, 0, 1); }

    float r = radians(roll), c = cos(r), s = sin(r);
    vec3 ur = c * u + s * v;
    v = -s * u + c * v;
    u = ur;
}

vec4 fetchTrilinear(vec3 tc) { return textureLod(volume, tc, 0.0); }

vec4 fetchNearest(vec3 tc, ivec3 dims)
{
    ivec3 i = clamp(ivec3(floor(tc * vec3(dims))), ivec3(0), dims - 1);
    return texelFetch(volume, i, 0);
}

// Cubic B-spline from 8 trilinear taps (Sigg & Hadwiger, GPU Gems 2 ch. 20).
vec4 fetchCubic(vec3 tc, vec3 dims)
{
    vec3 coord = tc * dims - 0.5;
    vec3 i = floor(coord);
    vec3 f = coord - i;
    vec3 f2 = f * f, f3 = f2 * f;
    vec3 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0;
    vec3 w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
    vec3 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0;
    vec3 w3 = f3 / 6.0;
    vec3 g0 = w0 + w1;
    vec3 g1 = w2 + w3;
    vec3 a = (i - 0.5 + w1 / g0) / dims;
    vec3 b = (i + 1.5 + w3 / g1) / dims;

    vec4 c000 = textureLod(volume, vec3(a.x, a.y, a.z), 0.0);
    vec4 c100 = textureLod(volume, vec3(b.x, a.y, a.z), 0.0);
    vec4 c010 = textureLod(volume, vec3(a.x, b.y, a.z), 0.0);
    vec4 c110 = textureLod(volume, vec3(b.x, b.y, a.z), 0.0);
    vec4 c001 = textureLod(volume, vec3(a.x, a.y, b.z), 0.0);
    vec4 c101 = textureLod(volume, vec3(b.x, a.y, b.z), 0.0);
    vec4 c011 = textureLod(volume, vec3(a.x, b.y, b.z), 0.0);
    vec4 c111 = textureLod(volume, vec3(b.x, b.y, b.z), 0.0);

    vec4 y0 = mix(mix(c000, c100, g1.x), mix(c010, c110, g1.x), g1.y);
    vec4 y1 = mix(mix(c001, c101, g1.x), mix(c011, c111, g1.x), g1.y);
    return mix(y0, y1, g1.z);
}

// What one sample contributes: the stored RGBA for Colour, otherwise the
// chosen scalar as opaque grey, so that slab min / max act on that scalar.
vec4 sampleAt(vec3 tc, ivec3 idims)
{
    vec4 c;
    if(filtering == 1) c = fetchNearest(tc, idims);
    else if(filtering == 2) c = fetchCubic(tc, vec3(idims));
    else c = fetchTrilinear(tc);

    if(channel == 0) return c;
    float s;
    if(channel == 1) s = c.a;
    else if(channel == 2) s = c.r;
    else if(channel == 3) s = c.g;
    else if(channel == 4) s = c.b;
    else s = dot(c.rgb, vec3(0.2126, 0.7152, 0.0722));
    return vec4(vec3(s), 1.0);
}

bool insideVolume(vec3 tc) { return all(greaterThanEqual(tc, vec3(0.0))) && all(lessThanEqual(tc, vec3(1.0))); }

void main()
{
    ivec3 idims = max(textureSize(volume, 0), ivec3(1));
    vec3 dims = vec3(idims);

    // The volume's extent in plane units, longest axis = 1.
    vec3 ext = (proportions == 1 ? dims : vec3(1.0)) * max(spacing, vec3(1e-4));
    ext /= max(ext.x, max(ext.y, ext.z));

    vec3 u, v, n;
    planeBasis(u, v, n);

    // Frame position, centred, the shorter side spanning [-0.5, 0.5].
    vec2 s = isf_FragNormCoord - 0.5;
    if(flipX) s.x = -s.x;
    if(flipY) s.y = -s.y;
    if(keepAspect)
    {
        float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
        if(aspect > 1.0) s.x *= aspect;
        else s.y /= aspect;
    }
    vec2 q = pan + s / zoom;

    vec3 p = center * ext + offset * n + q.x * u + q.y * v;
    vec3 tc = p / ext;

    // Clamp to edge keeps every sample on the edge voxels' centres.
    bool clampEdge = outside == 1;
    vec3 lo = 0.5 / dims, hi = 1.0 - 0.5 / dims;

    vec4 c = vec4(0.0);
    bool hit = false;
    if(slabMode == 0 || slabThickness <= 0.0)
    {
        if(clampEdge || insideVolume(tc))
        {
            c = sampleAt(clampEdge ? clamp(tc, lo, hi) : tc, idims);
            hit = true;
        }
    }
    else
    {
        int N = max(slabSamples, 2);
        vec4 acc = slabMode == 3 ? vec4(1e30) : (slabMode == 2 ? vec4(-1e30) : vec4(0.0));
        int count = 0;
        for(int i = 0; i < N; i++)
        {
            float t = (float(i) / float(N - 1) - 0.5) * slabThickness;
            vec3 ts = (p + t * n) / ext;
            if(!clampEdge && !insideVolume(ts))
                continue;
            vec4 x = sampleAt(clampEdge ? clamp(ts, lo, hi) : ts, idims);
            if(slabMode == 1) acc += x;
            else if(slabMode == 2) acc = max(acc, x);
            else acc = min(acc, x);
            count++;
        }
        if(count > 0)
        {
            c = slabMode == 1 ? acc / float(count) : acc;
            hit = true;
        }
    }

    // Range min / max: window / level on the straight value.
    float range = rangeMax - rangeMin;
    float inv = abs(range) > 1e-6 ? 1.0 / range : 1e6;

    vec4 bg = vec4(background.rgb * background.a, background.a);
    vec4 outc = bg;
    if(hit)
    {
        if(channel != 0 || !useAlpha)
        {
            // Opaque: the stored (premultiplied) colour as is, i.e. the
            // volume over black, as in 18-01.
            outc = vec4((c.rgb - rangeMin) * inv, 1.0);
        }
        else
        {
            float a = clamp(c.a, 0.0, 1.0);
            vec3 straight = a > 1e-6 ? c.rgb / a : vec3(0.0);
            vec3 col = (straight - rangeMin) * inv * a;
            outc = vec4(col, a) + bg * (1.0 - a);
        }
    }

    if(showOutline)
    {
        // Distance in plane units from the point to the nearest face, signed
        // positive inside; the outline is where it crosses zero.
        vec3 dlo = tc * ext, dhi = (1.0 - tc) * ext;
        float d = min(min(min(dlo.x, dhi.x), min(dlo.y, dhi.y)), min(dlo.z, dhi.z));
        float w = fwidth(d);
        float line = 1.0 - smoothstep(0.75 * w, 1.5 * w, abs(d));
        vec4 oc = vec4(outlineColor.rgb * outlineColor.a, outlineColor.a);
        outc = mix(outc, oc + outc * (1.0 - oc.a), line);
    }

    isf_FragColor = outc;
}
