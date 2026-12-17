using UnityEngine;
using static UnityEngine.Mathf;

// Reuse one world-space strip buffer and six actual snapshots of the animated skin.
public sealed class Silk {
    const int ice=0xa8f6ff,white=0xeef5fa,ruby=0xdf3648,gold=0xffdf9e;
    readonly Forms ink=new(){kind=2};
    readonly Mesh mesh;
    readonly GameObject stream;
    sealed class Ghost {
        public Mesh shape;
        public GameObject obj;
        public Material mat;
        public int birth=-999;
    }
    readonly Ghost[] ghosts=new Ghost[6];
    Vector3 right,sky;
    Lens lens;
    public int Visible;
    public float Spacing;
    int revision=-1,serial=-1,cycle=-1,captured;
    Vector3 previous;
    public Silk(){
        stream=ink.Make("Astral threads",0,null,false);
        mesh=stream.GetComponent<MeshFilter>().sharedMesh;mesh.MarkDynamic();
        for(int i=0;i<ghosts.Length;i++){
            var o=ink.Make("Silk echo "+i,20,null,false);
            var shape=o.GetComponent<MeshFilter>().sharedMesh;
            var m=new Material(Resources.Load<Shader>("Echo"));
            o.GetComponent<Renderer>().sharedMaterial=m;
            ghosts[i]=new Ghost{obj=o,shape=shape,mat=m};
            o.SetActive(false);
        }
    }
    void Streak(Vector3 a,Vector3 b,Vector3 offset,int color){
        var v=offset*.5f;ink.Face(a-v,b-v,b+v,a+v,color,color);
    }
    void Pixel(Vector3 p,int color){
        float q=lens.UnitAt(p);
        Streak(p-right*(q*.5f),p+right*(q*.5f),sky*q,color);
    }
    void Sparks(Vector3 p,Vector3 d,int count,float phase,float reach){
        if(phase<0||phase>=1)return;
        for(int i=0;i<count;i++){
            float a=2*PI*i/count;
            Vector3 v=Quaternion.Euler(0,a*Rad2Deg,0)*d;
            var q=p+(v*(.34f+.56f*phase)+Vector3.up*(.41f*Sin(PI*phase)+.28f*Sin(a*4.7f)))*reach;
            Pixel(q,i%3==0?gold:i%3==1?ice:white);
        }
    }
    void Crescent(Vector3 p,Vector3 forward,float t,int sign,float tilt,float sweep,float size){
        float front=Clamp01((t-.25f)/.18f),tail=Clamp01((t-.43f)/.43f);
        if(front<=tail)return;
        Vector3 Point(float u){
            var flat=Quaternion.AngleAxis(sign*(u*180-65),Vector3.up)*forward;
            return Quaternion.AngleAxis(tilt,forward)*flat;
        }
        for(int i=0;i<40;i++){
            float t0=i/40f,t1=(i+1)/40f;
            float a=Lerp(tail,front,t0),b=Lerp(tail,front,t1);
            var l=Point(a);var r=Point(b);
            float w=.36f*Pow(Sin(PI*(i+.5f)/40),.67f)*Clamp01((front-tail)*2);
            float x=size+.08f*Sin(a*PI*2),y=size+.08f*Sin(b*PI*2);
            void Stripe(float inside,float outside,int color){
                ink.Face(p+l*(x+inside),p+r*(y+inside),p+r*(y+outside),p+l*(x+outside),color,color);
            }
            Stripe(-w,-.33f*w,ruby);Stripe(-.33f*w,.25f*w,ice);Stripe(.25f*w,.64f*w,white);
            if(i>5&&i<34){
                Stripe(-w-.21f,-w-.16f,sign==1?ice:ruby);
                if(sweep==160){
                    Vector3 Wisp(Vector3 radial,float u)=>p+radial*(size+.165f*Cos(u*PI*4))+
                        Vector3.up*(.22f*Sin(u*PI*4)+.26f*sign);
                    Streak(Wisp(l,a),Wisp(r,b),sky*.082f,sign>0?white:ruby);
                }
            }
            if(i%5==0)Pixel(p+l*(x+w+.09f),gold);
        }
    }
    void Crosscut(Vector3 p,Vector3 dir,float t){
        // Two ribbons cross in front of the grip, each on its own rising arc.
        // Keep opposite slopes legible even at grazing bearings.
        // Each strand curves in depth toward the end of the thrust.
        Vector3 side=Vector3.Slerp(right,Vector3.Dot(right,dir)>0?dir:-dir,.18f);
        float sweep=Clamp01((t-.27f)/.16f),fade=1-SmoothStep(0,1,(t-.56f)*4);
        if(sweep<=0||fade<=0)return;
        for(int sign=-1;sign<=1;sign+=2){
            Vector3 At(float u)=>p+dir*(1.28f-.35f*u*u)+side*(sign*.91f*u)+Vector3.up*(1.12f*u+.34f);
            for(int i=0;i<28;i++){
                float u=-1+2*sweep*i/28f;
                var a=At(u);var b=At(u+2*sweep/28);
                var edge=(Vector3.up-side*(sign*.82f))*(.187f*fade*Sqrt(1-u*u));
                Streak(a,b,edge,sign>0?ruby:ice);
                Streak(a+edge*.6f,b+edge*.6f,edge*.46f,white);
            }
        }
    }
    void Shock(Vector3 p,Vector3 side,float radius,float w,int color){
        Vector3 Point(int i)=>side*Cos(PI*i/16)+Vector3.up*Sin(PI*i/16);
        for(int i=0;i<32;i++){
            var l=Point(i);var r=Point(i+1);
            ink.Face(p+l*radius,p+r*radius,p+r*(radius-w),p+l*(radius-w),color,color);
        }
    }
    void Pierce(Vector3 p,Vector3 dir,float t){
        if(t<=0||t>.96f)return;
        var side=Vector3.Cross(Vector3.up,dir);
        float charge=SmoothStep(0,1,t*5),fade=1-SmoothStep(0,1,(t-.51f)*2.26f);
        var tip=p+dir*(2.6f*charge);
        for(int i=0;i<12;i++){
            Vector3 Rad(int j)=>side*Cos(PI*j/6)+Vector3.up*Sin(PI*j/6);
            int c=i%3==0?ice:white;
            ink.Tri(p+Rad(i)*(.178f*fade),p+Rad(i+1)*(.178f*fade),tip,c,c);
        }
        for(int s=-1;s<=1;s+=2){
            Vector3 At(float u){
                float a=u*PI*3.4f+t*9;
                return Vector3.Lerp(p,tip,u)+s*(side*Cos(a)+Vector3.up*Sin(a))*(.32f*fade*(1-.47f*u));
            }
            for(int i=0;i<38;i++)Streak(At(i/38f),At((i+1)/38f),sky*(.089f*fade),s==1?ruby:ice);
        }
        Shock(p+dir*(1.57f*charge),side,.37f+t*1.1f,.141f*fade,ice);
        Shock(p+dir*(1.19f*charge),side,.22f+t*.81f,.136f*fade,ruby);
        Sparks(tip,dir,21,(t-.17f)*1.32f,1.07f);
    }
    void Ripple(Vector3 origin,float radius,float width,int tint){
        for(int i=0;i<36;i++){
            var a=Walker.Aim(i*10);var b=Walker.Aim(i*10+10);
            ink.Face(origin+a*radius,origin+b*radius,origin+b*(radius-width),origin+a*(radius-width),tint,tint);
        }
    }
    struct Wake {public Vector3 p;public int born;}
    readonly Wake[] wakes=new Wake[24];
    int wakeIndex,lastWake=-1000,trailRevision=-1;
    float travelled;
    public int Emissions=>wakeIndex;
    public Vector3 Anchor=>wakeIndex>0?wakes[(wakeIndex-1)%wakes.Length].p:Vector3.zero;
    public void Advance(Walker w){
        if(w.revision!=trailRevision){
            wakeIndex=0;travelled=0;lastWake=-1000;trailRevision=w.revision;
        }
        if(w.state!=Walker.State.Swimming){travelled=0;return;}
        var delta=Vector3.ProjectOnPlane(w.pos-w.oldPos,Vector3.up);
        travelled+=delta.magnitude;
        if(travelled<.35f)return;
        travelled-=.35f;
        var p=w.pos-delta.normalized*travelled;p.y=Walker.Water(p)+.041f;
        wakes[wakeIndex++%wakes.Length]=new Wake{born=w.tick,p=p};lastWake=w.tick;
    }
    void Trail(Walker w){
        for(int j=0;j<Min(wakeIndex,wakes.Length);j++){
            var drop=wakes[j];
            float u=(w.tick-drop.born)/90f;
            if(u>=1)continue;
            for(int l=0;l<2;l++){
                float r=.15f+.92f*u-.21f*l;
                if(r<.13f)continue;
                for(int i=0;i<32;i++){
                    if(Repeat(i*.618f+j*.27f+l*.41f,1)<.08f+.9f*u+.18f*l)continue;
                    var a=Walker.Aim(i*11.25f+17*j);var b=Walker.Aim((i+1)*11.25f+17*j);
                    float thick=(.066f-.031f*u)*(1-.25f*l);
                    ink.Face(drop.p+a*r,drop.p+b*r,drop.p+b*(r-thick),drop.p+a*(r-thick),u<.38f?ice:0x4ac6d4,ice);
                    if(i%11==0&&u<.67f)Pixel(drop.p+a*(r+.095f),white);
                }
            }
        }
        float t=(w.tick-w.breachTick)/54f;
        if(t>=1)return;
        Ripple(w.breachPoint,.26f+1.44f*t,.108f*(1-t),ice);
        for(int i=0;i<17;i++){
            var a=Walker.Aim(360*i/17f);
            var tip=w.breachPoint+a*(.28f+t*.74f)+Vector3.up*Sin(PI*t)*(.35f+.17f*Sin(21*i));
            if(t<.52f)Streak(tip,tip-Vector3.up*.20f,right*.057f,white);
            else Pixel(tip,ice);
        }
    }
    void Impact(Walker w){
        if(w.Diving&&w.attackAge>=9){
            for(int strand=0;strand<2;strand++)for(int j=0;j<25;j++){
                Vector3 Swirl(float u)=>w.pos+Vector3.up*(.24f+u*1.83f)+Walker.Aim(180*strand+520*u-1600*w.clock)*(.31f+.25f*u);
                Streak(Swirl(j/25f),Swirl((j+1)/25f),right*.043f,ice);
            }
            for(int i=0;i<11;i++){
                float t=Repeat(w.clock*5+i*.368f,1);
                var origin=w.pos+Walker.Aim(i*138)*(.43f+.13f*Sin(i))+Vector3.up*(.3f+t*1.61f);
                Streak(origin,origin+Vector3.up*(.22f+t*.61f),right*.055f,i%3==0?white:ice);
            }
        }
        float t01=w.ImpactAge/72f;
        if(t01<0||t01>=1)return;
        float phase=t01*5.8f,remain=1-t01;
        float radius=.25f+2.95f*(1-remain*remain);
        var center=w.slamCenter+Vector3.up*.095f;
        if(t01<.48f)for(int i=0;i<28;i++){
            float u=t01/.48f;var ray=Walker.Aim(i*137.5f);
            var stone=center+ray*(.4f+u*(1.7f+.58f*Sin(i)))+Vector3.up*(4*u*(1-u)*(.41f+.31f*Cos(i)));
            Streak(stone,stone+ray*.12f,sky*.077f,i%3==0?0x788da8:white);
            if(i%3==1)Streak(center+ray*.12f,center+ray*(1.15f+.42f*Cos(i)),right*.057f,gold);
        }
        Vector3 Curl(float a,int layer,float k){
            float r=radius*(1+.16f*Sin(3*a+phase)+.11f*Cos(5*a-1.7f*phase)+.07f*Sin(8*a));
            if(layer>0)r*=.11f+.79f*k;
            return center+new Vector3(r*Sin(a),.12f*(1+Sin(a*4+phase))+.16f*k*remain,r*Cos(a));
        }
        for(int j=0;j<=3;j++){
            int n=j==0?120:57;
            for(int i=0;i<n;i++){
                float u=i/(float)n,v=(i+1f)/n;
                float twist=j==0?2*PI:4.52f;
                float a=j==0?0:2*PI*j/3+phase;
                float fade=Clamp01((t01-.36f)*1.56f);
                if(Repeat(.31f*Sin(i*.33f+j)+.08f*i,1)<fade)continue;
                var l=Curl(a+twist*u,j,u);var r=Curl(a+twist*v,j,v);
                float width=(j==0?.176f:.104f*Sin(PI*u))*Pow(remain,.67f);
                var d0=(l-center).normalized*width;var d1=(r-center).normalized*width;
                int c=j==0?white:j==2?0xd0e0ec:ice;
                ink.Face(l,r,r-d1,l-d0,c,c);
                if(j==0&&Sin(u*31+phase)>.05f)ink.Face(l-d0,r-d1,r-1.6f*d1,l-1.6f*d0,ice,ice);
                if(j==0&&i%9==0)Pixel(l+d0,ice);
            }
        }
    }
    void Spray(Walker w){
        float age=(w.tick-w.waterEntry)*Walker.dt;
        if(age<.83f){
            var hit=w.splashPoint+Vector3.up*.043f;
            float energy=Min(1.34f,w.impact/14);
            for(int j=0;j<3;j++){
                float t=(age-.065f*j)*1.5f;
                if(t>0&&t<1)Ripple(hit,(.18f+t*2.46f)*(.43f+energy),.116f*(1-t),j==0?white:ice);
            }
            for(int j=0;j<28;j++){
                var ray=Walker.Aim(j*360f/28);float apex=(.12f+energy*1.92f)*(.77f+.23f*Sin(j*27));
                float k=Clamp01(age*(1.41f+.39f*Sin(j*19)));
                var foot=hit+ray*(.24f+k*.84f);
                var crown=foot+Vector3.up*(4*k*(1-k)*apex);
                if(k<.6f)Streak(Vector3.Lerp(foot,crown,k),crown,right*((.16f-.19f*k)*(.44f+energy)),j%2==0?ice:white);
                if(k<1)Pixel(crown+Vector3.up*(.15f+.22f*energy),ice);
            }
        }
        if(!w.Wet&&!w.Wading)return;
        var p=w.pos;p.y=Walker.Water(p)+.046f;

        float speed=w.Wet?w.swimRate:Clamp01(w.speed/4);
        if(w.Wading&&speed>.04f)Ripple(p,.17f+Repeat(w.clock*1.44f,.55f),.063f,ice);
        if(w.Wet&&w.pos.y<p.y-1.16f){
            // Project rising droplets along the fixed view ray to the water's visible face.
            for(int j=0;j<12;j++){
                float fraction=Repeat(w.clock*.93f+j*.317f,1);
                var bubble=w.pos+Walker.Aim(j*135)*(.35f+.55f*fraction);
                bubble.y=Lerp(w.pos.y+.45f,p.y,fraction);
                var view=lens.scene.transform.forward;
                if(view.y>-.08f){Pixel(bubble,ice);continue;}
                Pixel(bubble+view*((p.y-bubble.y)/view.y),j%4==0?white:ice);
            }
        }
    }
    public void Paint(Walker w,SkinnedMeshRenderer skin,Vector3 eye,Lens camera,Vector3 edge){
        lens=camera;right=lens.scene.transform.right;sky=lens.scene.transform.up;
        if(w.revision!=revision){
            revision=w.revision;serial=cycle=-1;captured=0;
            foreach(var g in ghosts)g.birth=-999;
        }
        var p=w.pos+Vector3.up*(.78f+w.Hop);
        var dir=w.attackDir;
        int age=w.DashAge;
        if(w.dashStart!=cycle){cycle=w.dashStart;captured=0;}
        if(age>=4&&age<=32&&captured<6&&w.DashTravel>=.11f+.734f*captured){
            var g=ghosts[captured];
            skin.BakeMesh(g.shape);
            var position=w.dashOrigin+w.burst*(.11f+.734f*captured);
            position.y=skin.transform.position.y;
            if(captured>0)Spacing=Vector3.ProjectOnPlane(position-previous,Vector3.up).magnitude;
            previous=position;
            g.obj.transform.SetPositionAndRotation(position,skin.transform.rotation);
            g.birth=w.tick;captured++;
        }
        Visible=0;
        foreach(var g in ghosts){
            float life=Clamp01((w.tick-g.birth)/48f);
            float opacity=.75f*(1-life)*(1-.16f*life);
            if(g.obj.activeSelf!=(opacity>0))g.obj.SetActive(opacity>0);
            if(opacity>0){Visible++;g.mat.SetFloat("_Fade",opacity);}
        }

        bool draw=age<48||w.attack!=0||w.Flash>0||w.Roll>0||w.Wet||w.Wading||w.Tucked||w.tick-w.waterEntry<100||w.tick-lastWake<90||w.tick-w.breachTick<54||w.ImpactAge<72;
        if(stream.activeSelf!=draw)stream.SetActive(draw);
        if(!draw||serial==w.tick)return;
        serial=w.tick;ink.Clear();
        if(age<48){
            var side=Vector3.Cross(Vector3.up,w.burst);
            float len=Clamp01((age-3)/15f)*Clamp01((48-age)/19f)*3.91f;
            for(int k=-1;k<=1;k++){
                Vector3 At(float u)=>p-w.burst*(.12f+len*u)+side*(.22f*k+.103f*Sin(u*4+k+age*.27f))
                    +Vector3.up*(k*.168f+.13f*Sin(u*5+k+age*.13f));
                for(int j=0;j<15;j++)Streak(At(j/15f),At((j+1)/15f),sky*(.046f-.0022f*j),k==0?white:k==1?ice:ruby);
            }
            Sparks(p-w.burst*len,w.burst,11,(age-3)/24f,.95f);
            Sparks(w.pos+Vector3.up*.08f,w.burst,9,(age-30)/18f,.77f);
        }
        if(w.Diving&&w.attackAge<11){
            float glint=.41f*Sin(PI*w.attackAge/11);
            Streak(eye-right*glint,eye+right*glint,sky*.074f,gold);
            Streak(eye-sky*glint,eye+sky*glint,right*.066f,white);
        }
        if(w.Flash>0){
            float r=.285f*w.Flash;
            Streak(eye-right*r,eye+right*r,sky*.070f,ice);
            Streak(eye-sky*r,eye+sky*r,right*.073f,gold);
        }
        float t=w.ActionPhase;
        if(w.attack is >=1 and <=4){
            float glint=.23f*Sin(PI*Clamp01((t-.11f)/.22f));
            if(glint>0){
                Streak(edge-right*glint,edge+right*glint,sky*.048f,gold);
                Streak(edge-sky*glint,edge+sky*glint,right*.055f,white);
            }
            float fly=Clamp01((t-.39f)/.46f);
            if(fly>0&&fly<1)for(int j=0;j<16;j++){
                var ray=Quaternion.Euler(0,31*Sin(33*j),0)*dir+Vector3.up*(.45f*Cos(17*j));
                var q=p+ray*(1.2f+fly*(1+j%4*.45f));
                Streak(q,q+ray*.24f*(1-fly),sky*.047f,j%2==0?white:gold);
            }
        }
        switch(w.attack){
            case 1:
                Crescent(p,dir,t,1,0,170,1.72f);Sparks(p,dir,8,(t-.26f)*1.44f,2.2f);break;
            case 2:
                Crescent(p,dir,t,-1,-35,160,1.92f);Crosscut(p,dir,t);
                Sparks(p,dir,13,(t-.2f)*1.25f,2);break;
            case 3:
                Pierce(p,dir,(t-.25f)*1.36f);break;
            case 4:
                Crescent(p,dir,t,1,14,180,2.08f);Pierce(p,dir,(t-.25f)*1.36f);break;
        }
        if(w.Roll>0)Sparks(w.pos+Vector3.up*.04f,Walker.Aim(w.yaw),19,w.Roll,1.26f);
        if(w.Tucked){
            Ripple(w.flipPoint,.25f+w.Flip*1.48f,.107f*(1-w.Flip),ice);
            for(int j=0;j<21;j++){
                Vector3 Curl(float u){
                    float a=PI*2*(w.Flip-.36f*u);
                    return p+(Walker.Aim(w.yaw)*Cos(a)-Vector3.up*Sin(a))*(.84f-.31f*u)+right*(u*.21f);
                }
                Streak(Curl(j/21f),Curl((j+1)/21f),sky*(.12f-.0044f*j),j<13?ruby:ice);
            }
        }
        Trail(w);Impact(w);Spray(w);
        ink.UpdateMesh(mesh);
    }
}
