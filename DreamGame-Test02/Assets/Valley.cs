using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Obsidian Shoals. All dimensions are metres. Only the instrument races, pollen and sentinels move.
public partial class Valley : WorldMap {
    const int ink=0x101529,night=0x182038,basalt=0x26314f,slate=0x3b486b,steel=0x546582,
        silver=0xa3b8cc,stone=0xd0e0ec,snow=0xeef5fa,aqua=0x4ac6d4,ice=0xa8f6ff,
        teal=0x175e70,leaf=0x1e6158,gold=0xffdf9e,amber=0xffb54c;
    static Vector3 U=>Vector3.up;
    static Vector3 P(float x,float z,float y=0)=>new(x,y,z);
    static Vector3 R(float t)=>P(Sin(t),Cos(t));
    static float Yaw(Vector3 d)=>Atan2(d.x,d.z)*Rad2Deg;
    readonly System.Random rng=new(1729);
    float Rand(float lo=0,float hi=1)=>Lerp(lo,hi,(float)rng.NextDouble());
    Forms landstone=new(),land=new(),stonework=new(){kind=11},trim=new(),glass=new(),pine=new(),grass=new(){kind=1},lights=new(){kind=2};
    readonly List<(Transform t,Vector3 p,float speed)> hover=new();
    readonly List<(Transform t,Vector3 p)> sparks=new();

    public Transform incursion;
    static GameObject Solid(Forms f,string name,int layer){
        var obj=f.Make(name,layer);
        obj.AddComponent<MeshCollider>().sharedMesh=obj.GetComponent<MeshFilter>().sharedMesh;
        return obj;
    }
    Forms.Join join=new();
    public string facetReport;
    void Bake(string name){
        join.Resolve(land);join.Resolve(stonework);join.Resolve(trim);join.Resolve(lights);join.Resolve(landstone);
        if(landstone.Mode(0)>=0)Solid(landstone,name+" | buttress stones",Site.Solid);
        landstone=new();var ground=Solid(land,name,Site.Tread);
        soils[ground.GetComponent<MeshCollider>()]=land;land=new();
        Solid(stonework,name+" | masonry",Site.Solid);stonework=new(){kind=11};
        trim.Make(name+" | trim",8,null,false);trim=new();
        lights.Make(name+" | enamel",0,null,false);lights=new(){kind=2};
        
    }
    void Disk(Forms f,Vector3 p,float x,float z,float depth,int a,int b,float rough=0,int n=48){
        Vector3 At(int i){
            float t=2*PI*i/n;
            float r=1+rough*(.56f*Sin(t*5+p.x)+.29f*Sin(t*9+p.z)+.15f*Cos(t*13));
            return p+P(x*Sin(t)*r,z*Cos(t)*r);
        }
        for(int i=0;i<n;i++){
            var l=At(i);var r=At((i+1)%n);
            if(f==land){
                int saved=f.kind;
                f.kind=saved==12?12:x>1.1f?6:0;
                f.Tri(p,l,r,a,b);
                f.kind=7;
                f.Face(l-U*depth,r-U*depth,r,l,night,0x0a0f1f);
                if(depth>1&&x>1)Coast(l,r,(p-l).normalized,(p-r).normalized);
                f.kind=saved;
            }else{
                f.Tri(p,l,r,a,b);
                f.Face(l-U*depth,r-U*depth,r,l,a,b);
            }
        }
    }
    static void Band(Forms f,Vector3 p,float radius,float width,int a,int b,float begin=0,float end=360){
        int count=CeilToInt((end-begin)/6);
        for(int i=0;i<count;i++){
            var l=R(Lerp(begin,end,(float)i/count)*Deg2Rad);var r=R(Lerp(begin,end,(i+1f)/count)*Deg2Rad);
            f.Face(p+l*(radius-width),p+l*radius,p+r*radius,p+r*(radius-width),a,b);
        }
    }
    static void Beam(Forms f,Vector3 a,Vector3 b,float width,float thick,int lit,int shade,Vector3 normal){
        var side=Vector3.Cross(normal,b-a).normalized*width*.5f;
        var back=Vector3.Cross(b-a,side).normalized*thick*.5f;
        f.Face(a-side+back,b-side+back,b+side+back,a+side+back,lit,shade);
        f.Face(a+side-back,b+side-back,b-side-back,a-side-back,lit,shade);
        f.Face(a+side+back,b+side+back,b+side-back,a+side-back,lit,shade);
        f.Face(a-side-back,b-side-back,b-side+back,a-side+back,lit,shade);
        f.Face(a-side-back,a-side+back,a+side+back,a+side-back,lit,shade);
        f.Face(b-side+back,b-side-back,b+side-back,b+side+back,lit,shade);
    }
    void Island(Vector3 p,float x,float z,int a=slate,float edge=.09f){
        land.kind=12;Disk(land,p,x,z,p.y+5,a,night,edge,64);land.kind=0;
    }
    void Crag(Vector3 p,float rx,float rz,float twist,int n){
        Vector3 At(int k){
            float t=(k%n)*2*PI/n+twist;
            float size=1+.14f*Sin(t*3+twist)+.065f*Cos(5*t);
            return p+P(rx*Sin(t)*size,rz*Cos(t)*size);
        }
        for(int i=0;i<n;i++){
            var l=At(i);var r=At(i+1);
            land.kind=13;land.Tri(p,l,r,steel,slate);
            land.kind=7;
            Vector3 Belt(Vector3 x,float t,float scale){
                var v=x-p;float wave=Sin(v.x*4+v.z*3+twist);
                return p+v*(scale+.048f*wave)-U*((p.y+5.5f)*t+wave*.09f);
            }
            Vector3 a=Belt(l,.17f,1.17f),b=Belt(r,.17f,1.17f);
            var c=Belt(l,.27f,1.07f);var d=Belt(r,.27f,1.07f);
            land.Face(a,b,r,l,steel,basalt);land.Face(c,d,b,a,slate,night);
            land.Face(Belt(l,1,1.34f),Belt(r,1,1.34f),d,c,basalt,ink);
            Coast(l,r,(p-l).normalized,(p-r).normalized);
        }
        land.kind=0;
    }
    void Plaza(Vector3 p,float radius){
        Island(p-U*.14f,radius-.06f,radius-.06f,basalt,0);
        Disk(land,p,radius,radius,1.02f,stone,steel,0,60);
        // Lay out the bands in disjoint radial lanes. The central enamel is inset.
        Band(trim,p+U*.041f,radius-.20f,.32f,snow,silver);
        Band(trim,p+U*.041f,radius-.57f,.18f,slate,night);
        Band(trim,p+U*.041f,2.51f,.11f,steel,basalt);
        Band(lights,p+U*.041f,2.36f,.105f,ice,teal);
        Disk(trim,p+U*.042f,1.82f,1.82f,.09f,silver,steel);
        for(int j=0;j<16;j++){
            float t=j*PI/8;
            float start=2.60f,end=radius-1.16f;
            var loc=p+R(t)*((start+end)*.5f);
            Band(trim,p+U*.041f,radius-.82f,.21f,j%4==0?teal:silver,steel,t*Rad2Deg,t*Rad2Deg+17);
            if(j%4!=0){
                trim.Block(loc,new(.055f,.082f,end-start),silver,steel,t*Rad2Deg);
                continue;
            }
            lights.Block(loc,new(.103f,.084f,end-start),ice,teal,t*Rad2Deg);
            for(int s=-1;s<=1;s+=2)
                trim.Block(loc+R(t+PI/2)*(.17f*s),new(.078f,.087f,end-start),snow,steel,t*Rad2Deg);
        }
    }
    void Pillar(Vector3 p,float h,float r,bool light=false){
        if(light&&h<2)h=2.11f;
        // Turn the shaft, collars and enamel as one profile with shared boundaries.
        float unit=Min(1,h/1.2f);
        float y0=-.08f,r0=r*1.18f;
        void Course(Forms f,float y,float radius,int bright,int dark){
            for(int i=0;i<10;i++){
                var a=R(i*PI/5);var b=R(((i+1)%10)*PI/5);
                var lo=p+U*y0;var hi=p+U*y;
                if(radius==0)f.Tri(hi,lo+a*r0,lo+b*r0,bright,dark);
                else f.Face(lo+a*r0,lo+b*r0,hi+b*radius,hi+a*radius,bright,dark);
            }
            y0=y;r0=radius;
        }
        Course(stonework,.25f*unit,r*1.18f,slate,ink);
        Course(stonework,.30f*unit,r*1.05f,steel,slate);
        Course(lights,.39f*unit,r*1.05f,light?gold:aqua,teal);
        Course(stonework,.45f*unit,r*.77f,stone,steel);
        Course(stonework,h-.45f*unit,r*.77f,stone,steel);
        Course(stonework,h-.38f*unit,r*1.18f,steel,slate);
        Course(stonework,h-.16f*unit,r*1.18f,slate,ink);
        Course(lights,h-.075f*unit,r*1.18f,light?gold:aqua,teal);
        Course(stonework,h,r*.96f,stone,steel);
        if(light){
            Course(stonework,h+.045f,r*.58f,stone,steel);
            Course(lights,h+.245f,r*.58f,ice,teal);
            Course(lights,h+.29f,r*.42f,ice,teal);
        }
        Course(light?lights:stonework,y0,0,light?ice:stone,steel);
        Site.Block("Fluted pier",p+U*(h/2),new(r*1.75f,h,r*1.75f));
    }
    readonly Dictionary<Collider,Forms> soils=new();
    readonly List<(Vector3 p,float h)> trees=new();
    readonly List<(Vector3 p,Vector3 r,Vector3 cross,float h,int c)> seeds=new();
    readonly Forms canopy=new(){kind=14};
    int rooted,planted;
    public string planting;
    bool Soil(Vector3 at,out RaycastHit h,bool tree=false){
        if(!Site.Probe(at,out h)||Abs(h.point.y-at.y)>.095f||h.normal.y<.85f||
           !soils.TryGetValue(h.collider,out var mesh))return false;
        int mode=mesh.Mode(h.triangleIndex);
        if(mode!=12&&!(tree&&mode==13))return false;
        if(h.point.y<Walker.Water(at)-.01f)return false;
        if(Abs(at.x+24)<2.82f&&at.z< -19.6f&&at.z> -32.5f)return false;
        if(Physics.CheckSphere(h.point+U*.21f,.4f,Site.Barriers))return false;
        for(int i=0;i<12;i++){
            var p=h.point+R(i*PI/6)*.405f;
            if(!Site.Probe(p,out var side)||side.normal.y<.85f||Abs(side.point.y-h.point.y)>.045f||
               h.collider!=side.collider||mesh.Mode(side.triangleIndex)!=mode)return false;
        }
        return true;
    }
    // These beds are also passed to Surface so the exposed soil and planting share a boundary.
    static readonly Vector4[] beds={
        new(-31,-24,4,7),new(-16,-11,4,2.5f),new(-13,-14,2,2),
        new(17,-18,5,2.7f),new(37,-12,4,4),new(18,12,1.6f,1.5f),
        new(22,20,2.3f,1.4f),new(40,33,4,5),new(22,34,3,4),
        new(-16,26,4,4),new(-34,27,3,4),new(-54,-23,4,4),
        new(-21,-46,2.3f,4),new(54,-10,3,2)};
    bool Meadow(Vector3 p,float inset){
        foreach(var bed in beds){
            var q=new Vector2((p.x-bed.x)/(bed.z-inset),(p.z-bed.y)/(bed.w-inset));
            if(q.sqrMagnitude<.85f)return true;
        }
        return false;
    }
    void Blooms(Vector3 p,float x,float z,int count,bool garden=false){
        for(int i=0;i<count;i++){
            var r=R(Rand(0,2*PI));var v=p+P(r.x*x,r.z*z)*Sqrt(Rand());
            float h=Rand(.18f,.57f);
            var cross=R(Rand(0,PI*2))*.071f;
            if(garden)continue; // the conservatory uses its own sculpted specimens
            float bank=Sin(v.x*2.01f+Sin(v.z))+Cos(v.z*2.7f+Sin(v.x*.74f));
            if(bank<-.76f&&i%4!=0)continue;
            int c=bank<.1f||i%3==1?(i%2==0?leaf:0x4d9e86):i%4==0?ice:i%3==0?0xddd8e6:snow;
            seeds.Add((v,r,cross,h*(bank<0?.7f:1),c));
        }
    }
    void Pine(Vector3 p,float h,bool solid=true)=>trees.Add((p,Clamp(h+6.35f,8.5f,12.5f)));
    void RootPlants(){
        var placed=new List<Vector3>();
        foreach(var (at,h) in trees){
            if(!Soil(at,out var hit,true)||placed.Exists(x=>(x-at).sqrMagnitude<6.25f))continue;
            var p=hit.point;placed.Add(p);rooted++;
            Conifer(p,h,false);
        }
        FinishTrees();
        PlantGrass();
    }
    void FinishTrees(){
        join.Resolve(pine);join.Resolve(canopy);
        Solid(pine,frontier?"Rooted trunks":"Coastal cypress",10);Solid(canopy,"Overhead crowns",WorldMap.Crown);
        Physics.SyncTransforms();
    }
    void PlantGrass(){
        foreach(var (at,r,cross,h,c) in seeds){
            if(!Soil(at,out var ground)||!Meadow(at,.36f))continue;
            planted++;
            var v=ground.point-U*.012f;
            var tip=v+U*h+r*.09f;
            grass.Tri(v-cross,v+cross,tip,0x4d9e86,teal,true);
            grass.Tri(v-r*.055f,v+r*.055f,tip+cross,c,teal,true);
            grass.Tri(tip-cross-U*.12f,tip+cross-U*.12f,tip+U*.076f,c,leaf,true);
        }
        grass.Make("Rooted meadow",0,null,false);
        planting=$"candidates,rooted,pines\n{seeds.Count},{planted},{rooted}\n";
        soils.Clear();trees.Clear();seeds.Clear();
    }
    void Portico(Vector3 p,float w,float z,float h){
        glass.kind=4;
        glass.Block(p+U*h,new(w,.15f,z),silver,steel);
        for(int i=-1;i<=1;i+=2){
            var edge=p+P(i*(w/2-.16f),0,h);
            stonework.Block(edge,new(.32f,.43f,z+.32f),snow,slate);
            stonework.Block(p+P(0,i*z/2,h),new(w,.33f,.22f),snow,steel);
            lights.Block(p+P(0,i*(z/2+.12f),h),new(w,.07f,.042f),gold,amber);
            for(int j=-1;j<=1;j+=2)Pillar(p+P(i*(w/2-.52f),j*(z/2-.4f)),h,.36f);
        }
    }
    void RetainingWall(){
        // A closed, walkable top course shares its inner seam with the spring mesh.
        var fall=new Forms{kind=10};
        for(int i=0;i<112;i++){
            bool spill=i>=47&&i<51;
            Vector3 Point(int j,float d,float h){
                var p=Walker.SpringEdge(j);
                var outward=(p-P(-25,-21,-.065f)).normalized;
                p.y=h;return p+d*outward;
            }
            float h=spill?-.104f: i>=51&&i<=59||i>=75&&i<=83||i>=9&&i<=20||i>=98&&i<=109?.18f:.296f+.088f*Sin(i*.75f);
            void Course(float a,float b,float top,int col){
                var l=Point(i,a,top);var r=Point(i+1,a,top);
                var m=Point(i,b,top);var n=Point(i+1,b,top);
                land.Face(l,m,n,r,col,slate);
                land.Face(l,r,r-U*.69f,l-U*.69f,slate,night);
                land.Face(m-U*4,n-U*4,n,m,basalt,ink);
                land.Face(l-U*.61f,m-U*.61f,m,l,basalt,night);
                land.Face(r,n,n-U*.61f,r-U*.61f,basalt,night);
            }
            Course(-.085f,.682f,h,i%4==1?steel:slate);
            if(!spill){
                Course(-.57f,-.31f,-.101f,slate);
                Course(-.31f,-.085f,h*.46f-.039f,steel);
                Course(.682f,.951f,h*.44f,basalt);
                Beam(trim,Point(i,.49f,h+.012f),Point(i+1,.49f,h+.012f),.118f,.032f,silver,steel,U);
                if(i==46||i==51){
                    int j=i==46?47:51;
                    Beam(stonework,Point(j,-.22f,.06f),Point(j,2.09f,.06f),.38f,.55f,basalt,night,U);
                    Beam(trim,Point(j,-.22f,.37f),Point(j,2.09f,.37f),.42f,.095f,silver,steel,U);
                }
                continue;
            }
            // The overfall projects beyond the natural cliff and descends in three curtains.
            Course(.682f,1.82f,-.112f,teal);
            Course(1.82f,2.16f,-.48f,basalt);
            Course(2.16f,2.47f,-.96f,basalt);
            void Sheet(float d0,float y0,float d1,float y1){
                fall.Face(Point(i,d0,y0),Point(i,d1,y1),Point(i+1,d1,y1),Point(i+1,d0,y0),aqua,teal);
            }
            Sheet(-.13f,-.061f,1.862f,-.06f);Sheet(1.862f,-.06f,2.04f,-.422f);
            Sheet(2.04f,-.422f,2.204f,-.413f);Sheet(2.204f,-.413f,2.352f,-.91f);
            Sheet(2.352f,-.91f,2.55f,-.883f);Sheet(2.55f,-.883f,2.81f,-1.44f);
            for(int j=0;j<4;j++){
                Vector3 Row(float d,float y)=>Vector3.Lerp(Point(i,d,y),Point(i+1,d,y),(j+.5f)*.25f);
                var p=Row(2.84f+.12f*Sin(i+j),-1.375f);
                Disk(lights,p,.35f,.26f,.062f,j%3==0?ice:snow,aqua,.17f,8);
                Disk(lights,Row(3.26f+.2f*Sin(i*7+j),-1.365f),.113f,.086f,.04f,ice,teal,.19f,6);
                if((j+i*3)%5==1)Beam(fall,Row(1.86f,-.04f),Row(2.09f,-.428f),.065f,.066f,snow,aqua,U);
            }
        }
        fall.Make("Spring weir | spillway and three falls",0,null,false);
    }
    void Landing(){
        Island(P(-25,-21,-.25f),17.1f,15.3f,teal,.065f);
        RetainingWall();
        
        Island(P(-31,-24),9,9,basalt);
        Island(P(-16,-12),7.9f,6,slate);
        
        land.kind=8;land.Block(P(-24,-26,-.46f),new(4.7f,.92f,12),silver,slate);land.kind=0;
        for(int s=-1;s<=1;s+=2){
            trim.Block(P(-24+s*2.18f,-26),new(.32f,.048f,12),silver,steel);
            lights.Block(P(-24+s*2.03f,-26,.035f),new(.068f,.03f,12),ice,teal);
            for(int j=0;j<4;j++)Pillar(P(-24+s*2.16f,-20.35f-j*3.72f),.72f,.21f,true);
        }
        for(int i=0;i<15;i++)trim.Block(P(-24,-20-i*.82f,.003f),new(4,.012f,.038f),steel,night);
        for(int i=0;i<4;i++){
            var q=P(-21+i*1.23f,-24-i*.63f,-.115f);
            Disk(land,q,.65f,.56f,.3f,silver,steel,.11f,7);
        }
        Portico(P(-24,-28),4.5f,3.9f,4.85f);
        for(int i=0;i<6;i++)Disk(land,P(-22+i*1.19f,-19.5f+i*.81f,-.088f+i*.004f),.72f,.58f,.38f,stone,steel,.13f,8);
        for(int i=0;i<9;i++)Blooms(P(-30+Rand(-4,1),-24+Rand(-5,5)),3.6f,2,645);
        Blooms(P(-16,-10),5,2.35f,2200);Blooms(P(-13,-14),2,2,720);
        for(int i=0;i<18;i++){
            float x=-35+Rand(-2,1.4f),z=Rand(-6,6);
            Pine(P(x,-24+Sign(z)*Max(Abs(z),1.45f)),Rand(3,6));
        }
        for(int i=0;i<7;i++)Pine(P(-28+Rand(-2,1),-29+Rand(-1,1)),Rand(2,5));
        // The shallows rise into a north-west loop back from the incursion.
        Steps(P(-32,-18),P(-32,-11.76f,1.05f),5,slate);
        Island(P(-32,-7,1.05f),6,5,basalt);
        Steps(P(-32,-3,1.05f),P(-32,7.42f,2.4f),5,steel);
        Island(P(-32,12,2.4f),7,5);
        Steps(P(-32,16,2.4f),P(-32,18.54f,3.1f),5);
        Bake("01 / Basalt landing");
    }
    void Spark(Vector3 p,int count){
        for(int i=0;i<count;i++){
            var f=new Forms{kind=2};
            f.Face(new(-.03125f,-.03125f,0),new(-.03125f,.03125f,0),new(.03125f,.03125f,0),new(.03125f,-.03125f,0),i%3==0?gold:ice,aqua);
            var t=f.Make("Spore",0,null,false).transform;

            sparks.Add((t,p+P(Rand(-3,3),Rand(-3,3),Rand(.1f,3.8f))));
        }
    }
    void Portal(){
        Steps(P(-13,-11),P(-10,-11,.6f),6);
        Vector3 Path(float t){
            float y=.6f+.6f*(Clamp01((t-.045f)/.19f)+Clamp01((t-.73f)*6));
            if(t>=.5f)return P(-10+12*t+10*t*t,-11+24*t-12*t*t,y);
            // Enter along the staircase axis, then ease the bend into the original portal tangent.
            float u=2*t,v=1-u;
            return P(-10,-11,y)*(v*v*v)+P(-5.78f,-11,y)*(3*v*v*u)
                +P(-5.35f,-4.1f,y)*(3*v*u*u)+P(-1.5f,-2,y)*(u*u*u);
        }
        Vector3 Side(float t)=>t==0?P(0,-1):Vector3.Cross(U,Path(t+.001f)-Path(t-.001f)).normalized;
        const int n=40;
        for(int i=0;i<n;i++){
            float l=(float)i/n,r=(i+1f)/n;
            Vector3 L(float s)=>Path(l)+Side(l)*s;
            Vector3 H(float s)=>Path(r)+Side(r)*s;
            for(int k=-6;k<6;k++){
                float x=k*.5f;
                land.Face(L(x),H(x),H(x+.5f),L(x+.5f),i%6==0?silver:stone,steel);
            }
            stonework.Face(L(-3)-U*.78f,L(3)-U*.78f,H(3)-U*.78f,H(-3)-U*.78f,slate,ink);
            for(int j=-1;j<=1;j+=2){
                stonework.Face(L(j*3),H(j*3),H(j*3)-U*.78f,L(j*3)-U*.78f,slate,night);
                Strip(trim,L(j*3)-U*.68f,H(j*3)-U*.68f,L(j*3)-U*.56f,H(j*3)-U*.56f,Side(l),Side(r),.105f,silver,slate);
                if(i%4==2)stonework.Block(L(j*3)-U*.42f,new(.36f,.77f,.42f),steel,basalt,Yaw(Side(l)));
                if(i<11){
                    var rail0=L(j*2.89f);var rail1=H(j*2.89f);
                    Strip(stonework,rail0,rail1,rail0+U*.34f,rail1+U*.34f,Side(l),Side(r),.16f,steel,night);
                    Strip(trim,rail0+U*.34f,rail1+U*.34f,rail0+U*.45f,rail1+U*.45f,Side(l),Side(r),.20f,snow,slate);
                    Site.Block("Bridgehead cheek",(rail0+rail1)*.5f+U*.20f,new(.32f,.44f,(rail1-rail0).magnitude+.014f),Yaw(rail1-rail0));
                }
                if(i<2||i>=33||i>=11&&i<=26)continue;
                if(i>=11){
                    var a=L(j*2.83f);var b=H(j*2.83f);
                    Strip(stonework,a,b,a+U*.32f,b+U*.32f,Side(l),Side(r),.16f,steel,night);
                    Strip(trim,a+U*.32f,b+U*.32f,a+U*.42f,b+U*.42f,Side(l),Side(r),.19f,snow,steel);
                    Site.Block("East rail",(a+b)*.5f+U*.205f,new(.32f,.41f,(b-a).magnitude),Yaw(b-a));
                }
                Strip(trim,L(j*2.44f),H(j*2.44f),L(j*2.44f)+U*.04f,H(j*2.44f)+U*.04f,Side(l),Side(r),.13f,slate,ink);
                Strip(lights,L(j*2.44f)+U*.04f,H(j*2.44f)+U*.04f,L(j*2.44f)+U*.077f,H(j*2.44f)+U*.077f,Side(l),Side(r),.052f,ice,aqua);
                if(i==2||i==10||i==27||i==32){
                    Pillar(L(j*2.83f),1.06f,.23f,true);
                    Vector3 q=L(j*2.54f);
                    Disk(stonework,q-U*.29f,.67f,.67f,8,steel,night,0,8);
                    Disk(stonework,q-U*.67f,.79f,.79f,.24f,silver,slate,0,8);
                    var foot=q;foot.y=-1.15f;Disk(stonework,foot,.86f,.86f,1.1f,steel,basalt,0,8);
                }
            }
        }
        // Steps already seats the west threshold along its eastbound approach.
        Threshold(Path(.94f),(Path(.939f)-Path(.941f)).normalized,6,true);
        var basePt=Path(.5f);
        Disk(land,basePt+U*.036f,4.95f,4.95f,6.4f,silver,basalt,0,60);
        var axis=(Path(.51f)-Path(.49f)).normalized;var right=Vector3.Cross(U,axis);
        float yaw=Yaw(axis);
        // Broad clipped corners, two real 10.4 cm risers, an unbroken central lane.
        for(int step=0;step<2;step++){
            float w=4.18f-step*.28f,d=2.62f-step*.35f;
            Vector2[] plan={new(-w+1,d),new(w-1,d),new(w,d-1),new(w,1-d),
                            new(w-1,-d),new(1-w,-d),new(-w,1-d),new(-w,d-1)};
            var origin=basePt+U*(.14f+.104f*step);
            Vector3 At(int i)=>origin+right*plan[i%8].x+axis*plan[i%8].y;
            for(int j=0;j<8;j++){
                land.Tri(origin,At(j),At(j+1),step==1?stone:silver,steel);
                land.Face(At(j),At(j)-U*.104f,At(j+1)-U*.104f,At(j+1),slate,night);
            }
        }
        var deck=basePt+U*.244f;
        for(int j=-3;j<=3;j++){
            trim.Block(deck+axis*j*.604f,new(2.97f,.074f,.556f),silver,steel,yaw);
            for(int sign=-1;sign<=1;sign+=2)
                lights.Block(deck+axis*j*.604f+right*1.63f*sign,new(.078f,.09f,.49f),gold,amber,yaw);
        }
        var center=deck+U*4.51f;
        Vector3 Ring(float t,float r)=>center+(right*Sin(t)+U*Cos(t))*r;
        for(int j=0;j<56;j++){
            float a=(-140+5*j)*Deg2Rad,b=a+5*Deg2Rad;
            // Continuous radial courses. No overlapping square beam ends.
            void Arc(Forms f,float inner,float outer,float half,int lit,int dark,bool inside=true,bool outside=true){
                var k=axis*half;
                var la=Ring(a,inner);var lb=Ring(b,inner);
                var ha=Ring(a,outer);var hb=Ring(b,outer);
                f.Face(la-k,lb-k,hb-k,ha-k,lit,dark);
                f.Face(ha+k,hb+k,lb+k,la+k,lit,dark);
                if(inside)f.Face(la+k,lb+k,lb-k,la-k,lit,dark);
                if(outside)f.Face(ha-k,hb-k,hb+k,ha+k,lit,dark);
                if(j==0)f.Face(la-k,ha-k,ha+k,la+k,lit,dark);
                if(j==55)f.Face(lb+k,hb+k,hb-k,lb-k,lit,dark);
            }
            bool collar=j%7==3;
            Arc(stonework,3.84f,4.50f,.51f,j%7==0?stone:silver,slate,true,false);
            Arc(trim,4.50f,4.75f,.56f,slate,ink);
            Arc(lights,4.06f,4.18f,.59f,ice,teal);
            if(collar){
                // Bevel the two axial ends of each raised keystone.
                foreach(int side in new[]{-1,1}){
                    var k=axis*(side*.65f);
                    trim.Face(Ring(a,3.76f)+k,Ring(b,3.76f)+k,Ring(b,4.82f)+k,Ring(a,4.82f)+k,stone,steel);
                    foreach(float angle in new[]{a,b})
                        trim.Face(Ring(angle,3.76f),Ring(angle,3.76f)+k,Ring(angle,4.82f)+k,Ring(angle,4.82f),stone,steel);
                }
                foreach(float radius in new[]{3.76f,4.82f}){
                    var k=axis*.65f;
                    trim.Face(Ring(a,radius)-k,Ring(a,radius)+k,Ring(b,radius)+k,Ring(b,radius)-k,stone,steel);
                }
            }
        }
        for(int j=-1;j<=1;j+=2){
            var p=deck+right*(2.88f*j);
            for(int i=0;i<3;i++){
                float size=1.94f-i*.24f;
                var c=p+U*(.23f+.46f*i);
                stonework.Block(c,new(size,.46f,size+.42f),i==1?slate:stone,steel,yaw);
                Site.Block("Gate footing",c,new(size,.46f,size+.42f),yaw);
            }
            lights.Block(p-axis*1.08f+U*1.09f,new(.32f,.43f,.24f),gold,amber,yaw);
        }
        Spark(basePt,37);Blooms(basePt+right*3.9f,.62f,1,105);
        Bake("02 / Astral causeway");
    }
    void Watcher(Vector3 p){
        Disk(stonework,p+U*.45f,.65f,.65f,.5f,slate,ink,0,8);
        Disk(lights,p+U*.5f,.54f,.54f,.06f,aqua,teal,0,8);
        var f=new Forms();
        f.Block(Vector3.zero,new(.61f,.85f,.61f),stone,steel,30,0,.74f);
        f.Block(U*.48f,new(.57f,.24f,.57f),basalt,night,30);
        f.kind=2;f.Block(U*.5f-R(30*Deg2Rad)*.293f,new(.36f,.084f,.05f),ice,aqua,30);
        var t=f.Make("Keeper",8).transform;
        hover.Add((t,p+U*1.27f,Rand(1.6f,2.2f)));
        Site.Block("Custodian",p+U*.92f,new(1,1.84f,1));
    }
    void Dish(Vector3 p){
        Pillar(p,6.8f,.72f);
        Disk(stonework,p+U*2,1.23f,1.23f,2,silver,slate,0,12);
        Site.Block("Observatory plinth",p+U,new(2.2f,2,2.2f));
        var q=Quaternion.Euler(-43,28,0);
        Vector3 At(int i,float r)=>p+U*6.8f+q*(R(i*PI/16)*r+U*(r*r*.128f));
        for(int i=0;i<32;i++){
            for(int j=0;j<5;j++){
                float r=j*.55f;
                stonework.Face(At(i,r),At(i,r+.55f),At(i+1,r+.55f),At(i+1,r),i%4==0?silver:snow,steel);
            }
            Beam(lights,At(i,2.75f),At(i+1,2.75f),.095f,.095f,aqua,ice,U);
            if(i%8==0)Beam(trim,At(i,2.75f),At(0,0)+q*U*2.45f,.08f,.08f,stone,slate,U);
        }
        lights.Rock(At(0,0)+q*U*2.45f,Vector3.one*.52f,.6f,gold,amber);
    }
    void Terraces(){
        Plaza(P(16,1,1.8f),6.8f);Plaza(P(31,1,3.6f),6.5f);Plaza(P(31,15,5),6.1f);
        Steps(P(22,1,1.8f),P(24.48f,1,3.6f));
        Steps(P(31,6.98f,3.6f),P(31,8.88f,5));
        // A solar register on the meridian. The west-to-east path passes behind the solid panel.
        var wall=P(29.23f,-.45f,3.6f);
        stonework.Block(wall+U*1.42f,new(2.46f,2.84f,.52f),slate,night,30);
        Site.Block("Register",wall+U*1.42f,new(2.46f,2.84f,.52f),30);
        for(int i=-1;i<=1;i++){
            var a=wall+R(120*Deg2Rad)*i*1.14f;
            if(i!=0)stonework.Block(a+U*1.48f,new(.2f,2.96f,.72f),stone,steel,30);
            lights.Block(wall+U*(1.42f+i*1.26f)-R(30*Deg2Rad)*.275f,new(i==0?.16f:2.27f,i==0?.63f:.055f,.047f),i==0?gold:aqua,teal,30);
        }
        trim.Block(wall+U*2.88f,new(2.5f,.15f,.8f),snow,steel,30);
        // A second walk around the south headland, with low, jumpable observation ledges.
        Steps(P(16,-5.86f,1.8f),P(16,-10.6f,1.2f),5);
        Island(P(21,-15,1.2f),12,9,basalt);
        Island(P(35,-13,1.35f),9,8);
        Steps(P(31,-10,1.35f),P(31,-5.52f,3.6f));
        Crag(P(18.44f,-15.32f,1.55f),1.79f,2.28f,.27f,8);
        Crag(P(20.98f,-14.75f,1.91f),1.64f,1.81f,1.52f,7);
        Crag(P(23.82f,-15.66f,2.27f),2.08f,3.02f,.49f,11);
        Crag(P(26.65f,-14.6f,2.63f),1.56f,1.86f,2.1f,6);
        Blooms(P(17,-18,1.2f),6,3,2300);Blooms(P(36,-12,1.35f),4,5,1450);
        for(int i=0;i<13;i++)Pine(P(Rand(36,40),Rand(-15,-10),1.35f),Rand(2.6f,5.3f));
        Dish(P(34.6f,3.8f,3.6f));
        Watcher(P(16,4.86f,1.8f));Watcher(P(27,-1.8f,3.6f));Watcher(P(34,14,5));
        foreach(var p in new[]{P(16,1,1.8f),P(31,1,3.6f),P(31,15,5)}){
            for(int i=0;i<4;i++)Pillar(p+R((i+.5f)*PI/2)*5.72f,1.22f,.25f,true);
            Blooms(p+P(-3,2.8f),1.6f,1,280);
        }
        Steps(P(31,19.8f,5),P(31,20.89f,5.5f));
        Disk(land,P(31,22,5.5f),4.15f,1.09f,9,slate,basalt);
        Steps(P(31,22.48f,5.5f),P(31,24.49f,6.8f));
        // A lower wave-cut shelf and a fractured counterpart across the western cleft.
        Island(P(21,15,.72f),8.2f,7.9f,slate,.035f);
        Steps(P(16,7.88f,1.8f),P(16,10,.72f),4);
        Island(P(20.48f,16.1f,4.68f),2.18f,1.85f,stone,0);
        Blooms(P(18,12,.72f),1.45f,1.52f,340);
        Blooms(P(22,20,.72f),2.35f,1.37f,390);
        Bake("03 / Meridian observatory");
    }
    void Piano(Vector3 p){
        // Ebon resonator with a curved tail, propped soundboard, brass strings and split keyboard.
        for(int i=0;i<3;i++){
            var foot=p+(i==2?P(.36f,1.36f):P(i==0?-.88f:.88f,-.44f));
            Disk(stonework,foot+U*.91f,.084f,.084f,.91f,slate,ink,0,8);
            Disk(trim,foot+U*.12f,.13f,.13f,.12f,gold,steel,0,8);
        }
        for(int i=0;i<20;i++){
            float z=i*.115f-.63f;
            float l=-1.11f+SmoothStep(0,1,(z-.07f)*.9f)*1.04f;
            float r=1.11f-.65f*Pow(Max(0,z-1),2);
            var at=p+P((l+r)*.5f,z,1);
            stonework.Block(at,new(r-l,.38f,.116f),night,ink);
            trim.Block(at+U*.195f,new(r-l,.016f,.112f),night,ink);
            if(i>3&&i%2==0)lights.Block(at+U*.207f,new((r-l)*.76f,.018f,.055f),i%3==0?amber:gold,steel);
            if(i>2)stonework.Block(at+U*(.72f-l*.21f),new((r-l)*1.09f,.095f,.12f),ink,night,0,-24);
        }
        Beam(trim,p+P(-.85f,-.17f,1.14f),p+P(-.84f,-.27f,2.25f),.055f,.05f,gold,steel,Vector3.forward);
        stonework.Block(p+P(0,-.78f,.94f),new(2.24f,.14f,.45f),ink,night);
        for(int i=0;i<28;i++){
            var key=p+P(-1.04f+i*.077f,-.826f,1.027f);
            lights.Block(key,new(.07f,.071f,.295f),snow,silver);
            if(i%7!=2&&i%7!=6)trim.Block(key+P(.04f,.052f,.054f),new(.045f,.064f,.195f),ink,night);
        }
        Site.Block("Resonator",p+P(0,.21f,1),new(2.22f,2,2.43f));
        Spark(p,46);
    }
    void Sanctuary(){
        var p=P(31,32,6.8f);
        Plaza(p,7.5f);
        Island(P(22,33,6.68f),4.8f,7,slate);Island(P(40,33,6.68f),6,8.7f);
        Blooms(P(40,33,6.68f),4,6,2200);Blooms(P(22,34,6.68f),3,4,1500);
        Portico(p+P(0,-5.38f),6.55f,3.7f,5.1f);
        // Glass vault, transverse porcelain arches and permanently solid longitudinal eaves.
        glass.kind=5;
        Vector3 V(int i,float z){
            float t=(i-12)*PI/24;
            return p+P(5.12f*Sin(t),z,3.06f+3.23f*Cos(t));
        }
        for(int i=0;i<24;i++){
            for(int j=0;j<5;j++){
                float z=-4+j*2;
                glass.Face(V(i,z),V(i,z+2),V(i+1,z+2),V(i+1,z),i%6==0?ice:aqua,teal);
            }
            for(int j=0;j<=5;j++){
                float z=-4+j*2;
                Beam(stonework,V(i,z),V(i+1,z),j==0||j==5?.28f:.142f,.18f,snow,steel,Vector3.forward);
            }
            if(i%6==0)Beam(stonework,V(i,-4),V(i,6),.155f,.18f,silver,slate,U);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<=5;j++)Pillar(p+P(s*5.12f,-4+j*2),3.15f,.21f);
            var bed=p+P(s*3.86f,1);
            stonework.Block(bed+U*.21f,new(1.4f,.42f,7.8f),snow,steel);
            Site.Block("Specimen bed",bed+U*.215f,new(1.39f,.43f,7.78f));
            Blooms(bed+U*.42f,.74f,3.77f,800,true);
            for(int j=-2;j<4;j++){
                var q=bed+P(0,j,.5f);
                for(int i=0;i<6;i++){
                    var dir=R(PI*i/3);
                    lights.Rock(q+dir*.21f+U*.45f,new(.24f,.92f,.27f),.07f,j%2==0?gold:ice,teal,5,i,dir.x*.62f);
                }
            }
        }
        Piano(p+P(0,2.57f));
        // West nave screen. Its full depth and shadow remain even at maximum reveal.
        var screen=p+P(-2.24f,-1.25f,1.37f);
        stonework.Block(screen,new(1.56f,2.74f,.48f),steel,basalt);
        Site.Block("Nave",screen,new(1.56f,2.74f,.48f));
        for(int i=-1;i<=1;i++){
            lights.Block(screen+P(i*.37f,-.25f),new(.084f,.84f+.53f*(1-Abs(i)),.042f),ice,teal);
            trim.Block(screen+U*(i*1.23f),new(1.7f,.16f,.57f),snow,slate);
        }
        Solid(glass,"Pier awnings and summit glazing",Site.Roof);
        Steps(P(17.03f,32,6.68f),P(9.4f,32,4.2f),5);
        Bake("04 / Astral sanctuary");
    }
    void Reef(){
        Island(P(4,32,4.2f),6.3f,7,slate);
        Steps(P(-2.81f,32,4.2f),P(-11,32,1.8f),5);
        Island(P(-16,30,1.8f),7,9,basalt);
        Steps(P(-21,29,1.8f),P(-23.56f,29,3.1f),5,steel);
        Island(P(-33,28,3.1f),9,9);
        Steps(P(-31,34,3.1f),P(-31,37.73f,4.2f),5);
        Plaza(P(-31,42,4.2f),4.25f);
        Blooms(P(-16,26,1.8f),4.5f,4,1200);
        Blooms(P(-34,27,3.1f),4,4,1600);
        for(int i=0;i<11;i++)Pine(P(-38+Rand(-1,2),28+Rand(-4,4),3.1f),Rand(3,6));
        for(int s=-1;s<=1;s+=2)Pillar(P(-31+s*2.98f,43,4.2f),1,.34f,true);
        var f=new Forms();
        void Shard(float x,float z,float h,float width,float tilt){
            var q=Quaternion.Euler(0,30,tilt);var root=P(x,z,-5.5f);
            Vector3 At(float u,float y,float b=0)=>root+q*new Vector3(u,y,b);
            void Slab(float u,float y,float w,float length,int a,int b){
                f.Block(At(u,y),new(w,length,width*.72f),a,b,30,tilt,.93f);
            }
            f.kind=0;
            Slab(-width*.26f,h/2,width*.48f,h,basalt,ink);
            Slab(width*.26f,h*.45f,width*.46f,h*.9f,slate,night);
            Slab(width*.26f,h*.93f,width*.44f,.06f*h,snow,steel);
            Slab(-width*.26f,h*1.045f,width*.45f,h*.072f,stone,slate);
            f.Block(At(-width*.28f,h*.62f,-width*.367f),new(width*.38f,h*.07f,.064f),silver,slate,30,tilt);
            f.Block(At(width*.32f,h*.53f,-width*.367f),new(width*.22f,h*.035f,.064f),stone,slate,30,tilt);
            f.kind=2;
            Slab(0,h*.478f,.096f*width,h*.95f,0xdf3648,0x8f1d35);
            for(int i=0;i<6;i++){
                float y=h*(.37f+i*.093f),s=i%2==0?1:-1;
                var b=At(-.04f,y,-width*.372f);var c=At(width*.29f*s,y+.64f,-width*.372f);
                Beam(f,b,c,.11f,.064f,amber,gold,Vector3.forward);
                Beam(f,c,At(width*.42f*s,y+1.53f,-width*.372f),.067f,.056f,0xf06a3e,amber,Vector3.forward);
            }
            f.kind=0;
            for(int i=0;i<6;i++)f.Rock(P(x+Rand(-2,2),z+Rand(-1.6f,1.6f),-2),new(2.1f,Rand(6,12),2.4f),.44f,basalt,ink,5,i,Rand(-.48f,.48f));
        }
        Shard(-21,44,11,1.48f,-20);Shard(-16,47,12,1.82f,7);Shard(-36,44,11,1.68f,-9);
        Shard(7,43,17,3.6f,-16);Shard(-6,42,13,3,18);
        Shard(-12,42,21,4,-14);Shard(-26,52,19,4.5f,-12);Shard(-19,51,25,5.8f,16);Shard(-33,51,14,2.8f,23);
        incursion=Solid(f,"Incursion | seabed fractures",8).transform;
        Bake("05 / Fractured seam");
    }
    // Peripheral low-tide routes extend the navigable coast to approximately 120 x 100 m.
    void Outcrops(){
        Steps(P(-38,-24),P(-47.3f,-24,.45f),4.6f,steel);
        Island(P(-53,-24,.45f),7.2f,7,basalt);
        Blooms(P(-54,-23,.45f),4.5f,4,1400);
        Pillar(P(-57,-25,.45f),4,.55f,true);
        Steps(P(-24,-31.94f),P(-24,-43,.13f),4.1f,slate);
        Island(P(-24,-46,.13f),7.6f,7.2f,slate);
        Blooms(P(-21,-46,.13f),2.5f,4.5f,810);
        for(int i=0;i<7;i++)Pine(P(-27+Rand(-1,1),-46+Rand(-3,3),.13f),Rand(2,4));
        Steps(P(42,-13,1.35f),P(52,-13,1.45f),5,steel);
        Island(P(54,-13,1.45f),6.3f,8,slate);
        Blooms(P(54,-10,1.45f),4,2,1050);Watcher(P(56,-14,1.45f));
        // Tide cut on the south outpost. Walking and swimming use the same sloping triangles.
        Vector3 Shelf(int i,int side){
            float t=i/18f;
            return P(-24+side*(2.21f+.34f*Sin(i*.48f+side)),-52-9.6f*t,.13f-Max(0,t-.25f)*4.93f);
        }
        for(int i=0;i<18;i++){
            var l=Shelf(i,-1);var r=Shelf(i,1);var m=Shelf(i+1,-1);var n=Shelf(i+1,1);
            land.Face(l,r,n,m,slate,basalt);
            land.Face(l,m,m-U*5,l-U*5,basalt,night);
            land.Face(n,r,r-U*5,n-U*5,basalt,night);
        }
        Bake("Outlying headlands");
    }
    void Ocean(){
        for(int i=0;i<280;i++){
            float x=Rand(-87,87),z=Rand(-75,87);
            if(x>-64&&x<64&&z>-57&&z<49)continue;
            float h=Rand(4.4f,12),r=Rand(1.5f,6);
            // Leave a clear landing pool below the north rim and keep the return current navigable.
            if(Abs(x+30)<4 && z>0 && z<54)z+=6;
            if(Abs(x+24)<6 && z<0 && z>-65)z-=9;
            if(Abs(x)>72 && Abs(x)<82)x=Sign(x)*84;
            if(Abs(z)>72 && Abs(z)<82)z=Sign(z)*84;
            Crag(P(x,z,h-5),r*.48f,r*.39f,i,6+i%4);
            if(h>5&&i%3==0)Pine(P(x,z,h-5),Rand(2,4),false);
        }
        foreach(var p in new[]{P(-5,-16),P(4,-10),P(-11,4),P(9,15),P(13,23),P(-25,-5),P(0,19),P(-22,14),P(-2,-28),P(3,-18)}){
            float bearing=Rand(.1f,5);
            Crag(p+U*Rand(.65f,3.58f),Rand(1.6f,2.54f),Rand(1.46f,2.3f),bearing,9);
            Crag(p+R(bearing)*1.89f+U*.17f,1.23f,1.58f,bearing+.74f,7);
        }
        Crag(P(-53,-38,3.18f),2.41f,2.81f,.42f,11);
        Bake("Offshore basalt stacks");
        Sea();
    }
    void Sea(){
        trim.Block(P(0,0,-6),new(232,1,232),teal,night);
        trim.Make("Ocean floor",0,null,false);
        for(int x=-120;x<120;x+=24)for(int z=-120;z<120;z+=24){
            var f=new Forms();
            for(int i=0;i<32;i++)for(int j=0;j<32;j++){
                var p=P(x+i*.75f,z+j*.75f,-1.4f);
                f.Face(p,p+P(0,.75f),p+P(.75f,.75f),p+P(.75f,0),teal,ink);
            }
            f.Make("Shelf sea",Site.Water,null,false);
        }
        // Match the inner water tiles exactly before fanning out to a round horizon.
        for(int side=0;side<4;side++){
            var outer=new Forms();var rot=Quaternion.Euler(0,90*side,0);
            Vector3 Edge(int i,float t){
                var v=rot*P(i*.75f-120,120);
                return Vector3.Lerp(v,v.normalized*220,t)-U*1.4f;
            }
            for(int i=0;i<320;i++)for(int k=0;k<8;k++){
                float t=k/8f,u=(k+1)/8f;
                outer.Face(Edge(i,t),Edge(i,u),Edge(i+1,u),Edge(i+1,t),teal,ink);
            }
            outer.Make("Offshore water",Site.Water,null,false);
        }
        if(frontier)return;
        var tide=new Forms();
        Vector3 Shore(int i,int j)=>Vector3.Lerp(P(-25,-21,-.065f),Walker.SpringEdge(j),i/36f);
        for(int i=1;i<=36;i++)for(int j=0;j<112;j++)
            tide.Face(Shore(i-1,j),Shore(i,j),Shore(i,j+1),Shore(i-1,j+1),aqua,teal);
        tide.Make("Tide basin",Site.Water,null,false);
    }
    public override void Build(){
        if(terrace)BuildTerrace();else if(frontier)BuildFrontier();else {
        Shader.SetGlobalVectorArray("_Beds",beds);
        Landing();Portal();Terraces();Sanctuary();Reef();Outcrops();Ocean();
        Physics.SyncTransforms();FinishCoast();Physics.SyncTransforms();RootPlants();}
        Animate(0);
        facetReport=$"input,output,cuts,residual,tiers,tufts,rocks,minBatter,maxBatter,minFlare,maxFlare\n{join.tested},{join.faces},{join.cuts},{join.residual},{tiers},{tufts},{rocks},{minBatter:F3},{maxBatter:F3},{minFlare:F3},{maxFlare:F3}";
        if(terrace)facetReport=$"input,output,cuts,residual,tiers,tufts,trees\n{join.tested},{join.faces},{join.cuts},{join.residual},3,{planted},{rooted}";
        join=null;
    }
    readonly List<(Transform t,Vector3 p)> steam=new();
    public override void Animate(float t,Lens lens=null){
        for(int i=0;i<steam.Count;i++){
            var wisp=steam[i];float age=Repeat(t*.44f+i*.271f,1);
            wisp.t.position=wisp.p+P(.27f*Sin(age*4+i),.19f*age,age*1.19f);
            wisp.t.localScale=Vector3.one*Sin(PI*age);
        }

        foreach(var a in hover)a.t.SetPositionAndRotation(a.p+U*(.106f*Sin(t*a.speed)),Quaternion.Euler(0,12*Sin(t),0));
        for(int i=0;i<sparks.Count;i++){
            var a=sparks[i];
            bool visible=lens==null||lens.tier>0||i%3==0;
            if(a.t.gameObject.activeSelf!=visible)a.t.gameObject.SetActive(visible);
            if(!visible)continue;
            if(lens!=null){
                a.t.rotation=lens.scene.transform.rotation;
                a.t.localScale=Vector3.one*(16*lens.UnitAt(a.p));
            }
            a.t.position=a.p+P(.39f*Sin(i+t*.71f),.33f*Cos(i+t*.58f),.44f*Sin(t*1.11f+i));
        }
    }
}

