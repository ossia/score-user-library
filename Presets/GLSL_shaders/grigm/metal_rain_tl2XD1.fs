/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/tl2XD1 by foran.  metal rain",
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



  const int octaves = 4;
  
  float sinnoise(vec3 loc){

      float t = TIME*0.2;
      vec3 p = loc;

      for (int i=0; i<octaves; i++){
          p += cos( p.xxz * 3. + vec3(0., t, 1.6)) / 3.;
          p += sin( p.yzz + t + vec3(t, 1.6, 0.)) / 2.;
          // p += sin( p.zyx + t * 2. + vec3(0,1.6,t)) / 2.;
          p *= 1.3;
      }

      p += hashFloat(p+vec3(13, 7, 3))*.03-.015;

       return dot(p, p);
     // return length(p);

  }
void main() {



    vec2 uv = .92*(gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.y, RENDERSIZE.x);
    
    float shade = sinnoise(vec3(uv * 5., 1.));
    shade = sin(shade) * .53 + .46;
    gl_FragColor = vec4(vec3(shade),1.0);
  }
