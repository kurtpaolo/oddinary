Shader "Crossing/River" {
 Properties { _Ink("Eligible",Vector)=(0,0,0,0) }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 HLSLINCLUDE
 #define RIVER 1
 #include "Surface.hlsl"
 ENDHLSL
 Pass {
 Tags {"LightMode"="UniversalForward"}
 ZWrite On Cull Off
 HLSLPROGRAM
 #pragma vertex Vertex
 #pragma fragment Water
 // Lighting uses the shared world-space sun depth texture.
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
 TEXTURE2D(_Mirror);
 float2 _MirrorWeight;
 float _EyeUnderwater,_LocalWaterY;
 float _Wet, _Reflect, _Economy;
 TEXTURE2D(_BasinMirror);
 float hashWater(float2 x){
    float3 h=frac(x.xyx*float3(.1031,.1030,.0973));
    h+=dot(h,h.yzx+33.33);
    return frac((h.x+h.y)*h.z);
 }
 float eddy(float2 p){
    float2 a=floor(p), b=frac(p);
    b=b*b*(3-2*b);
    return lerp(lerp(hashWater(a),hashWater(a+float2(1,0)),b.x),
                lerp(hashWater(a+float2(0,1)),hashWater(a+1),b.x),b.y);
 }
 float sceneZ(float2 at){return EyeDepth(SampleSceneDepth(at));}
 float DepthFade(float a,float b){return saturate((a-b-.012)/1.65);}
 float2 ripple(float2 p){return float2(sin(p.x+sin(p.y*2)),cos(p.y*1.4+sin(p.x*1.7)));}
 float4 Water(V v):SV_Target{
    float2 uv=v.pos.xy/_ScaledScreenParams.xy;
    float depth=EyeDepth(SampleSceneDepth(uv));
    float surface=EyeDepth(v.pos.z);
    float depth_fade_raw=DepthFade(depth,surface);
    float2 p=v.p.xz;
    float t=_Clock*(1-_Still);
    float3 sight=normalize(v.p-_WorldSpaceCameraPos);
    if(_EyeUnderwater>.5&&abs(v.p.y-_LocalWaterY)<.08){
        float window=smoothstep(.64,.69,sight.y+.012*sin(p.x*1.4+t));
        float3 light=lerp(float3(.063,.227,.302),float3(.29,.78,.83),window);
        return float4(SRGBToLinear(light),1);
    }
    float fp=length(fwidth(p));
    float range=distance(v.p,_WorldSpaceCameraPos);
    float graze=unity_OrthoParams.w>.5?.64:abs(sight.y);
    float broadMask=(1-smoothstep(.23,1.08,fp))*smoothstep(.06,.39,graze);
    float detailMask=broadMask*(unity_OrthoParams.w>.5?1:1-smoothstep(14,28,range));
    float3 c;
    if(_Economy>.5){
        float3 bed=LinearToSRGB(SampleSceneColor(uv));
        c=lerp(bed,lerp(float3(.29,.84,.89),float3(.072,.366,.45),depth_fade_raw),.53+.46*depth_fade_raw);
    }else{
    float2 currents=ripple(p*.68+t*.32)+.47*ripple(p.yx*1.27-t*.29);
    float2 shift=detailMask*currents*float2(.0026,.0036)*(1-_Still);
    float2 displaced=uv+shift*depth_fade_raw;
    if(sceneZ(displaced)<surface)displaced=uv;
    float3 bed=LinearToSRGB(SampleSceneColor(displaced));
    float3 reflection=0;
    float weight=_Reflect*(v.p.y>-.6?_MirrorWeight.y:_MirrorWeight.x);
    if(weight>0){
    float2 planar=saturate(uv+shift*.8);
    planar.x=1-planar.x;
    reflection=v.p.y>-.6 ? SAMPLE_TEXTURE2D_LOD(_BasinMirror,sampler_PointClamp,planar,0).rgb
                              : SAMPLE_TEXTURE2D_LOD(_Mirror,sampler_PointClamp,planar,0).rgb;
    }
    float3 pigment=lerp(float3(.29,.84,.89),float3(.072,.366,.45),depth_fade_raw);
    c=lerp(bed,pigment,.53+.46*depth_fade_raw);
    c=lerp(c,LinearToSRGB(reflection)*.61+float3(.013,.102,.135),weight*(.16+.26*depth_fade_raw));
    // Stretch in the coastal wind basis, while keeping both noise fields in world coordinates.
    float2 axis=float2(dot(p,float2(.866,-.5)),dot(p,float2(.5,.866)));
    float2 st=axis*float2(1.9/3.4,1.9);
    float broad=eddy(st+float2(.114,-.062)*t);
    float small=eddy(st*1.58-float2(.141,-.083)*t+17);
    float film=eddy(float2(axis.x*.71,axis.y*7.6+.36*small)+float2(.20,-.115)*t);
    small=lerp(.5,small,detailMask*(1-smoothstep(.15,.55,fp)));
    film=lerp(.5,film,detailMask*(1-smoothstep(.075,.245,fp)));
    broad=lerp(.45,broad,broadMask);
    float glint=smoothstep(.49,.78,.43*broad+.31*small+.26*film);
    c+=(.025*(small-.52)+.115*glint*smoothstep(.32,.71,film))*(1-_Still);
    }
    float sun=Sun(v.p,float3(0,1,0));
    if(_Terrace>.5){
        // Daylight scatters into the narrow stream even under the arch.
        c+=float3(.018,.157,.127)*depth_fade_raw;
        c=lerp(c*float3(.53,.61,.79),c,sun);
    }else if(sun<.6)c=lerp(c,float3(.038,.086,.185),.61);
    float limit=.144+.015*sin(dot(p,float2(1.6,2.7))+t);
    // Reject nearly parallel shoal beds. Only a narrow depth transition foams.
    float contact=abs(depth-surface)<limit && fwidth(depth-surface)>.07?1:0;
    float2 q=rcp(_ScaledScreenParams.xy);
    const float2 dirs[4]={float2(-1,0),float2(1,0),float2(0,1),float2(0,-1)};
    [unroll]for(int i=0;i<4;i++){
        float dz=surface-sceneZ(uv+q*dirs[i]);
        if(dz>0 && dz<limit)contact=1;
    }
    contact*=smoothstep(.23,.56,eddy(p*.94+float2(.14,-.16)*t))*smoothstep(.045,.26,graze);
    if(unity_OrthoParams.w<.5)contact*=1-smoothstep(16,32,range);
    c=lerp(c,lerp(float3(.27,.74,.81),float3(.66,.966,1),sun),contact);
    if(_Wet<.5)c=float3(.31,.61,.57);
    if(_Neutral>.5)c=dot(c,float3(.24,.59,.17)).xxx;
    return float4(SRGBToLinear(c),1);
 }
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
 }
}