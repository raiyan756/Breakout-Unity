using System.Collections.Generic;
using UnityEngine;

public enum DhakaAirfieldStep { Entry, Depot, Card, Hangar, Board, Flight, Complete }

public sealed class DhakaMissionThree : MonoBehaviour
{
    public DhakaMissionOne campaign;
    public EscapeMission Game=>campaign.game;
    public DhakaRunState State=>campaign.State;
    public readonly Vector3 Origin=new Vector3(0,0,360);
    public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    public Transform World,Gate,Parked,Card;
    public DhakaAirfieldWorld Art;
    public DhakaCampaignFlight Flight;
    public DhakaAirfieldStep Step {get;private set;}
    public readonly List<EscapeActor> Guards=new List<EscapeActor>();
    private readonly Dictionary<EscapeActor,int> groups=new Dictionary<EscapeActor,int>();
    private float gateProgress;
    public bool Airborne=>Step==DhakaAirfieldStep.Flight;
    public int Remaining(int group){int n=0;foreach(var e in Guards)if(e!=null&&e.Alive&&groups[e]==group)n++;return n;}
    public string Objective=>Step switch {
        DhakaAirfieldStep.Entry=>"Secure runway · "+(Remaining(0)+Remaining(1)+Remaining(2))+" / 27 hostiles",
        DhakaAirfieldStep.Depot=>"Clear the access depot ("+Remaining(1)+")",
        DhakaAirfieldStep.Card=>"Collect the hangar access card",
        DhakaAirfieldStep.Hangar=>Remaining(2)>0?"Defeat hangar defenders ("+Remaining(2)+")":"Open the runway gate",
        DhakaAirfieldStep.Board=>"Board the fighter on the runway",
        DhakaAirfieldStep.Flight=>Flight.Objective,
        _=>"Mission 10 Complete"
    };
    public string Hint=>Airborne?Flight.Hint:Step switch {
        DhakaAirfieldStep.Entry=>"27 guards guard the fighter. Clear each sector; use cover and collect dropped ammo.",
        DhakaAirfieldStep.Depot=>"Take the wide side lanes around cargo. Clear the depot patrol.",
        DhakaAirfieldStep.Card=>"Tap TAKE CARD beside the marked crate. Checkpoint 1 saves here.",
        DhakaAirfieldStep.Hangar=>"Nine hangar defenders include the armored commander. Clear them, then use OPEN RUNWAY at the terminal.",
        DhakaAirfieldStep.Board=>"The runway is clear. BOARD PLANE saves checkpoint 2. Takeoff is assisted.",
        _=>"Haven reached. Await the next transmission."
    };
    public Vector3 Target {
        get {
            if(Airborne)return Flight.Destination;
            int group=Step==DhakaAirfieldStep.Entry?0:Step==DhakaAirfieldStep.Depot?1:2;
            if(Step==DhakaAirfieldStep.Entry||Step==DhakaAirfieldStep.Depot||Step==DhakaAirfieldStep.Hangar){foreach(var e in Guards)if(e.Alive&&groups[e]==group)return e.transform.position;}
            return Step==DhakaAirfieldStep.Card?Point(6,55):Step==DhakaAirfieldStep.Board?Point(0,103):Point(6,87);
        }
    }
    public void Build(){Art=gameObject.AddComponent<DhakaAirfieldWorld>();Art.Build(this);Flight=gameObject.AddComponent<DhakaCampaignFlight>();Flight.mission=this;World.gameObject.SetActive(false);}
    public void Restore()
    {
        Guards.Clear();groups.Clear();int cp=State.missionThreeCheckpoint;
        Game.HasGun=true;Game.Magazine=cp==0?State.airfieldMagazine:State.airfieldCheckpointMagazine;Game.Reserve=cp==0?State.airfieldReserve:State.airfieldCheckpointReserve;
        Game.ResetCampaignCombat();Game.Elapsed=0;Game.Kills=0;Game.Shots=0;Game.ShotsHit=0;
        Game.player.model.localRotation=Quaternion.identity;Game.player.attackPose=0;Game.player.hitPose=0;
        gateProgress=cp>=2?1:0;Gate.localPosition=new Vector3(0,2-gateProgress*5,92);Card.gameObject.SetActive(cp==0);Parked.gameObject.SetActive(true);
        Step=cp>=2?DhakaAirfieldStep.Flight:cp==1?DhakaAirfieldStep.Hangar:DhakaAirfieldStep.Entry;
        if(cp==0){Spawn(-6,17,0);Spawn(5,20,0);Spawn(-5,25,0);Spawn(6,28,0);Spawn(-10,22,0);Spawn(10,26,0);Spawn(-11,30,0);Spawn(0,31,0);Spawn(11,32,0);Spawn(-6,40,1);Spawn(5,43,1);Spawn(-5,48,1);Spawn(6,51,1);Spawn(-10,46,1);Spawn(10,50,1);Spawn(-11,53,1);Spawn(0,53,1);Spawn(11,53,1);}
        if(cp<2){Spawn(-6,68,2);Spawn(5,72,2);Spawn(-5,79,2);Spawn(6,83,2);Spawn(-10,75,2);Spawn(10,82,2);Spawn(-11,87,2);Spawn(0,86,2);Spawn(11,86,2);}
        foreach(int z in new[]{6,31,58,85}){Game.Drop(Origin+new Vector3(-8,.25f,z),EscapeLootKind.Ammo);Game.Drop(Origin+new Vector3(8,.25f,z),EscapeLootKind.Health);}
        foreach(int z in new[]{8,32,60,84})Game.Drop(Origin+new Vector3(-10,.25f,z),EscapeLootKind.Ammo);Game.Teleport(Point(0,cp>0?59:4));Art.Brighten(Game.player.model);Art.Brighten(Parked);
        if(cp>=2)Flight.Begin(cp==3);
    }
    private void Spawn(float x,float z,int group){var e=Game.SpawnEnemy(Origin+new Vector3(x,0,z),true);e.name="Airfield defender "+(Guards.Count+1);e.health=e.MaxHealth=group==2?340:300;e.flanker=x<0;e.dropsGun=false;if(group==2&&x==10){e.name="Airbase commander";e.health=e.MaxHealth=750;e.model.localScale=Vector3.one*1.12f;}Guards.Add(e);groups.Add(e,group);campaign.breakout.Art.StyleActor(e);Art.Brighten(e.model);}
    public bool CanEngage(EscapeActor e){
        if(!groups.TryGetValue(e,out int group))return false;
        if((e.transform.position-Game.player.transform.position).sqrMagnitude<36)return true;
        if(group==1&&Step<DhakaAirfieldStep.Depot||group==2&&Step<DhakaAirfieldStep.Hangar)return false;
        // Rear ranks rotate in as the front line is cleared.
        int ahead=0;
        foreach(var guard in Guards){
            if(guard==e)return true;
            if(guard.Alive&&groups[guard]==group&&++ahead==4)return false;
        }
        return false;
    }
    public void Tick(float dt)
    {
        if(Step==DhakaAirfieldStep.Entry&&Remaining(0)==0){Step=DhakaAirfieldStep.Depot;campaign.Tell("ENTRY CLEAR / Advance to the access depot",4);}
        if(Step==DhakaAirfieldStep.Depot&&Remaining(1)==0){Step=DhakaAirfieldStep.Card;campaign.Tell("DEPOT CLEAR / Collect the access card",4);}
        if(Step==DhakaAirfieldStep.Board){gateProgress=Mathf.Min(1,gateProgress+dt/2);Gate.localPosition=new Vector3(0,2-gateProgress*5,92);}
        var local=Game.player.transform.position-Origin;
        if(local.y<-.8f||Mathf.Abs(local.x)>14.3f||local.z<0||local.z>115){Game.Teleport(Point(0,State.missionThreeCheckpoint>0?59:4));campaign.Tell("Returned to safe pavement.");}
    }
    public string Context()
    {
        if(Airborne)return Flight.CanLand?"LAND": "";
        if(Step==DhakaAirfieldStep.Card&&Near(6,55))return "TAKE CARD";
        if(Step==DhakaAirfieldStep.Hangar&&Remaining(2)==0&&Near(6,87))return "OPEN RUNWAY";
        if(Step==DhakaAirfieldStep.Board&&gateProgress>=1&&Vector3.Distance(Game.player.transform.position,Point(0,103))<4)return "BOARD PLANE";
        return "";
    }
    private bool Near(float x,float z)=>Vector3.Distance(Game.player.transform.position,Point(x,z))<2.8f;
    public void Interact()
    {
        if(!Game.Active)return;
        switch(Context()){
            case "TAKE CARD":Card.gameObject.SetActive(false);Step=DhakaAirfieldStep.Hangar;Checkpoint(1);break;
            case "OPEN RUNWAY":Step=DhakaAirfieldStep.Board;campaign.Tell("Runway gate opening. Reach the fighter.");break;
            case "BOARD PLANE":if(Remaining(0)+Remaining(1)+Remaining(2)>0)return;Checkpoint(2);Step=DhakaAirfieldStep.Flight;Flight.Begin(false);campaign.Controls.ClearInput();break;
            case "LAND":Flight.Land();break;
        }
    }
    public void Checkpoint(int cp){State.missionThreeCheckpoint=cp;State.airfieldCheckpointMagazine=Game.Magazine;State.airfieldCheckpointReserve=Game.Reserve;Game.player.health=100;campaign.Save();campaign.Tell("CHECKPOINT "+cp+" SAVED",4);}
    public void Complete(){Step=DhakaAirfieldStep.Complete;State.missionThreeComplete=true;State.unlockedMission=Mathf.Max(State.unlockedMission,State.legacyFlight?3:10);Game.CompleteCampaign();campaign.Controls.ClearInput();campaign.Save();}
}
