using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    public MeshCollider watershed;
    static readonly RaycastHit[] bedBuffer=new RaycastHit[12];
    // Sample from above all terrain, independent of the step ceiling, bridge decks
    // and the 35-degree walkability filter. This mesh has no caves or overhangs.
    public static bool Bed(Vector3 p,out RaycastHit bed){
        bed=default;
        if(!(WorldMap.Current is Valley v)||!v.frontier||!v.watershed)return false;
        int n=Physics.RaycastNonAlloc(new Vector3(p.x,36,p.z),Vector3.down,bedBuffer,43,1<<Site.Tread,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(bedBuffer[i].collider==v.watershed){
            bed=bedBuffer[i];return true;
        }
        return false;
    }
}

public partial class Walker {
    Vector3 SlopeMotion(Vector3 delta){
        if(!Valley.Bed(pos+delta,out var surface)||surface.normal.y>=.819152f||
           pos.y-surface.point.y>.55f||Water(pos)-pos.y>.64f)return delta;
        // Preserve steering across the slope, but shed uphill speed on scree.
        Vector3 downhill=Flat(surface.normal).normalized;
        float along=Vector3.Dot(delta,downhill);
        float slide=dt*Lerp(.55f,3.25f,InverseLerp(.82f,.33f,surface.normal.y));
        return delta+downhill*(Max(along,slide)-along);
    }

    // Last line of contact for fast dives, ledge transitions and a rising bank.
    // The terrain alone is a heightfield. Decks must still allow passage beneath.
    void RespectWatershed(){
        if(!Valley.Bed(pos,out var bed))return;
        float y=bed.point.y;
        bool dry=Water(pos)-y<=.65f;
        if(pos.y>=y-.0001f&&!(Wet&&dry))return;
        if(!dry){
            pos.y=Max(pos.y,y);waterV=Max(0,waterV);groundY=y;
            return;
        }
        pos.y=groundY=y;normal=bed.normal;floor=bed.collider.name;
        if(state==State.Airborne&&vertical>0)return;
        if(state!=State.Grounded&&state!=State.LandingRoll){
            vertical=waterV=0;airUsed=slamUsed=false;airPause=0;
            CancelAttack();Enter(State.Grounded);PlaceFeet();
        }
    }
}
