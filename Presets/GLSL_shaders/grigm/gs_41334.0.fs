/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#41334.0"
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



//via http://glsl.herokuapp.com/e#4841.11

vec2 hash(vec2 v) 
{
	vec2 n;
	n.x = hashFloat(v.y - v.x * 841.0508, v.y + v.x);
	n.y = hashFloat(v.x + v.y * 804.2048, v.x - v.y);
	return n;
}


float partition_noise(vec2 p) 
{
	vec2 id;
	
	id = (floor(p)-.5);
	id *= id;
	
	p *= floor(hash(id) * 2.)+1.;
	id = floor(p);
	
	p.yx *= floor(hash(id) * 3.)-4.;
	id -= floor(p);

	p *= floor(hash(id) * floor(22.-22.*vec2(cos(TIME),sin(TIME))))+1.;
	id = floor(p);

	p -= id;

	vec2 u = abs(p - .5) * 2.;

	return max(u.x, u.y);
}


void main() 
{
	vec2 uv			= isf_FragNormCoord;
	vec2 aspect		= RENDERSIZE/min(RENDERSIZE.x, RENDERSIZE.y);

	
	vec4 result		= vec4(0., 0., 0., 1.);
	
	result 			+= partition_noise((isf_FragNormCoord.xy+0.5) * 5.);
	
	
	gl_FragColor = result;
}//sphinx