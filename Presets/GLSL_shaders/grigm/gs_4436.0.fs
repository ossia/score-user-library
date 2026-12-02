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
		"DEFAULT": 1.0,
		"MIN": -10.0,
		"MAX": 10.0
		
	},
	{
		"NAME": "grid_x",
		"TYPE": "float",
		"DEFAULT": 5.0,
		"MIN": 1,
		"MAX": 7
		
	},
	{
		"NAME": "grid_y",
		"TYPE": "float",
		"DEFAULT": 1,
		"MIN": 0.5,
		"MAX": 1.0
		
	},
	{
		
		"NAME": "grid_mod_x",
		"TYPE": "float",
		"DEFAULT": 0.000003,
		"MIN": 0.000000,
		"MAX": 0.000010
		
	},
	{
		
		"NAME": "grid_mod_y",
		"TYPE": "float",
		"DEFAULT": 0.000001,
		"MIN": 0.000000,
		"MAX": 0.000005
		
	}
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#4436.0"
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



float noise(vec2 p) {
	p=(p);
	return hashFloat(p.x*45.11+p.y*97.23)*2.0-1.0;
}

void main( void ) {

	vec2 position = ( isf_FragNormCoord );
	
	float x = noise(vec2(position.x*grid_mod_x,int(grid_x)));
	float z = noise(vec2(position.y*grid_mod_y,grid_y));
	
	float color = abs(fract((x+position.x+z*(TIME*speed)))-.5)*2.;
	
	gl_FragColor = vec4( pow(vec3(color), vec3(1.0, 1.0, 1.0)), 1.0 );
}