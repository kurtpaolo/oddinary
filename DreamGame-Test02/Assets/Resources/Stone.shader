Shader "Crossing/Stone" {
 Properties { _Echo("Silk echo",Vector)=(0,0,0,0)
 _Ink("Eligible",Vector)=(0,0,0,0) }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 HLSLINCLUDE
 #include "Surface.hlsl"
 ENDHLSL
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex Vertex
 #pragma fragment Tone
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 ENDHLSL
 }
  Pass {
 Name "Buried" Tags {"LightMode"="BehindIo"}
 Cull Off ZWrite Off ZTest Greater
 HLSLPROGRAM
 #pragma vertex Vertex
 #pragma fragment Buried
 half4 Buried(V v):SV_Target{RoofClip(v.mode,v.pos.xy);return 1;}
 ENDHLSL
 }
 Pass {
 Name "Aligned" Tags {"LightMode"="CrossingFields"}
 Cull Off ZWrite Off ZTest Equal
 HLSLPROGRAM
 #pragma vertex Vertex
 #pragma fragment Aligned
 ENDHLSL
 }
 Pass {
 Tags {"LightMode"="ShadowCaster"}
 ColorMask 0 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex Shadow
 #pragma fragment Blank
 float3 _LightDirection;
 float4 Shadow(Attributes a):SV_POSITION{
    V v=Vertex(a);
    return TransformWorldToHClip(ApplyShadowBias(v.p,normalize(v.n),_LightDirection));
 }
 half4 Blank():SV_Target{return 0;}
 ENDHLSL
 }
 Pass {
 Tags {"LightMode"="DepthOnly"}
 Cull Off ZWrite On ColorMask R
 HLSLPROGRAM
 #pragma vertex Vertex
 #pragma fragment Depth
 float Depth(V v):SV_Target{RoofClip(v.mode,v.pos.xy);return v.pos.z;}
 ENDHLSL
 }
 }
}