/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/3tf3D4 by flyingrub.  Tribute to Vasarely",
  "INPUTS" : [

  ]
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


#define TAU 6.28318530718

const float grid = 9.;
#define pixel_width 3./RENDERSIZE.y*grid
#define slowt TIME/5.

float easeInOut(float t) {
    if ((t *= 2.0) < 1.0) {
        return 0.5 * t * t;
    } else {
        return -0.5 * ((t - 1.0) * (t - 3.0) - 1.0);
    }
}

float linearstep(float begin, float end, float t) {
    return clamp((t - begin) / (end - begin), 0.0, 1.0);
}

float stroke(float d, float size, float width) {
	return smoothstep(pixel_width,0.0,abs(d-size)-width/2.);
}

float fill(float d, float size) {
	return smoothstep(pixel_width,0.0,d-size);
}

float circleSDF(vec2 uv) {
	return length(uv);
}

vec2 rotate(vec2 _uv, float _angle){
    _uv =  mat2(cos(_angle),-sin(_angle),
                sin(_angle),cos(_angle)) * _uv;
    return _uv;
}

float random (vec2 st) {
    return hashFloat(dot(st.xy,vec2(12.9898,78.233)));
}

void main() {



    vec2 uv = (gl_FragCoord.xy-RENDERSIZE.xy*.5)/RENDERSIZE.y;
    uv *= grid;
    uv.y += mod(grid,2.)* .5;
    vec2 id = floor(uv);
    vec2 gv = fract(uv)*2.-1.;
    
    float a = floor(random(id*floor(slowt))*8.)/8.;
    float next_a = floor(random(id*(floor(slowt)+1.))*8.)/8.;
    float angle = mix(a,next_a,easeInOut(linearstep(.5,1.,fract(slowt))));
    gv = rotate(gv,angle*TAU);
    
    float col = fill(circleSDF(gv), .9);
    col = min(col,smoothstep(pixel_width,0.,gv.x-.6));
    col = min(col, step(uv.x,grid-1.));
    col = min(col, 1.-step(uv.x,-grid+1.));
    
    // Output to screen
    gl_FragColor = vec4(vec3(col),1.0);
}
