using UnityEngine;
using System;
using System.IO;
using static UnityEngine.Mathf;

[Serializable]
public class Preferences {
    public int quality=2,cap=1;
    public bool fixedAngle=true,subtle=false,fullscreen,invert,mute;
    public float master=1,sfx=1,music=1,sensitivity=1;
    public KeyCode[] keys=Defaults();
    public static KeyCode[] Defaults()=>new[]{KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.LeftShift,KeyCode.Space,KeyCode.Q,KeyCode.Mouse0,KeyCode.J,KeyCode.R,KeyCode.F1};
    public static bool Allowed(KeyCode k)=>k!=KeyCode.None&&k!=KeyCode.Escape&&k!=KeyCode.Mouse1&&Enum.IsDefined(typeof(KeyCode),k);
    public bool Bind(int slot,KeyCode k){
        if(!Allowed(k))return false;
        int other=Array.IndexOf(keys,k);
        if(other>=0)keys[other]=keys[slot];
        keys[slot]=k;
        return true;
    }
    public static Preferences Load(string file){
        Preferences p=null;
        try{if(File.Exists(file))p=JsonUtility.FromJson<Preferences>(File.ReadAllText(file));}
        catch(Exception ex){Debug.LogWarning(ex.Message);}
        p??=new Preferences();
        p.quality=Clamp(p.quality,0,2);p.cap=Clamp(p.cap,0,2);
        p.master=Clamp01(p.master);p.sfx=Clamp01(p.sfx);p.music=Clamp01(p.music);p.sensitivity=Clamp(p.sensitivity,.2f,3);
        if(p.keys==null||p.keys.Length!=11)p.keys=Defaults();
        for(int i=0;i<11;i++)if(!Allowed(p.keys[i])||Array.IndexOf(p.keys,p.keys[i])!=i){p.keys=Defaults();break;}
        return p;
    }
    public void Save(string file){
        string tmp=file+".tmp";
        File.WriteAllText(tmp,JsonUtility.ToJson(this,true));
        if(File.Exists(file))File.Replace(tmp,file,null);
        else File.Move(tmp,file);
    }
}
public partial class Crossing {
    Preferences pref=new();
    string settingsFile;
    int page,listen=-1,slider=-1;
    string note="";
    bool dragging,dirty;
    static readonly KeyCode[] codes=(KeyCode[])Enum.GetValues(typeof(KeyCode));
    bool Paused=>page!=0;
    float Both(float channel)=>pref.mute?0:channel*pref.master;
    void Settings(){
        lens.display.gameObject.AddComponent<AudioListener>();
        settingsFile=Path.Combine(task==""?Path.GetDirectoryName(Application.dataPath):dir,"Shoals-02L.json");
        if(task==""){
            pref=Preferences.Load(settingsFile);
            if(Arg("startFull")=="yes")pref.fullscreen=true;
        }
        Apply(true);
    }
    void Apply(bool display=false){
        lens.Configure(pref.quality,!pref.fixedAngle);
        AudioListener.volume=Both(1);
        Application.targetFrameRate=task!=""?-1:pref.cap==0?60:pref.cap==1?120:-1;
        if(display&&task==""){
            if(pref.fullscreen)Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(1920,1080,FullScreenMode.Windowed);
        }
    }
    void SaveSettings(){
        if(!dirty)return;
        try{pref.Save(settingsFile);dirty=false;}
        catch(IOException){note="Unable to write settings";}
        catch(UnauthorizedAccessException){note="Settings folder is read only";}
    }
    void Change(bool display=false){
        Apply(display);dirty=true;
        if(slider<0)SaveSettings();
    }
    void Lock(bool active){
        if(dragging==active)return;
        dragging=active;
        if(task!="")return;
        Cursor.lockState=active?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!active;
    }
    void Page(int next){
        SaveSettings();page=next;slider=listen=-1;note="";help=false;
        jump=dodge=attack=false;Lock(false);lens.Stop();
    }
    void Escape(){
        if(listen>=0){listen=-1;note="";return;}
        Page(Paused?0:1);
    }
    void Listen(KeyCode k){
        if(k==KeyCode.Escape){Escape();return;}
        int other=Array.IndexOf(pref.keys,k);
        if(!pref.Bind(listen,k)){note="Right mouse is reserved for orbit";return;}
        note=other>=0&&other!=listen?"Bindings swapped":"Binding saved";
        listen=-1;Change();
    }
    void OnDestroy(){valley?.Dispose();lens?.Release();}
    void OnApplicationQuit(){SaveSettings();Lock(false);}
    void OnApplicationFocus(bool focus){
        if(!focus&&task==""){Lock(false);lens?.Stop();SaveSettings();jump=dodge=attack=false;}
    }
    void Update(){
        if(travelling||task!=""||!Application.isFocused)return;
        var p=Input.mousePosition;
        pointer=new(p.x,Screen.height-p.y);
        if(Input.GetKeyDown(KeyCode.Escape)){Escape();Draw(elapsed/Walker.dt);return;}
        if(listen>=0){
            if(Input.anyKeyDown)foreach(var k in codes)if((int)k<330&&Input.GetKeyDown(k)){Listen(k);break;}
            return;
        }
        bool click=Input.GetMouseButtonDown(0);
        if(!Input.GetMouseButton(0)&&slider>=0){slider=-1;SaveSettings();}
        if(Paused||(!dragging&&click&&MenuBox.Contains(pointer))){
            if(click||slider>=0)Interact(click);
            if(!travelling)Draw(elapsed/Walker.dt);return;
        }
        Lock(lens.free&&Input.GetMouseButton(1));
        float dt=Min(.13f,Time.unscaledDeltaTime);
        var delta=dragging?new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y")*(pref.invert?1:-1))*pref.sensitivity*2.7f:Vector2.zero;
        lens.dragging=dragging;
        lens.Rotate(delta,Input.mouseScrollDelta.y,dt,pref.subtle);
        var keys=pref.keys;
        bool Key(int i)=>Input.GetKeyDown(keys[i]);
        bool Held(int i)=>Input.GetKey(keys[i]);
        if(Key(10))help=!help;
        if(Key(9)){Arrive();jump=dodge=attack=false;}
        var input=Move((Held(3)?1:0)-(Held(2)?1:0),(Held(0)?1:0)-(Held(1)?1:0));
        jump|=Key(5);dodge|=Key(6);attack|=Key(7)||Key(8);
        elapsed+=dt;
        while(elapsed>=Walker.dt){
            w.Drive(input,Held(4),jump,dodge,attack);
            jump=dodge=attack=false;elapsed-=Walker.dt;
        }
        Draw(elapsed/Walker.dt);
    }
}
