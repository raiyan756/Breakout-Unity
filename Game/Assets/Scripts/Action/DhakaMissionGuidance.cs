using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    public bool BriefingOpen {get;private set;}
    private VisualElement briefing,guideCard;
    private Label radioSpeaker,radioLine,radioCount,guideText,waypoint;
    private Button radioNext,radioBack;
    private bool briefingWasPaused;
    private int radioIndex;
    private string lastGuide="";
    private float guideUntil;
    private readonly string[][] conversations=EclipseStory.Radio();
    private VisualElement radioPortrait;
    private Image speakerImage;
    private void BuildGuidance()
    {
        var help=Button(play,"?",()=>{manualHintUntil=guideUntil=Time.unscaledTime+12;},"help",38);help.style.position=Position.Absolute;help.style.left=342;help.style.top=94;help.style.minHeight=44;help.style.height=44;
        guideCard=Panel(play);At(guideCard,27,133,310,70);
        guideCard.style.height=StyleKeyword.Auto;
        guideCard.style.minHeight=70;
        guideCard.style.paddingTop=8;guideCard.style.paddingBottom=8;guideText=Text(guideCard,"",16);
        waypoint=Text(play,"",14);waypoint.name="objective-direction";waypoint.style.position=Position.Absolute;waypoint.style.width=180;waypoint.style.height=28;waypoint.style.unityTextAlign=TextAnchor.MiddleCenter;waypoint.style.backgroundColor=Paper;Round(waypoint,10);
        briefing=Overlay(Root);briefing.style.display=DisplayStyle.None;var box=Panel(SafeLayer(briefing));box.style.width=570;box.style.maxWidth=Length.Percent(90);box.style.paddingLeft=28;box.style.paddingRight=28;box.style.paddingTop=24;box.style.paddingBottom=24;
        Text(box,"MISSION RADIO",14).style.color=Teal;radioSpeaker=Text(box,"",27);radioLine=Text(box,"",21);radioLine.style.minHeight=100;radioLine.style.marginTop=12;radioLine.style.marginBottom=14;radioCount=Text(box,"",13);
        var buttons=new VisualElement();buttons.style.flexDirection=FlexDirection.Row;box.Add(buttons);radioBack=Button(buttons,"BACK",()=>{radioIndex=Mathf.Max(0,radioIndex-1);RenderRadio();},"briefing-back",105);radioNext=Button(buttons,"NEXT",()=>{if(radioIndex==conversations[mission.CurrentMission-1].Length-1)CloseBriefing();else{radioIndex++;RenderRadio();}},"briefing-next",180);radioNext.style.backgroundColor=Teal;radioNext.style.color=Color.white;Button(buttons,"SKIP",CloseBriefing,"briefing-skip",100);
        Border(box,LineColor,2);box.style.width=646;
        briefing.style.backgroundColor=new Color(.02f,.06f,.12f,.64f);
        radioPortrait=new VisualElement();At(radioPortrait,26,20,80,80);box.Add(radioPortrait);
        speakerImage=new Image{image=Resources.Load<Texture2D>("Breakout/Horizon"),uv=new Rect(.62f,.495f,.21f,.374f),scaleMode=ScaleMode.StretchToFill};
        speakerImage.StretchToParentSize();radioPortrait.Add(speakerImage);
        var signal=new HudGlyph("signal",Teal){name="comms"};signal.StretchToParentSize();radioPortrait.Add(signal);
        Round(radioPortrait,14);radioPortrait.style.backgroundColor=Night;radioPortrait.style.overflow=Overflow.Hidden;
        Border(radioPortrait,Teal,2);
        box[0].style.marginLeft=radioSpeaker.style.marginLeft=98;
        Bold(radioSpeaker,Gold);radioLine.style.marginTop=35;radioCount.style.color=Teal;
        Accent(radioNext);Space(radioBack,64);
        foreach(var b in buttons.Children()){b.style.flexGrow=1;Space(b,60);}
        waypoint.style.color=Gold;waypoint.style.fontSize=16;Bold(waypoint,Gold);
    }
    public void BeginBriefing()
    {
        if(BriefingOpen)return;briefingWasPaused=mission.game.Paused;mission.game.Paused=true;ClearInput();radioIndex=0;BriefingOpen=true;briefing.style.display=DisplayStyle.Flex;briefing.BringToFront();RenderRadio();
    }
    public void CloseBriefing(){if(!BriefingOpen)return;BriefingOpen=false;briefing.style.display=DisplayStyle.None;mission.game.Paused=briefingWasPaused;ClearInput();guideUntil=Time.unscaledTime+4;}
    private void RenderRadio(){var lines=conversations[mission.CurrentMission-1];var line=lines[radioIndex].Split('|');radioSpeaker.text=line[0];bool ryan=line[0]=="RYAN";speakerImage.style.display=ryan?DisplayStyle.Flex:DisplayStyle.None;radioPortrait.Q("comms").style.display=ryan?DisplayStyle.None:DisplayStyle.Flex;radioLine.text=line[1];radioCount.text=(radioIndex+1)+" / "+lines.Length+"  ·  "+mission.Title;radioNext.text=radioIndex==lines.Length-1?"LET'S GO":"NEXT";radioBack.SetEnabled(radioIndex>0);}
    private void LateUpdate(){UpdateGuidance();}
    private void UpdateGuidance()
    {
        if(guideCard==null||!mission.game.Active||mission.MapOpen||BriefingOpen)return;
        string key=mission.CurrentMission+":"+mission.Hint;if(key!=lastGuide){lastGuide=key;guideUntil=Time.unscaledTime+4;guideText.text=mission.Hint;}
        guideCard.style.display=Time.unscaledTime<guideUntil&&(!bossCueVisible||Time.unscaledTime<manualHintUntil)?DisplayStyle.Flex:DisplayStyle.None;
        bool show=mission.game.Active&&(!mission.journey.Driving||mission.journey.Docking)&&!mission.MapOpen&&!BriefingOpen&&!mission.game.Flying;waypoint.style.display=show?DisplayStyle.Flex:DisplayStyle.None;
        if(show){var camera=mission.game.view;var p=camera.WorldToViewportPoint(mission.Target+Vector3.up*1.8f);float w=Root.worldBound.width,h=Root.worldBound.height;var pos=new Vector2(p.x,1-p.y);bool outside=pos.x<.12f||pos.x>.83f||pos.y<.29f||pos.y>.7f;if(p.z<0)pos=Vector2.one-pos;var d=pos-new Vector2(.5f,.5f);string arrow=Mathf.Abs(d.x)>Mathf.Abs(d.y)?d.x>0?">":"<":d.y>0?"v":"^";pos.x=Mathf.Clamp(pos.x,.15f,.82f);pos.y=Mathf.Clamp(pos.y,.3f,.7f);if(pos.x>.66f){pos.y=Mathf.Clamp(pos.y,.36f,.42f);pos.x=Mathf.Min(pos.x,.76f);}else if(pos.x<.29f){pos.y=Mathf.Clamp(pos.y,.4f,.46f);pos.x=Mathf.Max(pos.x,.19f);}waypoint.style.left=pos.x*w-90-play.worldBound.xMin;waypoint.style.top=pos.y*h-play.worldBound.yMin;float distance=Vector3.Distance(mission.Target,mission.game.player.transform.position);bool bossFight=mission.CurrentMission==1&&mission.breakout.Step==BreakoutStep.Captain||mission.CurrentMission==2&&mission.lifeline.Step==LifelineStep.Warden&&mission.lifeline.Remote;if(!outside&&(bossFight||distance<3))waypoint.style.display=DisplayStyle.None;waypoint.text=(outside?arrow+"  ":"◆  ")+(distance<3?"USE "+(mission.Context().Length>0?mission.Context():"OBJECTIVE"):Mathf.CeilToInt(distance)+" m");}
    }
}
