using UnityEngine;
using static UnityEngine.Mathf;

public partial class Io {
    int weaponPivot;
    readonly int[] arms=new int[2],elbows=new int[2];
    Vector3 eyePoint;
    Silk silk;
    static readonly Vector3 Handle=new(.363f,1.0904f,-.39f);
    static readonly Vector3 Shaft=new Vector3(-.806f,-.592f,0).normalized;
    void BuildArms(){
        weaponPivot=Joint("weaponPivot | silver spindle",Handle.x,Handle.y,Handle.z,spine);
        for(int i=0;i<2;i++){
            float x=(i*2-1)*.143f;
            arms[i]=Joint("Shoulder "+i,x,.928f,0,spine);
            elbows[i]=Joint("Elbow "+i,x,.578f,0,arms[i]);
            Sweep(arms[i],night,night,(new(x,.928f,0),.061f),(new(x,.578f,0),.054f));
            Sweep(elbows[i],night,night,(new(x,.578f,0),.057f),(new(x,.265f,0),.053f));
            Sweep(elbows[i],ivory,silver,(new(x,.294f,0),.061f),(new(x,.214f,0),.063f));
        }
    }
    void Hand(int i,Vector3 goal,Vector3 pole){
        var a=bones[arms[i]];var b=bones[elbows[i]];
        var offset=goal-a.position;
        var dir=offset.sqrMagnitude<1e-9f?Vector3.down:offset.normalized;
        float d=Clamp(offset.magnitude,.012f,.98f*.70f-.000025f);
        var bend=Vector3.ProjectOnPlane(pole,dir).normalized;
        if(bend.sqrMagnitude<.5f)bend=Vector3.ProjectOnPlane(root.right,dir).normalized;
        var elbow=a.position+dir*(d*.5f)+bend*Sqrt(.35f*.35f-.25f*d*d);
        a.rotation=Quaternion.FromToRotation(Vector3.down,elbow-a.position);
        b.rotation=Quaternion.FromToRotation(Vector3.down,a.position+dir*d-elbow);
        Vector3 wrist=b.TransformPoint(Vector3.down*.35f);
        maxBone=Max(maxBone,Max(Abs(Vector3.Distance(a.position,b.position)-.35f),
                                Abs(Vector3.Distance(b.position,wrist)-.35f)));
        armReach=Max(armReach,Vector3.Distance(a.position,wrist)/.70f);
    }
    public float armReach,needleDown,needleOffset;
    void Gesture(Walker w){
        armReach=0;
        float t=w.ActionPhase;
        float grip=w.attack==0?0:SmoothStep(0,1,t*6)*SmoothStep(0,1,(1-t)*4);
        if(w.attack==4)grip=SmoothStep(0,1,(1-t)*4);
        if(w.Dashing)grip=SmoothStep(0,1,w.DashAge*.25f)*SmoothStep(0,1,(38-w.DashAge)*.111f);
        float whip=w.Release(-.012f);
        float signCut=w.attack==2?-1:1;
        float azimuth=w.Coil>0?signCut*Lerp(-65,w.attack==3?0:115,whip):0;
        float elevation=w.Coil>0?Lerp(w.attack==2?-19:34,w.attack==2?38:w.attack==3?0:-14,whip):0;
        float flick=w.attack==0?0:Sin(Clamp01((t-.71f)/.29f)*PI);
        var localDir=Quaternion.Euler(-elevation-65*flick,azimuth,0)*Vector3.forward;
        var dir=root.TransformDirection(localDir);
        var pivot=bones[weaponPivot];
        var back=bones[spine].TransformPoint(Handle-Vector3.up*.641f);
        var carry=bones[spine].rotation;
        if(w.state==Walker.State.Airborne&&w.attack==0){
            carry*=Quaternion.Euler(-25*Clamp01(-w.vertical/6),0,0);
        }
        var hand=root.TransformPoint(new Vector3(.23f,.823f,.29f)+localDir*.227f);
        if(w.attack is >=1 and <=4){
            var guard=root.TransformPoint(new Vector3(.28f*signCut,1.025f,-.37f));
            var extension=bones[arms[1]].position+root.TransformDirection(localDir)*.676f;
            hand=Vector3.Lerp(guard,extension,whip);
            hand=Vector3.Lerp(hand,back,flick*.85f);
        }
        var held=Quaternion.FromToRotation(root.rotation*Shaft,dir)*root.rotation;
        if(w.Slamming){
            grip=w.DrawNeedle;
            var tip=w.Diving?w.pos+Walker.PinOffset(w.yaw):w.slamCenter;
            // The bind point is 1.58 m from the tip. Sink the taper below the planted hand.
            hand=tip+Vector3.up*(w.Diving?.69f+.39f*(1-w.DrawNeedle):.515f+.065f*Sin(PI*Clamp01(w.ImpactAge/9f))+.47f*Pow(1-w.PiercePose,2));
            held=Quaternion.FromToRotation(root.rotation*Shaft,Vector3.down)*root.rotation;
        }
        if(w.attack is >=1 and <=4){
            var shoulder=bones[arms[1]].position;
            hand=shoulder+Vector3.ClampMagnitude(hand-shoulder,.68f);
        }
        pivot.SetPositionAndRotation(Vector3.Lerp(back,hand,grip),Quaternion.Slerp(carry,held,grip));
        needleDown=Vector3.Dot(pivot.rotation*Shaft,Vector3.down);
        needleOffset=w.Slamming&&!w.Diving?Vector3.ProjectOnPlane(pivot.position-w.slamCenter,Vector3.up).magnitude:0;
        eyePoint=pivot.position-pivot.rotation*Shaft*.405f;
        for(int i=0;i<2;i++){
            int sign=i*2-1;
            float stride=armStride*sign;
            float sprint=InverseLerp(2.4f,5.2f,w.speed)*motion;
            var reach=new Vector3(sign*(.184f+.021f*Abs(stride)),
                -.195f+.115f*Abs(stride)+.09f*stride+.012f*breath,.08f+(.36f+.14f*sprint)*stride);
            if(i==1)reach=Vector3.Lerp(reach,new(.20f,.035f+.04f*stride,-.35f+.055f*stride),sprint);
            var rest=bones[spine].TransformPoint(reach);
            float airborne=w.state==Walker.State.Airborne&&!w.Dashing?1:0;
            if(airborne>0){
                float drive=InverseLerp(.1f,4.2f,w.vertical);
                rest=root.TransformPoint(new(sign*Lerp(.32f,.21f,drive),.81f+sign*.27f*drive,sign*(.32f+.13f*drive)));
                if(w.Tucked){
                    float tuck=SmoothStep(0,1,(Sin(PI*w.Flip)-.27f)*1.72f);
                    rest=root.TransformPoint(Vector3.Lerp(new(sign*.29f,1.04f,.032f),new(sign*.17f,.51f,.31f),tuck));
                }
            }
            if(w.Roll>0)rest=root.TransformPoint(new(sign*.23f,.65f,.34f));
            if(w.brake>0)rest=Vector3.Lerp(rest,root.TransformPoint(new(sign*.205f,.64f,-sign*.31f)),w.brake);
            if(w.Dashing&&w.DashAge<4)rest=root.TransformPoint(new(sign*.265f,.48f,-.35f*sign));
            var goal=rest;
            if(w.Slamming){
                var brace=w.Diving?hand+Vector3.up*.14f:w.pos+root.forward*.31f-root.right*.27f+Vector3.up*.067f;
                goal=Vector3.Lerp(rest,i==1?hand:brace,grip);
            }else if(w.OnWall){
                float a=w.handPhase+(1-i)*PI;
                goal=root.TransformPoint(new Vector3(sign*.238f,1.162f+.235f*Sin(a),.369f-.149f*Max(0,Cos(a))));
            }else if(w.Wet){
                float a=w.stroke+i*PI;
                var scull=new Vector3(sign*(.382f+.12f*Sin(a)),.827f+.096f*Cos(a),.244f*Cos(a));
                var crawl=new Vector3(sign*.306f,.952f+.356f*Sin(a),.32f+.388f*Cos(a));
                goal=root.TransformPoint(Vector3.Lerp(scull,crawl,w.swimRate));
            }else if(w.Hanging||w.Climbing){
                var along=Vector3.Cross(Vector3.up,-w.ledgeNormal);
                var hook=w.ledgePoint-w.ledgeNormal*.057f+along*(sign*.231f)+Vector3.up*.057f;
                float grasp=w.Hanging?SmoothStep(0,1,w.stateTicks/8f):1-SmoothStep(0,1,(w.Climb-.42f)*2);
                goal=Vector3.Lerp(rest,hook,grasp);
            }else if(i==1)goal=Vector3.Lerp(rest,hand,grip);
            else goal=Vector3.Lerp(rest,root.TransformPoint(new(-.29f,.81f+.09f*w.Coil,w.attack==0?-.31f:Lerp(.49f,-.45f,whip))),grip);
            Hand(i,goal,-root.up+root.right*sign*.12f-root.forward*(.55f+motion*.62f));
        }
    }
}
