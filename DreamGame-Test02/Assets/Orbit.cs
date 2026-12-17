using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

public partial class Lens {
    public int tier=2;
    public bool free;
    public float LiveYaw=>free?yaw:30;
    public float LivePitch=>free?elevation:40;
    public Quaternion Basis=>Quaternion.Euler(LivePitch,LiveYaw,0);
    public float yaw=30,elevation=23,zoom=9.5f,travel=9.5f,arm=9.5f,softness,spin;
    public bool obstructed;
    public Vector3 pivot;
    float armSpeed,zoomSpeed;
    public void ResetArm(){armSpeed=zoomSpeed=0;arm=travel;}
    Vector2 angularSpeed;
    const int obstacles=Site.Barriers|(1<<Site.Tread)|(1<<Site.Roof);
    public float eyeRange;
    public Vector3 grip;
    float floorPitch,pitchVelocity,bankPitch;
    bool fresh=true;
    public bool dragging;
    public float stairVelocity,stairY;
    bool rising;
    public float TrackY(float y,bool grounded,float dt){
        if(!grounded||!rising||Abs(y-stairY)>.25f){stairY=y;stairVelocity=0;}
        else if(dt>0)stairY=SmoothDamp(stairY,y,ref stairVelocity,.062f,15,dt);
        rising=grounded;
        return stairY;
    }
    public void Configure(int quality,bool perspective){
        tier=quality;n=tier==0?320:perspective&&tier==2?480:384;
        if(perspective!=free){
            free=perspective;ResetArm();Clear();Stop();
            scene.ResetProjectionMatrix();
        }
        scene.orthographic=!free;
        scene.fieldOfView=42;scene.farClipPlane=free?240:70;
        scene.nearClipPlane=free?.25f:.1f;
    }
    public void Stop(){softness=spin=0;angularSpeed=Vector2.zero;}
    public void Rotate(Vector2 delta,float wheel,float dt,bool smooth){
        if(!free||dt<=0){Stop();return;}
        zoom=Clamp(zoom-wheel*.94f,4.5f,16);
        travel=SmoothDamp(travel,zoom,ref zoomSpeed,.125f,100,dt);
        if(delta.sqrMagnitude<.0000001f&&!dragging){Stop();return;}
        var last=new Vector2(yaw,elevation);
        angularSpeed=Vector2.Lerp(angularSpeed,delta/dt,1-Exp(-dt*43));
        yaw=Repeat(yaw+angularSpeed.x*dt,360);
        elevation=Clamp(elevation+angularSpeed.y*dt,-55,80);
        spin=new Vector2(DeltaAngle(last.x,yaw),elevation-last.y).magnitude/dt;
        softness=smooth?.22f*SmoothStep(0,1,spin/135):0;
    }
    const float ball=.215f;
    void Orbit(Vector3 focus,float dt){
        pivot=focus+Vector3.up*1.15f;
        if(grip.sqrMagnitude>.1f){
            for(int j=0;j<10&&Physics.CheckSphere(pivot,.21f,obstacles);j++)pivot+=grip*.065f;
        }
        var back=Basis*Vector3.back;
        // Slide the boom along a floor, retaining the requested pitch over open drops.
        float allowed=travel,slide=0,minPitch=back.y;
        if(back.y<0 && Physics.SphereCast(pivot,ball,back,out var floor,travel,obstacles,QueryTriggerInteraction.Ignore)
           &&floor.normal.y>.8f && floor.distance<travel){
            float y=Max(back.y,Min(0,(floor.distance-.05f)*back.y)/travel);
            minPitch=y;
        }
        if(fresh||minPitch>=floorPitch||elevation>=0){floorPitch=minPitch;pitchVelocity=0;}
        else if(dt>0)floorPitch=SmoothDamp(floorPitch,minPitch,ref pitchVelocity,.135f,10,dt);
        if(elevation<0)back=Quaternion.Euler(Asin(floorPitch)*Rad2Deg,yaw,0)*Vector3.back;
        if(WorldMap.Current.frontier&&elevation>=0&&elevation<70){
            // Look over a rising bank behind the player instead of pushing the eye
            // into the cloak. Water, masonry and trees retain their normal sweep.
            float pitch=elevation;
            var horizontal=Quaternion.Euler(0,yaw,0)*Vector3.back;
            for(int j=1;j<=9;j++){
                float run=travel*j/9;
                if(!Valley.Bed(pivot+horizontal*run,out var soil))continue;
                float rise=soil.point.y+.72f-pivot.y;
                if(rise>0)pitch=Max(pitch,Min(69,Atan2(rise,run)*Rad2Deg));
            }
            bankPitch=fresh?pitch:Max(pitch,MoveTowards(bankPitch,pitch,dt*74));
            back=Quaternion.Euler(bankPitch,yaw,0)*Vector3.back;
        }else bankPitch=elevation;
        fresh=false;
        if(Physics.SphereCast(pivot,ball,back,out var hit,travel,obstacles,QueryTriggerInteraction.Ignore))
        {
            // Shift the pivot out from the wall when even the shortest boom won't fit.
            allowed=Max(.65f,hit.distance-.12f);
            slide=Clamp(.65f-(hit.distance-.12f),0,.65f);
        }
        obstructed=allowed<travel-.01f||Abs(back.y-Sin(elevation*Deg2Rad))>.001f;
        // Ease the return but never interpolate the camera through an obstacle.
        if(allowed<arm){arm=allowed;armSpeed=0;}
        else if(dt>0)arm=SmoothDamp(arm,allowed,ref armSpeed,.115f,120,dt);
        var eye=pivot+back*(arm-slide);
        // The raised tidepool has a solid bed. Protect the near plane even at its rim.
        if(Walker.Water(eye)>-1&&Site.ProbeNear(eye,0,.02f,out var bed)&&bed.point.y<0)
            eye.y=Max(eye.y,bed.point.y+.22f);
        if(Physics.CheckSphere(eye,.188f,obstacles)){
            // A reverse-wound wall or a newly revealed roof can evade a one-sided sweep.
            var toward=pivot-eye;
            float dist=toward.magnitude;
            for(int j=1;j<=CeilToInt(dist/.085f);j++){
                var safe=Vector3.MoveTowards(eye,pivot,.085f*j);
                if(Physics.CheckSphere(safe,.20f,obstacles))continue;
                eye=safe;arm=Max(.65f,Vector3.Distance(eye,pivot));armSpeed=0;obstructed=true;break;
            }
        }
        // Backfaces are invisible to sweeps starting inside the slope.
        // Keep the near plane above the same bed used for movement, including under bridges.
        if(Valley.Bed(eye,out var terrain)){
            float y=terrain.point.y+.33f/Max(.34f,terrain.normal.y);
            if(eye.y<y){
                eye.y=y;obstructed=true;
                if((pivot-eye).sqrMagnitude>.001f)back=(eye-pivot).normalized;
            }
        }
        eyeRange=Vector3.Distance(eye,pivot);
        scene.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(-back,Vector3.up));
        scene.aspect=n/(float)h;
        desired=snapped=pivot;loss=offset=error=Vector2.zero;clearBorder=true;
        quad.position=new(0,0,2);quad.localScale=new(n*scale,h*scale,1);
    }
    public float UnitAt(Vector3 p){
        if(!free)return width/n;
        return Max(.1f,Vector3.Dot(p-scene.transform.position,scene.transform.forward))*2*Tan(scene.fieldOfView*.5f*Deg2Rad)/h;
    }

    // Both projections use one depth-only sun view. Its extent and basis never depend on the view frustum.
    Camera sunView;
    RenderTexture shadow;
    public Vector3 lightCell;
    public const int mapSize=2048;
    public const float span=112;
    void BeginView(ScriptableRenderContext context,Camera cam){
        Shader.SetGlobalFloat("_MirrorView",cam==mirror||cam==basinMirror?1:0);
        if(cam!=sunView)return;
        Shader.SetGlobalTexture("_WorldSun",Texture2D.blackTexture);
        Shader.SetGlobalFloat("_CastingSun",1);
    }
    void EndView(ScriptableRenderContext context,Camera cam){
        if(cam!=sunView)return;
        Shader.SetGlobalFloat("_CastingSun",0);
        Shader.SetGlobalTexture("_WorldSun",shadow);
    }
    public void Release(){
        RenderPipelineManager.beginCameraRendering-=BeginView;
        RenderPipelineManager.endCameraRendering-=EndView;
        if(shadow)shadow.Release();
    }
    void Stabilize(Vector3 actor){
        if(!sunView){
            sunView=View("World shadow cascade",scene.cullingMask & ~((1<<Site.Water)|(1<<Forms.Detail)|(1<<20)|(1<<19)), -6,false);
            var desc=new RenderTextureDescriptor(mapSize,mapSize,RenderTextureFormat.RFloat,24);
            shadow=new RenderTexture(desc){
                name="Texel locked sunlight",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp
            };
            sunView.backgroundColor=Color.black;
            shadow.Create();sunView.targetTexture=shadow;
            sunView.orthographicSize=span*.5f;sunView.aspect=1;
            sunView.nearClipPlane=.1f;sunView.farClipPlane=160;
            // Store reversed device depth in RFloat with a real depth attachment for URP.
            // Bind the shadow texture only after that camera has stopped writing it.
            RenderPipelineManager.beginCameraRendering+=BeginView;
            RenderPipelineManager.endCameraRendering+=EndView;
        }
        var r=RenderSettings.sun.transform.rotation;
        var b=Quaternion.Inverse(r)*actor;
        float extent=WorldMap.Current.terrace?48:span;
        sunView.orthographicSize=extent*.5f;
        float q=extent/mapSize;
        lightCell=new(Round(b.x/q),Round(b.y/q),Round(b.z/q));
        sunView.transform.SetPositionAndRotation(r*(lightCell*q-Vector3.forward*80),r);
        // The sampled RFloat target uses positive UV Y with the non-RT projection.
        // The probe lattice checks both Y signs against scene colliders on D3D12.
        Shader.SetGlobalMatrix("_SunVP",GL.GetGPUProjectionMatrix(sunView.projectionMatrix,false)*sunView.worldToCameraMatrix);
    }
}
