/*{
	"CREDIT" : "Circular by r1",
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
// https://www.shadertoy.com/view/XslSRj
void main(void){
	float d = iZoom * distance(gl_FragCoord.xy, RENDERSIZE.xy * mouse);
	float x = sin(5.0+0.1*d + TIME*-4.0) * 5.0;
	x = clamp( x, 0.0, 1.0 );
	gl_FragColor = vec4(x * iColor.rgb, 1.0);
}