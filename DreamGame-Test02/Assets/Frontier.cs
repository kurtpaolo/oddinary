using UnityEngine;
using static UnityEngine.Mathf;

// Road from the west via the creek to the east cove. The pilgrim stairs run north.
public partial class Valley {
    const int lime=0xd8d0c5,blue=0x69758c,granite=0x424d66,wood=0x9c7856,bark=0x3d2b2a,
        vermilion=0xdf3648,wine=0x48182c,glacier=0xa6c3de,fir=0x1e5245;
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    static float Creek(float z)=>5*Sin(z*.135f)*Ease(4,22,Abs(z));
    static float Road(float x)=>x<0?2*Sin((x+22)*.32f)*Ease(9,18,-x):-1.5f*Max(x-10,0);
    static float PathDistance(float x,float z){
        float east=Abs(z-Road(x))*(x>10?.555f:1);
        return Min(Max(-x-48,Max(x-28,east)),Min(Max(-z,Abs(x+22)),Max(z+27,Abs(x-28))));
    }
    static float Pool(float x,float z)=>new Vector2((x+22)/9,(z-39)/5).magnitude;
    public static float FrontierWater(Vector3 p)=>Pool(p.x,p.z)<1.18f?6.65f:-1.4f;
    static float Rise(float z){
        if(z<14)return Lerp(1.95f,3.5f,Ease(1,14,z));
        if(z<24)return 3.5f+.16f*(z-14);
        if(z<33)return Lerp(5.1f,8,Ease(24,33,z));
        if(z<45)return 8;
        return Lerp(8,13.34f,Ease(45,57,z));
    }
    static float GroundAt(float x,float z){
        float waves=.55f*Sin(.19f*x+.12f*z)+.43f*Cos(.28f*z-.06f*x)+.31f*Sin(x*.35f)*Sin(z*.16f);
        float west=Ease(39,12,Abs(x+22));
        float ridge=Rise(z);
        float level=Lerp(1.76f+waves, ridge+waves*Ease(3,10,Abs(x+22)),west*Ease(-8,5,z));
        // Continue high ground beyond the summit instead of dropping it into the sky.
        level=Lerp(level,-4.8f,Ease(68,78,z));
        level=Lerp(level,1.9f,Ease(6,2,Abs(z))*Ease(14,9,Abs(x)));
        // A shallow channel with continuous sloping banks down to the open ocean.
        float river=Abs(x-Creek(z));
        level=Lerp(level,-1.86f,Ease(9,1,river)*Ease(27,10,z));
        float beach=z+43+3*Sin(.15f*x)+2*Sin(x*.31f+z*.13f);
        float shore=Min(beach,Min(63-x+4*Cos(.22f*z),x+72+4*Sin(.22f*z)));
        level=Min(level,Lerp(-4.9f,3.6f,Ease(-18,27,shore))+20*Ease(22,34,shore));
        
        float basin=Pool(x,z);
        level=Lerp(level,5.92f,Ease(1.19f,.22f,basin));
        if(z>=14&&z<=24)level-=.09f*Ease(3,2,Abs(x+22))*Ease(14,15,z)*Ease(24,23,z);
        return level;
    }
    static Vector3 GroundPoint(float x,float z)=>P(x,z,GroundAt(x,z));
    readonly Forms bluffs=new(),deck=new(){kind=8},slabs=new(),stream=new();
    void Terrain(){
        land.kind=17;
        // Bake a downhill look-ahead into the rendered mesh, so the lip reads
        // even when the wall itself faces away from the camera.
        var brink=new float[161,149];
        for(int x=-80;x<=80;x++)for(int z=-70;z<=78;z++){
            float low=GroundAt(x,z);
            for(int j=0;j<8;j++){
                var dir=R(j*PI*.25f)*2.2f;
                low=Min(low,GroundAt(x+dir.x,z+dir.z));
            }
            brink[x+80,z+70]=Ease(1.27f,2.34f,GroundAt(x,z)-low);
        }
        for(int x=-80;x<80;x++)for(int z=-70;z<78;z++){
            var a=GroundPoint(x,z);var b=GroundPoint(x,z+1);
            var c=GroundPoint(x+1,z+1);var d=GroundPoint(x+1,z);
            int i=x+80,j=z+70;
            land.SlopeFace(a,b,c,d,brink[i,j],brink[i,j+1],brink[i+1,j+1],brink[i+1,j]);
        }
        join.Resolve(land);
        watershed=Solid(land,"Watershed | continuous terrain",Site.Tread).GetComponent<MeshCollider>();
        land=new();
        // Only the mountain pool has a raised surface. Its boundary is buried inside the banks.
        for(int i=-20;i<20;i++)for(int j=-12;j<12;j++){
            var a=P(-22+i*.5f,39+j*.5f,6.65f);
            stream.Face(a,a+P(0,.5f),a+P(.5f,.5f),a+P(.5f,0),aqua,teal);
        }
        stream.Make("Thermal spring",Site.Water,null,false);
        Sea();
    }
    void Lantern(Vector3 at){
        slabs.Rock(at+U*.21f,new(.79f,.66f,.79f),.72f,lime,blue,6);
        slabs.Rock(at+U*1.14f,new(.34f,1.34f,.34f),.68f,wood,bark,6);
        lights.Rock(at+U*1.93f,new(.44f,.44f,.44f),.9f,gold,amber,6);
        slabs.Rock(at+U*2.265f,new(.77f,.27f,.77f),.21f,granite,bark,6);
    }
    void Span(Vector3 center,Vector3 forward,float span,bool alpine){
        var side=Vector3.Cross(U,forward);float half=span*.5f;
        Vector3 Level(float t)=>center+forward*t+U*(.59f*(1-t*t/(half*half)));
        float Under(float t)=>.39f+3.2f*(1-Sqrt(Max(0,1-Pow(t/half,2))));
        for(int i=0;i<32;i++){
            float l=span*i/32-half,r=l+span/32;
            var a=Level(l);var b=Level(r);
            deck.Face(a-side*2,b-side*2,b+side*2,a+side*2,alpine?0xdceaf5:lime,blue);
            var u=a-U*Under(l);var v=b-U*Under(r);
            slabs.Face(u+side*2,v+side*2,v-side*2,u-side*2,blue,granite);
            for(int s=-1;s<=1;s+=2){
                var edge=side*(s*2);
                if(s>0)slabs.Face(u+edge,a+edge,b+edge,v+edge,blue,granite);
                else slabs.Face(u+edge,v+edge,b+edge,a+edge,blue,granite);
                var p=a+edge;var q=b+edge;
                Strip(slabs,p,q,p+U*.71f,q+U*.71f,side,side,.16f,blue,granite);
                Strip(slabs,p+U*.71f,q+U*.71f,p+U*.89f,q+U*.89f,side,side,.22f,lime,blue);
                Strip(slabs,u+edge,v+edge,u+edge+U*.22f,v+edge+U*.22f,side,side,.12f,i%3==0?glacier:lime,blue);
            }
        }
        for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j+=2){
            var p=Level(s*half)+side*(j*2);
            var q=p+forward*(s*2)+side*j;
            Strip(slabs,p-U*3,q-U*1.2f,p+U*.84f,q,side,side,.36f,blue,granite);
            Lantern(p);
        }
    }
    void Gate(Vector3 p,bool shrine){
        int paint=shrine?vermilion:lime,dark=shrine?wine:blue;
        for(int s=-1;s<=1;s+=2){
            var foot=p+P(s*2.92f,0);
            slabs.Rock(foot+U*.23f,new(1.41f,1.16f,1.41f),.74f,blue,granite,8);
            slabs.Rock(foot+U*2.86f,new(.76f,4.96f,.76f),.78f,paint,dark,8);
            for(int i=0;i<3;i++)slabs.Rock(foot+U*(4.51f+.34f*i),new(1+.25f*i,.31f,1+.19f*i),1.13f,paint,dark,8);
            lights.Rock(foot+U*1.02f,new(.82f,.1f,.82f),1,gold,amber,8);
            Lantern(foot+P(s*1.85f,-2));
            Beam(slabs,p+P(s*3,0,5.65f),p+P(s*5,0,5.91f),1.32f,.28f,granite,bark,U);
        }
        slabs.Block(p+U*4.32f,new(8.02f,.32f,.54f),paint,dark);
        slabs.Block(p+U*5.33f,new(8.76f,.41f,.85f),paint,dark);
        slabs.Block(p+U*5.66f,new(6.06f,.28f,1.32f),granite,bark);
        slabs.Block(p+U*4.91f,new(1.28f,1.21f,.92f),dark,bark);
        lights.Block(p+U*4.88f,new(.49f,.49f,1.02f),gold,amber,0,45);
    }
    void PilgrimWay(){
        Span(P(0,0,1.94f),Vector3.right,18,false);
        Span(P(-22,39,8.045f),Vector3.forward,12,true);
        Gate(P(-22,24,5.1f),true);
        for(int i=0;i<10;i++){
            var a=P(-22,14+i,3.66f+.16f*i);
            deck.Block(a+P(0,.5f,-.25f),new(4.8f,.5f,1),i%3==0?glacier:lime,blue);
            for(int s=-1;s<=1;s+=2){
                var p=a+P(s*2.59f,.5f);
                slabs.Block(p-U*.21f,new(.36f,1.34f,.98f),blue,granite);
                if(i%4==0)Lantern(p+P(s*.62f,0));
            }
        }
        Gate(GroundPoint(-39,-3),false);
        for(int i=0;i<8;i++){
            var p=GroundPoint(-32+i*2.55f,-8+1.1f*Sin(i));
            slabs.Rock(p+U*.27f,new(1.9f,1.25f,1.84f),.72f,lime,blue,8);
            float h=2.8f+1.78f*Cos(i*1.23f);
            slabs.Rock(p+U*(.62f+h/2),new(.95f,h,.95f),.83f,lime,blue,10);
            slabs.Block(p+U*(.68f+h),new(1.07f,.29f,1.17f),lime,blue,i*4);
        }
        // Weathered planks share a slope with the sand at the landward end.
        for(int i=0;i<36;i++){
            var a=P(34,-33-i*.5f,-.44f-i*.018f);
            deck.Block(a-U*.11f,new(3.64f+.13f*Sin(i),.22f,.494f),i%4==0?0xcca97e:wood,bark);
            if(i%6==0)for(int s=-1;s<=1;s+=2){
                var p=a+P(s*1.62f,0);
                slabs.Rock(p-U*2.13f,new(.38f,6,.38f),.96f,wood,bark,8);
                slabs.Rock(p+U*.72f,new(.41f,.18f,.41f),1,granite,bark,8);
            }
        }
        var summit=P(-22,63,13.435f);
        deck.Rock(summit-U*.42f,new(12,.84f,12),.97f,0xdceaf5,blue,48);
        Band(trim,summit+U*.035f,4.69f,.23f,blue,granite);
        Band(lights,summit+U*.048f,3.87f,.079f,gold,amber);
        for(int i=0;i<8;i++){
            var d=R((i+.5f)*PI/4);
            var side=Vector3.Cross(U,d);
            trim.Tri(summit+U*.031f+d*3.57f,summit+U*.031f+d*.85f+side*.29f,summit+U*.031f+d*.85f-side*.29f,blue,granite);
        }
        for(int i=0;i<24;i++){
            var d=R(i*PI/12);
            trim.Block(summit+d*4.2f+U*.052f,new(.12f,.074f,i%3==0?.97f:.41f),granite,blue,15*i);
            if(i%4==0)continue;
            if(i%4==2)Lantern(summit+d*5.28f);
        }
        slabs.Rock(summit+U*.43f,new(2,.86f,2),.78f,blue,granite,12);
        Beam(slabs,summit+U*.83f,summit+P(0,1.1f,4.4f),.27f,.32f,lime,blue,Vector3.right);
        lights.Rock(summit+P(0,1.1f,4.42f),new(.48f,.81f,.48f),.12f,gold,amber,6);
    }
    void Highlands(){
        bluffs.kind=19;deck.kind=20;
        // Broken tiered granite faces, with walkable caps sharing the collision rim.
        for(int i=0;i<42;i++){
            float z=17+2.66f*(i/2),x=-22+(i%2==0?1:-1)*(10.8f+3*Sin(i*.92f)+Rand(0,4));
            if(Abs(z-39)<7)x+=Sign(x+22)*5;
            if(z>52&&x< -22)x-=8;
            if(x> -22&&z>28)x+=36;
            if(x> -22&&z<=28)x=-14+Sin(i);
            var basePt=GroundPoint(x,z);
            float h=Rand(2.6f,8.8f),radius=Rand(2.6f,4.7f);
            for(int k=0;k<2;k++){
                float y=basePt.y+h*(k==0?.56f:1);
                var top=P(x+Sign(x+22)*k*1.42f,z,y);
                float r=radius*(1-k*.27f);
                Vector3 Rim(int j)=>R((j%9)*2*PI/9+i)*r*(1+.12f*Sin((j%9)*31+i));
                for(int j=0;j<9;j++){
                    var a=Rim(j);var b=Rim(j+1);
                    var low=top-U*(k==0?h*.56f+3:h*.44f+.42f);
                    bluffs.Face(low+a*1.28f,low+b*1.28f,top+b,top+a,blue,granite);
                    deck.Tri(top+a,top+b,top,y>7?0xf7fbff:lime,y>7?glacier:blue,true);
                }
            }
        }
        deck.kind=8;
        for(int i=0;i<83;i++){
            float x=Rand(-66,61);
            if(Abs(x-28)<4||Abs(x-34)<3)continue;
            var p=GroundPoint(x,Rand(-48,-33));
            float r=Rand(.63f,2.73f);
            bluffs.Rock(p,new(r*1.68f,r,r*1.18f),.59f,blue,granite,7,i);
        }
        BrokenHorizon();
    }
    void Groves(){
        var places=new System.Collections.Generic.List<Vector3>();
        void Tree(float x,float z){
            var p=GroundPoint(x,z);
            // Leave a descending view corridor from the gnomon to the cove.
            if(z<56&&Abs(x+22-(61-z)*.59f)<8+(61-z)*.129f)return;
            if(Abs(x+22)<8.0f&&z> -12&&z<60||Abs(z)<5&&x>-28&&x<12&&z<0)return;
            if(p.y<.68f||PathDistance(x,z)<4.2f||Pool(x,z)<1.36f||
                places.Exists(a=>(a-p).sqrMagnitude<27)||Physics.CheckSphere(p+U,1.7f,Site.Barriers))return;
            if(!Site.Probe(p,out var hit)||Abs(hit.point.y-p.y)>.45f)return;
            places.Add(hit.point);
            float h=Rand(8.6f,14.45f);
            if(p.y>5||Rand()<.32f)Conifer(hit.point,h,p.y>5.7f);else Broadleaf(hit.point,h);
        }
        Tree(-15,5);Tree(-29,4);Tree(-15,31);Tree(-29,48);
        for(int i=0;i<710;i++)Tree(Rand(-62,55),Rand(-29,60));
        // Break the snow skyline with groups of wind-pruned spruce.
        foreach(var p in new[]{GroundPoint(-28,30),GroundPoint(-16,29),GroundPoint(-30,34),
            GroundPoint(-29,45),GroundPoint(-5,48),GroundPoint(-30,50),GroundPoint(-31,59)}){
            if(places.Exists(q=>(q-p).sqrMagnitude<17)||Physics.CheckSphere(p+U,1.1f,Site.Barriers))continue;
            if(!Site.Probe(p,out var foot)||Abs(foot.point.y-p.y)>.21f)continue;
            places.Add(foot.point);Conifer(foot.point,10.8f+Sin(p.z)*1.8f,true);
        }
        FinishTrees();
        int count=0;
        for(int i=0;i<49000;i++){
            float x=Rand(-65,60),z=Rand(-39,50);
            if(PathDistance(x,z)<2.48f||Abs(x-Creek(z))<8&&Abs(z)<3)continue;
            var v=GroundPoint(x,z);
            if(v.y<.71f||v.y>5.18f||!Site.Probe(v,out var hit)||hit.normal.y<.85f||
                !hit.collider.name.StartsWith("Watershed")||Abs(hit.point.y-v.y)>.14f||Physics.CheckSphere(hit.point+U*.23f,.44f,Site.Barriers))continue;
            var root=hit.point-U*.014f;
            float lush=.5f+.24f*Sin(.76f*x+.43f*z)+.26f*Cos(z*.61f);
            float h=Rand(.11f,.51f)*(.56f+lush);
            var d=R(Rand(0,6.28f))*.076f;
            int c=i%23==0?gold:lime;
            var tip=root+U*h+P(.08f,.03f);
            grass.Tri(root-d,root+d,tip,lush>.49f?0x9cc462:0x6e9e52,fir,true);
            d=Vector3.Cross(d,U);
            grass.Tri(root-d,root+d,tip+d,i%16==0?c:0x9cc462,0x3d754a,true);
            count++;
        }
        grass.Make("Whispering grass",0,null,false);
        planting=$"candidates,rooted,pinesAndBroadleaves\n49000,{count},{places.Count}";
    }
    void BuildFrontier(){
        Terrain();PilgrimWay();Highlands();
        join.Resolve(deck);join.Resolve(slabs);join.Resolve(bluffs);join.Resolve(lights);join.Resolve(trim);
        Solid(deck,"Trail | crossings and sundial",Site.Tread);
        Solid(slabs,"Frontier masonry",Site.Solid);
        Solid(bluffs,"Granite terraces",Site.Cliff);
        lights.Make("Amber enamel",0,null,false);trim.Make("Sundial inlay",0,null,false);
        Physics.SyncTransforms();Groves();AlpineMarkers();
        // Wisps emerge from the unfrozen surface at either side of the span.
        for(int j=0;j<38;j++){
            var puff=new Forms{kind=2};
            puff.Rock(Vector3.zero,new(.072f,.117f,.072f),.6f,glacier,glacier,5);
            steam.Add((puff.Make("Vapour",0,null,false).transform,P(-22+(j%2==0?1:-1)*Rand(2.4f,4.8f),39+Rand(-1.6f,1.6f),6.65f)));
        }
        Spark(P(-16,39,6.82f),24);Spark(P(-23,3,2),36);Spark(P(-22,63,14),27);
    }
}
