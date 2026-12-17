Shader "Crossing/Pigment"{
 SubShader{
 Tags {"RenderPipeline"="UniversalPipeline"}
 Pass{
 Cull Off ZWrite Off ZTest Always
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex Vert
 #pragma fragment Paint
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
 #include "DepthAndSun.hlsl"
 TEXTURE2D(_Fields);
 TEXTURE2D(_Eligible);
 TEXTURE2D(_Behind);
 #include "TerraceLight.hlsl"
 float _Reveal,_GroundY;
 float3 _Io;
 float4 _Sky; float _Frontier;
 float4 _Palette[32],_Lab[32];
 float _EyeUnderwater,_LocalWaterY;
 float _Clock,_Quant,_Lines,_Cloud,_Rays,_Soft,_G,_NearFade,_DebugField,_EdgeDepthBias,_EdgeNormalBias;
 float3 Lab(float3 c){
    float3 xyz=mul(float3x3(.4124564,.3575761,.1804375,.2126729,.7151522,.072175,.0193339,.119192,.9503041),max(0,c))/float3(.95047,1,1.08883);
    float3 t=lerp(7.787*xyz+16./116.,pow(xyz,1./3.),step(.008856,xyz));
    return float3(116*t.y-16,500*(t.x-t.y),200*(t.y-t.z));
 }
 float3 Nearest(float3 c,bool water=false){
    float3 p=Lab(c);float dist=1e9;int best=0;
    [unroll]for(int j=0;j<32;j++){
        float3 v=p-_Lab[j].xyz;float d=dot(v,v);
        // Water and its mist use the coastal blues, teals and pale foam (0..19).
        // Keep masonry neutrals and warm enamel available to the other materials.
        if(d<dist && (!water||j<20)){dist=d;best=j;}
    }
    return _Palette[best].rgb;
 }
 float2 grad(float2 x){
    float a=frac(sin(dot(x,float2(41.33,91.57)))*15437.7)*6.283;
    return float2(cos(a),sin(a));
 }
 float perlin(float2 p){
    float2 i=floor(p),u=frac(p),w=u*u*u*(u*(u*6-15)+10);
    return .5+.88*lerp(lerp(dot(grad(i),u),dot(grad(i+float2(1,0)),u-float2(1,0)),w.x),
        lerp(dot(grad(i+float2(0,1)),u-float2(0,1)),dot(grad(i+1),u-1),w.x),w.y);
 }
 float ApplySteppedBanding(float n,float threshold,int steps){
    if(n<threshold)return 0;
    return ceil(saturate((n-threshold)/(1-threshold))*(steps+1))/(steps+1);
 }
 float Shade(float3 p){
    float3 sun=_MainLightPosition.xyz;
    float3 hit=p+sun*((26-p.y)/max(.1,sun.y));
    // A broken bank with narrow channels of open sky, advected at cloud height.
    float2 wind=float2(dot(hit.xz,float2(.84,.54))*.024,dot(hit.xz,float2(-.54,.84))*.151)
                +float2(.009,.029)*_Clock+.43;
    float cover=perlin(wind)+.16*(perlin(wind*2.17+9.4)-.5);
    return ApplySteppedBanding(saturate((cover-.365)*8+.5),.25,3);
 }
 float Shaft(float3 p,float z,bool orbit){
    float3 dir=orbit?normalize(p-_WorldSpaceCameraPos):-UNITY_MATRIX_V[2].xyz;
    float3 origin=orbit?_WorldSpaceCameraPos:p-dir*z;
    float endT=orbit?min(distance(p,origin),65.):z;
    float dt=max(0,endT-_NearFade)/32;
    float mu=clamp(dot(dir,_MainLightPosition.xyz),-1,1);
    float phase=(1-_G*_G)/(4*PI*pow(max(.001,1+_G*_G-2*_G*mu),1.5));
    float total=0;
    [loop]for(int i=0;i<32;i++){
        float t=_NearFade+(i+.5)*dt;
        float3 q=origin+dir*t;
        float lit=Sun(q)*(1-Shade(q));
        total+=lit*exp(-.021*t)*smoothstep(_NearFade,_NearFade+2,t);
    }
    float radiance=total*dt*phase;
    // Retain contrast at forward angles without saturating the entire sky.
    float exposure=radiance*(orbit?1.54:2.18)/(1+phase*26);
    return floor(saturate(exposure)*24+.5)/24;
 }
 float4 Paint(Varyings input):SV_Target{
    float2 uv=input.texcoord;
    float2 px=1/_ScaledScreenParams.xy;
    float4 a=SAMPLE_TEXTURE2D(_Fields,sampler_PointClamp,uv);
    float2 mask=SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,uv).rg;
    float3 p=ComputeWorldSpacePosition(uv,a.w,UNITY_MATRIX_I_VP);
    float z=EyeDepth(a.w);
    float3 c=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_PointClamp,uv).rgb;
    if(_Soft>0){
        float2 d=float2(px.x,0),e=float2(0,px.y);
        float3 sum=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_PointClamp,uv+d).rgb
                  +SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_PointClamp,uv-d).rgb
                  +SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_PointClamp,uv+e).rgb
                  +SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_PointClamp,uv-e).rgb;
        c=lerp(c,sum*.25,_Soft);
    }
    // Fixed world-space probe lattice, independent of camera projection.
    if(_DebugField==8){
        float2 xz=(floor(input.positionCS.xy)+(unity_OrthoParams.w>.5?float2(-1,-1):float2(0,0))+.5)*.1+float2(-20,-14);
        float3 test=float3(xz.x,2.1,xz.y);
        return float4(Sun(test),SampleSun(test,-1),Shade(test),1);
    }
    if(_DebugField==10){
        // Sample the meadow, west treads and arch deck in world coordinates.
        float2 cell=floor(input.positionCS.xy)-unity_OrthoParams.w;
        float2 patch=frac((cell+.5)/float2(128,216))-.5;
        float3 probe=float3(-15+patch.x*3,.25,-11+patch.y*3);
        if(cell.x>=128)probe=float3(-11.5+patch.x*3,(floor((patch.x+.5)*6)+1)*(.6/7),-11+patch.y*4);
        if(cell.x>=256)probe=float3(-1.5+patch.x*4,1.444,-2+patch.y*3);
        return float4(Sun(probe,float3(0,1,0)),Shade(probe),0,1);
    }
    if(_DebugField==5)return float4((dot(a.xyz,a.xyz)<.25 ? 1.0 : 0.0).xxx,1);
    if(_DebugField==1)return float4(a.xyz*.5+.5,1);
    if(_DebugField==2)return SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,uv);
    if(_DebugField==3)return float4(saturate((z-12)/18).xxx,1);
    if(_DebugField==4)return float4(Nearest(_Palette[min(31,(int)(uv.x*32))].rgb),1);
    if(_DebugField==6&&dot(a.xyz,a.xyz)<.25)return float4(1,0,1,1);
    bool orbit=unity_OrthoParams.w<.5;
    bool sky=dot(a.xyz,a.xyz)<.25||z>=_ProjectionParams.z-.01;
    float shaft=_Rays>.5?Shaft(p,z,orbit):0;
    if(_DebugField==9)return float4(shaft.xxx,1);
    float3 warmth=float3(.18,.13,.062);
    float3 horizon=_Palette[(int)_Sky.x].rgb;
    if(orbit&&sky){
        float3 ray=normalize(p-_WorldSpaceCameraPos);
        float h=saturate(ray.y);
        float3 dusk=lerp(horizon,_Palette[(int)_Sky.y].rgb,smoothstep(0,.16,h));
        dusk=lerp(dusk,_Palette[(int)_Sky.z].rgb,smoothstep(.12,.45,h));
        dusk=lerp(dusk,_Palette[(int)_Sky.w].rgb,smoothstep(.39,.9,h));
        if(_EyeUnderwater>.5)return float4(_Palette[11].rgb,1);
        float2 skyUV=ray.xz/max(.08,h+.08)+_Clock*float2(.003,.0012);
        float cloudBank=perlin(skyUV*float2(.69,2.57))+.18*perlin(skyUV*4);
        float ribbon=smoothstep(.52,.82,cloudBank)*smoothstep(.04,.21,h)*(1-smoothstep(.49,.84,h));
        dusk=lerp(dusk,_Palette[8].rgb,ribbon*.38);
        float halo=pow(saturate(dot(ray,_MainLightPosition.xyz)),16)*.22;
        if(_DebugField==11)return float4(1,0,0,1);
        if(_DebugField==12)return float4(Nearest(dusk),1);
        return float4((_Terrace>.5?dusk:Nearest(dusk))+halo*warmth*shaft,1);
    }
    float fade=orbit?smoothstep(14,36,z):0;
    float depthBias=_EdgeDepthBias*(1+fade*7);
    float normalBias=lerp(_EdgeNormalBias,1.82,fade);
    float plane=SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,uv).b;
    bool brow=plane>.8;
    bool actor=mask.r>.5&&mask.g<.5&&!brow;
    if(!actor && abs(p.y-_GroundY)<.23 && length(p.xz-_Io.xz)<.36)
        c=lerp(c,_Palette[1].rgb,.82*saturate(1-(_Io.y-_GroundY)*.82));
    float3 cloud=1;
    if(_Cloud>.5)cloud=lerp(float3(1,1,1),float3(.46,.58,.78),Shade(p));
    if(mask.r>.5&&mask.g<.5)cloud=1;
    // Sand and ochre retain their warm hue even inside a cool cloud shadow.
    if(plane>.60&&plane<.65&&c.r>c.g&&c.g>c.b)cloud=lerp(1,float3(.77,.73,.70),1-cloud.r);
    if(_Frontier>.5&&c.r>c.g*1.4&&c.g>c.b*1.4)cloud=1;
    // Sky bounce through foliage preserves the interior bands under passing clouds.
    if(plane>.69&&plane<.76)cloud=lerp(1,cloud,.35);
    if(plane>.765&&plane<.795)cloud=1;
    float fog=0;
    bool submerged=SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,uv).a>.5;
    [branch]if(_Terrace>.5&&!sky){
        float ao=Occlusion(uv,px,p,a.xyz,z,orbit);
        if(_DebugField==13)return float4(ao.xxx,1);
        c=TerraceTone(c,a.xyz,p,round(plane*255),ao,(1-cloud.r)/.54,actor,submerged);
    }else c*=cloud;
    if(submerged&&_Terrace<.5){
        // Let the water tint dominate neutral reflected masonry in deep water.
        float deep=1-smoothstep(.22,.55,c.g);
        c=lerp(c,c*float3(.54,1.10,1.08),deep);
    }
    if(plane>.15&&plane<.34)c=max(c,_Palette[5].rgb);
    if(plane>.36&&plane<.5&&abs(a.y)<.54)c=min(c,_Palette[3].rgb);
    if(orbit){
        float dist=length(p-_WorldSpaceCameraPos);
        fog=smoothstep(45,105,dist);

        float3 slate=lerp(_Palette[4].rgb,_Palette[5].rgb,smoothstep(44,89,dist));
        slate=lerp(slate,_Palette[6].rgb,smoothstep(97,160,dist));
        if(submerged){
            slate=lerp(_Palette[12].rgb,_Palette[6].rgb,smoothstep(45,90,dist));
            slate=lerp(slate,_Palette[7].rgb,smoothstep(85,132,dist));
            slate=lerp(slate,horizon,smoothstep(123,164,dist));
            if(_Frontier>.5)slate=lerp(_Palette[12].rgb,horizon,smoothstep(126,191,dist));
        }else{
            float relief=.2*clamp(dot(a.xyz,_MainLightPosition.xyz)*1.55,-1,1);
            slate*=1+relief;
        }
        if(_Frontier>.5&&!submerged){
            float relief=saturate(.56+.36*dot(a.xyz,_MainLightPosition.xyz)+.01*p.y);
            slate=lerp(_Palette[4].rgb,_Palette[7].rgb,relief);
            fog=smoothstep(55,174,dist)*.78;
            if(p.z < -82){
                float skyMist=smoothstep(94,181,-p.z);
                slate=lerp(_Palette[6].rgb,horizon,skyMist);
                fog=max(.18+.69*skyMist,fog*.75);
                if(plane>.765&&plane<.795)fog*=.12;
            }
        }
        c=lerp(c,slate,fog);
        if(_EyeUnderwater>.5){
            float depth=saturate((_LocalWaterY-p.y)*.22);
            c=lerp(c,c*float3(.42,.86,.96)+_Palette[11].rgb*.48,.72+.26*depth);
            c=lerp(c,_Palette[11].rgb,smoothstep(12,28,dist));
            shaft*=.16;
        }
    }
    // Preserve the base palette before ink and transmissive light.
    if(_Quant>.5&&_Terrace<.5)c=Nearest(c,submerged);
    if(_DebugField==12)return float4(c,1);
    if(_DebugField==11)return float4(0,SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,uv).a,orbit&&distance(p,_WorldSpaceCameraPos)<45?fog:0,1);
    if(_Lines>.5 && mask.r>.5 && !sky && (actor||fade<1)){
        bool outer=false,inner=false;
        const float2 dirs[4]={float2(-1,0),float2(1,0),float2(0,1),float2(0,-1)};
        [unroll]for(int i=0;i<4;i++){
            float2 at=uv+dirs[i]*px;
            float4 b=SAMPLE_TEXTURE2D(_Fields,sampler_PointClamp,at);
            float2 m=SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,at).rg;
            if(orbit && dot(b.xyz,b.xyz)<.25)continue;
            float dz=EyeDepth(b.w)-z;
            outer=outer || (dz>depthBias && !(actor && m.r>.5 && m.g<.5 && SAMPLE_TEXTURE2D(_Eligible,sampler_PointClamp,at).b<.5));
            bool same=all(abs(mask-m)<.1) && abs(dz)<=depthBias*.25;
            inner=inner || (same && mask.g>.8 && 1-dot(a.xyz,b.xyz)>normalBias && dot(a.xyz,_MainLightPosition.xyz)>=dot(b.xyz,_MainLightPosition.xyz));
        }
        if(outer)c=lerp(c,_Palette[1].rgb,actor?.72:(brow?.76:.36)*(1-fade));
        else if(inner)c=lerp(c,_Palette[9].rgb,(_Terrace>.5?.049:.29)*(orbit?1-smoothstep(10,26,z):1));
    }
    // The integrated visibility field is continuous in world space. Restrict the
    // shoulder of the transfer curve so scattered light cannot lift every shadow.
    float beam=smoothstep(orbit?.18:.12,orbit?.50:.33,shaft);
    float veil=orbit?1-.90*smoothstep(25,75,distance(p,_WorldSpaceCameraPos)):1;
    float value=dot(c,float3(.21,.72,.07));
    veil*=actor?.055:submerged?.105:lerp(.41,.68,smoothstep(.01,.28,value));
    c+=beam*warmth*veil*(_Terrace>.5?.55:1);
    // Self-hidden back faces must never recolour visible enamel.
    bool buried=!actor && SAMPLE_TEXTURE2D(_Behind,sampler_PointClamp,uv).r>.5;
    if(_DebugField==7)return float4(buried?1:0,actor?1:0,0,1);
    if(buried && (submerged||_Reveal>0)){
        float inside=1;
        const float2 around[4]={float2(-1,0),float2(1,0),float2(0,-1),float2(0,1)};
        [unroll]for(int k=0;k<4;k++)inside=min(inside,SAMPLE_TEXTURE2D(_Behind,sampler_PointClamp,uv+around[k]*px).r);
        if(submerged){
            float stipple=fmod(floor(uv.x/px.x)+floor(uv.y/px.y),2);
            float3 diver=inside>.5?lerp(_Palette[11].rgb,_Palette[13].rgb,stipple):_Palette[14].rgb;
            c=lerp(c,diver,.96);
        }else c=lerp(c,inside>.5?_Palette[27].rgb:_Palette[24].rgb,_Reveal);
    }
    return float4(c,1);
 }
 ENDHLSL
 }
 }
}