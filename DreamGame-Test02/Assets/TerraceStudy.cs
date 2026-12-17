using UnityEngine;
using System.Collections;
using System.Text;
using System.IO;
using static UnityEngine.Mathf;

public partial class Lens {
    // Evidence-only detached Free inspection, retaining the scene's grid, lens,
    // shadow basis and oblique reflection. Player controls never enter this path.
    public void Inspect(Vector3 subject,float heading,float pitch,float distance){
        var turn=Quaternion.Euler(pitch,heading,0);
        scene.transform.SetPositionAndRotation(subject-turn*Vector3.forward*distance,turn);
        Shader.SetGlobalFloat("_OcclusionOpen",0);
        Shader.SetGlobalFloat("_Reveal",0);
        Shader.SetGlobalFloat("_IoFade",1);
        Reflect(mirror,WorldMap.Stream);
    }
}
public partial class Crossing {
    void LaneTests(){
        var lanes=new StringBuilder("route,lane,direction,sprint,ticks,finishY,wrongState,blocks,passed\n");
        foreach(var lane in new[]{-1f,-.5f,0,.5f,1})
        foreach(bool run in new[]{false,true})
        foreach(int sign in new[]{-1,1}){
            void Test(string name,Vector3 from,Vector3 to,float y0,float y1){
                var d=(to-from).normalized;
                var offset=Vector3.Cross(Vector3.up,d)*lane;
                var player=new Walker();
                bool started=player.Reset((sign==1?from:to)+offset,Atan2(d.x*sign,d.z*sign)*Rad2Deg);
                int wrong=0;
                float distance=Vector3.Distance(from,to);
                for(int i=0;i<900&&Vector3.Dot(player.pos-playerStart(),d)*sign<distance;i++){
                    player.Drive(sign*d,run,false,false);
                    if(player.state!=Walker.State.Grounded)wrong++;
                }
                Vector3 playerStart()=>sign==1?from:to;
                bool valid=started&&player.tick<900&&wrong==0&&Abs(player.pos.y-(sign==1?y1:y0))<.025f;
                lanes.AppendLine($"{name},{lane},{sign},{run},{player.tick},{player.pos.y:F3},{wrong},{player.blocks},{valid}");
            }
            Test("lower",new(5,0,-14.57f),new(5,0,-7.45f),0,2.4f);
            Test("upper",new(1,0,4.68f),new(1,0,12.6f),2.4f,5.2f);
            Test("ramp",new(11,0,.86f),new(11,0,12.65f),2.4f,5.2f);
            Test("bridge",new(-8.6f,0,-16),new(2.6f,0,-16),0,0);
            Test("deck",new(3,0,14.15f),new(3,0,19.86f),5.2f,5.2f);
        }
        File.WriteAllText(dir+"/lanes.csv",lanes.ToString());
        var log=new StringBuilder("check,passed\n");
        void Check(string item,bool result)=>log.AppendLine($"{item},{result}");
        Check("bridge above",Site.ProbeNear(new(-3,0,-16),.86f,.18f,out var deck)&&Abs(deck.point.y-.86f)<.01f);
        Check("stream bed below",Site.ProbeNear(new(-3,0,-16),WorldMap.Stream,.18f,out var bed)&&Abs(bed.point.y+3.35f)<.01f);
        Check("ramp angle",Site.Probe(new(11,0,6),out var ramp)&&Abs(Vector3.Angle(ramp.normal,Vector3.up)-15)<.1f);
        Check("door",!w.Valid(new(-8,2.7f,4.23f)));
        Check("table",!w.Valid(new(-4.82f,2.4f,.42f)));
        Check("west stool",!w.Valid(new(-9.8f,2.4f,.95f)));
        Check("courtyard",w.Valid(new(2,2.4f,0)));
        Check("parapet",!w.Valid(new(-3,.86f,-14.27f)));
        foreach(var pos in new[]{new Vector3(-6.78f,0,-2.86f),new Vector3(1,0,7),new Vector3(11,0,4),new Vector3(-3,0,-16),new Vector3(6,0,14)}){
            pref.fixedAngle=false;Apply();Cut(pos.x,pos.z,0,30,9.5f);
            int clips=0;
            for(int k=0;k<180;k++){
                lens.yaw=k*2;lens.elevation=27+Sin(k*.078f)*34;
                Draw(1);
                if(Physics.CheckSphere(lens.scene.transform.position,.12f,Site.Barriers|(1<<Site.Roof)|(1<<Site.Tread)))clips++;
            }
            Check($"Free sweep x{pos.x} z{pos.z}",clips==0);
        }
        File.WriteAllText(dir+"/checks.csv",log.ToString());
    }
    IEnumerator TerraceStudy(){
        if(task=="bench"){yield return TerraceTiming();yield break;}
        if(task=="terraceFilm"||task=="terraceWalk"){yield return TerraceFilm();yield break;}
        LaneTests();
        File.WriteAllText(dir+"/trees.csv",valley.treeLog.ToString());
        File.WriteAllText(dir+"/facets.csv",valley.facetReport);
        var checks=new StringBuilder("view,x,y,z,grid,reveal,valid\n");
        IEnumerator View(string name,float x,float z,Vector3 aim=default,float yaw=0,float pitch=0,float zoom=0,int lines=1,int ao=1){
            pref.fixedAngle=zoom==0;Apply();
            Cut(x,z,valley.SpawnYaw,23,9.5f);io.ResetPose(w);
            for(int j=0;j<24;j++)w.Drive(Vector3.zero,false,false,false);
            for(int j=0;j<20;j++)Draw(1);
            if(zoom>0)lens.Inspect(aim,yaw,pitch,zoom);
            Shader.SetGlobalFloat("_Lines",lines);Shader.SetGlobalFloat("_Contact",ao);
            yield return end;Save(name);
            checks.AppendLine($"{name},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{lens.n},{lens.reveal},{w.Valid(w.pos)}");
            yield return null;
        }
        yield return View("Arrival",-6.78f,-2.86f);
        debug=7;
        yield return View("IoMask",-6.78f,-2.86f);
        yield return View("IoShade",6,9);
        debug=0;
        yield return View("House",-8,-2.4f);
        yield return View("Stairs",1,5);
        yield return View("Grade",11,4);
        yield return View("Crest",6,13);
        yield return View("Bridge",-3,-16);
        yield return View("Edge",1.6f,-12);
        yield return View("Shrine",3,16);
        for(int i=0;i<=1;i++){
            string flag=i==0?"Off":"On";
            yield return View("Ink"+flag,-7.68f,.4f,new(-6.45f,3.79f,2.1f),-17,18,8.4f,i);
            yield return View("Contact"+flag,-7.68f,.4f,new(-4.82f,2.94f,.42f),-21,16,4.8f,1,i);
        }
        yield return View("Pull",-6,2,new(-7.7f,3.82f,4),-13,9,2.64f);
        yield return View("Roof",-7.68f,.4f,new(-8,5.3f,4),25,19,14);
        yield return View("Falls",2,-12,new(-3,.58f,-10.36f),-27,28,7.3f);
        yield return View("Viaduct",1,-16,new(-3,.08f,-16),-26,18,11);
        yield return View("Ledge",6,9,new(6,3.88f,11.6f),23,10,8);
        yield return View("Rise",9,-1,new(7,4.3f,7),-22,25,20);
        yield return View("Overhead",2,0,new(1,2.5f,0),14,53,43);
        yield return View("Descent",11,11,new(11,4,6),151,33,13);
        Shader.SetGlobalFloat("_Contact",1);
        File.WriteAllText(dir+"/views.csv",checks.ToString());
        pref.fixedAngle=true;Apply();Draw(1);yield return null;
        foreach(var target in new[]{Region.Shoals,Region.Frontier,Region.Terrace}){
            Click(MenuBox);Click(PauseItem(1));yield return end;Save("Maps-"+target);yield return null;
            Click(TravelBox((int)target));while(travelling)yield return null;
            if(valley.region!=target||!w.Valid(w.pos))throw new System.Exception("Travel failed");
            Draw(1);yield return end;Save("Travel-"+target);yield return null;
            if(target==Region.Shoals){
                File.WriteAllText(dir+"/shoals.csv",Checks.Run());
                File.WriteAllText(dir+"/obstacles.csv",Checks.contacts);
            }else if(target==Region.Frontier){
                FrontierTests();Arrive();
            }else TestMenu();
        }
        File.WriteAllText(dir+"/done.txt","Terrace views and round trip complete");
        Application.Quit();
    }
}
