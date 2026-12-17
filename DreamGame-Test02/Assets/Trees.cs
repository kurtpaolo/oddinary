using UnityEngine;
using static UnityEngine.Mathf;

public partial class Valley {
    // A crooked fork carries several sprays instead of one flat-topped mass.
    void Broadleaf(Vector3 p,float h){
        RecordTree(p,h,"broadleaf");
        canopy.treeBase=p.y;canopy.treeHeight=h;
        pine.kind=18;
        pine.Rock(p+U*(h*.29f),new(.75f,h*.62f,.77f),.53f,wood,bark,9,h);
        pine.Rock(p+U*.11f,new(1.55f,.74f,1.66f),.35f,wood,bark,7,h);
        canopy.kind=15;
        float clear=Clamp(h*.29f,2.72f,4);
        var leader=p+R(h*3)*(.038f*h)+U*(h*.87f);
        Beam(pine,p+U*(.53f*h),leader,.31f,.29f,wood,bark,U);
        for(int i=0;i<6;i++){
            // Keep the two original layout draws per limb. Detail never advances the map seed.
            float reach=h*Rand(.191f,.252f),offset=Rand();
            float angle=h+i*2.4f+offset*.45f;
            var d=R(angle);var side=R(angle+PI*.5f);
            var fork=p+U*(clear+i*.028f*h);
            var bend=fork+(d*.44f+side*(offset-.5f)*.49f)*reach+U*(.084f*h);
            var end=p+d*reach+U*(clear+h*(.214f+i*.035f+offset*.077f));
            var split=end+side*(.088f*h)-d*(.054f*h)-U*(.054f*h);
            Beam(pine,fork,Vector3.LerpUnclamped(fork,bend,1.1f),.32f,.31f,wood,bark,U);
            Beam(pine,bend,end,.226f,.235f,wood,bark,U);
            Beam(pine,bend,split,.168f,.176f,wood,bark,U);
            float r=h*(.127f+.016f*Sin(angle*4));
            Spray(end,r,angle);
            Spray(split,.74f*r,angle+2);
            Spray(end+(-side*.74f+d*.28f-U*.24f)*r,.72f*r,angle-1);
            Spray(end+(U*.61f-d*.73f)*r,.86f*r,angle+3);
        }
        Spray(leader,.153f*h,h*3);
        for(int i=0;i<4;i++)
            Spray(leader+(R(h+i*1.57f)*.103f-U*(.063f+.03f*Sin(i+h)))*h,.121f*h,i-h);
    }
    void Spray(Vector3 c,float r,float seed){
        // Serrated margins, a high shoulder and drooping outer leaves.
        var high=c+(.85f*U+.18f*R(seed))*r;
        var low=c-.67f*r*U;
        Vector3 Ring(int j,bool upper){
            int k=j%10;
            float a=seed+k*(PI/5);
            float scale=(k%2==0?1.09f:.79f)+.14f*Sin(seed*11+k*7);
            float y=.14f*Sin(k*21+seed)+(upper?.52f:-.1f);
            return c+r*(R(a+(upper?.19f:0))*scale*(upper?.74f:1)+U*y);
        }
        for(int j=0;j<10;j++){
            var a=Ring(j,false);var b=Ring(j+1,false);
            var m=Ring(j,true);var n=Ring(j+1,true);
            canopy.Tri(low,b,a,fir,0x113232);
            canopy.Face(a,b,n,m,0x6e9e52,fir);
            canopy.Tri(m,n,high,0x9cc462,0x3d754a);
            var point=c+((a+b)*.5f-c)*1.31f+U*r*(.23f*Cos(j*13+seed)-.12f);
            var mid=(m+n)*.5f;
            canopy.Tri(a,point,mid,0x6e9e52,fir);
            canopy.Tri(point,b,mid,0x6e9e52,fir);
        }
    }

    void Conifer(Vector3 p,float h,bool frost){
        RecordTree(p,h,frost?"snow":"pine");
        float clear=Clamp(.31f*h,2.62f,terrace?4:4.1f);
        canopy.treeBase=p.y;canopy.treeHeight=h;
        pine.kind=18;
        int day=frontier||terrace?wood:0x9e95ab,shade=frontier||terrace?bark:slate;
        // Let the windward cypress lean away from the Shoals landing sightline.
        // Its rooted lower trunk and the fixed camera keep their original positions.
        bool windward=!frontier && (p-P(-28,-29)).sqrMagnitude<5;
        var lean=windward?P(.866f,-.5f)*1.56f:Vector3.zero;
        Vector3 Axis(float y)=>p+U*y+lean*InverseLerp(h*.49f,h,y);
        if(windward){
            pine.Rock(p+U*h*.245f,new(.55f,h*.52f,.56f),.68f,day,shade,7);
            Beam(pine,Axis(h*.49f),Axis(h*.94f),.248f,.26f,day,shade,U);
        }else{
            pine.Rock(p+U*h*.34f,new(.55f,h*.71f,.56f),.54f,day,shade,7);
            pine.Rock(p+U*h*.79f,new(.28f,h*.29f,.28f),.32f,day,shade,6,h);
        }
        pine.Rock(p+U*.14f,new(1.25f,.58f,1.08f),.39f,frontier||terrace?0x694c3c:steel,frontier||terrace?bark:basalt,6,h);
        canopy.kind=frost?16:14;
        // Each whorl interleaves with the one below. Keep daylight between the tips.
        for(int k=0;k<6;k++){
            float t=k/6f;
            float width=h*(.242f-.204f*t);
            float level=Lerp(clear+.022f*h,h*.938f,t);
            for(int i=0;i<7;i++){
                float a=h+k*2.37f+i*2*PI/7;
                var d=R(a);var s=R(a+PI*.5f);
                float len=width*(.93f+.14f*Sin(a*19+h));
                float drop=(h-clear)*(.182f-.085f*t);
                var root=Axis(level+.021f*h*Sin(i*5+k+h)+drop);
                var tip=root+d*len-U*drop;
                var ridge=root+.39f*d*len-U*(drop*.34f);
                var keel=root+.33f*d*len-U*(drop*.96f);
                for(int sign=-1;sign<=1;sign+=2){
                    var side=s*sign*len;
                    var arm=keel+side*.39f;
                    var knee=tip-d*len*.33f+side*.22f;
                    var spur=tip-d*len*.15f+side*.45f+U*(.06f*len);
                    void Panel(Vector3 x,Vector3 y,Vector3 z){
                        canopy.Tri(x,sign>0?y:z,sign>0?z:y,frost?0xf7fbff:0x4d9e86,leaf);
                    }
                    Panel(root,ridge,arm);Panel(ridge,knee,arm);
                    Panel(ridge,tip,knee);Panel(ridge,spur,arm);Panel(ridge,knee,spur);
                    Panel(root,arm,keel);Panel(keel,arm,knee);Panel(keel,knee,tip);
                }
            }
        }
        var peak=Axis(h);
        for(int i=0;i<8;i++){
            Vector3 Needle(int j)=>Axis(h*(j%2==0?.863f:.89f))+R(j*PI/4+h)*(j%2==0?.051f:.026f)*h;
            canopy.Tri(Needle(i),Needle(i+1),peak,frost?0xf7fbff:0x4d9e86,leaf);
        }
    }
}
