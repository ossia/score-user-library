/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [
    
    
    {
      "NAME" : "x_val",
      "TYPE" : "float",
      "DEFAULT" : 0.5,
      "MIN" : 0.0,
      "MAX" : 1.0
    },
    {
      "NAME" : "y_val",
      "TYPE" : "float",
      "DEFAULT" : 0.5,
      "MIN" : 0.0,
      "MAX" : 1.0
    }
    
  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#27146.0"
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


float random (vec2 st) { 
    return hashFloat(dot(st.xy,
                         vec2(12.9898,78.233+0.0001*x_val)));
}

float eq(float v, float compareTo)
{
    return step(compareTo-1.,v) * step(v, compareTo+1.); 	
}

void main( void ) {

	vec2 position = ( isf_FragNormCoord );
	position.x *= 100.;
	position.y *= 100.;
	
	
	float line = floor(position.y);
	position.x += TIME*40.*(mod(line,2.)*2. -1.)*random(vec2(line));
	
	
	vec2 ipos = floor(position);
	vec2 fpos = fract(position);
	
	
	
	
	vec3 color = vec3(step(y_val*random(vec2(line)), x_val*random(ipos)));
	//vec3 color = vec3(fpos,0.);
	
	
	gl_FragColor = vec4( color, 1.0 );

}