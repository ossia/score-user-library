/*{
  "DESCRIPTION": "3D box blur: the plain average of the (2 Radius + 1)^3 voxels around each voxel (27 voxels at Radius 1, 343 at Radius 3). The box is separable, so it runs as three (2 Radius + 1)-tap passes (X into Out, Y into a temporary, Z back into Out): 9 to 21 taps per voxel instead of 27 to 343, same average. The output is rgba16f, so signed and HDR inputs (01-15 curl noise, the simulations, 07-06 Laplacian...) pass through without clipping.",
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
      "NAME": "radius",
      "TYPE": "long",
      "DEFAULT": 1,
      "MIN": 1,
      "MAX": 3,
      "LABEL": "Radius"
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

// The (2R+1)^3 average is the X average of the Y average of the Z average:
// X (volIn -> volOut), Y (volOut -> blurTmp), Z (blurTmp -> volOut).
// Clamped reads match the clamp-to-edge sampling of the original taps.
void main()
{
    ivec3 pos = ivec3(gl_GlobalInvocationID.xyz);
    ivec3 size = imageSize(volOut);
    if(any(greaterThanEqual(pos, size))) return;

    int R = int(radius);
    ivec3 axis = PASSINDEX == 0 ? ivec3(1, 0, 0) : PASSINDEX == 1 ? ivec3(0, 1, 0) : ivec3(0, 0, 1);
    vec4 acc = vec4(0.0);
    for(int i=-R;i<=R;i++){
        ivec3 q = clamp(pos + i * axis, ivec3(0), size - 1);
        if(PASSINDEX == 0)      acc += texelFetch(volIn, q, 0);
        else if(PASSINDEX == 1) acc += imageLoad(volOut, q);
        else                    acc += imageLoad(blurTmp, q);
    }
    acc /= float(2 * R + 1);
    if(PASSINDEX == 1) imageStore(blurTmp, pos, acc);
    else imageStore(volOut, pos, acc);
}
