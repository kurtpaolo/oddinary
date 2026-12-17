float _Terrace;
float EyeDepth(float raw){
    return unity_OrthoParams.w>.5 ? LinearDepthToEyeDepth(raw) : LinearEyeDepth(raw,_ZBufferParams);
}
float4x4 _SunVP;
TEXTURE2D_FLOAT(_WorldSun);
float SampleSun(float3 p,float ySign){
    float3 sp=mul(_SunVP,float4(p,1)).xyz;
    float2 uv=sp.xy*float2(.5,.5*ySign)+.5;
    float edge=max(abs(sp.x),abs(sp.y));
    float d=SAMPLE_TEXTURE2D_LOD(_WorldSun,sampler_PointClamp,uv,0).r;
    float dz=(d-sp.z)*159.9;
    float shadow=_Terrace>.5?smoothstep(.013,.031,dz):smoothstep(.035,.085,dz);
    return 1-shadow*(1-smoothstep(.9,1,edge));
}
float Sun(float3 p){return SampleSun(p,1);}
float Sun(float3 p,float3 n){return Sun(p+n*(_Terrace>.5?.029:.08));}
