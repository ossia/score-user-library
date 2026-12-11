/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "starfield",
    "2tweets",
    "short",
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/4s33zn by rcread.  moving starfield",
  "INPUTS" : [

  ]
}
*/

uvec4 hashBits(uvec4 bits)
{
  bits = (bits ^ (bits >> 16u)) * 0xe00332d3u;
  bits = (bits ^ (bits >> 15u)) * 0x549a3597u;
  return bits ^ (bits >> 15u);
}

vec4 hashFloat(vec4 value)
{
  return vec4(hashBits(floatBitsToUint(value)) >> 8u) / 16777216.0;
}

vec3 hashFloat(vec3 value) { return hashFloat(vec4(value, 0.0)).xyz; }
vec2 hashFloat(vec2 value) { return hashFloat(vec4(value, 0.0, 0.0)).xy; }
float hashFloat(float value) { return hashFloat(vec4(value)).x; }


// Created by randy read - rcread/2015
// License Creative Commons Attribution-NonCommercial-ShareAlike 3.0 Unported License.

void main() {

	vec4 fragCoordPos = gl_FragCoord;

	float f		=	.5,
    r			=	RENDERSIZE.x,
    t			=	DATE.w * .1,
    c			=	cos( t ),
    s			=	sin( t );
	fragCoordPos.xy			=	( fragCoordPos.xy / r - f ) * mat2( c, s, -s, c );
	vec3 d		=	floor( f * r * vec3( fragCoordPos.xy, f ) );
	gl_FragColor 			=	vec4( 1. / ( f + exp( 2e2 * hashFloat(dot( d * sin( d.x ) + f, vec3( 13, 78.2, 57.1 ) )) ) ) );
}
