using UnityEngine;
using System.Text;
using static UnityEngine.Mathf;

// Identical 120 Hz gameplay input path for rendered takes, uncaptured timing and route checks.
public class Route {
    public readonly (float x,float z,int hold,bool walk)[] stops={
        (-24,-22,28,true),(-24,-26,0,false),(-24,-31.6f,0,false),
        (-24,-34,50,true),(-24,-31.6f,0,true),(-24,-22,0,false),(-23.6f,-18,0,true),(-22.3f,-16.6f,18,true),(-17,-13,0,false),
        (-13.1f,-11,0,false),(-10,-11,38,true),(-7,-9.2f,0,true),(-6.4f,-4.45f,36,true),
        (-1.5f,-2,0,true),(4.87f,.25f,0,false),(11.97f,1,0,false),(16,1,15,false),
        (22,1,0,false),(27,1,0,false),(30.07f,1,38,true),(31,1,25,true),(31,10,0,false),(31,15,10,false),
        (31,22,0,false),(31,25.15f,0,true),(31,29.5f,14,true),(29.47f,31.8f,55,true),
        (31,33.02f,58,true),(28.4f,32.69f,0,true),(28.4f,37,0,false),(25,37,0,false),(22,32,0,false),
        (18,32,0,false),(10,32,0,false),(3,32,28,false),(-3,32,0,false),(-15,32,0,false),
        (-20,29,0,false),(-31,29,0,false),(-31,36,0,false),(-31,42,0,false),(-30,44,51,true),
        (-31,39,0,false),(-31,30,0,false),(-32,16,0,false),(-32,8,0,false),(-32,-4,12,false),
        (-32,-14,0,false),(-32,-24,0,false),(-43,-24,15,false),(-51,-24,16,false),(-53,-27,0,false),(-53,-33,0,false),(-53,-38,62,false)
    };
    public int index,hold,age;
    public bool Done=>index>=stops.Length;
    public bool Failed=>age>650;
    public void Frame(Walker w){
        if(Done)return;
        var target=stops[index];
        var d=new Vector3(target.x-w.pos.x,0,target.z-w.pos.z);
        float distance=d.magnitude;
        bool at=distance<(target.hold>0?(target.walk?.19f:.41f):.143f);
        if(hold>0||at){
            if(target.hold>0&&hold++<target.hold){w.Drive(Vector3.zero,false,false,false);w.Drive(Vector3.zero,false,false,false);return;}
            age=hold=0;index++;Frame(w);return;
        }
        age++;
        for(int i=0;i<2;i++){
            d.x=target.x-w.pos.x;d.z=target.z-w.pos.z;
            w.Drive(d.normalized,!target.walk&&!w.Hanging,false,false);
        }
    }
}
public static class Checks {
    public static string journey,contacts;
    public static readonly (string label,Vector3 start,Vector3 dir,string match)[] sites={
        ("pier",new(6.43f,-2.25f,-4.85f),Vector3.forward,"causeway | masonry"),
        ("east-rail",new(4.63f,0,.25f),Vector3.back,"rail"),
        ("under-stair",new(-6.905f,-2.25f,27.2f),Vector3.forward,"seam | masonry"),
        ("threshold",new(-1.205f,-2.25f,30.725f),Walker.Aim(-150),"buttress stones"),
        ("incursion",new(-20,-2.25f,57.65f),Vector3.back,"Incursion"),
        ("cliff",new(-56,-2.25f,-43.2f),Vector3.forward,"Battered"),
        ("skerry",new(-55.19f,-2.25f,-43.2f),Vector3.forward,"skerries"),
        ("trunk",new(-31.5f,0,-28.56f),Vector3.left,"cypress"),
        ("underpass",new(7.8f,-2.25f,-4.58f),Vector3.forward,"")
    };
    public static void Spawn(Walker w,int k){
        var s=sites[k];
        w.Reset(s.start.y<0?Site.Landing:s.start,Atan2(s.dir.x,s.dir.z)*Rad2Deg);
        if(s.start.y<0){
            w.pos=w.oldPos=s.start;w.state=Walker.State.Swimming;
            w.followY=w.pos.y;w.groundY=Walker.Floor(w.pos);
        }
    }
    public static void Obstacles(){
        var log=new StringBuilder("check,pass,x,y,z,travel,blocks,first,overhead,highest,valid,startX,startZ,sweep,laneBlocks,yaw\n");
        for(int k=0;k<sites.Length;k++){
            var w=new Walker();var s=sites[k];Spawn(w,k);
            bool valid=w.Valid(w.pos);
            var raw=w.TestBarrier(s.dir*5);
            int swept=w.blocks;string hitName=w.barrier;
            w=new Walker();Spawn(w,k);
            string first="";float high=w.pos.y;int laneBlocks=0;
            int overhead=0;
            for(int j=0;j<(s.match==""?340:215);j++){
                w.Drive(s.dir,true,false,false);
                if(w.barrier!=""&&first=="")first=w.barrier;
                high=Max(high,w.pos.y);
                if(s.match==""&&w.pos.z> -3&&w.pos.z<3.5f&&w.barrier!="")laneBlocks++;
                if(w.Wet&&Site.Probe(w.pos,out var top)&&top.point.y>0&&w.groundY< -1)overhead++;
            }
            float travel=Vector3.Dot(w.pos-s.start,s.dir);
            bool pass=valid&&(s.match==""?w.blocks==0&&overhead>100&&travel>9&&high< -1.4f&&w.Wet:
                swept>0&&first.ToLowerInvariant().Contains(s.match.ToLowerInvariant())&&hitName.ToLowerInvariant().Contains(s.match.ToLowerInvariant())&&
                Vector3.Dot(raw-s.start,s.dir)<4.99f&&travel>.05f&&travel<5.5f&&(w.blocks>0||w.wallGrabs>0));
            log.AppendLine($"{s.label},{pass},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{travel:F3},{w.blocks},{first},{overhead},{high:F3},{valid},{s.start.x:F3},{s.start.z:F3},{hitName},{laneBlocks},{Atan2(s.dir.x,s.dir.z)*Rad2Deg}");
        }
        contacts=log.ToString();
    }

    public static string Run(){
        var log=new StringBuilder("check,pass,x,y,z,detail\n");
        var w=new Walker();
        void Check(string label,bool ok,float detail=0)=>log.AppendLine($"{label},{ok},{w.pos.x:F4},{w.pos.y:F4},{w.pos.z:F4},{detail:F4}");
        Check("spawn",w.pos==Site.Landing);
        void Walk(Vector3 d,int ticks,bool jump=false,bool dash=false){
            for(int i=0;i<ticks;i++)w.Drive(d,!w.Hanging,i==0&&jump,i==0&&dash);
        }
        w.Reset(new(-24,0,-22));Walk(Vector3.forward,140);Check("wade",w.pos.y<-.2f);
        w.Reset(new(15,0,-15));Walk(Vector3.right,90);Check("ledge-stop",w.pos.x<17.4f);
        Walk(Vector3.right,44,true);Check("ledge-jump",w.pos.y>1.45f);
        w.Reset(new(28.7f,0,32));Walk(Vector3.back,90,false,true);Check("nave-dash",w.pos.z>31.29f&&w.blocks>0,w.blocks);
        w.Reset(new(-31,0,44));for(int i=0;i<140&&!w.Hanging;i++)Walk(Vector3.forward,1);
        Check("automatic-grip",w.Hanging);
        Walk(Vector3.right,28);Check("shimmy",w.Hanging&&w.pos.x> -30.82f);
        Walk((Vector3.right+.5f*Vector3.forward).normalized,36);
        Check("diagonal-shimmy",w.Hanging&&w.pushTicks==0,w.pushTicks);
        Walk(Vector3.zero,46,true);Check("mantle",w.state==Walker.State.Grounded);
        for(int i=0;i<120&&!w.Hanging;i++)Walk(Vector3.forward,1);
        Walk(Vector3.forward,33);Check("hold-33",w.Hanging);
        Walk(Vector3.forward,1);Check("push-34",w.state==Walker.State.Airborne,w.vertical);
        Walk(Vector3.zero,355);Check("ocean-float",w.state==Walker.State.Swimming,w.deepest);
        w.Reset(new(12,0,3),90);Walk(Vector3.zero,59,false,true);
        Check("dash-range",Mathf.Abs(w.pos.x-16.4f)<.001f,w.pos.x-12);
        w.Drive(Vector3.zero,false,false,true);Check("reject-tick-59",w.dashes==1,w.tick-1);
        w.Drive(Vector3.zero,false,false,true);Check("accept-tick-60",w.dashes==2,w.tick-1);
        w.Reset(new(26,0,13),-90);
        bool rolled=false;
        for(int i=0;i<184;i++){Walk(i<88?Vector3.left:Vector3.zero,1);rolled|=w.state==Walker.State.LandingRoll;}
        Check("roll",rolled,w.lastDrop);
        w.Reset(new(26,0,15),-90);
        for(int i=0;i<90&&!w.Hanging;i++)Walk(Vector3.left,1);
        Walk(Vector3.zero,22);Walk(Vector3.left,1,true);Check("kick",w.vertical>4.19f,w.vertical);
        for(int i=0;i<110&&!w.Hanging;i++)Walk(Vector3.zero,1);
        Check("catch",w.Hanging&&w.airCatches==1,w.pos.x);
        w.Reset(new(26,0,13),-90);
        for(int i=0;i<100&&!w.Hanging;i++)Walk(Vector3.left,1);
        Walk(Vector3.left,34);
        Walk(Vector3.zero,60,false,true);Walk(Vector3.zero,1,false,true);
        Check("single-air-charge",w.state==Walker.State.Airborne&&w.dashes==1,w.dashes);
        w.Reset(new(12,0,3),90);
        w.Drive(Vector3.zero,false,false,false,true);Walk(Vector3.zero,8);
        Walk(Vector3.zero,1,false,true);Check("combo-cancel",w.attack==0&&w.Dashing);
        w.Drive(Vector3.zero,false,false,false,true);Check("dash-strike",w.attack==4);
        w.Reset(new(12,0,3),90);Walk(Vector3.zero,8,true);
        w.Drive(Vector3.zero,false,false,false,true);Check("slam-coil",w.Diving&&w.vertical==0);
        Walk(Vector3.zero,10);Check("slam-speed",w.vertical==-20,w.vertical);
        Walk(Vector3.zero,9);Check("slam-plant",w.Slamming&&w.state==Walker.State.Grounded&&w.ImpactAge<10,w.ImpactAge);
        Walk(Vector3.zero,31);Walk(Vector3.right,1,false,true);Check("slam-cancel",w.Dashing&&!w.Slamming);
        w.Reset(new(12,0,3));Walk(Vector3.zero,15,true);Walk(Vector3.zero,22,true);
        w.Drive(Vector3.zero,false,false,false,true);Check("flip-cancel",w.Diving&&!w.Tucked&&w.flips==1&&Abs(w.slamPitch)>.01f,w.slamPitch);
        Walk(Vector3.zero,82);Check("slam-recovery",!w.Slamming&&w.state==Walker.State.Grounded);
        w.Reset(new(21.28f,0,19.32f),210);
        bool grab=false,crest=false;
        for(int j=0;j<410;j++){
            w.Drive(Crossing.ScreenMove(0,-1),true,j==0||j==32&&!w.OnWall&&!w.Climbing,false);
            grab|=w.OnWall;crest|=w.Climbing;
            if(crest&&w.state==Walker.State.Grounded)break;
        }
        Check("hold-S",grab&&crest&&w.state==Walker.State.Grounded,w.pos.y);
        w.Reset(new(-31,0,44));
        for(int i=0;i<130&&!w.Hanging;i++)Walk(Vector3.forward,1);
        Walk(Vector3.zero,20);Walk(Vector3.back,43);
        Check("mantle-inward",w.state==Walker.State.Grounded&&w.pos.z<46);
        for(int i=0;i<130&&!w.Hanging;i++)Walk(Vector3.forward,1);
        Walk(Vector3.zero,20);Walk(Vector3.forward,1,false,true);
        Check("ledge-q",w.state==Walker.State.Airborne&&w.vertical>4.19f&&w.dashes==1);
        w.Reset(new(12,0,3),90);
        for(int i=0;i<117;i++)w.Drive(Vector3.zero,false,false,false,i==0||i==15||i==44);
        Check("buffered-distance",w.attack==0&&Abs(w.pos.x-14.15f)<.001f,w.pos.x-12);
        w.Reset(new(12,0,3),90);
        w.Drive(Vector3.zero,false,false,false,true);Walk(Vector3.zero,84);
        w.Drive(Vector3.zero,false,false,false,true);Check("chain-on-limit",w.attack==2);
        w.Reset(new(12,0,3),90);
        w.Drive(Vector3.zero,false,false,false,true);Walk(Vector3.zero,85);
        w.Drive(Vector3.zero,false,false,false,true);Check("chain-expired",w.attack==1);
        w.Reset(new(31,0,15));Walk(Vector3.back,340);Check("descending",w.pos.y<3.7f&&w.pos.z<3);
        w.Reset(new(-32,0,-21));Walk(Vector3.forward,1120);Check("west-return",w.pos.z>23,w.blocks);
        w.Reset(new(16,0,1));Walk(Vector3.back,345);Check("south-terrace",w.pos.z< -11,w.blocks);
        bool west=w.Reset(new(-31,0,-24));Walk(Vector3.left,524);Check("west-stack",west&&w.pos.x< -50,w.blocks);
        w.Reset(Site.Landing);Walk(Vector3.back,580);Check("pier-outpost",w.pos.z< -44,w.blocks);
        w.Reset(new(41,0,-13));Walk(Vector3.right,300);Check("east-stack",w.pos.x>52,w.blocks);
        w.Reset(new(16,0,1),120);Walk(Vector3.zero,18,true);
        Walk(Vector3.zero,1,true);Check("double-jump",w.flips==1&&w.airJumpsRemaining==0&&w.vertical==5.4f,w.vertical);
        Walk(Vector3.zero,24,true);Check("half-turn",w.flips==1&&Abs(w.Flip-.5f)<.001f,w.Flip*360);
        Walk(Vector3.zero,24);Check("front-flip",w.Flip==1&&w.flips==1,w.Flip*360);
        Walk(Vector3.zero,54);Check("air-reset",w.airJumpsRemaining==1);
        w.Reset(new(24.78f,0,13),90);
        Walk(Vector3.zero,20,true);Walk(Vector3.right,1,true);
        Check("cliff-priority",w.OnWall&&w.flips==0,w.wallGrabs);
        Walk(Vector3.forward,22);Check("wall-side",w.OnWall&&w.pos.z>13.13f);
        Walk(Vector3.left,1,true);Check("wall-kick",w.state==Walker.State.Airborne&&w.vertical==4.2f&&w.airJumpsRemaining==1);
        w.Drive(Vector3.zero,false,false,false,true);Check("kick-slam",w.Diving);
        foreach(var outward in new[]{Vector3.forward,Vector3.right,Vector3.back,Vector3.left}){
            w.Reset(new(-53,0,-38),180);
            for(int i=0;i<155&&!w.Hanging;i++)Walk(outward,1);
            for(int i=0;i<20;i++)w.Drive(outward,true,false,false);
            bool climbing=w.OnWall;
            for(int i=0;i<230&&w.state!=Walker.State.Grounded;i++)Walk(-outward,1);
            Check("climb-"+(outward.z>0?"N":outward.z<0?"S":outward.x<0?"W":"E"),climbing&&w.state==Walker.State.Grounded,w.pos.y);
        }
        w.Reset(new(-53,0,-38),180);
        for(int i=0;i<150&&!w.Hanging;i++)Walk(Vector3.back,1);
        Walk(Vector3.back,34);Walk(Vector3.zero,366);
        Check("plunge",w.deepest>=2.2f&&w.deepest<=3&&w.state==Walker.State.Swimming,w.deepest);
        Check("buoyancy",Abs(Walker.Water(w.pos)-w.pos.y-.85f)<.108f,Walker.Water(w.pos)-w.pos.y);
        Walk(Vector3.zero,1,true);Check("breach",w.waterHops==1&&w.vertical==5.2f&&w.airJumpsRemaining==1,w.vertical);
        float apex=-5;
        for(int j=0;j<75;j++){Walk(Vector3.zero,1);apex=Max(apex,w.pos.y-Walker.Water(w.pos));}
        Check("clearance",apex>.70f&&apex<.79f,apex);
        Walk(Vector3.zero,141);Check("surface-return",w.state==Walker.State.Swimming&&w.deepest<1.5f,w.deepest);
        for(int i=0;i<470&&w.state!=Walker.State.Grounded;i++)Walk((new Vector3(-53,0,-38)-new Vector3(w.pos.x,0,w.pos.z)).normalized,1);
        Check("stack-ascent",w.state==Walker.State.Grounded&&w.wallGrabs>0,w.wallGrabs);
        Check("ocean-current",Walker.Current(75)==0&&Walker.Current(78)<-3.8f&&Walker.Current(-78)>3.8f,Walker.Current(78));
        w.Reset(new(-53,0,-38),180);
        for(int i=0;i<150&&!w.Hanging;i++)Walk(Vector3.back,1);
        for(int i=0;i<14;i++)w.Drive(w.ledgeNormal,true,false,false);
        Check("hang-down",w.OnWall);
        for(int i=0;i<365&&w.OnWall;i++)Walk(w.ledgeNormal,1);
        Check("down-to-sea",w.state==Walker.State.Swimming);
        w.Reset(new(-24,0,-52),180);
        bool shallow=false;
        for(int i=0;i<245;i++){
            Walk(Vector3.back,1);
            if(w.Wading&&Walker.Depth(w.pos)<=.65f)shallow=true;
        }
        Check("wade-to-swim",shallow&&w.state==Walker.State.Swimming,Walker.Depth(w.pos));
        // The fast swimmer can now travel farther offshore during the same outbound input.
        // Require a real shallow contact and the original dry landmark within three seconds.
        int returnTicks=0;
        bool inboundWade=false;
        while(returnTicks<360&&w.pos.z< -53){
            Walk(Vector3.forward,1);returnTicks++;
            inboundWade|=w.Wading&&Walker.Depth(w.pos)<=.65f;
        }
        Check("swim-to-wade",inboundWade&&w.state==Walker.State.Grounded&&w.pos.z>=-53&&w.wallGrabs==0,returnTicks);
        Walk(Vector3.back,180);
        Walk(Vector3.zero,20,true);Walk(Vector3.zero,18,true);
        Check("breach-flip",w.flips==1&&w.Tucked);
        w.Drive(Vector3.zero,false,false,false,true);Walk(Vector3.zero,290);
        Check("shelf-slam",w.impact==20&&w.deepest<=Walker.Depth(w.pos)+.01f&&w.state==Walker.State.Swimming,w.deepest);
        Walk(Vector3.back,246);
        Walk(Vector3.zero,20,true);
        w.Drive(Vector3.zero,false,false,false,true);Walk(Vector3.zero,320);
        Check("water-slam",w.impact==20&&w.deepest>3&&w.state==Walker.State.Swimming,w.deepest);
        w.Reset(new(-53,0,-38),180);
        for(int i=0;i<116;i++)w.Drive(Vector3.back,false,false,false);
        Walk(Vector3.back,1,true);Walk(Vector3.zero,375);
        Check("cliff-jump",w.state==Walker.State.Swimming&&w.deepest>=2.2f&&w.deepest<=3&&w.impact>12,w.deepest);
        Check("return",w.Reset(Site.Landing)&&w.pos==Site.Landing);
        var route=new Route();
        var history=new StringBuilder();
        while(!route.Done){
            route.Frame(w);
            if(route.age%8==1)history.AppendLine($"{route.index} {route.age} {w.pos:F3} {w.state} {w.barrier} {w.contact:F2}");
            if(route.Failed){
                Check("stalled-"+route.index+"-"+w.state+"-"+w.barrier,false,w.blocks);
                var at=route.stops[route.index++];
                w.Reset(new(at.x,0,at.z));route.age=0;
            }
        }
        journey=history.ToString();Obstacles();
        return log.ToString();
    }
}
