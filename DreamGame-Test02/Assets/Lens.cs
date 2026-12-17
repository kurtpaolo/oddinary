using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

public partial class Lens {
    public static Camera MainView {get;private set;}
    public Camera scene,display,mirror,basinMirror;
    public RenderTexture grid,reflection,basinImage;
    public readonly float width=24; public float scale,q;
    public int n=384; public int h;
    public Vector2 offset,loss,error;
    public float inverseError;
    public Vector3 desired,snapped;
    public bool clearBorder;
    Transform quad;
    Material picture;
    public float open,reveal;
    public void Clear(){open=reveal=0;fresh=true;rising=false;}
    public static Camera View(string name,int layerMask,int order,bool fx){
        var cam=new GameObject(name).AddComponent<Camera>();
        cam.orthographic=true;cam.depth=order;cam.nearClipPlane=.1f;cam.farClipPlane=70;
        cam.allowHDR=false;cam.allowMSAA=false;cam.cullingMask=layerMask;cam.useOcclusionCulling=false;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Forms.C(0x103a4d).linear;
        var data=cam.GetUniversalAdditionalCameraData();
        data.renderPostProcessing=fx;data.renderShadows=false;
        data.requiresDepthTexture=fx;data.requiresColorTexture=fx;
        return cam;
    }
    public Lens(){
        MainView=scene=View("Scene Camera",1|1<<WorldMap.Crown|1<<Site.Cliff|1<<Forms.Detail|1<<20|1<<19|1<<8|1<<9|1<<10|1<<Site.Solid|1<<Site.Tread|1<<Site.Roof|1<<Site.Water,-2,true);
        mirror=View("Planar Camera",1|1<<WorldMap.Crown|1<<Site.Cliff|1<<Forms.Detail|1<<19|1<<8|1<<9|1<<10|1<<Site.Solid|1<<Site.Tread|1<<Site.Roof,-3,false);
        basinMirror=View("Spring reflection",mirror.cullingMask,-4,false);
        display=View("MAIN CAMERA",1<<18,1,false);display.tag="MainCamera";
        display.backgroundColor=Color.black;
        var g=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.Destroy(g.GetComponent<Collider>());g.name="Guarded point presentation";g.layer=18;
        quad=g.transform;picture=new Material(Resources.Load<Shader>("Display"));
        g.GetComponent<Renderer>().sharedMaterial=picture;
        g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        SetPalette(ramp);
    }
    static RenderTexture Target(int w,int h,string name){
        var t=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,useMipMap=false};
        t.Create();return t;
    }
    public void Frame(Vector3 position,Vector3 actor,float dt){
        int pad=free?0:2;
        if(!grid||grid.width!=n+pad){
            if(grid){
                scene.targetTexture=null;mirror.targetTexture=null;
                basinMirror.targetTexture=null;basinImage.Release();Object.Destroy(basinImage);grid.Release();reflection.Release();Object.Destroy(grid);Object.Destroy(reflection);
            }
            h=n*9/16;grid=Target(n+pad,h+pad,"Scene grid");reflection=Target(n+pad,h+pad,"Mirror grid");
            picture.mainTexture=scene.targetTexture=grid;mirror.targetTexture=reflection;
            basinMirror.targetTexture=basinImage=Target(n+pad,h+pad,"Spring grid");
            Shader.SetGlobalTexture("_BasinMirror",basinImage);
            Shader.SetGlobalTexture("_Mirror",reflection);
        }
        float fit=Min((float)Screen.width/n,(float)Screen.height/h);
        scale=fit>=1?Floor(fit):fit;
        display.orthographicSize=Screen.height*.5f;
        q=width/n;
        scene.backgroundColor=Shader.GetGlobalFloat("_Neutral")>.5f?new Color(.58f,.58f,.58f):Forms.C(0x103a4d).linear;
        Stabilize(actor);
        Shader.SetGlobalFloat("_Soft",softness);
        if(free)Orbit(position,dt);
        else{
        var rot=Basis;
        desired=position+Vector3.up*.8f;
        var basis=Quaternion.Inverse(rot)*desired/q;
        loss=new(basis.x-Round(basis.x),basis.y-Round(basis.y));

        snapped=desired-rot*(new Vector3(loss.x,loss.y,0)*q);
        scene.transform.SetPositionAndRotation(snapped-rot*Vector3.forward*32,rot);
        scene.aspect=(n+2f)/(h+2);scene.orthographicSize=(h+2)*q*.5f;
        // Resolve near-half ties from the current camera's actual projection of its aim point.
        // The rotation-basis snap above remains independent of the camera matrix.
        var aim=scene.WorldToViewportPoint(desired);
        Vector2 shift=new((aim.x-.5f)*(n+2)*scale,(aim.y-.5f)*(h+2)*scale);
        offset=new(-Round(shift.x),-Round(shift.y));
        clearBorder=Abs(offset.x)<=scale && Abs(offset.y)<=scale;
        quad.position=new(offset.x,offset.y,2);quad.localScale=new((n+2)*scale,(h+2)*scale,1);
        // The tracked focal point. Project through actual scene and display transforms.
        Vector3 mark=desired;
        Vector3 ideal=Quaternion.Inverse(rot)*(mark-desired);
        Vector3 local=scene.WorldToViewportPoint(mark)-new Vector3(.5f,.5f,0);
        var actual=display.WorldToScreenPoint(quad.TransformPoint(new Vector3(local.x,local.y,0)));
        error=new(Abs(actual.x-Screen.width*.5f-ideal.x*scale/q),Abs(actual.y-Screen.height*.5f-ideal.y*scale/q));
        inverseError=Vector3.Distance(mark,Unproject(actual,local.z));
        }
        Shader.SetGlobalFloat("_IoFade",free?SmoothStep(0,1,InverseLerp(1.10f,2.25f,eyeRange)):1);
        // Cast from the eye plane into actual solid meshes, including columns, cliffs and pines.
        var cameraPos=scene.transform.position;
        var waterLine=Walker.Water(cameraPos);
        Shader.SetGlobalFloat("_LocalWaterY",waterLine);
        Shader.SetGlobalFloat("_EyeUnderwater",free&&cameraPos.y<waterLine?1:0);
        bool hidden=false,roof=false;
        const int solid=Site.Barriers|(1<<Site.Tread);
        for(int i=0;i<9;i++){
            var to=actor+Vector3.up*(.42f+i/3*.54f)+scene.transform.right*((i%3-1)*.27f);
            var start=free?cameraPos:to-scene.transform.forward*28;
            var ray=to-start;float len=Max(0,ray.magnitude-.02f);
            if(!roof)roof=Physics.Raycast(start,ray.normalized,len,(1<<Site.Roof)|(1<<WorldMap.Crown));
            if(!hidden)hidden=Physics.Raycast(start,ray.normalized,len,solid);
        }
        open=MoveTowards(open,roof?1:0,dt/.28f);
        reveal=MoveTowards(reveal,hidden||roof?1:0,dt/(hidden||roof?.20f:.24f));
        var at=scene.WorldToViewportPoint(actor+Vector3.up*.81f);
        Shader.SetGlobalVector("_IoPixel",new Vector4(at.x*(n+pad),(1-at.y)*(h+pad),1/UnitAt(actor+Vector3.up*.81f),0));
        Shader.SetGlobalFloat("_OcclusionOpen",SmoothStep(0,1,open));
        Shader.SetGlobalFloat("_Reveal",SmoothStep(0,1,reveal));
        // Reflect world Y, then reverse camera X so the reflected basis is right handed.
        float Weight(float level)=>tier==2?SmoothStep(0,1,InverseLerp(.12f,.55f,scene.transform.position.y-level)):0;
        float basin=WorldMap.Current.Basin;
        float level=WorldMap.Current.terrace?WorldMap.Stream:-1.4f;
        float sea=Weight(level),spring=WorldMap.Current.terrace?0:(basin>0||free||Abs(position.x+25)<34&&Abs(position.z+21)<36)?Weight(basin):0;
        Shader.SetGlobalVector("_MirrorWeight",new Vector4(sea,spring,0,0));
        mirror.enabled=sea>0;
        if(mirror.enabled)Reflect(mirror,level);
        basinMirror.enabled=spring>0;
        if(basinMirror.enabled)Reflect(basinMirror,basin);
    }
    void Reflect(Camera mirror,float level){
        Matrix4x4 m=Matrix4x4.identity;m.m11=-1;m.m13=level*2;
        mirror.transform.SetPositionAndRotation(m.MultiplyPoint(scene.transform.position),
            Quaternion.LookRotation(m.MultiplyVector(scene.transform.forward),m.MultiplyVector(scene.transform.up)));
        mirror.orthographic=scene.orthographic;mirror.fieldOfView=scene.fieldOfView;
        mirror.nearClipPlane=scene.nearClipPlane;mirror.farClipPlane=scene.farClipPlane;
        mirror.aspect=scene.aspect;mirror.orthographicSize=scene.orthographicSize;
        mirror.ResetProjectionMatrix();
        var view=mirror.worldToCameraMatrix;
        var normal=view.MultiplyVector(Vector3.up);
        var anchor=view.MultiplyPoint(new(0,level+.003f,0));
        mirror.projectionMatrix=mirror.CalculateObliqueMatrix(new(normal.x,normal.y,normal.z,-Vector3.Dot(normal,anchor)));
    }
    public Vector3 Unproject(Vector2 pixel,float depth){
        Vector3 v=quad.InverseTransformPoint(display.ScreenToWorldPoint(new(pixel.x,pixel.y,2)));
        return scene.ViewportToWorldPoint(new(v.x+.5f,v.y+.5f,depth));
    }
    public Vector2 HUD(Vector3 p){
        var v=scene.WorldToViewportPoint(p);
        return new(Screen.width*.5f+(v.x-.5f)*scale*grid.width+offset.x,Screen.height*.5f-(v.y-.5f)*scale*grid.height-offset.y);
    }
    public static readonly int[] ramp={
        0x0a0f1f,0x101529,0x182038,0x26314f,0x3b486b,0x546582,0x788da8,0xa3b8cc,
        0xd0e0ec,0xeef5fa,0x0b2233,0x103a4d,0x175e70,0x238a9b,0x4ac6d4,0xa8f6ff,
        0x0c2326,0x133c3b,0x1e6158,0x4d9e86,0x6e637f,0x9e95ab,0xddd8e6,0xffdf9e,
        0xfff6df,0x48182c,0x8f1d35,0xdf3648,0xf06a3e,0xffb54c,0x707a8c,0xc2cdd8
    };
    public void SetPalette(int[] ramp){
        Vector4[] swatches=new Vector4[32],lab=new Vector4[32];
        float F(float x)=>x>.008856f?Pow(x,1/3f):7.787f*x+16/116f;
        for(int i=0;i<32;i++){
            var c=Forms.C(ramp[i]).linear;swatches[i]=c;
            float x=F((.4124564f*c.r+.3575761f*c.g+.1804375f*c.b)/.95047f);
            float y=F(.2126729f*c.r+.7151522f*c.g+.072175f*c.b);
            float z=F((.0193339f*c.r+.119192f*c.g+.9503041f*c.b)/1.08883f);
            lab[i]=new(116*y-16,500*(x-y),200*(y-z),1);
        }
        Shader.SetGlobalVectorArray("_Palette",swatches);Shader.SetGlobalVectorArray("_Lab",lab);
    }
}