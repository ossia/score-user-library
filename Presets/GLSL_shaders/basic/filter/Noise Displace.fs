/*
{
  "CATEGORIES" : [
    "Distortion Effect", "Noise"
  ],
  "DESCRIPTION" : "Displaces image randomly",
  "ISFVSN" : "2",
  "INPUTS" : [
    {
      "NAME" : "inputImage",
      "TYPE" : "image"
    },
    {
      "NAME" : "displaceX",
      "TYPE" : "float",
      "MAX" : 0.1,
      "DEFAULT" : 0.0,
      "MIN" : 0.0,
      "LABEL" : "Displace X"
    },
    {
      "NAME" : "displaceY",
      "TYPE" : "float",
      "MAX" : 0.1,
      "DEFAULT" : 0.0,
      "MIN" : 0.0,
      "LABEL" : "Displace Y"
    },
    {
      "NAME" : "detailX",
      "TYPE" : "float",
      "MAX" : 1.0,
      "DEFAULT" : 0.1,
      "MIN" : 0.0,
      "LABEL" : "Detail X"
    },
    {
      "NAME" : "detailY",
      "TYPE" : "float",
      "MAX" : 1.0,
      "DEFAULT" : 0.1,
      "MIN" : 0.0,
      "LABEL" : "Detail Y"
    },
    {
      "NAME" : "updateTime",
      "TYPE" : "float",
      "MAX" : 0.1,
      "DEFAULT" : 0.01,
      "MIN" : 0.0,
      "LABEL" : "Frequency"
    }
  ],
  "CREDIT" : "VIDVOX"
}
*/

uvec4 hashBits(uvec4 bits)
{
  bits ^= bits >> 16u;
  bits *= 0x7feb352du;
  bits ^= bits >> 15u;
  bits *= 0x846ca68bu;
  bits ^= bits >> 16u;
  return bits;
}

vec4 hashFloat(vec4 value)
{
  return vec4(hashBits(floatBitsToUint(value)) >> 8u) / 16777216.0;
}

vec3 hashFloat(vec3 value) { return hashFloat(vec4(value, 0.0)).xyz; }
vec2 hashFloat(vec2 value) { return hashFloat(vec4(value, 0.0, 0.0)).xy; }
float hashFloat(float value) { return hashFloat(vec4(value)).x; }


float rand(vec2 co){
    return hashFloat(dot(co.xy ,vec2(12.9898,78.233)));
}

void main()	{

	vec4 inputPixelColor;
	vec2 uv = isf_FragNormCoord.xy;
	float wobbleTime = (updateTime == 0.0) ? TIME : floor(TIME/updateTime);
	vec2 waveLoc = fract((uv)*vec2(detailX, detailY));
	float val1 = rand(vec2(waveLoc.x, wobbleTime));
	float val2 = rand(vec2(waveLoc.y, wobbleTime+1.0));
	vec2 wave = vec2(val1, val2)-0.5;
	wave *= vec2(displaceY, displaceX);

	inputPixelColor = IMG_NORM_PIXEL(inputImage, uv + wave.yx);

	gl_FragColor = inputPixelColor;
}
