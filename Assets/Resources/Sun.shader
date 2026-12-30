Shader "Town/Sun" {
 Properties { _MainTex("Artwork",2D)="white"{} }
 SubShader { Tags{"RenderType"="Opaque"} Pass {
 Tags {"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #pragma target 3.0
 #pragma fragment frag
 #include "UnityCG.cginc"
#include "AutoLight.cginc"
 float4 _JacketTint; float _CloseUp;float _Vowel;
 sampler2D _MainTex;
 float3 _Hero;float _Inside;
 struct data { float4 pos:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float3 n:TEXCOORD1;float3 world:TEXCOORD2; SHADOW_COORDS(3) float2 lip:TEXCOORD4; };
 data vert(appdata_full v){
 data o;o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.pos=UnityObjectToClipPos(v.vertex);o.c=v.color;o.uv=v.texcoord.xy;o.n=UnityObjectToWorldNormal(v.normal); o.lip=v.texcoord1.xy; TRANSFER_SHADOW(o) return o;}
 float4 frag(data i):SV_Target{
 float3 n=normalize(i.n);
 float3 l=normalize(_WorldSpaceLightPos0.xyz);
 float light=dot(n,l);
 float3 view=normalize(UNITY_MATRIX_V[2].xyz);
 float rim=pow(1-saturate(dot(view,n)),3);
 float vis=SHADOW_ATTENUATION(i);
 float sun=saturate(.23+.95*light)*vis;
 float3 tex=tex2D(_MainTex,i.uv).rgb;
 float3 shade=lerp(float3(.51,.55,.68),float3(.73,.72,.76),.5+.5*n.y)+sun*float3(.47,.407,.302);
 shade=lerp(shade,.34+shade*.71,_CloseUp);
 shade+=rim*float3(.28,.21,.16)*saturate(light+.6);

 // Workrooms use local lamp pools and window bounce on top of the directional pass.
 if(i.world.x>100){
  float2 pos=float2(abs(i.world.x-110),i.world.z);
  float lamp=length(float2(pos.x-3.55,pos.y-3.25*round(pos.y/3.25)));
  float warm=saturate(1-lamp*.56)*saturate(2.5-i.world.y);
  float window=saturate(1-length(float2(pos.x-3.1,pos.y-4.6))*.28);
  shade*=.84+.12*saturate(1-abs(pos.y)*.19);
  shade+=float3(.27,.12,.025)*warm*warm+float3(.09,.15,.18)*window;
  if(i.world.y<.1){
   float d=length(max(0,float2(abs(pos.x-2.78)-.47,abs(abs(pos.y)-1.58)-.91)));
   float counter=length(max(0,float2(pos.x-1.21,abs(pos.y-2.72)-.43)));
   shade*=.61+.39*smoothstep(0,.64,min(counter,d));
   shade*=.63+.37*smoothstep(0,.72,min(4.14-pos.x,4.94-pos.y));
  }
 }
  float3 fabric=lerp(i.c.rgb,tex*lerp(float3(1,1,1),i.c.rgb,step(.999,i.c.a)),i.c.a);
 if(_JacketTint.a>0){
  float red=smoothstep(.13,.39,fabric.r-max(fabric.g,fabric.b)*1.48);
  fabric=lerp(fabric,_JacketTint.rgb*fabric.r+float3(.08,.08,.08)*fabric.b,red);
 }
 float3 color=fabric*shade;
 if(i.uv.x>=2.9 && i.uv.x<4.1){
  float theta=6.2831853*i.uv.x;
  float3 halfDir=normalize(view+l);
  float shine=pow(saturate(dot(n,halfDir)),6);
  float grain=.62*sin(theta*25+i.uv.y*2)+.32*sin(theta*57-i.uv.y*3);
  color*=.95+.13*grain;
  color+=float3(.145,.102,.073)*shine*(1+grain*.48);
 }
 if(i.uv.x>=4.95 && i.uv.x<6.1){
  float2 grid=abs(frac(i.uv*float2(12,21))-.5);
  float2 band=1-smoothstep(.08,.15,grid);
  color*=1.18-.25*(band.x+band.y);
 }
 if(i.uv.x>6.9){
 float2 q=i.world.xz;
 float time=_Time.y;
 float dist=length(q-float2(20.96,-17.26));
 float waves=sin(18*q.x+sin(q.y*7+time*2)+time)*sin(13*q.y+sin(q.x*9-time*2));
 float rings=cos(30*dist-5*time+waves);
 float ripples=pow(saturate(.47+.29*rings+.27*waves),3);
 color=lerp(float3(.035,.334,.592),float3(.061,.804,.869),saturate(.9-dist*.068+.16*waves))*shade;
 color+=ripples*.38+float3(.38,.54,.53)*smoothstep(.83,.99,rings)*saturate(1-abs(dist-1.21)*4);
 }
 if(_Vowel>.03){
 float2 mouth=float2(i.lip.x/(.215+.053*_Vowel),(i.lip.y+.006-i.lip.x*i.lip.x*.19)/(.007+.04*_Vowel));
 float shape=length(mouth);
 float3 cavity=lerp(float3(.205,.038,.036),float3(.96,.80,.67),smoothstep(.19,.39,mouth.y)*smoothstep(.0,.33,1-abs(mouth.x)));
 color=lerp(color,cavity*shade,(1-smoothstep(.77,1.1,shape))*saturate(_Vowel*4));
 }
 float sheen=pow(saturate(dot(n,normalize(view+l))),24)*vis;
 color+=float3(.093,.073,.056)*sheen;
 color+=rim*.042*float3(1,.82,.62);
 if(i.world.y<.018){
 float2 pt=i.world.xz;
 float ao=saturate(abs(pt.y+6.1)*.72);
 float2 offset=pt-_Hero.xz;
 float sha=1-.33*(1-smoothstep(.04,.41,length(offset*float2(.86,1.2))));
 sha*=1-.18*(1-smoothstep(.17,.59,length((offset-float2(.31,.16))*float2(.79,1.34))));
 if(_Inside<.5){
 float2 q=float2(frac((pt.x+.6)/3.0)*3-1.5,pt.y+11.5);
 sha*=.72+.28*smoothstep(.06,.52,length(float2(max(0,abs(q.x)-.93),q.y)));
 sha*=.8+.2*smoothstep(.0,.86,abs(pt.y+6.4));
 }else{
 sha*=.72+.28*smoothstep(.0,.88,min(abs(pt.x-2.1),abs(pt.x-7.9)));
 }
 float2 tileEdge=abs(frac(pt)-.5);
 float edge=smoothstep(.469,.497,max(tileEdge.x,tileEdge.y));
 float grit=frac(52.982*frac(dot(floor(pt*143),float2(.06711,.00583))));
 color*=sha*(.966+.061*grit-.068*edge);

 float tile=frac(sin(dot(floor(i.world.xz),float2(53.3,93.21)))*473.2);
 color*=lerp(.79,1.0,ao)*(.91+.061*tile);
 }
 color*=.936+.064*saturate(i.world.y*2.4);

 if(i.world.x < -44 && i.world.x > -52){
  float2 rel=float2(i.world.x+48,i.world.z);
  if(i.world.z>1.2){
   float2 st=float2(rel.x,i.world.y-1.22);
   color*=.58+.72*exp(-dot(st,st)*.98);
   color+=float3(.053,.086,.115)*exp(-dot(st,st)*1.9);
  }
  if(i.world.y<.006 && i.world.z<1.15){
   float2 footprint=rel*float2(2.5,4.3);
   color*=1-.7*exp(-dot(footprint,footprint)*1.5);
  }
 }
 return float4(color,1);}
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
