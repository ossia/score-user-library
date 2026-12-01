/*{
	"CREDIT" : "Ghost by lsdlive",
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
			"MAX" : 200.0,
			"DEFAULT" : 100.0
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
// https://www.shadertoy.com/view/MsVyRh

vec2 path(float t) {
    float a = sin(t*.2+1.5),b=sin(t*.2);
    return vec2(a*2., a*b);
}

mat2 r2d(float a) {
    float c=cos(a),s=sin(a);
    return mat2(c, s, -s, c);
}

vec2 mo(vec2 p, vec2 d) {
    p.x = abs(p.x) - d.x;
    p.y = abs(p.y) - d.y;
    if(p.y>p.x)p=p.yx;
    return p;
}

float g=0.;
float de(vec3 p) {
   
    vec3 q = p;
    q.x += q.z*.1;
    q.z += TIME*.1;
    q = mod(q-1., 2.)-1.;
    float s = length(q) - .001 + sin(TIME*30.)*.005;
    
    p.xy -= path(p.z);
    
    p.xy *= r2d(p.z*.9);
    p.xy=mo(p.xy, vec2(.6, .12));
    //mo(p.xy, vec2(.9, .2));
    
    p.xy *= r2d(p.z*.5);
    
    //mo(p.zy, vec2(.1, .2));
    p.x = abs(p.x) - .4;
    float d = length(p.xy) - .02 - (.5+.5*sin(p.z))*.05;
    
    d = min(d, s);
    
    
    g+=.01/(.01+d*d);
    return d;
}

void main(void)
{  		
		vec2 uv = (isf_FragNormCoord -.5)*iZoom;
    uv.x*=RENDERSIZE.x/RENDERSIZE.y;
    
    float dt = TIME * 0.1;
    vec3 ro = vec3(0,0, -3. + dt);
    vec3 ta = vec3(0, 0, dt);
    
    ro.xy += path(ro.z);
    ta.xy += path(ta.z) + (mouse - .5) * 3.;
    
    vec3 fwd = normalize(ta -ro);
    vec3 left = cross(vec3(0,1,0),fwd);
    vec3 up = cross(fwd, left);
    
    vec3 rd = normalize(fwd + left*uv.x+up*uv.y);

    vec3 p;
    float ri,t=0.;
    for(float i=0.;i<iSteps*.01;i+=.01) {
    	ri = i;
        p=ro+rd*t;
        float d = de(p);
        if(d<.001) break;
        t+=d*.2;
    }
	vec3 bg =  vec3(.2, .6, .6)*.2; 
    vec3 col = mix(vec3(.4, .5, .5), bg,ri);
    col += g*.02;
    
    col = mix(col, bg, 1.-exp(-.01*t*t));

    gl_FragColor = vec4(col * iColor.rgb,1.0);
}
