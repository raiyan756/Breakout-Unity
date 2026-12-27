using System.Collections.Generic;
using UnityEngine;

public sealed class EscapeAirCombat : MonoBehaviour
{
    public EscapeMission game;
    public Transform plane,model,exitRing;
    public List<EscapeFighter> enemies=new List<EscapeFighter>();
    public float Health=220,Heat,Lock,FlareCooldown,RollCooldown,RollTime;
    public int Missiles=4,Destroyed;
    public EscapeFighter Target;
    public bool MissileWarning;
    private float takeoff,gunCooldown,missileCooldown,escapeZ;
    private bool wingSpawned,bossSpawned;
    private Vector3 flightVelocity;
    public void Begin(bool skipRunway)
    {
        if(game.bridge==null)game.player.gameObject.SetActive(false);
        else {game.player.model.gameObject.SetActive(false);game.player.motor.enabled=false;}
        game.parkedPlane.gameObject.SetActive(false);
        plane=new GameObject("Player aircraft").transform;plane.position=game.PlanePoint+Vector3.up*(skipRunway?60:2);
        model=EscapeArt.Jet(plane,false);
        game.view.orthographic=false;game.view.fieldOfView=62;
        game.Toast("W/S উচ্চতা • A/D বাঁক • Left click cannon • Right click missile • Space roll • Q flare",9);
        takeoff=skipRunway?5:0;game.fx.Sound(EscapeSound.Engine,plane.position,.7f);
    }
    public void Tick(EscapeCommand command,float dt)
    {
        if(plane==null)return;
        gunCooldown-=dt;missileCooldown-=dt;FlareCooldown-=dt;RollCooldown-=dt;RollTime=Mathf.Max(0,RollTime-dt);
        if(game.Stage==EscapeStage.Takeoff)
        {
            takeoff+=dt;plane.position+=new Vector3(0,takeoff>1?12:0,18)*dt;
            model.localRotation=Quaternion.Euler(-12,0,0);
            foreach(Transform part in model)if(part.name=="Landing gear")part.localScale=Vector3.Lerp(part.localScale,Vector3.zero,dt);
            if(takeoff>=5){game.SetStage(EscapeStage.Dogfight);Spawn(false,-1);Spawn(false,1);wingSpawned=true;}
        }
        else
        {
            flightVelocity=new Vector3(command.move.x*27,command.move.y*22,32);
            plane.position+=flightVelocity*dt;
            plane.position=new Vector3(Mathf.Clamp(plane.position.x,-70,70),Mathf.Clamp(plane.position.y,28,100),plane.position.z);
            if(command.dodge&&RollCooldown<=0){RollTime=.85f;RollCooldown=3;game.fx.Sound(EscapeSound.Whoosh,plane.position,.7f);}
            float roll=RollTime>0?(1-RollTime/.85f)*360:-command.move.x*38;
            model.localRotation=Quaternion.Slerp(model.localRotation,Quaternion.Euler(-command.move.y*15,command.move.x*10,roll),dt*12);
            foreach(Transform part in model)if(part.name=="Landing gear")part.gameObject.SetActive(false);
            if(command.flare&&FlareCooldown<=0)
            {
                FlareCooldown=6;foreach(var missile in FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None))if(missile.missile&&missile.hostile){game.fx.Burst(missile.transform.position,EscapeArt.Gold,8,2);Destroy(missile.gameObject);}
                game.fx.Burst(plane.position-Vector3.forward*3,EscapeArt.Gold,30,9);game.fx.Sound(EscapeSound.Whoosh,plane.position,.6f);
            }
            FindTarget(dt);
            Heat=Mathf.Max(0,Heat-dt*.22f);
            if(command.fire&&gunCooldown<=0&&Heat<.98f)
            {
                gunCooldown=.12f;Heat=Mathf.Min(1,Heat+.055f);
                Vector3 aim=Target!=null?Target.transform.position+Target.Velocity*.55f:plane.position+Vector3.forward*100;
                game.Projectile(plane.position+Vector3.forward*3.3f,aim,130,14,false,true);
                game.fx.Sound(EscapeSound.Shot,plane.position,.18f);
            }
            if(command.missile&&missileCooldown<=0&&Missiles>0&&Target!=null&&Lock>=1)
            {
                missileCooldown=1.2f;Missiles--;
                var missile=game.Projectile(plane.position+Vector3.forward*4,Target.transform.position,85,90,false,true,true);missile.target=Target.transform;
                game.fx.Sound(EscapeSound.Whoosh,plane.position,.5f);
            }
            foreach(var enemy in enemies)if(enemy.Alive)enemy.Tick(dt);
            if(wingSpawned&&!bossSpawned&&Destroyed>=2)
            {
                bossSpawned=true;game.SetStage(EscapeStage.Ace);Spawn(true,0);Missiles+=2;Health=Mathf.Min(220,Health+50);
                game.Toast("Enemy ace এসেছে! লাল missile warning হলে Q flare বা Space roll দিন।",7);game.fx.Sound(EscapeSound.Alarm,plane.position,.6f);
            }
            if(bossSpawned&&Destroyed>=3&&game.Stage!=EscapeStage.Escape)
            {
                game.SetStage(EscapeStage.Escape);escapeZ=plane.position.z+240;
                exitRing=EscapeArt.Pivot(null,"Escape ring",new Vector3(0,60,escapeZ));
                for(int i=0;i<36;i++){float a=i*Mathf.PI*2/36;EscapeArt.Part(exitRing,"Beacon",new Vector3(Mathf.Sin(a)*18,Mathf.Cos(a)*18,0),new Vector3(2.2f,2.2f,1),EscapeArt.Green,PrimitiveType.Sphere);}
                game.Toast("আকাশ পরিষ্কার। সবুজ ring-এর মাঝ দিয়ে উড়ুন।",7);
            }
            if(game.Stage==EscapeStage.Escape)
            {
                if(plane.position.z>=escapeZ && Mathf.Abs(plane.position.x)<20&&Mathf.Abs(plane.position.y-60)<20)game.Win();
                else if(plane.position.z>escapeZ+18){escapeZ=plane.position.z+180;exitRing.position=new Vector3(0,60,escapeZ);game.Toast("Ring মিস হয়েছে। পরের সবুজ ring লক্ষ্য করুন।");}
            }
        }
        MissileWarning=false;
        foreach(var projectile in FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None))if(projectile.hostile&&projectile.missile)MissileWarning=true;
        Vector3 cameraPoint=plane.position+new Vector3(0,6,-19);
        game.view.transform.position=Vector3.Lerp(game.view.transform.position,cameraPoint,1-Mathf.Exp(-dt*5))+game.fx.ShakeOffset;
        game.view.transform.rotation=Quaternion.Slerp(game.view.transform.rotation,Quaternion.LookRotation(plane.position+Vector3.forward*45-game.view.transform.position),dt*5);
        foreach(Transform part in model)if(part.name=="Exhaust")part.localScale=new Vector3(.45f,.45f,2+Mathf.Sin(Time.time*40)*.5f);
        if(Health<70 && Time.frameCount%12==0)game.fx.Burst(plane.position,EscapeArt.Dark,2,2);
    }
    private void FindTarget(float dt)
    {
        EscapeFighter next=null;float best=.88f;
        foreach(var enemy in enemies)if(enemy.Alive){float dot=Vector3.Dot(Vector3.forward,(enemy.transform.position-plane.position).normalized);if(dot>best){best=dot;next=enemy;}}
        if(next!=Target)Lock=0;Target=next;Lock=Target==null?0:Mathf.Min(1,Lock+dt*1.2f);
    }
    private void Spawn(bool ace,int side)
    {
        var fighter=new GameObject(ace?"ACE / Viper":"Interceptor").AddComponent<EscapeFighter>();fighter.game=game;fighter.ace=ace;fighter.side=side;fighter.health=ace?420:160;
        fighter.transform.position=new Vector3(side*15,plane.position.y+5,plane.position.z+65);fighter.model=EscapeArt.Jet(fighter.transform,true,ace?1.25f:1);enemies.Add(fighter);
    }
    public void Damage(float amount)
    {
        if(!game.Active||RollTime>0)return;
        Health=Mathf.Max(0,Health-amount);game.fx.Shake(.35f);game.fx.Sound(EscapeSound.Hit,plane.position,.5f);
        if(Health<=0){game.fx.Burst(plane.position,EscapeArt.Gold,45,9);model.gameObject.SetActive(false);game.Fail("Fighter হারিয়েছেন","Missile warning হলে Q দিয়ে flare ছাড়ুন। Space roll-এ গুলি এড়াতে পারবেন।");}
    }
}

public sealed class EscapeFighter : MonoBehaviour
{
    public EscapeMission game;public bool ace;public int side;public float health;public Transform model;
    public bool Alive=>health>0;public Vector3 Velocity {get;private set;}
    public bool Retreating; public float MaxHealth; private float clock,shot=2,missile=6;private bool flightInitialized;
    public void ResetFlight(bool leader,int lane){ace=leader;side=lane;health=MaxHealth=ace?890:195;clock=0;shot=2+Mathf.Abs(lane)*.35f;missile=7+Mathf.Abs(lane);Retreating=false;flightInitialized=true;Velocity=Vector3.zero;model.localScale=Vector3.one*(ace?1.35f:1);}

    public void Tick(float dt)
    {
        clock+=dt;shot-=dt;missile-=dt;
        var before=transform.position;var player=game.air.plane.position;
        if(game.campaign!=null&&game.campaign.CurrentMission==10){
            var flight=game.campaign.airfield.Flight;
            if(!flightInitialized){ResetFlight(ace,side);}
            if(Retreating){transform.position+=new Vector3(side>=0?40:-40,8,flight.Speed+45)*dt;model.localRotation=Quaternion.Euler(-8,0,side>=0?-30:30);if(Vector3.Distance(transform.position,player)>500){health=0;gameObject.SetActive(false);}return;}
            // Relative motion is continuous: distant arrivals close in, bank, strafe and recover.
            int phase=!ace?0:health>MaxHealth*.67f?1:health>MaxHealth*.34f?2:3;
            float evade=ace?Mathf.Sin(clock*(1.32f+.21f*phase))*(18+4*phase):Mathf.Sin(clock*.8f+side)*14;
            float desiredX=Mathf.Clamp(player.x*.2f+side*22+evade,-90,90);
            float desiredY=Mathf.Clamp(player.y*.55f+25+Mathf.Sin(clock*.9f+side)*15,24,116);
            float desiredZ=player.z+90+Mathf.Sin(clock*.5f+side)*(phase>1?46:28);
            var velocity=new Vector3(Mathf.Clamp((desiredX-before.x)*1.8f,-32,32),Mathf.Clamp((desiredY-before.y)*1.5f,-20,20),flight.Speed+Mathf.Clamp((desiredZ-before.z)*.8f,-32,28));
            transform.position+=velocity*dt;Velocity=(transform.position-before)/Mathf.Max(.001f,dt);
            var orientation=Quaternion.Euler(-velocity.y*.65f,180+velocity.x*.7f,velocity.x*.8f);model.localRotation=Quaternion.Slerp(model.localRotation,orientation,1-Mathf.Exp(-dt*6));
            float range=Vector3.Distance(transform.position,player);
            if(range<175&&shot<=0){shot=ace?1.82f-.21f*phase:2.54f;game.Projectile(transform.position-Vector3.forward*4,player+new Vector3(Mathf.Sin(clock)*2,0,0),105,ace?9:5,true,true);}
            if(range<200&&missile<=0){missile=ace?7-phase:9.5f;var p=game.Projectile(transform.position-Vector3.forward*4,player,78,ace?22:16,true,true,true);p.target=game.air.plane;game.fx.Sound(EscapeSound.Alarm,player,.2f);}return;
        }
        Vector3 desired=new Vector3(Mathf.Sin(clock*(ace?.65f:.45f)+side*2)*(ace?35:23),60+Mathf.Sin(clock*.7f+side)*13,player.z+52+Mathf.Sin(clock*.6f+side)*12);
        transform.position=Vector3.Lerp(before,desired,dt*1.4f);Velocity=(transform.position-before)/Mathf.Max(.001f,dt);
        model.localRotation=Quaternion.Euler(0,180,-Velocity.x*.8f);
        if(shot<=0){shot=ace?.7f:1.65f;game.Projectile(transform.position-Vector3.forward*4,player,72,ace?12:8,true,true);}
        if(missile<=0){missile=ace?5:10;var p=game.Projectile(transform.position-Vector3.forward*4,player,48,35,true,true,true);p.target=game.air.plane;game.fx.Sound(EscapeSound.Alarm,player,.4f);}
        if(health<60&&Time.frameCount%15==0)game.fx.Burst(transform.position,EscapeArt.Dark,3,2);
    }
    public void Damage(float amount)
    {
        if(!Alive)return;health=Mathf.Max(0,health-amount);game.fx.Burst(transform.position,EscapeArt.Gold,6,2);
        if(!Alive){game.air.Destroyed++;game.fx.Burst(transform.position,EscapeArt.Gold,40,8);game.fx.Sound(EscapeSound.Explosion,transform.position,.8f);game.fx.Shake(.3f);gameObject.SetActive(false);}
    }
}
