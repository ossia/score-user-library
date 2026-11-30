/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [
    {
      "NAME" : "mouse",
      "TYPE" : "point2D",
      "MAX" : [
        1,
        1
      ],
      "MIN" : [
        0,
        0
      ]
    }
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#58666.0"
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


float random (in vec2 _st) {
    return hashFloat(dot(_st.xy,
                         vec2(12.9898,78.233)));
}

vec2 truchetPattern(in vec2 _st, in float _index){
    _index = fract(((_index-0.5)*2.0));
    return _st;
}

void main( void ) {

	vec2 st = isf_FragNormCoord;
   	st *= 1.0;
	
	vec2 ipos = floor(st);  // integer
    	vec2 fpos = fract(st);  // fraction
	
	
	vec2 tile = truchetPattern(fpos, random( ipos )) - mouse;
	
	float color = 0.0;
	
	// Maze
    	color = smoothstep(tile.x-0.2,tile.x,tile.y)-
            smoothstep(tile.x,tile.x+0.2,tile.y);
	
	 gl_FragColor = vec4(vec3(color),1.0);

}