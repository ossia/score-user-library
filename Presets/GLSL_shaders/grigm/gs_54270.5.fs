/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#54270.5"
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


float rand(vec2 n) { 
	return hashFloat(dot(n, vec2(12.9898, 4.1414)));
}

float bayer2(vec2 a){
	return fract(dot(a,a));
    a = floor(a);
    return fract( dot(a, vec2(.5, a.y * .75)) );
}

#define bayer4(a)   (bayer2( .5*(a))*.25+bayer2(a))
#define bayer8(a)   (bayer4( .5*(a))*.25+bayer2(a))
#define bayer16(a)  (bayer8( .5*(a))*.25+bayer2(a))
#define bayer32(a)  (bayer16(.5*(a))*.25+bayer2(a))
#define bayer64(a)  (bayer32(.5*(a))*.25+bayer2(a))
#define bayer128(a) (bayer64(.5*(a))*.25+bayer2(a))

float triangularRand(vec2 n){
	return bayer16(n) + fract(bayer16(n - 0.2) -0.6) - 0.5;
}

void main( void ) {

	vec2 p = isf_FragNormCoord;
	vec2 m = p;
	
	vec2 position = p;
	position = abs(position);
	float dp = dot(position,position);
	position *= cos(dp);
	
	vec3 color = vec3(0.0);
	float dither = triangularRand(gl_FragCoord.xy);
	
	const float steps = 2.0;
	//color += floor(position.x * steps + dither) / steps;
	
	color = fract(color+dp);

	color = fract(color+dot(m,m)+TIME);

	gl_FragColor = vec4(color, 1.0 );

}