#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
float _Clock, _WindPhase, _Neutral, _Still, _CastingSun;
float3 _Io;
float4 _Beds[14];
#include "DepthAndSun.hlsl"
float _Frontier,_MirrorView;
float _OcclusionOpen,_IoFade;
float4 _IoPixel;
void RoofClip(float mode,float2 at){
    if(mode>=0 && (mode<13.5||mode>16.5)&& (mode<3.5||mode>5.5))return;
    const float bayer[16]={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
    int2 cell=int2(at)&3;
    float threshold=(bayer[cell.x+4*cell.y]+.5)/16.;
    if(mode<0){
        if(_CastingSun<.5)clip(_IoFade-threshold);
        return;
    }
    if(_CastingSun>.5)return;
    float radius=length(at-_IoPixel.xy)/_IoPixel.z;
    float local=_OcclusionOpen*(1-smoothstep(1.35,3.24,radius));
    if(mode>=13.5&&local>=.996)clip(-1);
    if(local>0)clip(threshold-local);
}
float4 _Ink,_Echo;
struct Attributes { float4 pos:POSITION; float3 n:NORMAL;float4 sun:COLOR;float4 cool:TEXCOORD0;float2 extra:TEXCOORD1; };
struct V {float4 pos:SV_POSITION; float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 sun:COLOR;float4 cool:TEXCOORD2;float mode:TEXCOORD3;};
V Vertex(Attributes a){
    V o;
    float3 p=TransformObjectToWorld(a.pos.xyz);
    o.mode=a.extra.x;
    #ifdef RIVER
    float wave1=sin(p.x*1.8+_Clock*.85);
    float wave2=sin(p.z*1.45-_Clock*.72);
    p.y+=.018*(1-_Still)*wave1*wave2;
    #else
    // Same gust field in the main, sun, depth and reflection views.
    if(a.extra.x>=14&&a.extra.x<=16){
        float h=a.extra.y;
        float t=_WindPhase;
        float gust=sin(dot(p.xz,float2(.32,.17))-1.61*t);
        float ripple=sin(p.y*1.24+dot(p.xz,float2(.71,-.41))-2.48*t);
        float bend=smoothstep(.30,1,h);
        float sway=(.156*gust+.069*ripple)*bend+.043*h*ripple;
        p.xz+=(1-_Still)*float2(sway,.46*sway+.051*bend*sin(.53*p.x-1.9*t));
        p.y+=(1-_Still)*bend*.035*ripple;
    }
    if(a.extra.x==1){
        float2 diff=p.xz-_Io.xz;
        p.xz+=a.extra.y*(float2(.12,.054)*(.55+sin(p.x*.96-p.z*.53-_Clock*1.98))+
            .66*diff*max(0,1-length(diff)*.77));
    }

    #endif
    o.p=p; o.pos=TransformWorldToHClip(p);o.n=TransformObjectToWorldNormal(a.n);
    o.sun=a.sun;o.cool=a.cool;o.cool.a=a.extra.y;return o;
}
struct Fields {float4 normalDepth:SV_Target0;float4 eligibility:SV_Target1;};
Fields Aligned(V v){
    // Read-only hardware ZTest Equal against final opaque + river depth is the occlusion gate.
    RoofClip(v.mode,v.pos.xy); Fields o;o.normalDepth=float4(normalize(v.n),v.pos.z);o.eligibility=_Ink;
    if(abs(v.mode-8)<.1)o.eligibility.g=0;
    if(abs(v.mode-5)<.1||abs(v.mode-11)<.1&&distance(v.p,_WorldSpaceCameraPos)>12)o.eligibility.g=.7;
    if(abs(v.mode-6)<.1||abs(v.mode-13)<.1)o.eligibility.b=.25;
    if(abs(v.mode-21)<.1)o.eligibility=float4(0,0,.78,0);
    if(abs(v.mode-17)<.1)o.eligibility.b=.62;
    if((v.mode>13.5&&v.mode<16.5)||abs(v.mode-18)<.1)o.eligibility.b=.72;
    if(abs(v.mode-7)<.1||abs(v.mode-11)<.1&&abs(v.n.y)<.55)o.eligibility.b=.45;
    if(_Terrace>.5){
        o.eligibility=_Ink;
        o.eligibility.b=max(0,v.mode)/255.;
    }
    #ifdef RIVER
    o.eligibility.a=1;
    #endif
    return o;
}
#include "Alpine.hlsl"
float4 Tone(V v):SV_Target {
    if(_CastingSun>.5)return v.pos.zzzz;
    RoofClip(v.mode,v.pos.xy);

    float light=dot(normalize(v.n),_MainLightPosition.xyz);
    float lit=Sun(v.p,abs(v.mode-1)<.1?float3(0,1,0):normalize(v.n));
    if(_Terrace>.5){
        float3 key=v.sun.rgb;
        if(v.mode==24){
            // Staggered limestone flags. Fade mortar when the joint is subpixel.
            float2 tile=v.p.xz/float2(1.38,.94);
            float span=max(fwidth(tile.x),fwidth(tile.y));
            tile.x+=floor(tile.y)*.5;
            float2 border=min(frac(tile),1-frac(tile));
            float tint=frac(dot(floor(tile),float2(.314,.173)));
            float mortar=1-smoothstep(.013,.041,min(border.x,border.y));
            key*=1+((tint-.5)*.095-.14*mortar)*(1-smoothstep(.1,.28,span));
        }
        if(v.mode==27){
            float stripe=floor(v.p.x*13);
            float phase=frac(stripe*.618)*2.13;
            float flow=frac(v.p.y*(.36+.11*phase)+_Clock*(.95+.13*phase)+phase);
            key*=.85+.19*frac(stripe*.381);
            if(flow<.054||v.p.y< -.97+.11*phase||v.n.y>.78)key=float3(.79,.965,.945);
        }
        if(_MirrorView>.5)key=lerp(v.cool.rgb,key,.19+.81*lit*saturate(light*1.65));
        return float4(SRGBToLinear(key),1);
    }
    float3 c=light>.55?v.sun.rgb:light>.05?lerp(v.cool.rgb,v.sun.rgb,.58):v.cool.rgb;
    if(lit<.6&&light>.05)c=lerp(v.cool.rgb,float3(.094,.118,.22),.36);
    if(abs(v.mode-1)<.01)c=lit>.5?v.sun.rgb:v.cool.rgb;
    if(v.mode>1.5 && v.mode<3.5)c=v.sun.rgb;
    // The courier's coloured enamel and cloth retain two authored bands in deep shade.
    if(v.mode<-.5)c=light>.12 && lit>.5?v.sun.rgb:v.cool.rgb;
    if(v.mode>4.5&&v.mode<5.5)c=lerp(v.cool.rgb,v.sun.rgb,.42+.19*sin(dot(v.p,float3(.63,.42,.19))));
    // Terrain, basalt and stair stone have independent ramps before Lab mapping.
    float detail=unity_OrthoParams.w>.5?1:1-smoothstep(22,38,distance(_WorldSpaceCameraPos,v.p));
    if(abs(v.mode-18)<.1){
        float side=dot(v.n,float3(.8,.1,-.6));
        float strip=sin(v.p.x*29-v.p.z*15+sin(v.p.y*2));
        c=side+.14*strip>.48?v.sun.rgb:side+.1*strip>-.54?
            (_Frontier>.5?float3(105,76,60):float3(110,99,127))/255.:v.cool.rgb;
        if(lit>.5&&light>.54&&_Frontier>.5)c=float3(204,169,126)/255.;
    }
    if(v.mode>13.5&&v.mode<16.5){
        // Group flecks in world space so the light breaks across the leaf edges
        // without swimming during a fixed-camera pan.
        float3 q=v.p;
        float patch=sin(q.x*6+sin(q.z*8)+q.y*5)*cos(q.z*7-q.y*9+sin(q.x*5));
        float fleck=sin(dot(q,float3(17,19,-9))+.8*sin(q.y*21))*cos(q.z*23+q.x*7);
        float notch=(.21*patch+.098*fleck)*detail;
        float up=v.n.y;
        float exposure=.36*light+.38*up+.3*lit+notch;
        if(abs(v.mode-15)<.1){
            float3 leaf=exposure>1.068?float3(255,223,158):
                exposure>.713?float3(156,196,98):exposure>.39?float3(110,158,82):
                exposure>.067?float3(61,117,74):exposure>-.39?float3(30,82,69):float3(17,50,50);
            c=leaf/255.;
        }else{
            float3 green=_Frontier>.5?float3(61,117,74):float3(30,97,88);
            float3 dark=_Frontier>.5?float3(30,82,69):float3(19,60,59);
            float3 tips=_Frontier>.5?float3(110,158,82):float3(77,158,134);
            float3 needles=exposure>.923?tips:exposure>.616?(_Frontier>.5?float3(35,135,148):tips):
                exposure>.255?green:exposure>-.3?dark:float3(12,40,42);
            if(v.mode>15.5&&up+notch>.657)
                needles=exposure>.89?float3(247,251,255):exposure>.62?float3(220,234,245):
                    exposure>.18?float3(166,195,222):float3(109,142,181);
            c=needles/255.;
        }
    }
    if(abs(v.mode-11)<.1&&abs(v.n.y)<.62){
        float x=abs(v.n.x)>abs(v.n.z)?v.p.z:v.p.x;
        float y=v.p.y*2.05+.036*sin(x*2);
        float2 stone=float2(.81*x+.5*fmod(abs(floor(y)),2),y);
        float2 seam=abs(frac(stone)-.5);
        float shift=sin(dot(floor(stone),float2(73.7,17.4)));
        float damp=1-smoothstep(-1.38,.16,v.p.y+.17*sin(x*2.13));
        float3 wall=light>.24&&lit>.5?float3(59,72,107):float3(24,32,56);
        if(shift>.34)wall+=detail*float3(16,19,22);
        if(seam.x>.478||seam.y>.451)wall*=1-.28*detail;
        c=lerp(wall,float3(16,58,77),damp*.67)/255.;
    }
    if(abs(v.mode-6)<.1||abs(v.mode-12)<.1||abs(v.mode-13)<.1){
        float2 q=v.p.xz;
        float folds=sin(q.x*.62+1.17*sin(q.y*.39))+cos(q.y*.71-q.x*.33)+.38*sin(dot(q,float2(1.1,.77)));
        float bed=sin(q.y*.26+cos(q.x*.35))+.62*cos(q.x*.42)+folds*.31;
        float3 bright,shade;
        float2 slab=float2(q.x*.54+.49*fmod(abs(floor(q.y*.83)),2),q.y*.83);
        float2 seam=abs(frac(slab+.017*sin(q.yx*2.5))-.5);
        float tile=sin(dot(floor(slab),float2(13.3,55.8)));
        float fissure=abs(sin(q.y*3+sin(q.x*7)+q.x*2)-.2);
        if(abs(v.mode-13)<.1){
            bright=folds>.4?float3(120,141,168):float3(84,101,130);
            shade=float3(59,72,107);
        }else if(abs(v.mode-12)<.1){
            bright=bed>.54?float3(120,141,168):float3(84,101,130);
            shade=float3(59,72,107);
            float soil=4;
            [unroll]for(int i=0;i<14;i++){
                float2 r=(q-_Beds[i].xy)/_Beds[i].zw;
                soil=min(soil,dot(r,r));
            }
            if(soil<1+.11*sin(q.x*3+sin(q.y*5))+.07*cos(q.y*4)){
                bright=float3(100,88,120);shade=float3(40,43,66);
            }
        }else{
            float patina=bed*.46+tile*.62*detail;
            bright=patina>.74?float3(238,245,250):patina>.0?float3(208,224,236):patina>-.72?float3(163,184,204):float3(120,141,168);
            shade=patina>.04?float3(120,141,168):float3(84,101,130);
            if(seam.x>.484||seam.y>.477||tile<-.55&&fissure<.056){bright*=1-.23*detail;shade*=1-.16*detail;}
        }
        c=(lit>.5?bright:shade)/255.;
    }
    if(abs(v.mode-10)<.1){
        // Advect broken highlight filaments downhill, with irregular gaps between streams.
        float u=dot(v.p.xz,float2(.89,.46));
        float flow=v.p.y*9+_Clock*8+sin(u*6)*1.6;
        float twist=u*9+1.1*sin(u*6.7)+.24*sin(flow);
        float strand=.53*sin(twist)+.31*sin(2.41*twist+flow*.16)+.22*sin(u*23-flow*.25);
        float froth=sin(flow+sin(4*u))*.46+sin(2.32*flow+11*u)*.24;
        c=lerp(v.cool.rgb,v.sun.rgb,smoothstep(-.64,.48,strand+.28*froth));
        if(froth+strand>.77||v.p.y< -1.28+froth*.18)c=float3(.82,.976,1);
    }
    if(abs(v.mode-9)<.1)c=lit>.5?v.sun.rgb:v.cool.rgb;
    if(abs(v.mode-7)<.1){
        float3 normal=normalize(v.n);
        float mist=1-smoothstep(-1.42,-.42,v.p.y);
        float3 wall=light>.08&&lit>.5?v.sun.rgb:v.cool.rgb;
        // Geometry owns the strata. Even on the lee side, exposed benches
        // catch the cool sky while the undersides keep the deepest swatch.
        if(normal.y>.54)wall=light>.18&&lit>.5?float3(120,141,168)/255.:float3(84,101,130)/255.;
        else if(normal.y<-.23)wall=float3(16,21,41)/255.;
        else if(normal.y>.06 && light>-.48)wall=max(wall,float3(38,49,79)/255.);
        // Broad, cool bounce follows the exposed planes on the side away from the key.
        if(normal.y>-.16 && normal.y<.54 && light<.08){
            float bounce=dot(normal,float3(-.78,.36,-.49));
            if(bounce>.74)wall=max(wall,float3(59,72,107)/255.);
            else if(bounce>.18)wall=max(wall,float3(38,49,79)/255.);
        }
        c=lerp(wall,(light>.1?float3(23,94,112):float3(16,58,77))/255.,mist*.72);
    }
    if(abs(v.mode-17)<.1)c=FrontierGround(v.p,v.n,v.cool.a,lit,light,detail)/255.;
    if(abs(v.mode-21)<.1)c=v.sun.rgb;
    if(abs(v.mode-22)<.1)c=lit>.5?v.sun.rgb:float3(143,29,53)/255.;
    if(abs(v.mode-19)<.1)c=Granite(v.p,v.n,lit,light,detail)/255.;
    if(abs(v.mode-20)<.1){
        float2 q=v.p.xz;
        float chip=sin(5*q.x+sin(q.y*6))+.69*cos(q.y*4.2-q.x*2);
        float edge=v.cool.a+.026*chip;
        c=lit>.5?v.sun.rgb:v.cool.rgb;
        if(edge<.055)c=float3(66,77,102)/255.;
        else if(edge<.13)c=(lit>.5?float3(158,164,178):float3(109,142,181))/255.;
        else if(edge<.21&&chip>-.66)c=(lit>.5?float3(247,251,255):float3(220,234,245))/255.;
    }
    if(abs(v.mode-8)<.1)c=lit>.5?v.sun.rgb:v.cool.rgb;
    if(unity_OrthoParams.w<.5){
        float range=distance(_WorldSpaceCameraPos,v.p);
        if(abs(v.mode-1)<.1)c=lerp(c,float3(19,60,59)/255.,smoothstep(16,34,range));
        if(abs(v.mode-2)<.1)c=lerp(c,float3(84,101,130)/255.,.85*smoothstep(24,54,range));
    }
    if(_Neutral>.5){
        float tone=dot(c,float3(.24,.59,.17));
        c=tone.xxx;
    }
    return float4(SRGBToLinear(c),1);
}