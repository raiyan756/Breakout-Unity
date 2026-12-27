using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public enum EscapeStage { Unarmed, Breakthrough, Unlocking, Board, Takeoff, Dogfight, Ace, Escape, Won, Lost }
public struct EscapeCommand
{
    public Vector2 move,fireDirection;
    public Vector3 aim;
    public bool fire,melee,dodge,interact,reload,missile,flare,sprint;

    // The angular gate is absolute. Stickiness only breaks near ties inside it.
    internal const float AssistCos=.76604444f; // cos(40 degrees) on either side
    public static float AimScore(Vector3 delta,Vector2 preferred,Vector2 manual,bool retained=false)
    {
        var flat=new Vector2(delta.x,delta.z);
        if(flat.sqrMagnitude<.0001f)return float.PositiveInfinity;
        if(preferred!=Vector2.zero){
            float alignment=Vector2.Dot(flat.normalized,preferred.normalized);
            if(alignment<AssistCos-.000001f)return float.PositiveInfinity;
            return flat.magnitude+38f*(1f-alignment)-(retained?1.6f:0f);
        }
        // A deliberate tap on the rim while stationary remains more precise.
        if(manual!=Vector2.zero){
            float dot=Vector2.Dot(flat.normalized,manual.normalized);
            if(dot<.94f)return float.PositiveInfinity;
            return delta.magnitude+80*(1-dot);
        }
        return delta.magnitude;
    }
    public Vector3 ShotDirection=>fireDirection==Vector2.zero?Vector3.forward:new Vector3(fireDirection.x,0,fireDirection.y);
}

public sealed class EscapeMission : MonoBehaviour
{
    public Material[] palette;
    public PanelSettings panel;
    public Font font;
    public AudioClip folkMusic;
    public EscapeActor player;
    public EscapeAirCombat air;
    public EscapeHud hud;
    public EscapeEffects fx;
    public DhakaActionBridge bridge;
    public DhakaMissionOne campaign;
    public Camera view;
    public Transform gate, parkedPlane, goalMarker;
    public List<EscapeActor> enemies=new List<EscapeActor>();
    public List<EscapeLoot> loot=new List<EscapeLoot>();
    public EscapeStage Stage {get;private set;}
    public bool Started,Paused,Help,HasGun,Spotted,AllyTask,MedicalParcel;
    public bool Active=>Started&&!Paused&&!Help&&Stage!=EscapeStage.Won&&Stage!=EscapeStage.Lost&&(bridge==null||bridge.InAction);
    public bool Flying=>Stage>=EscapeStage.Takeoff && Stage<=EscapeStage.Escape;
    public int Magazine,Reserve,Kills,Shots,ShotsHit;
    public float ReloadRemaining,Alarm,Elapsed,Progress;
    public string Notice="",EndingTitle="",EndingText="";
    public float NoticeUntil;
    public static int Checkpoint;
    public bool Automated;
    public EscapeCommand TestCommand;
    public Vector3 GatePoint=new Vector3(0,0,47), PlanePoint=new Vector3(0,0,80), AllyPoint=new Vector3(-13,0,12), ParcelPoint=new Vector3(-15,0,27);
    private float shotCooldown,punchCooldown,dodgeCooldown,dodgeTime,invulnerability,healCooldown;
    private Vector3 dodgeDirection;
    private bool reinforcements;
    private LineRenderer route;
    private Material hostileTracer;

    private void Awake()
    {
        EscapeArt.Concrete=palette[0];EscapeArt.Dark=palette[1];EscapeArt.Teal=palette[2];EscapeArt.Red=palette[3];EscapeArt.Gold=palette[4];
        EscapeArt.Skin=palette[5];EscapeArt.Glass=palette[6];EscapeArt.Light=palette[7];EscapeArt.Green=palette[8];
        fx=gameObject.AddComponent<EscapeEffects>();fx.game=this;
        if(campaign!=null){campaign.Build();air=gameObject.AddComponent<EscapeAirCombat>();air.game=this;return;}
        EscapeWorld.Build(this);
        air=gameObject.AddComponent<EscapeAirCombat>();air.game=this;
        hud=gameObject.AddComponent<EscapeHud>();hud.game=this;
        route=new GameObject("Objective route").AddComponent<LineRenderer>();route.sharedMaterial=EscapeArt.Light;route.startWidth=.1f;route.endWidth=.1f;
        goalMarker=EscapeArt.Marker(Vector3.zero,EscapeArt.Light,"Current objective");
        Application.targetFrameRate=60;
        if(bridge!=null){route.enabled=false;goalMarker.gameObject.SetActive(false);return;}
        if(Checkpoint==1){ Stage=EscapeStage.Board;HasGun=true;Magazine=12;Reserve=48;player.gun.gameObject.SetActive(true);Teleport(new Vector3(0,0,55));gate.position+=Vector3.down*5;foreach(var e in enemies){e.health=0;e.motor.enabled=false;e.gameObject.SetActive(false);} }
        else if(Checkpoint==2){ Stage=EscapeStage.Takeoff;HasGun=true; }
    }
    public void Begin(){Started=true;Paused=false;Help=false;if(Checkpoint==2)air.Begin(true);else Toast("নীল চিহ্ন অনুসরণ করুন। F দিয়ে আঘাত করুন, E দিয়ে অস্ত্র তুলুন।",7);}
    public void Restart(bool fresh=false){if(bridge!=null){bridge.Retry(fresh);return;}if(fresh)Checkpoint=0;SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);}
    public void Toast(string text,float seconds=4){Notice=text;NoticeUntil=Time.unscaledTime+seconds;}
    public void SetStage(EscapeStage value){Stage=value;Progress=0;fx.Sound(EscapeSound.Success,player.transform.position,.5f);}
    public void Fail(string title,string text){Stage=EscapeStage.Lost;EndingTitle=campaign!=null?"Try again":title;EndingText=campaign!=null?"Return to your last checkpoint. Watch for the guard's attack warning and use cover.":text;campaign?.Controls?.ClearInput();}
    public void CompleteCampaign(){if(campaign!=null)campaign.Run.Finish(campaign.CurrentMission,campaign.CurrentMission==10?air.Health:0);Stage=EscapeStage.Won;int number=campaign!=null?campaign.CurrentMission:1;EndingTitle="Mission "+number+" Complete";EndingText=number==20?"The story continues…":number==10?"The Hidden War unlocked":"Mission "+(number+1)+" Unlocked";}
    internal bool WaitingForShot=>shotCooldown>0||ReloadRemaining>0||(Magazine==0&&Reserve>0);
    public const float ReloadDuration=1.5f;
    public bool Recovering {get;private set;}
    private float quietSeconds;
    public void OnGroundHit(float damage)
    {
        quietSeconds=0;Recovering=false;
        if(campaign!=null)campaign.RecordHit(damage);
        if(fx!=null)fx.Pulse();
    }
    private void Recover(float dt)
    {
        Recovering=false;
        if(!Active||Flying||!player.Alive||campaign!=null&&(campaign.Inland&&campaign.journey.Driving||campaign.Second&&campaign.eclipse.Riding))return;
        quietSeconds+=dt;
        if(quietSeconds<=5||player.health>=80)return;
        player.health=Mathf.Min(80,player.health+4*Mathf.Min(dt,quietSeconds-5));
        Recovering=player.health<80;
    }
    public void ResetCampaignCombat()
    {
        player.ClearShotPose();hitUntil=damageUntil=0;fx.ClearTraces();
        quietSeconds=0;Recovering=false;Stage=EscapeStage.Unarmed;Started=true;Paused=false;Help=false;ReloadRemaining=0;shotCooldown=0;punchCooldown=0;dodgeCooldown=0;invulnerability=1;dodgeTime=0;
        player.health=100;player.motor.enabled=true;player.model.gameObject.SetActive(true);player.gun.gameObject.SetActive(HasGun);
    }
    public void CampaignCombat(EscapeCommand command,float dt,bool canMove)
    {
        shotCooldown-=dt;punchCooldown-=dt;dodgeCooldown-=dt;invulnerability-=dt;Elapsed+=dt;Recover(dt);
        if(ReloadRemaining>0){ReloadRemaining=ReloadRemaining<=dt+.00001f?0:ReloadRemaining-dt;if(ReloadRemaining==0){int amount=Mathf.Min(12-Magazine,Reserve);Magazine+=amount;Reserve-=amount;}}
        player.reloadPose=ReloadRemaining;if(command.reload)Reload();
        Vector3 motion=new Vector3(command.move.x,0,command.move.y);
        if(command.dodge&&canMove&&dodgeCooldown<=0){dodgeDirection=motion.sqrMagnitude>.1f?motion.normalized:player.transform.forward;dodgeTime=.25f;dodgeCooldown=1.1f;invulnerability=.35f;player.dodgePose=.35f;fx.Sound(EscapeSound.Whoosh,player.transform.position,.3f);}
        if(dodgeTime>0){
            dodgeTime-=dt;
            motion=dodgeDirection*9;
            // Make a narrow escape lane during a dock roll. Keep every world collider active.
            if(campaign!=null&&campaign.CurrentMission==2){
                Vector3 side=Vector3.Cross(Vector3.up,dodgeDirection);
                foreach(var guard in enemies){
                    if(guard==null||!guard.Alive||guard.warden!=null||guard.motor==null||!guard.motor.enabled||!guard.gameObject.activeInHierarchy)continue;
                    var offset=guard.transform.position-player.transform.position;
                    if(offset.sqrMagnitude>2.56f||Vector3.Dot(offset,dodgeDirection)<.12f)continue;
                    float lateral=Vector3.Dot(offset,side);
                    if(Mathf.Abs(lateral)<1.08f)
                        guard.motor.Move(side*(Mathf.Sign(lateral)*Mathf.Min(dt*5,1.08f-Mathf.Abs(lateral))));
                }
            }
        }else motion*=command.sprint?6.5f:3.5f;
        if(canMove){
            player.Move(motion,dt);
            if(campaign!=null&&Active)CollectSupplies();
        }
        if(canMove)player.FaceGround(command.aim-player.transform.position,dt);
        if(canMove){if(command.melee||command.fire&&!HasGun)Punch();else if(command.fire)Shoot(command.aim);}
        player.Tick(dt);foreach(var enemy in enemies)if(enemy!=null&&enemy.gameObject.activeSelf)enemy.Tick(dt);
        foreach(var item in loot)if(item!=null)item.Tick(Time.time);
    }
    public void Win(){Stage=EscapeStage.Won;EndingTitle="ঢাকা থেকে পালিয়েছেন!";EndingText="নিরস্ত্র শুরু থেকে শত্রুর আকাশসীমা পেরিয়ে নিরাপদে।\nআজকের মিশন সম্পূর্ণ।";fx.Sound(EscapeSound.Success,air.plane.position,.7f);}
    private void OnApplicationFocus(bool focus){if(!focus&&Started&&!Automated)Paused=true;}
    private void Update()
    {
        if(campaign!=null){campaign.Tick();return;}
        if(bridge!=null&&!bridge.InAction)return;
        if(Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame && Started)Paused=!Paused;
        if(!Active)return;
        float dt=Time.deltaTime;Elapsed+=dt;Spotted=false;
        EscapeCommand command=Automated?TestCommand:ReadInput();
        if(Flying){air.Tick(command,dt);UpdateRoute();return;}
        shotCooldown-=dt;punchCooldown-=dt;dodgeCooldown-=dt;invulnerability-=dt;healCooldown-=dt;
        if(ReloadRemaining>0){ReloadRemaining=ReloadRemaining<=dt+.00001f?0:ReloadRemaining-dt;if(ReloadRemaining==0){int amount=Mathf.Min(12-Magazine,Reserve);Magazine+=amount;Reserve-=amount;}}
        player.reloadPose=ReloadRemaining;
        if(command.reload)Reload();
        Vector3 movement=new Vector3(command.move.x,0,command.move.y);
        if(command.dodge&&dodgeCooldown<=0){dodgeDirection=movement.sqrMagnitude>.1f?movement.normalized:player.transform.forward;dodgeTime=.32f;dodgeCooldown=1.5f;invulnerability=.42f;player.dodgePose=.4f;fx.Sound(EscapeSound.Whoosh,player.transform.position,.3f);}
        if(dodgeTime>0){dodgeTime-=dt;movement=dodgeDirection*11;}else movement*=5.2f;
        player.Move(movement,dt);
        Vector3 facing=command.aim-player.transform.position;facing.y=0;
        if(facing.sqrMagnitude>.1f)player.transform.rotation=Quaternion.Slerp(player.transform.rotation,Quaternion.LookRotation(facing),dt*18);
        if(command.melee||command.fire&&!HasGun)Punch();else if(command.fire)Shoot(command.aim);
        if(command.interact)Interact();
        player.Tick(dt);
        foreach(var enemy in enemies)if(enemy.gameObject.activeSelf)enemy.Tick(dt);
        foreach(var item in loot)if(item!=null)item.Tick(Time.time);
        Alarm=Mathf.MoveTowards(Alarm,Spotted?1:0,dt*(Spotted?.4f:.06f));
        if(HasGun && !reinforcements && Checkpoint==0)
        {
            var origin=bridge==null?Vector3.zero:bridge.DistrictOffset;
            reinforcements=true;SpawnEnemy(origin+new Vector3(-10,0,34),true);SpawnEnemy(origin+new Vector3(11,0,36),true);
            Toast("অ্যালার্ম! বাড়তি পাহারা আসছে। বাক্সের আড়াল নিন।",6);fx.Sound(EscapeSound.Alarm,player.transform.position,.5f);
        }
        if(Stage==EscapeStage.Unlocking)
        {
            if(Vector3.Distance(player.transform.position,GatePoint)>4){SetStage(EscapeStage.Breakthrough);Toast("টার্মিনালের কাছে থাকুন।");}
            else {Progress+=dt/3;if(Progress>=1){SetStage(EscapeStage.Board);Checkpoint=1;player.health=100;Reserve=Mathf.Max(Reserve,24);Toast("গেট খুলেছে। সামনে fighter—কাছে গিয়ে E চাপুন।",6);}}
        }
        if(Stage==EscapeStage.Board)gate.position=Vector3.Lerp(gate.position,GatePoint+new Vector3(0,-4,5),dt*2);
        if(player.transform.position.y < -5)Fail("রাস্তা হারিয়েছেন","Checkpoint থেকে আবার চেষ্টা করুন।");
        UpdateCamera(dt);UpdateRoute();
    }
    private EscapeCommand ReadInput()
    {
        var k=Keyboard.current;var m=Mouse.current;var c=new EscapeCommand();if(k==null)return c;
        c.move=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));c.move=Vector2.ClampMagnitude(c.move,1);
        c.fire=m!=null&&m.leftButton.wasPressedThisFrame;c.melee=k.fKey.isPressed;c.dodge=k.spaceKey.wasPressedThisFrame;c.interact=k.eKey.wasPressedThisFrame;
        c.reload=k.rKey.wasPressedThisFrame;c.missile=m!=null&&m.rightButton.wasPressedThisFrame;c.flare=k.qKey.wasPressedThisFrame;
        if(m!=null){var ray=view.ScreenPointToRay(m.position.ReadValue());if(new Plane(Vector3.up,Vector3.up*1.1f).Raycast(ray,out float distance))c.aim=ray.GetPoint(distance);}
        return c;
    }
    public void Punch()
    {
        if(punchCooldown>0)return;punchCooldown=.48f;player.attackPose=.4f;fx.Sound(EscapeSound.Punch,player.transform.position,.4f);
        foreach(var enemy in enemies)if(enemy.Alive&&Vector3.Distance(player.transform.position,enemy.transform.position)<2.65f && Vector3.Dot(player.transform.forward,(enemy.transform.position-player.transform.position).normalized)>-.15f && ClearSight(player.transform.position+Vector3.up,enemy.transform.position+Vector3.up,player,enemy))
        {enemy.Damage(27,player.transform.position);fx.Shake(.12f);break;}
    }
    public void Reload(){if(HasGun&&ReloadRemaining<=0&&Magazine<12&&Reserve>0){ReloadRemaining=ReloadDuration;fx.Sound(EscapeSound.Reload,player.transform.position,.4f);}}
    internal Vector3 confirmedHit,damageFrom;
    internal float hitUntil,damageUntil;
    public void Shoot(Vector3 aim,bool pressed=false)
    {
        if(!HasGun||ReloadRemaining>0||(!pressed&&shotCooldown>0))return;
        if(Magazine<=0){Reload();return;}
        Vector3 origin=player.AimPoint;
        Vector3 direction=Vector3.ProjectOnPlane(aim-origin,Vector3.up);
        if(direction.sqrMagnitude<.0001f)direction=player.transform.forward;
        direction.Normalize();
        Magazine--;Shots++;shotCooldown=.18f;player.attackPose=.12f;
        // Resolve the tap once. No second assist pass, no offset that skips a
        // point-blank target. Keep the original range from the old start point.
        float reach=28+(campaign!=null&&(campaign.Inland||campaign.Second)?.24f:.65f);
        player.BeginShotPose(direction);
        Vector3 end=origin+direction*reach;
        if(Physics.Raycast(origin,direction,out var hit,reach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
            end=hit.point;
            var victim=hit.collider.GetComponentInParent<EscapeActor>();
            if(victim!=null&&victim.enemy&&victim.Alive){
                float before=victim.health;
                victim.Damage(30,origin);
                if(victim.health<before){ShotsHit++;confirmedHit=end;hitUntil=Time.time+.16f;}
            }else fx.Burst(end+hit.normal*.04f,EscapeArt.Light,2,.18f);
        }
        var muzzle=player.MuzzlePoint;
        if(Vector3.Dot(end-muzzle,direction)<.12f||!ClearSight(origin,muzzle,player,null))muzzle=origin;
        fx.PlayerShot(muzzle,end);fx.Sound(EscapeSound.Shot,origin,.45f);
        foreach(var enemy in enemies)if(Vector3.Distance(enemy.transform.position,origin)<25)enemy.Alert();
    }
    public void DamagePlayer(float amount,Vector3 sourceDirection=default){
        if(!Active||invulnerability>0)return;
        player.Damage(amount,Vector3.zero);invulnerability=.2f;
        damageUntil=Time.time+.32f;damageFrom=sourceDirection;
        fx.Sound(EscapeSound.Hit,player.transform.position,.5f);
    }
    readonly RaycastHit[] sightHits=new RaycastHit[12];
    public bool ClearSight(Vector3 a,Vector3 b,EscapeActor from,EscapeActor to)
    {
        var delta=b-a;
        int count=Physics.RaycastNonAlloc(a,delta.normalized,sightHits,delta.magnitude);
        var hits=count<sightHits.Length?sightHits:Physics.RaycastAll(a,delta.normalized,delta.magnitude);
        if(hits!=sightHits)count=hits.Length;
        for(int i=0;i<count;i++){
            var actor=hits[i].collider.GetComponent<EscapeActor>();
            if(actor==null || actor!=from&&actor!=to)return false;
        }
        return true;
    }
    public EscapeActor SpawnEnemy(Vector3 position,bool gun,bool gateKeeper=false)
    {
        var actor=new GameObject(gateKeeper?"Airfield guard":"Raider").AddComponent<EscapeActor>();actor.transform.position=position;actor.Initialize(this,true,gun,true);actor.gateGuard=gateKeeper;enemies.Add(actor);return actor;
    }
    public EscapeLoot Drop(Vector3 position,EscapeLootKind kind)
    {
        var item=new GameObject(kind.ToString()+" pickup").AddComponent<EscapeLoot>();item.kind=kind;item.original=position;item.transform.position=position;
        if(kind==EscapeLootKind.Weapon)EscapeArt.Gun(item.transform,Vector3.zero).localScale=Vector3.one*1.5f;
        else EscapeArt.Part(item.transform,"Supplies",Vector3.zero,new Vector3(.55f,.3f,.4f),kind==EscapeLootKind.Health?EscapeArt.Green:EscapeArt.Gold);
        EscapeArt.Part(item.transform,"Pickup halo",new Vector3(0,-.1f,0),new Vector3(1,.025f,1),kind==EscapeLootKind.Health?EscapeArt.Green:EscapeArt.Gold,PrimitiveType.Cylinder);
        loot.Add(item);return item;
    }
    // Only the first weapon is a deliberate interaction. Supplies use the
    // ground footprint, independent of the bobbing pickup animation.
    public EscapeLoot WeaponInReach(){
        if(HasGun)return null;
        foreach(var item in loot)
            if(item!=null&&item.kind==EscapeLootKind.Weapon&&
               (item.original-player.transform.position).sqrMagnitude<2.8f*2.8f)return item;
        return null;
    }
    internal void CollectSupplies(){
        if(!Active||Flying||!player.Alive||campaign==null||campaign.Vaulting||
           campaign.Inland&&(campaign.journey.TransitionActive||campaign.journey.Driving))return;
        var pos=player.transform.position;
        int added=0;float start=player.health;
        for(int i=loot.Count-1;i>=0;i--){
            var item=loot[i];
            if(item==null||item.kind==EscapeLootKind.Weapon)continue;
            var delta=item.original-pos;
            if(Mathf.Abs(delta.y)>1.55f||delta.x*delta.x+delta.z*delta.z>1.35f*1.35f)continue;
            bool medical=item.kind==EscapeLootKind.Health;
            if(medical?player.health>=100:!HasGun)continue;
            var end=new Vector3(item.original.x,pos.y,item.original.z);
            if(Physics.Linecast(pos,end,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                &&hit.collider.GetComponentInParent<EscapeActor>()==null)continue;
            if(medical)player.health=Mathf.Min(100,player.health+40);
            else {Reserve+=12;added+=12;}
            loot.RemoveAt(i);Destroy(item.gameObject);
        }
        if(added>0||player.health>start){
            fx.Sound(EscapeSound.Pickup,pos,.35f);
            campaign.Controls.ShowPickup(added,Mathf.CeilToInt(player.health-start));
        }
    }
    public EscapeLoot NearestLoot(){EscapeLoot best=null;float distance=2.8f;foreach(var item in loot)if(item!=null){float d=Vector3.Distance(player.transform.position,item.transform.position);if(d<distance){distance=d;best=item;}}return best;}
    public int GateEnemies(){int count=0;foreach(var e in enemies)if(e.gateGuard&&e.Alive)count++;return count;}
    public void Interact()
    {
        var item=NearestLoot();
        if(item!=null)
        {
            if(item.kind==EscapeLootKind.Health)player.health=Mathf.Min(100,player.health+45);
            else if(!HasGun&&item.kind==EscapeLootKind.Weapon){HasGun=true;Magazine=12;Reserve=24;player.gun.gameObject.SetActive(true);SetStage(EscapeStage.Breakthrough);Toast("অস্ত্র পেয়েছেন। Mouse দিয়ে তাকান, click করে গুলি, R দিয়ে reload।",7);}
            else Reserve+=24;
            loot.Remove(item);Destroy(item.gameObject);fx.Sound(EscapeSound.Pickup,player.transform.position,.5f);return;
        }
        if(!HasGun&&Vector3.Distance(player.transform.position,AllyPoint)<3)
        {
            if(MedicalParcel){Drop(player.transform.position+player.transform.forward,EscapeLootKind.Weapon);MedicalParcel=false;Toast("মিত্র অস্ত্র দিয়েছেন। মাটি থেকে E দিয়ে তুলে নিন।");}
            else{AllyTask=true;Toast("মিত্র: পাশের গলির সবুজ বাক্স থেকে ওষুধ আনুন। বদলে অস্ত্র দেব।",7);}return;
        }
        if(AllyTask&&!MedicalParcel&&Vector3.Distance(player.transform.position,ParcelPoint)<3){MedicalParcel=true;Toast("ওষুধ পেয়েছেন। মিত্রের কাছে ফিরুন।");return;}
        if(Stage==EscapeStage.Breakthrough&&Vector3.Distance(player.transform.position,GatePoint)<3)
        {if(GateEnemies()>0)Toast("গেটের দুই পাহারাকে আগে হারান।");else{SetStage(EscapeStage.Unlocking);Toast("গেট খুলছে… তিন সেকেন্ড কাছে থাকুন।");}return;}
        if(Stage==EscapeStage.Board&&Vector3.Distance(player.transform.position,PlanePoint)<5){Checkpoint=2;SetStage(EscapeStage.Takeoff);air.Begin(false);return;}
    }
    public Vector3 ObjectivePoint()
    {
        if(Stage==EscapeStage.Unarmed)
        {
            foreach(var item in loot)if(item!=null&&item.kind==EscapeLootKind.Weapon)return item.transform.position;
            if(AllyTask)return MedicalParcel?AllyPoint:ParcelPoint;
            return (bridge==null?Vector3.zero:bridge.DistrictOffset)+new Vector3(0,0,6);
        }
        return Stage==EscapeStage.Board?PlanePoint:GatePoint;
    }
    public string Objective => Stage==EscapeStage.Unarmed ? (MedicalParcel?"মিত্রকে ওষুধ দিয়ে অস্ত্র নিন":AllyTask?"সবুজ বাক্স থেকে ওষুধ নিন":"পাহারাকে হারিয়ে তার gun তুলে নিন") : Stage==EscapeStage.Breakthrough ? "দুই gate guard-কে হারিয়ে terminal খুলুন" : Stage==EscapeStage.Unlocking?"গেট খুলছে—কাছে থাকুন":Stage==EscapeStage.Board?"Fighter plane-এর কাছে গিয়ে E চাপুন":Stage==EscapeStage.Takeoff?"উড্ডয়ন—আকাশের লড়াইয়ের জন্য প্রস্তুত হন":Stage==EscapeStage.Dogfight?"দুই enemy fighter-কে ধ্বংস করুন":Stage==EscapeStage.Ace?"শেষ interceptor-কে হারান":Stage==EscapeStage.Escape?"সামনের সবুজ ring দিয়ে পালান":"মিশন শেষ";
    public string InteractionText()
    {
        var near=NearestLoot();if(near!=null)return near.kind==EscapeLootKind.Weapon?"E  অস্ত্র / ammo তুলে নিন":near.kind==EscapeLootKind.Health?"E  চিকিৎসা নিন":"E  ammo নিন";
        if(!HasGun&&Vector3.Distance(player.transform.position,AllyPoint)<3)return "E  মিত্রের সঙ্গে কথা বলুন";
        if(AllyTask&&!MedicalParcel&&Vector3.Distance(player.transform.position,ParcelPoint)<3)return "E  ওষুধ সংগ্রহ করুন";
        if(Stage==EscapeStage.Breakthrough&&Vector3.Distance(player.transform.position,GatePoint)<3)return "E  গেটের terminal চালু করুন";
        if(Stage==EscapeStage.Board&&Vector3.Distance(player.transform.position,PlanePoint)<5)return "E  fighter-এ উঠুন";
        return "";
    }
    private void UpdateRoute()
    {
        bool visible=!Flying&&Stage<EscapeStage.Won;goalMarker.gameObject.SetActive(visible);route.enabled=visible;if(!visible)return;
        var destination=ObjectivePoint();goalMarker.position=destination+Vector3.up*.09f;goalMarker.localScale=new Vector3(2+Mathf.Sin(Time.time*3)*.2f,.03f,2+Mathf.Sin(Time.time*3)*.2f);
        route.positionCount=2;route.SetPosition(0,player.transform.position+Vector3.up*.08f);route.SetPosition(1,destination+Vector3.up*.08f);
    }
    private void UpdateCamera(float dt)
    {
        Vector3 desired=player.transform.position+new Vector3(0,15,-15);
        view.transform.position=Vector3.Lerp(view.transform.position,desired,1-Mathf.Exp(-dt*7))+fx.ShakeOffset;
        view.transform.rotation=Quaternion.Euler(45,0,0);
    }
    public void Teleport(Vector3 position){player.motor.enabled=false;player.transform.position=position;player.motor.enabled=true;}
    public void ResetEncounter(int checkpoint,bool armed,int magazine,int reserve)
    {
        foreach(var projectile in FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None))Destroy(projectile.gameObject);
        foreach(var enemy in enemies)if(enemy!=null)Destroy(enemy.gameObject);enemies.Clear();
        foreach(var item in loot)if(item!=null)Destroy(item.gameObject);loot.Clear();
        if(air.plane!=null)Destroy(air.plane.gameObject);
        foreach(var fighter in air.enemies)if(fighter!=null)Destroy(fighter.gameObject);
        if(air.exitRing!=null)Destroy(air.exitRing.gameObject);
        Destroy(air);air=gameObject.AddComponent<EscapeAirCombat>();air.game=this;
        Vector3 offset=bridge==null?Vector3.zero:bridge.DistrictOffset;
        Stage=checkpoint==2?EscapeStage.Takeoff:checkpoint==1?EscapeStage.Board:armed?EscapeStage.Breakthrough:EscapeStage.Unarmed;
        Checkpoint=checkpoint;HasGun=armed||checkpoint>0;Magazine=checkpoint>0?12:magazine;Reserve=checkpoint>0?Mathf.Max(reserve,36):reserve;
        Started=false;Paused=false;Help=false;Progress=0;Elapsed=0;Alarm=0;Kills=0;Shots=0;ShotsHit=0;AllyTask=false;MedicalParcel=false;
        reinforcements=checkpoint>0;ReloadRemaining=0;shotCooldown=0;punchCooldown=0;dodgeCooldown=0;invulnerability=0;dodgeTime=0;EndingTitle="";EndingText="";
        player.gameObject.SetActive(true);player.health=100;player.motor.enabled=true;player.model.gameObject.SetActive(true);player.gun.gameObject.SetActive(HasGun);
        player.model.localRotation=Quaternion.identity;parkedPlane.gameObject.SetActive(true);
        gate.position=offset+new Vector3(0,checkpoint>0?-4:1.7f,52);
        if(checkpoint==0){SpawnEnemy(offset+new Vector3(0,0,6),false);SpawnEnemy(offset+new Vector3(4,0,29),true);SpawnEnemy(offset+new Vector3(-5,0,45),true,true);SpawnEnemy(offset+new Vector3(5,0,47),true,true);}
        Drop(offset+new Vector3(-8,.25f,23),EscapeLootKind.Health);Drop(offset+new Vector3(8,.25f,43),EscapeLootKind.Health);Drop(offset+new Vector3(-7,.25f,38),EscapeLootKind.Ammo);
    }
    public void HideGuidance(){route.enabled=false;goalMarker.gameObject.SetActive(false);}
    public EscapeProjectile Projectile(Vector3 origin,Vector3 target,float speed,float damage,bool hostile,bool airborne,bool missile=false)
    {
        if(airborne&&campaign!=null&&campaign.CurrentMission==10)return campaign.airfield.Flight.Shot(origin,target,speed,damage,hostile,missile);
        if(hostileTracer==null){hostileTracer=new Material(EscapeArt.Gold);hostileTracer.color=new Color(1,.27f,.08f);hostileTracer.EnableKeyword("_EMISSION");hostileTracer.SetColor("_EmissionColor",new Color(2.2f,.3f,.05f));}
        var t=EscapeArt.Part(null,missile?"Missile":"Tracer",origin,new Vector3(missile?.2f:hostile?.16f:.1f,missile?.2f:hostile?.16f:.1f,missile?1.3f:hostile?1.15f:.7f),hostile?hostileTracer:EscapeArt.Gold);
        var p=t.gameObject.AddComponent<EscapeProjectile>();p.game=this;p.direction=(target-origin).normalized;p.speed=speed;p.damage=damage;p.hostile=hostile;p.airborne=airborne;p.missile=missile;p.life=airborne?5:2;return p;
    }
    public EscapeProjectile GunProjectile(EscapeActor actor,Vector3 target,float speed,float damage){actor.AimGunAt(target);var muzzle=actor.MuzzlePoint;if(!ClearSight(actor.AimPoint,muzzle,actor,null))muzzle=actor.AimPoint;return Projectile(muzzle,target,speed,damage,true,false);}
    private void OnDestroy(){if(hostileTracer!=null)Destroy(hostileTracer);}
}
