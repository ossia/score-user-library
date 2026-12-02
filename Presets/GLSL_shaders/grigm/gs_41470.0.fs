/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#41470.0"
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




//////////////////////////GRADE/////////////////////////////////////////
vec4 grade( void ) {
	
	
	//vec3 v = vec3(1,0,0);
	//vec3 d = vec3(1);

	vec2 p =isf_FragNormCoord;
		
	vec3 col = vec3(abs((p.y-0.5)*-3.*cos(TIME)));
	vec3 invrt =  1.0 - col;
	return vec4(invrt,1.);

}

///////////////////////////TRI///////////////////////////////

float rand(vec2 uv)
{
    return hashFloat(dot(uv, vec2(12.9898, 78.233)));
}

vec2 uv2tri(vec2 uv)
{
    float sx = uv.x - uv.y / 2.0; // skewed x
    float sxf = fract(sx);
    float offs = step(fract(1.0 - uv.y), sxf);
    return vec2(floor(sx) * 2.0 + sxf + offs, uv.y);
}

float tri(vec2 uv)
{
    float sp = 1.2 + 3.3 * rand(floor(uv2tri(uv)));
    return max(0.0, sin(sp * TIME));
}

vec4 tri()
{
    vec2 uv = (gl_FragCoord.xy - RENDERSIZE.xy / 2.0) / RENDERSIZE.y;

    float t1 = TIME / 2.0;
    float t2 = t1 + 0.5;

    float c1 = tri(uv * (2.0 + 4.0 * fract(t1)) + floor(t1));
    float c2 = tri(uv * (2.0 + 4.0 * fract(t2)) + floor(t2));

    return vec4(mix(c1, c2, abs(1.0 - 2.0 * fract(t1))));
}

/////////////////////////MAIN//////////////////////////////////////////

void main()
{
	gl_FragColor = grade() * (tri()*vec4(1.,0.,1.,1.));
}