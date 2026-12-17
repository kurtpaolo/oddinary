using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using static UnityEngine.Mathf;
using Debug=UnityEngine.Debug;

public partial class Crossing {
    Texture2D output;
    WaitForEndOfFrame end=new WaitForEndOfFrame();
    void Take(){
        RenderTexture.active=null;
        output.ReadPixels(new(0,0,Screen.width,Screen.height),0,0,false);
    }
    void Save(string label){
        Take();
        File.WriteAllBytes(dir+"/"+label+".png",output.EncodeToPNG());
        var g=lens.grid;var t=new Texture2D(lens.n,lens.h,TextureFormat.RGB24,false);
        RenderTexture.active=g;
        t.ReadPixels(new(lens.free?0:1,lens.free?0:1,t.width,t.height),0,0,false);
        RenderTexture.active=null;
        File.WriteAllBytes(dir+"/"+label+"-native.png",t.EncodeToPNG());Destroy(t);
    }
    void MeshProof(){
        var baked=new Mesh();
        io.skin.BakeMesh(baked);
        var geo=new StringBuilder();
        foreach(var p in baked.vertices)geo.AppendLine($"v {p.x:F6} {p.y:F6} {p.z:F6}");
        var tris=baked.triangles;
        for(int i=0;i<tris.Length;i+=3)geo.AppendLine($"f {tris[i]+1} {tris[i+1]+1} {tris[i+2]+1}");
        File.WriteAllText(dir+"/Io.obj",geo.ToString());
        Destroy(baked);
    }
    const int MotionLength=1150;
    void MotionTick(int i,int k){
        bool first=k==0;
        if(first){
            if(i==0)w.Reset(new(21.28f,0,19.32f),210);
            if(i==218)w.Reset(new(-53,0,-38),180);
            if(i==610||i==745)w.Reset(new(14,0,2),120);
            if(i==890)w.Reset(new(-53,0,-38),180);
            if(i==0||i==218||i==610||i==745||i==890)lens.Clear();
        }
        if(i<218){
            bool press=i>=15&&i<207&&!(w.wallGrabs>0&&w.state==Walker.State.Grounded);
            w.Drive(press?ScreenMove(0,-1):Vector3.zero,true,first&&(i==15||i==31&&!w.OnWall&&!w.Climbing),false);
        }else if(i<610){
            Vector3 move=i<340&&!w.Wet?Vector3.back:i>=384&&i<533?Vector3.right:Vector3.zero;
            w.Drive(move,!w.Hanging&&i<480,first&&i==482,false);
        }else if(i<890){
            bool leap=first&&(i==630||i==762||i==776);
            w.Drive(Vector3.zero,false,leap,false,first&&(i==644||i==788));
        }else{
            w.Drive(i<961?Vector3.back:Vector3.zero,false,first&&i==946,false,first&&i==962);
        }
    }
    void Audit(){
        var result=new StringBuilder("check,x,z,lanes,missing,maxError,worstStation,rise\n");
        int index=0;
        foreach(var (a,b,width,n) in valley.joins){
            index++;
            var dir=b-a;dir.y=0;dir.Normalize();
            var side=Vector3.Cross(Vector3.up,dir);
            int missing=0;float worst=0;int station=0;
            int count=n==0?CeilToInt(Vector3.Distance(a,b)/.05f):n;
            float rise=0,prior=0;
            for(int j=-2;j<=2;j++)for(int k=0;k<count;k++){
                float t=(k+.5f)/count;
                var p=Vector3.Lerp(a,b,t)+side*(j*width*.166f);
                if(n==0)p=Vector3.Lerp(Valley.IsthmusPoint(a,b,width,t,-1),Valley.IsthmusPoint(a,b,width,t,1),.5f+j*.16f);
                if(!Site.Probe(p,out var h)){missing++;continue;}
                if(k!=0)rise=Max(rise,Abs(prior-h.point.y));
                prior=h.point.y;
                float error=Abs(h.point.y-(n==0?p.y:Lerp(a.y,b.y,(k+1f)/(n+1))));
                if(error>worst){worst=error;station=k;}
            }
            string type=n==0?"ramp":"stairs";
            result.AppendLine($"{type}-{index},{a.x},{a.z},5,{missing},{worst:F4},{station},{rise:F4}");
        }
        index=0;
        foreach(var (p,d,width) in valley.mouths){
            int missing=0;float worst=0;
            for(int j=-2;j<=2;j++){
                var at=p-d*.066f+Vector3.Cross(Vector3.up,d)*(j*width*.18f);
                if(!Site.Probe(at,out var h))missing++;
                else worst=Max(worst,Abs(h.point.y-p.y));
            }
            result.AppendLine($"mouth-{++index},{p.x},{p.z},5,{missing},{worst:F4},0,0");
        }
        File.WriteAllText(dir+"/joins.csv",result.ToString());
    }
    IEnumerator Study(){
        Directory.CreateDirectory(dir);
        File.WriteAllText(dir+"/planting.csv",valley.planting);
        if(task=="physics"){
            File.WriteAllText(dir+"/checks.csv",Checks.Run());File.WriteAllText(dir+"/journey.txt",Checks.journey);File.WriteAllText(dir+"/obstacles.csv",Checks.contacts);
            File.WriteAllText(dir+"/facets.csv",valley.facetReport);
            Audit();
            File.WriteAllText(dir+"/done.txt","Physics complete");
            Application.Quit();yield break;
        }
        for(int j=0;j<18;j++)yield return null;
        bool motion=task=="combat"||task=="check",scout=task=="check",bench=task=="bench",record=task=="tour";
        var data=new StringBuilder("frame,stop,x,y,z,yaw,speed,lift,dash,events,touchdown,arc,trail,twist,flare,boneError,reachRatio,soleError,hipOffset,leading,errorX,errorY,guard,canopy,reveal,holes,seamMoved,ms,state,ticks,vertical,dashAge,dashes,attack,phase,catches,drop,offsetX,offsetY,flip,water,depth,impact,dropSea,deepest,swimRate,wallGrabs,ghosts,gap,travel,jumps,stroke,armRatio,pitch,coil,impactAge,down,pinError,wakes,anchorX,anchorZ,breachAge,wallDot,holdingS\n");
        var pixels=new byte[(lens.n+2)*(lens.h+2)*3];
        output=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        var tex=new Texture2D(lens.n+2,lens.h+2,TextureFormat.RGB24,false);
        Debug.Log($"Actual output {Screen.width}x{Screen.height} RG count {PixelFeature.executions}");
        if(task.StartsWith("terrace")||bench){yield return TerraceStudy();yield break;}
        if(task=="relief"){yield return ReliefViews();yield break;}
        if(task=="trees"){yield return TreeViews();yield break;}
        if(task=="legacyBench"){yield return CompareTiming();yield break;}
        if(task=="scout"||task=="frontier"||task=="preview"||task=="actions"){yield return Expedition();yield break;}
        if(task=="show"){yield return Demonstrate(true);yield break;}
        if(scout){
            Audit();
            File.WriteAllText(dir+"/facets.csv",valley.facetReport);
            w.Reset(new(12,0,2),90);
            var dashLog=new StringBuilder("frame,visible,gap,x\n");
            for(int j=0;j<45;j++){
                w.Drive(Vector3.right,false,false,j==0);w.Drive(Vector3.zero,false,false,false);
                Draw(1);yield return null;
                dashLog.AppendLine($"{j},{io.GhostCount},{io.GhostGap:F5},{w.pos.x:F5}");
            }
            File.WriteAllText(dir+"/dash.csv",dashLog.ToString());
            File.WriteAllText(dir+"/checks.csv",Checks.Run());File.WriteAllText(dir+"/journey.txt",Checks.journey);File.WriteAllText(dir+"/obstacles.csv",Checks.contacts);
            foreach(var light in new[]{false,true}){
                var label=light?"light":"dark";
                w.Reset(light?new Vector3(18,0,1.7f):Site.Landing,183);
                for(int j=0;j<45;j++)w.Drive(Vector3.zero,false,false,false);
                debug=0;Draw(1);yield return end;Save(label);
                if(!light)MeshProof();
                yield return null;debug=2;Draw(1);yield return end;Save(label+"-mask");yield return null;
            }
            debug=4;Draw(1);yield return end;Save("patches");yield return null;
            debug=0;
        }
        var mat=valley.incursion.localToWorldMatrix;
        var f=record?new FileStream(dir+"/take.rgb",FileMode.Create,FileAccess.Write,FileShare.Read,1024*1024):null;
        var hud=record?new Texture2D(200,100,TextureFormat.RGB24,false):null;
        byte[] uiPixels=new byte[200*100*3];
        using var overlay=record?File.Create(dir+"/hud.rgb"):null;
        var route=new Route();
        w.Reset(motion?new Vector3(12,0,3):Site.Landing,motion?181:205);lens.Clear();
        if(record)debug=6;
        int frame=0;
        int[] keys={21,34,82,168,409,475,508,648,652,663,678,786,788,790,794,801,812,970,982,1010};
        if(scout){
            foreach(var p in new[]{new Vector3(-24,0,-34),new Vector3(-18,0,-31),new Vector3(-11,0,-11),new Vector3(-7,0,-9)}){
                w.Reset(p);lens.Clear();Draw(1);yield return end;Save("join"+p.x);yield return null;
            }
        }
        double[] timing=new double[6000];
        long previousTime=Stopwatch.GetTimestamp();
        for(;frame<6000 && (motion?frame<MotionLength:!route.Done&&!route.Failed);frame++){
            long start=Stopwatch.GetTimestamp();
            if(motion){MotionTick(frame,0);MotionTick(frame,1);}else route.Frame(w);
            Draw(1);
            int holes=0;
            if(record||scout){
                yield return end;
                if(scout&&Array.IndexOf(keys,frame)>=0){
                    Save($"s{frame:D4}");
                }
                if(record){
                    RenderTexture.active=null;
                    hud.ReadPixels(new(1720,980,200,100),0,0,false);
                    hud.GetRawTextureData<byte>().CopyTo(uiPixels);overlay.Write(uiPixels,0,uiPixels.Length);
                    if(frame%180==0)Save($"match-{frame}");
                    RenderTexture.active=lens.grid;tex.ReadPixels(new(0,0,tex.width,tex.height),0,0,false);RenderTexture.active=null;
                    var raw=tex.GetRawTextureData<byte>();raw.CopyTo(pixels);f.Write(pixels,0,pixels.Length);
                    for(int j=0;j<raw.Length;j+=3)if(raw[j]>250&&raw[j+1]<6&&raw[j+2]>250)holes++;

                }
            }
            yield return null;
            long now=Stopwatch.GetTimestamp();
            timing[frame]=(now-(bench?previousTime:start))*1000d/Stopwatch.Frequency;previousTime=now;
            if(!bench)data.AppendLine($"{frame},{route.index},{w.pos.x:F6},{w.pos.y:F6},{w.pos.z:F6},{w.yaw:F4},{w.speed:F5},{w.lift:F4},{w.Dashing},{w.events},{w.touchdown:F5},{w.Arc:F5},{io.Angles},{lens.error.x:F7},{lens.error.y:F7},{lens.clearBorder},{lens.open:F4},{lens.reveal:F4},{(record?holes:-1)},{mat!=valley.incursion.localToWorldMatrix},{timing[frame]:F6},{w.state},{w.stateTicks},{w.vertical:F5},{w.DashAge},{w.dashes},{w.attack},{w.ActionPhase:F4},{w.airCatches},{w.lastDrop:F4},{lens.offset.x},{lens.offset.y},{(w.Tucked?w.Flip*360:0):F3},{Walker.Water(w.pos):F3},{(w.Wet?Walker.Water(w.pos)-w.pos.y:0):F5},{w.impact:F5},{w.entryDrop:F5},{w.deepest:F5},{w.swimRate:F4},{w.wallGrabs},{io.GhostCount},{io.GhostGap:F4},{(w.Dashing?w.DashTravel:0):F5},{w.airJumpsRemaining},{w.stroke:F3},{io.armReach:F7},{Io.Pitch(w):F3},{w.attackAge},{w.ImpactAge},{io.needleDown:F5},{io.needleOffset:F5},{io.Wakes},{io.WakePoint.x:F6},{io.WakePoint.z:F6},{w.tick-w.breachTick},{-Vector3.Dot(ScreenMove(0,-1),w.ledgeNormal):F5},{motion&&frame>=15&&frame<207&&!(w.wallGrabs>0&&w.state==Walker.State.Grounded)}");
        }
        f?.Dispose();
        File.WriteAllText(dir+"/trace.csv",data.ToString());
        overlay?.Dispose();
        if(scout){yield return Demonstrate(false);}
        string result=$"{task} {Screen.width}x{Screen.height} RG {PixelFeature.executions} frames {frame} reached {route.index}/{route.stops.Length} failed {route.Failed} at {w.pos}";
        File.WriteAllText(dir+"/done.txt",result);Debug.Log(result);
        Application.Quit(PixelFeature.executions>0&&!route.Failed?0:3);
    }
}
