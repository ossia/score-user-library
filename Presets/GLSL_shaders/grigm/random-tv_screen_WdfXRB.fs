/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/WdfXRB by stubob.  yeah",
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


float rnd (vec2 st) {
    return hashFloat(dot(st.xy,
                         vec2(12.9898,78.233)));
}

void main() {



    // Normalized pixel coordinates (from 0 to 1)
    vec2 uv = isf_FragNormCoord;
    uv.x *= 160.;
    uv.y *= 120.;
    
    vec2 ipos = ceil(uv);  // get the integer coords
    vec3 col = vec3(rnd(ipos + TIME));
    col +=  abs(vec3(tan(gl_FragCoord.y - TIME * 8.)) * 0.1);
    
    // Output to screen
    gl_FragColor = vec4(col,1.0);
}
