/*{
  "DESCRIPTION": "Layers to tiles: lays the layers of a texture array side by side (or stacked, or in a grid) in one frame, for a multi-output Window that sends each tile to one of N stacked screens. Feed it renderers/LayeredSlices (one layer per screen). Gain scales the colour; Show divider draws thin lines between tiles while aligning.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "CATEGORIES": ["3D-VIEWER"],
  "INPUTS": [
    { "NAME": "layers", "TYPE": "image", "IS_ARRAY": true, "LABEL": "Layers" },
    { "NAME": "count", "TYPE": "long", "LABEL": "Screens", "DEFAULT": 4, "MIN": 1, "MAX": 16 },
    { "NAME": "arrangement", "TYPE": "long", "LABEL": "Layout", "DEFAULT": 0, "VALUES": [0, 1, 2], "LABELS": ["Side by side", "Stacked vertically", "Grid"] },
    { "NAME": "gain", "TYPE": "float", "LABEL": "Gain", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 20.0 },
    { "NAME": "showDivider", "TYPE": "bool", "LABEL": "Show divider", "DEFAULT": false }
  ]
}*/
void main()
{
    int N = max(count, 1);
    vec2 frag = isf_FragNormCoord;
    ivec2 grid = arrangement == 0 ? ivec2(N, 1) : arrangement == 1 ? ivec2(1, N)
                 : ivec2(int(ceil(sqrt(float(N)))), int(ceil(float(N) / ceil(sqrt(float(N))))));
    ivec2 cell = ivec2(floor(frag * vec2(grid)));
    vec2 uv = fract(frag * vec2(grid));
    int tile = arrangement == 1 ? grid.y - 1 - cell.y : cell.x + (grid.y - 1 - cell.y) * grid.x;
    vec3 col = vec3(0.0);
    if(tile < N)
        col = texture(layers, vec3(uv, float(tile))).rgb * gain;
    if(showDivider)
    {
        vec2 e = min(uv, 1.0 - uv) * RENDERSIZE / vec2(grid);
        if(min(e.x, e.y) < 1.0) col = vec3(0.5);
    }
    isf_FragColor = vec4(col, 1.0);
}
