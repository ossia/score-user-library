/*{
  "DESCRIPTION": "3D median: in a 3x3x3 neighborhood (27 voxels) take the luminance-sorted median. Salt-and-pepper removal; painterly look on noisy volumes. The output is rgba16f, so signed and HDR inputs (01-15 curl noise, the simulations, 07-06 Laplacian...) pass through without clipping.",
  "CREDIT": "ossia 3D catalog",
  "ISFVSN": "2.0",
  "MODE": "COMPUTE_SHADER",
  "CATEGORIES": [
    "3D-FILTER",
    "BLUR"
  ],
  "RESOURCES": [
    {
      "NAME": "volIn",
      "TYPE": "texture",
      "DIMENSIONS": 3,
      "LABEL": "Input volume"
    },
    {
      "NAME": "volOut",
      "TYPE": "image",
      "ACCESS": "write_only",
      "FORMAT": "rgba16f",
      "WIDTH": "$WIDTH_volIn",
      "HEIGHT": "$HEIGHT_volIn",
      "DEPTH": "$DEPTH_volIn"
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
        "TARGET": "volOut"
      }
    }
  ]
}*/

// Median by rank: the voxel with exactly 13 neighbours below it (ties broken
// by index) is the median of the 27. Every loop has constant bounds and every
// array index is constant once unrolled, so the 27 luminances stay in
// registers; the winning voxel is fetched again (a cache hit) instead of
// carrying 27 colours through a sort.
ivec3 tapOffset(int n){ return ivec3(n % 3, (n / 3) % 3, n / 9) - 1; }

void main()
{
    ivec3 pos = ivec3(gl_GlobalInvocationID.xyz);
    ivec3 size = imageSize(volOut);
    if(any(greaterThanEqual(pos, size))) return;

    float lum[27];
    for(int n = 0; n < 27; n++){
        vec4 s = texelFetch(volIn, clamp(pos + tapOffset(n), ivec3(0), size - 1), 0);
        lum[n] = dot(s.rgb, vec3(0.2126, 0.7152, 0.0722));
    }
    int med = 13;
    for(int a = 0; a < 27; a++){
        int below = 0;
        for(int b = 0; b < 27; b++)
            below += (lum[b] < lum[a] || (lum[b] == lum[a] && b < a)) ? 1 : 0;
        if(below == 13) med = a;
    }
    imageStore(volOut, pos, texelFetch(volIn, clamp(pos + tapOffset(med), ivec3(0), size - 1), 0));
}
