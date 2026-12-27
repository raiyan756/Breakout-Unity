using UnityEngine;
using UnityEngine.UIElements;

// One Adventure scene, one traveller, one save. Combat temporarily owns the traveller's controller.
public sealed class DhakaActionBridge : MonoBehaviour
{
    public DhakaAdventure city;
    public Material[] palette;
    public PanelSettings panel;
    public Font font;
    public EscapeMission mission;
    public bool mobileCampaign=true;
    public bool InAction {get;private set;}
    public Vector3 DistrictOffset=new Vector3(0,0,120);
    public Vector3 Entrance=new Vector3(0,1.05f,108);
    private DhakaFollowCamera follow;
    private DhakaTravellerVisual oldAnimation;
    private Transform oldVisual;
    private float originalSize;
    private Vector3 previousPosition;
    private int savedCheckpoint=-1;

    private void Start()
    {
        city.action=this;
        var root=new GameObject("Integrated combat and flight");root.SetActive(false);
        mission=root.AddComponent<EscapeMission>();mission.bridge=this;mission.palette=palette;mission.panel=panel;mission.font=font;
        if(mobileCampaign){mission.campaign=root.AddComponent<DhakaMissionOne>();mission.campaign.game=mission;}
        root.SetActive(true);
        follow=mission.view.GetComponent<DhakaFollowCamera>();originalSize=mission.view.orthographicSize;
        oldAnimation=city.player.GetComponent<DhakaTravellerVisual>();oldVisual=city.player.transform.Find("Traveller Art");
        previousPosition=city.player.transform.position;
        if(mission.campaign!=null)
        {
            if(DhakaSaveStore.Read()!=null)city.ContinueRun();else city.NewRun();
            city.CloseDialog();InAction=true;city.player.enabled=false;follow.enabled=false;
            if(oldAnimation!=null)oldAnimation.enabled=false;if(oldVisual!=null)oldVisual.gameObject.SetActive(false);
            var atmosphere=city.GetComponent<DhakaAtmosphere>();if(atmosphere!=null)atmosphere.SetSuspended(true);
            foreach(var t in FindObjectsByType<Transform>())if(t.name=="Airfield access road"||t.name=="Access road marking"||t.name=="Access road rail")t.gameObject.SetActive(false);
            mission.campaign.OpenCampaign();
        }
    }
    private void Update()
    {
        if(mission==null)return;
        if(mission.campaign!=null)return;
        if(!InAction)
        {
            if(city.Started&&!city.HasDialog&&!city.IsFinished&&city.State.actionAccepted&&city.player.transform.position.z>=104)
                Enter();
            return;
        }
        if(savedCheckpoint!=EscapeMission.Checkpoint){savedCheckpoint=EscapeMission.Checkpoint;city.State.actionCheckpoint=savedCheckpoint;city.Save(false);}
    }
    public void Offer()
    {
        if(!city.Started||city.IsFinished||InAction)return;
        city.Show("উত্তরের airfield: বিপদের খবর", "একই শহরের উত্তর দিকের গলি দখল করেছে একটি সশস্ত্র দল।\n\nসেখানে অস্ত্র জোগাড় করে gate খুলুন, fighter নিয়ে enemy aircraft হারিয়ে ফিরে আসুন।\n\nআগের কাজ, টাকা ও ব্যাগ থাকবে। অভিযান সফল হলে একবার ৩৫০ টাকা পাবেন।",
            new DhakaChoice(city.State.actionCheckpoint>0?"অভিযান চালিয়ে যাব":"অভিযান নেব — নীল পথ দেখাও",Accept),
            new DhakaChoice("আগের শহরের কাজ করব",()=>{city.State.actionAccepted=false;city.State.actionActive=false;city.CloseDialog();}));
    }
    public void Accept(){city.State.actionAccepted=true;city.CloseDialog();city.Toast("শহরের উত্তর দিকে নীল পথ ধরুন। গলি থেকে অভিযান শুরু হবে।");city.Save(false);}
    public void Enter()
    {
        if(InAction)return;
        city.CloseDialog();city.player.CancelTouchInput();city.State.actionReturnPosition=Entrance;
        InAction=true;city.State.actionActive=true;
        city.player.enabled=false;follow.enabled=false;
        if(oldAnimation!=null)oldAnimation.enabled=false;if(oldVisual!=null)oldVisual.gameObject.SetActive(false);
        var atmosphere=city.GetComponent<DhakaAtmosphere>();if(atmosphere!=null)atmosphere.SetSuspended(true);
        mission.view.orthographic=true;mission.view.orthographicSize=10.5f;
        mission.ResetEncounter(city.State.actionCheckpoint,city.State.actionHasGun,city.State.actionMagazine,city.State.actionReserve);
        if(city.State.actionCheckpoint==1)mission.Teleport(DistrictOffset+new Vector3(0,1.05f,55));
        else if(city.State.actionCheckpoint==0 && city.player.transform.position.z<104)mission.Teleport(Entrance);
        savedCheckpoint=city.State.actionCheckpoint;
        city.Save(false);
    }
    public void Retry(bool fresh)
    {
        SyncInventory();int checkpoint=fresh?0:city.State.actionCheckpoint;
        city.State.actionCheckpoint=checkpoint;
        mission.ResetEncounter(checkpoint,city.State.actionHasGun,city.State.actionMagazine,city.State.actionReserve);
        mission.Teleport(checkpoint==1?DistrictOffset+new Vector3(0,1.05f,55):Entrance);
        mission.view.orthographic=checkpoint!=2;mission.view.orthographicSize=10.5f;
        city.Save(false);
    }
    public void ReturnToCity()
    {
        if(!InAction)return;
        bool won=mission.Stage==EscapeStage.Won;
        SyncInventory();
        if(won)
        {
            if(!city.State.actionCompleted){city.State.cash+=350;city.State.earned+=350;city.State.actionCompleted=true;}
            city.State.actionCheckpoint=0;city.State.minutes=Mathf.Min(1070,city.State.minutes+45);
        }
        mission.Started=false;mission.Paused=false;mission.Help=false;mission.HideGuidance();
        if(mission.air.plane!=null)mission.air.plane.gameObject.SetActive(false);
        foreach(var fighter in mission.air.enemies)if(fighter!=null)fighter.gameObject.SetActive(false);
        foreach(var projectile in FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None))Destroy(projectile.gameObject);
        city.player.gameObject.SetActive(true);mission.player.motor.enabled=true;mission.player.health=100;
        city.Warp(Entrance);city.player.enabled=true;city.player.UnlockControls();
        if(oldVisual!=null)oldVisual.gameObject.SetActive(true);if(oldAnimation!=null)oldAnimation.enabled=true;mission.player.model.gameObject.SetActive(false);
        mission.view.orthographic=true;mission.view.orthographicSize=originalSize;follow.enabled=true;
        mission.view.transform.position=city.player.transform.position+follow.offset;mission.view.transform.LookAt(city.player.transform.position);
        var atmosphere=city.GetComponent<DhakaAtmosphere>();if(atmosphere!=null)atmosphere.SetSuspended(false);
        city.State.actionActive=false;city.State.actionAccepted=false;InAction=false;city.player.SetPaused(false);
        city.Toast(won?"অভিযান সম্পূর্ণ! শহরে ফিরেছেন। আপনার টাকা, অস্ত্র ও আগের কাজ সেভ হয়েছে।":"শহরে ফিরেছেন। অভিযান বোতাম থেকে checkpoint-এ আবার যেতে পারবেন।");
        city.Save(false);
    }
    public void SyncInventory()
    {
        if(mission!=null&&mission.campaign!=null)return;
        if(mission==null||!InAction)return;
        city.State.actionHasGun=mission.HasGun;city.State.actionMagazine=mission.Magazine;city.State.actionReserve=mission.Reserve;
        city.State.actionCheckpoint=EscapeMission.Checkpoint;city.State.actionActive=true;
    }
    private void OnApplicationQuit(){if(InAction)city.Save(false);}
    private void OnApplicationPause(bool paused){if(paused&&InAction)city.Save(false);}
}
