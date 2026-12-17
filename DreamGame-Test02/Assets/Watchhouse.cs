using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    // A pair of shop windows, inset shutters and a bronze pull. The door
    // faces south so that afternoon light reaches below the projecting roof.
    void Watchhouse(){
        Vector3 o=P(-8,4,court);
        void Piece(float x,float y,float z,float w,float h,float d,int color,int m=25){
            Trim(fittings,o+new Vector3(x,y,z),new(w,h,d),color,m);
        }
        Trim(stonework,o+new Vector3(0,.14f,2.34f),new(8.64f,.38f,5.14f),sandstone,0,.083f);
        Trim(stonework,o+new Vector3(0,2.18f,2.76f),new(8.16f,3.78f,3.88f),honey);
        BedRect(-9.53f,-6.47f,3.02f,3.72f,court+.146f,chalk,0);
        BedRect(-9.44f,-6.56f,3.72f,4.21f,court+.303f,honey,0);
        Trim(fittings,o+new Vector3(0,.066f,-.56f),new(3.06f,.157f,.84f),chalk);
        Trim(fittings,o+new Vector3(0,.221f,-.06f),new(2.88f,.16f,.45f),honey);
        Site.Block("Recessed double doors",o+new Vector3(0,1.65f,.43f),new(2.28f,2.72f,.61f));
        Piece(0,3.49f,.39f,8.14f,1.02f,.88f,chalk,0);
        Piece(0,3.04f,-.14f,8.72f,.24f,.36f,chestnut);
        Piece(0,1.64f,.32f,2.02f,2.64f,.18f,bark);
        for(int k=0;k<8;k++)
            Piece(-.84f+k*.24f,1.65f,.188f,.236f,2.55f,.12f,k%3==0?0x479580:0x34856f);
        Piece(0,1.66f,.06f,.061f,2.55f,.16f,iron,26);
        Piece(0,2.88f,-.19f,2.75f,.26f,.49f,lacquer);
        Piece(0,3.47f,-.08f,1.72f,.65f,.24f,iron);
        for(int i=-1;i<=1;i++)Piece(i*.42f,3.47f,-.24f,.16f,.3f,.13f,bronze,26);
        for(int s=-1;s<=1;s+=2){
            Piece(s*1.097f,1.62f,.035f,.254f,2.88f,.54f,chestnut);
            Piece(s*1.094f,.51f,-.014f,.366f,.39f,.69f,honey,0);
            for(int t=-1;t<=1;t+=2){
                Piece(s*.71f,1.61f+t*.94f,.077f,.59f,.125f,.13f,iron,26);
                Piece(s*.86f,1.61f+t*.94f,-.016f,.074f,.074f,.087f,bronze,26);
            }
            float x=s*2.62f;
            Trim(stonework,o+new Vector3(x,.71f,.38f),new(2.9f,.85f,.96f),chalk);
            for(int k=-1;k<=1;k+=2){
                Piece(x+k*1.016f,2.06f,.39f,.72f,1.94f,.87f,chalk,0);
                Piece(x+k*.716f,2.065f,-.087f,.176f,1.83f,.38f,chestnut);
            }
            Piece(x,2.05f,.225f,1.46f,1.77f,.12f,0xffac45,2);
            Piece(x,1.21f,-.071f,1.94f,.21f,.69f,cedar);
            Piece(x,2.83f,-.056f,1.79f,.18f,.57f,cedar);
            Piece(x,2.16f,.036f,1.31f,.086f,.12f,cedar);
            for(int k=-1;k<=1;k++)Piece(x+.35f*k,2.04f,.072f,.062f,1.42f,.127f,chestnut);
            for(int k=0;k<8;k++){
                Piece(s*3.91f,.53f+k*.42f,-.024f,k%2==0?.75f:.56f,.411f,k%2==0?.47f:.73f,k%2==0?honey:0xd6a675,0);
                Piece(s*4.05f,.53f+k*.42f,4.49f,.49f,.418f,k%2==0?.84f:.55f,honey,0);
            }
            Piece(s*4.095f,2.265f,2.18f,.25f,3.12f,.38f,cedar);
            Piece(s*4.092f,1.09f,2.22f,.22f,.19f,4.57f,chestnut);
        }
        // Raised backplate, standoffs and a continuous faceted grip.
        Piece(.509f,1.41f,.085f,.218f,.64f,.109f,iron,26);
        foreach(float y in new[]{1.21f,1.61f})Piece(.509f,y,-.081f,.141f,.123f,.29f,bronze,26);
        fittings.kind=26;
        fittings.Turned(o+P(.509f,-.223f),10,bronze,bark,(1.12f,.055f),(1.17f,.089f),(1.24f,.077f),(1.57f,.077f),(1.64f,.093f),(1.7f,.047f));
        // Tiled four-course roof with a swept profile and gold ridge ends.
        for(int s=-1;s<=1;s+=2){
            float z=2.37f;
            float y=5.87f;
            for(int j=0;j<4;j++){
                float g=.79f-j*.194f;
                var basePoint=o+new Vector3(0,y-g*.46f,z+s*.46f);
                Trim(roofTiles,basePoint,new(10.26f,.294f,.96f),j%2==0?0x305564:0x386571,4,.038f,-s*g);
                for(int i=-9;i<=9;i++)
                    Trim(roofTiles,basePoint+new Vector3(i*.548f,.149f,0),new(.134f,.15f,.977f),0x49777a,4,.043f,-s*g);
                z+=s*.92f;y-=.92f*g;
            }
            Trim(roofTiles,o+new Vector3(0,y-.17f,z),new(10.43f,.32f,.33f),chestnut,4);
            Trim(roofTiles,o+new Vector3(0,y-.015f,z+s*.121f),new(10.49f,.082f,.25f),bronze,4);
            for(int i=-8;i<=8;i++)Trim(roofTiles,o+new Vector3(i*.579f,y-.34f,z-s*.62f),new(.192f,.22f,1.44f),cedar,4,.032f,-s*.165f);
            Trim(roofTiles,o+new Vector3(s*5.08f,5.78f,2.37f),new(.239f,.48f,.46f),bronze,4);
        }
        Trim(roofTiles,o+new Vector3(0,5.94f,2.37f),new(10.74f,.41f,.51f),iron,4,.119f);
        for(int i=0;i<9;i++)
            Piece(0,4.056f+.18f*i,2.37f,8.09f,.181f,Max(.28f,5.3f-i*.62f),cedar);
        // The side bay shelters a working counter.
        Trim(roofTiles,o+new Vector3(-5.57f,2.84f,1.17f),new(3.38f,.24f,3.67f),cedar,4,.064f,.23f);
        for(int i=0;i<6;i++)Trim(roofTiles,o+new Vector3(-7+i*.58f,2.79f,1.15f),new(.16f,.36f,3.79f),chestnut,4,.038f,.23f);
        for(int i=0;i<2;i++){
            Trim(stonework,o+new Vector3(-6.9f,1.34f,-.36f+i*2.83f),new(.26f,2.68f,.26f),chestnut,25);
            Trim(stonework,o+new Vector3(-6.56f+i*1.7f,.46f,.61f),new(.28f,.92f,.76f),cedar,25);
        }
        Trim(stonework,o+new Vector3(-5.68f,.94f,.6f),new(2.62f,.2f,1.02f),ochre,25);
    }
    void Tea(Vector3 p){
        stonework.kind=25;
        stonework.Turned(p,16,chestnut,bark,(-.035f,.44f),(.085f,.47f),(.17f,.36f),(.59f,.318f),(.71f,.46f));
        stonework.Turned(p,24,cedar,bark,(.69f,.696f),(.73f,.78f),(.858f,.78f),(.92f,.714f));
        fittings.kind=26;
        fittings.Turned(p,24,bronze,bark,(.77f,.781f),(.797f,.783f));
        fittings.kind=25;
        fittings.Turned(p,24,0xd76e35,bark,(.915f,.672f),(.927f,.653f));
        for(int i=0;i<3;i++){
            var c=p+R(i*2.12f+.82f)*1.21f;
            stonework.Turned(c,10,chestnut,bark,(-.02f,.24f),(.08f,.249f),(.306f,.168f));
            stonework.Turned(c,14,lacquer,bark,(.29f,.275f),(.323f,.344f),(.39f,.344f),(.42f,.299f));
        }
        // A glazed teapot and two porcelain cups give the top a readable scale.
        fittings.kind=26;
        fittings.Turned(p+P(.18f,.14f,.92f),12,patina,night,(0,.11f),(.106f,.169f),(.234f,.119f),(.25f,.141f),(.29f,.04f));
        for(int s=-1;s<=1;s+=2)
            fittings.Turned(p+P(.267f*s,-.187f,.923f),10,chalk,slate,(0,.065f),(.136f,.091f),(.15f,.081f));
    }
    void Waylight(Vector3 p){
        stonework.kind=0;
        stonework.Turned(p,8,honey,slate,(-.04f,.4f),(.14f,.42f),(.23f,.31f),(.46f,.26f));
        Trim(stonework,p+U*1.02f,new(.234f,1.34f,.234f),chestnut,25);
        Trim(stonework,p+U*1.61f,new(.61f,.16f,.61f),cedar,25);
        Trim(fittings,p+U*1.91f,new(.437f,.576f,.437f),0xffb037,2);
        for(int i=0;i<4;i++)
            Trim(fittings,p+R((i+.5f)*PI*.5f)*.31f+U*1.91f,new(.073f,.58f,.073f),iron,26);
        fittings.kind=26;
        fittings.Turned(p,8,iron,night,(2.18f,.49f),(2.26f,.48f),(2.39f,.127f));
        fittings.Turned(p,8,bronze,night,(2.354f,.095f),(2.45f,.058f));
    }
    void Supplies(Vector3 p){
        Trim(stonework,p+U*.48f,new(1,.96f,.94f),ochre,25);
        for(int s=-1;s<=1;s+=2){
            Trim(fittings,p+new Vector3(s*.39f,.486f,0),new(.135f,1,1),iron,26);
            Trim(fittings,p+new Vector3(0,.49f+s*.353f,0),new(1.069f,.137f,1.031f),chestnut,25);
        }
        var k=p+P(1.025f,-.43f);
        stonework.kind=25;
        stonework.Turned(k,12,0xb76b36,bark,(-.02f,.34f),(.12f,.39f),(.52f,.441f),(.96f,.389f),(1.05f,.36f));
        fittings.kind=26;
        foreach(float h in new[]{.18f,.81f})
            fittings.Turned(k,12,iron,night,(h,.4f),(h+.012f,.427f),(h+.112f,.427f),(h+.126f,.405f));
    }
}
