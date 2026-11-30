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
		"DEFAULT": 1,
		"MIN": 0,
		"MAX": 5
	},
	{
		"NAME": "TL",
		"TYPE": "float",
		"DEFAULT": 0,
		"MIN": 0,
		"MAX": 10
	},
	{
		"NAME": "linesNum",
		"TYPE": "float",
		"DEFAULT": 0.75,
		"MIN": 0,
		"MAX": 3
	},
	{
		"NAME": "lineWIdth",
		"TYPE": "float",
		"DEFAULT": 0.5,
		"MIN": 0,
		"MAX": 1
	},
	{
		"NAME": "lineBlur",
		"TYPE": "float",
		"DEFAULT": 0.5,
		"MIN": 0,
		"MAX": 1
	}
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#41549.0"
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


#ifdef GL_ES
precision mediump float;
#endif

#extension GL_OES_standard_derivatives : enable



float rand(float n){return hashFloat(n);}
float noise(float p){
	float fl = floor(p);
  	float fc = fract(p);
	return mix(rand(fl), rand(fl + 1.0), fc);
}


void main( void ) {

		
	
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE.xy) / RENDERSIZE.y;
    uv.x += 0.2 * sin(((TIME*speed)+TL) + uv.y * 4.);
    float numLines = 15.0 + gl_FragCoord.y * 0.4;
    float colNoise = noise(0.6 * uv.x * numLines);
    float colStripes = lineWIdth + lineBlur * sin(uv.x * numLines * linesNum);
    float col = mix(colNoise, colStripes, 0.5 + 0.5 * sin(((TIME*speed)+TL)));
    float aA = 1./(RENDERSIZE.x * 0.005) ;
    col = smoothstep(0.5 - aA, 0.5 + aA, col);
    gl_FragColor = vec4(vec3(col),1.0);
	
	

}



