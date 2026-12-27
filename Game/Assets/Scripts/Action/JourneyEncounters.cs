using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    private sealed class Rival
    {
        public EscapeActor actor;
        public Transform hull;
        public float clock,lane,aimLane;
        public int turns;
        public bool warned,bike;
        public Vector3 mark;
        public Transform flash,armor;
        public float birth,phase,burstTime,burstLane;
        public int slot,rounds;
    }
    private readonly List<Rival> rivals=new List<Rival>();
    private Transform bossWarning;
    private float salvo;
    public bool Shielded(EscapeActor e)=>e==Boss&&Number==8&&(ShieldCircuit||bossWarning!=null&&bossWarning.gameObject.activeSelf);
    private string BossHint=>Number switch{
        3=>"Dodge the amber lane. Tap FIRE when the blue shield drops.",
        7=>"Steer out of the amber lane. Road King charges faster at half health.",
        4=>"Sidestep gold marks. At half health, the Hunter also rushes along the marked path.",
        6=>"Step out of the charge lane. At half health, leave the ring before impact. Hit the brake before time runs out.",
        8=>Shielded(Boss)?"Shield up. Leave the circle before the pulse!":"Shield down. Strike before the next pulse.",
        9=>"Voss changes attacks at two thirds and one third health. Avoid the amber marks.",
        _=>Plan.Hint
    };

    // Spawn small waves ahead of the camera rather than keeping the entire
    // mission active. Leave space around each actor, including on train roofs.
    private void Encounter(float dt)
    {
        int active=0;
        if(!Driving)foreach(var actor in G.enemies)if(actor.Alive)BoundsCheck(actor);
        foreach(var e in G.enemies)if(e.Alive)active++;
        bool escorts=Driving&&Leg==3;
        bool hunterReserve=Number==4&&Leg==3&&(!chiefSent||Boss!=null&&Boss.Alive&&Boss.health>Boss.MaxHealth*.55f);
        int patrols=Plan.Count+(Number==8&&labAlarm?2:0)-(escorts&&!chiefSent||hunterReserve?2:0);
        if(spawned<patrols&&active<(Driving?3:InRapids?2:3)){

            float trigger=Driving?7+(spawned/3)*(Plan.Length-60)/Mathf.Max(1,(Plan.Count-1)/3)+(spawned%3)*5:5+(spawned/2)*((Plan.Length-29)/Mathf.Max(1,Mathf.CeilToInt(Plan.Count*.5f)));
            if(Number==9&&Leg==1)trigger=5+spawned*16;
            if(Number==5&&Leg!=1)trigger=spawned<2?5:22;
            if(InRapids)trigger=spawned==0?31:39;
            if(Number==6)trigger=5+spawned*(Plan.Length-23)/Mathf.Max(1,Plan.Count-1);
            if(Boating&&Leg==2)trigger=spawned switch {0=>7,1=>15,2=>42,3=>132,4=>140,5=>151,_=>177};
            if((escorts||Number==4&&Leg==3)&&chiefSent||Number==8&&spawned>=Plan.Count)trigger=0;
            if(P.z>=trigger&&Spawn(false)){spawned++;if(Number==4&&Leg==3&&chiefSent)c.Tell("Hunter reinforcements",1.4f);}
        }
        if(!chiefSent&&Plan.Boss.Length>0&&spawned==patrols&&active==0&&Nearest()==null&&P.z>=Plan.Length-(Driving?54:21))
            chiefSent=Spawn(true);
        for(int i=rivals.Count-1;i>=0;i--){
            var r=rivals[i];
            if(!r.actor.Alive){
                if((Number==6||Number==9)&&r.armor!=null)r.armor.gameObject.SetActive(false);
                if(r.actor==Boss&&Number==4&&hunterCrest!=null)hunterCrest.gameObject.SetActive(false);
                if(r.actor==Boss&&Number==8){var frame=r.actor.transform.Find("Sentinel chassis");if(frame!=null)frame.gameObject.SetActive(false);}
                if(r.hull!=null)r.hull.gameObject.SetActive(false);
                if(r.flash!=null)r.flash.gameObject.SetActive(false);
                rivals.RemoveAt(i);continue;
            }
            if(Driving&&r.rounds>0){
                r.burstTime-=dt;
                if(r.burstTime<=0){
                    r.rounds--;r.burstTime=.105f;
                    VehicleHit(r,r.burstLane,1.22f,Boating?6:7);
                    if(!G.Active)return;
                }
            }
            if(Number==8)SentinelFight(r,dt);else if(Number==6)Conductor(r,dt);else if(Number==4)Hunter(r,dt);else if(Boating)RiverPatrol(r,dt);else if(Driving)RoadRival(r,dt);else Voss(r,dt);
            if(!G.Active)return;
        }
        if(CloseOut&&Crowded&&Nearest()==null&&spawned<Plan.Count&&P.z>=Plan.Length-2)
            c.Tell("Patrol incoming",1);
    }
    private void VehicleHit(Rival r,float lane,float radius,float damage){
        var mark=Point(lane,P.z);
        if(!OpenWater(r.hull.position,mark))return;
        G.fx.EnemyShot(HullCenter(r),mark);
        G.fx.Burst(mark,EscapeArt.Light,4,.65f);
        G.fx.Sound(EscapeSound.Shot,r.hull.position,.19f);
        if(Mathf.Abs(P.x-lane)<radius)Impact(damage,"Steer clear of the marked lane",false);
    }
#if UNITY_EDITOR || DEBUG
    public bool ConvoyClear(){
        foreach(var a in rivals)foreach(var b in rivals){
            if(a==b||!a.actor.Alive||!b.actor.Alive)continue;
            if(a.slot==b.slot)return false;
            var gap=a.hull.position-b.hull.position;
            float span=(a.hull.localScale.x+b.hull.localScale.x)*.5f;
            if(Mathf.Abs(gap.x)<2.32f*span&&Mathf.Abs(gap.z)<4.46f*span)return false;
        }
        return true;
    }
#endif
    private int FreeSlot(){
        for(int i=0;i<3;i++){
            bool used=false;
            foreach(var r in rivals)if(r.actor.Alive&&r.slot==i)used=true;
            if(!used)return i;
        }
        return 2;
    }
    private bool AcrossGap(float z){
        foreach(var h in hazards)if(h.kind==Hazard.Gap&&h.z>z&&h.z<P.z)return true;
        return false;
    }
    private bool Spawn(bool chief)
    {
        float sign=spawned%2==0?1:-1;
        float z=Driving?P.z+14:Mathf.Min(Plan.Length-2,P.z+13);
        Vector3 location=Vector3.zero;
        bool found=false;
        for(int i=0;i<18;i++){
            float x=Width*(i%3==0?.53f:i%3==1?-.57f:0)*sign;
            float at=Mathf.Max(3,z-2.1f*(i/3));
            if(OnRoof&&i>=14){
                x=i%2==0?-2.35f:2.35f;
                at=i<16?Plan.Length-.25f:Plan.Length-5.8f;
            }
            if(!Driving)at=ShelfPosition(at,at);
            if(InRapids)at=Mathf.Max(45,at);
            if(!Driving&&at<P.z&&AcrossGap(at))continue;
            var foot=Origin+new Vector3(x,0,at);
            if(Flat(foot-Hero.transform.position).sqrMagnitude<12||
                Physics.CheckCapsule(foot+Vector3.up*.8f,foot+Vector3.up*1.8f,.73f,~0,QueryTriggerInteraction.Ignore))continue;
            found=true;location=foot;break;
        }
        if(!found)return false;
        bool roaming=Number==4&&!InRapids&&!chief&&(spawned==0||spawned==3);
        bool ranged=chief||Driving||Number==9&&Leg==1||Number==5&&Leg!=1||spawned%3!=0;
        var actor=G.SpawnEnemy(location,ranged);
        actor.dropsGun=false;actor.name=chief?Plan.Boss:Driving?Number==3?"River patrol":"Convoy":"Black Veil";
        actor.health=actor.MaxHealth=chief?Number==9?1050:Driving?780:720:Driving?(Boating?330:360):ranged?165+Number*7:160;
        if(Number==6&&Leg==0&&spawned==0){courier=actor;actor.name="Key carrier";}
        actor.flanker=spawned%3==2;
        actor.transform.rotation=Quaternion.Euler(0,180,0);
        if(roaming){
            bool heavy=(Leg==1)!=(spawned==3);
            actor.name=heavy?"Bear":"Tiger";actor.health=actor.MaxHealth=heavy?285:195;
            actor.wildlife=actor.gameObject.AddComponent<TrailWildlife>();
            actor.wildlife.Build(actor,heavy,Paint(heavy?0x81462d:0xeb8428),Paint(0x352232),Paint(0xffdcaa));
            c.Tell(heavy?"Bear on the trail":"Tiger in the brush",1.45f);
            return true;
        }
        if(!Driving)c.breakout.Art.StyleActor(actor);
        if(chief){
            if(Number==8)actor.health=actor.MaxHealth=1060;
            if(Number==6)actor.health=actor.MaxHealth=1150;
            if(Number==4)actor.health=actor.MaxHealth=1060;
            Boss=actor;c.Tell(Plan.Boss+"   /   "+Plan.Place,2);
            if(!Driving){
                actor.model.localScale=Vector3.one*1.22f;
                if(Number==8){Sentinel(actor);shieldRails.gameObject.SetActive(true);}else BreakoutWorld.Armor(actor.model,c.breakout.Art);
                actor.motor.height=2.48f;actor.motor.center=Vector3.up*1.24f;
            }
        }
        if(!chief&&!Driving){actor.Alert();return true;}
        actor.routeAI=this;
        var r=new Rival{actor=actor,lane=sign,clock=chief?1.15f:1.03f};
        if(Driving){
            actor.model.gameObject.SetActive(false);
            r.slot=FreeSlot();
            r.hull=Vehicle(world,true);r.hull.position=location;
            if(Boating){
                r.birth=time;r.clock=chief?1.1f:.78f+r.slot*.18f;
                actor.motor.enabled=false; // The hull follows a swept course, not the pedestrian controller.
                r.lane=r.slot==0?-1:r.slot==1?1:0;
                if(chief){
                    actor.health=actor.MaxHealth=1560;
                    r.hull.localScale=Vector3.one*1.58f;
                    r.armor=Flagship(r.hull);
                }
            }else{
                r.birth=time;r.clock=chief?1.12f:.69f+r.slot*.22f;actor.motor.enabled=false;
                r.lane=r.slot==0?-1:r.slot==1?1:0;
                if(chief){
                    actor.health=actor.MaxHealth=1490;r.hull.localScale=Vector3.one*1.46f;
                    Box(r.hull,"Roll cage",0,2.12f,-.32f,2.25f,.14f,2.7f,Paint(0x35465b));
                    for(int j=-2;j<=2;j++)Box(r.hull,"Light bar",j*.41f,2.31f,-1.42f,.33f,.26f,.31f,EscapeArt.Gold);
                }
            }
            actor.motor.radius=chief?1.25f:.9f;
        }
        r.flash=Box(world,"Danger",0,.07f,0,1,.08f,1,EscapeArt.Gold);
        if(Number==4||Number==7||Number==9){
            r.flash.GetComponent<Renderer>().enabled=false;
            for(int i=-1;i<=1;i+=2){
                Box(r.flash,"Edge",i*.48f,0,0,.058f,1,1,EscapeArt.Gold);
                Box(r.flash,"Edge",0,0,i*.48f,1,1,.045f,EscapeArt.Gold);
            }
        }
        if(Number==6)ConductorMarkers(r);
        if(Number==8)PulseRing(r.flash);
        if(Number==9){
            r.armor=Block("Impact ring",0,0,0,1,1,1,0xfca840);
            PulseRing(r.armor);r.armor.gameObject.SetActive(false);
        }
        if(Boating&&water!=null)r.flash.GetComponent<Renderer>().enabled=r.slot==2;
        r.flash.gameObject.SetActive(false);
        if(chief)bossWarning=r.flash;
        rivals.Add(r);return true;
    }
    private void BoundsCheck(EscapeActor actor)
    {
        var p=actor.transform.position-Origin;
        var desired=new Vector3(Mathf.Clamp(p.x,-Width,Width),p.y,Mathf.Clamp(p.z,InRapids?44:1,Plan.Length+1));
        desired.z=ShelfPosition(desired.z,actor.spawn.z);
        if((p-desired).sqrMagnitude>.0001f)actor.motor.Move(desired-p);
    }
}
