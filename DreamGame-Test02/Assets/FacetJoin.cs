using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Resolve coincident coverage once, when the static architecture is assembled.
// Earlier faces own their footprint. Clip later ones to the exposed remainder.
public partial class Forms {
    public sealed class Join {
        public int tested,cuts,residual,faces;
        const float eps=.000025f;
        struct Facet {
            public Vector3 a,b,c,n,min,max;
            public Facet(Vector3 a,Vector3 b,Vector3 c){
                this.a=a;this.b=b;this.c=c;
                n=Vector3.Cross(b-a,c-a).normalized;
                min=Vector3.Min(a,Vector3.Min(b,c));
                max=Vector3.Max(a,Vector3.Max(b,c));
            }
            public Vector3 At(int i)=>i==0?a:i==1?b:c;
            public Vector3 Inward(int i)=>Vector3.Cross(n,At((i+1)%3)-At(i)).normalized;
            bool Separates(Facet t){
                for(int j=0;j<3;j++){
                    var axis=Inward(j);var p=At(j);
                    if(Vector3.Dot(axis,t.a-p)<=eps && Vector3.Dot(axis,t.b-p)<=eps &&
                       Vector3.Dot(axis,t.c-p)<=eps)return true;
                }
                return false;
            }
            public bool Covers(Facet t){
                if(max.y<t.min.y-eps||min.y>t.max.y+eps||max.x<t.min.x-eps||min.x>t.max.x+eps||
                   max.z<t.min.z-eps||min.z>t.max.z+eps||Abs(Vector3.Dot(n,t.n))<.999999f)return false;
                for(int i=0;i<3;i++)if(Abs(Vector3.Dot(n,t.At(i)-a))>eps)return false;
                return !Separates(t)&&!t.Separates(this);
            }
        }
        // Separate overlapping heights so dense crowns skip unrelated ground and lower boughs.
        readonly Dictionary<(int,int,int),List<int>> cells=new();
        readonly List<Facet> fixedFaces=new();
        readonly List<Facet> pieces=new();
        readonly HashSet<int> seen=new();
        readonly Vector3[] work=new Vector3[8],inside=new Vector3[8],outside=new Vector3[8];
        void Subtract(Facet t,Facet mask){
            int count=3;work[0]=t.a;work[1]=t.b;work[2]=t.c;
            for(int j=0;j<3 && count>=3;j++){
                int keep=0,cut=0;
                var p=mask.At(j);var n=mask.Inward(j);
                for(int i=0;i<count;i++){
                    var x=work[i];var y=work[(i+1)%count];
                    float u=Vector3.Dot(x-p,n),v=Vector3.Dot(y-p,n);
                    if(u<=0)outside[keep++]=x;
                    if(u>=0)inside[cut++]=x;
                    if(u*v<0){
                        var split=x+(y-x)*(u/(u-v));
                        outside[keep++]=split;inside[cut++]=split;
                    }
                }
                for(int i=2;i<keep;i++){
                    var f=new Facet(outside[0],outside[i-1],outside[i]);
                    if(Vector3.Dot(f.n,t.n)>.999f)pieces.Add(f);
                }
                count=cut;
                for(int k=0;k<cut;k++)work[k]=inside[k];
            }
        }
        static int Bin(float x)=>FloorToInt(x*.5f);
        void Query(Facet f,bool audit){
            seen.Clear();
            for(int x=Bin(f.min.x);x<=Bin(f.max.x);x++)
            for(int y=Bin(f.min.y-eps);y<=Bin(f.max.y+eps);y++)
            for(int z=Bin(f.min.z);z<=Bin(f.max.z);z++){
                if(!cells.TryGetValue((x,y,z),out var list))continue;
                foreach(var id in list){
                    var mask=fixedFaces[id];
                    if(!mask.Covers(f)||!seen.Add(id))continue;
                    if(audit){residual++;Debug.Log($"Facet residual {f.a:F5} {f.b:F5} {f.c:F5} mask {mask.a:F4} {mask.b:F4} {mask.c:F4}");continue;}
                    for(int j=pieces.Count-1;j>=0;j--){
                        var part=pieces[j];
                        if(!mask.Covers(part))continue;
                        cuts++;pieces.RemoveAt(j);Subtract(part,mask);
                    }
                }
            }
        }
        public void Resolve(Forms mesh){
            var result=new List<int>(mesh.triangles.Count);
            for(int i=0;i<mesh.triangles.Count;i+=3){
                int start=mesh.triangles[i];
                var f=new Facet(mesh.verts[start],mesh.verts[start+1],mesh.verts[start+2]);
                if(f.n.sqrMagnitude<.5f)continue;
                tested++;pieces.Clear();pieces.Add(f);
                int before=cuts;Query(f,false);
                foreach(var part in pieces){
                    if(before!=cuts)Query(part,true);
                    int index=start;
                    if(before!=cuts){
                        index=mesh.verts.Count;
                        for(int j=0;j<3;j++){
                            mesh.verts.Add(part.At(j));mesh.norm.Add(f.n);mesh.colors.Add(mesh.colors[start]);
                            mesh.shade.Add(mesh.shade[start]);mesh.motion.Add(mesh.motion[start]);
                        }
                    }
                    result.Add(index);result.Add(index+1);result.Add(index+2);
                    for(int x=Bin(part.min.x);x<=Bin(part.max.x);x++)
                    for(int y=Bin(part.min.y-eps);y<=Bin(part.max.y+eps);y++)
                    for(int z=Bin(part.min.z);z<=Bin(part.max.z);z++){
                        if(!cells.TryGetValue((x,y,z),out var list))cells[(x,y,z)]=list=new();
                        list.Add(fixedFaces.Count);
                    }
                    fixedFaces.Add(part);faces++;
                }
            }
            mesh.triangles.Clear();mesh.triangles.AddRange(result);
        }
    }
}
