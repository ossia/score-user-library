/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#43270.0"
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

vec4 hashFloat(vec4 value, float salt)
{
  uvec4 bits = floatBitsToUint(value) ^ hashBits(uvec4(floatBitsToUint(salt)));
  return vec4(hashBits(bits) >> 8u) / 16777216.0;
}

vec3 hashFloat(vec3 value, float salt) { return hashFloat(vec4(value, 0.0), salt).xyz; }
vec2 hashFloat(vec2 value, float salt) { return hashFloat(vec4(value, 0.0, 0.0), salt).xy; }
float hashFloat(float value, float salt) { return hashFloat(vec4(value), salt).x; }


#ifdef GL_ES
precision mediump float;
#endif


// MODS BY NRLABS



float nrand (vec2 co)
{	
	float a = hashFloat(co.x * 8.3e-3 + co.y, 4.7e5);
   	float b = hashFloat(co.x * 0.3e-3 + co.y, 1.0e5);
	return a * .5 + b * .5;
}

float genstars (float starsize, float density, float intensity, vec2 seed)
{
	float rnd = nrand(floor(seed * starsize));
	float stars = pow(rnd,density) * intensity;
	return stars;
}
vec3 White = vec3(1,1,1);
void main (void)
{
	vec2 offset = vec2(TIME * 8.25,0);
	
	vec2 p = 2.0 * (isf_FragNormCoord) - 1.0;
	p.x *= RENDERSIZE.x / RENDERSIZE.y;
	
	p *= 350.0;
		
	float intensity = genstars(0.025, 16.0, 2.5, p + offset * 40.);
	intensity += genstars(0.05, 16.0, 1.5, p + offset * 20.);
	intensity += genstars(0.10, 16.0, 0.5, p + offset * 10.);
	
	gl_FragColor = vec4(intensity * White, 1);
}