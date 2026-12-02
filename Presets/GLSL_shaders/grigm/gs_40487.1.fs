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
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#40487.1"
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


// http://glslsandbox.com/e#39897.8
// Forked  http://glslsandbox.com/e#39877.0

#ifdef GL_ES
precision mediump float;
#endif

#extension GL_OES_standard_derivatives : enable


float random(in vec2 st){
	return hashFloat(dot(st, vec2(12.9898,78.233)));
}

float randomChar(vec2 outer, vec2 inner){
	float grid = 7.0;
	vec2 margin = vec2(0.15, 0.15);
	vec2 borders = step(margin, inner) * step(margin, 1.0 - inner);
	vec2 ipos = floor(inner * grid);
	ipos = abs(ipos - vec2(3.0, 0.0));
	
	return step(0.5, random(outer * 64.0 + ipos)) * borders.x * borders.y;
}

void main(){
	vec2 st = gl_FragCoord.st / RENDERSIZE.xy;
	float ratio = RENDERSIZE.x / RENDERSIZE.y;
	
    	st.x *= ratio;  // Make each shape square.

	float rows = 3.0;  // Number of shape.
	vec2 fpos = fract(st * rows);  // Get decimal number.
    
	vec3 pct = vec3(1.0);
	vec2 chr = vec2(sin(floor(TIME+st*rows-fpos) * 0.1));  // This effect to the shape.
	
	pct *= vec3(
		randomChar(chr + fract(mouse.x), fpos),
		randomChar(chr * 1.0, fpos),
		randomChar(chr * 10.0, fpos)
	);
	pct *= randomChar(chr + 33.0, fpos);

	gl_FragColor = vec4(vec3(-cos(st*rows-fpos).x*.3*pct+cos(st*rows*3.-fpos*3.).y*.3*pct+length(pct)/2.), 1.0);
}