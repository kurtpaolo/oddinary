using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Diagnostics;
using static UnityEngine.Mathf;

public partial class Crossing {
    void Click(Rect r){
        pointer=r.center;Interact(true);
    }
    void TestMenu(){
        int start=w.tick;
        var checks=new StringBuilder("test,pass\n");
        void Verify(string name,bool pass)=>checks.AppendLine($"{name},{pass}");
        Verify("crisp-default",!new Preferences().subtle);
        foreach(bool free in new[]{false,true})for(int k=0;k<3;k++){
            lens.Configure(k,free);Draw(1);
            int n=k==0?320:k==2&&free?480:384;
            Verify($"grid-{free}-{k}",lens.n==n&&lens.h==n*9/16&&lens.scale*n==1920&&(!free||lens.scene.fieldOfView==42));
        }
        Apply();
        Click(MenuBox);Verify("pause",page==1);Click(PauseItem(2));Verify("settings",page==2);
        Click(Tab(1));Click(Slide(0));slider=-1;SaveSettings();
        Verify("listener",page==3&&Abs(AudioListener.volume-.5f)<.001f);
        Click(Slide(1));slider=-1;Click(Slide(2));slider=-1;
        Click(Segment(3,1,2));Verify("mute",AudioListener.volume==0);
        Click(Tab(2));Click(Binding(0));Escape();Verify("cancel",listen==-1&&pref.keys[0]==KeyCode.W);
        Click(Binding(0));Listen(KeyCode.S);Verify("swap",pref.keys[0]==KeyCode.S&&pref.keys[1]==KeyCode.W);
        Click(Binding(5));Listen(KeyCode.Mouse1);Verify("reserved",listen==5);
        Listen(KeyCode.E);Click(Slide(4));slider=-1;Click(Segment(5,1,2));
        Click(Tab(0));Click(Segment(4,0,3));Click(Segment(2,0,2));Click(Segment(1,0,2));
        Click(Segment(0,0,3));Click(Segment(3,1,2));
        var read=Preferences.Load(settingsFile);
        Verify("save-and-reload",read.fullscreen&&!read.subtle&&read.quality==0&&read.cap==0&&!read.fixedAngle&&read.invert&&
            read.keys[0]==KeyCode.S&&read.keys[5]==KeyCode.E&&read.mute&&read.master==.5f&&read.sfx==.5f&&read.music==.5f&&Abs(read.sensitivity-1.6f)<.03f);
        Click(Tab(2));Click(ResetBox);Verify("defaults",pref.keys[0]==KeyCode.W&&pref.keys[5]==KeyCode.Space&&!pref.invert&&pref.sensitivity==1);
        Click(BackBox);Click(PauseItem(0));Verify("resume",!Paused&&w.tick==start&&w.attack==0);
        Escape();Escape();Verify("escape",!Paused);
        lens.Rotate(new(5,160),40,1/60f,false);
        Verify("smoothing-off",lens.spin>0&&lens.softness==0);
        lens.Stop();lens.Rotate(new(0,270),40,1/60f,true);
        Verify("overhead-and-close-limit",lens.elevation==80&&lens.zoom==4.5f);
        lens.Stop();lens.Rotate(new(0,-320),-40,1/60f,true);
        Verify("up-and-wide-limit",lens.elevation==-55&&lens.zoom==16);
        lens.Stop();lens.yaw=90;
        Verify("move-east",Vector3.Dot(Move(0,1),Vector3.right)>.9999f);
        lens.yaw=270;
        Verify("move-west",Vector3.Dot(Move(0,1),Vector3.left)>.9999f);
        lens.yaw=30;lens.elevation=23;lens.zoom=lens.travel=lens.arm=9.5f;
        pref=new Preferences();Change();pointer=Vector2.zero;
        File.WriteAllText(dir+"/menu.csv",checks.ToString());
    }
    IEnumerator CompareTiming(){
        // One contiguous run. Four adjacent blocks exercise the same pier, bridge and arch.
        string[] modes={"High","Medium","Low","FreeHigh"};
        var outputTimes=new double[8,960];
        for(int slot=0;slot<8;slot++){
            if(slot==4)yield return Travel(true);
            int m=slot%4;pref.quality=m==1?1:m==2?0:2;pref.fixedAngle=m!=3;Apply();
            Arrive();
            for(int j=0;j<64;j++){Draw(1);yield return null;}
            var route=new Route();var hike=new Hike();
            long t=Stopwatch.GetTimestamp();
            for(int i=0;i<960;i++){
                if(InFrontier)hike.Advance(w);else route.Frame(w);
                if(lens.free)lens.Rotate(new Vector2(.75f,.19f*Cos(i*.013f)),0,1/60f,pref.subtle);
                Draw(1);yield return null;
                long endTime=Stopwatch.GetTimestamp();
                outputTimes[slot,i]=(endTime-t)*1000d/Stopwatch.Frequency;t=endTime;
            }
        }
        var timing=new StringBuilder("mode,frame,ms\n");
        for(int m=0;m<8;m++)for(int i=0;i<960;i++)timing.AppendLine($"{(m<4?"":"Frontier-")}{modes[m%4]},{i},{outputTimes[m,i]:F6}");
        File.WriteAllText(dir+"/intervals.csv",timing.ToString());
        string done=$"One bordered pass {Screen.width}x{Screen.height} 8 x 960 intervals";
        File.WriteAllText(dir+"/timing.txt",done);File.WriteAllText(dir+"/done.txt",done);
        Application.Quit();
    }
    const int total=4610;
    static readonly int[] stills={30,108,185,260,332,400,460,500,545,590,635,680,725,770,815,860,930,1010,1060,1090,1120,1160,1199,1200,1220,1240,1247,1252,1260,1280,1300,1320,1360,1400,1439,1470,1510,1540,1570,1590,1615,1640,1660,1685,1710,1730,1755,1780,1800,1839,1870,1950,1990,2020,2070,2120,2170,2220,2310,2430,2520,2570,2620,2660,2695,2720,2748,2756,2795,2840,2855,2862,2870,2901,2954,2966,2971,3016,3034,3055,3120,3193,3209,3213,3219,3226,3238,3310,3410,3449,3500,3550,3625,3700,3770,3840,3910,3990,4060,4130,4200,4250,4320,4369,4414,4425,4440,4460,4500,4550,4600};
    void Cut(float x,float z,float yaw,float pitch,float distance){
        w.Reset(new(x,0,z),yaw);lens.Clear();lens.Stop();lens.yaw=yaw;lens.elevation=pitch;
        lens.zoom=lens.travel=lens.arm=distance;lens.ResetArm();
    }
    // Each shot starts at an authored location, then runs the normal 120 Hz input path.
    void CoastStudy(int i){
        if(i==1840){pref.fixedAngle=true;Apply();Cut(-29,-24,30,40,12);}
        if(i==1930){pref.fixedAngle=false;Apply();Cut(-31,-23,267,14,7);}
        if(i>=1930&&i<2050)lens.yaw=247+(i-1930)*.45f;
        if(i==2050)Cut(31,22,332,21,12);
        if(i>=2050&&i<2190)lens.yaw=332+(i-2050)*.45f;
        if(i==2190)Cut(31,15,52,54,11);
        if(i==2290)Cut(-7,32,6,5,10);
        if(i>=2290&&i<2390)lens.yaw=-20+(i-2290)*.4f;
        if(i==2390)Cut(-31,42,0,6,9);
        if(i>=2390&&i<2490)lens.yaw=-40+(i-2390)*.81f;
        if(i==2490){Cut(13,1,210,9,4.5f);w.Reset(new(13,0,1),50);}
        if(i==2820){Cut(14,1,15,9,5.6f);w.Reset(new(14,0,1),90);}
        if(i==2940){Cut(12,1,9,21,7);w.Reset(new(12,0,1),90);}
        if(i==3000){Cut(13,1,335,13,5);w.Reset(new(13,0,1),90);}
        if(i==3100){Cut(12,1,345,16,6.7f);w.Reset(new(12,0,1),90);}
        if(i==3170){Cut(16,1,341,12,5.3f);w.Reset(new(16,0,1),115);}
        if(i==3300)Cut(-53,-38,200,80,8);
        if(i>=3340&&i<3450){
            lens.elevation=Lerp(80,-55,SmoothStep(0,1,(i-3340)/85f));
            lens.yaw=200+(i-3340)*.95f;
        }
        if(i==3450)Cut(-53,-38,0,-35,7);
        if(i>=4370){
            if(i==4370)Cut(26,13,17,14,6);
            if(i==4480){Cut(16,1,150,9,5);Checks.Spawn(w,8);w.oldPos=w.pos=new Vector3(0,-2.25f,-39);}
            for(int k=0;k<2;k++)w.Drive(i<4414?Vector3.left:i>=4480?Vector3.forward:Vector3.zero,!w.Hanging,i==4550&&k==0,false);
        }else if(i>=3570){
            int k=Min(8,(i-3570)/74);
            int f=i-3570-k*74;
            if(f==0){
                var s=Checks.sites[k];
                Cut(16,1,Atan2(s.dir.x,s.dir.z)*Rad2Deg-36,9,5);
                Checks.Spawn(w,k);
            }
            if(k==3){lens.yaw=Atan2(Checks.sites[k].dir.x,Checks.sites[k].dir.z)*Rad2Deg;lens.elevation=3;}
            if(k==4){lens.yaw=198;lens.elevation=12;}
            if(k==7){lens.yaw=304;lens.elevation=3;}
            if(k==8){
                lens.yaw=354+f*.1f;
                lens.elevation=Lerp(5,-49,SmoothStep(0,1,(f-62)/87f));
            }
            for(int j=0;j<2;j++)w.Drive(Checks.sites[k].dir,true,false,false);
        }else for(int j=0;j<2;j++){
            var move=Vector3.zero;
            if(i>=2600&&i<2680)move=Vector3.right;
            if(i>=2680&&i<2750)move=Walker.Aim(90+(i-2680)*2.5f);
            if(i>=2750&&i<2790)move=Vector3.right;
            if(i>=2830&&i<2890)move=Vector3.right;
            if(i>=3450&&i<3550)move=Vector3.back;
            bool jump=i==2832||i==2850||i==3179||i==3193;
            bool dash=i==2952||i==3110;
            bool hit=i==3010||i==3019||i==3033||i==3119||i==3207;
            w.Drive(move,i>=2680&&i<2820,j==0&&jump,j==0&&dash,j==0&&hit);
        }
        Draw(1);
    }
    void Perform(int i){
        if(i>=1840){CoastStudy(i);return;}
        pointer=Vector2.zero;
        if(i<450&&i%75==0){
            pref.fixedAngle=i%150==0;Apply();
            if(i==0)Cut(-14,-11,30,40,16);
            if(i==150)Cut(-7,-9,30,40,16);
            if(i==300)Cut(-1.5f,-2,30,40,16);
        }
        if(i==450)Cut(-11,4,0,18,11);
        if(i>=500&&i<=860)lens.yaw=i-500;
        if(i==880)Cut(-7,-8.98f,48,10,8);
        if(i>=950&&i<1060){
            lens.yaw=48-(i-950)*.27f;
            lens.elevation=Lerp(-4,27,(i-950)/110f);
        }
        if(i==1060)Cut(20,1,55,24,5.4f);
        if(i>=1060&&i<1200)lens.yaw=55+(i-1060)*.65f;
        if(i==1440){pref.fixedAngle=true;Apply();Cut(-53,-38,30,40,8);}
        if(i==1530){pref.fixedAngle=false;Apply();Cut(-53,-38,335,16,7);}
        if(i>=1540&&i<1750)lens.yaw=335+.37f*(i-1540);
        if(i>=1530)lens.elevation=Lerp(16,6,SmoothStep(0,1,(i-1530)/95f));
        if(i==1200)Cut(22,13,270,5,7);
        if(i>=450){
            float pitch=i>=900&&i<970?-.42f:0;
            lens.Rotate(new(0,pitch),0,1/60f,pref.subtle);
            var move=i>=1200&&i<1270?Vector3.right:i>=1300&&i<1365?Vector3.left:Vector3.zero;
            if(i>=956&&i<1054)move=new Vector3(.49f,0,.87f);
            if(i>=1060&&i<1199)move=Vector3.right;
            for(int k=0;k<2;k++){
                if(i>=1530){
                    bool lower=i>=1620&&i<1690;
                    move=i<1620?(w.Hanging?Vector3.zero:Vector3.back):
                         lower?w.ledgeNormal:w.OnWall?-w.ledgeNormal:Vector3.zero;
                    w.Drive(move,lower,false,false);
                }else w.Drive(move,false,false,false);
            }
        }
        Draw(1);
    }
    float MirrorError(){
        if(!lens.mirror.enabled)return -1;
        float worst=0;
        foreach(var p in new[]{new Vector3(7,10,43),new Vector3(-19,18,51),new Vector3(21,4.68f,16),new Vector3(-1.5f,9,-2)}){
            var a=lens.scene.WorldToViewportPoint(new(p.x,-2.8f-p.y,p.z));
            var b=lens.mirror.WorldToViewportPoint(p);
            if(Abs(a.z)<1)continue;
            worst=Max(worst,Max(Abs(a.x+b.x-1)*lens.n,Abs(a.y-b.y)*lens.h));
        }
        return worst;
    }
    IEnumerator Probes(){
        Cut(-1.5f,-2,30,40,16);
        var probes=new StringBuilder("u,v,occluded\n");
        Vector3 sun=-RenderSettings.sun.transform.forward;
        for(int y=0;y<216;y+=2)for(int x=0;x<384;x+=2){
            var p=new Vector3((x+.5f)*.1f-20,2.1f,(y+.5f)*.1f-14);
            bool hit=Physics.Raycast(p+sun*50,-sun,49.9f,(1<<Site.Solid)|(1<<Site.Tread)|(1<<Site.Roof)|(1<<10));
            probes.AppendLine($"{x},{y},{hit}");
        }
        File.WriteAllText(dir+"/rays.csv",probes.ToString());
        foreach(bool fixedAngle in new[]{true,false}){
            pref.fixedAngle=fixedAngle;Apply();
            debug=8;Draw(1);yield return end;Save(fixedAngle?"sun-fixed":"sun-free");yield return null;
            debug=10;Draw(1);yield return end;Save(fixedAngle?"patch-fixed":"patch-free");yield return null;
        }
        // Test both water planes in open water, including the blend region.
        var water=new StringBuilder("level,eyeY,enabled,weight\n");
        lens.yaw=0;lens.elevation=0;
        foreach(float level in new[]{-1.4f,-.065f})foreach(float height in new[]{-.4f,.11f,.13f,.3f,.56f}){
            Vector3 point=new(0,level+height-1.15f,-40);
            lens.Frame(point,point,1/60f);
            bool sea=level< -1;
            var weights=Shader.GetGlobalVector("_MirrorWeight");
            water.AppendLine($"{level},{lens.scene.transform.position.y:F5},{(sea?lens.mirror:lens.basinMirror).enabled},{(sea?weights.x:weights.y):F6}");
        }
        File.WriteAllText(dir+"/water.csv",water.ToString());
        debug=0;
    }
    IEnumerator Demonstrate(bool record){
        debug=0;
        if(!record){TestMenu();yield return Probes();}else Checks.Obstacles();
        var log=new StringBuilder("frame,page,tick,quality,free,width,height,scale,mirror,basin,cloud,rays,yaw,pitch,actualPitch,arm,zoom,pull,spin,soft,lightX,lightY,lightZ,x,y,z,dashes,attack,state,ghosts,offsetX,offsetY,errX,errY,down,impactAge,camY,relativeY,armRatio,legRatio,shadowVP,fade,fov,seaWeight,mirrorError,nearClip,range,under,reveal,open,blocks,bank,stride,roll,lead,tumble,vertical,bone,brake,foot,hip,phase,age,barrier,waterY,clip\n");
        using var file=record?new FileStream(dir+"/screen.rgb",FileMode.Create,FileAccess.Write,FileShare.Read,1024*1024):null;
        using var overlay=record?File.Create(dir+"/hud.rgb"):null;
        var hud=record?new Texture2D(200,100,TextureFormat.RGB24,false):null;
        var ui=new byte[60000];
        Texture2D frame=null;byte[] pixels=null;
        for(int i=0;i<total;i++){
            Perform(i);
            if(record||Array.IndexOf(stills,i)>=0){
                yield return end;
                if(record){
                    RenderTexture.active=null;
                    hud.ReadPixels(new(1720,980,200,100),0,0,false);
                    hud.GetRawTextureData<byte>().CopyTo(ui);overlay.Write(ui,0,ui.Length);
                    var g=lens.grid;
                    if(!frame||frame.width!=g.width){
                        if(frame)Destroy(frame);
                        frame=new Texture2D(g.width,g.height,TextureFormat.RGB24,false);
                        pixels=new byte[g.width*g.height*3];
                    }
                    RenderTexture.active=g;
                    frame.ReadPixels(new(0,0,g.width,g.height),0,0,false);RenderTexture.active=null;
                    frame.GetRawTextureData<byte>().CopyTo(pixels);file.Write(pixels,0,pixels.Length);
                }
                if(Array.IndexOf(stills,i)>=0)Save($"view-{i:D4}");
            }
            if(!record&&(i==30||i==400||i==545||i==930||i==1120||i==1470||i==1685)){
                // Re-render the exact same matrices and pose for all material diagnostics.
                yield return null;Shader.SetGlobalFloat("_DebugField",9);yield return end;Save($"shafts-{i}");
                yield return null;Shader.SetGlobalFloat("_DebugField",11);yield return end;Save($"regions-{i}");
                yield return null;Shader.SetGlobalFloat("_DebugField",12);yield return end;Save($"base-{i}");
                debug=0;
            }
            var l=lens;var c=l.scene;var cell=l.lightCell;
            float pitch=Asin(Clamp(-c.transform.forward.y,-1,1))*Rad2Deg;
            log.AppendLine($"{i},{page},{w.tick},{pref.quality},{l.free},{l.grid.width},{l.grid.height},{l.scale},{l.mirror.enabled},{l.basinMirror.enabled},{Shader.GetGlobalFloat("_Cloud")},{Shader.GetGlobalFloat("_Rays")},{l.LiveYaw:F5},{l.LivePitch:F4},{pitch:F4},{l.arm:F4},{l.travel:F4},{l.obstructed},{l.spin:F5},{l.softness:F6},{cell.x},{cell.y},{cell.z},{w.pos.x:F5},{w.pos.y:F5},{w.pos.z:F5},{w.dashes},{w.attack},{w.state},{io.GhostCount},{l.offset.x},{l.offset.y},{l.error.x:F7},{l.error.y:F7},{io.needleDown:F5},{w.ImpactAge},{c.transform.position.y:F5},{c.transform.position.y-w.pos.y:F5},{io.armReach:F7},{io.reachRatio:F7},{Shader.GetGlobalMatrix("_SunVP").GetHashCode()},{Shader.GetGlobalFloat("_IoFade"):F5},{c.fieldOfView},{Shader.GetGlobalVector("_MirrorWeight").x:F6},{MirrorError():F6},{c.nearClipPlane:F3},{l.eyeRange:F6},{Shader.GetGlobalFloat("_EyeUnderwater")},{l.reveal:F3},{l.open:F3},{w.blocks},{w.bank:F3},{io.armStride:F4},{w.Roll:F4},{w.turnLead:F3},{Io.Pitch(w):F4},{w.vertical:F4},{io.maxBone:F8},{w.brake:F4},{io.footRoll:F3},{io.hipRoll:F3},{w.ActionPhase:F3},{w.attackAge},{w.barrier},{Shader.GetGlobalFloat("_LocalWaterY")},{(l.free&&Physics.CheckSphere(c.transform.position,.12f,Site.Barriers|(1<<Site.Roof)|(1<<Site.Tread)))}");
            yield return null;
        }
        File.WriteAllText(dir+"/camera.csv",log.ToString());
        if(record){
            file.Flush();overlay.Flush();
            File.WriteAllText(dir+"/done.txt",$"show {Screen.width}x{Screen.height} {total} frames");
            Application.Quit();
        }
    }
}
