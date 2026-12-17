Shader "Crossing/Echo" {
 Properties { _Fade("Age weight",Float)=0 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #include "Surface.hlsl"
 #pragma vertex Vertex
 #pragma fragment Ghost
 float _Fade;
 float4 Ghost(V v):SV_Target {
    float3 baseColor=lerp(v.cool.rgb,v.sun.rgb,.58+.39*max(0,v.n.y));
    float3 spectral=lerp(float3(.23,.31,.65),float3(.57,.97,1),saturate(baseColor.r));
    return float4(SRGBToLinear(lerp(baseColor,spectral,.27)),_Fade);
 }
 ENDHLSL
 }
 }
}
