/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "noise",
    "moon",
    "diffuse",
    "Automatically Converted"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/XsdGzX by DeMaCia.  diffuse simpleless test",
  "INPUTS" : [
    {
      "NAME" : "mouse",
      "TYPE" : "point2D",
      "DEFAULT" : [
        0.5,
        0.5
      ],
      "MIN" : [
        0,
        0
      ],
      "MAX" : [
        1,
        1
      ]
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



float randomNoise(vec2 p)
{
	return hashFloat(p.x * (12.9898) + p.y * (4.1414));
}

float smoothNoise(vec2 p)
{//cross filter 
    
	vec2 nn = vec2(p.x, p.y+1.);
	vec2 ee = vec2(p.x+1., p.y);
	vec2 ss = vec2(p.x, p.y-1.);
	vec2 ww = vec2(p.x-1., p.y);
	vec2 cc = vec2(p.x, p.y);

	float sum = 0.;
	sum += randomNoise(nn)/8.;
	sum += randomNoise(ee)/8.;
	sum += randomNoise(ss)/8.;
	sum += randomNoise(ww)/8.;
	sum += randomNoise(cc)/2.;

	return sum;
}


float BINoise(vec2 p)
{//Bilinear interpolation
    
    float tiles = 64.;
    
	vec2 base = floor(p/tiles);
    p = fract(p/tiles);
    
    vec2 f = smoothstep(0., 1., p);
    
	float q11 = smoothNoise(base);
	float q12 = smoothNoise(vec2(base.x, base.y+1.));
	float q21 = smoothNoise(vec2(base.x+1., base.y));
	float q22 = smoothNoise(vec2(base.x+1., base.y+1.));

	float r1 = mix(q11, q21, f.x);
	float r2 = mix(q12, q22, f.x);

	return mix (r1, r2, f.y);
} 


float perlinNoise(vec2 p)
 {
	float total = 0., amplitude = 1.;
	for (int i = 0; i < 6; i++)
	{
		total += BINoise(p) * amplitude; 
        p *= 2.;
		amplitude *= .5;
	}
	return total;
}


float diffuseSphere(vec2 p,vec2 c, float r,vec3 l)
{
    float px = p.x - c.x;
    float py = p.y - c.y;
    float sq = r*r - px*px - py*py;
    if(sq<0.)
    {
    	return 0.;
        //return smoothstep(-.1,0.,sq);
    }
    
	float z = sqrt(sq);
	vec3 normal = normalize(vec3(px, py, z));
	float diffuse = max(0., dot(normal, l));
	return diffuse;
}

void main()
{
    
	vec2 pos = (isf_FragNormCoord - (mouse - .5))*2.-1.;
    pos.x *= RENDERSIZE.x/RENDERSIZE.y;
	float t = TIME;
    
    //mouse
    //vec2 mousePos = (iMouse.xy/RENDERSIZE.xy)*2.-1.;
    //mousePos.x *= RENDERSIZE.x/RENDERSIZE.y;
    
	//Diffuse
    float r = .5;
    vec3 vp = vec3(sin(t*.2), cos(t*.2), sin(t*.2));
    vec3 vl = normalize(vp);
    vec2 pc = vec2(sin(t*.2)*.8, cos(t*.2)*.25);
	float diffuse = diffuseSphere(pos,pc,r,vl);

	//Noise
    float nSpeed = 4.;
	vec2 p = pos*215.1 + t * nSpeed;
	float noise = perlinNoise(p);

	gl_FragColor = vec4(vec3(diffuse*noise), 1.);
    
}