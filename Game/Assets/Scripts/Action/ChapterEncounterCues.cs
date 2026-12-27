using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class InlandJourney
{
    public string EncounterCue {
        get{
            if(Boss==null||!Boss.Alive||TransitionActive)return "";
            bool danger=bossWarning!=null&&bossWarning.gameObject.activeSelf;
            switch(Number){
                case 3:return BossOpen?"SHIELD DOWN   /   FIRE NOW":"SHIELD UP   /   DODGE THE LANE";
                case 4:return danger?(hunterDash?"DODGE SIDEWAYS":"LEAVE THE GOLD MARK"):"WATCH FOR GOLD MARKS";
                case 6:
                    if(SignalWarning)return "TAP DUCK NOW";
                    if(danger)return slam?"MOVE OUT OF THE RING":"DODGE THE CHARGE";
                    return conductorRest>0?"EXPOSED   /   FIRE NOW":"KEEP CLEAR OF THE CHARGE";
                case 7:return danger?"STEER OUT OF THE LANE":"STAY MOBILE   /   FIRE NOW";
                case 8:return danger?"LEAVE THE PULSE RING":ShieldCircuit?"FIND PANEL   /   CUT POWER":Shielded(Boss)?"SHIELD UP   /   LEAVE THE RING":"SHIELD DOWN   /   FIRE NOW";
                case 9:
                    if(collapse>0&&P.z<Plan.Length-12)return "RUN FORWARD  /  ROOF FALLING";
                    if(danger||rivals.Count>0&&rivals[0].armor!=null&&rivals[0].armor.gameObject.activeSelf)
                        return vossMode==1?"LEAVE THE RING":vossMode==2?"DODGE THE RUSH":"MOVE OFF THE MARK";
                    return "WATCH FOR AMBER MARKS";
                default:return "";
            }
        }
    }
}

public sealed partial class DhakaMissionHud
{
    private Label encounterCue,pickupMessage;
    private VisualElement craneZone;
    private float pickupUntil,manualHintUntil;
    private bool bossCueVisible;
    private void BuildEncounterCues(){
        encounterCue=Text(boss,"",16);encounterCue.name="boss-action";
        encounterCue.style.marginTop=5;encounterCue.style.marginBottom=0;
        encounterCue.style.unityTextAlign=TextAnchor.MiddleCenter;
        encounterCue.style.unityFontStyleAndWeight=FontStyle.Bold;
        craneZone=new VisualElement{name="crane-ring",pickingMode=PickingMode.Ignore};
        craneZone.StretchToParentSize();play.Insert(0,craneZone);
        craneZone.generateVisualContent+=DrawCraneCircle;
        pickupMessage=Text(play,"",16);
        At(pickupMessage,27,241,226,32);Round(pickupMessage,7);
        Bold(pickupMessage,Teal);pickupMessage.style.backgroundColor=Night;
        pickupMessage.style.unityTextAlign=TextAnchor.MiddleCenter;
        pickupMessage.style.display=craneZone.style.display=encounterCue.style.display=DisplayStyle.None;
    }
    public void ShowPickup(int rounds,int health,bool kit=false){
        if(pickupMessage==null)return;
        string label=rounds>0?"+"+rounds+" AMMO":"";
        if(health>0)label+=(rounds>0?"    ":"")+"+"+health+" HP";
        else if(kit)label="MEDICAL KIT";
        pickupMessage.text=label;pickupUntil=Time.unscaledTime+1.25f;
    }
    private void RefreshEncounterCues(){
        var g=mission.game;
        bool dock=mission.CurrentMission==2&&mission.lifeline.Step==LifelineStep.Warden;
        var life=mission.lifeline;
        string cue="";
        if(mission.Second&&mission.eclipse.Chief!=null&&mission.eclipse.Chief.Alive)cue=mission.eclipse.BossCue;
        else if(dock)cue=life.CraneCue;
        else if(mission.CurrentMission==1&&mission.breakout.Step==BreakoutStep.Captain){
            var captain=mission.breakout.Captain;
            if(captain!=null&&captain.Actor.Alive)cue=captain.Vulnerable?"EXPOSED   /   FIRE NOW":
                captain.AttackName=="CHARGE"?"DODGE SIDEWAYS":captain.AttackName=="SHOCKWAVE"?"LEAVE THE RING":
                captain.Armor>0?"DODGE UNTIL EXPOSED":"ARMOR GONE   /   FIRE NOW";
        }else if(mission.Inland)cue=mission.journey.EncounterCue;
        else if(g.Flying&&mission.airfield.Flight.Ace!=null&&mission.airfield.Flight.Ace.Alive)
            cue=g.air.MissileWarning?"INCOMING   /   TAP FLARE":g.air.Lock>=1&&g.air.Missiles>0?"LOCKED   /   TAP MISSILE":"TRACK THE GOLD DIAMOND";
        bossCueVisible=cue.Length>0;
        encounterCue.style.display=bossCueVisible?DisplayStyle.Flex:DisplayStyle.None;
        encounterCue.text=cue;
        bool ready=dock&&life.CanDropLoad;
        encounterCue.style.color=dock&&life.CraneFalling?Coral:ready||cue.Contains("FIRE NOW")?Teal:Gold;
        if(bossCueVisible&&!(g.Flying&&g.air.MissileWarning))notice.style.display=DisplayStyle.None;
        bool ring=dock&&life.Remote&&life.Warden!=null&&life.Warden.Plates>0;
        craneZone.style.display=ring?DisplayStyle.Flex:DisplayStyle.None;
        if(ring)craneZone.MarkDirtyRepaint();
        if(ready)context.style.backgroundColor=Color.Lerp(Teal,Ink,.42f+.35f*Mathf.Sin(Time.unscaledTime*8));
        contextLabel.style.color=ready?Teal:Ink;
        pickupMessage.style.display=Time.unscaledTime<pickupUntil?DisplayStyle.Flex:DisplayStyle.None;
    }
    private void DrawCraneCircle(MeshGenerationContext ctx){
        var life=mission.lifeline;var view=mission.game.view;
        Vector3 center=life.DropCenter;center.y=life.Origin.y+.12f;
        var color=life.CraneFalling?Coral:life.CanDropLoad?Teal:Gold;
        if(view.WorldToViewportPoint(center).z<4)return;
        Vector2 last=default;
        for(int i=0;i<=40;i++){
            float angle=i*Mathf.PI/20;
            var pos=view.WorldToViewportPoint(center+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*LifelineMission.DropRadius);
            var here=new Vector2(pos.x*Root.worldBound.width,(1-pos.y)*Root.worldBound.height)-play.worldBound.position;
            if(i>0){
                Segment(ctx.painter2D,last,here,Night,6);
                Segment(ctx.painter2D,last,here,color,life.CanDropLoad?4:2.7f);
            }
            last=here;
        }
    }
}
