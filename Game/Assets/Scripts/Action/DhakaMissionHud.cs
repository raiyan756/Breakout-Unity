using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public sealed partial class DhakaMissionHud : MonoBehaviour
{
    public DhakaMissionOne mission;
    public VisualElement Root {get;private set;}
    public Vector2 Move {get;private set;}
    public bool AttackHeld {get;private set;}
    public bool PointerOverUI {get {if(Root?.panel==null||Mouse.current==null)return false;var p=Mouse.current.position.ReadValue();var e=Root.panel.Pick(RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(p.x,Screen.height-p.y)));return e!=null&&e!=Root&&e!=safe&&e!=play;}}
    private VisualElement safe,play,overlay,mapOverlay,stick,knob,hp,boss,bossHp,bossArmor;
    private Label contextLabel,objective,ammo,notice,heading,body,mapTitle,mapState,mapBody,bossName,targetLock;
    private Button context,reload,evade,melee,primary,secondary,music,quality,mapAction;
    private Button attack,boost,refillAmmo;private HudGlyph attackGlyph;private Label flightStats,missileLabel,flareLabel,rollLabel;
    private readonly Button[] missionButtons=new Button[10];
    private readonly Dictionary<EscapeActor,VisualElement> bars=new Dictionary<EscapeActor,VisualElement>();
    private int stickPointer=-1,attackPointer=-1;private bool stickIsTouch,attackIsTouch;
    private EscapeCommand pending;
    private string menuKey="";
    private static readonly Color Ink=new Color32(239,249,255,255),Paper=new Color32(11,30,48,225),
        Night=new Color32(6,20,36,255),Teal=new Color32(67,231,218,255),Coral=new Color32(255,88,79,255),
        Gold=new Color32(255,188,59,255),LineColor=new Color32(152,206,230,126);
    private static readonly string[] Names=ChapterRoutes.Names,Descriptions=ChapterRoutes.Descriptions;
    // Modal artwork covers the entire panel. Only interactive layers follow display cutouts.
    private readonly List<VisualElement> insetLayers=new List<VisualElement>();
    private Rect lastSafeArea;
    private Vector2Int lastScreen;
    private VisualElement SafeLayer(VisualElement parent)
    {
        var layer=new VisualElement{pickingMode=PickingMode.Ignore};
        layer.StretchToParentSize();
        layer.style.justifyContent=Justify.Center;
        layer.style.alignItems=Align.Center;
        parent.Add(layer);
        insetLayers.Add(layer);
        lastScreen=default;
        return layer;
    }
    private void RefreshSafeArea(Rect area,int width,int height)
    {
        if(width<=0||height<=0||area.width<=0||area.height<=0)return;
        if(lastScreen.x==width&&lastScreen.y==height&&area==lastSafeArea)return;
        lastSafeArea=area;lastScreen=new Vector2Int(width,height);
        foreach(var layer in insetLayers){
            layer.style.left=Length.Percent(100*area.xMin/width);
            layer.style.right=Length.Percent(100*(width-area.xMax)/width);
            layer.style.top=Length.Percent(100*(height-area.yMax)/height);
            layer.style.bottom=Length.Percent(100*area.yMin/height);
        }
    }
    private void Start()
    {
        if(EventSystem.current==null){var events=new GameObject("Campaign input events");events.AddComponent<EventSystem>();var module=events.AddComponent<InputSystemUIInputModule>();module.pointerBehavior=UIPointerBehavior.AllPointersAsIs;}
        var doc=gameObject.AddComponent<UIDocument>();var panel=Instantiate(mission.game.panel);panel.sortingOrder=30;panel.referenceResolution=new Vector2Int(1280,720);panel.match=1;doc.panelSettings=panel;
        Root=doc.rootVisualElement;Root.name="mission-ui";Root.pickingMode=PickingMode.Ignore;Root.style.unityFontDefinition=FontDefinition.FromFont(mission.game.font);Root.style.color=Ink;
        safe=SafeLayer(Root);play=new VisualElement{pickingMode=PickingMode.Ignore};play.StretchToParentSize();safe.Add(play);
        var stats=Panel(play);At(stats,24,20,280,70);stats.style.flexDirection=FlexDirection.Row;stats.style.paddingLeft=7;stats.style.paddingTop=7;
        Border(stats,LineColor,1);var portrait=new VisualElement{pickingMode=PickingMode.Ignore};portrait.style.width=54;portrait.style.height=54;portrait.style.marginRight=10;portrait.style.backgroundImage=Resources.Load<Texture2D>("Breakout/Portrait");Round(portrait,12);stats.Add(portrait);
        var info=new VisualElement{pickingMode=PickingMode.Ignore};info.style.flexGrow=1;info.style.width=160;stats.Add(info);hp=Bar(info,Teal,13);hp.parent.style.marginTop=8;ammo=Text(info,"",18);ammo.style.marginTop=5;
        objective=Text(play,"",17);At(objective,27,98,310,30);objective.style.backgroundColor=Paper;Round(objective,8);objective.style.paddingLeft=10;objective.style.whiteSpace=WhiteSpace.NoWrap;objective.style.textOverflow=TextOverflow.Ellipsis;objective.style.overflow=Overflow.Hidden;
        IconButton(play,"map",()=>mission.OpenMap(),"map",54,24,20,true);IconButton(play,"pause",()=>mission.SetPaused(true),"pause",54,88,20,true);
        var zoom=new VisualElement();zoom.style.position=Position.Absolute;zoom.style.right=25;zoom.style.top=88;zoom.style.flexDirection=FlexDirection.Row;play.Add(zoom);Button(zoom,"−",()=>mission.ChangeZoom(1),"zoom-out",42);Button(zoom,"+",()=>mission.ChangeZoom(-1),"zoom-in",42);
        notice=Text(play,"",18);notice.style.position=Position.Absolute;notice.style.top=148;notice.style.alignSelf=Align.Center;notice.style.backgroundColor=Paper;notice.style.paddingLeft=18;notice.style.paddingRight=18;notice.style.paddingTop=6;notice.style.paddingBottom=6;Round(notice,12);
        BuildTouch();
        refillAmmo=Button(play,"REFILL AMMO",()=>mission.RefillAmmo(),"refill-ammo",160);
        refillAmmo.style.position=Position.Absolute;refillAmmo.style.right=204;refillAmmo.style.bottom=320;refillAmmo.style.fontSize=18;refillAmmo.style.backgroundColor=Gold;refillAmmo.style.color=Night;refillAmmo.style.display=DisplayStyle.None;
        boss=Panel(play);boss.style.position=Position.Absolute;boss.style.top=22;boss.style.left=Length.Percent(35);boss.style.width=Length.Percent(30);bossName=Text(boss,"CAPTAIN",15);bossName.style.unityTextAlign=TextAnchor.MiddleCenter;bossHp=Bar(boss,Coral,8);bossArmor=Bar(boss,Gold,4);bossArmor.parent.style.marginTop=4;
        BuildChapterMenu();
        BuildMap();BuildGuidance();BuildCombatFeedback();BuildRadar();BuildEncounterCues();targetLock=Text(play,"",18);targetLock.style.position=Position.Absolute;targetLock.style.width=150;targetLock.style.unityTextAlign=TextAnchor.MiddleCenter;targetLock.style.color=Gold;targetLock.style.backgroundColor=Paper;Round(targetLock,5);
    }
    private void BuildTouch()
    {
        stick=new VisualElement{name="move-stick"};stick.style.position=Position.Absolute;stick.style.left=38;stick.style.bottom=76;stick.style.width=184;stick.style.height=184;stick.style.backgroundColor=new Color(.025f,.10f,.16f,.58f);Round(stick,92);Border(stick,Ink,2);stick.generateVisualContent+=DrawStick;play.Add(stick);
        knob=new VisualElement{pickingMode=PickingMode.Ignore};knob.style.position=Position.Absolute;knob.style.width=68;knob.style.height=68;knob.style.backgroundColor=new Color(.05f,.36f,.48f,.96f);Round(knob,34);Border(knob,Teal,4);stick.Add(knob);ResetKnob();
        stick.RegisterCallback<PointerDownEvent>(e=>{if(stickPointer!=-1)return;stickPointer=e.pointerId;stickIsTouch=e.pointerType=="touch";stick.CapturePointer(e.pointerId);SetStick(e.localPosition);e.StopPropagation();});
        stick.RegisterCallback<PointerMoveEvent>(e=>{if(e.pointerId==stickPointer)SetStick(e.localPosition);});stick.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId==stickPointer)ReleaseStick();});stick.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId==stickPointer)ReleaseStick();});stick.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==stickPointer){stickPointer=-1;Move=Vector2.zero;ResetKnob();}});
        attack=IconButton(play,"attack",()=>{},"attack",142,46,88,true,false);attack.style.backgroundColor=(Color)new Color32(193,65,32,233);
        reload=IconButton(play,"reload",()=>{if(mission.game.Flying)pending.missile=true;else pending.reload=true;},"reload",90,212,83,true,false);
        evade=IconButton(play,"dodge",()=>pending.dodge=true,"dodge",90,212,208,true,false);
        context=IconButton(play,"use",()=>pending.interact=true,"interact",102,65,275,true,false);contextLabel=Text(context,"",16);contextLabel.style.position=Position.Absolute;contextLabel.style.bottom=-28;contextLabel.style.left=-37;contextLabel.style.width=172;contextLabel.style.unityTextAlign=TextAnchor.MiddleCenter;contextLabel.style.backgroundColor=Paper;Round(contextLabel,6);
        melee=IconButton(play,"fist",()=>{if(mission.game.Flying)pending.flare=true;else pending.melee=true;},"melee",76,326,90,true,false);
        boost=Button(play,"BOOST",()=>pending.sprint=true,"boost",82);boost.style.position=Position.Absolute;boost.style.left=74;boost.style.bottom=285;boost.style.width=112;boost.style.height=58;
        flightStats=Text(play,"",15);flightStats.style.position=Position.Absolute;flightStats.style.alignSelf=Align.Center;flightStats.style.bottom=24;flightStats.style.backgroundColor=Paper;flightStats.style.paddingLeft=12;flightStats.style.paddingRight=12;Round(flightStats,8);
        missileLabel=FlightButtonLabel(reload);flareLabel=FlightButtonLabel(melee);rollLabel=FlightButtonLabel(evade);
        // The middle asks for assistance. Tapping the rim specifies direction on
        // pointer-down, so a shot never needs to wait for a drag or a release.
        aimRing=new VisualElement{pickingMode=PickingMode.Ignore};
        aimRing.style.position=Position.Absolute;
        aimRing.style.width=aimRing.style.height=2*AutoRadius;
        aimRing.style.left=aimRing.style.top=Length.Percent(50);
        aimRing.style.marginLeft=aimRing.style.marginTop=-AutoRadius;
        Border(aimRing,new Color(1,.91f,.63f,.58f),2);Round(aimRing,AutoRadius);
        attack.Add(aimRing);
        aimDot=new VisualElement{pickingMode=PickingMode.Ignore};
        aimDot.style.position=Position.Absolute;aimDot.style.width=aimDot.style.height=14;
        aimDot.style.backgroundColor=Gold;Round(aimDot,7);aimDot.style.display=DisplayStyle.None;
        attack.Add(aimDot);
        attack.RegisterCallback<PointerDownEvent>(e=>{
            if(e.button!=0)return;
            // A new touch-down is authoritative even if Android lost the previous
            // pointer-up while the movement finger was still down.
            if(attackPointer>=0){
                if(e.pointerType!="touch")return;
                ReleaseAttack();
            }
            attackPointer=e.pointerId;attackIsTouch=e.pointerType=="touch";AttackHeld=true;
            attack.CapturePointer(e.pointerId);e.StopPropagation();
            Vector2 delta=(Vector2)e.localPosition-attack.localBound.size*.5f;
            Vector2 direction=Vector2.zero;
            if(StickAims)direction=Move.normalized;
            else if(!mission.game.Flying&&delta.sqrMagnitude>=AutoRadius*AutoRadius)
                direction=new Vector2(delta.x,-delta.y).normalized;
            if(direction!=Vector2.zero){
                Vector2 dot=attack.contentRect.center+new Vector2(direction.x,-direction.y)*54;
                aimDot.style.left=dot.x-7;aimDot.style.top=dot.y-7;aimDot.style.display=DisplayStyle.Flex;
            }
            mission.PressFire(Move,direction);
        },TrickleDown.TrickleDown);
        attack.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId==attackPointer)ReleaseAttack();},TrickleDown.TrickleDown);
        attack.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId==attackPointer)ReleaseAttack();},TrickleDown.TrickleDown);
        attack.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==attackPointer)ReleaseAttack();});
    }
    private Label FlightButtonLabel(Button button){var label=Text(button,"",14);label.style.position=Position.Absolute;label.style.bottom=-24;label.style.left=Length.Percent(50);label.style.marginLeft=-53;label.style.width=106;label.style.unityTextAlign=TextAnchor.MiddleCenter;label.style.backgroundColor=Paper;Round(label,4);return label;}
    private void SetStick(Vector2 position){var delta=Vector2.ClampMagnitude(position-stick.contentRect.center,56);float amount=delta.magnitude/56;Move=amount<=.08f?Vector2.zero:new Vector2(delta.x,-delta.y).normalized*((amount-.08f)/.92f);knob.style.left=56+delta.x;knob.style.top=56+delta.y;}
    private void ResetKnob(){if(knob!=null){knob.style.left=56;knob.style.top=56;}}
    private void ReleaseStick(){int id=stickPointer;stickPointer=-1;Move=Vector2.zero;if(id>=0&&stick.HasPointerCapture(id))stick.ReleasePointer(id);ResetKnob();}
    private bool StickAims=>Move!=Vector2.zero&&!mission.game.Flying;
    private const int AutoRadius=40;
    private VisualElement aimDot,aimRing;
    private void ReleaseAttack(){
        int id=attackPointer;attackPointer=-1;AttackHeld=false;
        if(aimDot!=null)aimDot.style.display=DisplayStyle.None;
        if(attackGlyph!=null)attackGlyph.style.scale=new Scale(Vector3.one);
        if(id>=0&&attack.HasPointerCapture(id))attack.ReleasePointer(id);
    }
    public void ClearInput(){ReleaseStick();ReleaseAttack();ResetPinch();pending=default;}
    public EscapeCommand ConsumeInput(){
        var c=pending;pending=default;c.move=Move;
        bool onFoot=!mission.game.Flying&&!mission.journey.Driving&&!(mission.Second&&mission.eclipse.Riding);
        c.sprint|=onFoot&&Move.magnitude>.85f;
        // Held state is for pointer capture and visual feedback only.
        return c;
    }
    private void Primary()
    {
        int n=mission.CurrentMission;
        if(mission.Home)mission.StartMission(mission.FinishedRun(n));
        else if(mission.game.Stage==EscapeStage.Lost)mission.StartMission();
        else if(mission.game.Stage==EscapeStage.Won){if(n==20)mission.ShowHome();else if(n==10)mission.OpenMap();else mission.StartNumber(n+1,mission.FinishedRun(n+1));}
        else mission.SetPaused(false);
    }
    private void Secondary(){if(mission.Home||mission.game.Stage>=EscapeStage.Won)mission.StartMission(true);else mission.ShowHome();}
    private void Update()
    {
        if(Root==null)return;
        UpdatePinchZoom();
        if(!mission.MapOpen&&selected!=-1){selected=-1;ResetAtlas();}
        refillAmmo.style.display=mission.CanRefillAmmo?DisplayStyle.Flex:DisplayStyle.None;

        // A cancelled OS gesture must never leave a held action after every finger lifts.
        if(Touchscreen.current!=null){bool held=false;foreach(var finger in Touchscreen.current.touches)held|=finger.press.isPressed;if(!held){if(stickIsTouch&&stickPointer>=0)ReleaseStick();if(attackIsTouch&&attackPointer>=0)ReleaseAttack();}}
        RefreshSafeArea(Screen.safeArea,Screen.width,Screen.height);
        var g=mission.game;bool end=g.Stage>=EscapeStage.Won,modal=mission.Home||g.Paused||end,flying=g.Flying;
        play.style.display=!modal&&!mission.MapOpen?DisplayStyle.Flex:DisplayStyle.None;overlay.style.display=modal&&!mission.MapOpen&&!BriefingOpen?DisplayStyle.Flex:DisplayStyle.None;mapOverlay.style.display=mission.MapOpen?DisplayStyle.Flex:DisplayStyle.None;
        hp.style.width=Length.Percent(flying?g.air.Health/240*100:g.player.health);ammo.text=flying?g.air.Missiles+" missiles · "+Mathf.RoundToInt(g.air.Heat*100)+"% heat":!g.HasGun?"UNARMED":g.ReloadRemaining>0?"RELOADING":g.Magazine+" / "+g.Reserve;
        objective.text=mission.CurrentMission.ToString("00")+"  ·  "+mission.Objective;context.style.display=mission.Context().Length>0?DisplayStyle.Flex:DisplayStyle.None;context.tooltip=mission.Context();contextLabel.text=mission.Context();reload.style.display=g.HasGun||flying?DisplayStyle.Flex:DisplayStyle.None;melee.style.display=g.HasGun||flying?DisplayStyle.Flex:DisplayStyle.None;
        bool ranged=flying||g.HasGun||mission.journey.Driving||mission.Second&&mission.eclipse.Riding;
        aimRing.style.display=ranged&&!flying&&!StickAims?DisplayStyle.Flex:DisplayStyle.None;
        attackGlyph.SetKind(ranged?"attack":"fist");attack.tooltip=flying?"Cannon":ranged?(StickAims?"Aim at visible enemies in the stick direction":"Tap center for auto aim or tap the rim to aim"):"Punch";reload.tooltip=flying?"Missile":"Reload";evade.tooltip=flying?"Roll":"Dodge";melee.tooltip=flying?"Flare":"Melee";
        notice.text=mission.Notice;notice.style.display=Time.unscaledTime<mission.NoticeUntil&&!mission.Notice.StartsWith("MISSION ")?DisplayStyle.Flex:DisplayStyle.None;
        var captain=mission.breakout.Captain;bool fight=mission.CurrentMission==1&&mission.breakout.Step==BreakoutStep.Captain&&captain!=null&&captain.Actor.Alive;boss.style.display=fight?DisplayStyle.Flex:DisplayStyle.None;if(fight){bossName.text=captain.AttackName=="CAPTAIN"?"CAPTAIN":"CAPTAIN  ·  "+captain.AttackName;bossHp.style.width=Length.Percent(captain.Actor.health/captain.Actor.MaxHealth*100);bossArmor.style.width=Length.Percent(captain.Armor/240*100);}
                if(mission.CurrentMission==2){var life=mission.lifeline;bool warden=life.Step==LifelineStep.Warden&&life.Warden!=null&&life.Warden.Actor.Alive;boss.style.display=warden||life.Suspicion>0&&!life.Alarm?DisplayStyle.Flex:DisplayStyle.None;if(warden){bossName.text="WARDEN · "+life.Warden.AttackName;bossHp.style.width=Length.Percent(life.Warden.Actor.health/life.Warden.Actor.MaxHealth*100);bossArmor.style.width=Length.Percent(life.Warden.Plates*50);}else if(life.Suspicion>0&&!life.Alarm){bossName.text="DETECTION";bossHp.style.width=Length.Percent(life.Suspicion*100);bossArmor.style.width=0;}}
        bool inVehicle=mission.journey.Driving;
        boost.style.color=inVehicle&&mission.journey.BoostWait==0?Night:Ink;boost.style.backgroundColor=inVehicle&&mission.journey.BoostWait==0?Gold:Paper;
        boost.style.display=flying||inVehicle&&!mission.journey.Docking?DisplayStyle.Flex:DisplayStyle.None;flightStats.style.display=flying?DisplayStyle.Flex:DisplayStyle.None;missileLabel.style.display=flareLabel.style.display=rollLabel.style.display=flying?DisplayStyle.Flex:DisplayStyle.None;
        if(flying){var flight=mission.airfield.Flight;missileLabel.text=g.air.Missiles>0?"MISSILE "+g.air.Missiles:"REARMING";flareLabel.text=g.air.FlareCooldown>0?"FLARE "+Mathf.CeilToInt(g.air.FlareCooldown):"FLARE";rollLabel.text=g.air.RollCooldown>0?"ROLL "+Mathf.CeilToInt(g.air.RollCooldown):"ROLL";boost.text=flight.BoostCooldown>0?"BOOST "+Mathf.CeilToInt(flight.BoostCooldown):"BOOST";
            flightStats.text=Mathf.RoundToInt(flight.Speed*3.6f)+" km/h   ALT "+Mathf.RoundToInt(g.air.plane.position.y)+" m   HAVEN "+Mathf.RoundToInt(flight.RouteProgress*100)+"%"+(flight.Overheated?"   COOLING":flight.RadarZone?flight.RadarSafe?"   RADAR COVER":"   RADAR EXPOSED":"");
            if(flight.Ace!=null&&flight.Ace.Alive){boss.style.display=DisplayStyle.Flex;bossName.text="ACE · SPECTRE";bossHp.style.width=Length.Percent(flight.Ace.health/flight.Ace.MaxHealth*100);bossArmor.style.width=0;}
        }
        UpdateCombatFeedback(g,flying);UpdateBars();
        evade.style.display=DisplayStyle.Flex;
        bool traversal=mission.Inland&&(mission.journey.TransitionActive||mission.CurrentMission==5&&mission.journey.Leg==3);
        attack.style.display=traversal?DisplayStyle.None:DisplayStyle.Flex;
        if(mission.Inland){
            var route=mission.journey;
            if(route.Driving){
                boost.text=route.BoostRemaining>0?"SURGE":route.BoostWait>0?Mathf.CeilToInt(route.BoostWait)+" s":"BOOST";
            }
            if(route.Driving||traversal){melee.style.display=reload.style.display=evade.style.display=DisplayStyle.None;ammo.text=route.Status;}
            else if(route.Status.Length>0)ammo.text=route.Status;
            if(route.Boss!=null&&route.Boss.Alive){
                boss.style.display=DisplayStyle.Flex;bossName.text=route.Boss.name.ToUpperInvariant()+(route.Boating?(route.BossOpen?"  ·  OPEN":"  ·  SHIELD"):route.Shielded(route.Boss)?"  ·  SHIELD":"");
                bossHp.style.width=Length.Percent(route.Boss.health/route.Boss.MaxHealth*100);bossArmor.style.width=(route.Boating&&!route.BossOpen||route.Shielded(route.Boss))?Length.Percent(100):Length.Percent(0);
            }
        }
        if(mission.Second)RefreshEclipse();
        bool approach=flying&&mission.airfield.Flight.Phase==DhakaFlightPhase.Approach;
        bool battle=flying&&mission.airfield.Flight.Phase==DhakaFlightPhase.Battle;
        if(flying&&!battle){
            attack.style.display=evade.style.display=reload.style.display=melee.style.display=boost.style.display=DisplayStyle.None;
            missileLabel.style.display=flareLabel.style.display=rollLabel.style.display=DisplayStyle.None;
            ammo.text=approach?"HAVEN RUNWAY":mission.airfield.Flight.Phase==DhakaFlightPhase.Takeoff?"AUTO CLIMB":"TOUCHDOWN";
        }
        targetLock.style.display=approach||battle?DisplayStyle.Flex:DisplayStyle.None;
        if(approach||battle){var target=approach?mission.airfield.Flight.Destination:g.air.Target!=null?g.air.Target.transform.position:g.air.plane.position+g.air.plane.forward*70;var p=g.view.WorldToScreenPoint(target);targetLock.style.display=p.z>0?DisplayStyle.Flex:DisplayStyle.None;targetLock.style.left=Mathf.Clamp(p.x/Screen.width*Root.worldBound.width-70-play.worldBound.xMin,10,play.worldBound.width-150);targetLock.style.top=Mathf.Clamp((1-p.y/Screen.height)*Root.worldBound.height+22-play.worldBound.yMin,110,play.worldBound.height-210);targetLock.text=approach?"[ "+mission.airfield.Flight.ApproachCue+" ]":g.air.Target==null?"+":g.air.Lock>=1?"[ LOCKED ]":"[ "+Mathf.RoundToInt(g.air.Lock*100)+"% ]";if(g.air.MissileWarning){notice.text="MISSILE INBOUND";notice.style.display=DisplayStyle.Flex;}}
        if(!modal&&!mission.MapOpen)RefreshEncounterCues();
        AnimateInterface(modal,end);
        if(!modal){menuKey="";return;}
        string mode=mission.Home?"home":g.Stage==EscapeStage.Lost?"lost":g.Stage==EscapeStage.Won?"won":"pause",key=mode+mission.CurrentMission+mission.Completed+mission.MissionStarted;
        if(key!=menuKey){menuKey=key;RenderMenu(mode);}
        if(mission.MapOpen)RefreshAtlas(end);
    }
    private readonly List<EscapeActor> staleBars=new List<EscapeActor>();
    private void UpdateBars()
    {
        var remove=staleBars;remove.Clear();foreach(var pair in bars)if(pair.Key==null||!pair.Key.Alive){pair.Value.RemoveFromHierarchy();remove.Add(pair.Key);}foreach(var e in remove)bars.Remove(e);
        foreach(var e in mission.game.enemies){if(e==null||!e.Alive||(e.captain!=null||e.warden!=null))continue;if(!bars.TryGetValue(e,out var box)){var fill=Bar(play,Coral,5);box=fill.parent;box.style.position=Position.Absolute;box.style.width=46;box.style.height=5;bars[e]=box;}bool visible=e.gameObject.activeInHierarchy&&Vector3.Distance(e.transform.position,mission.game.player.transform.position)<16&&(e.LastHit>Time.time-5||mission.CanEngage(e));var p=mission.game.view.WorldToScreenPoint(e.transform.position+Vector3.up*2.5f);box.style.display=visible&&p.z>0?DisplayStyle.Flex:DisplayStyle.None;box.style.left=p.x/Screen.width*Root.worldBound.width-play.worldBound.xMin-23;box.style.top=(1-p.y/Screen.height)*Root.worldBound.height-play.worldBound.yMin;box[0].style.width=Length.Percent(Mathf.Clamp01(e.health/e.MaxHealth)*100);box[0].style.backgroundColor=e.Windup>0?Gold:Coral;}
    }
    private VisualElement Bar(VisualElement parent,Color color,int height){var track=new VisualElement{pickingMode=PickingMode.Ignore};track.style.height=height;track.style.minHeight=height;track.style.flexShrink=0;track.style.backgroundColor=new Color(.19f,.28f,.28f,.3f);Round(track,5);parent.Add(track);var fill=new VisualElement{pickingMode=PickingMode.Ignore};fill.style.height=Length.Percent(100);fill.style.width=Length.Percent(100);fill.style.backgroundColor=color;Round(fill,5);track.Add(fill);return fill;}
    private Button IconButton(VisualElement parent,string icon,Action action,string name,int size,float x,float y,bool right=false,bool top=true){var b=Button(parent,"",action,name,size);b.style.position=Position.Absolute;if(right)b.style.right=x;else b.style.left=x;if(top)b.style.top=y;else b.style.bottom=y;b.style.height=size;b.style.minHeight=size;b.style.marginTop=0;b.style.overflow=Overflow.Visible;Round(b,size/2);var glyph=new HudGlyph(icon,name=="interact"?Night:Ink);if(name=="attack")attackGlyph=glyph;glyph.StretchToParentSize();b.Add(glyph);return b;}
    private VisualElement Panel(VisualElement parent){var e=new VisualElement{pickingMode=PickingMode.Ignore};e.style.backgroundColor=Paper;e.style.paddingLeft=14;e.style.paddingRight=14;e.style.paddingTop=10;e.style.paddingBottom=10;Round(e,14);parent.Add(e);return e;}
    private VisualElement Overlay(VisualElement parent){var e=new VisualElement();e.StretchToParentSize();e.style.backgroundColor=new Color(.24f,.39f,.39f,.68f);e.style.justifyContent=Justify.Center;e.style.alignItems=Align.Center;parent.Add(e);return e;}
    private Label Text(VisualElement parent,string value,int size){var l=new Label(value){pickingMode=PickingMode.Ignore};l.style.fontSize=size;l.style.color=Ink;l.style.whiteSpace=WhiteSpace.Normal;l.style.marginBottom=3;parent.Add(l);return l;}
    private Button Button(VisualElement parent,string value,Action action,string name,float width=0){var b=new Button(()=>{if(name!="attack"&&mission.game.fx!=null)mission.game.fx.Sound(EscapeSound.Pickup,Vector3.zero,.12f);action();}){text=value,name=name};b.style.minHeight=44;b.style.fontSize=16;b.style.marginTop=6;b.style.marginRight=5;b.style.backgroundColor=Paper;b.style.color=Ink;Border(b,LineColor,1);Round(b,7);b.style.unityFontStyleAndWeight=FontStyle.Bold;b.style.unityTextAlign=TextAnchor.MiddleCenter;if(width>0)b.style.width=width;parent.Add(b);return b;}
    private static void At(VisualElement e,float x,float y,float w,float h){e.style.position=Position.Absolute;e.style.left=x;e.style.top=y;e.style.width=w;e.style.height=h;}
    private static void Round(VisualElement e,float n){e.style.borderTopLeftRadius=n;e.style.borderTopRightRadius=n;e.style.borderBottomLeftRadius=n;e.style.borderBottomRightRadius=n;}
    private static void Border(VisualElement e,Color c,float n){e.style.borderTopColor=c;e.style.borderRightColor=c;e.style.borderBottomColor=c;e.style.borderLeftColor=c;e.style.borderTopWidth=n;e.style.borderRightWidth=n;e.style.borderBottomWidth=n;e.style.borderLeftWidth=n;}
}
internal sealed class HudGlyph : VisualElement
{
    private string Kind;public void SetKind(string value){if(Kind==value)return;Kind=value;MarkDirtyRepaint();}
    public HudGlyph(string kind,Color color){Kind=kind;pickingMode=PickingMode.Ignore;generateVisualContent+=ctx=>{var p=ctx.painter2D;p.strokeColor=color;p.lineWidth=Mathf.Clamp(contentRect.width*.06f,2.3f,6);float s=Mathf.Min(contentRect.width,contentRect.height)*.48f;Vector2 o=contentRect.center;
        Action<float,float,float,float> line=(x,y,a,b)=>{p.BeginPath();p.MoveTo(o+new Vector2(x,y)*s);p.LineTo(o+new Vector2(a,b)*s);p.Stroke();};
        Action<float,float,float> circle=(x,y,r)=>{p.BeginPath();for(int i=0;i<=32;i++){var v=o+new Vector2(x+Mathf.Cos(i*Mathf.PI/16)*r,y+Mathf.Sin(i*Mathf.PI/16)*r)*s;if(i==0)p.MoveTo(v);else p.LineTo(v);}p.Stroke();};
        if(Kind=="drop"){
            line(0,-.77f,0,.12f);line(-.34f,-.2f,0,.13f);line(.34f,-.2f,0,.13f);
            line(-.52f,.34f,.52f,.34f);line(-.52f,.65f,.52f,.65f);
            line(-.52f,.34f,-.52f,.65f);line(.52f,.34f,.52f,.65f);
        }
        else if(Kind=="flight"){
            line(0,-.72f,.17f,-.17f);line(.17f,-.17f,.69f,.22f);line(.69f,.22f,.12f,.16f);line(.12f,.16f,.12f,.55f);
            line(0,-.72f,-.17f,-.17f);line(-.17f,-.17f,-.69f,.22f);line(-.69f,.22f,-.12f,.16f);line(-.12f,.16f,-.12f,.55f);line(-.3f,.56f,.3f,.56f);
        }
        else if(Kind=="flare"){
            for(int j=0;j<8;j++){float x=Mathf.Sin(j*Mathf.PI/4),y=Mathf.Cos(j*Mathf.PI/4);line(x*.23f,y*.23f,x*.72f,y*.72f);}
        }
        else if(Kind=="lock"){
            p.lineWidth=2.2f;circle(0,-.2f,.34f);
            line(-.45f,0,.45f,0);line(-.45f,0,-.45f,.5f);line(.45f,0,.45f,.5f);line(-.45f,.5f,.45f,.5f);
        }
        else if(Kind=="signal"){for(int j=-3;j<=3;j++){float h=.72f-.18f*Mathf.Abs(j);line(j*.22f,-h,j*.22f,h);}}
        else if(Kind=="jump"){line(0,-.65f,0,.41f);line(0,-.65f,-.46f,-.18f);line(0,-.65f,.46f,-.18f);line(-.56f,.65f,.56f,.65f);}
        else if(Kind=="attack"){circle(0,0,.5f);line(-.8f,0,-.3f,0);line(.3f,0,.8f,0);line(0,-.8f,0,-.3f);line(0,.3f,0,.8f);}
        else if(Kind=="pause"){line(-.25f,-.6f,-.25f,.6f);line(.25f,-.6f,.25f,.6f);}
        else if(Kind=="map"){line(-.65f,-.45f,-.65f,.6f);line(-.65f,-.45f,-.2f,-.65f);line(-.2f,-.65f,.25f,-.4f);line(.25f,-.4f,.65f,-.6f);line(.65f,-.6f,.65f,.45f);line(.65f,.45f,.25f,.65f);line(.25f,.65f,-.2f,.4f);line(-.2f,.4f,-.65f,.6f);line(-.2f,-.65f,-.2f,.4f);line(.25f,-.4f,.25f,.65f);}
        else if(Kind=="reload"){circle(0,0,.55f);line(.52f,-.15f,.72f,-.55f);line(.52f,-.15f,.15f,-.4f);}
        else if(Kind=="dodge"){line(-.65f,.25f,.55f,-.25f);line(.55f,-.25f,.05f,-.6f);line(.55f,-.25f,.4f,.35f);line(-.6f,.55f,0,.3f);}
        else if(Kind=="fist"){line(-.5f,-.4f,.5f,-.4f);line(.5f,-.4f,.5f,.35f);line(.5f,.35f,-.2f,.6f);line(-.2f,.6f,-.55f,0);line(-.55f,0,-.5f,-.4f);for(int i=0;i<3;i++)line(-.25f+i*.25f,-.4f,-.25f+i*.25f,0);}
        else{circle(0,0,.6f);line(0,-.35f,0,.35f);line(-.35f,0,.35f,0);}
    };}
}
