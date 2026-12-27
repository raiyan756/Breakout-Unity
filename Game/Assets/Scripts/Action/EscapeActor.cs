using UnityEngine;

public sealed class EscapeActor : MonoBehaviour
{
    public EscapeMission game;
    public bool enemy, shooter, dropsGun, gateGuard;
    public float health=100;
    public float MaxHealth=100,LastHit=-100;
    public bool flanker;
    public InlandJourney routeAI;
    public TrailWildlife wildlife;
    public bool RequireVisualDetection;
    public bool Alerted=>Time.time<alertUntil;
    public BreakoutCaptain captain;public LifelineWarden warden;public float MuzzleTime;private Transform muzzleFlash;
    public bool Alive => health>0;
    public CharacterController motor;
    public Transform model, gun;
    public Transform[] joints;
    public KenneyActorVisual characterVisual;
    public Vector3 spawn;
    public float attackPose, hitPose, dodgePose, reloadPose;
    public Vector3 velocity;
    public float BaseOffset;
    public Vector3 AimPoint => transform.position + Vector3.up * (1.35f-BaseOffset);
    public Vector3 MuzzlePoint=>gun.TransformPoint(new Vector3(0,.035f,1.08f));
    // Ground taps supply a world direction, never a stationary point that the runner can pass.
    private Vector3 shotFacing;
    private float facingLeft;
    public bool HasShotPose=>facingLeft>0&&Alive&&gun.gameObject.activeSelf;
    public void BeginShotPose(Vector3 forward){
        shotFacing=forward;facingLeft=.30f;
        transform.rotation=Quaternion.LookRotation(forward);
        weaponAimUntil=0;
        gun.localRotation=Quaternion.identity;
        MuzzleTime=.085f;
        if(muzzleFlash!=null)muzzleFlash.gameObject.SetActive(true);
    }
    public void ClearShotPose(){
        facingLeft=weaponAimUntil=MuzzleTime=attackPose=hitPose=0;
        if(muzzleFlash!=null)muzzleFlash.gameObject.SetActive(false);
    }
    public void FaceGround(Vector3 fallback,float dt){
        facingLeft=Mathf.Max(0,facingLeft-dt);
        if(HasShotPose){transform.rotation=Quaternion.LookRotation(shotFacing);return;}
        fallback.y=0;
        if(fallback.sqrMagnitude>.1f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(fallback),1-Mathf.Exp(-dt*18));
    }
    public void AlignShotPose(){
        if(HasShotPose&&reloadPose<=0)gun.rotation=Quaternion.LookRotation(shotFacing);
    }
    private Vector3 weaponTarget;private float weaponAimUntil;
    public void AimGunAt(Vector3 target){weaponTarget=target;weaponAimUntil=Time.time+.35f;UpdateWeaponAim();}
    private void UpdateWeaponAim(){if(Time.time>=weaponAimUntil||reloadPose>0)return;var direction=weaponTarget-gun.TransformPoint(new Vector3(0,.035f,0));if(direction.sqrMagnitude>.01f)gun.rotation=Quaternion.LookRotation(direction);}
    private float cooldown, alertUntil, animationTime, deathTime;
    private bool dropped;
    private readonly EscapeEnemyNavigation navigation=new EscapeEnemyNavigation();
    private Vector3 burstAim;private float burstDelay;private int burstLeft;private LineRenderer fireWarning;
    private readonly Transform[] sleeves=new Transform[2],forearms=new Transform[2],elbows=new Transform[2],hands=new Transform[2];
    public float Windup {get;private set;}
    public int ShotsFired {get;private set;}

    public void Initialize(EscapeMission owner,bool isEnemy,bool ranged,bool weaponDrop)
    {
        game=owner;enemy=isEnemy;shooter=ranged;dropsGun=weaponDrop;spawn=transform.position;
        health=enemy?(ranged?85:75):100;
        MaxHealth=health;
        motor=GetComponent<CharacterController>();
        if(motor==null){motor=gameObject.AddComponent<CharacterController>();motor.height=2.1f;motor.radius=.5f;motor.center=new Vector3(0,1.05f,0);motor.stepOffset=.25f;}
        else BaseOffset=motor.height*.5f-motor.center.y;motor.skinWidth=.035f;motor.minMoveDistance=0;motor.detectCollisions=true;motor.enableOverlapRecovery=true;
        characterVisual=KenneyActorVisual.Create(this,out model,out gun);
        if(characterVisual==null)model=EscapeArt.Person(transform,enemy,out joints,out gun);
        gun.gameObject.SetActive(shooter);
        model.localPosition=Vector3.down*BaseOffset;muzzleFlash=gun.Find("Muzzle flash");
        if(characterVisual==null)for(int i=0;i<2;i++){sleeves[i]=joints[i].Find("Upper sleeve");forearms[i]=joints[i].Find("Forearm sleeve");elbows[i]=joints[i].Find("Elbow");hands[i]=joints[i].Find("Glove");}
        if(enemy&&shooter){fireWarning=new GameObject("Enemy fire warning").AddComponent<LineRenderer>();fireWarning.transform.SetParent(transform);fireWarning.sharedMaterial=EscapeArt.Gold;fireWarning.positionCount=2;fireWarning.startWidth=.055f;fireWarning.endWidth=.22f;fireWarning.enabled=false;}
    }
    public void Tick(float dt)
    {
        if(wildlife!=null){wildlife.Advance(dt);return;}
        if(!Alive)
        {
            if(fireWarning!=null)fireWarning.enabled=false;
            if(characterVisual!=null){deathTime+=dt;characterVisual.Tick(dt);if(deathTime>12)gameObject.SetActive(false);return;}
            deathTime+=dt;model.localRotation=Quaternion.Slerp(model.localRotation,Quaternion.Euler(0,0,87),dt*8);
            model.localPosition=Vector3.Lerp(model.localPosition,new Vector3(0,.3f,0),dt*5);
            if(deathTime>12) gameObject.SetActive(false);
            return;
        }
        cooldown-=dt;attackPose=Mathf.Max(0,attackPose-dt);hitPose=Mathf.Max(0,hitPose-dt);dodgePose=Mathf.Max(0,dodgePose-dt);
        if(enemy&&game.campaign!=null&&game.campaign.Second&&game.campaign.eclipse.Scripted(this)){if(!game.campaign.eclipse.Riding)Animate(dt);return;}
        if(routeAI!=null){if(!routeAI.Driving)Animate(dt);return;}
        if(warden!=null){warden.Tick(dt);Animate(dt);return;}
        if(captain!=null){captain.Tick(dt);Animate(dt);return;}
        if(enemy && !game.Flying)
        {
            if(game.campaign!=null&&!game.campaign.CanEngage(this)){if(fireWarning!=null)fireWarning.enabled=false;Move(Vector3.zero,dt);Animate(dt);return;}
            var delta=game.player.transform.position-transform.position;delta.y=0;
            float range=delta.magnitude;
            bool sees=range<(RequireVisualDetection&&!Alerted?18:25) && game.ClearSight(AimPoint,game.player.AimPoint,this,game.player);
            if(burstLeft>0){burstDelay-=dt;if(burstDelay<=0){FireBurst();burstLeft--;burstDelay=.18f;}Move(Vector3.zero,dt);Animate(dt);return;}
            if(Windup>0)
            {
                Windup=Mathf.Max(0,Windup-dt);attackPose=.35f;Move(Vector3.zero,dt);
                if(fireWarning!=null){fireWarning.enabled=true;fireWarning.SetPosition(0,transform.position+Vector3.up*.12f);fireWarning.SetPosition(1,new Vector3(burstAim.x,transform.position.y+.12f,burstAim.z));}
                if(Windup==0&&sees&&range<(shooter?25:2.5f))
                {
                    if(shooter){FireBurst();burstLeft=flanker?2:1;burstDelay=.18f;}else game.DamagePlayer(11,transform.position-game.player.transform.position);
                    game.fx.Sound(shooter?EscapeSound.Shot:EscapeSound.Punch,transform.position,.35f);
                }
                if(Windup==0&&fireWarning!=null)fireWarning.enabled=false;Animate(dt);return;
            }
            bool noticed=sees&&(!RequireVisualDetection||Alerted||Vector3.Dot(transform.forward,delta.normalized)>.5f);
            if(noticed||!RequireVisualDetection&&range<9) alertUntil=Time.time+10;
            if(Time.time<alertUntil)
            {
                game.Spotted=true;
                transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta.normalized),dt*8);
                if(hitPose<=0||shooter)
                {
                    float stop=shooter&&sees?11:1.65f;
                    var direction=range>stop?delta.normalized:Vector3.zero;
                    if(!sees||range>stop)direction=navigation.Steer(this,game.player.transform.position);
                    else if(shooter&&range>3){float side=(spawn.x<0?1:-1)*(Mathf.FloorToInt(Time.time/4)%2==0?1:-1);var strafe=Vector3.Cross(Vector3.up,delta.normalized)*side;direction=navigation.Steer(this,transform.position+strafe*2);}
                    bool veteran=game.campaign!=null&&game.campaign.CurrentMission>=3;
                    Move(direction*(shooter?(flanker?4.8f:4.1f):4.3f)*(veteran?1.15f:1),dt);
                    if(cooldown<=0 && sees && range<(shooter?25:2.3f))
                    {
                        cooldown=shooter?(veteran?1.54f:1.8f):1.1f;attackPose=.4f;burstAim=game.player.AimPoint+new Vector3(game.player.velocity.x,0,game.player.velocity.z)*.12f;
                        if(game.campaign!=null){Windup=shooter?(veteran?.49f:.65f):.55f;}
                        else if(shooter) game.Projectile(AimPoint+transform.forward*.7f,game.player.AimPoint,16,9,true,false);
                        else game.DamagePlayer(11,transform.position-game.player.transform.position);
                        game.fx.Sound(shooter?EscapeSound.Shot:EscapeSound.Punch,transform.position,.35f);
                    }
                }
            }
            else
            {
                Vector3 target=spawn+new Vector3(Mathf.Sin(Time.time*.5f+spawn.z)*1.5f,0,0);
                Vector3 dir=target-transform.position;dir.y=0;Move(dir.normalized*Mathf.Min(dir.magnitude,.7f),dt);
            }
        }
        Animate(dt);
    }
    public void Move(Vector3 motion,float dt)
    {
        if(!Alive||!motor.enabled)return;
        var before=transform.position;
        int steps=Mathf.Clamp(Mathf.CeilToInt(motion.magnitude*dt/.15f),1,8);for(int i=0;i<steps;i++)motor.Move((motion+Vector3.down*4)*(dt/steps));velocity=(transform.position-before)/Mathf.Max(dt,.001f);
    }
    private void Animate(float dt)
    {
        if(characterVisual!=null){
            MuzzleTime=Mathf.Max(0,MuzzleTime-dt);if(muzzleFlash!=null)muzzleFlash.gameObject.SetActive(gun.gameObject.activeSelf&&MuzzleTime>0);
            gun.localPosition=new Vector3(.10f,1.25f,.10f-MuzzleTime*.5f);gun.localRotation=Quaternion.Euler(reloadPose>0?-28:0,reloadPose>0?-18:0,0);
            if(gun.gameObject.activeSelf)UpdateWeaponAim();characterVisual.Tick(dt);return;
        }
        animationTime+=dt*Mathf.Max(1,new Vector2(velocity.x,velocity.z).magnitude)*2.8f;
        float stride=Mathf.Sin(animationTime)*Mathf.Clamp(velocity.magnitude*9,0,40);
        joints[2].localRotation=Quaternion.Euler(stride,0,0);joints[3].localRotation=Quaternion.Euler(-stride,0,0);
        bool armed=gun.gameObject.activeSelf;MuzzleTime=Mathf.Max(0,MuzzleTime-dt);if(muzzleFlash!=null)muzzleFlash.gameObject.SetActive(armed&&MuzzleTime>0);gun.localPosition=new Vector3(.29f,1.2f,.38f-MuzzleTime*1.2f);gun.localRotation=Quaternion.Euler(reloadPose>0?-28:0,reloadPose>0?-18:0,0);
        joints[0].localRotation=Quaternion.Euler(armed?-65:-stride,armed?25:0,armed?10:0);
        joints[1].localRotation=Quaternion.Euler(armed?-90:stride,0,-6);
        if(attackPose>0) joints[1].localRotation=Quaternion.Euler(-110*Mathf.Sin((.4f-attackPose)/.4f*Mathf.PI),0,-8);
        if(reloadPose>0){ joints[0].localRotation=Quaternion.Euler(-80,45,-20); joints[1].localRotation=Quaternion.Euler(-45,0,-10); }
        PoseHands(armed);
        float lean=hitPose>0?-18:0;
        model.localRotation=Quaternion.Euler(lean,0,dodgePose>0?Mathf.Sin(dodgePose*18)*25:0);
        model.localPosition=new Vector3(0,-BaseOffset+Mathf.Abs(stride)*.0015f-(dodgePose>0?.35f:0),0);
        if(armed)UpdateWeaponAim();
    }
    public Vector3 ChaseDirection(Vector3 target)=>navigation.Steer(this,target);
    public void Alert(){alertUntil=Time.time+8;}
    private void FireBurst(){var d=burstAim-AimPoint;if(d.sqrMagnitude>.01f&&game.ClearSight(AimPoint,game.player.AimPoint,this,game.player)){game.GunProjectile(this,burstAim,24,9);ShotsFired++;MuzzleTime=.09f;game.fx.Sound(EscapeSound.Shot,transform.position,.3f);}}
    private void PoseHands(bool armed)
    {
        for(int i=0;i<2;i++){
            if(armed){joints[i].localRotation=Quaternion.identity;var elbow=i==0?new Vector3(.08f,-.32f,.2f):new Vector3(.1f,-.35f,.05f);var hand=i==0?new Vector3(.62f,-.3f,.66f):new Vector3(-.11f,-.48f,.24f);if(reloadPose>0&&i==0)hand=new Vector3(.65f,-.55f,.42f);hand.z-=MuzzleTime;
                sleeves[i].localPosition=elbow*.5f;sleeves[i].localRotation=Quaternion.FromToRotation(Vector3.up,elbow);sleeves[i].localScale=new Vector3(.22f,elbow.magnitude*.5f,.24f);forearms[i].localPosition=(elbow+hand)*.5f;forearms[i].localRotation=Quaternion.FromToRotation(Vector3.up,hand-elbow);forearms[i].localScale=new Vector3(.18f,(hand-elbow).magnitude*.5f,.2f);elbows[i].localPosition=elbow;hands[i].localPosition=hand;
            }else{sleeves[i].localPosition=new Vector3(0,-.17f,0);sleeves[i].localRotation=Quaternion.identity;sleeves[i].localScale=new Vector3(.22f,.18f,.24f);forearms[i].localPosition=new Vector3(0,-.43f,.015f);forearms[i].localRotation=Quaternion.identity;forearms[i].localScale=new Vector3(.18f,.16f,.2f);elbows[i].localPosition=new Vector3(0,-.32f,.01f);hands[i].localPosition=new Vector3(0,-.56f,.04f);}
        }
    }
    public void Damage(float amount,Vector3 from)
    {
        if(!Alive)return;
        if(enemy&&game.campaign!=null&&game.campaign.Second&&game.campaign.eclipse.Protected(this))return;
        if(routeAI!=null&&routeAI.Shielded(this))return;
        if(captain!=null)amount=captain.FilterDamage(amount,from);if(warden!=null)amount=warden.FilterDamage(amount);if(amount<=0){game.fx.Burst(AimPoint,EscapeArt.Light,2,.25f);return;}
        LastHit=Time.time;if(!enemy)game.OnGroundHit(Mathf.Min(health,amount));
        health=Mathf.Max(0,health-amount);hitPose=.3f;Alert();if(enemy)game.fx.Burst(AimPoint,EscapeArt.Gold,2,.25f);
        if(enemy)game.fx.Sound(EscapeSound.Hit,transform.position,.25f);
        if(!Alive)
        {
            motor.enabled=false;gun.gameObject.SetActive(false);
            if(enemy&&!dropped){dropped=true;game.Kills++;if(wildlife==null&&(routeAI==null||!routeAI.Driving)&&!(game.campaign!=null&&game.campaign.Second&&game.campaign.eclipse.Riding))game.Drop(transform.position+Vector3.up*.25f,dropsGun?EscapeLootKind.Weapon:EscapeLootKind.Ammo);}
            else if(!enemy)game.Fail("আপনি ধরা পড়েছেন", "আড়াল ব্যবহার করুন। Space দিয়ে পাশ কাটান, তারপর পাল্টা আঘাত করুন।");
        }
    }
}

public enum EscapeLootKind { Weapon, Ammo, Health }
public sealed class EscapeLoot : MonoBehaviour
{
    public EscapeLootKind kind;
    public Vector3 original;
    public void Tick(float time){transform.position=original+Vector3.up*(.1f+Mathf.Sin(time*3)*.08f);transform.Rotate(0,40*Time.deltaTime,0);}
}

public sealed class EscapeProjectile : MonoBehaviour
{
    public EscapeMission game; public Vector3 direction; public float speed,damage,life=5;
    public bool hostile,missile;public Transform target;public bool airborne;public DhakaCampaignFlight Pool;
    public void Despawn(){if(Pool!=null)Pool.Recycle(this);else Destroy(gameObject);}

    public void Update()
    {
        if(game==null||!game.Active)return;
        float dt=Mathf.Min(Time.deltaTime,.05f);life-=dt;if(life<0){Despawn();return;}
        if(missile&&target!=null&&target.gameObject.activeInHierarchy)direction=Vector3.RotateTowards(direction,(target.position-transform.position).normalized,dt*1.6f,0);
        Vector3 start=transform.position;var end=start+direction*speed*dt;
        if(airborne)
        {
            if(game.air==null||game.air.plane==null){Despawn();return;}
            if(hostile && DistanceToSegment(game.air.plane.position,start,end)<(missile?3:2.3f)) { game.air.Damage(damage);Explode();return; }
            if(!hostile)
                foreach(var enemy in game.air.enemies)
                    if(enemy!=null && enemy.Alive && DistanceToSegment(enemy.transform.position,start,end)<3) {enemy.Damage(damage);Explode();return;}
        }
        else if(Physics.Raycast(start,direction,out var hit,speed*dt+.1f))
        {
            var actor=hit.collider.GetComponent<EscapeActor>();
            if(actor==null){Explode();return;}
            if(actor.enemy!=hostile){if(actor.enemy)actor.Damage(damage,start);else game.DamagePlayer(damage,-direction);Explode();return;}
        }
        transform.position=end;transform.rotation=Quaternion.LookRotation(direction);
    }
    private static float DistanceToSegment(Vector3 point,Vector3 a,Vector3 b)
    { var d=b-a;return Vector3.Distance(point,a+d*Mathf.Clamp01(Vector3.Dot(point-a,d)/Mathf.Max(.001f,d.sqrMagnitude))); }
    private void Explode(){game.fx.Burst(transform.position,missile?EscapeArt.Gold:EscapeArt.Light,missile?18:4,missile?3:.4f);Despawn();}
}
