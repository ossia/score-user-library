/*{
	"CREDIT" : "Hyper-lightweight2XOR by FabriceNeyret2",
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
// https://www.shadertoy.com/view/4slXWn

#define f(a,b)sin(50.3*length(iZoom*isf_FragNormCoord*4.-vec2(cos(a),sin(b))-(1.+4.*mouse)))
void main(){float t=TIME;gl_FragColor=vec4(f(t,t)*f(1.4*t,.7*t))*vec4(iColor.rgb,1.);}