using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Io {
    public Transform root;
    readonly List<Transform> bones=new();
    readonly List<Vector3> positions=new();
    readonly List<Vector4> shade=new();
    readonly List<Vector2> modes=new();
    readonly List<Color> colors=new();
    readonly List<int> indices=new();
    readonly List<BoneWeight> weights=new();
    const float HipY=.56f,Femur=.275f,Tibia=.265f,Ankle=.055f;
    const int Lobes=8,Links=3;
    const int night=0x101529,pale=0xfff6df,ivory=0xd0e0ec,silver=0xc2cdd8;
    const int red=0xdf3648,wine=0x8f1d35,fold=0x48182c,jade=0x1e6158,amber=0xffdf9e;
    int pelvis,spine,head;
    int[] thigh=new int[2],shin=new int[2],shoe=new int[2];
    int[,] pleat=new int[Lobes,Links];
    public SkinnedMeshRenderer skin;
    int Joint(string name,float x,float y,float z,int parent=-1){
        var t=new GameObject(name).transform;
        t.SetParent(parent<0?root:bones[parent],false);
        t.position=new(x,y,z);
        bones.Add(t);return bones.Count-1;
    }
    void Add(Vector3 p,int lit,int dark,int bone,int other=0,float blend=0){
        positions.Add(p);colors.Add(Forms.C(lit));shade.Add(Forms.C(dark));modes.Add(new(-1,0));
        weights.Add(new(){boneIndex0=bone,weight0=1-blend,boneIndex1=other,weight1=blend});
    }
    void Join(int bottom,int top,int n){
        for(int i=0;i<n;i++){
            int j=(i+1)%n;
            indices.AddRange(new[]{bottom+i,bottom+j,top+i,top+i,bottom+j,top+j});
        }
    }
    const int sides=12;
    int last=-1;
    void Ring(int bone,float y,float w,float d,int color,float x=0,float z=0,int other=0,float blend=0){
        int start=positions.Count;
        for(int i=0;i<sides;i++){
            float a=i*2*PI/sides;
            Add(new(x+Sin(a)*w*.5f,y,z+Cos(a)*d*.5f),color,color==pale?ivory:color==red?wine:night,bone,other,blend);
            if(last<0&&i>0&&i<sides-1)indices.AddRange(new[]{start,start+i+1,start+i});
        }
        if(last>=0)Join(last,start,sides);
        last=start;
    }
    void Cap(){
        for(int i=1;i<sides-1;i++)indices.AddRange(new[]{last,last+i,last+i+1});
        last=-1;
    }
    // Tapered sweeps in bind space, including the sail crests and the open eye of the spindle.
    void Sweep(int bone,int lit,int shadeColor,params (Vector3 p,float r)[] path){
        Vector3 tangent=Vector3.right;
        for(int j=0;j<path.Length;j++){
            var axis=(path[Min(j+1,path.Length-1)].p-path[Max(0,j-1)].p).normalized;
            tangent=Vector3.ProjectOnPlane(tangent,axis).normalized;
            if(tangent.sqrMagnitude<.1f)tangent=Vector3.Cross(axis,Vector3.up).normalized;
            var normal=Vector3.Cross(tangent,axis);
            int start=positions.Count;
            for(int i=0;i<8;i++){
                float t=PI*i*.25f;
                Add(path[j].p+(tangent*Sin(t)+normal*Cos(t))*path[j].r,lit,shadeColor,bone);
            }
            if(j>0)Join(start-8,start,8);
            if(j==0||j==path.Length-1)
                for(int i=1;i<7;i++)indices.AddRange(new[]{start,start+i,start+i+1});
        }
    }
    void Mask(){
        // A broad jade aviator hood and porcelain visor with two swept, split sail crests.
        Ring(head,1.072f,.33f,.35f,jade,0,-.06f);
        Ring(head,1.238f,.626f,.52f,jade,0,-.05f);
        Ring(head,1.342f,.56f,.45f,jade,0,-.046f);
        Ring(head,1.391f,.33f,.32f,amber,0,-.025f);Cap();
        Ring(head,1.086f,.19f,.21f,pale,0,.111f);
        Ring(head,1.18f,.49f,.33f,pale,0,.099f);
        Ring(head,1.306f,.582f,.34f,pale,0,.095f);
        Ring(head,1.395f,.406f,.28f,pale,0,.047f);Cap();
        for(int s=-1;s<=1;s+=2){
            Sweep(head,pale,ivory,(new(.186f*s,1.23f,.005f),.113f),(new(.214f*s,1.366f,-.017f),.118f),
                (new(.265f*s,1.49f,-.058f),.085f),(new(.31f*s,1.635f,-.146f),.019f));
            Sweep(head,amber,jade,(new(.248f*s,1.275f,-.055f),.067f),(new(.35f*s,1.45f,-.164f),.054f),
                (new(.37f*s,1.539f,-.20f),.008f));
            int at=positions.Count;
            Add(new(.139f*s,1.239f,.263f),night,night,head);
            for(int i=0;i<16;i++){
                float t=2*PI*i/16,u=Cos(t);
                Add(new(s*(.139f+.109f*u),1.241f+.041f*u+.059f*Sin(t),.259f-.038f*u-.019f*u*u),night,night,head);
                indices.AddRange(new[]{at,at+i+1,at+1+(i+1)%16});
            }
            Sweep(head,jade,jade,(new(0,1.278f,.278f),.018f),(new(.147f*s,1.354f,.226f),.031f),(new(.26f*s,1.351f,.095f),.017f));
        }
        Ring(head,1.236f,.012f,.014f,amber,0,.281f);
        Ring(head,1.33f,.104f,.067f,amber,0,.258f);
        Ring(head,1.399f,.025f,.066f,amber,0,.177f);Cap();
    }
    void Spindle(){
        Vector3 axis=new Vector3(.806f,.592f,0).normalized;
        Vector3 side=new(-axis.y,axis.x,0);
        Vector3 P(float s)=>new Vector3(0,.824f,-.39f)+axis*s;
        Sweep(weaponPivot,0xeef5fa,silver,(P(-1.13f),.004f),(P(-.87f),.045f),(P(.68f),.046f),(P(.72f),.026f));
        Sweep(weaponPivot,amber,silver,(P(.43f),.052f),(P(.51f),.052f));
        var eye=new (Vector3,float)[17];
        for(int j=0;j<=16;j++){
            float t=j*PI/8;
            eye[j]=(P(.852f+.14f*Cos(t))+side*(.086f*Sin(t)),.031f);
        }
        Sweep(weaponPivot,pale,silver,eye);
    }
    static Vector3 Radial(float i){
        float a=(i+.5f)*2*PI/Lobes;
        return new(Sin(a),0,Cos(a));
    }
    void Mantle(){
        for(int j=0;j<Lobes;j++)for(int k=0;k<Links;k++){
            var v=Radial(j)*(.186f+.097f*k);
            pleat[j,k]=Joint($"Flute {j+1} / {k+1}",v.x,1.012f-.199f*k,v.z,k==0?spine:pleat[j,k-1]);
        }
        // Share vertices along the valley between lobes. The lower edge rises into a split over each knee.
        const int n=Lobes*6;
        for(int row=0;row<=9;row++){
            int start=positions.Count;
            float t=1-row/9f;
            for(int i=0;i<n;i++){
                int j=i/6;
                float u=i%6/6f,crest=Sin(PI*u);
                var v=Radial(j+u-.5f);
                float radius=.185f+.197f*t+.072f*t*t+(.039f+.084f*t)*crest;
                if(row==0)radius-=.026f;
                float y=1.04f-.659f*t+Pow(t,4)*(.047f*(1-crest)+.038f*Pow(Max(0,v.z),6));
                if(row==0)y+=.01f;
                var p=new Vector3(v.x*radius,y,v.z*radius*.92f);
                int link=Clamp(FloorToInt(t*3),0,2),bone=pleat[j,link];
                int parent=link==0?spine:pleat[j,link-1];
                float blend=1-SmoothStep(0,1,(t*3-link)*1.6f);
                if(i%6==0){parent=pleat[(j+Lobes-1)%Lobes,link];blend=.5f;}
                if(row==9){bone=spine;blend=0;}
                Add(p,row==0?night:crest<.1f?wine:red,row==0?night:crest<.45f?fold:wine,bone,parent,blend);
            }
            if(row>0)Join(start-n,start,n);
        }
        // Separate inset under-lining, attached to the lower link of each articulated lobe.
        for(int i=0;i<2*n;i++){
            int q=positions.Count-10*n-i;
            var pos=positions[q+i];var bind=weights[q+i];
            Add(new(pos.x*.92f,pos.y+(i<n?0:.04f),pos.z*.92f),night,night,bind.boneIndex0,bind.boneIndex1,bind.weight1);
        }
        Join(positions.Count-2*n,positions.Count-n,n);
        Ring(spine,.968f,.48f,.48f,night);
        Ring(spine,1.049f,.58f,.51f,night);
        Ring(spine,1.121f,.451f,.442f,night);Cap();
        Ring(spine,.853f,.033f,.045f,amber,0,.323f);
        Ring(spine,.953f,.118f,.078f,amber,0,.26f);
        Ring(spine,1.007f,.04f,.034f,amber,0,.252f);Cap();
    }
    public Io(){
        root=new GameObject("Io | bell courier").transform;root.gameObject.layer=Site.Body;
        var body=root.gameObject.AddComponent<CapsuleCollider>();body.radius=.32f;body.height=1.75f;body.center=new(0,.875f,0);body.isTrigger=true;
        pelvis=Joint("Hips",0,HipY,0);
        spine=Joint("Spine",0,.641f,0,pelvis);
        head=Joint("Mask",0,1.076f,0,spine);
        Ring(pelvis,.47f,.238f,.202f,night);
        Ring(pelvis,.58f,.259f,.226f,night);
        Ring(spine,.96f,.27f,.201f,wine);
        Ring(spine,1.12f,.23f,.21f,wine);Cap();
        for(int i=0;i<2;i++){
            float x=(2*i-1)*.096f;
            int a=thigh[i]=Joint("Femur"+i,x,HipY,0,pelvis);
            int b=shin[i]=Joint("Tibia"+i,x,HipY-Femur,0,a);
            int c=shoe[i]=Joint("Ankle"+i,x,HipY-Femur-Tibia,0,b);
            // Bind with both segments straight. IK bends them on the very first draw.
            float sole=HipY-Femur-Tibia-Ankle;
            Ring(c,sole,.126f,.229f,night,x,.043f);
            Ring(c,sole+.041f,.13f,.238f,night,x,.045f);
            Ring(c,sole+.079f,.124f,.165f,night,x,.016f,b,.19f);
            Ring(b,sole+.114f,.118f,.132f,night,x,0,c,.27f);
            Ring(b,sole+.198f,.123f,.129f,night,x);
            Ring(b,sole+.249f,.13f,.135f,night,x);
            Ring(b,HipY-Femur-.043f,.124f,.131f,night,x,0,a,.13f);
            Ring(b,HipY-Femur,.128f,.136f,night,x,.01f,a,.5f);
            Ring(a,HipY-Femur+.065f,.129f,.139f,night,x,0,b,.09f);
            Ring(a,HipY-.144f,.143f,.152f,night,x);
            Ring(a,HipY,.133f,.139f,night,x,0,pelvis,.24f);Cap();
        }
        Mask();Mantle();BuildArms();Spindle();
        var mesh=new Mesh{name="Io | fluted bell and twin sails"};
        mesh.SetVertices(positions);mesh.SetColors(colors);mesh.SetUVs(0,shade);mesh.SetUVs(1,modes);
        mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        mesh.boneWeights=weights.ToArray();
        mesh.bindposes=bones.ConvertAll(t=>t.worldToLocalMatrix*root.localToWorldMatrix).ToArray();
        var sk=skin=new GameObject("Bell mantle and figure"){layer=9}.AddComponent<SkinnedMeshRenderer>();
        sk.transform.SetParent(root,false);sk.bones=bones.ToArray();sk.rootBone=root;sk.sharedMesh=mesh;
        sk.sharedMaterial=Forms.Mat(9);sk.localBounds=new(new(0,1,0),new(3,3,4));sk.updateWhenOffscreen=true;
        Debug.Log($"Courier {mesh.vertexCount} vertices, {indices.Count/3} triangles, {bones.Count} bones, {weights.FindAll(v=>v.weight1>0).Count} blended vertices");
        Pool();silk=new Silk();
    }
    class Mote {public Transform t;public float age=1;public Vector3 p,v;}
    Mote[] pool=new Mote[48];int cursor;
    void Pool(){
        for(int i=0;i<pool.Length;i++){
            var f=new Forms{kind=2};f.Face(new(-.5f,-.5f,0),new(-.5f,.5f,0),new(.5f,.5f,0),new(.5f,-.5f,0),i>=24?0xa8f6ff:0xc2cdd8,night);
            pool[i]=new(){t=f.Make("Pollen "+i,0,null,false).transform};
            pool[i].t.gameObject.SetActive(false);
        }
    }
    void Puff(Vector3 pos,int count){
        for(int i=0;i<count;i++){
            var m=pool[cursor++%24+(pos.y<-.18f?24:0)];m.age=0;m.p=pos+Vector3.up*(pos.y<-.18f?.21f:.052f);
            m.v=new(.54f*Cos(cursor*2.4f),(pos.y<-.18f?1.27f:.63f)+.21f*i,.61f*Sin(cursor*2.4f));
        }
    }
    struct Spring {
        public Vector3 x,v;
        public void Tick(Vector3 goal,float k){
            v+=((goal-x)*k-v*(1.25f*Sqrt(k)))*Walker.dt;
            x+=v*Walker.dt;
        }
    }
    readonly Spring[,] cloth=new Spring[Lobes,Links];
    int revision=-1;
    float lastVelocity;
    public Vector3 WakePoint=>silk.Anchor;
    public int Wakes=>silk.Emissions;
    public int GhostCount=>silk.Visible;
    public float GhostGap=>silk.Spacing;
    public float maxBone,reachRatio,plantError,hipOffset,leading;
    public string Angles=>$"{cloth[3,2].x.x:F4},{cloth[0,2].x.y:F4},{cloth[4,2].x.z:F4},{maxBone:F8},{reachRatio:F7},{plantError:F6},{hipOffset:F5},{leading:F5}";
    public void Bind(Walker w){w.onStep=Simulate;w.onDust=Puff;}
    void Simulate(Walker w){
        silk.Advance(w);
        if(w.revision!=revision){
            System.Array.Clear(cloth,0,cloth.Length);revision=w.revision;cursor=0;
            lastVelocity=0;foreach(var m in pool)m.age=1;
        }
        float accel=Clamp((w.speed-lastVelocity)/Walker.dt,-44,44);
        float turn=DeltaAngle(w.oldYaw,w.yaw)/Walker.dt;
        lastVelocity=w.speed;
        float gait=Clamp(Vector3.Dot(w.feet[0].sole-w.feet[1].sole,Walker.Aim(w.yaw))*2.15f,-1,1);
        float moving=w.state==Walker.State.Grounded&&w.attack==0&&!w.Dashing?Clamp01(w.speed/1.9f):0;
        armStride=Lerp(armStride,gait*moving,1-Exp(-Walker.dt*36));
        weight=Lerp(weight,Lerp(.32f,-gait,moving),1-Exp(-Walker.dt*18));
        float run=Min(w.speed,7);
        for(int j=0;j<Lobes;j++){
            var v=Radial(j);
            float wind=Sin(w.clock*3.2f+w.pos.x*.55f+j*.64f);
            float lift=Min(80,Max(0,-w.vertical)*10+Max(0,w.vertical)*7);
            if(w.Hanging||w.Climbing){lift=w.Climb*19;turn=0;run=0;accel=0;}
            float front=Max(0,v.z),back=Max(0,-v.z);
            float knee=Max(0,Vector3.Dot(w.feet[v.x<0?0:1].sole-w.pos,Walker.Aim(w.yaw)));
            // Pitch trails the body. Twist lags yaw, and radial opening lifts each scallop about its own hinge.
            Vector3 target=new(2+run*6.6f+.19f*accel+wind*10+11*w.lunge,
                -turn*.035f+wind*11+v.x*w.lunge*12,
                lift+run*back*4+front*knee*83+Abs(turn)*.009f+wind*9.8f+10*w.lunge);
            if(w.Slamming)target=new(-4,wind*5,w.Diving?125:69*w.PiercePose);
            else if(w.Wet)target=new(5+39*w.swimRate,12*wind,44+18*wind-18*w.swimRate);
            else if(w.Tucked)target=new(30+23*wind,60*Sin(PI*w.Flip),42+22*wind);
            else if(w.Hanging||w.OnWall)target=new(1+wind*2,wind*2,-7+wind);
            else if(w.BurstPhase)target=new(61,0,-19);
            else {
                target.y+=.92f*w.Torque(-.045f);
                target.z+=w.Skid*60+w.cushion*32+w.Strike*(w.attack>=2?48:21);
            }
            target.x-=w.brake*53;
            target.z+=w.brake*front*49+Sin(PI*w.Roll)*47;
            for(int k=0;k<Links;k++){
                Vector3 goal=k==0?target*.54f:Vector3.Lerp(target*(.6f+k*.23f),cloth[j,k-1].x*1.27f,.58f);
                cloth[j,k].Tick(goal,362-78*k);
            }
        }
        foreach(var m in pool)if(m.age<.26f){m.age+=Walker.dt;m.v.y-=Walker.dt*4;m.p+=m.v*Walker.dt;}
    }
    public static float Pitch(Walker w){
        if(w.Diving)return LerpAngle(w.slamPitch,0,w.DrawNeedle)-48*Sin(PI*w.DrawNeedle);
        if(!w.Tucked)return 360*SmoothStep(0,1,w.Roll);
        // Integral of a symmetric spin rate proportional to inverse inertia.
        float phase=w.Flip;
        return 360*(phase-.97f*Sin(2*PI*phase)/(2*PI));
    }
    public float armStride,hipRoll,footRoll,hipYaw;
    float breath,motion,weight;
    public void ResetPose(Walker w){
        weight=armStride=0;revision=-1;Simulate(w);
    }
    public void Pose(Walker w,float alpha,float lead,Lens lens){
        float yaw=LerpAngle(w.oldYaw,w.yaw,alpha);
        var point=Vector3.Lerp(w.oldPos,w.pos,alpha)+Vector3.up*w.Hop;
        var spin=Quaternion.Euler(0,yaw,0);
        var tumble=Quaternion.AngleAxis(Pitch(w),Vector3.right);
        var center=Vector3.up*.61f;
        root.SetPositionAndRotation(point+center-spin*tumble*center,spin*tumble);

        float run=Clamp01((w.speed-2.4f)/2.8f);
        bool mobile=w.state==Walker.State.Grounded&&w.attack==0&&!w.Dashing;
        motion=mobile?Clamp01(w.speed/1.9f):0;
        breath=Sin(w.clock*1.92f);

        float lean=Lerp(w.lean,58,w.lunge)+w.anticipation*13-w.brake*12;
        if(w.state==Walker.State.Airborne)lean=8+7*Clamp01(-w.vertical/6)-10*Clamp01(w.vertical/5);
        if(w.tick-w.breachTick<20)lean=-14;
        if(w.OnWall)lean=11+5*Sin(w.handPhase);
        if(w.Wet)lean=8+w.swimRate*48+4*Cos(w.stroke);
        if(w.Tucked)lean=49*Sin(PI*w.Flip);
        if(w.Hanging)lean=-8-23*w.Push;
        if(w.Climbing)lean=35*Sin(w.Climb*PI);
        if(w.Roll>0)lean=46;
        if(w.attack!=0)lean=w.Coil*Lerp(11,w.attack>=3?33:23,w.Release());
        if(w.Slamming)lean=w.Diving?Lerp(37,12,w.DrawNeedle):w.PiercePose*(48+10*Clamp01(1-w.ImpactAge/5f));
        if(w.Dashing&&w.DashAge<4)lean=41;
        float height=HipY+w.Arc+.012f*breath*(1-Clamp01(w.speed))-.079f*run-.074f*w.cushion-.095f*w.lunge;
        height-=.073f*w.anticipation+.112f*w.brake+.082f*w.Coil;
        if(w.state==Walker.State.Airborne)height+=.052f*Clamp01(w.vertical/4.2f)-.14f*Clamp01(1-w.stateTicks/6f);
        if(w.Hanging)height=HipY-.024f*Cos(w.clock*4);
        height+=.022f*Sin(2*PI*w.cushion)*w.cushion;
        if(w.Roll>0)height=.54f;
        if(w.Dashing&&w.DashAge<4)height-=.083f;
        const float limit=.98f*(Femur+Tibia)-.00001f;
        // Lower the visual hips for a supporting tread before solving the free ankle.
        for(int i=0;i<2;i++)if(w.feet[i].planted){
            var p=root.InverseTransformPoint(w.feet[i].sole);
            float dx=p.x-(2*i-1)*.096f;
            height=Min(height,p.y+Ankle+Sqrt(Max(0,limit*limit-dx*dx-p.z*p.z)));
        }
        height=Max(.385f,height);hipOffset=height-HipY;
        if(w.OnWall)height=HipY-.051f+.042f*Cos(w.handPhase*2);
        if(w.Wet)height=HipY+.033f*Cos(w.stroke);
        if(w.Slamming)height=w.Diving?.556f:Lerp(height,.405f-.038f*Clamp01(1-w.ImpactAge/5f),w.PiercePose);
        hipYaw=armStride*6+.82f*w.Torque(.039f)-w.turnLead*.18f;
        hipRoll=weight*1.9f+w.bank*.32f+(w.Wet?Sin(w.stroke)*9:w.OnWall?Sin(w.handPhase)*6:0);
        var hips=bones[pelvis];
        hips.localPosition=new(w.OnWall?.069f*Sin(w.handPhase):weight*.012f,height,w.Climbing?.085f*Sin(PI*w.Climb):0);
        hips.localRotation=Quaternion.Euler(w.Wet?6*Sin(w.stroke):0,hipYaw,hipRoll);
        for(int i=0;i<2;i++)if(w.feet[i].planted){
            var v=bones[thigh[i]].position-w.feet[i].sole;
            height-=Max(0,v.y-Ankle-Sqrt(Max(0,limit*limit-v.x*v.x-v.z*v.z)));
            hips.localPosition=new(hips.localPosition.x,height,hips.localPosition.z);
        }
        hipOffset=height-HipY;
        float twist=w.Torque()-w.Torque(.039f)*.82f-armStride*11+w.turnLead*.68f;
        if(w.Wet)twist=18*Sin(w.stroke);
        if(w.OnWall)twist=13*Cos(w.handPhase);
        bones[spine].localRotation=Quaternion.Euler(lean+breath*1.9f,twist,w.bank*.68f-weight*1.8f+w.Roll*8);
        bones[head].localRotation=Quaternion.Euler(-lean*.69f-8+Clamp01(-w.vertical/6)*26,lead+armStride*5-w.Torque()*.83f+w.turnLead*.56f+Sin(w.clock*1.34f)*2*(1-motion),-hipRoll*.47f);
        footRoll=0;
        maxBone=reachRatio=plantError=leading=0;
        for(int i=0;i<2;i++){
            var f=w.feet[i];var hip=bones[thigh[i]];var knee=bones[shin[i]];var foot=bones[shoe[i]];
            var axis=f.sole+Vector3.up*Ankle-hip.position;
            if(w.Tucked)axis=root.TransformVector(Vector3.Lerp(new(0,-.42f,.09f),new(0,-.134f,i==0?.245f:.164f),SmoothStep(0,1,(Sin(w.Flip*PI)-.29f)*1.72f)));
            if(w.Roll>0||w.Hop>0)axis=root.TransformVector(new(0,-.24f,i==0?.19f:.05f));
            float d=Clamp(axis.magnitude,Abs(Femur-Tibia)+.0001f,limit);
            var dir=axis.sqrMagnitude<1e-9f?Vector3.down:axis.normalized;
            var ankleClamped=hip.position+dir*d;
            float along=(Femur*Femur-Tibia*Tibia+d*d)/(2*d);
            var bend=Vector3.ProjectOnPlane(root.forward,dir).normalized;
            if(bend.sqrMagnitude<.1f)bend=Vector3.Cross(root.right,dir).normalized;
            var kneePos=hip.position+dir*along+bend*Sqrt(Max(0,Femur*Femur-along*along));
            hip.rotation=Quaternion.FromToRotation(Vector3.down,kneePos-hip.position)*root.rotation;
            knee.SetPositionAndRotation(kneePos,Quaternion.FromToRotation(Vector3.down,ankleClamped-kneePos)*root.rotation);
            foot.position=kneePos+(ankleClamped-kneePos).normalized*Tibia;
            float stride=Vector3.Dot(f.sole-point,root.forward);
            float pitch=f.planted?motion*(24*InverseLerp(-.08f,-.33f,stride)-14*InverseLerp(.16f,.34f,stride)):
                Lerp(37,-15,SmoothStep(0,1,f.elapsed/Max(.01f,f.duration)));
            pitch-=w.brake*(stride>0?19:0);
            if(i==0)footRoll=pitch;
            foot.rotation=w.Tucked||w.Roll>0?root.rotation*Quaternion.Euler(22,0,0):Quaternion.Euler(pitch,f.bearing,0);
            maxBone=Max(maxBone,Max(Abs(Vector3.Distance(hip.position,knee.position)-Femur),Abs(Vector3.Distance(knee.position,foot.position)-Tibia)));
            reachRatio=Max(reachRatio,Vector3.Distance(hip.position,foot.position)/(Femur+Tibia));
            leading=Max(leading,Vector3.Dot(foot.position-hip.position,w.axis));
            if(f.planted)plantError=Max(plantError,Vector3.Distance(foot.position-Vector3.up*Ankle,f.sole));
        }
        for(int j=0;j<Lobes;j++)for(int k=0;k<Links;k++){
            var v=Radial(j);var angle=cloth[j,k].x;
            float knee=Max(0,Vector3.Dot(w.feet[v.x<0?0:1].sole-w.pos,root.forward));
            float front=Max(0,v.z),part=front*knee;
            float open=Clamp(angle.z+part*39+Max(0,-w.vertical-2)*6+w.Skid*27+w.Strike*14,-12,107);
            if(w.Hanging||w.OnWall)open=-5+1.6f*Sin(w.clock*3+j);
            open=Lerp(open,-16,w.lunge);
            float trail=Lerp(angle.x*(1-front*.85f),64,w.lunge);
            if(w.Hanging||w.OnWall)trail=0;
            if(w.Wet)open=40+9*Cos(w.stroke+j)+13*k-18*front*w.swimRate;
            if(w.Slamming){
                float whip=w.Diving?w.DrawNeedle:w.PiercePose;
                float flare=w.Diving?134+6*k+9*Sin(w.clock*51+j):52+46*Exp(-w.ImpactAge*.104f)+17*Sin(PI*Clamp01(w.ImpactAge/22f));
                open=Lerp(open,flare+3*Sin(j*3+k),whip);
                trail*=1-whip;
            }
            var swing=Quaternion.AngleAxis(open,Vector3.Cross(Vector3.down,v));
            var pleatRotation=Quaternion.Euler(0,angle.y+Sign(v.x)*part*27,0);
            bones[pleat[j,k]].rotation=root.rotation*pleatRotation*Quaternion.Euler(trail,0,0)*swing;
        }
        Gesture(w);
        silk.Paint(w,skin,eyePoint,lens,bones[weaponPivot].position+bones[weaponPivot].rotation*Shaft*1.45f);
        foreach(var m in pool){
            bool show=m.age<.26f;
            if(m.t.gameObject.activeSelf!=show)m.t.gameObject.SetActive(show);
            if(show){m.t.SetPositionAndRotation(m.p,lens.scene.transform.rotation);m.t.localScale=Vector3.one*lens.UnitAt(m.p);}
        }
    }
}