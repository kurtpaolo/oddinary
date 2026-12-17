using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    readonly List<(Vector3 l,Vector3 r,Vector3 a,Vector3 b)> contours=new();
    readonly Forms ribs=new(){kind=7},brow=new(){kind=8};
    void Coast(Vector3 l,Vector3 r,Vector3 a,Vector3 b)=>contours.Add((l,r,a,b));
    int tiers,tufts,rocks;
    float minBatter=90,maxBatter,minFlare=10,maxFlare;
    readonly Forms fringe=new(){kind=1},shoreRocks=new(){kind=7};
    void FinishCoast(){
        // Test against final support triangles. Skip buried and joined segments, including stair mouths.
        // Cut the continuous shoreline at lengths measured along the contour.
        // Each buttress shares a crest, lean and eroded shelf across mesh seams.
        var rand=new System.Random(16933);
        float J(float a,float b)=>Lerp(a,b,(float)rand.NextDouble());
        float width=0,used=0,shoulder=0,cut=0,slant=0,thickness=0,projection=0;
        bool moss=false,shelf=false,talus=false;
        int face=night;
        Vector3 last=Vector3.positiveInfinity;
        foreach(var (l,r,a,b) in contours){
            float length=(r-l).magnitude;
            if((last-l).sqrMagnitude>.001f)used=width;
            last=r;
            for(float s=0;s<length-.0001f;){
                if(width-used<.0001f){
                    width=J(1.25f,3.55f);used=0;shoulder=J(.25f,.76f);
                    cut=J(.37f,.63f);slant=J(-.09f,.09f);
                    projection=J(14,22);thickness=J(.10f,.28f);
                    moss=J(0,1)<.33f;shelf=J(0,1)<.72f;talus=J(0,1)<.43f;
                    face=J(0,1)<.42f?steel:slate;
                }
                float u=used/width;
                float run=Min(length-s,width-used);
                if(u<shoulder-.001f)run=Min(run,width*shoulder-used);
                float t0=s/length,t1=(s+run)/length;
                used+=run;s+=run;
                float v=used/width;
                var lo=Vector3.Lerp(l,r,t0);var hi=Vector3.Lerp(l,r,t1);
                var d0=Vector3.Lerp(a,b,t0).normalized;var d1=Vector3.Lerp(a,b,t1).normalized;
                var p=(lo+hi)*.5f;var inward=(d0+d1).normalized;
                if(!Site.Probe(p+inward*.075f,out var h)||Abs(h.point.y-p.y)>.12f)continue;
                float bottom=Site.Probe(p-inward*.15f,out var lower)?lower.point.y:-1.6f;
                if(p.y-bottom<.29f)continue;
                bool tidal=bottom< -1.38f;
                if(tidal)bottom=-1.65f;
                float depth=p.y-bottom+.08f;
                if(depth<.3f)continue;
                // Keep the lip at the support polygon. Endpoints on a shared
                // fracture have the same profile, even when split by a contour vertex.
                float Peak(float t)=>Clamp01(Min(t/shoulder,(1-t)/(1-shoulder)));
                float flare=Clamp(Tan(projection*Deg2Rad)*depth,.45f,1.05f);
                float knee=Min(depth,flare/Tan(projection*Deg2Rad));
                if(depth>=1.8f){
                    tiers++;minBatter=Min(minBatter,projection);maxBatter=Max(maxBatter,projection);
                    minFlare=Min(minFlare,flare);maxFlare=Max(maxFlare,flare);
                }
                Vector3 Node(Vector3 at,Vector3 normal,float t,int row){
                    float bulge=Peak(t),crest=.07f+bulge*thickness;
                    float bed=.46f+.12f*Sin(at.x*1.14f+at.z*.82f)+.077f*Cos(at.z*1.27f-at.x*.96f);
                    float band=Min(knee*.74f,depth*Clamp(bed+bulge*(cut-.49f)+slant*bulge*t,.24f,.71f));
                    float shoulderWidth=flare*(.37f+.63f*bulge);
                    // Preserve a clear climbing lane above solid lower terraces.
                    if(!tidal)shoulderWidth=Min(shoulderWidth,.19f+.26f*bulge);
                    Vector3 Offset(float x,float drop)=>at-normal*x-U*drop;
                    switch(row){
                        case 0:return Offset(-crest,-.032f-crest*.08f);
                        case 1:return Offset(.026f+bulge*.055f,Min(depth*.17f,.089f+crest*.43f));
                        case 2:return Offset(shoulderWidth*(.33f+bulge*.15f),band*.88f);
                        case 3:return Offset(shoulderWidth*(.59f+(shelf?.21f:0)*bulge),band);
                        case 4:return Offset(shoulderWidth*(shelf?.54f:.74f),Min(knee*.90f,band+.13f*depth));
                        case 5:return Offset(shoulderWidth,knee*.955f);
                        default:return Offset(shoulderWidth*.90f,depth);
                    }
                }
                void Course(int row,int sunlit,int dark){
                    var f=row==0&&depth>=1.2f?brow:ribs;
                    f.Face(Node(lo,d0,u,row),Node(lo,d0,u,row+1),
                           Node(hi,d1,v,row+1),Node(hi,d1,v,row),sunlit,dark);
                }
                Course(0,0x788da8,steel);
                Course(1,face,basalt);
                Course(2,shelf?0x788da8:slate,shelf?steel:basalt);
                Course(3,basalt,ink);
                Course(4,u<shoulder?slate:face,u<shoulder?basalt:night);
                Course(5,basalt,ink);
                if(u<shoulder&&v>=shoulder-.001f){
                    var side=(hi-lo).normalized;
                    if(moss||J(0,1)<.19f){
                        tufts++;
                        for(int k=0;k<13;k++){
                            var root=hi+side*J(-.57f,.57f)+d1*J(.01f,.17f)+U*.046f;
                            var leafTip=root-d1*J(.14f,.32f)+side*J(-.09f,.09f)
                                        +U*(k%3==0?J(.15f,.40f):-J(.16f,.60f));
                            var wide=side*J(.09f,.172f);
                            var mid=(root+leafTip)*.5f-d1*.082f+U*.07f;
                            fringe.Face(root-wide*.52f,root+wide*.52f,mid+wide,mid-wide,leaf,0x133c3b);
                            fringe.Tri(mid-wide,mid+wide,leafTip,k%4==0?0x4d9e86:leaf,0x133c3b,true);
                        }
                    }
                    if(tidal&&depth>1.45f){
                        // Fractured stone projecting from the upper face. A slanted
                        // cap and an offset toe keep the adjacent masses asymmetric.
                        float size=Min(1.24f,width*.48f);
                        float drop=depth*(.20f+.095f*Sin(hi.x*.81f-hi.z*.97f));
                        var top=hi-d1*.075f-U*drop;
                        var toe=top-d1*(flare*.44f)+side*(size*slant)-U*Min(1.88f,depth*.48f);
                        Vector3 Shoulder(int k,bool upper){
                            float a=(k%5)*2*PI/5+.63f+slant;
                            float reach=upper?.32f:.49f;
                            var middle=upper?top:toe;
                            return middle+side*(size*Cos(a)*(upper?.64f:.90f))
                                -d1*(reach*Sin(a))+U*(Cos(a)*slant*1.5f+Sin(a)*.085f);
                        }
                        if(Sin(hi.x*1.73f+hi.z*.81f)>.02f){
                            for(int k=0;k<5;k++){
                                var x=Shoulder(k,true);var y=Shoulder(k+1,true);
                                ribs.Face(y,Shoulder(k+1,false),Shoulder(k,false),x,k%2==0?slate:steel,k==0?night:basalt);
                                ribs.Tri(top+U*.09f,y,x,0x788da8,steel);
                            }
                        }
                    }
                    if(tidal&&depth>1.45f&&J(0,1)<.58f){
                        // Offset the beds along the fracture to avoid concentric bands.
                        float size=J(.64f,1.23f);
                        var foot=hi-d1*flare*.46f+side*J(-.43f,.43f);
                        foot.y-=depth*J(.56f,.77f);
                        shoreRocks.Rock(foot,new(Min(1.36f,width*.73f),depth*size*.62f,Min(1.12f,width*.58f)),
                            J(.42f,.82f),face,basalt,6,J(0,5),J(-.21f,.21f));
                    }
                    if((talus||J(0,1)<.26f)&&tidal){
                        for(int k=0;k<3;k++){
                            var rock=hi-d1*(flare+J(.07f,.56f))+side*J(-.57f,.57f);
                            float size=J(.64f,1.59f)*(k==0?1.27f:.83f);
                            rock.y=-1.52f;
                            float rise=size*J(.95f,1.75f),cap=J(.26f,.66f),turn=J(0,6),lean=J(-.26f,.26f);
                            // Keep the west swimming channel clear of loose skerries.
                            if(Abs(rock.x+53)<1.64f&&rock.z> -36&&rock.z< -30)continue;
                            shoreRocks.Rock(rock,new(size,rise,size*.87f),cap,k==0?steel:slate,basalt,5+k,turn,lean);
                            rocks++;
                        }
                    }
                }
            }
        }
        fringe.Make("Hanging sea grass",0,null,false);
        Solid(shoreRocks,"Tidal skerries",Site.Cliff);
        brow.Make("Cliff brow | exposed bevels",19);
        Solid(ribs,"Battered basalt and stepped shelves",Site.Cliff);
    }
    public readonly List<(Vector3 a,Vector3 b,float width,int steps)> joins=new();
    public readonly List<(Vector3 p,Vector3 d,float w)> mouths=new();
    void Threshold(Vector3 center,Vector3 dir,float w,bool posts){
        mouths.Add((center,dir,w));
        dir=dir.normalized;var side=Vector3.Cross(U,dir);
        float angle=Yaw(dir),half=w*.5f;
        Vector3 At(float x,float z)=>center+x*side+z*dir;
        // The threshold spreads onto a full-depth stone abutment. No emissive deck detail continues inland.
        for(int i=0;i<12;i++){
            float t=i/12f,u=(i+1f)/12f;
            Vector3 Fan(float a){
                float phi=PI*a;
                return At((half+.46f)*Cos(phi),-.99f*Sin(phi));
            }
            var l=Fan(t);var r=Fan(u);
            var top=center;
            land.Tri(top,l,r,silver,steel);
            stonework.Face(l-U*.17f,r-U*.17f,r-U*(center.y+5),l-U*(center.y+5),basalt,night);
            land.Face(l,r,r-U*.17f,l-U*.17f,slate,night);
        }
        // Close only the vertical face. The fan already supplies the landing.
        var edge=side*(half+.46f);
        land.Face(center-edge,center+edge,center+edge-U*.96f,center-edge-U*.96f,slate,night);
        int saved=landstone.kind;landstone.kind=7;
        for(int s=-1;s<=1;s+=2){
            var pad=At(s*(half-.17f),0);
            Disk(stonework,pad-U*.065f,.52f,.52f,center.y+5,slate,ink,0,8);
            if(posts)Pillar(pad,1.09f,.277f,true);
            for(int j=0;j<2;j++){
                var foot=At(s*(half+.19f+.38f*j),-.28f-.22f*j);
                landstone.Rock(foot-U*.47f,new(.93f,1.04f-.22f*j,.89f),.65f,basalt,night,7,j);
                Disk(landstone,foot-U*(.32f+j*.05f),.30f,.30f,center.y+5,night,ink,0,7);
            }
            var inland=At(s*(half+1.34f),-1.45f);
            var root=At(s*(half+.13f),-.08f);
            Strip(stonework,root-U*1.81f,inland-U*1.06f,root+U*.73f,inland-U*.14f,side,side,.24f,slate,night);
            Strip(trim,root+U*.73f,inland-U*.14f,root+U*.86f,inland-U*.01f,side,side,.28f,silver,steel);
            var bloom=At(s*(half+.3f),-.37f);
            Blooms(bloom,.34f,.37f,42);
            for(int j=0;j<3;j++){
                var at=At(s*(.78f+j*.36f),-.39f-.094f*(j%2));
                Disk(trim,at+U*(.045f+j*.035f),.15f,.12f,.14f,stone,steel,.08f,6);
            }
        }
        landstone.kind=saved;
    }
    public static Vector3 IsthmusPoint(Vector3 from,Vector3 to,float w,float t,int s){
        var d=to-from;d.y=0;
        float r=w*(.51f+.15f*Cos(2*PI*t)+.046f*Sin(5*PI*t+s));
        return Vector3.Lerp(from,to,t)+Vector3.Cross(Vector3.up,d.normalized)*(s*r+.43f*Sin(PI*t))+Vector3.up*.006f;
    }
    void Isthmus(Vector3 from,Vector3 to,float w){
        var d=to-from;d.y=0;
        var side=Vector3.Cross(U,d.normalized);
        Vector3 At(float t,int s)=>IsthmusPoint(from,to,w,t,s);
        int n=Max(10,CeilToInt(d.magnitude/.52f));
        for(int i=0;i<n;i++){
            float l=i/(float)n,r=(i+1f)/n;
            land.kind=6;
            land.Face(At(l,-1),At(r,-1),At(r,1),At(l,1),steel,night);
            land.kind=7;
            for(int s=-1;s<=1;s+=2){
                var a=At(l,s);var b=At(r,s);
                land.Face(a,b,b-U*9,a-U*9,night,0x0a0f1f);
                Coast(a,b,-s*side,-s*side);
                if(i%3==0)Blooms(a-s*side*.64f,.47f,.42f,50);
                if(i%2==0)Disk(landstone,a-side*s*(1.03f+.24f*Sin(i))+U*.024f,.31f,.25f,.076f,steel,night,.1f,7);
            }
            land.kind=0;
        }
    }
    // Open-bottom section. Adjacent sections meet along the exact same cross section.
    static void Strip(Forms f,Vector3 a,Vector3 b,Vector3 topA,Vector3 topB,
                      Vector3 rightA,Vector3 rightB,float half,int lit,int shade){
        var l=rightA*half;var r=rightB*half;
        f.Face(topA-l,topB-r,topB+r,topA+l,lit,shade);
        f.Face(a+l,topA+l,topB+r,b+r,lit,shade);
        f.Face(a-l,b-r,topB-r,topA-l,lit,shade);
    }
    void Steps(Vector3 from,Vector3 to,float width=4,int color=stone){
        var d=to-from;d.y=0;
        float h=Abs(to.y-from.y),len=d.magnitude;
        if(h<=.63f&&len>4.6f||from.x==-32&&len>5){joins.Add((from,to,width,0));Isthmus(from,to,width);return;}
        var dir=d.normalized;var side=Vector3.Cross(U,dir);float angle=Yaw(dir);
        int n=Max(2,RoundToInt(h/.165f)-1);float tread=len/n,baseY=Min(from.y,to.y)-.87f;
        joins.Add((from,to,width,n));
        Threshold(from,dir,width,true);Threshold(to,-dir,width,true);
        for(int i=0;i<n;i++){
            var p=from+dir*(tread*i);
            p.y=Lerp(from.y,to.y,(i+1f)/(n+1));
            var q=p+dir*tread;
            var lateral=side*(width*.5f);
            land.kind=8;
            land.Face(p-lateral,q-lateral,q+lateral,p+lateral,stone,silver);
            var high=p.y>from.y?p:q;
            var low=high-U*(h/(n+1));
            land.Face(low-lateral,high-lateral,high+lateral,low+lateral,slate,basalt);
            land.kind=0;
            for(int s=-1;s<=1;s+=2){
                var c=(p+q)*.5f+s*lateral;
                Site.Block("Stone balustrade",c+U*(.435f),new(.36f,.87f,tread),angle);
            }
        }
        // A single rising parapet on either side. No facing quads between treads.
        for(int s=-1;s<=1;s+=2){
            var l=from+s*side*(width*.5f);var r=to+s*side*(width*.5f);
            float top=.79f;
            var x=l+U*top;var y=r+U*top;
            var a=l;a.y=baseY;var b=r;b.y=baseY;
            Strip(stonework,a,b,x,y,side,side,.18f,steel,night);
            Strip(trim,x,y,x+U*.09f,y+U*.09f,side,side,.222f,silver,steel);
            var off=side*s;
            Strip(trim,a+U*.09f,b+U*.09f,a+U*.23f,b+U*.23f,side,side,.26f,slate,ink);
            int bays=Max(1,RoundToInt(len/2.5f));
            for(int k=0;k<=bays;k++){
                float u=k/(float)bays;
                var start=Vector3.Lerp(a,b,u)+off*.235f;
                float height=Vector3.Lerp(x,y,u).y-baseY;
                stonework.Block(start+U*height*.49f,new(.37f,height*.98f,.33f),steel,night,angle);
                trim.Block(start+U*(height-.18f),new(.445f,.17f,.46f),silver,slate,angle);
                if(k==bays)continue;
                float pitch=len/bays;
                var center=start+dir*pitch*.5f;
                float spring=Min(height,Vector3.Lerp(x,y,(k+1f)/bays).y-baseY)-.7f;
                if(spring<.45f)continue;
                Vector3 Voussoir(int i,float inset){
                    float rad=i*PI/8;
                    return center+dir*(Cos(rad)*(pitch*.38f-inset))+U*(spring+Sin(rad)*(.49f-inset));
                }
                for(int i=0;i<8;i++){
                    trim.Face(Voussoir(i,0),Voussoir(i+1,0),Voussoir(i+1,.15f),Voussoir(i,.15f),steel,slate);
                    var foot=center+U*.22f-off*.039f;
                    stonework.Tri(foot,Voussoir(i,.15f)-off*.039f,Voussoir(i+1,.15f)-off*.039f,night,ink);
                }
            }
        }
        var head=to.y>from.y?to:from;
        var bottom=head-U*(h/(n+1));
        var half=side*(width*.5f);
        land.Face(bottom-half,head-half,head+half,bottom+half,slate,basalt);
        var mid=(from+to)*.5f;mid.y=baseY;
        stonework.Block(mid,new(width+.28f,.39f,len),basalt,ink,angle);
        for(int s=-1;s<=1;s+=2){
            var axis=mid+s*side*(width*.5f-.31f);
            int supports=Max(2,CeilToInt(len/3.4f));
            for(int j=0;j<supports;j++)
                Disk(stonework,axis+dir*(len*.88f*(j/(supports-1f)-.5f)),.49f,.49f,baseY+5.3f,steel,night,0,8);
        }
    }
}
