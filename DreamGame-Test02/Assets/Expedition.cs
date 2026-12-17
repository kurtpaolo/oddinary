using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections;
using static UnityEngine.Mathf;

public partial class Crossing {
    class Hike {
        static readonly Vector2[] marks={
            new(-18,1.8f),new(-14,1),new(-9,0),new(0,0),new(10,0),
            new(18,-12),new(28,-27),new(28,-37),new(28,-49),new(31,-47),
            new(30,-36),new(28,-27),new(10,0),new(-10,0),new(-17,2),
            new(-22,0),new(-22,14),new(-22,24),new(-22,33),new(-22,45),
            new(-22,56),new(-22,60.6f)};
        public int stop,still,age;
        public bool Done=>stop==marks.Length;
        public void Advance(Walker actor){
            age++;
            for(int j=0;j<2;j++){
                Vector3 move=Vector3.zero;
                if(!Done){
                    var p=marks[stop];var delta=new Vector3(p.x-actor.pos.x,0,p.y-actor.pos.z);
                    if(delta.magnitude<.39f){stop++;age=0;}
                    else move=delta.normalized;
                }else still++;
                actor.Drive(move,true,false,false);
            }
        }
    }
    void HikeCamera(Hike path){
        int k=path.stop;
        bool grid=k<=2||k==6||k==7||k==13||k==16||k==18;
        if(pref.fixedAngle!=grid){pref.fixedAngle=grid;Apply();}
        float yaw=k<5?75:k<9?156:k<12?358:k<16?282:k<21?12:152;
        float pitch=k<5?13:k<8?17:k==9?-29:k<11?6:k<16?21:k<21?11:14;
        if(path.Done){yaw=146+9*Sin(path.still/92f);pitch=19;}
        lens.yaw=MoveTowardsAngle(lens.yaw,yaw,1.7f);
        lens.elevation=MoveTowards(lens.elevation,pitch,.85f);
        lens.travel=lens.zoom=MoveTowards(lens.travel,path.Done?16:8,.055f);
    }
    void ActionReel(int i){
        if(i==0){pref.fixedAngle=false;Apply();Cut(-30,-24,263,11,10);}
        if(i==90||i==1180)Click(MenuBox);
        if(i==120||i==1210)Click(PauseItem(1));
        if(i==195||i==1280){Click(TravelBox(i==195?1:0));return;}
        if(i==260){Cut(-24,0,195,8,4.5f);w.Reset(new(-24,0,0),42);}
        if(i==530||i==880){Cut(-25,0,348,12,5.7f);w.Reset(new(-25,0,0),90);}
        if(i==630||i==752){Cut(-23,0,321,15,6.4f);w.Reset(new(-23,0,0),93);}
        if(i==972){Cut(-23,0,346,14,5.9f);w.Reset(new(-23,0,0),107);}
        if(i==1090)Cut(-22,30,345,13,8);
        if(!Paused)for(int j=0;j<2;j++){
            Vector3 d=Vector3.zero;
            if(i>=325&&i<445)d=Vector3.right;
            if(i>=445&&i<469)d=Walker.Aim(90+(i-445)*3.6f);
            if(i>=469&&i<500)d=Vector3.forward;
            if(i>=539&&i<587)d=Vector3.right;
            bool jump=i==542||i==558||i==980||i==995;
            bool hit=i==655||i==681||i==709||i==780||i==789||i==804||i==928||i==1008;
            bool dash=i==888||i==919;
            w.Drive(d,i>=410&&i<530,jump&&j==0,dash&&j==0,hit&&j==0);
        }
        Draw(1);
    }
    IEnumerator Expedition(){
        bool preview=task=="preview"||task=="scout";
        if(task=="frontier"||task=="scout")yield return Travel(true);
        if(task=="preview"||task=="actions")yield return Film(false,preview);
        if(preview){
            if(!InFrontier)yield return Travel(true);
            File.WriteAllText(dir+"/facets.csv",valley.facetReport);
            File.WriteAllText(dir+"/planting.csv",valley.planting);
            for(int k=0;k<2;k++){
                pref.fixedAngle=k==0;Apply();debug=8;Draw(1);yield return end;Save("sun"+k);yield return null;
            }
            pref.fixedAngle=true;Apply();for(int j=0;j<24;j++){Draw(1);yield return null;}debug=4;Draw(1);yield return end;Save("palette");yield return null;
            for(int j=0;j<45;j++)w.Drive(Vector3.zero,false,false,false);
            debug=2;Draw(1);yield return end;Save("mask");yield return null;debug=0;
            FrontierTests();
            for(int k=0;k<9;k++){
                pref.fixedAngle=k==1;Apply();
                switch(k){
                    case 0:Cut(-17,2,65,4,10);break;
                    case 1:Cut(-22,24,30,40,9);break;
                    case 2:Cut(0,-6,0,13,10);break;
                    case 3:Cut(-23,31,34,7,11);break;
                    case 4:Cut(-22,42,267,25,12);break;
                    case 5:Cut(34,-40,185,9,8);break;
                    case 6:Cut(-22,60,163,4,15);break;
                    case 7:Cut(-22,3,0,80,6);break;
                    default:Cut(-23,21,0,8,10);break;
                }
                for(int i=0;i<22;i++){Draw(1);yield return null;}
                yield return end;Save("region"+k);yield return null;
            }
            Arrive();
        }
        if(preview||task=="frontier")yield return Film(true,preview);
        File.WriteAllText(dir+"/done.txt",task+" complete");
        Application.Quit();
    }
    void FrontierTests(){
        var log=new StringBuilder("test,pass,detail\n");
        void Test(string name,bool pass)=>log.AppendLine($"{name},{pass},{w.state} at {w.pos.x:F3} {w.pos.y:F3} {w.pos.z:F3}");
        Test("spawn",w.Valid(w.pos)&&Abs(w.pos.x+22)<.01f);
        bool flip=false,slam=false,dash=false;int hits=0;
        for(int i=0;i<650;i++){
            if(i==150||i==300||i==500)Arrive();
            w.Drive(Vector3.zero,false,i==0||i==32||i==500,i==154||i==306,i==173||i==383||i==397||i==431||i==540);
            flip|=w.Tucked;slam|=w.Slamming&&w.ImpactAge>=0;dash|=w.Dashing;hits|=1<<w.attack;
        }
        Test("jump and flip",flip);Test("slam",slam);Test("dash",dash);Test("attacks 1-5",(hits&62)==62);
        foreach(var p in new[]{new Vector3(0,-1.4f,0),new Vector3(-22,6.65f,39)}){
            bool bed=Site.ProbeNear(p,p.y,.19f,out var h)&&h.point.y<p.y;
            Test("underpass "+p.z,bed&&Site.Probe(p,out var top)&&top.point.y>h.point.y+1.76f);
        }
        w.Reset(new(-22,0,22),90);
        for(int i=0;i<145;i++)w.Drive(Vector3.right,true,false,false);
        Test("stone cheek",w.blocks>0&&w.pos.x< -19.4f);
        // Probe the inner foot of the west escarpment for a reachable granite wall.
        bool grip=false,mantle=false;
        for(int z=18;z<=54&&!mantle;z+=2){
            if(!w.Reset(new(-23,0,z),270))continue;
            for(int j=0;j<570;j++){
                bool pressing=w.blocks>0&&!w.OnWall&&!w.Hanging&&w.state==Walker.State.Grounded;
                w.Drive(w.OnWall||w.Hanging?-w.ledgeNormal:Vector3.left,false,pressing,false);
                grip|=w.OnWall;
                if(w.Climbing){mantle=true;break;}
            }
        }
        Test("climb granite",grip);Test("mantle",mantle);
        File.WriteAllText(dir+"/region-tests.csv",log.ToString());
    }
    IEnumerator Film(bool hike,bool preview){
        var path=new Hike();
        var log=new StringBuilder("frame,page,region,free,width,height,offsetX,offsetY,x,y,z,state,stop,attack,phase,hip,torque,ghosts,roll,bank,brake,lead,armRatio,legRatio,errX,errY,camY,water,under,clip,blocks,flip,open,reveal\n");
        using var file=preview?null:File.Create(dir+"/screen.rgb");
        using var hudFile=preview?null:File.Create(dir+"/hud.rgb");
        var hud=new Texture2D(200,100,TextureFormat.RGB24,false);
        var ui=new byte[60000];byte[] pixels=null;Texture2D frame=null;
        int i=0;
        for(;i<(hike?5200:1360);i++){
            if(hike){
                HikeCamera(path);path.Advance(w);Draw(1);
                if(path.still>520||path.age>635)break;
            }else{
                ActionReel(i);
                if(travelling){while(travelling)yield return null;Draw(1);}
            }
            bool sample=hike?i%80==0:i%40==0||i==466||i==477||i==506||i==570||i==659||i==663||i==685||i==689||i==715||i==720||i==900||i==935||i==1021||i==199||i==1285;
            bool pose=!hike&&((i>=650&&i<=745)||(i>=910&&i<947)||(i>=1005&&i<1040)||(i>=440&&i<=550&&i%6==0));
            var g=lens.grid;
            bool menu=Paused;
            int width=menu?1920:g.width,height=menu?1080:g.height;
            if(!preview||sample||pose){
                yield return end;
                if(!preview){
                    RenderTexture.active=null;hud.ReadPixels(new(1720,980,200,100),0,0,false);
                    hud.GetRawTextureData<byte>().CopyTo(ui);hudFile.Write(ui,0,ui.Length);
                    if(!frame||frame.width!=width){
                        if(frame)Destroy(frame);
                        frame=new Texture2D(width,height,TextureFormat.RGB24,false);pixels=new byte[width*height*3];
                    }
                    RenderTexture.active=menu?null:g;
                    frame.ReadPixels(new(0,0,width,height),0,0,false);RenderTexture.active=null;
                    frame.GetRawTextureData<byte>().CopyTo(pixels);file.Write(pixels,0,pixels.Length);
                }
                if(sample||pose&&preview)Save($"{(preview?hike?"hill":"act":"view-")}{i:D4}");
            }
            var c=lens.scene.transform.position;
            bool clip=lens.free&&Physics.CheckSphere(c,.12f,Site.Barriers|(1<<Site.Roof)|(1<<Site.Tread));
            log.AppendLine($"{i},{page},{(InFrontier?2:1)},{lens.free},{width},{height},{lens.offset.x},{lens.offset.y},{w.pos.x:F4},{w.pos.y:F4},{w.pos.z:F4},{w.state},{path.stop},{w.attack},{w.ActionPhase:F4},{io.hipYaw:F3},{w.Torque():F3},{io.GhostCount},{io.hipRoll:F3},{w.bank:F3},{w.brake:F3},{w.turnLead:F3},{io.armReach:F7},{io.reachRatio:F7},{lens.error.x:F5},{lens.error.y:F5},{c.y:F4},{Walker.Water(c):F4},{Shader.GetGlobalFloat("_EyeUnderwater")},{clip},{w.blocks},{w.Tucked},{lens.open:F4},{lens.reveal:F4}");
            yield return null;
        }
        string label=preview?hike?"hill":"act":"camera";
        File.WriteAllText(dir+"/"+label+".csv",log.ToString());
        UnityEngine.Debug.Log($"QA {label} frames {i} stop {path.stop} position {w.pos}");
        if(frame)Destroy(frame);Destroy(hud);
    }
}
