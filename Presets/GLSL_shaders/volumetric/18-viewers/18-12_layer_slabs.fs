/*{
  "DESCRIPTION": "Layer slabs: splits a volume into N images for N stacked transparent (additive) screens, laid out side by side (or in a grid) in one frame, so a multi-output Window can send each tile to its screen. Screen k shows the slab of the volume around its depth, projected straight along the stack axis (orthographic, like a swept-volume display: every member of the audience sees the content where it physically is). Depth blending: a point between two screens is shared by both, with weights that always add up to 1, so brightness stays constant as content moves in depth (depth-fused 3D, Suyama et al. 2004). Crossfade 0 puts every point on its nearest screen only; 1 blends linearly between neighbouring screens; in between, only points near the middle of the gap are shared. Combine: Sum adds the emission of the slab (premultiplied colour, scaled by Gain: glowing smoke), Maximum keeps its brightest point (crisp strokes). The volume is drawn emissive on black: black is transparent on additive screens. Tiles are numbered from the front (screen nearest the audience, at depth 0 of the stack axis) unless Back first. Screen transmittance: the fraction of light a screen lets through (measure it); screen k is brightened by 1 / transmittance^k so content keeps its brightness seen through the screens in front. Show divider draws thin lines between tiles while aligning.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "CATEGORIES": ["3D-VIEWER"],
  "INPUTS": [
    { "NAME": "volume", "TYPE": "image", "DIMENSIONS": 3, "LABEL": "Volume" },
    { "NAME": "layers", "TYPE": "long", "LABEL": "Screens", "DEFAULT": 4, "MIN": 1, "MAX": 16 },
    { "NAME": "arrangement", "TYPE": "long", "LABEL": "Layout", "DEFAULT": 0, "VALUES": [0, 1, 2], "LABELS": ["Side by side", "Stacked vertically", "Grid"] },
    { "NAME": "axis", "TYPE": "long", "LABEL": "Stack axis (depth)", "DEFAULT": 2, "VALUES": [0, 1, 2], "LABELS": ["X", "Y", "Z"] },
    { "NAME": "backFirst", "TYPE": "bool", "LABEL": "Back first", "DEFAULT": false },
    { "NAME": "flipX", "TYPE": "bool", "LABEL": "Mirror tiles horizontally", "DEFAULT": false },
    { "NAME": "crossfade", "TYPE": "float", "LABEL": "Crossfade (0 nearest, 1 linear)", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "combine", "TYPE": "long", "LABEL": "Combine", "DEFAULT": 0, "VALUES": [0, 1], "LABELS": ["Sum (glow)", "Maximum (crisp)"] },
    { "NAME": "samples", "TYPE": "long", "LABEL": "Samples per screen", "DEFAULT": 48, "MIN": 1, "MAX": 128 },
    { "NAME": "gain", "TYPE": "float", "LABEL": "Gain", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 20.0 },
    { "NAME": "front", "TYPE": "float", "LABEL": "Stack front (volume depth)", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "back", "TYPE": "float", "LABEL": "Stack back (volume depth)", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "transmittance", "TYPE": "float", "LABEL": "Screen transmittance (1 = none lost)", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "showDivider", "TYPE": "bool", "LABEL": "Show divider", "DEFAULT": false }
  ]
}*/

vec3 volumeCoord(vec2 uv, float d)
{
    if(axis == 0) return vec3(d, uv.x, uv.y);
    if(axis == 1) return vec3(uv.x, d, uv.y);
    return vec3(uv.x, uv.y, d);
}

void main()
{
    int N = max(layers, 1);
    vec2 frag = isf_FragNormCoord;

    // Tile of this pixel, and the uv inside it.
    ivec2 grid = arrangement == 0 ? ivec2(N, 1) : arrangement == 1 ? ivec2(1, N)
                 : ivec2(int(ceil(sqrt(float(N)))), int(ceil(float(N) / ceil(sqrt(float(N))))));
    ivec2 cell = ivec2(floor(frag * vec2(grid)));
    vec2 uv = fract(frag * vec2(grid));
    // Rows count from the top of the frame.
    int tile = cell.x + (grid.y - 1 - cell.y) * grid.x;
    if(arrangement == 1)
        tile = grid.y - 1 - cell.y;
    if(tile >= N)
    {
        isf_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
        return;
    }
    int k = backFirst ? N - 1 - tile : tile;
    if(flipX)
        uv.x = 1.0 - uv.x;

    // s: depth in screen units, screen k centred on s = k.
    // Weight of screen k for a point at s: 1 within (1 - b) / 2 of k, a linear ramp
    // of width b across each boundary k +- 1/2, so neighbouring weights add to 1.
    float b = max(crossfade, 1e-3);
    float lo = float(k) - 0.5 - b * 0.5, hi = float(k) + 0.5 + b * 0.5;
    if(k == 0) lo = -0.5;          // the end screens take everything up to the stack ends
    if(k == N - 1) hi = float(N) - 0.5;
    int S = max(samples, 1);
    float ds = (hi - lo) / float(S);

    vec3 sum = vec3(0.0);
    vec3 peak = vec3(0.0);
    for(int i = 0; i < S; i++)
    {
        float s = lo + (float(i) + 0.5) * ds;
        float w = crossfade <= 1e-3 ? 1.0 : clamp((0.5 + b * 0.5 - abs(s - float(k))) / b, 0.0, 1.0);
        if(k == 0 && s < 0.0) w = 1.0;
        if(k == N - 1 && s > float(N - 1)) w = 1.0;
        float d = mix(front, back, (s + 0.5) / float(N));
        vec4 c = textureLod(volume, volumeCoord(uv, d), 0.0);
        sum += c.rgb * w;
        peak = max(peak, c.rgb * w);
    }
    // Sum: the slab's emission per unit depth (one screen gap = 1).
    vec3 col = combine == 0 ? sum * ds : peak;
    // Light from screen k passes through the k screens in front of it.
    col *= gain * pow(transmittance, -float(k));

    if(showDivider)
    {
        // Distance to the tile edge in pixels.
        vec2 e = min(uv, 1.0 - uv) * RENDERSIZE / vec2(grid);
        if(min(e.x, e.y) < 1.0) col = vec3(0.5);
    }
    isf_FragColor = vec4(col, 1.0);
}
