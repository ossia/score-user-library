/*
{
  "CATEGORIES" : [
    "Automatically Converted"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#35152.0"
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



void main() {
	float c = hashFloat(length(floor(gl_FragCoord.xy/4.0) + vec2(TIME)));
	gl_FragColor = vec4(c, c, c, 1.0);
}