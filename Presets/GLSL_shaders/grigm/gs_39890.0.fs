/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [
	{
		"NAME": "speed",
		"TYPE": "float",
		"DEFAULT": 20,
		"MIN": 1,
		"MAX": 50
	},
	{
		"NAME": "gridF",
		"TYPE": "float",
		"DEFAULT": 5,
		"MIN": 1,
		"MAX": 20
	},
	{
		"NAME": "rowF",
		"TYPE": "float",
		"DEFAULT": 1,
		"MIN": 1,
		"MAX": 4
	},
	{
		"NAME": "border",
		"TYPE": "float",
		"DEFAULT": 0.01,
		"MIN": 0,
		"MAX": 0.2
	},
	{
		"NAME": "margX",
		"TYPE": "float",
		"DEFAULT": 0,
		"MIN": 0,
		"MAX": 1
	},
	{
		"NAME": "margY",
		"TYPE": "float",
		"DEFAULT": 0,
		"MIN": 0,
		"MAX": 1
	},
	{
		"NAME": "square",
		"TYPE": "bool",
		"DEFAULT": true
	}
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#39890.0"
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


// Author @patriciogv - 2015
// Title: Matrix


#ifdef GL_ES
precision mediump float;
#endif

#extension GL_OES_standard_derivatives : enable


float random(in float x){ return hashFloat(x); }
float random(in vec2 st){ return hashFloat(dot(st.xy ,vec2(12.9898,78.233))); }

float randomChar(vec2 outer,vec2 inner){
    float grid = float(int(gridF));
    vec2 margin = vec2(margX,margY);
    vec2 borders = step(margin,inner)*step(margin,1.-inner);
    vec2 ipos = floor(inner*grid);
    vec2 fpos = fract(inner*grid);
    return step(.5,random(outer*64.+ipos)) * (borders.x) * (borders.y) * step(border,fpos.x) * step(border,fpos.y);
}

void main(){
    vec2 st = gl_FragCoord.st/RENDERSIZE.xy;
    if(square){
 	   st.y *= RENDERSIZE.y/RENDERSIZE.x;
    }
    vec3 color = vec3(0.0);

    float rows = float(int(rowF));
    
    vec2 ipos = floor(st*rows);
    vec2 fpos = fract(st*rows);

    ipos += vec2(0.,floor(TIME*speed*random(ipos.x+1.)));

    float pct = 1.0;
    pct *= randomChar(ipos,fpos);
    // pct *= random(ipos);

    color = vec3(pct);

    gl_FragColor = vec4( color , 1.0);
}