using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    void AlpineMarkers(){
        var f=new Forms();
        void Post(float x,float z,float height,bool flag){
            var p=GroundPoint(x,z);
            f.Rock(p+U*.13f,new(.62f,.71f,.58f),.72f,blue,granite,6,x);
            f.Rock(p+U*height*.5f,new(.17f,height,.17f),.81f,wood,bark,6,x);
            f.Rock(p+U*(height-.32f),new(.21f,.35f,.21f),.91f,vermilion,wine,6);
            f.kind=2;
            f.Rock(p+U*height,new(.25f,.17f,.25f),.64f,gold,amber,6);
            f.kind=0;
            if(!flag)return;
            f.kind=22;
            var a=p+U*(height-.14f);
            var b=a+P(.57f,.14f,-.085f);
            var c=b+P(.54f,-.19f,-.08f);
            f.Face(a,b,b-U*.38f,a-U*.44f,vermilion,wine);
            f.Tri(b,c,b-U*.38f,vermilion,wine);f.kind=0;
        }
        for(int j=0;j<4;j++){
            float z=47+j*3.35f;
            Post(-22+(j%2==0?-2.72f:2.72f),z,1.54f,j%2==0);
        }
        for(int j=-6;j<=6;j++){
            if(j==0||Abs(j)%2==0)continue;
            float x=-22+Sign(j)*(2.29f+(Abs(j)-1)*3.0f);
            Post(x,67.82f,1.18f,Abs(j)==1);
            for(int k=0;k<3;k++){
                var p=GroundPoint(x+Sign(j)*.51f*k,68.55f+.23f*Cos(j+k));
                float r=.34f+.17f*Sin(j*13+k*4);
                f.Rock(p-U*.07f,new(r*2.4f,r*1.92f,r*1.47f),.61f,blue,granite,6,j+k);
            }
        }
        // Wind-exposed scree clusters mark the flanks of the approach.
        for(int i=0;i<36;i++){
            float x=-22+(i%2==0?1:-1)*(4.65f+3.04f*(1+Cos(1.71f*i)));
            float z=26+31*Repeat(.618f*i,1);
            if(x> -13.8f||Abs(z-39)<6.5f||Abs(z-51)<1.18f||i%3==0)continue;
            for(int k=0;k<3;k++){
                var p=GroundPoint(x+Sin(i)*k*.44f,z+.5f*k);
                float r=(.44f+.23f*Sin(9*i))*(1-.24f*k);
                f.Rock(p,new(2.4f*r,1.73f*r,r*1.56f),.54f,blue,granite,6,i+k,.16f);
                f.Rock(p+U*.77f*r,new(r*1.54f,r*.38f,r),.62f,snow,glacier,6,i+k);
            }
        }
        join.Resolve(f);Solid(f,"Alpine trail markers",Site.Solid);
        Physics.SyncTransforms();
    }

    void BrokenHorizon(){
        var rift=new Forms();
        // Overlapping ridgelines recede towards the haze. No repeating row of cones.
        void Range(float z,float size,float shift,int light,int shadow){
            const int count=84;
            Vector3 Point(int i,int row){
                float x=i*3.6f-100;
                float noise=Sin(i*.32f+shift)+.51f*Sin(i*.86f)+.31f*Sin(i*2.91f+shift);
                float h=size*(.68f+.33f*noise+.16f*Cos(i*.136f));
                float cut=Ease(11,43,Abs(x-46));
                h*=.19f+.81f*cut;
                float line=z+5.3f*Sin(i*.25f)+2.5f*Cos(i*1.58f);
                if(row==0)return P(x,line+11,-4);
                if(row==1)return P(x+1.3f*Sin(i),line+5+.83f*noise,h*.44f-1);
                if(row==2)return P(x+Cos(i),line,h);
                return P(x,line-11,-5);
            }
            for(int i=0;i<count;i++)for(int j=0;j<3;j++){
                var a=Point(i,j);var b=Point(i+1,j);
                var u=Point(i,j+1);var v=Point(i+1,j+1);
                rift.Face(a,b,v,u,light,shadow);
            }
        }
        Range(-168,30,2,glacier,0x6d8eb5);
        Range(-136,19,4,0x6d8eb5,blue);
        Range(-112,10,1,blue,granite);
        // Keep the original 25 groups of three map layout draws. Irregular
        // outcrops ground both sides without changing the downstream forest seed.
        for(int i=-12;i<=12;i++){
            float height=Rand(3,13),offset=Rand(-7,7),width=Rand(6,15);
            var p=P(46+Sign(i)*(26+Abs(i)*5),-111+offset,-2);
            if(i==0)continue;
            rift.Rock(p+U*(.5f*height),new(width,height,12),.52f,blue,granite,7,i,.24f*Sign(i));
        }
        // A broken astronomical ring, its keystone suspended over a sea chasm.
        var origin=P(46,-103,11);
        var tangent=P(.95f,.312f);var front=P(-.312f,.95f);
        Vector3 Arc(float a,float radius,float depth){
            return origin+radius*(tangent*Sin(a)+U*Cos(a))+front*depth;
        }
        void Rib(float a,float b,float radius,float thick,float depth,int sun,int shade,int n){
            // Adjoining segments share a radial cross section, including the
            // underside. Only the exposed ends receive a cap.
            Vector3 At(int j,int edge,int face)=>Arc(Lerp(a,b,j/(float)n),radius+edge*thick*.5f,depth+face*thick*.315f);
            for(int i=0;i<n;i++){
                int l=b>a?i:i+1,r=b>a?i+1:i;
                rift.Face(At(l,-1,1),At(l,1,1),At(r,1,1),At(r,-1,1),sun,shade);
                rift.Face(At(l,-1,-1),At(r,-1,-1),At(r,1,-1),At(l,1,-1),sun,shade);
                rift.Face(At(l,1,1),At(l,1,-1),At(r,1,-1),At(r,1,1),sun,shade);
                rift.Face(At(l,-1,-1),At(l,-1,1),At(r,-1,1),At(r,-1,-1),sun,shade);
                if(l==0||l==n)rift.Face(At(l,-1,1),At(l,-1,-1),At(l,1,-1),At(l,1,1),sun,shade);
                if(r==0||r==n)rift.Face(At(r,-1,1),At(r,1,1),At(r,1,-1),At(r,-1,-1),sun,shade);
            }
        }
        for(int s=-1;s<=1;s+=2){
            var foot=P(46,-103,-3)+tangent*(s*16);
            for(int j=0;j<8;j++){
                float h=6+4.4f*Cos(j*.87f)+1.2f*Sin(j*13);
                var p=foot+tangent*(j*s*2.73f)+front*(3*Sin(j*4+s));
                rift.Rock(p+U*(h*.5f),new(10,h,12),.68f,granite,night,7,j,.18f*s);
            }
            for(int j=0;j<3;j++){
                var p=foot+U*(4.7f+j*2.54f)+tangent*(s*j*.61f);
                rift.Block(p,new(9-j,2.7f,8-j),granite,night,-18);
                rift.Block(p+U*1.2f,new(10-j,.52f,9-j),blue,granite,-18);
            }
            for(int j=0;j<4;j++){
                float a=.31f+j*.541f+(s==1?.12f:0);
                float radius=17+(j==0?s*1.26f:0);
                Rib(s*a,s*(a+.503f),radius,3.35f,0,granite,night,6);
                Rib(s*a,s*(a+.503f),radius+1.53f,.66f,1.06f,blue,granite,6);
                rift.kind=21;
                Rib(s*a,s*(a+.503f),radius-1.38f,.56f,1.15f,gold,amber,6);
                rift.kind=0;
                var pin=Arc(s*a,radius,0);
                rift.Block(pin,new(4.69f,1.02f,3),granite,night,-18,-s*a*Rad2Deg);
            }
            for(int j=0;j<6;j++){
                float a=s*(.22f+j*.32f);
                var p=Arc(a,21+3*Sin(4*j+s),1.3f);
                rift.Rock(p,new(1.2f+j*.19f,1.7f+.49f*(j%3),2.1f),.56f,blue,granite,5,j,.22f*s);
            }
        }
        rift.kind=21;
        Rib(-.97f,-.14f,10,.43f,0,gold,amber,14);Rib(.81f,2.31f,10,.43f,0,gold,amber,17);
        void Crystal(float w,float h,float depth,int c){
            var p=origin+front*depth+U*3;
            rift.Tri(p-U*h,p-tangent*w,p+U*h,c,c);
            rift.Tri(p-U*h,p+U*h,p+tangent*w,c,c);
        }
        Crystal(3.55f,12,0,wine);Crystal(2.57f,10.6f,.42f,amber);
        Crystal(1.06f,8.4f,.84f,0xfff6df);
        join.Resolve(rift);incursion=Solid(rift,"Fracture | broken meridian",8).transform;
        Spark(origin+U*3,43);
    }
}
