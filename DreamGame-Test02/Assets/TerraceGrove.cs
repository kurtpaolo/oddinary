using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    void BuildTerrace(){
        GroundPlan();Watchhouse();
        Tea(P(-10.68f,.12f,court));Tea(P(-4.82f,.42f,court));
        Supplies(P(-3.21f,3.64f,court));Supplies(P(-12.82f,2.63f,court));
        foreach(var location in new[]{P(-12.93f,-2.06f,court),P(-2.8f,2.07f,court),
                P(7.85f,.22f,court),P(3.52f,4.24f,court),P(-9,-14,0),P(3.09f,-18,0),
                P(-1.38f,14.77f,lookout),P(7.2f,14.77f,lookout),P(7.58f,-14.54f,0)})
            Waylight(location);
        // Paired stone courses mark the court boundary. Leave the approaches open.
        for(int i=-13;i<=13;i++){
            for(int s=-1;s<=1;s+=2){
                if(s==1&&(Abs(i-1)<3||Abs(i-11)<3)||s<0&&Abs(i-5)<3)continue;
                Trim(fittings,P(i,s*5.04f,court+.012f),new(.992f,.073f,.245f),i%4==0?0xb06d44:honey,0,.021f);
            }
        }
        for(int i=0;i<48;i++){
            float x=Rand(-13,13);
            if(Abs(x-5)<2.45f)continue;
            float radius=Rand(.052f,.19f);
            fittings.Rock(P(x,Rand(-6.47f,-5.48f),court),new(radius*2,.076f,radius*1.38f),.61f,honey,slate,6,i);
        }
        // Perimeter outcrops and a second, hazier ridgeline beyond the grove.
        for(int j=0;j<88;j++){
            var dir=R(j*PI/44);
            var edge=dir*(Rand(28.6f,31)/Max(Abs(dir.x),Abs(dir.z)));
            float h=Rand(10,17);
            if(edge.z< -24){
                h=Min(h,7.5f);
                edge.z-=6;
            }
            banks.Rock(edge+U*(h*.5f-3.6f),new(Rand(9,13),h,Rand(9,13)),Rand(.42f,.81f),j%3==0?0x946858:0xbb8e62,slate,8,j);
            float far=Rand(23,52);
            grove.Rock(dir*Rand(59,89)+U*(far*.5f-6),new(32,far,32),.28f,0x577678,night,7,j,.22f);
        }
        grove.Make("Distant ridges",0,null,false);
        // Preserve collision ownership when eliminating shared coplanar faces.
        join.Resolve(land);join.Resolve(banks);join.Resolve(stonework);join.Resolve(roofTiles);join.Resolve(fittings);
        var floorMesh=Solid(land,"Three terraces",Site.Tread).GetComponent<MeshCollider>();
        soils[floorMesh]=land;
        Solid(banks,"Weathered sandstone",Site.Cliff);
        Solid(stonework,"Watchhouse and crossings",Site.Solid);
        Solid(roofTiles,"Eaves",Site.Roof);
        fittings.Make("Woodwork and brass",8);
        Physics.SyncTransforms();
        foreach(var spot in new[]{P(-18,-2),P(-17,7),P(-20,10),P(-21,-7),P(-16,-10),
            P(-12,-11),P(-21,-22),P(-18,-19),P(-22,-14),P(-18,-24),P(12,-11),
            P(14,-14),P(18,-10),P(20,-5),P(22,-9),P(22,8),P(19,10),
            P(21,14),P(15,19),P(10,22),P(-3,21),P(-6,16),P(-10,18),P(-18,15),
            P(-15,21),P(12,-23),P(14,-20),P(20,-22),P(-22,3),P(23,2)}){
            if(!Site.Probe(spot,out var h)||!Soil(h.point,out var trunk,true))continue;
            float height=Rand(9,14.5f);
            if(spot.x>=15&&spot.z<12)height=Min(height,10.32f);
            if(rooted++%3==0)Broadleaf(trunk.point,height);else Conifer(trunk.point,height,false);
        }
        FinishTrees();
        const int samples=17600;
        for(int i=0;i<samples;i++){
            var p=P(Rand(-25,25),Rand(-25,25));
            if(p.z< -8&&Abs(p.z+16)<2.37f||p.z< -7.4f&&Abs(p.x-5)<2.2f||
                p.z>11&&p.x>-2.8f&&p.x<13.7f&&p.z<20.9f||Abs(p.z+8)<.56f||Abs(p.z-12)<.6f)continue;
            if(!Site.Probe(p,out var at)||!Soil(at.point,out var ground))continue;
            var v=ground.point-U*.012f;
            var direction=R(Rand(0,6.28f));
            var side=Vector3.Cross(direction,U);
            float h=Rand(.13f,.46f);
            float patch=Mathf.PerlinNoise(v.x*.31f,v.z*.31f);
            if(patch<.38f)continue;
            int tint=patch>.57f?0xf4d764:i%2==0?0xc8dc54:0x90bd40;
            for(int k=-1;k<=1;k++){
                var basePos=v+side*(.073f*k);
                grass.Tri(basePos-direction*.057f,basePos+direction*.057f,basePos+U*(h*Rand(.72f,1.2f))+side*(k*.102f),tint,fir,true);
            }
            if(patch>.61f&&i%7==0){
                var bud=v+U*h;
                grass.Tri(bud-side*.074f,bud+side*.074f,bud+U*.096f,i%3==0?0xff8843:chalk,honey,true);
            }
            planted++;
        }
        grass.Make("Gold grass",0,null,false);
        planting=$"candidates,rooted,trees\n{samples},{planted},{rooted}\n";
        soils.Clear();
        BrokenHorizon();
    }
}
