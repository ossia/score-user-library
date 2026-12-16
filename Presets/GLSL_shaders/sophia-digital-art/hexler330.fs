/*{
	"CREDIT" : "hexler330 by Unknown",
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

void main(void) {
  vec2 uv = 2 * (isf_FragNormCoord - mouse) * iZoom;
  float radius = length(uv);
  float angle = atan(uv.y, uv.x);
  float col = .0;
  col += 1.5 * sin(TIME + 13.0 * angle + uv.y * 20);
  col += cos(.9 * uv.x * angle * 60.0 + radius * 5.0 - TIME * 2.);
  gl_FragColor = (1.2 - radius) * vec4(vec3(col) * iColor.rgb, 1.0);
}