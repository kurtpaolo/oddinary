using UnityEngine;
using System.Collections;
using System.Text;
using System.IO;
using System.Diagnostics;
using static UnityEngine.Mathf;

public partial class Crossing {
    sealed class TerraceRoute {
        public int stop,age,hold;
        public readonly (float x,float z,int pause,bool walk)[] path={
            (-6.78f,-2.86f,43,false),(-8,-3.34f,0,false),(-8,2.6f,42,true),(-8,-3.25f,232,false),
            (11,-2.88f,0,false),(11,.98f,18,true),(11,13.85f,38,false),(3,14,0,false),
            (3,17,36,true),(1,14,0,false),(1,12.24f,22,true),(1,3.62f,0,false),
            (5,1,0,false),(5,-7.61f,24,false),(5,-16,0,false),(2.28f,-16,22,true),
            (-3,-16,27,true),(-10.05f,-16,24,false),(-3,-16,0,false),
            (4.95f,-16,0,false),(5,-6.67f,0,false),(2,-2,40,false)};
        public bool Done=>stop==path.Length;
        public void Frame(Walker w){
            if(Done)return;
            var target=path[stop];
            var d=new Vector3(target.x-w.pos.x,0,target.z-w.pos.z);
            if(hold>0||d.magnitude<(target.pause>0?.28f:.14f)){
                if(hold<target.pause){
                    int time=hold++;
                    for(int k=0;k<2;k++){
                        bool fight=stop==3;
                        bool press=fight&&k==0;
                        w.Drive(fight&&time>=18&&time<=119?Vector3.right:Vector3.zero,false,
                            press&&time==151,press&&time==104,
                            press&&(time==20||time==33||time==47||time==119||time==170));
                    }
                    return;
                }
                age=hold=0;stop++;Frame(w);return;
            }
            age++;
            for(int k=0;k<2;k++)w.Drive(d.normalized,!target.walk,false,false);
        }
    }
    IEnumerator TerraceTiming(){
        string[] modes={"High","Medium","Low","FreeHigh"};
        const int count=960;
        var times=new double[4,count];
        var gc=new int[4];
        for(int m=0;m<4;m++){
            pref.quality=m==1?1:m==2?0:2;pref.fixedAngle=m!=3;Apply();
            Arrive();var route=new TerraceRoute();
            for(int j=0;j<150;j++){Draw(1);yield return null;}
            System.GC.Collect();
            for(int j=0;j<16;j++){Draw(1);yield return null;}
            int before=System.GC.CollectionCount(0);
            long t=Stopwatch.GetTimestamp();
            for(int i=0;i<count;i++){
                route.Frame(w);
                if(lens.free)lens.Rotate(new Vector2(.44f,.11f*Cos(i*.013f)),0,1/60f,pref.subtle);
                Draw(1);yield return null;
                long now=Stopwatch.GetTimestamp();
                times[m,i]=(now-t)*1000d/Stopwatch.Frequency;t=now;
            }
            gc[m]=System.GC.CollectionCount(0)-before;
        }
        var log=new StringBuilder("mode,frame,ms\n");
        for(int m=0;m<4;m++)for(int i=0;i<count;i++)log.AppendLine($"{modes[m]},{i},{times[m,i]:F6}");
        File.WriteAllText(dir+"/intervals.csv",log.ToString());
        string done=$"Sunlit Terrace | {Screen.width}x{Screen.height} | {Screen.fullScreenMode} | 4 x {count} | GC collections {string.Join(",",gc)}";
        File.WriteAllText(dir+"/timing.txt",done);File.WriteAllText(dir+"/done.txt",done);
        Application.Quit();
    }
    // One continuous rail through the native Free grid following the input run.
    readonly (int time,Vector3 aim,float yaw,float pitch,float distance)[] rail={
        (0,new(2,3.5f,-2),30,40,17.3f),
        (162,new(-8,5.1f,4),24,18,13.8f),
        (270,new(-7.8f,3.85f,4),-18,12,3.5f),
        (383,new(-7.62f,3.82f,4),-31,8,2.24f),
        (493,new(-5.37f,3.47f,1.1f),-28,18,6.9f),
        (605,new(-4.82f,2.97f,.42f),-12,11,4.45f),
        (720,new(-4.82f,2.95f,.42f),29,22,4.9f),
        (873,new(5.9f,3.92f,11.35f),25,14,9.6f),
        (978,new(6.05f,3.71f,11.5f),-13,10,7.8f),
        (1118,new(7,4.41f,6.2f),-26,28,19.5f),
        (1310,new(2,2.6f,-.6f),12,56,43),
        (1470,new(-3,0,-16),-24,23,11),
        (1590,new(-3,.5f,-10.3f),-24,32,7.62f),
        (1700,new(-3,.57f,-10.36f),27,30,7.71f),
        (1890,new(1,2.6f,-1.6f),31,46,43)};
    void FreeRail(int frame){
        int i=1;
        while(frame>rail[i].time)i++;
        var a=rail[i-1];var b=rail[i];
        float t=SmoothStep(0,1,InverseLerp(a.time,b.time,frame));
        lens.Inspect(Vector3.Lerp(a.aim,b.aim,t),Lerp(a.yaw,b.yaw,t),Lerp(a.pitch,b.pitch,t),Lerp(a.distance,b.distance,t));
    }
    IEnumerator TerraceFilm(){
        bool record=task=="terraceFilm";
        var path=new TerraceRoute();
        var log=new StringBuilder("frame,stop,rail,width,height,dx,dy,x,y,z,state,attack,ghosts,blocks,resets,eyeClip,errX,errY,guard,clock\n");
        using var file=record?File.Create(dir+"/screen.rgb"):null;
        int frame=0,orbit=-1;
        Texture2D grab=null;byte[] bytes=null;
        while(orbit<rail[rail.Length-1].time&&path.age<340){
            if(!path.Done)path.Frame(w);
            if(path.Done){
                orbit++;
                if(orbit==0){pref.fixedAngle=false;Apply();}
                w.Drive(Vector3.zero,false,false,false);w.Drive(Vector3.zero,false,false,false);
            }
            Draw(1);
            if(orbit>=0)FreeRail(orbit);
            var g=lens.grid;
            var eye=lens.scene.transform.position;
            bool clash=orbit>=0&&Physics.CheckSphere(eye,.095f,Site.Barriers|(1<<Site.Tread)|(1<<Site.Roof));
            bool sample=!record&&(orbit<0?frame%90==0:orbit%45==0);
            if(sample||record){
                yield return end;
                if(record){
                    if(!grab||grab.width!=g.width){
                        if(grab)Destroy(grab);
                        grab=new Texture2D(g.width,g.height,TextureFormat.RGB24,false);
                        bytes=new byte[g.width*g.height*3];
                    }
                    RenderTexture.active=g;grab.ReadPixels(new(0,0,g.width,g.height),0,0,false);
                    RenderTexture.active=null;grab.GetRawTextureData<byte>().CopyTo(bytes);file.Write(bytes,0,bytes.Length);
                }else Save($"route{frame:D4}");
            }
            log.AppendLine($"{frame},{path.stop},{orbit},{g.width},{g.height},{lens.offset.x},{lens.offset.y},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{w.state},{w.attack},{io.GhostCount},{w.blocks},{w.recoveries},{clash},{lens.error.x:F5},{lens.error.y:F5},{lens.clearBorder},{w.clock:F4}");
            frame++;
            if(record||sample||frame%20==0)yield return null;
        }
        File.WriteAllText(dir+"/trace.csv",log.ToString());
        File.WriteAllText(dir+"/done.txt",$"Stops {path.stop}/{path.path.Length}, frames {frame}, Free {orbit+1}");
        Application.Quit();
    }
}
