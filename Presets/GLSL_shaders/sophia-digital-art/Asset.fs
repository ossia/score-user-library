/*{
	"CREDIT" : "Simple Asset by Bruce Lane",
	"CATEGORIES" : [
		"ci"
	],
	"DESCRIPTION": "",
	"INPUTS": [
		{
			"NAME": "inputImage",
			"TYPE" : "image"
		},
		{
			"NAME": "iZoom",
			"TYPE" : "float",
			"MIN" : 0.1,
			"MAX" : 2.0,
			"DEFAULT" : 1.0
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


void main(void)
{
    vec2 uv = iZoom * isf_FragNormCoord; 
    vec3 rgb = IMG_NORM_PIXEL(inputImage, uv).xyz;
    gl_FragColor=vec4(rgb * iColor.rgb, 1.0);
}
