using UnityEngine;
using System.IO;
using System.Collections;
using System.Text;
using static UnityEngine.Mathf;

public partial class Crossing {
    readonly RaycastHit[] bedHits=new RaycastHit[24];
    float BedAt(Vector3 p){
        int n=Physics.RaycastNonAlloc(new Vector3(p.x,38,p.z),Vector3.down,bedHits,48,1<<Site.Tread);
        for(int j=0;j<n;j++)if(bedHits[j].collider.name.StartsWith("Watershed"))return bedHits[j].point.y;
        return -5.5f;
    }
    IEnumerator ReliefViews(){
        yield return Travel(true);
        File.WriteAllText(dir+"/facets.csv",valley.facetReport);
        File.WriteAllText(dir+"/groves.csv",valley.treeLog.ToString());
        var views=new StringBuilder("view,ok,x,y,z,free,opening,reveal,eyeClearance\n");
        IEnumerator Shot(string label,float x,float z,float yaw=30,float pitch=40,float arm=0,bool grey=false){
            pref.fixedAngle=arm==0;Apply();Cut(x,z,yaw,pitch,arm==0?10:arm);
            for(int i=0;i<42;i++)w.Drive(Vector3.zero,false,false,false);
            for(int i=0;i<20;i++)Draw(1);
            yield return end;Save(label);
            var eye=lens.scene.transform.position;
            views.AppendLine($"{label},{Abs(w.pos.x-x)<.7f&&Abs(w.pos.z-z)<.7f},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{lens.free},{lens.open:F2},{lens.reveal:F2},{eye.y-BedAt(eye):F3}");
            yield return null;
            if(grey){
                Shader.SetGlobalFloat("_Neutral",1);Draw(1);
                foreach(var key in new[]{"_Lines","_Reflect","_Rays","_Cloud","_Quant"})Shader.SetGlobalFloat(key,0);
                yield return end;Save(label+"-values");yield return null;
                Shader.SetGlobalFloat("_Neutral",0);Draw(1);Shader.SetGlobalFloat("_Quant",0);
                yield return end;Save(label+"-light");yield return null;
            }
        }
        yield return Shot("crest",-22,68,0,21,8,true);
        yield return Shot("north",-22,69,30,40,0,true);
        yield return Shot("down",-22,54,180,16,10,true);
        yield return Shot("up",-22,46,0,10,8);
        yield return Shot("snowfield",-15,51,30,40,0,true);
        yield return Shot("bridge",-22,44);
        yield return Shot("granite",-37,36,270,13,9);
        yield return Shot("foot",-24,27,265,5,7);
        yield return Shot("step",-13,23,30,40,0,true);
        yield return Shot("ledge",-41,42);
        yield return Shot("cliff",-7,61,90,15,9);
        yield return Shot("shore",32,-30,164,5,8,true);
        yield return Shot("sea",34,-46,164,6,10);
        yield return Shot("horizon",24,-20,162,1,6);
        yield return Shot("summit",-22,60,163,4,15);
        yield return Shot("forest",-19,1,65,8,12);
        yield return Shot("clearing",21.66f,14.12f);
        yield return Shot("west",-11,-2);
        yield return Shot("bank",-6,5,90,19,9);
        File.WriteAllText(dir+"/views.csv",views.ToString());
        var tests=new StringBuilder("x,z,dx,dz,startY,minGap,maxBurial,buriedTicks,wetUnderLand,endX,endY,endZ,state,travel,recoveries,mode\n");
        void Walk(float x,float z,Vector3 dirn,int mode){
            if(!w.Reset(new(x,0,z),0))return;
            var start=w.pos;int bad=0,wet=0,rev=w.recoveries;
            float gap=100;
            for(int i=0;i<380;i++){
                w.Drive(dirn,true,mode==1&&i==48,mode==2&&i==50,mode==1&&i==85);
                float y=BedAt(w.pos);
                gap=Min(gap,w.pos.y-y);
                if(y-w.pos.y>.03f)bad++;
                if(w.Wet&&y>Walker.Water(w.pos)+.01f)wet++;
            }
            tests.AppendLine($"{x},{z},{dirn.x},{dirn.z},{start.y:F3},{gap:F4},{Max(0,-gap):F4},{bad},{wet},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{w.state},{Vector3.Distance(start,w.pos):F2},{w.recoveries-rev},{mode}");
        }
        for(int mode=0;mode<3;mode++){
            for(int x=-40;x<=2;x+=3)Walk(x,67,Vector3.forward,mode);
            for(int z=29;z<=68;z+=3){
                Walk(-12,z,Vector3.right,mode);Walk(9,z,Vector3.left,mode);
                Walk(-32,z,Vector3.left,mode);
            }
            Walk(-22,56,Vector3.back,mode);Walk(-22,46,Vector3.forward,mode);
            Walk(-14,40,Vector3.left,mode);Walk(34,-54,Vector3.forward,mode);
        }
        File.WriteAllText(dir+"/walks.csv",tests.ToString());
        yield return TraverseRelief();
        File.WriteAllText(dir+"/done.txt","Relief study complete");
        Application.Quit();
    }
    IEnumerator TraverseRelief(){
        pref.fixedAngle=false;Apply();
        // Isolate crown motion. Keep the camera, actor, grass, sea and sky fixed.
        Cut(-19,1,65,8,12);
        for(int j=0;j<25;j++)Draw(1);
        for(int i=0;i<3;i++){
            Draw(1);Shader.SetGlobalFloat("_WindPhase",i==1?1.3f:0);
            yield return end;Save("wind"+i);yield return null;
        }
        var trace=new StringBuilder("frame,x,y,z,state,ground,clearance,eyeClearance,wet,opening\n");
        var tex=new Texture2D(480,270,TextureFormat.RGB24,false);
        using(var frames=File.Create(dir+"/motion.rgb")){
            for(int i=0;i<960;i++){
                int t=i%240;
                if(i==0)Cut(-19,1,65,8,12);
                if(i==240)Cut(-22,56,180,24,7);
                if(i==480)Cut(-22,66.5f,0,37,5.7f);
                if(i==720)Cut(23,-21,165,6,8);
                if(t==0){io.ResetPose(w);for(int j=0;j<30;j++){w.Drive(Vector3.zero,false,false,false);Draw(1);}}
                var input=i<240?Vector3.zero:i<480?Vector3.back:i<720?Vector3.forward:Vector3.zero;
                if(i>=720)lens.yaw=154+19*SmoothStep(0,1,t/239f);
                for(int j=0;j<2;j++)w.Drive(input,i>=240&&i<720,false,false);
                Draw(1);yield return end;
                float bed=BedAt(w.pos);
                var eye=lens.scene.transform.position;
                trace.AppendLine($"{i},{w.pos.x:F3},{w.pos.y:F3},{w.pos.z:F3},{w.state},{bed:F4},{w.pos.y-bed:F4},{eye.y-BedAt(eye):F4},{w.Wet},{lens.open:F2}");
                RenderTexture.active=lens.grid;
                tex.ReadPixels(new(0,0,480,270),0,0,false);RenderTexture.active=null;
                var data=tex.GetRawTextureData<byte>();
                data.CopyTo(buffer);frames.Write(buffer,0,buffer.Length);
                if(t%60==0||t==239)File.WriteAllBytes(dir+$"/motion{i:D3}-native.png",tex.EncodeToPNG());
                yield return null;
            }
        }
        Destroy(tex);
        File.WriteAllText(dir+"/motion.csv",trace.ToString());
        // Sweep from the sea back into the headland, including the former breach height.
        var sweep=new StringBuilder("x,z,actorY,eyeY,terrain,clearance\n");
        for(int x=-31;x<=-4;x+=3){
            if(!w.Reset(new Vector3(x,0,67),0))continue;
            lens.Clear();
            for(int t=0;t<420;t++){
                w.Drive(Vector3.forward,true,t==42,false,t==80);
                if(t%3!=0)continue;
                lens.yaw=180+Sin(t*.05f)*45;lens.elevation=-45+95*Repeat(t/170f,1);
                Draw(1);var eye=lens.scene.transform.position;float bed=BedAt(eye);
                sweep.AppendLine($"{x},{w.pos.z:F3},{w.pos.y:F4},{eye.y:F4},{bed:F4},{eye.y-bed:F4}");
            }
        }
        File.WriteAllText(dir+"/eyes.csv",sweep.ToString());
    }
    readonly byte[] buffer=new byte[480*270*3];
}
