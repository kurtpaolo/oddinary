using UnityEngine;
using System.IO;
using System.Collections;
using System.Text;

public partial class Valley {
    public readonly StringBuilder treeLog=new("type,x,y,z,height\n");
    void RecordTree(Vector3 p,float h,string type)=>treeLog.AppendLine($"{type},{p.x:F3},{p.y:F3},{p.z:F3},{h:F3}");
}
public partial class Crossing {
    IEnumerator TreeViews(){
        var views=new StringBuilder("view,x,y,z,free,opening,reveal\n");
        IEnumerator Shot(string label,float x,float z,float yaw=30,float pitch=40,float arm=0){
            pref.fixedAngle=arm==0;Apply();Cut(x,z,yaw,pitch,arm==0?10:arm);
            for(int i=0;i<36;i++)w.Drive(Vector3.zero,false,false,false);
            for(int i=0;i<20;i++)Draw(1);
            yield return end;Save(label);
            views.AppendLine($"{label},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{lens.free},{lens.open:F2},{lens.reveal:F2}");
            yield return null;
        }
        File.WriteAllText(dir+"/coast.csv",valley.treeLog.ToString());
        File.WriteAllText(dir+"/coast-facets.csv",valley.facetReport);
        yield return Shot("landing",-24,-22);
        yield return Shot("coast",-31,-24);
        yield return Shot("cypress",-30,-24,264,9,12);
        yield return Travel(true);
        File.WriteAllText(dir+"/groves.csv",valley.treeLog.ToString());
        File.WriteAllText(dir+"/grove-facets.csv",valley.facetReport);
        yield return Shot("arrival",-22,0);
        yield return Shot("west",-11,-2);
        yield return Shot("clearing",21.66f,14.12f);
        yield return Shot("overlook",19,10);
        yield return Shot("boughs",18,11,24,7,9);
        yield return Shot("east",11,-2);
        yield return Shot("bend",15,-9);
        yield return Shot("grove",20,-14);
        yield return Shot("dune",24,-23);
        yield return Shot("north",-15,7);
        yield return Shot("wood",-34,1);
        yield return Shot("pine-pass",-22,32);
        yield return Shot("snow",-22,45);
        yield return Shot("forest",-19,1,65,8,12);
        yield return Shot("foothill",-23,27,349,9,10);
        yield return Shot("shore",24,-23,306,12,11);
        File.WriteAllText(dir+"/views.csv",views.ToString());
        File.WriteAllText(dir+"/done.txt","Tree study complete");
        Application.Quit();
    }
}
