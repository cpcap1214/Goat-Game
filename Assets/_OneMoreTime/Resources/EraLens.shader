Shader "Hidden/OneMoreTime/EraLens" {
 Properties { _MainTex ("Previous era", 2D) = "black" {} }
 SubShader { Pass {
  Cull Off ZWrite Off ZTest Always
  CGPROGRAM
  #pragma vertex vert_img
  #pragma fragment frag
  #include "UnityCG.cginc"
  sampler2D _MainTex;
  float4 _Circle;
  float4 frag(v2f_img i) : SV_Target {
   float2 p=(i.uv*float2(960,540)-_Circle.xy)/_Circle.z;
   float d=length(p);
   float4 old=float4(tex2D(_MainTex,i.uv).rgb,1);
   if(d>1.005)return old;
   float theta=atan2(p.y,p.x)+_Circle.w;
   float light=saturate(dot(p,float2(-.6,.8))*.5+.5);
   float3 metal=lerp(float3(.012,.019,.032),float3(.13,.18,.23),light);
   float edge=smoothstep(.965,.979,d)-smoothstep(.979,.994,d);
   metal+=edge*(.15+.42*light);
   metal+=.045*step(.65,cos(theta*110))*step(.941,d);
   metal+=float3(.08,.34,.41)*(1-smoothstep(.002,.007,abs(d-.927)));
   float sheen=1-smoothstep(.0,.14,abs(p.x+.46*p.y+.4));
   float4 glass=float4(.21,.60,.78,.12*sheen+.065*pow(saturate(d),6));
   float4 ring=lerp(glass,float4(metal,1),smoothstep(.91,.918,d));
   return lerp(ring,old,smoothstep(.995,1,d));
  }
  ENDCG
 } }
}
