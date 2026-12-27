using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private Button sound,haptics;
    private VisualElement settingsRow;
    private Label chapterLabel,missionLabel,bestLine,challengeLine;
    private RatingStars resultStars,mapStars;
    private VisualElement menuArt,menuContent,options;
    private Label campaignProgress,brand;
    private float entered;
    private static void Bold(Label label,Color tint){
        label.style.color=tint;label.style.unityFontStyleAndWeight=FontStyle.Bold;
    }
    private static void Accent(Button b){
        b.style.backgroundColor=Gold;b.style.color=Night;b.style.fontSize=22;
        Border(b,new Color(1,.86f,.46f),2);b.style.height=64;b.style.minHeight=64;
        b.style.borderTopLeftRadius=b.style.borderBottomRightRadius=18;
    }
    private static void Row(VisualElement v){v.style.flexDirection=FlexDirection.Row;v.style.alignItems=Align.Center;}
    private static void Space(VisualElement v,int h){v.style.height=h;v.style.minHeight=h;}
    private static void Width(VisualElement v,float pct){v.style.width=Length.Percent(pct);}
    private static void DrawMenuShade(MeshGenerationContext context){
        var r=context.visualElement.contentRect;
        var mesh=context.Allocate(6,12);
        for(int column=0;column<3;column++){
            var tone=new Color(.015f,.06f,.12f,column==2?0:.72f);
            float x=r.width*(column==0?0:column==1?.22f:.67f);
            mesh.SetNextVertex(new Vertex{position=new Vector3(x,0,Vertex.nearZ),tint=tone});
            mesh.SetNextVertex(new Vertex{position=new Vector3(x,r.height,Vertex.nearZ),tint=tone});
        }
        for(ushort i=0;i<=2;i+=2){
            mesh.SetNextIndex(i);mesh.SetNextIndex((ushort)(i+2));mesh.SetNextIndex((ushort)(i+1));
            mesh.SetNextIndex((ushort)(i+1));mesh.SetNextIndex((ushort)(i+2));mesh.SetNextIndex((ushort)(i+3));
        }
    }
    private void BuildChapterMenu()
    {
        overlay=Overlay(Root);overlay.name="menu-backdrop";
        overlay.style.backgroundColor=Night;
        overlay.style.overflow=Overflow.Hidden;
        menuArt=new VisualElement{name="menu-art",pickingMode=PickingMode.Ignore};
        menuArt.StretchToParentSize();
        menuArt.style.backgroundImage=Resources.Load<Texture2D>("Breakout/Horizon");
        menuArt.style.backgroundSize=new BackgroundSize(BackgroundSizeType.Cover);
        overlay.Add(menuArt);
        var shade=new VisualElement{pickingMode=PickingMode.Ignore};shade.StretchToParentSize();overlay.Add(shade);
        shade.generateVisualContent+=DrawMenuShade;
        menuContent=new VisualElement{pickingMode=PickingMode.Ignore};SafeLayer(overlay).Add(menuContent);
        menuContent.style.alignSelf=Align.FlexStart;menuContent.style.marginLeft=Length.Percent(6);
        menuContent.style.width=446;menuContent.style.maxWidth=Length.Percent(51);
        var mark=new VisualElement();Row(mark);menuContent.Add(mark);
        for(int j=0;j<3;j++){
            var slash=new VisualElement();slash.style.backgroundColor=j==0?Teal:Gold;
            slash.style.rotate=new Rotate(new Angle(16,AngleUnit.Degree));slash.style.width=7;
            slash.style.marginRight=5;Space(slash,19);mark.Add(slash);
        }
        chapterLabel=Text(mark,"  THE LAST ESCAPE",14);
        Bold(chapterLabel,Ink);chapterLabel.style.letterSpacing=2;
        brand=Text(menuContent,"BREAKOUT",76);brand.style.whiteSpace=WhiteSpace.NoWrap;
        brand.style.unityFontStyleAndWeight=FontStyle.BoldAndItalic;brand.style.letterSpacing=-3;
        brand.style.marginBottom=0;Space(brand,100);brand.style.unityTextAlign=TextAnchor.MiddleLeft;
        campaignProgress=Text(menuContent,"",16);Bold(campaignProgress,Gold);
        var accent=new VisualElement();Space(accent,4);accent.style.width=74;accent.style.backgroundColor=Teal;
        accent.style.marginTop=8;accent.style.marginBottom=14;menuContent.Add(accent);
        missionLabel=Text(menuContent,"",16);Bold(missionLabel,Teal);
        heading=Text(menuContent,"",33);Bold(heading,Ink);
        resultStars=new RatingStars();menuContent.Add(resultStars);
        body=Text(menuContent,"",19);body.style.marginBottom=12;
        challengeLine=Text(menuContent,"",16);Bold(challengeLine,Gold);
        bestLine=Text(menuContent,"",15);bestLine.style.marginBottom=5;
        body.style.maxHeight=124;
        primary=Button(menuContent,"PLAY",Primary,"primary");Accent(primary);
        var links=new VisualElement();Row(links);menuContent.Add(links);
        var map=Button(links,"MISSION MAP",mission.OpenMap,"menu-map");map.style.flexGrow=1;Space(map,55);
        var icon=new HudGlyph("map",Teal);At(icon,14,12,28,28);map.Add(icon);map.style.paddingLeft=32;
        secondary=Button(links,"",Secondary,"secondary");secondary.style.flexGrow=1;Space(secondary,55);
        var tools=new VisualElement();Row(tools);menuContent.Add(tools);
        var radio=Button(tools,"BRIEFING",BeginBriefing,"briefing-replay");radio.style.flexGrow=1;Space(radio,50);
        var settings=Button(tools,"SETTINGS",()=>options.style.display=DisplayStyle.Flex,"options");
        settings.style.flexGrow=1;Space(settings,50);
        options=Overlay(overlay);options.style.backgroundColor=new Color(.02f,.06f,.12f,.85f);
        var box=Panel(SafeLayer(options));box.style.width=456;Border(box,LineColor,2);
        Bold(Text(box,"SYSTEM   /   SETTINGS",24),Teal);
        settingsRow=new VisualElement();box.Add(settingsRow);
        music=Setting("music","music",true);sound=Setting("sound","sound",true);
        haptics=Setting("vibration","vibration",false);quality=Setting("frame-rate","fast",true);
        Accent(Button(box,"DONE",()=>options.style.display=DisplayStyle.None,"close-options"));
        options.style.display=DisplayStyle.None;
        BuildProfile(tools);ApplyPreferences();
    }
    private bool regionReveal;
    private Button Setting(string id,string key,bool initial)
    {
        var button=Button(settingsRow,"",()=>{
            PlayerPrefs.SetInt("chapter."+key,Enabled(key,initial)?0:1);PlayerPrefs.Save();ApplyPreferences();
            if(key=="vibration")mission.game.fx.Pulse();
        },id);
        Space(button,62);button.style.fontSize=19;
        return button;
    }
    private static bool Enabled(string key,bool initial=true)=>PlayerPrefs.GetInt("chapter."+key,initial?1:0)==1;
    private void ApplyPreferences()
    {
        var fx=mission.game.fx;fx.SetPreferences(Enabled("music"),Enabled("sound"),Enabled("vibration",false));
        Application.targetFrameRate=Enabled("fast")?60:30;
        music.text="Music  "+(fx.MusicOn?"ON":"OFF");sound.text="Sound  "+(fx.SoundOn?"ON":"OFF");
        haptics.text="Vibration  "+(fx.HapticsOn?"ON":"OFF");quality.text="Frame rate    /    "+Application.targetFrameRate+" FPS";
    }
    private void RenderMenu(string mode)
    {
        int n=mission.CurrentMission;var g=mission.game;var record=mission.Run;
        bool won=mode=="won",home=mode=="home",final=won&&n%10==0;
        int offset=n>10?10:0;
        chapterLabel.text=n>10?"  THE HIDDEN WAR":"  THE LAST ESCAPE";
        HideProfile();entered=Time.unscaledTime;
        options.style.display=DisplayStyle.None;
        int cleared=0,stars=0;
        for(int j=0;j<10;j++){
            bool done=mission.IsCompleted(offset+j+1);
            if(done)cleared++;
            stars+=mission.State.Record(offset+j+1).bestStars;
        }
        Space(brand,won?75:home?86:84);brand.style.fontSize=won?58:home?72:68;
        Space(heading,50);heading.style.fontSize=30;heading.style.unityTextAlign=TextAnchor.MiddleLeft;
        heading.style.whiteSpace=WhiteSpace.NoWrap;
        body.style.fontSize=won?17:18;body.style.marginBottom=won?3:10;
        regionReveal=won&&n==10;
        campaignProgress.text=regionReveal?"NEW REGION UNLOCKED":cleared==0?"STORY MODE":cleared+" CLEARED     ·     "+stars+" STARS EARNED";
        if(regionReveal)chapterLabel.text="  HAVEN    /    TRANSMISSION";
        missionLabel.text="MISSION  "+n.ToString("00")+(home?"":"   /   "+mission.Title.ToUpperInvariant());
        brand.text=home?"BREAKOUT":won?"VICTORY":mode=="lost"?"DEFEAT":"PAUSED";
        brand.style.color=mode=="lost"?Coral:Ink;
        bool finished=mission.FinishedRun(n);
        bestLine.text=record.Best;
        bestLine.style.display=record.bestStars>0&&home?DisplayStyle.Flex:DisplayStyle.None;
        challengeLine.text="BONUS     "+ChapterRecord.Clock(ChapterRecord.Target(n))+"    /    "+ChapterRecord.Challenge(n);
        challengeLine.style.display=won?DisplayStyle.Flex:DisplayStyle.None;
        resultStars.Show(won?record.lastStars:home?record.bestStars:0);
        secondary.style.display=DisplayStyle.Flex;
        heading.style.display=mode=="pause"?DisplayStyle.None:DisplayStyle.Flex;
        if(home){
            heading.text=mission.Title;body.text=EclipseStory.Summary(n);
            primary.text=finished?"REPLAY":mission.MissionStarted?"CONTINUE":"PLAY";
            secondary.text="RESTART";secondary.style.display=mission.MissionStarted&&!finished?DisplayStyle.Flex:DisplayStyle.None;
        }else if(mode=="lost"){
            heading.text="Regroup at checkpoint";
            body.text=mission.Second?mission.eclipse.Failure:mission.Inland?mission.journey.Failure:n==10&&mission.airfield.Airborne?"Watch the lock indicator and incoming alerts.":n==2&&mission.lifeline.FailureReason.Length>0?mission.lifeline.FailureReason:"Stay clear of damage for five seconds to start healing.";
            primary.text="RETRY CHECKPOINT";secondary.text="RESTART";
        }else if(won){
            heading.text=final?(n==20?"The story continues…":"The Hidden War"):"Mission complete";
            body.text=(n>10?EclipseStory.Ending[n-11]:ChapterRoutes.Endings[n-1])+"\n"+ChapterRecord.Clock(record.seconds)+"    /    "+record.lastScore.ToString("N0")+" pts"+(n==2?"    /    "+mission.lifeline.Rating:"");
            primary.text=n==20?"MAIN MENU":n==10?"OPEN MAP":"NEXT MISSION";secondary.text="REPLAY";
        }else{
            primary.text="RESUME";secondary.text="MAIN MENU";
            body.text=mission.Hint;
        }
    }
}

internal sealed class RatingStars:VisualElement
{
    private int count=-1;
    public RatingStars()
    {
        pickingMode=PickingMode.Ignore;style.width=114;style.height=35;generateVisualContent+=Draw;
    }
    public void Show(int value)
    {
        if(count==value)return;
        count=value;style.display=value==0?DisplayStyle.None:DisplayStyle.Flex;MarkDirtyRepaint();
    }
    private void Draw(MeshGenerationContext context)
    {
        var p=context.painter2D;float scale=contentRect.width/114f;
        for(int i=0;i<3;i++){
            p.fillColor=i<count?new Color(.97f,.65f,.11f):new Color(.73f,.77f,.71f);
            p.BeginPath();
            for(int j=0;j<10;j++){
                float a=j*Mathf.PI/5;var v=scale*(new Vector2(17+i*38,17)+new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*(j%2==0?16:7.8f));
                if(j==0)p.MoveTo(v);else p.LineTo(v);
            }
            p.ClosePath();p.Fill();
        }
    }
}
