/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [
	{
			"NAME": "size",
			"TYPE": "float",
			"DEFAULT": 4.0,
			"MIN": 0.0,
			"MAX": 20.0
		},
		{
			"NAME": "speed",
			"TYPE": "float",
			"DEFAULT": 1.0,
			"MIN": 0.0,
			"MAX": 20.0
		}
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#3116.0"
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


// @rotwang:
// simple blending random shaded quads

#ifdef GL_ES
precision highp float;
#endif


float rand(vec2 n)
{
  return hashFloat(dot(n.xy, vec2(12.9898, 78.233)));
}



void main(void)
{
	float aspect = RENDERSIZE.x / RENDERSIZE.y;
	vec2 unipos = ( isf_FragNormCoord);
 	vec2 pos = unipos*2.0-1.0;//bipolar
	pos.x *= aspect;
	
	float sint = sin(TIME*speed);
	float usint = sint*0.5+0.5;
	
	//float size = 4.0;
	vec2 fa = floor(pos*size);
	float ra = rand(fa);
	vec2 fb = floor((pos+fa)*size);
	float rb = rand(fb);

	float shade = mix(ra,rb, sint);
	
	
  	gl_FragColor = vec4(shade, shade, shade, 1.0);
}