using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// The same upward-facing mesh triangles support the controller and the painted surface.
public static class Site {
    public const int Solid=11,Wall=12,Tread=13,Roof=15,Water=16,Body=17,Cliff=22;
    public static readonly Vector3 Landing=new(-24,0,-22);
    public static bool enforceStoryBounds=false;
    public static void Block(string name,Vector3 p,Vector3 size,float yaw=0,bool storyOnly=false){
        if(storyOnly&&!enforceStoryBounds)return;
        var go=new GameObject(name){layer=Wall};go.transform.SetParent(WorldMap.BuildParent,false);
        go.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
        go.AddComponent<BoxCollider>().size=size;
    }
    public static bool Probe(Vector3 p,out RaycastHit hit){
        return Physics.Raycast(new(p.x,32,p.z),Vector3.down,out hit,37.51f,1<<Tread,QueryTriggerInteraction.Ignore)
            && hit.normal.y>=Cos(35*Deg2Rad);
    }
    public const int Barriers=(1<<Solid)|(1<<Wall)|(1<<Cliff)|(1<<10)|(1<<8);
    static readonly RaycastHit[] surfaces=new RaycastHit[48];
    // Cast from the permitted ceiling, so an overhead triangle in the same
    // mesh cannot hide a lower floor. Never rely on broad-phase result order.
    public static bool ProbeNear(Vector3 p,float refY,float stepUp,out RaycastHit hit,bool includeSlopes=false){
        float ceiling=refY+stepUp+.001f;
        int n=Physics.RaycastNonAlloc(new Vector3(p.x,ceiling,p.z),Vector3.down,surfaces,Max(.01f,ceiling+6),1<<Tread,QueryTriggerInteraction.Ignore);
        hit=default;float best=float.PositiveInfinity;
        for(int i=0;i<n;i++){
            var h=surfaces[i];
            if(h.distance>=best)continue;
            if(h.normal.y<.819152f&&!(includeSlopes&&WorldMap.Current is Valley v&&v.watershed==h.collider))continue;
            best=h.distance;hit=h;
        }
        return best<float.PositiveInfinity;
    }
    public static float Ground(Vector3 p)=>ProbeNear(p,p.y,.21f,out var hit)?hit.point.y:p.y;
}

public partial class Walker {
    public const float dt=1/120f,r=.32f,skin=.02f;
    public Vector3 pos,oldPos,normal,lastSafe,contact,axis=Vector3.right,requested;
    public float yaw=90,oldYaw=90,safeYaw=90,distance,speed,clock,followY;
    public int tick,events,blocks,recoveries;

    public string floor,barrier;
    Collider floorMesh;
    void OnFloor(RaycastHit hit){
        if(hit.collider==floorMesh)return;
        floorMesh=hit.collider;floor=floorMesh.name;
    }
    public class Foot {
        public Vector3 sole,from,target,lockPoint;
        public float bearing,fromYaw,toYaw,elapsed,duration;
        public bool planted=true,released;
    }
    public Foot[] feet={new(),new()};
    public int next;
    public float nextStep=0,maxDrift,maxGap,lastContact=-5;
    public Vector3 dust;
    public int lastFoot=-1;
    public static Vector3 Aim(float a)=> Quaternion.Euler(0,a,0)*Vector3.forward;
    public Walker(){Reset(WorldMap.Current.SpawnPoint,WorldMap.Current.SpawnYaw);}
    readonly RaycastHit[] contacts=new RaycastHit[64];
    static Vector3 Heel(Vector3 p)=>p+Vector3.up*(r+skin+.18f);
    static Vector3 Crown(Vector3 p)=>p+Vector3.up*(1.75f-r-skin);
    public bool Valid(Vector3 p)=>Clear(p,Site.Barriers);
    static bool Clear(Vector3 p,int mask)=>!Physics.CheckCapsule(Heel(p),Crown(p),r+skin-.00025f,mask,QueryTriggerInteraction.Ignore);
    static bool GripClear(Vector3 p)=>Clear(p,Site.Barriers&~(1<<Site.Cliff));
    bool Support(Vector3 v,out RaycastHit h)=>Site.ProbeNear(v,pos.y,.19f,out h,true);
    bool Blocked(Vector3 p,Vector3 dir,float range,out RaycastHit hit){
        int n=Physics.CapsuleCastNonAlloc(Heel(p),Crown(p),r+skin,dir,contacts,range,Site.Barriers,QueryTriggerInteraction.Ignore);
        hit=default;float best=float.PositiveInfinity;
        for(int i=0;i<n;i++){
            var h=contacts[i];
            if(h.normal.y>=.819152f||h.distance>=best||Vector3.Dot(dir,h.normal)>=-.0001f)continue;
            if(h.distance==0&&h.point==Vector3.zero){
                // A sweep starting in the skin can still move away from a wall.
                if(Clear(p+dir*range,1<<h.collider.gameObject.layer))continue;
                if(h.collider.gameObject.layer==Site.Cliff&&Vector3.Dot(dir,ledgeNormal)>.1f&&
                   (Wet||state==State.Airborne)&&Flat(p-ledgePoint).magnitude<1.72f)continue;
                if(Physics.CapsuleCast(Heel(p),Crown(p),r-.012f,dir,out var near,range+.032f,1<<h.collider.gameObject.layer)){
                    if(near.normal.y>=.819152f||Vector3.Dot(dir,near.normal)>=-.0001f)continue;
                    h.normal=near.normal;
                }
            }
            best=h.distance;hit=h;
        }
        return best<float.PositiveInfinity;
    }
    public bool Reset(Vector3 p,float face=90){
        bool ok=Site.Probe(p,out var ground) && Valid(ground.point);
        if(!ok&&ground.collider&&GripClear(ground.point)){
            for(int i=1;i<=12&&!ok;i++){
                var shifted=p-Aim(face)*(.05f*i);
                if(Site.ProbeNear(shifted,ground.point.y,.1f,out var alt)&&Abs(alt.point.y-ground.point.y)<.13f&&Valid(alt.point)){
                    ground=alt;ok=true;
                }
            }
        }
        if(!ok){
            recoveries++;face=safeYaw;
            if(!Site.Probe(lastSafe,out ground)||!Valid(ground.point))
                if(!Site.Probe(WorldMap.Current.SpawnPoint,out ground)||!Valid(ground.point))throw new Exception("No anchor");
        }
        pos=oldPos=lastSafe=ground.point;normal=ground.normal;OnFloor(ground);
        followY=pos.y; yaw=oldYaw=safeYaw=face;axis=Aim(face);distance=clock=speed=0;tick=events=blocks=next=0;
        touchdown=stridePhase=cushion=lunge=0; velocity=burst=Vector3.zero; lift=vertical=lean=0;
        CancelAttack();Enter(State.Grounded);dashStart=flashTick=-1000;groundY=pos.y;
        dashes=readyAt=catchLock=airPause=airCatches=0;airUsed=slamUsed=false;lastDrop=0;
        ResetTraversal();revision++;bank=anticipation=brake=turnLead=0;startTick=brakeTick=turnTick=-100;puffs=0;braking=false;brakeSpeed=0;maxDrift=maxGap=0;nextStep=0;lastContact=-5;lastFoot=-1;
        for(int i=0;i<2;i++){
            var f=feet[i]; f.planted=true; f.released=false; f.bearing=face;
            f.lockPoint=f.sole=Plant(i,pos,face);
        }
        return ok;
    }
    Vector3 Plant(int i,Vector3 center,float angle){
        var v=center+Aim(angle+90)*(i==0?-.115f:.115f);
        if(!Support(v,out var h)||!ValidFoot(v))v=pos;
        if(Abs(Site.Ground(v)-pos.y)>.19f)v=pos;
        v.y=Site.Ground(v);return v;
    }
    bool ValidFoot(Vector3 v)=>!Physics.CheckSphere(v+Vector3.up*.12f,.098f,1<<Site.Wall,QueryTriggerInteraction.Ignore);
    void Swing(int i,Vector3 goal,float angle,float duration){
        var f=feet[i]; f.released=false;f.from=f.sole; f.target=goal; f.elapsed=0; f.planted=false;
        f.fromYaw=f.bearing; f.toYaw=angle; f.duration=duration;next=1-i;
    }
    public float bank,anticipation,brake,turnLead;
    int startTick,brakeTick,turnTick;
    public float stridePhase,cushion,lunge,touchdown;
    public float Arc=>Lerp(-.035f,.030f,.5f-.5f*Cos(stridePhase*2*PI))*Clamp01(speed/1.8f);
    void Gait(float moved){
        distance+=moved;
        bool resting=speed<.05f;
        float run=Clamp01((speed-2.4f)/2.8f);
        float reach=Lerp(.26f,.36f,run)*Clamp01(speed/1.8f);
        float span=Lerp(.52f,.72f,run)*Clamp01(speed/1.8f);
        float period=Clamp(span/Max(speed,.01f),.13f,.27f);
        // A swing target is evaluated in the moving pelvis frame. Only a touchdown locks to world space.
        // On fast starts, drops and landings the other foot can still be in flight at toe-off.
        // Release the actual plant instead of pulling the pelvis down to an abandoned lock.
        for(int i=0;i<2;i++){
            var f=feet[i];var other=feet[1-i];
            var delta=f.sole-pos-Aim(yaw+90)*(i==0?-.096f:.096f);
            float horizontal=new Vector2(delta.x,delta.z).magnitude;
            if(f.planted&&!other.planted&&!other.released&&Vector3.Dot(delta,axis)<0&&
                (horizontal>Lerp(.272f,.36f,run)||delta.y<-.115f&&horizontal>.157f)){
                f.planted=false;f.released=true;f.elapsed=0;
            }
            if(!f.released)continue;
            f.elapsed+=dt;
            float t=Clamp01(f.elapsed*12);
            var trailing=pos-Aim(yaw)*(.27f-.08f*t)+Aim(yaw+90)*(i==0?-.105f:.105f);
            trailing.y=Max(pos.y,Site.Ground(trailing))+.135f*t;
            f.sole=Vector3.MoveTowards(f.sole,trailing,.066f);
            if(other.planted){
                Swing(i,pos,yaw,resting?.105f:period-.006f);
                nextStep=distance+span;
            }
        }
        if(feet[0].planted&&feet[1].planted){
            if(!resting && (distance>=nextStep-.0001f ||
                Vector3.Distance(feet[next].sole,pos)>.34f)){
                if(Vector3.Dot(feet[next].sole-feet[1-next].sole,axis)>.08f)next=1-next;
                Swing(next,pos,yaw,period-.006f);
                nextStep=distance+span;
            }else if(resting){
                nextStep=distance;
                for(int n=0;n<2;n++){
                    int i=(next+n)%2;var goal=Plant(i,pos,yaw);
                    if((goal-feet[i].sole).magnitude>.065f||Abs(DeltaAngle(feet[i].bearing,yaw))>30){
                        Swing(i,goal,yaw,.105f);break;
                    }
                }
            }
        }
        for(int i=0;i<2;i++){
            var f=feet[i];
            if(f.released)continue;
            if(!f.planted){
                f.elapsed+=dt;
                if(speed>2.4f)f.duration=Min(f.duration,period);
                float t=Clamp01(f.elapsed/f.duration);
                stridePhase=t;
                Vector3 ahead=pos+axis*reach;

                if(!Valid(ahead)||!Support(ahead,out _))ahead=pos;
                f.target=Plant(i,ahead,yaw);f.toYaw=yaw;
                // Sweep from behind the hip, folding the shin sharply through passing.
                float blend=SmoothStep(0,1,t);
                var trail=pos-axis*reach+Aim(yaw+90)*(i==0?-.115f:.115f);
                trail.y=f.from.y;
                var start=Vector3.Lerp(f.from,trail,SmoothStep(0,1,t*2)*Clamp01(speed));
                f.sole=Vector3.Lerp(start,f.target,blend);
                Vector3 offset=f.sole-pos;offset.y=0;
                f.sole+=Vector3.ClampMagnitude(offset,.435f)-offset;
                float liftCurve=Sin(PI*t);
                f.sole.y=Max(f.sole.y,Site.Ground(f.sole))+liftCurve*(.094f+.11f*run+Abs(f.target.y-f.from.y)*.25f);
                f.bearing=LerpAngle(f.fromYaw,yaw,blend);
                if(t>=1){
                    touchdown=Vector3.Dot(f.target-pos,axis);
                    f.planted=true;f.lockPoint=f.sole=f.target;
                    events++;lastFoot=i;
                    if(!resting){dust=f.sole;lastContact=clock;}
                }
            }
            if(f.planted){
                maxDrift=Max(maxDrift,Vector3.Distance(f.sole,f.lockPoint));
                maxGap=Max(maxGap,Abs(f.sole.y-Site.Ground(f.sole)));
            }
        }
    }
    public enum State { Grounded,LedgeHang,LedgeClimb,Airborne,LandingRoll,Swimming,Submerged,WallClimb }
    public State state;
    public Vector3 ledgePoint,ledgeNormal,velocity,burst,attackDir;
    Vector3 hangOrigin,climbTarget,rollDir;
    public Action<Walker> onStep;
    public Action<Vector3,int> onDust;
    public int revision,puffs,stateTicks,pushTicks,dashStart,readyAt,dashes,attack,attackAge,chainUntil,combo,buffered,airCatches;
    int catchLock,airPause,flashTick;
    bool airUsed,slamUsed,braking;
    float brakeSpeed,peak;
    public float lift,vertical,lean,groundY,lastDrop;
    public int DashAge=>tick-dashStart;
    public bool Dashing=>DashAge>=0&&DashAge<38;
    public bool BurstPhase=>DashAge>=4&&DashAge<30;
    public bool Hanging=>state==State.LedgeHang;
    public bool Climbing=>state==State.LedgeClimb;
    public float Push=>Clamp01(pushTicks/34f);
    public float Climb=>Climbing?Clamp01(stateTicks/38f):0;
    public float Roll=>state==State.LandingRoll?Clamp01(stateTicks/31f):0;
    public float Skid=>DashAge>=30&&DashAge<48?Sin((DashAge-30)*PI/18):0;
    public float Flash=>Clamp01(1-(tick-flashTick)/10f);
    public int Duration=>attack switch{1=>31,2=>34,3=>50,4=>32,5=>int.MaxValue,_=>1};
    float Phase(float age){
        if(attack==0)return 0;
        // Hold the peak for 35 ms inside the original recovery envelope.
        const float impact=21, pause=.035f*120;
        if(attack==3&&age>impact)
            age=impact+Max(0,age-impact-pause)*(Duration-impact)/(Duration-impact-pause);
        return Clamp01(age/Duration);
    }
    public float ActionPhase=>Phase(attackAge);
    public float Strike=>attack==0?0:Sin(PI*ActionPhase);
    public float Coil=>attack is >=1 and <=4?SmoothStep(0,1,ActionPhase/.245f)*(1-SmoothStep(0,1,(ActionPhase-.65f)/.35f)):0;
    public float Release(float lead=0)=>SmoothStep(0,1,(ActionPhase+lead-.25f)/.17f);
    public float Torque(float lead=0)=>Coil*(attack==2?-1:1)*Lerp(-62,attack==3?31:74,Release(lead));
    public float Hop=>attack==3?.09f*Sin(PI*Clamp01((ActionPhase-.26f)/.29f)):0;
    static float Facing(Vector3 d)=>Atan2(d.x,d.z)*Rad2Deg;
    static Vector3 Flat(Vector3 v){v.y=0;return v;}
    void Enter(State s){
        state=s;stateTicks=pushTicks=0;
        if(s!=State.Airborne){airJumpsRemaining=1;flipStart=-2000;hopped=false;}
        if(s==State.Swimming||s==State.LedgeHang||s==State.WallClimb){airUsed=slamUsed=false;}
    }
    void Burst(Vector3 p,int count){puffs+=count;onDust?.Invoke(p,count);}
    void CancelAttack(){attack=combo=attackAge=chainUntil=buffered=0;}
    void PlaceFeet(){
        nextStep=distance;
        for(int i=0;i<2;i++){
            var f=feet[i];f.planted=true;f.released=false;f.bearing=yaw;
            f.sole=f.lockPoint=Plant(i,pos,yaw);
        }
    }
    public Vector3 TestBarrier(Vector3 delta)=>Sweep(delta);
    Vector3 Sweep(Vector3 delta){
        requested=delta;var candidate=pos;
        for(int pass=0;pass<4&&delta.sqrMagnitude>1e-11f;pass++){
            float len=delta.magnitude;var d=delta/len;
            if(!Blocked(candidate,d,len,out var hit)){
                candidate+=delta;break;
            }
            barrier=hit.collider.name;contact=hit.point;blocks++;
            var travel=d*Max(0,hit.distance-.00006f);candidate+=travel;
            var tangent=Flat(hit.normal).normalized;
            delta=Vector3.ProjectOnPlane(delta-travel,tangent);
            if(Vector3.Dot(delta,requested)<=0)break;
        }
        return candidate;
    }
    // Refine the boundary against the actual support mesh, including curved and irregular shores.
    bool Rim(Vector3 inside,Vector3 outside,float y,out Vector3 lip,out Vector3 outward){
        lip=inside;outward=Flat(outside-inside).normalized;
        if(outward.sqrMagnitude<.5f||!Site.ProbeNear(inside,y,.21f,out var h)||Abs(h.point.y-y)>.21f)return false;
        for(int i=0;i<11;i++){
            var m=(inside+outside)*.5f;
            if(Site.ProbeNear(m,y,.22f,out var top)&&Abs(top.point.y-y)<.22f){inside=m;h=top;}
            else outside=m;
        }
        lip=h.point;
        if(Physics.Raycast(lip+outward*.25f-Vector3.up*.138f,-outward,out var face,.38f,1<<Site.Tread)
            &&Abs(face.normal.y)<.21f&&Vector3.Dot(outward,face.normal)>.1f)
            outward=Flat(face.normal).normalized;
        return GripClear(lip+outward*.39f-Vector3.up*1.05f)&&Valid(lip-outward*.28f);
    }
    bool Catch(Vector3 inside,Vector3 outside,float y,bool air){
        if(!Rim(inside,outside,y,out var lip,out var n))return false;
        if(Site.ProbeNear(lip+n*.32f,y,.18f,out var g)&&y-g.point.y<=.65f)return false;
        ledgePoint=lip;ledgeNormal=n;hangOrigin=pos;velocity=Vector3.zero;
        if(air)airCatches++;
        dashStart=-1000;vertical=0;CancelAttack();Enter(State.LedgeHang);
        peak=y;airPause=0;
        return true;
    }
    void Hang(Vector3 input,bool jump,bool dodge,bool descend){
        float dot=Vector3.Dot(input,ledgeNormal);
        var tangent=Vector3.Cross(Vector3.up,ledgeNormal);
        float side=Vector3.Dot(tangent,input);
        // Bias diagonal input toward the tangent on curved lips. A deliberate
        // outward push, within 40 degrees of the normal, takes priority.
        bool lateral=Abs(side)>.5f&&Abs(dot)<.76604f;
        bool outward=dot>=.76604f;
        if(descend&&outward&&!jump&&!dodge&&ledgePoint.y-Floor(pos)>1.35f){
            if(stateTicks>12){BeginWall(ledgePoint,ledgeNormal);return;}
            dot=0;lateral=outward=false;
        }
        if(stateTicks>=7&&lateral){
            var at=ledgePoint+tangent*(side*1.63f*dt);
            if(Rim(at-ledgeNormal*.15f,at+ledgeNormal*.18f,ledgePoint.y,out var lip,out var n)
                &&Vector3.Dot(n,ledgeNormal)>.58f&&(!Site.ProbeNear(lip+n*.23f,lip.y,.18f,out var floor)||lip.y-floor.point.y>.65f)){
                ledgePoint=lip;ledgeNormal=n;
            }
        }
        pushTicks=outward?pushTicks+1:0;
        float blend=SmoothStep(0,1,stateTicks/13f);
        var target=ledgePoint+ledgeNormal*(.39f+.087f*Push)-Vector3.up*1.05f;
        for(int i=0;i<14&&!Clear(target,1<<Site.Cliff);i++)target+=ledgeNormal*.042f;
        if(Site.ProbeNear(target,target.y,.3f,out var below)&&below.point.y<ledgePoint.y-.65f)
            target.y=Max(target.y,below.point.y+.019f);
        pos=Vector3.Lerp(hangOrigin,target,blend);
        yaw=MoveTowardsAngle(yaw,Facing(-ledgeNormal),16);
        bool kick=(jump&&outward)||(dodge&&tick>=readyAt);
        if(kick||pushTicks>=34){
            if(dodge&&tick>=readyAt){readyAt=tick+60;airUsed=true;dashes++;}
            velocity=ledgeNormal*(kick?4.72f:2.65f);yaw=Facing(ledgeNormal);
            vertical=kick?4.2f:-.55f;catchLock=tick+17;Enter(State.Airborne);
            Burst(ledgePoint,5);return;
        }
        if((jump||dot<-.52f&&!lateral)&&!outward&&Site.ProbeNear(ledgePoint-ledgeNormal*.55f,ledgePoint.y,.2f,out var top)&&
            Abs(top.point.y-ledgePoint.y)<.2f&&Valid(top.point)){
            climbTarget=top.point;hangOrigin=pos;Enter(State.LedgeClimb);
        }
    }
    void ClimbWall(){
        float t=Climb;
        var v=Vector3.Lerp(hangOrigin,climbTarget,SmoothStep(0,1,(t-.4f)/.6f));
        v.y=Lerp(hangOrigin.y,climbTarget.y,SmoothStep(0,1,t/.69f))+.115f*Sin(PI*t);
        pos=v;yaw=Facing(-ledgeNormal);
        if(stateTicks>=38){pos=lastSafe=climbTarget;Enter(State.Grounded);cushion=.49f;airUsed=slamUsed=false;PlaceFeet();}
    }
    void Air(Vector3 input,Vector3 delta){
        var v=Sweep(delta);
        if(airPause>0)airPause--;
        else{vertical-=(hopped&&vertical>0?10.25f:18f)*dt;v.y+=vertical*dt;}
        if(vertical>0&&Physics.SphereCast(pos+Vector3.up*1.42f,.30f,Vector3.up,out var ceiling,Max(0,v.y-pos.y)+.04f,Site.Barriers|(1<<Site.Roof))){
            v.y=pos.y+Max(0,ceiling.distance-.042f);vertical=0;
        }
        peak=Max(peak,v.y);
        var direction=Flat(delta).normalized;
        if(direction.sqrMagnitude<.01f)direction=input.sqrMagnitude>.1f?input.normalized:Aim(yaw);
        if(input.sqrMagnitude>.1f&&vertical<3.55f&&TryWall(input,false))return;
        if(tick>=catchLock&&vertical<3.55f){
            var ahead=v+direction*.79f;
            if(Site.ProbeNear(ahead,v.y,1.5f,out var rim)){
                float dh=rim.point.y-v.y;
                if(dh>=.4f&&dh<=1.5f&&Catch(ahead,pos,rim.point.y,true))return;
            }
        }
        bool ground=Support(v,out var h);
        if(ground&&h.point.y>pos.y+.04f&&h.point.y>v.y+.03f){
            v.x=pos.x;v.z=pos.z;ground=Support(v,out h);
        }
        float sea=Water(v);
        if((!ground||sea-h.point.y>.65f)&&vertical<=0&&v.y<=sea&&(!hopped||tick-breachTick>=18)){
            pos=v;Plunge();return;
        }
        if(ground&&v.y<=h.point.y+.002f&&vertical<=0){
            pos=h.point;groundY=pos.y;vertical=0;OnFloor(h);
            lastDrop=peak-pos.y;airUsed=slamUsed=false;airPause=0;
            Enter(lastDrop>2.8f?State.LandingRoll:State.Grounded);
            if(lastDrop>.06f){cushion=lastDrop>.65f?1:.55f;Burst(pos,lastDrop>2.8f?18:lastDrop>.65f?8:3);}
            if(state==State.LandingRoll){
                rollDir=direction;velocity=Vector3.zero;CancelAttack();dashStart=-1000;
            }
            PlaceFeet();return;
        }
        pos=v;groundY=ground?h.point.y:-1.4f;
    }
    void Ground(Vector3 delta){
        delta=SlopeMotion(delta);
        var candidate=Sweep(delta);
        bool supported=Support(candidate,out var h);
        if((!supported||h.point.y<pos.y-.65f)&&Site.ProbeNear(candidate,pos.y,.56f,out var step)&&step.point.y>pos.y+.18f)return;
        if(!supported||pos.y-h.point.y>.65f){
            if(Catch(pos,candidate,pos.y,false))return;
            if(!Valid(candidate))return;
            Enter(State.Airborne);peak=pos.y;vertical=0;Air(axis,delta);return;
        }
        if(h.point.y-pos.y>.18f||!Valid(h.point)){
            // Resolve tangential movement along a high riser.
            var alt=new Vector3(candidate.x,pos.y,pos.z);
            if(!Support(alt,out h)||Abs(h.point.y-pos.y)>.18f||!Valid(h.point)){
                alt=new Vector3(pos.x,pos.y,candidate.z);
                if(!Support(alt,out h)||Abs(h.point.y-pos.y)>.18f||!Valid(h.point))return;
            }
        }
        if(pos.y-h.point.y>.18f){
            peak=pos.y;vertical=0;Enter(State.Airborne);Air(axis,delta);return;
        }
        if(Water(candidate)-h.point.y>.65f){
            // The bed slopes away under a wading foot. Start floating without a ballistic entry.
            pos=candidate;vertical=waterV=0;peak=pos.y;groundY=h.point.y;
            impact=entryDrop=0;deepest=Water(pos)-pos.y;exitLock=tick;
            waterEntry=-2000;CancelAttack();dashStart=-1000;
            Enter(State.Swimming);return;
        }
        if(h.point.y<pos.y-.07f)cushion=Max(.21f,cushion);
        pos=h.point;groundY=pos.y;OnFloor(h);normal=h.normal;
        if(tick%5==0){
            bool safe=true;
            for(int i=0;i<4;i++){
                var p=pos+Aim(i*90)*.62f;
                if(!Support(p,out var at)||Abs(at.point.y-pos.y)>.49f){safe=false;break;}
            }
            if(safe){lastSafe=pos;safeYaw=yaw;}
        }
    }
    void BeginAttack(int hit,Vector3 input){
        // Capture the outgoing flip before attack 5 changes the pose evaluator.
        if(hit==5)slamPitch=Io.Pitch(this);
        attack=hit;attackAge=buffered=0;
        attackDir=hit==4?burst:input.sqrMagnitude>.01f?input.normalized:Aim(yaw);
        yaw=Facing(attackDir);
        if(hit==5){
            flipStart=-2000;hopped=false;
            velocity=Vector3.zero;vertical=0;airPause=0;dashStart=-1000;slamUsed=true;
        }
        if(hit==4)dashStart=-1000;
        if(hit<=3){combo=hit%3;chainUntil=tick+Duration+54;}
        else combo=0;
    }
    public int slamTick=-2000,breachTick=-2000;
    public float slamPitch;
    public Vector3 slamCenter,breachPoint;
    public bool Slamming=>attack==5;
    public bool Diving=>Slamming&&state==State.Airborne;
    public int ImpactAge=>tick-slamTick;
    public float DrawNeedle=>Diving?SmoothStep(0,1,attackAge/9f):Slamming?1-SmoothStep(0,1,(ImpactAge-36)/22f):0;
    public float PiercePose=>Slamming&&!Diving?1-SmoothStep(0,1,(ImpactAge-36)/22f):0;
    public static Vector3 PinOffset(float yaw)=>Aim(yaw)*.383f+Aim(yaw+90)*.177f;
    void Dive(){
        if(attackAge<10){
            if(attackAge<=5)pos.y+=.013f;
            return;
        }
        vertical=attackAge==10?-20:-22;pos.y+=vertical*dt;
        float sea=Water(pos);
        bool ground=Site.ProbeNear(pos,pos.y,.20f,out var hit,true);
        groundY=ground?hit.point.y:sea;
        if(!ground||sea-groundY>.65f){
            if(pos.y<=sea){vertical=Max(-20,vertical);Plunge();}
            return;
        }
        if(pos.y>groundY+.002f)return;
        pos=hit.point;normal=hit.normal;OnFloor(hit);
        vertical=0;lastDrop=peak-pos.y;slamTick=tick;
        slamCenter=pos+PinOffset(yaw);
        if(Support(slamCenter,out var at)&&Abs(at.point.y-pos.y)<.17f)slamCenter=at.point;
        Enter(State.Grounded);airUsed=slamUsed=false;
        PlaceFeet();Burst(slamCenter,12);
    }
    void Play(Vector3 input,bool sprint,bool jump,bool dodge,bool strike){
        if(Slamming){
            attackAge++;
            if(Diving){Dive();return;}
            if(ImpactAge<36||ImpactAge<58&&!(dodge&&tick>=readyAt)&&input.sqrMagnitude<.01f)return;
            CancelAttack();
        }
        if(attack!=0){
            attackAge++;
            if(attackAge>=Duration){
                attack=0;
                if(buffered>0&&state==State.Grounded)BeginAttack(combo+1,input);
                buffered=0;
            }
        }
        if(jump&&attack is >=1 and <=4)CancelAttack();
        if(jump&&!Dashing&&attack==0&&input.sqrMagnitude>.1f&&TryWall(input,true))return;
        if(jump&&state==State.Airborne&&airJumpsRemaining>0&&!Dashing&&attack==0){
            FlipJump(input);return;
        }
        if(jump&&state==State.Grounded&&!Dashing&&attack==0){
            peak=pos.y;vertical=4.2f;Enter(State.Airborne);airUsed=slamUsed=false;
        }
        if(dodge&&tick>=readyAt&&(state==State.Grounded||!airUsed)){
            CancelAttack();dashOrigin=pos;dashStart=tick;readyAt=tick+60;dashes++;
            burst=input.sqrMagnitude>.01f?input.normalized:Aim(yaw);
            yaw=Facing(burst);velocity=Vector3.zero;
            if(state==State.Airborne){airUsed=true;airPause=0;}
        }
        if(strike){
            if(state==State.Airborne&&!slamUsed){BeginAttack(5,input);return;}
            if(DashAge<=42&&attack!=4)BeginAttack(4,input);
            else if(attack!=0){if(attack<=2){if(ActionPhase>=.59f)BeginAttack(combo+1,input);else buffered=1;}}
            else BeginAttack(tick<=chainUntil?combo+1:1,input);
        }
        bool release=input.sqrMagnitude<.01f;
        float limit=(sprint?5.2f:2.4f)*(Wading?.88f:1);
        if(state==State.Grounded&&attack==0&&!Dashing){
            if(release&&!braking&&velocity.magnitude>1.95f){brakeTick=tick;Burst(pos,7);}
            if(!release&&braking&&velocity.magnitude<.4f)startTick=tick;
            if(!release&&velocity.magnitude>1.6f&&Vector3.Dot(input,velocity.normalized)<-.75f&&tick-turnTick>33){
                turnTick=brakeTick=tick;Burst(pos,6);
            }
            if(tick-turnTick<25&&!release)turnLead=Clamp(DeltaAngle(yaw,Facing(input)),-65,65)*Sin(PI*(tick-turnTick)/25f);
            else turnLead=MoveTowards(turnLead,0,6);
        }else turnLead=0;
        braking=release;if(!release)brakeSpeed=limit;
        Vector3 delta;
        if(Dashing){
            // Integrate overlap of each 120 Hz interval with the authored 30/220/60 ms envelope.
            float t=DashAge*dt;
            delta=burst*(DashCurve(t+dt)-DashCurve(t));
            if(DashAge==3||DashAge==30)Burst(pos,8);
        }else if(attack>0){
            float span=attack switch{1=>.45f,2=>.55f,3=>1.15f,4=>1.68f,_=>0};
            float Step(float t)=>SmoothStep(0,1,(t-.235f)/.195f);
            delta=attackDir*(span*(Step(Phase(attackAge+1f))-Step(ActionPhase)));
            velocity=Vector3.zero;
        }else{
            float accel=state==State.Airborne?9.5f:release?Max(brakeSpeed,velocity.magnitude)/.16f:limit/.12f;
            if(state!=State.Airborne||!release)velocity=Vector3.MoveTowards(velocity,input*limit,dt*accel);
            delta=velocity*dt;
            if(velocity.sqrMagnitude>.01f)yaw=MoveTowardsAngle(yaw,Facing(velocity),880*dt);
        }
        if(state==State.Airborne)Air(input,delta);else Ground(delta);
        if(barrier!=""&&state==State.Grounded)velocity=Vector3.zero;
    }
    void Feet(){
        var step=Flat(pos-oldPos);speed=step.magnitude/dt;
        if(speed>.05f)axis=step.normalized;
        float yawRate=DeltaAngle(oldYaw,yaw)/dt;
        bank=MoveTowards(bank,state==State.Grounded&&!Dashing&&attack==0?-Clamp(yawRate*.064f,-13,13)*InverseLerp(1.7f,4.8f,speed):0,dt*145);
        anticipation=Sin(Clamp01((tick-startTick)/16f)*PI);
        brake=Max(Skid,Sin(Clamp01((tick-brakeTick)/26f)*PI));
        lift=state==State.Airborne?Max(0,pos.y-groundY):0;
        followY=Lerp(followY,state==State.Airborne?pos.y-Min(.4f,lift):pos.y,.105f);
        lunge=MoveTowards(lunge,BurstPhase?1:0,dt*(BurstPhase?29:18));
        lean=MoveTowards(lean,state==State.Grounded&&attack==0?Lerp(0,24,InverseLerp(1.8f,5.2f,speed)):0,180*dt);
        if(state!=State.Grounded||Dashing||attack!=0){
            for(int i=0;i<2;i++){
                var f=feet[i];f.planted=f.released=false;f.bearing=yaw;
                float side=(2*i-1)*.109f;
                float y=i==0?.225f:.14f,z=i==0?.16f:-.22f;
                if(OnWall){float phase=handPhase+i*PI;y=.183f+.144f*Sin(phase);z=.32f-.108f*Max(0,Cos(phase));}
                if(Wet){y=.148f+.108f*Sin(stroke*2+i*PI);z=-.16f-.26f*swimRate+.112f*Sin(stroke+i*PI);}
                if(Hanging){y=.012f;z=-.08f+.051f*Sin(clock*3+i*PI);}
                if(Climbing){y=(i==0?.38f:.15f)*Sin(PI*Climb);z=i==0?.25f:-.21f;}
                if(Dashing){y=i==0?.25f:.065f;z=i==0?.124f:-.383f;}
                if(attack!=0&&state==State.Grounded){
                    float forward=(i==0?1:-1)*(attack==2?-1:1);
                    z=forward*(.12f+.135f*Coil);y=Max(0,forward)*.06f*Sin(PI*Release());
                }
                if(state==State.Airborne&&!Dashing&&!Slamming){
                    float launch=InverseLerp(0,4.2f,vertical);
                    y=Lerp(i==0?.16f:.21f,i==0?.31f:.045f,launch);
                    z=Lerp(i==0?.22f:-.24f,i==0?.23f:-.32f,launch);
                }
                if(Diving){z=-.17f-.105f*i;y=.20f+.105f*i;}
                if(PiercePose>0){side*=1+.69f*PiercePose;z=i==0?.23f:-.28f;y=i==0?0:.046f;}
                if(state==State.LandingRoll){y=.29f;z=i==0?.22f:.13f;}
                f.sole=pos+Vector3.up*y+Aim(yaw+90)*side+Aim(yaw)*z;
            }
        }else{
            if(!feet[0].planted&&!feet[1].planted&&!feet[0].released&&!feet[1].released)PlaceFeet();
            int previous=events;
            Gait(step.magnitude);
            if(events!=previous&&speed>1.65f)Burst(dust,speed>3?3:2);
        }
        onStep?.Invoke(this);
    }
    public void Drive(Vector3 input,bool sprint,bool jump,bool dodge,bool strike=false){
        oldPos=pos;oldYaw=yaw;barrier="";tick++;stateTicks++;clock=tick*dt;
        if(readyAt==tick)flashTick=tick;
        cushion=MoveTowards(cushion,0,dt*6);
        switch(state){
            case State.LedgeHang:Hang(input,jump,dodge,sprint);break;
            case State.LedgeClimb:ClimbWall();break;
            case State.LandingRoll:
                Ground(rollDir*(4.18f*dt*(1-Roll*.7f)));
                if(state==State.LandingRoll&&stateTicks>=31){Enter(State.Grounded);PlaceFeet();}
                break;
            case State.WallClimb:Wall(input,jump,dodge);break;
            case State.Submerged:case State.Swimming:Swim(input,sprint,jump);break;
            default:Play(input,sprint,jump,dodge,strike);break;
        }
        RespectWatershed();
        Feet();
    }
}