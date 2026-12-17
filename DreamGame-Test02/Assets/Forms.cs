using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// A small flat-shaded modelling kit. Vertex channels carry separate key and shade swatches.
public partial class Forms {
    readonly List<Vector3> verts=new(),norm=new();
    readonly List<Vector2> motion=new();
    readonly List<Color> colors=new();
    readonly List<Vector4> shade=new();
    readonly List<int> triangles=new();
    public int Mode(int triangle)=>triangle>=0&&triangle*3<triangles.Count?(int)motion[triangles[triangle*3]].x:-1;
    public int kind; public float phase;
    public float treeBase,treeHeight;
    public static Color C(int h)=>new Color32((byte)(h>>16),(byte)(h>>8),(byte)h,255);
    void Add(Vector3 p,Vector3 n,int a,int b,float k){
        if(kind>=14&&kind<=16)k=Clamp01((p.y-treeBase)/treeHeight);
        verts.Add(p);norm.Add(n);colors.Add(C(a));shade.Add(C(b));motion.Add(new(kind,kind==3?phase:k));
    }
    public void Tri(Vector3 x,Vector3 y,Vector3 z,int a,int b,bool tip=false){
        var n=Vector3.Cross(y-x,z-x).normalized;int i=verts.Count;
        Add(x,n,a,b,0);Add(y,n,a,b,0);Add(z,n,a,b,tip?1:0);
        triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
    }
    public void SlopeFace(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float ra,float rb,float rc,float rd){
        Face(a,b,c,d,0x9cc462,0x1e5245);
        int i=motion.Count-6;
        motion[i]=motion[i+3]=new(kind,ra);
        motion[i+1]=new(kind,rb);
        motion[i+2]=motion[i+4]=new(kind,rc);
        motion[i+5]=new(kind,rd);
    }
    public void Face(Vector3 x,Vector3 y,Vector3 z,Vector3 w,int a,int b){
        Tri(x,y,z,a,b);Tri(x,z,w,a,b);
    }
    public void Block(Vector3 p,Vector3 s,int a,int b,float yaw=0,float tilt=0,float top=1){
        Quaternion q=Quaternion.Euler(0,yaw,tilt);
        Vector3 Corner(int x,int y,int z)=>p+q*Vector3.Scale(s*.5f,new Vector3(x*(y>0?top:1),y,z*(y>0?top:1)));
        var l=Corner(-1,-1,-1);var r=Corner(1,-1,-1);var u=Corner(-1,1,-1);var v=Corner(1,1,-1);
        var L=Corner(-1,-1,1);var R=Corner(1,-1,1);var U=Corner(-1,1,1);var V=Corner(1,1,1);
        Face(u,U,V,v,a,b);Face(l,r,R,L,a,b);Face(l,u,v,r,a,b);
        Face(R,V,U,L,a,b);Face(l,L,U,u,a,b);Face(r,v,V,R,a,b);
    }
    public void Rock(Vector3 p,Vector3 size,float top,int a,int b,int n=7,float twist=0,float lean=0){
        Vector3 At(int k,bool up){
            float t=2*PI*k/n+twist;
            float s=(up?top:1)*.5f*(1+.075f*Sin((k%n)*47+twist));
            return p+Vector3.Scale(size,new(s*Cos(t)+(up?lean:0),up?.5f:-.5f,s*Sin(t)));
        }
        for(int i=0;i<n;i++){
            var u=At(i,true);var v=At((i+1)%n,true);
            Face(At(i,false),u,v,At((i+1)%n,false),a,b);
            Tri(p+Vector3.up*size.y*.5f+Vector3.right*(lean*size.x),v,u,a,b);
            Tri(p-Vector3.up*size.y*.5f,At(i,false),At((i+1)%n,false),a,b);
        }
    }
    public void Clear(){
        verts.Clear();norm.Clear();motion.Clear();colors.Clear();shade.Clear();triangles.Clear();
    }
    public void UpdateMesh(Mesh mesh){
        mesh.Clear();mesh.SetVertices(verts);mesh.SetNormals(norm);mesh.SetColors(colors);
        mesh.SetUVs(0,shade);mesh.SetUVs(1,motion);mesh.SetTriangles(triangles,0);
    }
    public const int Detail=21;
    public GameObject Make(string name,int layer=0,Transform parent=null,bool cast=true){
        var mesh=new Mesh{name=name,indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(verts);mesh.SetNormals(norm);mesh.SetColors(colors);
        mesh.SetUVs(0,shade);mesh.SetUVs(1,motion);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();
        var go=new GameObject(name){layer=layer};go.transform.SetParent(parent??WorldMap.BuildParent,false);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=Mat(layer);
        if(!cast){
            mr.shadowCastingMode=ShadowCastingMode.Off;
            // Keep material eligibility, but isolate non-casters from the depth camera.
            if(layer==0||layer==8)go.layer=Detail;
        }
        return go;
    }
    static readonly Dictionary<int,Material> mats=new();
    public static Material Mat(int layer){
        if(mats.TryGetValue(layer,out var m)&&m)return m;
        m=new Material(Resources.Load<Shader>(layer==Site.Water?"River":"Stone"));
        m.SetVector("_Ink",layer==8||layer==Site.Solid||layer==Site.Roof?new Vector4(1,1,0,0):layer==19?new Vector4(1,0,1,0):layer==9?new Vector4(1,0,0,0):Vector4.zero);
        mats[layer]=m;return m;
    }
    public const int cream=0xe1c899,rock=0x407672,slate=0x505779,ink=0x151831,low=0x282e51,gold=0xffb552;
}