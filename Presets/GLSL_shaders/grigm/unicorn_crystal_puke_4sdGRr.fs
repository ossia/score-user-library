/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "Automatically Converted",
    "Shadertoy"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/4sdGRr by nicoptere.  one has to start somewhere...",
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


#define PI 3.1415926535897932384626433832795

float hash(in float n)
{
    return hashFloat(n);
}

void main() {



    float time = TIME;
    
    //"squarified" coordinates 
	vec2 xy = ( 2.* gl_FragCoord.xy -RENDERSIZE.xy ) / RENDERSIZE.y ;
    //rotating light 
    vec3 lightDir = vec3( sin( time ), 1., cos( time * .5 ) );
    
    const float count = 200.;
    
    vec3 pp = vec3(0.);
    float length = 1e10;
    for( float i = 0.; i < count; i+=1. )
    {
        //random cell
        float an = sin( time * PI * .00001 ) - hash( i ) * PI * 2.;
        float ra = sqrt( hash( an ) );
    	vec2 p = vec2( lightDir.x + cos( an ) * ra, lightDir.z + sin( an ) * ra );
        //finds the closest cell center from XY coords
        float di = distance( xy, p );
        length = min( length, di );
        if( length == di )
        {
            pp.xy = p;
            pp.z = i / count * ( xy.y*xy.x );
        }
    }
    //shimmy shake
    gl_FragColor = vec4( pp + vec3( 1.) * ( 1.- max( 0.0, dot( pp, lightDir)) ), 1. );
}
