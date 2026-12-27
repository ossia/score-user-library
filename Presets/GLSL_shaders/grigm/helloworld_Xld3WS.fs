/*
{
  "IMPORTED" : [

  ],
  "CATEGORIES" : [
    "test",
    "Automatically Converted"
  ],
  "DESCRIPTION" : "Automatically converted from https:\/\/www.shadertoy.com\/view\/Xld3WS by andrewww1.  test",
  "INPUTS" : [

  ]
}
*/


    
void main(){
  vec2 uv = isf_FragNormCoord;
  float aspect=RENDERSIZE.x/RENDERSIZE.y;
      
    
  vec3 c=vec3(uv,0.5+0.5*sin(TIME));
    
  gl_FragColor = vec4(c,1.0);
}