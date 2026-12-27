using UnityEngine;

public sealed partial class InlandJourney
{
    private int escorted,crossings;
    private readonly Transform[] residents=new Transform[3],crossingLights=new Transform[4];
    private Transform evac,rotor,shutter,pilot;
    private float extraction,flybyClock,collapse;
    private Transform hostileFlight,hostileRotor,impactSpot,brokenRoof;
    private bool strafing;
    private void Flyover(float dt){
        if(hostileFlight==null||!started||extraction>0)return;
        hostileRotor.Rotate(0,dt*590,0);
        float span=Leg==2?5.4f:6.4f;
        flybyClock+=dt;
        hostileFlight.localPosition=new Vector3(Mathf.Sin(flybyClock*Mathf.PI*2/span)*10,6,P.z+6);
        if(!strafing&&flybyClock>span-1.18f){
            strafing=true;
            impactSpot.localPosition=new Vector3(P.x,.18f,P.z);
            impactSpot.gameObject.SetActive(true);
            G.fx.Sound(EscapeSound.Alarm,Hero.AimPoint,.28f);
        }
        if(flybyClock<span)return;
        var at=impactSpot.position;
        G.fx.EnemyShot(hostileFlight.position+Vector3.up,at);
        G.fx.Burst(at,EscapeArt.Gold,12,1.4f);
        strafing=false;flybyClock=0;impactSpot.gameObject.SetActive(false);
        if(Near(at,2.22f))Impact(19,"Get outside the gold square");
    }
    private void RoofBreak(float dt){
        if(brokenRoof==null||Boss==null||!Boss.Alive||Boss.health>Boss.MaxHealth*.34f)return;
        collapse+=dt;
        float boundary=Mathf.Min(Plan.Length-16,Plan.Length-44+collapse*3.2f);
        brokenRoof.gameObject.SetActive(true);
        brokenRoof.localPosition=new Vector3(0,.085f,boundary-25);
        if(P.z<boundary)StartFall("The roof gave way.",Vector3.back);
    }
    private bool Plaza=>Number==9&&Leg==0&&escorted<3;
    private bool Garage=>Number==9&&Leg==2&&crossings<2;
    private Vector3 CityPoint=>Plaza?Point(escorted==1?5:-5,19+escorted*17):Point(crossings==0?-5:5,crossings==0?20:46);
    private void ResetSiege()
    {
        flybyClock=collapse=0;strafing=false;hostileFlight=hostileRotor=impactSpot=brokenRoof=null;
        escorted=crossings=0;extraction=0;
        evac=rotor=shutter=pilot=null;
        System.Array.Clear(residents,0,residents.Length);
        System.Array.Clear(crossingLights,0,crossingLights.Length);
    }
    private string CityObjective()
    {
        if(extraction>0)return Leg==3?"Pilot has your brother":"Gate opening";
        if(strafing)return "Leave the gold square";
        if(collapse>0&&Boss!=null&&Boss.Alive)return "Roof falling  /  Move forward";
        if(Plaza)return "Civilians safe   "+escorted+" / 3";
        if(Garage)return "Stop traffic   "+crossings+" / 2";
        if(Leg==1){
            var lip=NextLip();
            if(lip!=null&&ShelfGuard(lip)!=null)return "Clear this rooftop";
            if(AtJump())return "Jump the gap";
        }
        if(Boss!=null&&Boss.Alive){
            if(bossWarning.gameObject.activeSelf||rivals.Count>0&&rivals[0].armor.gameObject.activeSelf)return vossMode==1?"Leave the ring":vossMode==2?"Dodge the rush":"Move off the mark";
            return "Defeat Commander Voss";
        }
        if(CloseOut&&Nearest()!=null)return "Clear the patrol";
        if(Leg==3&&Boss!=null)return "Reach the pilot";
        return Plan.Task;
    }
    private Vector3 CityTarget()
    {
        if(Plaza||Garage)return CityPoint;
        if(Leg==1){
            var gap=NextLip();
            if(gap!=null){
                var guard=ShelfGuard(gap);
                return guard!=null?guard.AimPoint:Point(0,gap.z-gap.d-.9f);
            }
        }
        var e=Nearest();
        return e!=null&&(CloseOut||e==Boss)?e.AimPoint:Goal;
    }
    private void CityUse()
    {
        if(Plaza){
            int j=escorted++;
            var root=residents[j];
            root.GetChild(0).gameObject.SetActive(false);
            c.Tell(escorted==3?"Plaza clear. Reach the stairwell.":"Evacuation route clear.",1.4f);
        }else if(Garage){
            int j=crossings++;
            crossingLights[j].GetComponent<Renderer>().sharedMaterial=Paint(0x32eb8a);
            c.Tell("Traffic diverted ahead.",1.5f);
        }else{
            extraction=Leg==2?1.3f:2.7f;
            c.Controls.ClearInput();
            foreach(var shot in FindObjectsByType<EscapeProjectile>())if(shot.game==G&&!shot.airborne){
                shot.gameObject.SetActive(false);shot.Despawn();
            }
        }
        G.fx.Sound(EscapeSound.Success,Hero.AimPoint,.42f);
    }
    private void CityMotion(float dt)
    {
        if(Leg==0)for(int j=0;j<escorted;j++){
            var person=residents[j];
            if(!person.gameObject.activeSelf)continue;
            int side=j==1?1:-1;
            person.localPosition+=Vector3.right*side*dt*4;
            person.localRotation=Quaternion.Euler(0,side*90,0);
            if(Mathf.Abs(person.localPosition.x)>=9.8f)person.gameObject.SetActive(false);
        }
        if(rotor!=null)rotor.Rotate(0,dt*465,0);
    }
    private void FinishCity(float dt)
    {
        extraction=Mathf.Max(0,extraction-dt);time+=dt;
        if(Leg==2)shutter.localPosition=Vector3.up*(4.6f*(1-extraction/1.3f));
        else{
            float t=1-extraction/2.7f;
            companion.localPosition=Vector3.MoveTowards(companion.localPosition,new Vector3(1.8f,0,Plan.Length+1),dt*7);
            if(t>.5f){companion.gameObject.SetActive(false);pilot.gameObject.SetActive(false);}
            float lift=Mathf.SmoothStep(0,1,(t-.5f)*2);
            evac.localPosition=new Vector3(3.5f+lift*3,.2f+lift*6,Plan.Length+2+lift*6);
        }
        AnimateWorld(dt);
        if(extraction==0)Next();
    }
    private void CityTraffic(Danger h,bool across)
    {
        int j=Mathf.RoundToInt((h.z-13)/14);
        bool diverted=Leg==2&&(j==1&&crossings>=1||j==3&&crossings>=2);
        if(diverted){
            h.shape.gameObject.SetActive(false);
            h.indicator.GetComponent<Renderer>().sharedMaterial=Paint(0x50eda9);return;
        }
        float side=j%2==0?1:-1;
        float x=side*(Mathf.Repeat(time*(Leg==2?11:8.6f)+h.offset*11,38)-19);
        h.shape.localPosition=new Vector3(x,0,h.z);
        h.indicator.GetComponent<Renderer>().sharedMaterial=Paint(Mathf.Abs(x)<12?0xff7045:0x53f0ac);
        if(across&&Mathf.Abs(P.x-x)<h.w)Impact(23,"Watch the crossing",false);
    }
    private void CityProps()
    {
        int end=Plan.Length;
        if(Leg==0){
            for(int j=0;j<3;j++){
                int side=j==1?1:-1,z=19+j*17;
                var root=EscapeArt.Pivot(world,"Evacuee",new Vector3(side*5,0,z));
                residents[j]=root;
                var tag=EscapeArt.Pivot(root,"Help",new Vector3(0,2.55f,0));
                Box(tag,"Cross",0,0,0,.94f,.28f,.28f,Paint(0xffca4a));
                Box(tag,"Cross",0,0,0,.28f,.93f,.28f,Paint(0xffca4a));
                var person=Civilian(0,0);person.SetParent(root,false);
                for(int k=-1;k<=1;k++)Block("Shelter arrow",side*(7+k*.67f),.116f,z,.34f,.052f,1.29f,0x76e3c5);
            }
            for(int i=0;i<6;i++)Block("Stairs",5,.18f+i*.2f,end+1+i*.58f,4.5f,.38f+i*.4f,.66f,0x9bb1c5);
        }
        if(Leg==1){
            for(int j=0;j<3;j++){
                int z=14+j*16;
                Block("Alley",0,-1.95f,z,21,.1f,4.4f,0x233657);
                for(int k=-3;k<=3;k++)
                    Block("Far lip",k*2.84f,-.31f,z+1.88f,2.58f,.48f,.51f,0x39d3ce);
            }
            Block("Landing roof",0,-.48f,end+11,16,1,7,0x5d709b);
        }
        if(Leg==2){
            for(int j=0;j<2;j++){
                int x=j==0?-5:5,z=j==0?20:46;
                Block("Switch box",x,.6f,z,1.55f,1.2f,1.28f,0x38465a);
                crossingLights[j]=Block("Controller",x,1.29f,z,1.04f,.24f,.88f,0xffab47);
            }
            shutter=EscapeArt.Pivot(world,"Shutter",Vector3.zero);
            for(int i=0;i<8;i++)Box(shutter,"Slat",-4,.27f+i*.53f,end+1.7f,8,.49f,.42f,Paint(i==2?0xffbd48:0x6784a1));
        }
        if(Leg==0||Leg==2){
            impactSpot=Block("Strike zone",0,.18f,0,4.44f,.05f,4.44f,0xffb537);
            impactSpot.gameObject.SetActive(false);
            hostileFlight=EscapeArt.Pivot(world,"Patrol",new Vector3(-12,6,15));
            EscapeArt.Part(hostileFlight,"Cabin",Vector3.up,new Vector3(2.3f,2.1f,4.3f),Paint(0xc74e39),PrimitiveType.Sphere);
            Box(hostileFlight,"Tail",0,1.1f,2.9f,.45f,.54f,4.4f,Paint(0x3b5463));
            Box(hostileFlight,"Glass",0,1.14f,-1.54f,1.6f,1,.85f,Paint(0x1f4853));
            hostileRotor=EscapeArt.Pivot(hostileFlight,"Rotor",Vector3.up*2.29f);
            for(int i=0;i<2;i++)Box(hostileRotor,"Blade",0,0,0,7.2f,.12f,.34f,Paint(0x354c5e)).localRotation=Quaternion.Euler(0,i*90,0);
        }
        if(Leg!=3)return;
        brokenRoof=Block("Roof collapse",0,.085f,0,21,.15f,50,0x432832);
        Box(brokenRoof,"Lip",0,.65f,.495f,1,.36f,.012f,Paint(0xff7228));
        brokenRoof.gameObject.SetActive(false);
        pilot=Civilian(1.5f,end+.7f);
        evac=EscapeArt.Pivot(world,"Rescue flight",new Vector3(3.5f,.2f,end+2));
        EscapeArt.Part(evac,"Cabin",new Vector3(0,1.71f,0),new Vector3(3.32f,2.7f,5.8f),Paint(0xed8c39),PrimitiveType.Sphere);
        EscapeArt.Part(evac,"Glass",new Vector3(0,1.85f,-1.33f),new Vector3(3.04f,2.3f,3.51f),Paint(0x274e66),PrimitiveType.Sphere);
        Box(evac,"Tail",0,2,3.9f,.61f,.72f,5.55f,Paint(0xffb34c));
        Box(evac,"Fin",0,2.6f,6.6f,.23f,2.33f,1.04f,Paint(0xf65c40));
        Box(evac,"Mast",0,3.23f,0,.31f,1.06f,.31f,Paint(0x334760));
        rotor=EscapeArt.Pivot(evac,"Rotor",new Vector3(0,3.8f,0));
        for(int i=0;i<2;i++)Box(rotor,"Blade",0,0,0,10.97f,.14f,.3f,Paint(0x355068)).localRotation=Quaternion.Euler(0,i*90,0);
        for(int s=-1;s<=1;s+=2){
            Box(evac,"Skid",s*1.35f,0,0,.16f,.18f,4.66f,Paint(0xbcd9e8));
            Box(evac,"Strut",s*1.35f,.56f,0,.15f,1.15f,.16f,Paint(0xbcd9e8));
        }
    }

    private int vossMode;
    private void Voss(Rival r,float dt)
    {
        var e=r.actor;
        int phase=e.health>e.MaxHealth*.67f?0:e.health>e.MaxHealth*.34f?1:2;
        r.clock-=dt;
        var d=Flat(Hero.transform.position-e.transform.position);
        if(!r.warned){
            vossMode=phase==0?0:phase==1?r.turns%2:2-r.turns%2;
            bool visible=G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero);
            float range=vossMode==1?3.7f:vossMode==2?9:11;
            if(d.sqrMagnitude>.01f)e.transform.rotation=Quaternion.Slerp(e.transform.rotation,Quaternion.LookRotation(d),dt*12);
            var dir=!visible||d.magnitude>range?e.ChaseDirection(Hero.transform.position):Vector3.Cross(Vector3.up,d.normalized)*r.lane;
            e.Move(dir*(7.2f+phase),dt);BoundsCheck(e);
            if(r.clock>0||!visible||d.magnitude>range+1.15f)return;
            r.mark=Hero.AimPoint;r.warned=true;r.clock=vossMode==1?1.04f:.82f;
            bool rush=vossMode==2;
            Vector3 at=vossMode==1?e.transform.position:rush?(e.transform.position+Hero.transform.position)*.5f:Hero.transform.position;
            r.flash.position=new Vector3(at.x,.24f,at.z);
            r.flash.rotation=rush&&d.sqrMagnitude>.01f?Quaternion.LookRotation(d):Quaternion.identity;
            r.flash.localScale=rush?new Vector3(2.55f,.06f,d.magnitude+1):new Vector3(2.7f,.055f,2.7f);
            r.armor.position=r.flash.position;r.armor.localScale=new Vector3(5,.07f,5);
            r.armor.gameObject.SetActive(vossMode==1);
            r.flash.gameObject.SetActive(vossMode!=1);
        }
        e.AimGunAt(r.mark);
        if(r.clock>0){e.Move(Vector3.zero,dt);return;}
        if(vossMode==2){
            var travel=Flat(r.mark-e.AimPoint);
            e.Move(Vector3.ClampMagnitude(travel/dt,17),dt);BoundsCheck(e);
            if(Flat(Hero.transform.position-e.transform.position).magnitude<1.45f&&G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero))G.DamagePlayer(27);
            else if(r.clock>-.72f&&travel.magnitude>.55f)return;
        }else if(vossMode==1){
            G.fx.Burst(e.AimPoint,EscapeArt.Gold,12,2.7f);
            if(d.sqrMagnitude<25&&G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero))G.DamagePlayer(24);
        }else{
            G.GunProjectile(e,r.mark,32,17);e.MuzzleTime=.1f;G.fx.Sound(EscapeSound.Shot,e.transform.position,.5f);
        }
        r.flash.gameObject.SetActive(false);r.armor.gameObject.SetActive(false);
        r.warned=false;r.lane*=-1;r.turns++;r.clock=1.3f-phase*.22f;
    }
}
