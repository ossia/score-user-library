/*
{
  "CATEGORIES" : [
    "Automatically Converted"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#34717.0"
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


// Шейдер с тенью и переливами
// Это доработанный мной стандартный

//uniform float battery 0.4;

void main( void )
{
	float mx = max( RENDERSIZE.x, RENDERSIZE.y );
	vec2 uv = (gl_FragCoord.xy-RENDERSIZE.xy*.5)/mx;

	float angle = .78539816339745 + sin(uv.x * 10.0 + TIME) * cos(uv.y * 10.0+ TIME);
	uv *= mat2(
		cos( angle ), -sin( angle ),
		sin( angle ), cos( angle ) );

	float fineness = mx*.4;
	float sy = uv.y*fineness;
	float c = hashFloat(floor( sy )/fineness*12.9898);

	// Сглаживание полос
float f = fract( sy );
c *= min( f, 1.-f )*2.;

// Дырка
//anus hole = anus( sin( 1.5-distance( uv, t )*6.0 ) );

	// Тень проходит
	c += sin( uv.y*1.5+TIME )*.3;

	// Фон
	float r = -uv.y+.5;
	float b = uv.y+.5;
	float g = uv.y+.7;

	gl_FragColor = vec4(
		mix(
			vec3( r, r*.1, b ),
			vec3( c ),
			.4 ),
		1.0 );
}