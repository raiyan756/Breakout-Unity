#if UNITY_EDITOR || DEBUG
using System.Collections;
using UnityEngine;

// Focused negative paths from the visual audit. Fixtures are deliberately separate from the unassisted campaign run.
public sealed partial class MobileControlCheck {
    IEnumerator IslandCases(){
        var save=c.State;
        save.missionOneComplete=save.missionTwoComplete=save.missionThreeComplete=true;
        save.UpgradeChapter();
        for(int id=11;id<=20;id++){
            for(int earlier=11;earlier<id;earlier++)save.Record(earlier).complete=true;
            Check(c.StartNumber(id,true),"case setup "+id);
            c.eclipse.Probe(Check);
            Debug.Log("ISLANDS CASES "+id+" OK");
            yield return null;
        }
        Debug.Log("ISLANDS CASES PASSED "+checks);Application.Quit();
    }
}
public sealed partial class EclipseCampaign {
    internal void Probe(System.Action<bool,string> test){
        void Leg(int i){c.Run.checkpoint=i;c.RestoreCheckpoint();}
        void At(float x,float z){G.Teleport(Point(x,z));Physics.SyncTransforms();}
        void Crossing(int section,float z,int stop){
            Leg(section);step=stop;At(0,z-4);
            test(Action!="JUMP","M"+N+" prevent skipping "+z);
            Interact();test(jump==0,"no crossing before task "+z);
            At(0,z-1);Events(.03f);
            test(fall==0&&P.z<z-1.6f&&Objective.Contains("Return"),"recover missing objective "+z);
            while(Current!=null&&Current.at.z<Origin.z+z){int prior=step;G.Teleport(Current.at);Interact();test(step==prior+1,"reachable objective "+z);}
            At(0,z-4);test(Action=="JUMP","crossing available "+z);
            Interact();test(jump>0,"crossing started "+z);
        }
        if(N==11)Crossing(1,32,0);
        if(N==20){Crossing(2,39,0);Crossing(2,74,1);}
        if(N==12){
            foreach(int l in new[]{0,1}){
                Leg(l);
                for(int s=-1;s<=1;s+=2){
                    float z=s==1?24:63;
                    At(4*s,z);
                    for(int i=0;i<50;i++)Hero.motor.Move(new Vector3(s*.13f,0,.012f));
                    test(s*P.x<6.27f&&s*P.x>5,"cabin blocks diagonal approach "+s);
                    At(s*8,z-5);for(int i=0;i<40;i++)Hero.motor.Move(Vector3.forward*.14f);
                    test(P.z<z-2.49f,"cabin blocks front "+s);
                    step=s==1?0:1;G.Teleport(Current.at);test(Action=="WARM","heater reachable "+s);
                }
            }
        }
        if(N==15){
            foreach(int l in new[]{0,1,3}){
                Leg(l);test(wreck!=null,"wreck present");float previous=10;bool clear=true;
                for(int i=0;i<=200;i++){
                    float z=40+i*.25f,x=ClearHull(10,z);
                    var local=Quaternion.Inverse(wreck.localRotation)*(new Vector3(x,0,z)-wreckCenter);
                    clear&=(Mathf.Abs(local.z)>=wreckHalf.z||local.x<=-wreckHalf.x+.01f)&&Mathf.Abs(previous-x)<.31f;
                    previous=x;
                }
                test(clear,"hull and gradual approach "+l);
                step=1;At(ClearHull(5,69),69);Height=1;test(Action=="SCAN","recorder access "+l);
            }
        }
        if(N==16){
            for(int trial=0;trial<2;trial++){
                Leg(2);At(0,37);Interact();
                for(int i=0;i<493;i++)Events(1f/30);
                test(Action=="OPEN","hold timer "+trial);
                At(0,76);for(int i=0;i<179;i++)Events(1f/30);
                for(int k=1;k<=2;k++)test(world.Find("Escort "+k).localPosition.z>72,"crew aboard "+k);
            }
        }
        if(N==17){
            Leg(1);
            for(int j=0;j<3;j++){
                var roof=roofs[j];step=j;At(roof.x,roof.z-6.42f);Height=.1f;
                Pilot(default,.033f);test(P.z<roof.z-6.35f&&urgent.Contains("Climb"),"low approach "+j);
                for(int i=0;i<64;i++)Pilot(new EscapeCommand{move=Vector2.up},1/30f);
                Height=roof.y+.68f;Pilot(default,.033f);
                test(Action=="RESCUE"&&Height>roof.y,"climb and hover "+j);
                Pilot(new EscapeCommand{move=Vector2.down},.1f);test(Height>roof.y+.5f,"roof descent guard "+j);
            }
        }
        if(N==11){
            Leg(2);Spawn(0);
            test(rig.Find("Rescue cross")!=null&&foes[0].model.Find("Hostile chevron")!=null&&foes[0].model.Find("Rescue cross")==null,"truck silhouettes");
        }
        if(N==13){
            Leg(1);At(0,6);Alarm();Encounters(.016f);
            test(G.enemies.Count==2&&wave==0,"alarm precedes patrol");
            Leg(1);At(0,6);Encounters(.016f);Alarm();Encounters(.016f);
            test(G.enemies.Count==3&&alarmWaiting==2,"response respects patrol cap");
            G.enemies[0].health=0;Encounters(.016f);test(alarmWaiting==1,"first free slot used");
            G.enemies[1].health=0;Encounters(.016f);test(alarmWaiting==0,"response complete");
        }
        if(N==14){
            Leg(1);At(0,51);bikeSpeed=1;Events(.033f);
            test(Action==""&&Objective.Contains("Speed up"),"slow ramp warning");
            bikeSpeed=8;test(Action=="JUMP","ramp ready");
            Pilot(new EscapeCommand{move=Vector2.down},.15f);test(Action=="","brake cancels prompt");
        }
        if(N==17||N==15||N==20){
            Leg(N==17?3:N==15?1:5);Spawn(0);Spawn(1);
            float previous=foes[0].altitude;
            Height=4.9f;Encounters(.1f);
            test(Mathf.Abs(foes[0].altitude-previous)<.19f&&Mathf.Abs(foes[0].altitude-foes[1].altitude)>.33f,"independent altitude "+N);
        }
        if(N==18){
            Leg(1);At(0,15);
            var stone=world.Find("Rolling stone");float start=stone.localPosition.z;
            var vine=world.Find("Vine");var turn=vine.localRotation;
            Interact();test(jump>0,"swing accepted");started=true;
            for(int i=0;i<15;i++)Tick(default,1/30f);
            test(stone.localPosition.z>start+2&&Quaternion.Angle(turn,vine.localRotation)>5&&jump>0,"boulder and vine advance mid-swing");
            Leg(2);var lintel=arches[1];
            rig.position=lintel.bounds.center+new Vector3(0,-3,2);
            UpdateForeground(lintel.bounds.center+new Vector3(0,2,-2),.2f);
            lintel.GetPropertyBlock(veil);test(veil.GetFloat(VeilId)>.87f,"foreground arch fades");
            UpdateForeground(rig.position+Vector3.forward*9,.2f);
            lintel.GetPropertyBlock(veil);test(veil.GetFloat(VeilId)==0,"clear arch restores");
        }
        if(N==19){
            Leg(0);At(0,33);Events(.4f);
            var fracture=world.Find("Fracture");var slab=world.Find("Basalt");
            float height=slab.localPosition.y;
            Events(1.4f);
            test(fracture.gameObject.activeSelf&&slab.localPosition.y<height&&fall==0,"sinking warning precedes fall");
            Events(2.1f);test(fall>0&&!slab.gameObject.activeSelf,"stone disappears at fall");
            Leg(3);for(int frame=0;frame<34;frame++)G.CampaignCombat(default,1f/30,false);
            Spawn(2,true);At(8,17);Chief.health=1;Events(.016f);
            test(Hero.health<100&&world.Find("West flow").gameObject.activeSelf,"active flow damages");
            float before=Hero.health;Chief.health=0;for(int frame=0;frame<10;frame++)G.CampaignCombat(default,1f/30,false);
            hurtTimer=0;Events(.016f);
            test(before==Hero.health&&!world.Find("West flow").gameObject.activeSelf&&!world.Find("East flow").gameObject.activeSelf,"both flows clear after defeat");
        }
        if(N==20){
            Leg(5);wave=squads.Count;At(0,130);Encounters(.016f);test(Chief==null,"final chase approach");
            At(0,148);Encounters(.016f);test(Chief!=null&&Length-P.z>100,"Raven appears before pad");
        }
    }
}
#endif
