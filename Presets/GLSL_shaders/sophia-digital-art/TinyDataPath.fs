/*{
	"CREDIT" : "Tiny data.path by yx",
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
			"MIN" : 2.0,
			"MAX" : 75.0,
			"DEFAULT" : 4.0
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
// https://www.shadertoy.com/view/Ml3cDS

void main(void)
{  
    vec2 u=iZoom * abs(isf_FragNormCoord-mouse);
    u.x*=3.;

	gl_FragColor = vec4(mix( 
        .3-.3*pow(u.x/length(u),5.), 
        step(.5,fract(sin(dot(floor(vec2(2./u.x,iSteps/u.x*u.y)),vec2(12.13,4.47)))+TIME)),
        u.x>u.y
    )*max(u.x,u.y)*2.)*vec4(iColor.rgb,1.);
}
