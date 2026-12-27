using UnityEngine;
using UnityEngine.Rendering;

// One small dynamic mesh draws all airborne motes and ambient plumes.
[DefaultExecutionOrder(110)]
public sealed class ChapterAtmosphere : MonoBehaviour
{
    const int Count=56;
    readonly Vector3[] points=new Vector3[Count*4];
    readonly Color32[] colors=new Color32[Count*4];
    Mesh cloud;
    Material tint;
    DhakaMissionOne c;
    float clock;
    static readonly Color[] skies={
        new Color(.71f,.83f,.91f),new Color(.56f,.75f,.83f),new Color(.57f,.84f,.86f),
        new Color(.48f,.72f,.59f),new Color(.73f,.86f,.96f),new Color(.23f,.32f,.54f),
        new Color(.95f,.73f,.48f),new Color(.18f,.39f,.52f),new Color(.39f,.51f,.70f),new Color(.48f,.79f,.98f)
    };
    public static void Setup(DhakaMissionOne chapter){
        int n=chapter.CurrentMission;
        bool storm=n==7&&chapter.journey.Leg==2;
        var sky=chapter.Second?chapter.eclipse.Sky:skies[n-1];
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogColor=sky;
        RenderSettings.fogStartDistance=storm?23:n==6?24:32;
        RenderSettings.fogEndDistance=storm?56:n==6?68:91;
        chapter.game.view.backgroundColor=sky;
        var shade=n switch{
            6=>new Color(.40f,.48f,.69f),8=>new Color(.45f,.63f,.72f),9=>new Color(.54f,.60f,.74f),
            4=>new Color(.53f,.68f,.56f),7=>new Color(.79f,.68f,.53f),_=>new Color(.66f,.72f,.79f)};
        if(chapter.Second)shade=Color.Lerp(shade,sky,.31f);
        RenderSettings.ambientLight=shade;
        var light=RenderSettings.sun;
        if(light!=null){
            light.shadows=LightShadows.Soft;
            light.shadowStrength=.78f;
            light.color=n==6||n==9?new Color(.64f,.79f,1):n==8?new Color(.63f,.96f,1):new Color(1,.935f,.82f);
            light.intensity=n==6?.81f:n==4?.98f:1.08f;
            if(chapter.Second){
                bool dive=chapter.eclipse.Travel==EclipseCampaign.Mode.Dive;
                light.color=dive?new Color(.48f,.96f,1):n switch{
                    12=>new Color(.86f,.94f,1),13 or 14 or 16=>new Color(.67f,.79f,1),
                    19=>new Color(1,.72f,.47f),20=>new Color(1,.88f,.84f),_=>light.color};
                light.intensity=dive?.84f:n==16?.57f:n==14||n==13?.83f:1.06f;
                RenderSettings.fogStartDistance=dive?16:n==16?20:30;
                RenderSettings.fogEndDistance=dive?49:n==16?58:93;
            }
        }
        if(chapter.GetComponentInChildren<ChapterAtmosphere>()==null){
            var root=EscapeArt.Pivot(chapter.transform,"Campaign atmosphere",Vector3.zero);
            root.gameObject.AddComponent<ChapterAtmosphere>().Init(chapter);
        }
    }
    void Init(DhakaMissionOne chapter){
        c=chapter;
        var shader=Resources.Load<Shader>("Breakout/AirLight");
        if(shader==null)return;
        tint=new Material(shader);
        cloud=new Mesh{name="Wind and mist"};
        cloud.MarkDynamic();
        var indices=new int[Count*6];var uv=new Vector2[Count*4];
        for(int i=0;i<Count;i++){
            int a=4*i,b=6*i;
            uv[a]=new Vector2(-1,-1);uv[a+1]=new Vector2(-1,1);uv[a+2]=Vector2.one;uv[a+3]=new Vector2(1,-1);
            indices[b]=a;indices[b+1]=a+1;indices[b+2]=a+2;indices[b+3]=a+2;indices[b+4]=a+3;indices[b+5]=a;
        }
        cloud.vertices=points;cloud.uv=uv;cloud.triangles=indices;
        gameObject.AddComponent<MeshFilter>().sharedMesh=cloud;
        var r=gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=tint;
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
    }
    void LateUpdate(){
        if(c==null||cloud==null||c.game==null||c.game.player==null)return;
        var g=c.game;
        if(g.Active)clock+=Mathf.Min(.06f,Time.deltaTime);
        int n=c.CurrentMission;
        bool flight=g.Flying&&g.air.plane!=null;
        bool storm=n==7&&c.journey.Leg==2;
        var origin=flight?g.air.plane.position:g.player.transform.position;
        transform.position=origin;
        Vector3 right=g.view.transform.right,up=g.view.transform.up;
        for(int i=0;i<Count;i++){
            float u=Mathf.Repeat(i*.618034f,1),v=Mathf.Repeat(i*.43257f,1);
            float phase=Mathf.Repeat(clock*(.09f+u*.12f)+v,1);
            float z=Mathf.Repeat(i*7.82f-origin.z+8,35)-8;
            Vector3 offset=new Vector3(Mathf.Repeat(i*4.74f+clock*.67f-origin.x+14,28)-14,phase*6-1,z);
            Color col=new Color(1,.85f,.57f,.67f);
            float width=.049f+u*.043f,height=width;
            if(flight){
                offset=new Vector3((i%2==0?-1:1)*(110+v*157)-origin.x,98+u*54-origin.y,Mathf.Repeat(i*65.4f-origin.z+80,590)-80);
                col=new Color(.98f,.98f,1,.59f);width=60+u*60;height=15+v*15;
            }else if(c.Second&&c.eclipse.Travel==EclipseCampaign.Mode.Dive){
                offset.y=phase*8-1;
                offset.x+=Mathf.Sin(phase*7+v*12)*.46f;
                col=new Color(.48f,.97f,1,.65f);width=height=.07f+u*.13f;
            }else if(n==14){
                offset.y=(1-Mathf.Repeat(clock*1.3f+v,1))*9-1;
                width=.028f;height=.45f;col=new Color(.71f,.89f,1,.58f);
            }else if(n==16||n==13){
                width=height=.5f+phase*1.6f;offset.y=phase*2.4f-.96f;
                col=new Color(.43f,.75f,1,.12f);
            }else if(n==19){
                offset.y=phase*7-1;offset.x+=Mathf.Sin(phase*5)*1.2f;
                width=.08f;height=.17f;col=new Color(1,.31f,.045f,.95f);
            }else if(n==7){
                offset.x=Mathf.Repeat(29*phase+clock*4,34)-17;
                offset.y=2.1f*v-.79f;width=2.1f+3*u;height=.42f+1.25f*u;
                col=new Color(1,.69f,.32f,storm?.24f:.07f);
            }else if(n==5||n==12){
                offset.y=(1-phase)*7-1;col=new Color(.97f,.99f,1,.82f);
            }else if(n==4&&i<8){
                offset.y=3;offset.x+=Mathf.Sin(clock*.44f+u)*2;
                width=1.05f;height=8;col=new Color(.98f,1,.57f,.068f);
            }else if(n==2||n==8||n==9||n==6){
                offset.y=phase*3.9f-.98f;
                offset.x=(i%2==0?-1:1)*((n==6?5:n==2?16:9)+v*2)-origin.x+(c.Inland?InlandJourney.Origin.x: n==2?c.lifeline.Origin.x:0);
                width=height=.41f+phase*2.3f;
                col=n==6?new Color(.35f,.54f,.86f,.145f):new Color(.7f,.89f,1,.136f);
            }else if(n==3){
                width=height=.11f;offset.y=.25f-origin.y;col=new Color(.74f,.94f,1,.83f);
            }
            col.a*=Mathf.Sin(phase*Mathf.PI);
            if(!flight)col.a*=Mathf.Clamp01((z+8)*.48f)*Mathf.Clamp01((27-z)*.38f);
            Vector3 dx=right*width,dy=up*height;
            if(n==4&&i<8)dy+=right*3.35f;
            int k=i*4;
            points[k]=offset-dx-dy;points[k+1]=offset-dx+dy;points[k+2]=offset+dx+dy;points[k+3]=offset+dx-dy;
            colors[k]=colors[k+1]=colors[k+2]=colors[k+3]=col;
        }
        cloud.vertices=points;cloud.colors32=colors;cloud.RecalculateBounds();
    }
    void OnDestroy(){if(cloud!=null)Destroy(cloud);if(tint!=null)Destroy(tint);}
}
