/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/3sdXRH by lennyjpg.  sdfsdfgsdfgsdfgsdfg",
  "INPUTS" : [
    {
      "NAME" : "mouse",
      "TYPE" : "point2D",
      "MIN": [0.0, 0.0],
      "MAX": [1.0, 1.0],
      "DEFAULT": [0.0, 0.0]
    },
    {
      "NAME" : "mouseDown",
      "LABEL" : "Jitter (was mouse down)",
      "TYPE" : "bool",
      "DEFAULT" : false
    }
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


# define PI 3.141592653589793
float rand(vec2 co){
    return hashFloat(dot(co.xy ,vec2(12.9898,78.233)));
}

float r(vec2 uv, int f ){
    float k = 2.;
    float t = floor(TIME*.6);
    return rand( floor( uv * pow(k, float(f))));
}

vec3 colors[8] = vec3[]( 
    vec3( 1.0, 0.2, 0.0 ),
    vec3( 0.1, 0.2, 0.3 ),
    vec3( 0.1, 0.1, 0.0 ),
    vec3( 0.4, 0.9, 0.8 ),
    vec3( 1.0, 1.0, 0.9 ),
    vec3( 0.4, 0.2, 1.0 ),
    vec3( 0.6, 1.0, 0.9 ),
    vec3( 1.0, 0.1, 0.2 ));

void main() {



    vec2 uv = gl_FragCoord.xy/RENDERSIZE.y;
    vec2 u = uv*2.0;
    u += mouse * 10.0;
    u.y+=TIME*0.5;
    
    if(mouseDown){
     float angle = 0.0;
     float rad = rand(uv*2.5)*0.9;
      u.x += sin(angle)*rad;
  	  u.y += cos(angle)*rad;
    }
    float s  = r(u, 3);
    float m = r(u, 2);
    float l   = r(u, 1);
    float xl = r(u, 0);
    float f1 = round( r(u + 33., 1));
    float f2 = round( r(u + 10., 2));
    float f3 = round( r(u + 64., 0));
    float g = mix(s, m, f2);
    g = mix(g, l, f1);
    g = mix(g, xl, f3);
  //  g = fract(g * uv.y );
   // float k = rand(u)*g*2.2;
    vec3 col = colors[int(g*8.)];
    gl_FragColor = vec4(col,1.);
}
