Shader "Town/Sun" {
 Properties { _MainTex("Artwork",2D)="white"{} }
 SubShader { Tags{"RenderType"="Opaque"} Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float3 _Hero;float _Inside;
 struct data { float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float3 n:TEXCOORD1;float3 world:TEXCOORD2; };
 data vert(appdata_full a){
 data o;o.world=mul(unity_ObjectToWorld,a.vertex).xyz;o.p=UnityObjectToClipPos(a.vertex);o.c=a.color;o.uv=a.texcoord.xy;o.n=UnityObjectToWorldNormal(a.normal);return o;}
 float4 frag(data i):SV_Target{
 float3 n=normalize(i.n);
 float light=dot(n,normalize(float3(-0.55,0.85,-0.45)));
 float3 tex=tex2D(_MainTex,i.uv).rgb;
 float3 shade=lerp(float3(.52,.57,.69),float3(1.16,1.11,1.04),saturate(.42+light*.7));
 float3 color=lerp(i.c.rgb,tex*lerp(float3(1,1,1),i.c.rgb,step(.999,i.c.a)),i.c.a)*shade;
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
 color*=sha;
 float tile=frac(sin(dot(floor(i.world.xz),float2(53.3,93.21)))*473.2);
 color*=lerp(.79,1.0,ao)*(.91+.061*tile);
 }
 color*=.936+.064*saturate(i.world.y*2.4);
 
 return float4(color,1);}
 ENDCG
 } }
}


