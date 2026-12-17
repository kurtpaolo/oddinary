using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    const float court=2.4f,lookout=5.2f;
    const int honey=0xe6c794, chalk=0xf6e2b6, ochre=0xc18958, cedar=0xa54e32,
        chestnut=0x703531, lacquer=0xbd4331, bronze=0xffb54b, iron=0x445064,
        lawn=0xabc854, sandstone=0xbc885d, patina=0x30716a;
    readonly Forms banks=new(){kind=7}, roofTiles=new(){kind=4}, fittings=new(), grove=new();
    // Subdivide ground where the material changes. No coincident decal planes.
    void BedRect(float x,float end,float z,float far,float y,int key,int mode=12){
        land.kind=mode;
        land.Face(P(x,z,y),P(x,far,y),P(end,far,y),P(end,z,y),key,fir);
    }
    void GroundPlan(){
        BedRect(-60,-6,-63,-8,0,lawn);
        BedRect(0,60,-63,-8,0,lawn);
        BedRect(-6,0,-63,-8,-3.35f,0x3b8584,0);
        BedRect(-60,-14,-8,12,court,lawn);
        BedRect(14,60,-8,12,court,lawn);
        BedRect(-14,14,-8,-6.4f,court,lawn);
        BedRect(-14,14,-6.4f,-5,court,0xe4af69,23);
        BedRect(-14,14,-5,5,court,0xe5caa1,24);
        BedRect(-14,14,5,6.25f,court,0xe4af69,23);
        BedRect(-14,14,6.25f,12,court,lawn);
        BedRect(-60,60,12,60,lookout,lawn);
        // A direct drop remains distinct from the two openings at the stairs and ramp.
        Edge(-60,3.26f,-8,court,-3.45f);
        Edge(6.74f,60,-8,court,0);
        Edge(-60,-.74f,12,lookout,court);
        Edge(2.74f,9.26f,12,lookout,court);
        Edge(12.74f,60,12,lookout,court);
        Edge(-62,-8,6,0,-3.45f,-90);
        Edge(8,62,0,0,-3.45f,90);
        Steps(5,-8,0,court,15);
        Steps(1,12,court,lookout,17);
        Incline();Footbridge();Cascade();
        // Timber threshold above the court, reached from either northern lane.
        Trim(fittings,P(3,17,lookout+.045f),new(9.6f,.185f,4.6f),chestnut,25);
        for(int i=0;i<16;i++){
            float x=-1.8f+i*.6f;
            BedRect(x,-1.8f+(i+1)*.6f,14.7f,19.3f,lookout+.15f,i%3==0?0xac6840:0xcb854c,25);
        }
        for(int s=-1;s<=1;s+=2){
            Vector3 p=P(3+3*s,18.5f,lookout);
            Trim(stonework,p+U*.3f,new(.94f,.6f,.94f),honey);
            Trim(stonework,p+U*2.38f,new(.49f,3.85f,.49f),lacquer,25);
            Trim(fittings,p+U*3.96f,new(.93f,.37f,.81f),bronze,26);
            Trim(fittings,p+U*4.48f,new(2.2f,.28f,.58f),chestnut,25,.07f,s*.21f,90);
        }
        Trim(fittings,P(3,18.5f,lookout+3.23f),new(7.8f,.25f,.39f),lacquer,25);
        Trim(fittings,P(3,18.5f,lookout+4.37f),new(6.31f,.47f,.87f),iron,25);
        Trim(fittings,P(3,18.5f,lookout+3.72f),new(.84f,1.04f,.23f),bronze,26);
    }
    // Local +z points into the bank. A broken, battered rock belt supports
    // the projecting sod. Endpoints are shared, including the lip undersides.
    void Edge(float start,float end,float z,float top,float bottom,float yaw=0){
        Quaternion q=Quaternion.Euler(0,yaw,0);
        Vector3 At(float x,float y,float front)=>q*P(x,z-front,y);
        float j=start,d=.23f;
        while(j<end){
            float k=Min(end,j+Rand(.68f,2.1f)),e=k==end?.23f:Rand(.08f,.39f);
            float mid=Lerp(j,k,Rand(.33f,.71f));
            float y=top-Rand(.13f,.32f);
            float reach=(d+e)*.5f+Rand(.14f,.45f);
            int key=Rand()<.28f?0x967066:Rand()<.5f?0xc79768:0xb68054;
            void Belt(float a,float b,float da,float db,float ya,float yb){
                var l=At(a,top,da+.2f);var r=At(b,top,db+.2f);
                var u=At(a,ya,da);var v=At(b,yb,db);
                var m=At(a,bottom-.03f,da*1.35f);var n=At(b,bottom-.03f,db*1.35f);
                land.kind=12;
                land.Face(At(a,top,0),At(b,top,0),r,l,lawn,fir);
                banks.Face(l,r,r-U*.116f,l-U*.116f,0x849940,fir);
                banks.Face(l-U*.116f,r-U*.116f,v,u,0x77523c,bark);
                banks.Face(u,v,n,m,key,slate);
            }
            Belt(j,mid,d,reach,top-.22f,y);Belt(mid,k,reach,e,y,top-.22f);
            if(Rand()<.47f){
                float s=Rand(.18f,.54f);
                banks.Rock(At(mid,Max(bottom,top-2.6f),reach*1.39f),new(s*2.6f,s*1.76f,s*1.9f),.62f,key,slate,6,j);
            }
            j=k;d=e;
        }
    }
    static void Trim(Forms f,Vector3 p,Vector3 size,int key,int mode=0,float b=.047f,float grade=0,float yaw=0){
        f.kind=mode;f.CutStone(p,size,key,slate,b,grade,yaw);
    }
    void Steps(float x,float end,float y,float high,int count){
        const float run=.40f;
        float rise=(high-y)/count;
        for(int i=0;i<count;i++){
            float z=end-run*(count-i-.5f),top=y+(i+1)*rise;
            // A continuous walking surface extends to the nose. Keep the
            // chamfer below its top so no ray can drop between steep bevels.
            BedRect(x-1.65f,x+1.65f,z-run*.5f-.008f,z+run*.5f+(i==count-1?0:-.008f),top,chalk,0);
            Trim(fittings,P(x,z,top-.053f),new(3.3f,.102f,run+.018f),honey,0,.019f);
            Trim(fittings,P(x,z+.037f,(y+top-.096f)*.5f),new(3.24f,top-y-.09f,run-.035f),0x97664d,0,.012f);
            for(int s=-1;s<=1;s+=2){
                var p=P(x+1.69f*s,z,top);
                Trim(stonework,p-U*((top-y)*.5f-.12f),new(.38f,top-y+.27f,run),sandstone);
                Trim(stonework,p+U*.274f,new(.5f,.11f,run),honey);
                if(i%4==0||i==count-1){
                    Trim(stonework,p+U*.58f,new(.235f,.67f,.24f),chestnut,25);
                    Trim(fittings,p+U*.97f,new(.32f,.13f,.32f),bronze,26);
                }
                if(i==0)Trim(stonework,p-U*.073f-Vector3.forward*.3f,new(.68f,.63f,.69f),chalk);
            }
        }
        for(int s=-1;s<=1;s+=2)
            Trim(stonework,P(x+s*1.69f,end-run*count*.5f,(y+high+rise)*.5f+.881f),
                new(.198f,.138f,run*count+.16f),lacquer,25,.034f,rise/run);
    }
    void Incline(){
        const float run=10.45f;
        float g=(lookout-court)/run;
        var p=P(11,12-run*.5f,(lookout+court)*.5f);
        var low=P(11,12-run,court);var high=P(11,12,lookout);
        var side=Vector3.right*1.7f;
        land.kind=23;
        land.Face(low-side,high-side,high+side,low+side,0xe5ab60,sandstone);
        Trim(fittings,p-U*.121f,new(3.4f,.22f,run),0xf0b66a,23,.017f,g);
        for(int s=-1;s<=1;s+=2){
            var c=p+Vector3.right*s*1.71f;
            Trim(stonework,c-U*1.45f,new(.34f,3.43f,run),sandstone,0,.04f,g);
            Trim(stonework,c+U*.27f,new(.46f,.13f,run),chalk,0,.028f,g);
            for(int i=0;i<=5;i++){
                var marker=c+new Vector3(0,lookout-court,run)*(i/5f-.5f);
                Trim(stonework,marker+U*.5f,new(.29f,.89f,.29f),cedar,25);
                Trim(fittings,marker+U*.79f,new(.315f,.13f,.315f),bronze,26);
                Trim(fittings,marker+U*.96f,new(.4f,.16f,.4f),iron);
                if(i>0){
                    float depth=(lookout-court)*i/5;
                    var foot=marker+Vector3.right*s*.17f;
                    Trim(stonework,foot-U*depth*.5f,new(.26f,depth+.21f,.45f),0xc48b63);
                    Trim(fittings,foot-U*(depth-.11f),new(.35f,.3f,.61f),honey);
                }
            }
        }
    }
    void Footbridge(){
        float Arch(float x)=>.86f*(1-x*x/25);
        for(int i=0;i<20;i++){
            float a=i*.5f-5,b=a+.5f;
            float grade=(Arch(b)-Arch(a))*2;
            var p=P(a-2.75f,-16,(Arch(a)+Arch(b))*.5f);
            land.kind=25;
            var left=P(a-3,-16,Arch(a));var right=P(b-3,-16,Arch(b));
            var side=Vector3.forward*1.86f;
            land.Face(left-side,left+side,right+side,right-side,i%3==0?0xc57a44:0xd49454,bark);
            Trim(fittings,p-U*.11f,new(3.8f,.21f,.5f),cedar,25,.018f,grade,90);
            for(int s=-1;s<=1;s+=2){
                var c=p+Vector3.forward*1.73f*s;
                Trim(stonework,c-U*.29f,new(.43f,.38f,.5f),honey,0,.026f,grade,90);
                Trim(stonework,c+U*.095f,new(.33f,.23f,.5f),sandstone,0,.026f,grade,90);
                Trim(stonework,c+U*.87f,new(.20f,.16f,.5f),lacquer,25,.026f,grade,90);
                Trim(fittings,c+U*.49f,new(.10f,.105f,.5f),cedar,25,.022f,grade,90);
                if(i%4==0||i==19){
                    Trim(stonework,c+U*.49f,new(.28f,1,.28f),chestnut,25);
                    Trim(fittings,c+U*1.03f,new(.35f,.16f,.35f),bronze,26);
                }
            }
        }
        for(int s=-1;s<=1;s+=2){
            var pier=P(-3+s*2.78f,-16,-1.74f);
            Trim(stonework,pier,new(1.19f,3.75f,3.48f),sandstone,0,.14f);
            Trim(stonework,pier+U*1.73f,new(1.64f,.32f,3.71f),chalk,0,.09f);
        }
    }
    void Cascade(){
        var stream=new Forms();
        for(int i=0;i<12;i++)for(int j=0;j<110;j++){
            var p=P(-6+i*.5f,-63+j*.5f,Stream);
            stream.Face(p,p+P(0,.5f),p+P(.5f,.5f),p+P(.5f,0),aqua,teal);
        }
        stream.Make("Jade run",Site.Water,null,false);
        for(int s=-1;s<=1;s+=2){
            var c=P(-3+1.92f*s,-8.87f,.59f);
            banks.Rock(c,new(1.7f,4.5f,2.24f),.66f,sandstone,slate,7,s);
            banks.Rock(c-U*1.39f-Vector3.forward*1.43f,new(1.64f,1.84f,1.8f),.72f,sandstone,slate,6,s);
        }
        banks.Rock(P(-3,-9.36f,-.39f),new(3.65f,2.45f,2.34f),.95f,slate,ink,8);
        fittings.kind=27;
        // Vary the flow front across the spillway, sharing edge vertices.
        Vector3 Spill(int i,int k){
            float x=-4.35f+i*.17f;
            float ripple=.034f*Cos(i*1.32f)+.067f*Cos(i*.74f);
            return k switch{
                0=>P(x,-7.6f,court+.032f),1=>P(x,-9.5f+ripple,2.416f),
                2=>P(x,-9.86f+ripple,2.04f+ripple),
                3=>P(x,-10.22f+ripple,.916f),4=>P(x,-10.91f+ripple,.89f),
                _=>P(x,-11.5f+ripple,-1.24f)
            };
        }
        for(int i=0;i<16;i++){
            for(int k=1;k<6;k++)
                fittings.Face(Spill(i,k-1),Spill(i+1,k-1),Spill(i+1,k),Spill(i,k),i%5==1?0x80ddd9:0x45babc,teal);
            fittings.kind=2;
            fittings.Rock(Spill(i,5)+U*.095f,new(.53f,Rand(.22f,.46f),.77f),.69f,0xbff9fa,ice,7,i);
            fittings.kind=27;
        }
    }
}
