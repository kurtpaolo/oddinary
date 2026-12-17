using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum Region { Shoals, Frontier, Terrace }

public abstract class WorldMap : System.IDisposable {
    public const int Crown=23;
    public static WorldMap Current {get;private set;}
    public static Transform BuildParent {get;private set;}
    public Transform Root {get;private set;}
    public Region region {get;private set;}
    public bool frontier=>region==Region.Frontier;
    public bool terrace=>region==Region.Terrace;
    public const float Stream=-1.15f;
    public Vector3 SpawnPoint=>terrace?new Vector3(-6.78f,2.4f,-2.86f):frontier?new Vector3(-22,0,0):Site.Landing;
    public float SpawnYaw=>terrace?171:frontier?152:205;
    public float Basin=>terrace?Stream:frontier?6.65f:-.065f;
    public float WaterLevel(Vector3 p)=>terrace?Stream:frontier?Valley.FrontierWater(p):Walker.ShoalsWater(p);
    // Keep the ink, atmospheric, sea and character slots aligned with Pigment.
    static readonly int[] natural={
        0x3d2b2a,0x141a2e,0x694c3c,0x262f47,0x424d66,0x69758c,0x6d8eb5,0xa6c3de,
        0xdceaf5,0xf7fbff,0x0b2e3d,0x125466,0x238794,0x4cc7cc,0xa8f6ff,0x9ea4b2,
        0x113232,0x1e5245,0x3d754a,0x6e9e52,0x9cc462,0xebd9b5,0xcca97e,0xffdf9e,
        0xfff6df,0x48182c,0x8f1d35,0xdf3648,0xf06a3e,0xffb54c,0x9c7856,0xd8d0c5};
    public int[] Palette=>terrace||frontier?natural:Lens.ramp;
    public Vector4 SkyColors=>terrace||frontier?new(8,7,6,4):new(8,7,3,1);
    public Quaternion SunRotation=>Quaternion.LookRotation(terrace?new(-.76f,-1,.91f):frontier?new(-.87f,-1,.49f):new(-1.29f,-1,-.18f));
    public abstract void Build();
    public abstract void Animate(float t,Lens lens=null);
    public void Load(Region next,Lens lens){
        if(Current!=null)throw new System.InvalidOperationException("Region already loaded");
        region=next;Current=this;
        Root=new GameObject(terrace?"Sunlit Terrace":frontier?"Verdant Frontier":"Obsidian Shoals").transform;
        RenderSettings.sun.transform.rotation=SunRotation;
        lens.SetPalette(Palette);
        Shader.SetGlobalVector("_Sky",SkyColors);
        Shader.SetGlobalFloat("_Frontier",frontier?1:0);
        Shader.SetGlobalFloat("_Terrace",terrace?1:0);
        Shader.SetGlobalFloat("_Contact",1);
        BuildParent=Root;
        try {Build();Physics.SyncTransforms();}
        finally {BuildParent=null;}
    }
    public void Dispose(){
        if(!Root)return;
        Root.gameObject.SetActive(false);
        foreach(var filter in Root.GetComponentsInChildren<MeshFilter>(true))Object.Destroy(filter.sharedMesh);
        Object.Destroy(Root.gameObject);
        Current=null;
    }
}
public partial class Crossing {
    bool travelling;
    bool InFrontier=>valley!=null&&valley.frontier;
    void LoadRegion(Region next){
        valley=new Valley();
        valley.Load(next,lens);
        if(w==null){w=new Walker();io.Bind(w);}
        Arrive();Draw(1);
    }
    void Arrive(){
        w.Reset(valley.SpawnPoint,valley.SpawnYaw);
        io.ResetPose(w);elapsed=0;
        lens.Stop();lens.yaw=valley.terrace?30:InFrontier?60:180;lens.elevation=23;lens.travel=lens.zoom=9.5f;
        lens.ResetArm();lens.Clear();
    }
    IEnumerator Travel(bool next)=>Travel(next?Region.Frontier:Region.Shoals);
    IEnumerator Travel(Region next){
        travelling=true;Page(0);
        // Hold the last presented grid while Unity retires the entire previous hierarchy.
        lens.scene.enabled=lens.mirror.enabled=lens.basinMirror.enabled=false;
        var retired=valley.Root;
        var meshes=retired.GetComponentsInChildren<MeshFilter>(true);
        var old=new List<Mesh>();
        foreach(var m in meshes)old.Add(m.sharedMesh);
        valley.Dispose();valley=null;
        yield return null;
        if(retired||old.Exists(m=>m))throw new System.InvalidOperationException("Incomplete region unload");
        lens.scene.enabled=true;LoadRegion(next);travelling=false;
        Debug.Log($"Region travel {valley.Root.name} retired {old.Count} meshes, live old meshes 0, spawn {w.pos}, palette {valley.Palette.Length}");
    }
}
