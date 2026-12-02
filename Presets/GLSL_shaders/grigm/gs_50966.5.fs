/*
{
  "CATEGORIES" : [
    "Automatically Converted",
    "GLSLSandbox"
  ],
  "INPUTS" : [

  ],
  "DESCRIPTION" : "Automatically converted from http:\/\/glslsandbox.com\/e#50966.5"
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


float rand(float n){return hashFloat(n);}

float noise(float p){
	float fl = floor(p);
  float fc = fract(p);
	return mix(rand(fl), rand(fl + 1.0), fc);
}

float getLine(vec2 p, float y){
	float margin = 0.15;
	
	vec2 pos = p;
	float a = TIME * 100. + y * 31.;
	vec2 lineCenter = vec2(0.5, y);
	
	pos -= lineCenter;
	pos *- mat2(cos(a), -sin(a), sin(a), cos(a));
	pos += lineCenter;
	
	
	float marginb = 0.005;
	float b = 0.004;
	float t = y;
	
	const float N = 5.;
	for(float i = 0.; i <= N; i += 1.0001){
		float scale = 0.03/(N+-0.9*i+y*y*24.+sin(10.*t));
		t += noise(t+(pos.x + y+TIME*0.1*y) * (100.+20.*i*i-y*250.)) * scale;
		
	}
	float f = (smoothstep(t - b, t, pos.y) - smoothstep(t, t + b, pos.y));	
	f *= smoothstep(margin - marginb, margin, pos.x) - smoothstep(1. - margin, 1. -  margin + marginb, pos.x);
	f *= 0.8;
	
	float light = 0.5 + 0.5 * sin(TIME * .2);
	vec2 point = vec2(margin + light * (1. - margin * 2.), t);
	f += .008 / distance(pos, point);
	return f;
}

void main( void ) {
	vec2 p = isf_FragNormCoord;
	float f = 0.;
	
	for(int i = 0; i < 10; i++){
		f += getLine(p, 0.1 + (0.8) / 10. * float(i)); 
	}
	
	vec3 color = vec3(0., .4, .6) * f;
	gl_FragColor = vec4(color, 1.);
}