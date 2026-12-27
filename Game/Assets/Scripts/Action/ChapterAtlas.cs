using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private static readonly Vector2[] Stops={
        new Vector2(.15f,.71f),new Vector2(.14f,.416f),new Vector2(.21f,.19f),
        new Vector2(.39f,.166f),new Vector2(.64f,.12f),new Vector2(.85f,.226f),
        new Vector2(.87f,.54f),new Vector2(.70f,.789f),new Vector2(.42f,.71f),new Vector2(.51f,.444f)
    };
    private static readonly string[] Difficulty={"NORMAL","HARD","NORMAL","HARD","HARD","HARD","HARD","EXPERT","EXPERT","EXPERT"};
    private VisualElement atlasViewport,atlasArt,atlasRoute,atlasRing;
    private Image region;
    private readonly VisualElement[] locks=new VisualElement[10];
    private readonly RatingStars[] badges=new RatingStars[10];
    private readonly Vector2[] pins=new Vector2[10];
    private int selected=-1,firstFinger=-1,nextFinger=-1;
    private float atlasScale=1,routeTick;
    private Vector2 atlasOffset,aPoint,bPoint,atlasSize;
    private int atlasBase;
    private Texture2D firstAtlas,nextAtlas;
    private Label atlasHeading;
    private Button firstTab,nextTab;
    private void SwitchAtlas(int start){
        if(start>0&&!mission.CanStart(11))return;
        int n=start+1;
        if(mission.CurrentMission>start&&mission.CurrentMission<=start+10&&mission.CanStart(mission.CurrentMission))
            n=mission.CurrentMission;
        else while(n<start+10&&mission.IsCompleted(n))n++;
        mission.SelectedMission=n;
    }
    private void BuildMap(){
        mapOverlay=Overlay(Root);mapOverlay.name="atlas-backdrop";mapOverlay.style.backgroundColor=Night;
        var area=SafeLayer(mapOverlay);
        AtlasHeader(area);
        var content=new VisualElement();area.Add(content);Row(content);Width(content,96);
        content.style.flexGrow=1;content.style.minHeight=0;content.style.marginBottom=20;
        var islands=firstAtlas=Resources.Load<Texture2D>("Breakout/Islands");
        atlasViewport=new VisualElement{name="mission-map"};
        atlasViewport.style.flexGrow=1;atlasViewport.style.height=Length.Percent(100);
        atlasViewport.style.overflow=Overflow.Hidden;Round(atlasViewport,14);
        atlasViewport.style.backgroundColor=(Color)new Color32(6,50,84,255);content.Add(atlasViewport);
        atlasArt=new VisualElement{pickingMode=PickingMode.Ignore};atlasViewport.Add(atlasArt);
        atlasArt.style.position=Position.Absolute;atlasArt.style.backgroundImage=islands;
        atlasArt.style.backgroundSize=new BackgroundSize(Length.Percent(100),Length.Percent(100));
        atlasRoute=new VisualElement{pickingMode=PickingMode.Ignore};atlasRoute.StretchToParentSize();
        atlasViewport.Add(atlasRoute);atlasRoute.generateVisualContent+=DrawRoute;
        atlasRing=new VisualElement{pickingMode=PickingMode.Ignore};atlasViewport.Add(atlasRing);
        Round(atlasRing,44);Border(atlasRing,Gold,3);
        for(int i=0;i<10;i++){
            int n=i+1;
            var b=missionButtons[i]=Button(atlasViewport,n.ToString("00"),()=>mission.SelectedMission=atlasBase+n,"mission-"+n,60);
            b.style.marginTop=b.style.marginRight=0;AtlasType(b,atlasDisplay,26);b.style.overflow=Overflow.Visible;
            b.style.position=Position.Absolute;Space(b,60);Round(b,30);
            locks[i]=new HudGlyph("lock",Ink);b.Add(locks[i]);At(locks[i],36,-7,28,28);
            locks[i].style.backgroundColor=Night;Round(locks[i],14);
            var badge=badges[i]=new RatingStars();b.Add(badge);At(badge,-8,46,70,23);
            badge.style.backgroundColor=Night;Round(badge,8);
            b.style.display=DisplayStyle.None;
        }
        atlasViewport.RegisterCallback<GeometryChangedEvent>(e=>PlaceAtlas());
        atlasViewport.RegisterCallback<PointerDownEvent>(BeginAtlas);
        atlasViewport.RegisterCallback<PointerMoveEvent>(DragAtlas);
        atlasViewport.RegisterCallback<PointerUpEvent>(e=>EndAtlas(e.pointerId));
        atlasViewport.RegisterCallback<PointerCancelEvent>(e=>EndAtlas(e.pointerId));
        atlasViewport.RegisterCallback<PointerCaptureOutEvent>(e=>EndAtlas(e.pointerId));
        atlasViewport.RegisterCallback<WheelEvent>(e=>ZoomAtlas(e.delta.y<0?1.15f:.87f));
        var details=AtlasCard(content,islands);
        mapAction=Button(details,"",()=>{
            int n=mission.SelectedMission;
            if(!mission.CanStart(n))return;
            if(n==mission.CurrentMission&&!mission.Home&&mission.game.Stage<EscapeStage.Won){
                mission.CloseMap();mission.SetPaused(false);
            }else mission.StartNumber(n,mission.FinishedRun(n));
        },"map-start");StylePlay();
    }
    private void BeginAtlas(PointerDownEvent e){
        if(firstFinger<0){firstFinger=e.pointerId;aPoint=e.localPosition;}
        else if(nextFinger<0&&e.pointerId!=firstFinger){nextFinger=e.pointerId;bPoint=e.localPosition;}
        else return;
        atlasViewport.CapturePointer(e.pointerId);e.StopPropagation();
    }
    private void EndAtlas(int id){
        if(id<0||id!=firstFinger&&id!=nextFinger)return;
        if(id==firstFinger){firstFinger=nextFinger;aPoint=bPoint;}
        nextFinger=-1;
        if(atlasViewport.HasPointerCapture(id))atlasViewport.ReleasePointer(id);
    }
    private void DragAtlas(PointerMoveEvent e){
        if(e.pointerId!=firstFinger&&e.pointerId!=nextFinger)return;
        Vector2 p=e.localPosition;
        if(nextFinger<0){atlasOffset+=p-aPoint;aPoint=p;}
        else{
            Vector2 old=(aPoint+bPoint)*.5f;
            float distance=Vector2.Distance(aPoint,bPoint);
            if(e.pointerId==firstFinger)aPoint=p;else bPoint=p;
            float prev=atlasScale;
            if(distance>12)atlasScale=Mathf.Clamp(prev*Vector2.Distance(aPoint,bPoint)/distance,1,3);
            Vector2 focus=old-atlasViewport.contentRect.center;
            atlasOffset+=(aPoint+bPoint)*.5f-old+(focus-atlasOffset)*(1-atlasScale/prev);
        }
        PlaceAtlas();
    }
    private void ZoomAtlas(float factor){
        float prior=atlasScale;atlasScale=Mathf.Clamp(prior*factor,1,3);
        atlasOffset*=atlasScale/prior;PlaceAtlas();
    }
    private void ResetAtlas(){
        EndAtlas(nextFinger);EndAtlas(firstFinger);atlasScale=1;atlasOffset=Vector2.zero;PlaceAtlas();
    }
    private void PlaceAtlas(){
        Vector2 size=atlasViewport.contentRect.size;
        if(!(size.x>0&&size.y>0))return;
        atlasSize=size*atlasScale;
        var lim=(atlasSize-size)*.5f;
        atlasOffset=Vector2.Min(lim,Vector2.Max(-lim,atlasOffset));
        var origin=atlasOffset-lim;
        At(atlasArt,origin.x,origin.y,atlasSize.x,atlasSize.y);
        for(int i=0;i<10;i++){
            Vector2 v=pins[i]=origin+Vector2.Scale(atlasBase==0?Stops[i]:EclipseStory.Sites[i],atlasSize);
            At(missionButtons[i],v.x-30,v.y-30,60,60);
        }
        var focus=pins[Mathf.Clamp(mission.SelectedMission-1-atlasBase,0,9)];
        At(atlasRing,focus.x-38,focus.y-38,76,76);atlasRoute.MarkDirtyRepaint();
    }
    private void DrawRoute(MeshGenerationContext ctx){
        var p=ctx.painter2D;
        for(int j=1;j<10;j++){
            if(atlasBase==0&&!mission.CanStart(j+1))continue;
            Vector2 a=pins[j-1],b=pins[j];
            float length=(b-a).magnitude;
            if(length<1)continue;
            bool open=mission.CanStart(atlasBase+j+1);
            p.strokeColor=new Color(.02f,.08f,.16f,.85f);p.lineWidth=8;
            p.BeginPath();p.MoveTo(a);p.LineTo(b);p.Stroke();
            p.strokeColor=open?Teal:Ink;p.lineWidth=3.5f;
            float offset=mission.SelectedMission==atlasBase+j+1?Mathf.Repeat(Time.unscaledTime*24,18):0;
            for(float d=offset;d<length;d+=18){
                p.BeginPath();p.MoveTo(Vector2.Lerp(a,b,d/length));p.LineTo(Vector2.Lerp(a,b,(d+10)/length));p.Stroke();
            }
        }
    }
    private void RefreshAtlas(bool end){
        int n=mission.SelectedMission;
        if(n<1||n>20||n>10&&!mission.CanStart(11)||n<=10&&!mission.CanStart(n)){
            n=1;while(n<10&&mission.IsCompleted(n))n++;
            mission.SelectedMission=n;
        }
        atlasRing.style.scale=new Scale(Vector3.one*(1+.07f*Mathf.Sin(Time.unscaledTime*5)));
        if(Time.unscaledTime>=routeTick){routeTick=Time.unscaledTime+.08f;atlasRoute.MarkDirtyRepaint();}
        if(selected==n)return;
        bool enter=selected<0||atlasBase!=(n>10?10:0);selected=n;
        atlasBase=n>10?10:0;
        if(enter){
            if(n>10&&nextAtlas==null)nextAtlas=Resources.Load<Texture2D>("Breakout/Eclipse");
            var art=n>10?nextAtlas:firstAtlas;
            atlasArt.style.backgroundImage=art;region.image=art;
            int done=0;
            for(int j=1;j<=10;j++)if(mission.IsCompleted(atlasBase+j))done++;
            atlasHeading.text=n<=10?"THE LAST ESCAPE":"THE HIDDEN WAR";
            mapChapterCount.text=n>10&&mission.IsCompleted(20)?"THE STORY CONTINUES":done>0?done+" CLEARED":"MISSION MAP";
            ColorTab(firstTab,n<=10,!mission.CanStart(11));ColorTab(nextTab,n>10,!mission.CanStart(11));
        }
        if(enter)ResetAtlas();else PlaceAtlas();
        bool available=mission.CanStart(n);var record=mission.State.Record(n);
        DescribeMission(n,record,available);
        var site=n>10?EclipseStory.Sites[n-11]:Stops[n-1];region.uv=new Rect(Mathf.Clamp(site.x-.165f,0,.67f),Mathf.Clamp(1-site.y-.13f,0,.74f),.33f,.26f);
        region.MarkDirtyRepaint();
        mapAction.text=available?(n==mission.CurrentMission&&!mission.Home&&!end?"RESUME":mission.FinishedRun(n)?"REPLAY":"PLAY MISSION"):"LOCKED";
        mapAction.SetEnabled(available);
        mapAction.style.opacity=1;mapAction.style.color=Night;
        for(int i=0;i<10;i++){
            var b=missionButtons[i];int id=atlasBase+i+1;b.text=id.ToString("00");b.name="mission-"+id;bool active=id==n,open=mission.CanStart(id);
            b.style.display=open||atlasBase==10?DisplayStyle.Flex:DisplayStyle.None;
            b.style.backgroundColor=active?Gold:mission.IsCompleted(id)?Teal:Night;
            b.style.color=active||mission.IsCompleted(id)?Night:Ink;Border(b,active?Night:open?Teal:Ink,3);
            locks[i].style.display=open?DisplayStyle.None:DisplayStyle.Flex;badges[i].Show(mission.State.Record(id).bestStars);
        }
    }
}
