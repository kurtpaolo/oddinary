// Frontier materials use the same neutral, ice and granite swatches as the sky.
float3 Granite(float3 p,float3 n,float lit,float light,float detail){
    float2 q=float2(abs(n.x)>.68?p.z:p.x,p.y);
    float split=sin(q.x*1.6+q.y*.41+.61*sin(q.x*3.17));
    float bed=q.y+.26*sin(.89*q.x)+.07*sin(q.x*3.4)+.11*q.x+.13*sin(q.y*1.25);
    float shelf=frac(bed*.38);
    float chip=step(.78,split)*step(.63,shelf);
    float facet=dot(n,float3(-.39,.72,.57));
    float v=.36*lit+.29*light+.32*facet+.16*split-.09;
    v+=detail*(.18*step(.85,shelf)-.14*step(shelf,.12)-.21*chip);
    float3 rock=v>.64?float3(158,164,178):v>.24?float3(105,117,140):
                v>-.13?float3(66,77,102):float3(38,47,71);
    if(p.y>6&&n.y>.06&&shelf>.90&&split>.12&&detail>.5)
        rock=lit>.5?float3(220,234,245):float3(166,195,222);
    return rock;
}
float3 FrontierGround(float3 p,float3 n,float edge,float lit,float light,float detail){
    float2 q=p.xz;
    float fleck=.12*sin(3.7*q.x+sin(q.y*4))+.08*sin(dot(q,float2(1.8,2.2)));
    float roll=sin(q.x*.66+sin(q.y*.68))+.71*cos(q.y*.94-q.x*.31);
    float y=p.y+.19*roll+fleck;
    float route=q.x<0?2*sin((q.x+22)*.32)*smoothstep(9,18,-q.x):-1.5*max(q.x-10,0);
    float lane=max(-q.x-48,max(q.x-28,abs(q.y-route)*(q.x>10?.555:1)));
    lane=min(lane,min(max(-q.y,abs(q.x+22)),max(q.y+27,abs(q.x-28))));
    float grade=length(n.xz);
    bool sun=lit>.5&&light>.07;
    float3 day=roll+fleck>-.68?float3(156,196,98):float3(110,158,82);
    float3 cool=roll>.35?float3(61,117,74):float3(30,82,69);
    float3 ice=float3(220,234,245),white=float3(247,251,255);
    float3 blue=float3(166,195,222),deep=float3(109,142,181);
    float3 stone=float3(105,117,140),slate=float3(66,77,102);
    float3 ground=sun?day:cool;
    if(y<.68){
        day=y< -1.25?float3(156,120,86):y<-.96?float3(204,169,126):float3(235,217,181);
        cool=y<-.94?float3(105,76,60):float3(156,120,86);
        ground=sun?day:cool;
    }else if(grade>.20){
        float bank=dot(n.xz,float2(.86,-.56))+.15*roll;
        ground=sun?(bank>.04?float3(110,158,82):float3(61,117,74)):
                   (bank>.04?float3(61,117,74):float3(30,82,69));
    }
    // Scoured snow follows elevation. Each drift has a broad crown, a blue
    // lower edge and broken ends. Flat fields retain a quieter wind pattern.
    float heave=.12*sin(q.x*1.51+.41*q.y)+.21*sin(q.x*.69-.38*q.y)+.34*fleck;
    float drift=frac((p.y+.74*heave)*.91+.055*q.y+.16*sin(.43*q.y-.39*q.x));
    float breakUp=sin(q.x*1.14+.29*q.y)+.75*cos(.66*q.y-.55*q.x)+fleck;
    float slope=saturate((grade-.062)*3.1);
    float cut=detail*smoothstep(-.74,.47,breakUp);
    if(y>4.1){
        float tilt=dot(n.xz,float2(.94,-.55));
        float value=.38*lit+.145*roll+.48*tilt-.37*grade;
        float3 snow=value>.39?white:value>.06?ice:value>-.33?blue:deep;
        if(drift<(.04+.135*slope)*cut)snow=value>.27?blue:deep;
        if(drift>1-(.05+.21*slope)*cut)snow=value>-.15?white:ice;
        if(grade>.51&&breakUp<-.35)snow=stone;
        float3 gravel=sun?float3(158,164,178):slate;
        ground=lerp(ground,gravel,smoothstep(4.1,4.85,y));
        ground=lerp(ground,snow,smoothstep(4.85,5.6,y));
    }
    if(lane<1.75+fleck+.14*roll&&y>.64&&y<10.6){
        ground=sun?(roll>.8?float3(235,217,181):float3(204,169,126)):float3(156,120,86);
        if(y>4.4){
            ground=sun?float3(216,208,197):stone;
            if(grade>.17&&drift<.18*cut)ground=sun?float3(158,164,178):slate;
            if(grade>.21&&drift>1-.18*cut)ground=sun?ice:blue;
            if(lane>1.47+fleck)ground=sun?ice:blue;
        }
    }
    float rim=edge+.26*fleck+.038*roll;
    if(grade>.574||rim>.83)ground=Granite(p,n,lit,light,detail);
    else if(rim>.38)ground=rim>.59?slate:stone;
    else if(rim>.17)ground=y>5?(sun?white:ice):float3(204,169,126);
    return ground;
}
