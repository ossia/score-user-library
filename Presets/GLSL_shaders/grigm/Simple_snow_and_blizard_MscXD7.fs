/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "circle",
    "snow",
    "particle",
    "blizard",
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/MscXD7 by bleedingtiger2.  Simple snow particles with blizard option !",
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


#define _SnowflakeAmount 200	// Number of snowflakes
#define _BlizardFactor 0.2		// Fury of the storm !

vec2 uv;

float rnd(float x)
{
    return hashFloat(dot(vec2(x+47.49,38.2467/(x+2.3)), vec2(12.9898, 78.233)));
}

float drawCircle(vec2 center, float radius)
{
    return 1.0 - smoothstep(0.0, radius, length(uv - center));
}


void main() {



    uv = gl_FragCoord.xy / RENDERSIZE.x;
    
    gl_FragColor = vec4(0.808, 0.89, 0.918, 1.0);
    float j;
    
    for(int i=0; i<_SnowflakeAmount; i++)
    {
        j = float(i);
        float speed = 0.3+rnd(cos(j))*(0.7+0.5*cos(j/(float(_SnowflakeAmount)*0.25)));
        vec2 center = vec2((0.25-uv.y)*_BlizardFactor+rnd(j)+0.1*cos(TIME+sin(j)), mod(sin(j)-speed*(TIME*1.5*(0.1+_BlizardFactor)), 0.65));
        gl_FragColor += vec4(0.09*drawCircle(center, 0.001+speed*0.012));
    }
}
