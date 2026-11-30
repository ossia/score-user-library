/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#52890.0"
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


/*
 * Original shader from: https://www.shadertoy.com/view/3sXSW8
 */

#ifdef GL_ES
precision mediump float;
#endif

// glslsandbox uniforms

// shadertoy uniforms emulation
#define iTime TIME
#define iResolution RENDERSIZE

// --------[ Original ShaderToy begins here ]---------- //
// golfed simplification of https://shadertoy.com/view/tslXDr

#define C(x,y) hashFloat(1e3*length (ceil(U)+vec2(x,y))) > .5

void mainImage(inout vec4 O, in vec2 u) {
    vec2 R = iResolution.xy,
         U =  ( u+u - R ) / R.y * mat2(1,-2,1,2);
    U.y += iTime;
    R = fract( U *= 5. );
    bool r = R.x+R.y > 1.;
    O +=  C(1,-1)       ? 1.
        : C(1, 0) &&  r ? .8
        : C(0,-1) && !r ? .4
        : C(0, 0) ?   r ? .4 : .8
        : C(-1,0)       ? 0.
        :                 .3;
}
// --------[ Original ShaderToy ends here ]---------- //

void main(void)
{
    gl_FragColor.rgb = vec3(0.);
    mainImage(gl_FragColor, gl_FragCoord.xy);
    gl_FragColor.a = 1.0;
}