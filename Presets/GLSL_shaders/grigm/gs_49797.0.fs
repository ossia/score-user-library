/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#49797.0"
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


float random (vec2 st) {
    return hashFloat(dot(st.xy,vec2(12.9898,78.233)));
}

float numy = 10.0;
float numx = 25.0;
float speed = 0.5;
void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 st = uv;
    vec2 i;
    
    float dir = float(fract(st.y*numy)<.5);
    dir = (dir-.5)*2.0;
    st.x = st.x+dir*TIME*random(vec2(floor(TIME*speed), floor(st.y*numy)));
    
    i.x = floor(st.x*numx);
    i.y = floor(st.y*numy);
    vec3 color = vec3(step(.5,random(i)));
    gl_FragColor = vec4(color,1.0);
}