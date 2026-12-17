using UnityEngine;
using static UnityEngine.Mathf;

public partial class Forms {
    // Four octagonal rings. The shear follows a grade without tilting the end
    // cuts, so a sloped cap can butt cleanly against a vertical post.
    public void CutStone(Vector3 center, Vector3 size, int lit, int cool,
                         float bevel=.045f,float grade=0,float yaw=0){
        float x=size.x*.5f,y=size.y*.5f,z=size.z*.5f;
        float b=Min(bevel,Min(y*.84f,Min(x,z)*.61f));
        Quaternion turn=Quaternion.Euler(0,yaw,0);
        Vector3 At(int i,int ring){
            bool edge=ring==0||ring==3;
            float dx=x-(edge?b:0),dz=z-(edge?b:0);
            float c=edge?b*.28f:b;
            float h=ring==0?-y:ring==1?b-y:ring==2?y-b:y;
            float u=i switch{0 or 1=>-dx,2=>-dx+c,3=>dx-c,4 or 5=>dx,6=>dx-c,_=>-dx+c};
            float v=i switch{0 or 5=>-dz+c,1 or 4=>dz-c,2 or 3=>dz,_=>-dz};
            return center+turn*new Vector3(u,h+grade*v,v);
        }
        for(int i=0;i<8;i++){
            int j=(i+1)%8;
            Tri(center+Vector3.up*y,At(i,3),At(j,3),lit,cool);
            Tri(center-Vector3.up*y,At(j,0),At(i,0),lit,cool);
            for(int k=0;k<3;k++)
                Face(At(i,k),At(j,k),At(j,k+1),At(i,k+1),lit,cool);
        }
    }
    public void Turned(Vector3 p,int count,int key,int cool,params (float y,float r)[] rings){
        Vector3 At(int i,int k){
            float a=(i%count)*2*PI/count;
            return p+new Vector3(Sin(a)*rings[k].r,rings[k].y,Cos(a)*rings[k].r);
        }
        int last=rings.Length-1;
        for(int i=0;i<count;i++){
            Tri(p+Vector3.up*rings[last].y,At(i,last),At(i+1,last),key,cool);
            Tri(p+Vector3.up*rings[0].y,At(i+1,0),At(i,0),key,cool);
            for(int k=0;k<last;k++)
                Face(At(i,k),At(i+1,k),At(i+1,k+1),At(i,k+1),key,cool);
        }
    }
}
