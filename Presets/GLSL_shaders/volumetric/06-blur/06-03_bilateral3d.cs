/*{
  "DESCRIPTION": "Bilateral blur \u2014 edge-preserving 3D smoothing. Weights combine spatial distance and color similarity. Fixed 5x5x5 window, so Sigma (space) above about 2 voxels flattens towards a box weight. Heavy but gorgeous. The output is rgba16f, so signed and HDR inputs (01-15 curl noise, the simulations, 07-06 Laplacian...) pass through without clipping.",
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
      "NAME": "sigmaSpace",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0,
      "LABEL": "Sigma (space)"
    },
    {
      "NAME": "sigmaColor",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.01,
      "MAX": 1.0,
      "LABEL": "Sigma (color)"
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

void main()
{
    ivec3 pos = ivec3(gl_GlobalInvocationID.xyz);
    ivec3 size = imageSize(volOut);
    if(any(greaterThanEqual(pos, size))) return;

    // Taps sit on voxel centres, so texelFetch on the clamped index reads
    // what the clamp-to-edge sampler returned, without the filtering cost.
    vec4 center = texelFetch(volIn, pos, 0);
    vec4 acc = vec4(0.0);
    float W = 0.0;
    float ss = sigmaSpace*sigmaSpace;
    float sc = sigmaColor*sigmaColor;
    // exp(-(i^2+j^2+k^2)/2ss) = g[i] g[j] g[k]: 3 exps instead of 125.
    float g1 = exp(-1.0/(2.0*ss)), g2 = exp(-4.0/(2.0*ss));
    float g[5] = float[5](g2, g1, 1.0, g1, g2);
    float invTwoSc = 1.0/(2.0*sc);
    const int R = 2;
    for(int k=-R;k<=R;k++)
    for(int j=-R;j<=R;j++)
    for(int i=-R;i<=R;i++){
        vec4 s = texelFetch(volIn, clamp(pos + ivec3(i,j,k), ivec3(0), size - 1), 0);
        float ws = g[i+R]*g[j+R]*g[k+R];
        vec4 d = s - center;
        float wc = exp(-dot(d,d)*invTwoSc);
        acc += ws*wc*s;
        W   += ws*wc;
    }
    imageStore(volOut, pos, acc/max(W,1e-6));
}
