Shader "Crossing/Display" {
 Properties { _MainTex("Grid",2D)="white"{} }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline"}
 Pass {
 Cull Off ZWrite Off ZTest Always
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V Vert(float3 p:POSITION,float2 uv:TEXCOORD0){ V v;v.pos=TransformObjectToHClip(p);v.uv=uv;return v;}
 half4 Frag(V v):SV_Target{
    return SAMPLE_TEXTURE2D(_MainTex,sampler_PointClamp,v.uv);
 }
 ENDHLSL
 }
 }
}