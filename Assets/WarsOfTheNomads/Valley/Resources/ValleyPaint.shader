Shader "WarsOfTheNomads/ValleyPaint" {
 SubShader { Tags { "RenderType"="Opaque" } Pass { Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct Input { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; };
 struct Output { float4 pos:SV_POSITION; fixed4 color:COLOR; };
 Output vert(Input v) { Output o; o.pos=UnityObjectToClipPos(v.vertex); float l=saturate(dot(UnityObjectToWorldNormal(v.normal),normalize(float3(-.4,.85,-.45)))); o.color=fixed4(v.color.rgb*(.70+.30*l),1); return o; }
 fixed4 frag(Output i):SV_Target {return i.color;}
 ENDCG
 } }
}
