/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "starsbackground",
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/lsfGWH by urraka.  stars",
  "INPUTS" : [

  ]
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


#define M_PI 3.1415926535897932384626433832795

float rand(vec2 co)
{
    return hashFloat(dot(co.xy ,vec2(12.9898,78.233)));
}

void main() {



	float size = 30.0;
	float prob = 0.95;
	
	vec2 pos = floor(1.0 / size * gl_FragCoord.xy);
	
	float color = 0.0;
	float starValue = rand(pos);
	
	if (starValue > prob)
	{
		vec2 center = size * pos + vec2(size, size) * 0.5;
		
		float t = 0.9 + 0.2 * sin(TIME + (starValue - prob) / (1.0 - prob) * 45.0);
				
		color = 1.0 - distance(gl_FragCoord.xy, center) / (0.5 * size);
		color = color * t / (abs(gl_FragCoord.y - center.y)) * t / (abs(gl_FragCoord.x - center.x));
	}
	else if (rand(isf_FragNormCoord) > 0.996)
	{
		float r = rand(gl_FragCoord.xy);
		color = r * (0.25 * sin(TIME * (r * 5.0) + 720.0 * r) + 0.75);
	}
	
	gl_FragColor = vec4(vec3(color), 1.0);
}
