using UnityEngine;
using static UnityEngine.Mathf;

// Bounds are shared by the native overlay and the pre-gameplay pointer dispatcher.
public partial class Crossing {
    Vector2 pointer;
    float ui=>Min(1,Min(Screen.height/930f,Screen.width/1230f));
    Rect MenuBox=>new(Screen.width-184*ui,30*ui,148*ui,52*ui);
    float top=>(Screen.height/ui-(page==1?606:830))*.5f;
    Rect Box(float x,float y,float w,float h)=>new(Round((x+66)*ui),Round((top+y)*ui),Round(w*ui),Round(h*ui));
    Rect Segment(int row,int i,int count)=>Box(287+i*(336f/count),262+row*78,336f/count-4,46);
    Rect Tab(int i)=>Box(40+i*196,157,190,55);
    Rect PauseItem(int i)=>Box(42,202+i*76,451,62);
    Rect Slide(int i)=>Box(277,265+i*81,265,38);
    Rect Binding(int i)=>Box(39+295*(i%2),250+53*(i/2),285,45);
    Rect BackBox=>Box(40,748,136,48);
    Rect ResetBox=>Box(437,748,184,48);
    static readonly string[] actions={"Forward","Back","Left","Right","Sprint","Jump","Dash","Attack / Slam","Alt. attack","Return to start","Controls HUD"};
    static readonly string[] video={"Graphics level","Fixed camera angle","Rotation smoothing","Display mode","Frame cap"};
    static readonly string[][] options={new[]{"Low","Medium","High"},new[]{"Off","On"},new[]{"Off","Subtle"},new[]{"Bordered 1080p","Fullscreen"},new[]{"60","120","Uncapped"}};
    static readonly string[] sliders={"Master volume","SFX volume","Music / ambience"};
    static readonly string[] tabs={"Video","Audio","Controls"};
    static readonly string[] pauseNames={"Resume","Maps","Settings","Exit"};
    string KeyLabel(int i)=>pref.keys[i] switch{
        KeyCode.Mouse0=>"LMB",KeyCode.Mouse2=>"MMB",KeyCode.LeftShift=>"L Shift",KeyCode.RightShift=>"R Shift",
        KeyCode.LeftControl=>"L Ctrl",KeyCode.RightControl=>"R Ctrl",_=>pref.keys[i].ToString()
    };
    int Selected(int row)=>row switch{0=>pref.quality,1=>pref.fixedAngle?1:0,2=>pref.subtle?1:0,3=>pref.fullscreen?1:0,_=>pref.cap};
    void SetVideo(int row,int option){
        switch(row){
            case 0:pref.quality=option;break;
            case 1:pref.fixedAngle=option==1;break;
            case 2:pref.subtle=option==1;break;
            case 3:pref.fullscreen=option==1;break;
            case 4:pref.cap=option;break;
        }
        Change(row==3);
    }
    Rect TravelBox(int i)=>Box(65,277+i*182,220,48);
    Rect MapsBox=>Box(480,748,142,48);
    void Interact(bool click){
        bool Hit(Rect rect)=>click&&rect.Contains(pointer);
        if(Hit(MenuBox)){Page(Paused?0:1);return;}
        if(page==1){
            if(Hit(PauseItem(0)))Page(0);
            else if(Hit(PauseItem(1)))Page(5);
            else if(Hit(PauseItem(2)))Page(2);
            else if(Hit(PauseItem(3))){SaveSettings();if(task=="")Application.Quit();}
            return;
        }
        if(page<2)return;
        if(Hit(BackBox)){Page(1);return;}
        if(page==5){
            for(int i=0;i<3;i++)if(valley.region!=(Region)i&&Hit(TravelBox(i))){StartCoroutine(Travel((Region)i));break;}
            return;
        }
        if(page!=4&&Hit(MapsBox)){Page(5);return;}
        for(int i=0;i<3;i++)if(Hit(Tab(i))){Page(2+i);return;}
        if(page==2){
            for(int r=0;r<5;r++)for(int i=0;i<options[r].Length;i++)
                if(Hit(Segment(r,i,options[r].Length))){SetVideo(r,i);return;}
        }else{
            if(page==4){
                for(int i=0;i<actions.Length;i++)if(Hit(Binding(i))){listen=i;note="";return;}
                if(Hit(ResetBox)){
                    pref.keys=Preferences.Defaults();pref.sensitivity=1;pref.invert=false;note="Controls restored";Change();return;
                }
            }
            int row=page==3?3:5;
            for(int i=0;i<2;i++)if(Hit(Segment(row,i,2))){
                if(page==3)pref.mute=i>0;else pref.invert=i>0;
                Change();return;
            }
            for(int i=page==3?0:4;i<=(page==3?2:4);i++)if(Hit(Slide(i)))slider=i;
            if(slider>=0){
                var rect=Slide(slider);
                float t=Clamp01((pointer.x-rect.x)/rect.width);
                if(slider==4)pref.sensitivity=Round((.2f+2.8f*t)*20)/20;
                else if(slider==0)pref.master=Round(t*100)/100;
                else if(slider==1)pref.sfx=Round(t*100)/100;
                else pref.music=Round(t*100)/100;
                Change();
            }
        }
    }

    const int ink=0x091120,panel=0x101c30,edge=0x304862,muted=0xa7bfd0,ivory=0xfff6df,cyan=0x95f3f6,over=0x235368;
    Font face;
    GUIStyle type;
    void Fill(Rect rect,int rgb,float alpha=1){
        var color=Forms.C(rgb);color.a=alpha;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void TextAt(Rect r,string value,float size,int color=ivory,bool strong=false,TextAnchor align=TextAnchor.MiddleLeft){
        type.font=face;type.fontStyle=strong?FontStyle.Bold:FontStyle.Normal;type.fontSize=RoundToInt(size*ui);type.alignment=align;
        type.normal.textColor=Forms.C(color);GUI.Label(r,value,type);
    }
    void Label(float x,float y,string value,float size,int color=ivory,bool strong=false,float width=550)=>TextAt(Box(x,y,width,size*1.65f),value,size,color,strong);
    void Rule(float y)=>Fill(Box(40,y,582,1),edge);
    bool Hover(Rect r)=>listen<0&&r.Contains(pointer);
    void Button(Rect r,string name,bool on=false){
        bool hover=Hover(r);
        Fill(r,on?cyan:hover?over:0x192c43);
        if(hover)Fill(new Rect(r.x,r.yMax-2,r.width,2),on?ivory:cyan);
        TextAt(r,name,18,on?ink:hover?cyan:ivory,true,TextAnchor.MiddleCenter);
    }
    void Diamond(Vector2 c,float side,int color){
        var m=GUI.matrix;GUIUtility.RotateAroundPivot(45,c);
        Fill(new Rect(c.x-side*.5f,c.y-side*.5f,side,side),color);GUI.matrix=m;
    }
    void Insignia(){
        var c=Box(42,40,48,48).center;
        Diamond(c,31*ui,cyan);Diamond(c,28*ui,ink);Diamond(c,12*ui,cyan);
        Fill(Box(65,28,2,72),cyan);
        Fill(Box(43,63,46,2),cyan);
        Diamond(c,6*ui,ivory);
    }
    void SliderWidget(int row,string label,float t,string display){
        var r=Slide(row);float y=r.center.y;
        Label(41,269+81*row,label,21);
        Fill(new Rect(r.x,y-2,r.width,4),edge);
        Fill(new Rect(r.x,y-2,r.width*t,4),cyan);
        Diamond(new(r.x+r.width*t,y),ui*(Hover(r)||slider==row?16:12),cyan);
        TextAt(Box(546,265+row*81,75,38),display,18,cyan,true,TextAnchor.MiddleRight);
    }
    void TopButton(){
        var r=MenuBox;
        Fill(r,Hover(r)?over:ink,.94f);
        Fill(new Rect(r.x,r.yMax-2,r.width,2),cyan);
        for(int i=0;i<3;i++){
            float y=r.y+(17+9*i)*ui;
            Fill(new Rect(r.x+17*ui,y,26*ui,2*ui),cyan);
            Fill(new Rect(r.x+(i==1?32:22)*ui,y-2*ui,5*ui,6*ui),ivory);
        }
        TextAt(new Rect(r.x+56*ui,r.y,90*ui,r.height),Paused?"Resume":"Menu",20,ivory,true);
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint)return;
        if(type==null){
            face=Font.CreateDynamicFontFromOSFont("Segoe UI",22);
            type=new GUIStyle(){clipping=TextClipping.Clip};
        }
        if(Paused){
            Fill(new Rect(0,0,Screen.width,Screen.height),0x050b17,.28f);
            float width=page==1?535:662,height=page==1?606:830;
            Fill(Box(7,9,width,height),0x020916,.38f);
            Fill(Box(0,0,width,height),ink,.965f);
            Fill(Box(0,0,width,3),edge);Fill(Box(0,0,132,3),cyan);
            Insignia();Label(117,34,"D R E A M    G A M E",15,cyan,true);
            Label(114,52,page==1?"Paused":page==5?"Maps":"Settings",41,ivory,true);
            if(page==1){
                Label(43,139,valley.terrace?"SUNLIT TERRACE":InFrontier?"VERDANT FRONTIER":"OBSIDIAN SHOALS",16,muted,true);
                for(int i=0;i<4;i++){
                    var r=PauseItem(i);bool hot=Hover(r);
                    Fill(r,hot?over:panel);if(hot)Fill(Box(42,202+i*76,4,62),cyan);
                    Label(65,214+i*76,pauseNames[i],23,hot?cyan:ivory,true,300);
                    Diamond(Box(446,222+i*76,23,23).center,hot?11:7,hot?cyan:muted);
                }
                Label(44,535,"ESC   /   Return to game",17,muted);
            }else if(page==5){
                Label(42,139,"Choose an arrival point",19,muted);
                for(int i=0;i<3;i++){
                    bool active=valley.region==(Region)i;int y=180+i*182;
                    Fill(Box(40,y,582,164),panel);
                    Fill(Box(40,y,4,164),i==2?0xffbb67:i==0?cyan:0x9cc462);
                    Label(65,y+9,i==2?"Sunlit Terrace":i==0?"Obsidian Shoals":"Verdant Frontier",29,ivory,true);
                    Label(65,y+54,i==2?"Courtyard, cascade and the ridge shrine":i==0?"Basalt piers, tidal gardens and the observatory":"Whispering Forest, golden coast and Mt. Firmament",20,muted);
                    if(active){Diamond(Box(71,y+111,18,18).center,10,cyan);Label(102,y+104,"ACTIVE",18,cyan,true);}
                    else Button(TravelBox(i),"Load & Travel",true);
                }
                Button(BackBox,"Back");
            }else{
                if(page!=4)Button(MapsBox,"Maps");
                for(int i=0;i<3;i++){
                    var r=Tab(i);bool active=page==i+2;
                    if(Hover(r)||active)Fill(r,active?0x163348:panel);
                    TextAt(r,tabs[i],21,active?cyan:muted,true,TextAnchor.MiddleCenter);
                    Fill(Box(40+i*196,210,190,active?3:1),active?cyan:edge);
                }
                if(page==2){
                    for(int i=0;i<5;i++){
                        Label(41,266+78*i,video[i],21,ivory,false,244);
                        for(int j=0;j<options[i].Length;j++)Button(Segment(i,j,options[i].Length),options[i][j],Selected(i)==j);
                        Rule(323+i*78);
                    }
                    Label(40,668,(pref.fixedAngle?"Fixed":"Free orbit")+"    /    "+(pref.quality==0?"320 × 180":!pref.fixedAngle&&pref.quality==2?"480 × 270":"384 × 216")+"    /    "+lens.scale.ToString("0")+"×",19,cyan,true);
                    Label(40,700,pref.fixedAngle?"Turn off Fixed camera angle to orbit.":"Hold right mouse to orbit. Scroll to zoom.",17,muted);
                }else if(page==3){
                    for(int i=0;i<3;i++){
                        float v=i==0?pref.master:i==1?pref.sfx:pref.music;
                        SliderWidget(i,sliders[i],v,RoundToInt(v*100)+"%");
                    }
                    Label(41,500,"Mute all",21);
                    for(int j=0;j<2;j++)Button(Segment(3,j,2),options[1][j],pref.mute==(j==1));
                    Rule(584);Label(41,616,"Soundtrack and effects are in development.",19,muted);
                }else{
                    for(int i=0;i<actions.Length;i++){
                        var r=Binding(i);Fill(r,i==listen?over:Hover(r)?0x1e3a51:panel);
                        TextAt(Box(52+295*(i%2),250+53*(i/2),144,45),actions[i],17);
                        TextAt(Box(176+295*(i%2),250+53*(i/2),135,45),i==listen?"Press any key...":KeyLabel(i),16,cyan,true,TextAnchor.MiddleRight);
                    }
                    Rule(574);
                    SliderWidget(4,"Camera sensitivity",(pref.sensitivity-.2f)/2.8f,pref.sensitivity.ToString("0.00")+"×");
                    Label(41,657,"Invert Y-axis",21);
                    for(int j=0;j<2;j++)Button(Segment(5,j,2),options[1][j],pref.invert==(j==1));
                    Button(ResetBox,"Reset to defaults");
                }
                Button(BackBox,"Back");
                TextAt(Box(190,748,page==4?235:433,48),listen>=0?(note==""?"Esc cancels":note):note!=""?note:"Esc resumes",16,muted);
            }
        }else if(help){
            Fill(new Rect(26,24,670*ui,235*ui),ink,.95f);

            string line=$"{KeyLabel(0)} {KeyLabel(2)} {KeyLabel(1)} {KeyLabel(3)}     Move / swim      {KeyLabel(4)}     Sprint / fast swim\n"+
                $"{KeyLabel(5)}     Jump / breach / flip      {KeyLabel(6)}     Dash      {KeyLabel(7)} or {KeyLabel(8)}     Attack / slam\n"+
                $"Wall     Push inward to climb, outward to descend, sideways to traverse\n"+
                $"Hang     {KeyLabel(4)} + outward to descend     Inward to mantle\n"+
                $"{KeyLabel(5)} or {KeyLabel(6)}     Wall kick       {KeyLabel(9)}     Start       {KeyLabel(10)}     Controls       Esc     Menu\n"+
                (lens.free?"Hold right mouse to orbit. Scroll to zoom.":"Enable free orbit in Settings / Video.");
            TextAt(new Rect(42,28,643*ui,222*ui),line,18);
        }
        TopButton();
    }
}
