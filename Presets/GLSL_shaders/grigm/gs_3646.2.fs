/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [
		{
			"NAME": "mod_amp",
			"TYPE": "float",
			"DEFAULT": 0.0000001,
			"MIN": 0.00000001,
			"MAX": 0.0000001
	},
	{
			"NAME": "shade_pos_ofset",
			"TYPE": "float",
			"DEFAULT": 0.1,
			"MIN": -0.7,
			"MAX": 2.0
	}
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#3646.2"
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


// by rotwang

#ifdef GL_ES
precision mediump float;
#endif


float rand(vec2 co)
{
	
	// implementation found at: lumina.sourceforge.net/Tutorials/Noise.html
	return hashFloat(dot(co.xy ,vec2(12.9898,78.233)));
}

void main( void ) {

	float aspect = RENDERSIZE.x / RENDERSIZE.y;
	vec2 unipos = ( isf_FragNormCoord);
 	vec2 pos = unipos*2.0-1.0;//bipolar
	pos.x *= aspect;

	float shade = abs(pos.y-shade_pos_ofset) * rand( mod(pos,mod_amp));
	float mask = step(pos.y-shade_pos_ofset,0.0);
	shade *= mask;
    gl_FragColor = vec4(vec3(shade),1.0);

}