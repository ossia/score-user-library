/*{
  "DESCRIPTION": "Anisotropic blur: Gaussian weights with an independent sigma (in voxels) per axis over a fixed 7x7x7 window, so sigmas above about 2 are truncated. Set an axis to 0 to leave it unblurred: (3, 0, 0) smears along X only, (0, 0, 3) only along Z. The axis-aligned kernel is separable, so it runs as three 7-tap passes (X into Out, Y into a temporary, Z back into Out): 21 taps per voxel instead of 343, same weights. The output is rgba16f, so signed and HDR inputs (01-15 curl noise, the simulations, 07-06 Laplacian...) pass through without clipping.",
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
      "NAME": "sigma",
      "TYPE": "point3D",
      "DEFAULT": [
        1.0,
        1.0,
        1.0
      ],
      "MIN": [
        0,
        0,
        0
      ],
      "MAX": [
        4,
        4,
        4
      ],
      "LABEL": "Sigma XYZ"
    },
    {
      "NAME": "volOut",
      "TYPE": "image",
      "ACCESS": "read_write",
      "FORMAT": "rgba16f",
      "WIDTH": "$WIDTH_volIn",
      "HEIGHT": "$HEIGHT_volIn",
      "DEPTH": "$DEPTH_volIn"
    },
    {
      "NAME": "blurTmp",
      "TYPE": "image",
      "ACCESS": "read_write",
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
    },
    {
      "LOCAL_SIZE": [
        4,
        4,
        4
      ],
      "EXECUTION_MODEL": {
        "TYPE": "3D_IMAGE",
        "TARGET": "blurTmp"
      }
    },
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

// The weight exp(-0.5 (x^2/sx^2 + y^2/sy^2 + z^2/sz^2)) is the product of one
// 1D Gaussian per axis, so the 7x7x7 sum factors into three 7-tap passes:
// X (volIn -> volOut), Y (volOut -> blurTmp), Z (blurTmp -> volOut).
// Each pass normalises by its own axis sum; their product is the 3D sum.
// Clamped image reads match the clamp-to-edge sampling of the original taps.
void main()
{
    ivec3 pos = ivec3(gl_GlobalInvocationID.xyz);
    ivec3 size = imageSize(volOut);
    if(any(greaterThanEqual(pos, size))) return;

    vec3 s2 = max(sigma*sigma, vec3(1e-4));
    float sa = PASSINDEX == 0 ? s2.x : PASSINDEX == 1 ? s2.y : s2.z;
    const int R = 3;
    vec4 acc = vec4(0.0);
    float totalW = 0.0;
    for(int i=-R;i<=R;i++){
        float w = exp(-0.5 * float(i*i) / sa);
        vec4 s;
        if(PASSINDEX == 0)
            s = texelFetch(volIn, clamp(pos + ivec3(i, 0, 0), ivec3(0), size - 1), 0);
        else if(PASSINDEX == 1)
            s = imageLoad(volOut, clamp(pos + ivec3(0, i, 0), ivec3(0), size - 1));
        else
            s = imageLoad(blurTmp, clamp(pos + ivec3(0, 0, i), ivec3(0), size - 1));
        acc += w * s;
        totalW += w;
    }
    acc /= totalW;
    if(PASSINDEX == 1) imageStore(blurTmp, pos, acc);
    else imageStore(volOut, pos, acc);
}
