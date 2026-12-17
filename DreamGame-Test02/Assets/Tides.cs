using UnityEngine;
using static UnityEngine.Mathf;

// Heights are in world metres. The waterline follows the same shoreline equations as Valley.
public partial class Walker {
    public int airJumpsRemaining,flipStart,waterEntry,flips,wallGrabs,waterHops;
    public float impact,entryDrop,deepest,stroke,handPhase,swimRate;
    public Vector3 splashPoint,dashOrigin;
    float waterV,climbPhase;
    int exitLock;
    bool hopped;
    public bool OnWall=>state==State.WallClimb;
    public bool Wet=>state==State.Swimming||state==State.Submerged;
    public bool Wading=>state==State.Grounded&&pos.y<Water(pos)-.01f;
    public float Flip=>Clamp01((tick-flipStart)/48f);
    public bool Tucked=>tick>=flipStart&&tick<flipStart+48;
    public float DashTravel=>Flat(pos-dashOrigin).magnitude;
    // One polygon for both the spring surface and controller. Inset where roads cross the old lip.
    static readonly Vector3[] shore=BuildShore();
    static Vector3[] BuildShore(){
        var result=new Vector3[112];
        for(int i=0;i<112;i++){
            float t=i*2*PI/112;
            float r=1+.065f*(.56f*Sin(t*5-25)+.29f*Sin(t*9-21)+.15f*Cos(t*13));
            var v=new Vector3(17.1f*Sin(t),0,15.3f*Cos(t))*r;
            float cut=1.03f+3.49f*Pow(Max(0,Cos(t-.78f)),6)+2.85f*Pow(Max(0,Cos(t+.54f)),8);
            result[i]=new Vector3(-25,-.065f,-21)+v-v.normalized*cut;
        }
        return result;
    }
    public static Vector3 SpringEdge(int j)=>shore[j%112];
    public static float Water(Vector3 p)=>WorldMap.Current.WaterLevel(p);
    public static float ShoalsWater(Vector3 p){
        float x=p.x+25,z=p.z+21;
        if(Abs(x)>18||Abs(z)>16)return -1.4f;
        int j=FloorToInt(Repeat(Atan2(x/17.1f,z/15.3f)*56/PI,112));
        var a=SpringEdge(j);var b=SpringEdge(j+1);
        return Vector3.Cross(b-a,p-a).y>=0?-.065f:-1.4f;
    }
    public static float Floor(Vector3 p){
        float bed=Site.ProbeNear(p,Max(p.y,Water(p)),.19f,out var h,true)?h.point.y:-5.5f;
        if(Valley.Bed(p,out var terrain))bed=Max(bed,terrain.point.y);
        return bed;
    }
    public static float Depth(Vector3 p)=>Water(p)-Floor(p);
    public static float DashCurve(float t){
        float u=Clamp01((t-.03f)/.22f);
        return 4.4f*(1.15f*u-.15f*u*u);
    }
    void ResetTraversal(){
        slamTick=breachTick=flipStart=waterEntry=-2000;exitLock=0;
        impact=entryDrop=deepest=stroke=swimRate=handPhase=waterV=climbPhase=0;
        airJumpsRemaining=1;flips=wallGrabs=waterHops=0;hopped=false;
    }
    void FlipJump(Vector3 input){
        vertical=5.4f;airJumpsRemaining=0;flipStart=tick;flips++;
        dashStart=-1000;CancelAttack();airPause=0;
        if(input.sqrMagnitude>.1f){velocity=input.normalized*Max(2.4f,velocity.magnitude);yaw=Facing(input);}
        flipPoint=pos;hopped=false;
    }
    public Vector3 flipPoint;
    // Sample the near edge of the actual support mesh, not a plane attached to the camera.
    bool TryWall(Vector3 dir,bool contact){
        if(tick<catchLock||dir.sqrMagnitude<.1f)return false;
        dir=dir.normalized;
        var ahead=pos+dir*.55f;
        // A climb requires an actual exposed face. Open spans cannot attract swimmers.
        bool face=Physics.Raycast(pos+Vector3.up*.56f,dir,out var wall,1.08f,1<<Site.Cliff);
        if(Wet&&!face)return false;
        if(face)ahead=pos+dir*Max(.55f,wall.distance+.95f);
        if(!Site.ProbeNear(ahead,pos.y,face?12:1.52f,out var h))return false;
        if(!face&&h.point.y-pos.y>1.5f)return false;
        float dy=h.point.y-pos.y;
        float rise=h.point.y-Floor(pos);
        if(dy<.10f||rise<.65f||!Wet&&rise<=1f&&dy>.45f)return false;
        if(Wet&&h.point.y<=Water(pos)+.18f)return false;
        if(!Rim(ahead,pos,h.point.y,out var lip,out var n)||Vector3.Dot(n,dir)>-.32f)return false;
        if(dy<=.45f || dy<=1.5f&&!contact && !Wet){
            if(!Catch(ahead,pos,h.point.y,true))return false;
            if(dy<=.45f)StartMantle();
            return true;
        }
        if(!contact&&dy<1.5f)return false;
        BeginWall(lip,n);return true;
    }
    void StartMantle(){
        var safe=ledgePoint-ledgeNormal*.56f;
        if(Site.ProbeNear(safe,ledgePoint.y,.21f,out var top)&&Abs(top.point.y-ledgePoint.y)<.21f&&Valid(top.point)){
            climbTarget=top.point;hangOrigin=pos;Enter(State.LedgeClimb);
        }
    }
    void BeginWall(Vector3 lip,Vector3 n){
        ledgeNormal=n;ledgePoint=lip;hangOrigin=pos;
        velocity=Vector3.zero;vertical=airPause=0;dashStart=-1000;
        climbPhase=handPhase=0;wallGrabs++;CancelAttack();Enter(State.WallClimb);
    }
    void Wall(Vector3 input,bool jump,bool dodge){
        float up=-Vector3.Dot(input,ledgeNormal);
        var tangent=Vector3.Cross(Vector3.up,ledgeNormal);
        float side=Vector3.Dot(input,tangent);
        if(jump||(dodge&&tick>=readyAt)){
            if(dodge&&tick>=readyAt){readyAt=tick+60;airUsed=true;dashes++;}
            peak=pos.y;velocity=ledgeNormal*4.72f;vertical=4.2f;catchLock=tick+25;
            yaw=Facing(ledgeNormal);Enter(State.Airborne);Burst(pos,5);return;
        }
        // Keep camera axes intact. Suppress only the minor component near a cardinal hold.
        if(Abs(up)<=.35f||Abs(side)>.84f)up=0;
        if(Abs(side)<=.35f||Abs(up)>.84f)side=0;
        if(Abs(side)>.02f){
            var at=ledgePoint+tangent*(side*1.55f*dt);
            if(Rim(at-ledgeNormal*.19f,at+ledgeNormal*.19f,ledgePoint.y,out var lip,out var n)
               &&Vector3.Dot(n,ledgeNormal)>.37f&&GripClear(lip+n*.376f+Vector3.up*(pos.y-lip.y))){
                ledgePoint=lip;ledgeNormal=n;
            }
        }
        float climb=up*dt*1.9f;
        // Follow the exposed batter at the climber's hips. Keep the original
        // grip and mantle targets where the sculpt meets the walkable crest.
        // Measure displacement from the old grip line along the prevailing
        // approach axis. A change of facet angle must not undo a lateral step.
        var anchor=ledgePoint+ledgeNormal*.37f;
        Vector3 outAxis=ledgeNormal;
        if(Abs(outAxis.x)>.9f)outAxis=Vector3.right*Sign(outAxis.x);
        else if(Abs(outAxis.z)>.9f)outAxis=Vector3.forward*Sign(outAxis.z);
        var probe=anchor+outAxis*1.35f;
        probe.y=pos.y+.49f;
        if(Physics.Raycast(probe,-outAxis,out var ledgeFace,1.74f,1<<Site.Cliff))
            anchor+=outAxis*Clamp(1.72f-ledgeFace.distance,0,1.14f);
        anchor.y=pos.y+climb;
        if(!GripClear(anchor))return;
        float y=anchor.y;
        pos=Vector3.Lerp(hangOrigin,anchor,SmoothStep(0,1,stateTicks/12f));pos.y=y;
        yaw=MoveTowardsAngle(yaw,Facing(-ledgeNormal),16);
        float old=climbPhase;
        climbPhase+=Abs(climb)+Abs(side)*dt*1.45f;
        handPhase=climbPhase*PI/.42f;
        if(FloorToInt(old/.42f)!=FloorToInt(climbPhase/.42f))Burst(pos-ledgeNormal*.23f+Vector3.up*.36f,2);
        if(up>0&&ledgePoint.y-pos.y<=.45f){StartMantle();return;}
        if(up>=0)return;
        float water=Water(pos),bed=Floor(pos);
        if(water-bed>.65f&&pos.y<=water-.80f){
            Enter(State.Swimming);exitLock=tick+27;waterV=0;
        }else if(pos.y<=bed+.025f){
            pos.y=groundY=bed;Enter(State.Grounded);PlaceFeet();catchLock=tick+14;
        }
    }
    void Plunge(){
        impact=Max(0,-vertical);waterV=vertical;
        waterEntry=tick;deepest=0;
        entryDrop=Max(0,peak-Water(pos));
        splashPoint=pos;splashPoint.y=Water(pos);
        CancelAttack();dashStart=-1000;airPause=0;
        velocity*=.62f;exitLock=tick+22;
        Enter(State.Submerged);Burst(splashPoint,Clamp(RoundToInt(impact*1.75f),3,29));
    }
    public static float Current(float coord)=>-Sign(coord)*5.2f*SmoothStep(0,1,(Abs(coord)-75.9f)/2.1f);
    void Swim(Vector3 input,bool fast,bool jump){
        float top=Water(pos);
        if(tick>=exitLock&&(state==State.Swimming||jump)&&TryWall(input.sqrMagnitude>.1f?input:jump?Aim(yaw):Vector3.zero,true))return;
        if(jump&&state==State.Swimming){
            // A short buoyancy assist on ascent gives 1.30 m rise from the lifted launch root.
            pos.y=Max(pos.y,top-.55f);vertical=5.2f;peak=pos.y;hopped=true;waterHops++;
            breachTick=tick;breachPoint=pos;breachPoint.y=top+.048f;
            airJumpsRemaining=1;airUsed=slamUsed=false;airPause=0;
            Enter(State.Airborne);Burst(breachPoint,9);return;
        }
        var current=new Vector3(Current(pos.x),0,Current(pos.z));
        var target=input*(fast?3.8f:2.4f)*(state==State.Submerged?.43f:1);
        velocity=Vector3.MoveTowards(velocity,target+current,dt*12);
        if(input.sqrMagnitude>.04f)yaw=MoveTowardsAngle(yaw,Facing(input),520*dt);
        var candidate=Sweep(velocity*dt);
        float bed=Floor(candidate);
        if(Water(candidate)-bed<=.65f){
            if(bed<=top+.18f&&bed-pos.y<1.16f&&Valid(new(candidate.x,bed,candidate.z))){
                // Rise out along the bank before handing the grounded gait its first contact.
                pos.y=MoveTowards(pos.y,bed,dt*4.1f);
                if(Abs(pos.y-bed)<.015f){
                    pos=candidate;pos.y=groundY=bed;vertical=0;
                    Enter(State.Grounded);PlaceFeet();Burst(pos,4);
                }
                return;
            }
            velocity=Vector3.zero;bed=Floor(pos);
        }else {pos=candidate;top=Water(pos);}
        swimRate=Clamp01(velocity.magnitude/3.8f);stroke+=dt*(3.3f+swimRate*6.8f);
        float wave=.033f*Sin(clock*3.4f+pos.z*.7f);
        float immersion=Clamp01((top+wave-(pos.y+.11f))/1.15f);
        float quad=Lerp(.72f,.30f,InverseLerp(5,11,impact))-.045f*InverseLerp(14,20,impact);
        float linear=waterV< -2?1.24f:4.15f;
        float acceleration=28*immersion-18-quad*waterV*Abs(waterV)-linear*waterV;
        waterV+=acceleration*dt;
        pos.y=Max(bed,pos.y+waterV*dt);
        if(pos.y<=bed+.001f)waterV=Max(0,waterV);
        deepest=Max(deepest,top-pos.y);vertical=waterV;groundY=bed;
        if(state==State.Submerged&&waterV>=0&&top-pos.y<1.09f)Enter(State.Swimming);
    }
}
