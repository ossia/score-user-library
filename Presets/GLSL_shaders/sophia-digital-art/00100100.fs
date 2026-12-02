/*{
	"CREDIT" : "00100100 by mafik",
	"CATEGORIES" : [
		"ci"
	],
	"DESCRIPTION": "",
	"INPUTS": [
		{
			"NAME": "iZoom",
			"TYPE" : "float",
			"MIN" : 0.0,
			"MAX" : 1.0,
			"DEFAULT" : 1.0
		},
		{
			"NAME": "iSteps",
			"TYPE" : "float",
			"MIN" : 1.0,
			"MAX" : 8.0,
			"DEFAULT" : 3.0
		},
		{
			"NAME" :"mouse",
			"TYPE" : "point2D",
			"DEFAULT" : [0.5, 0.5],
			"MAX" : [1.0, 1.0],
			"MIN" : [0.0, 0.0]
		},
		{
			"NAME": "iColor", 
			"TYPE" : "color", 
			"DEFAULT" : [
				1.0, 
				1.0, 
				1.0, 
				1.0
			]
		}
	]
}
*/
// functions begin
// https://www.shadertoy.com/view/lsS3DK

float Wave00100100(float x, float s) {
	return sin(x + mod(TIME * s, 3.1415 * 2.))/2. + .5;
}
// https://www.shadertoy.com/view/lsS3DK
void main(void)
{
	vec2 uv = iZoom * isf_FragNormCoord;
	uv.x -= mouse.x - 0.5;
	uv.y -= mouse.y - 0.5;
	uv.x -= 0.5;
	uv.y -= 0.5;
	uv.x *= 2.;
	uv.y *= 2.;
	
	float t = mod(TIME* 2., 3.1415 * 2.);
	float a = 0.;
	for(float i = 1.; i <= iSteps; ++i) {	
		a += sin(t * (i * 2. - 1.)) / (i * 2. - 1.);
	}
	a = a * 1.15 / 2. + .5;
	
	float power = 2. / (1. - min(a, .98));
	float x = pow((1.+2.*a)*abs(uv.x), power);
	float y = pow(abs(uv.y), power);
	float r = RENDERSIZE.y / 2.;
	float v = pow(x+y, 1./power);
	float l = (1. - v) * r;
	float l2 = (r/2. - l*(1.-a));
	float s = clamp(min(l, l2), 0., 1.);
	vec3 col = iColor.rgb; // vec4(Wave00100100(uv.x,3.), Wave00100100(uv.y,5.), Wave00100100(uv.x*uv.y,7.),1.0);
	gl_FragColor = vec4(col * s,1.0);
}
