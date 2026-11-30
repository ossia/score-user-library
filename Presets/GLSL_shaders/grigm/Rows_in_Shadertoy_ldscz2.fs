/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "keijiro",
    "rows",
    "adapted",
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/ldscz2 by Ippokratis.  Adapted from Keijiro's repository\nhttps:\/\/github.com\/keijiro\/ShaderSketches\/blob\/master\/Rows.glsl",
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


//Adapted from
//https://github.com/keijiro/ShaderSketches/blob/master/Rows.glsl

void main() {



	const float PI = 3.141592;
	float time = TIME;
    
    vec2 coord = gl_FragCoord.xy;
    vec2 size = RENDERSIZE.xx / vec2(60, 15);
    float y = coord.y / size.y;
    float scr = 3.0 + 3.0 * fract(floor(y) * 12433.34);
    float x = coord.x / size.x + scr * time;
 
    float t = time * 1.1;
    float t01 = fract(t);
    float phase = floor(x) * 2353.48272 + floor(y) * 2745.32782 + floor(t);
    float h = mix(
        hashFloat(phase),
        hashFloat(phase + 1.0),
        smoothstep(0.8, 1.0, t01) * 1.3 - smoothstep(0.5, 0.8, t01) * 0.3
    );
    float c1 = (0.4 - abs(0.4 - fract(x))) / 0.8 * size.x;
    float c2 = (h - fract(y)) * size.y;
    float c = clamp(c1, 0.0, 1.0) * clamp(c2, 0.0, 1.0);
    gl_FragColor = vec4(c, c, c, 1);
		
}
