Shader "Dandong/Window" {
 Properties { _Sky ("Sky",2D)="white" {} }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _Sky;
 struct v2f {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);return o;}
 float4 frag(v2f i):SV_Target{
 float3 r=reflect(normalize(i.w-_WorldSpaceCameraPos),normalize(i.n));
 float2 uv=float2(.5-atan2(r.z,r.x)/6.283185,.5+asin(r.y)/3.141593);
 float3 sky=tex2D(_Sky,uv).rgb;
 float pane=frac(sin(dot(floor(i.w.xz*.55),float2(17,23)))*472.8);
 return float4(float3(.055,.095,.13)+min(sky,1.3)*float3(.37,.43,.48)*(.76+.38*pane),1);
 }
 ENDCG
 } }
 Fallback "Diffuse"
}
