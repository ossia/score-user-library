/*{
	"CREDIT": "by mojovideotech",
  "CATEGORIES": [
    "Generator"
  ],
  "DESCRIPTION": "",
  "INPUTS": [
    {
      "MAX": [
        1.5,
        1.5
      ],
      "MIN": [
        -0.5,
        -0.5
      ],
      "NAME": "mouse",
      "DEFAULT":[0.5,0.5],
      "TYPE": "point2D"
    },
                    {
            "NAME": "density",
            "TYPE": "float",
           "DEFAULT": 0.05,
            "MIN": 0.0005,
            "MAX": 0.1
          },
          {
            "NAME": "shape",
            "TYPE": "float",
           "DEFAULT": 0.125,
            "MIN": 0.0001,
            "MAX": 0.9
          },
           {
            "NAME": "speed",
            "TYPE": "float",
           "DEFAULT": 0.03,
            "MIN": -0.1,
            "MAX": 0.1
          },
           {
            "NAME": "Tau",
            "TYPE": "float",
           "DEFAULT": 11.0,
            "MIN": 2.0,
            "MAX": 100.0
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

// ParticleZoom by mojovideotech
// http://glslsandbox.com/e#24972.0


#ifdef GL_ES
precision mediump float;
#endif


float ran(vec2 seed) {
    return hashFloat(seed.x + seed.y * 1e3);
}

float Cell(vec2 coord) {
    vec2 cell = fract(coord) * vec2(.5, 2.) - vec2(.1, .5);
    return (1. - length(cell * 2. - 1.)) * step(ran(floor(coord)), density) * 5.;
}

void main(void) {

    vec2 p = isf_FragNormCoord - mouse;
	p.x*=RENDERSIZE.x/RENDERSIZE.y; 

    float a = fract(atan(p.x, p.y) / Tau);
    float d = length(p);

    vec2 coord = vec2(pow(d, shape), a) * 256.;
    vec2 delta = vec2(-TIME * speed * 256., 1.0);

    float c = 0.;
    for (int i = 0; i < 8; i++) {
        coord += delta;
        c = max(c, Cell(coord));
    }

    gl_FragColor = vec4(c * d);
}