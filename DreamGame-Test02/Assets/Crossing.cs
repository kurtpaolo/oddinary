using System;
using System.IO;
using System.Collections;
using System.Text;
using System.Globalization;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Debug=UnityEngine.Debug;

public partial class Crossing:MonoBehaviour {
    Walker w; Io io; Valley valley; Lens lens;
    bool jump,dodge,attack;
    bool help;
    string dir,task;float elapsed;int debug;
    static string Arg(string name,string fallback=""){
        var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-"+name);
        return i>=0&&i+1<args.Length?args[i+1]:fallback;
    }
    void Awake(){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        task=Arg("study");dir=Arg("outDir",Path.GetFullPath(Application.dataPath+"/../../"));
        QualitySettings.vSyncCount=0;Application.targetFrameRate=task==""?120:-1;
        Application.runInBackground=true;
        Debug.Log($"Test02 {DateTime.Now:O} | Unity {Application.unityVersion} | {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} | {SystemInfo.processorType} | {GraphicsSettings.currentRenderPipeline} | {QualitySettings.activeColorSpace} | {Screen.width}x{Screen.height} | {task}");
        io=new Io();lens=new Lens();
        var sun=new GameObject("Sun | southeast ridge").AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Hard;sun.intensity=1;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(-1.29f,-1,-.18f));
        RenderSettings.sun=sun;
        Shader.SetGlobalFloat("_G",.69f);Shader.SetGlobalFloat("_NearFade",.7f);
        Shader.SetGlobalFloat("_EdgeDepthBias",.32f);Shader.SetGlobalFloat("_EdgeNormalBias",.29f);
        Settings();LoadRegion(task==""||task.StartsWith("terrace")||task=="bench"?Region.Terrace:Region.Shoals);
        if(task!="")StartCoroutine(Study());
    }
    void Draw(float alpha,float headLead=0){
        Vector3 point=Vector3.Lerp(w.oldPos,w.pos,alpha);
        var actor=point+Vector3.up*w.Hop;
        var focus=lens.free?point:new Vector3(actor.x,w.followY,actor.z);
        float dt=Paused?0:task==""?Time.unscaledDeltaTime:1/60f;
        if(lens.free){
            focus.y=lens.TrackY(focus.y,w.state==Walker.State.Grounded&&!w.Slamming,dt);
            lens.grip=w.Hanging||w.OnWall?w.ledgeNormal:Vector3.zero;
            lens.Frame(focus,actor,dt);
        }
        else lens.scene.transform.rotation=lens.Basis;
        io.Pose(w,alpha,headLead,lens);
        if(!lens.free){
            var target=io.root.position;target.y=w.followY;
            lens.Frame(target,io.root.position,dt);
        }
        Shader.SetGlobalVector("_Io",io.root.position);
        Shader.SetGlobalFloat("_Clock",w.clock);
        Shader.SetGlobalFloat("_WindPhase",w.clock);
        valley.Animate(w.clock,lens);
        Shader.SetGlobalFloat("_GroundY",w.groundY);
        Shader.SetGlobalFloat("_Quant",1);
        Shader.SetGlobalFloat("_Lines",1);
        Shader.SetGlobalFloat("_Wet",1);
        Shader.SetGlobalFloat("_Reflect",pref.quality==2?1:0);
        Shader.SetGlobalFloat("_Cloud",pref.quality>0?1:0);
        Shader.SetGlobalFloat("_Rays",pref.quality==2?1:0);
        Shader.SetGlobalFloat("_Economy",pref.quality==0?1:0);
        Shader.SetGlobalFloat("_DebugField",debug);
    }
    public static Vector3 ScreenMove(float x,float z,float yaw=30)=>Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(new Vector3(x,0,z),1);
    Vector3 Move(float x,float z)=>ScreenMove(x,z,lens.LiveYaw);
}
