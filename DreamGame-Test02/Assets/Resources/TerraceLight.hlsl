// Native grid, fixed sampling pattern. Reject points behind the tangent plane
// and disconnected layers (e.g. a roof several metres above the floor).
float _Contact;
float Occlusion(float2 uv,float2 px,float3 p,float3 n,float z,bool orbit){
    if(_Contact<.5)return 0;
    const float2 kernel[12]={
        float2(1,0),float2(0,1),float2(-1,0),float2(0,-1),
        float2(2,2),float2(-2,2),float2(-2,-2),float2(2,-2),
        float2(5,-2),float2(2,5),float2(-5,2),float2(-2,-5)};
    float total=0;
    float scale=orbit?clamp(11/max(z,1),1,5):1;
    [unroll]for(int i=0;i<12;i++){
        float2 at=uv+round(kernel[i]*scale)*px;
        float4 hit=SAMPLE_TEXTURE2D_LOD(_Fields,sampler_PointClamp,at,0);
        float3 delta=ComputeWorldSpacePosition(at,hit.w,UNITY_MATRIX_I_VP)-p;
        float d2=dot(delta,delta);
        float inv=rsqrt(max(.0001,d2));
        float horizon=saturate((dot(n,delta)-.006)*inv-.035);
        float facing=.5+.5*saturate(-dot(delta,hit.xyz)*inv);
        total+=horizon*facing*saturate(1-d2*1.65);
    }
    return saturate(total*.62);
}
float3 TerraceTone(float3 base,float3 n,float3 p,float kind,float ao,float cloud,bool actor,bool water){
    float3 key=LinearToSRGB(base);
    float3 view=unity_OrthoParams.w>.5?UNITY_MATRIX_V[2].xyz:normalize(_WorldSpaceCameraPos-p);
    float3 sun=_MainLightPosition.xyz;
    bool grass=kind==1||kind==12;
    bool leaf=kind==14||kind==15;
    bool brass=kind==26;
    bool timber=kind==25;
    bool lamp=kind==2;
    bool fall=kind==27;
    if(kind==1)n=normalize(float3(n.x*.23,1,n.z*.23));
    float light=dot(n,sun);
    float visibility=Sun(p,n);
    float exposure=.22+.14*n.y+.11*light+visibility*(.075+.56*max(0,light));
    exposure-=cloud*(actor?0:.135)+ao*(actor?.14:.79);
    if(kind==23)exposure+=.055+max(0,-n.z)*.36;
    if(actor)exposure=max(exposure,.51+.18*light);
    if(lamp)exposure=.94+.1*light;
    if(fall)exposure=.48+.52*key.r+.18*light+.085*visibility;
    float3 halfDir=normalize(view+sun);
    float spec=pow(saturate(dot(n,halfDir)),brass?14:timber?32:54)*visibility;
    if(!leaf&&!grass&&!actor&&kind!=24&&kind!=7){
        exposure+=spec*(brass?.94:timber?.32:water?.58:.19);
    }
    // Reserve the last stop for turned edges and glints. Each material's
    // authored key generates its own progressively cooler shadow family.
    float3 shade=key*float3(.43,.49,.67)+float3(.015,.044,.099);
    if(grass||leaf)shade=key*float3(.16,.45,.56)+float3(.003,.053,.16);
    if(actor)shade=key*float3(.68,.62,.63)+float3(.01,.014,.086);
    if(brass)shade=key*float3(.47,.52,.72)+float3(.041,.034,.11);
    float3 deep=shade*float3(.56,.58,.72)+float3(.032,.023,.032);
    float3 crease=deep*.48+float3(.032,.029,.064);
    float3 high=lerp(key,float3(1,.94,.73),brass?.86:timber?.42:.24);
    float3 paint=exposure<.09?crease:exposure<.245?deep:exposure<.45?shade:
                 exposure<.692?lerp(shade,key,.54):exposure<.948?key:high;
    if(water){
        float l=dot(key,float3(.21,.72,.07))+.07*spec-.08*cloud-.15*ao;
        paint=l<.21?float3(.064,.16,.265):l<.31?float3(.07,.29,.367):
              l<.415?float3(.087,.43,.50):l<.546?float3(.13,.62,.659):
              l<.715?float3(.34,.79,.79):float3(.76,.977,.933);
    }
    return SRGBToLinear(saturate(paint));
}
