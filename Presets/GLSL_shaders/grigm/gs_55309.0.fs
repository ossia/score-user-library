/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#55309.0"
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


//bubble fractal
//set to 8 so it won't be slow and it looks the same

float rand(vec2 co){
    return hashFloat(dot(co.xy ,vec2(12.9898,78.233))) * 2.0 - 1.0;
}

void main( void ) {

	vec2 pos = ( isf_FragNormCoord * 2.9) - 1.0;
	pos.x *= RENDERSIZE.x / RENDERSIZE.y;
	float color = 0.0;
	
	for(float i = 1.0; i <= 16.0; i++)
	{
		for(float k = 0.0; k < 20.0; k++)
		{
			vec2 sPos = vec2(rand(vec2(i, k)) + sin(TIME * i * k * 0.01), rand(vec2(k, i)) + cos(TIME * k * i * 0.01));
			sPos *= 0.65;
			color += max(0.0, ((1.0 / i) - distance(pos, sPos)) * (i))*0.5;
			
		}
	}
	
	color *= 0.15;
	color = pow(color, 3.0);
	
	gl_FragColor = vec4( vec3( color ), 1.0 );

}