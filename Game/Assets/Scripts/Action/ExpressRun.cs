using UnityEngine;

public sealed partial class InlandJourney
{
    private int trainStep,signalsPassed;
    private float finishRide,signalZ,trainVelocity,evacuation,trainDistance;
    private bool signalActive,signalHit;
    private EscapeActor courier;
    private Transform passToken,gantry,rearCars,brakeArm,otherTrain;
    private readonly Transform[] passengers=new Transform[3],lamps=new Transform[3],needles=new Transform[2];
    private readonly Vector3[] seats=new Vector3[3];
    public bool TrainFinishing=>finishRide>0;
    public float TrainLookAhead=>!TrainFinishing?3.55f:Leg==2?-4.8f:6.2f;
    private float stopDistance;
    private Transform bridgeEnd;
    private int TaskCount=>Leg==0?1:Leg==1?3:Leg==2?2:0;
    private bool TaskPending=>trainStep<TaskCount;
    private bool HasPassDrop=>courier!=null&&!courier.Alive&&trainStep==0;
    private float Gauge=>Mathf.Sin(time*2.56f+trainStep*1.57f);
    private bool Green=>Mathf.Abs(Gauge)<=.47f;
    private int SignalCount=>Leg==0?3:Leg==1?2:Leg==2?2:1;
    private float TriggerZ=>Leg==0?7+signalsPassed*16:Leg==1?6+signalsPassed*29:Leg==2?8+signalsPassed*20:16;
    private bool SignalDue=>signalsPassed<SignalCount&&!signalActive&&P.z>=TriggerZ&&P.z<=TriggerZ+7;
    private bool SignalWarning=>duck<=0&&(SignalDue||signalActive&&signalZ>=P.z-.45f);
    private Vector3 Hinge(int i)=>Leg==1?Point(i==1?1.94f:-1.94f,17+i*13):Point(i==0?-1.9f:1.9f,20+i*24);
    private Vector3 ExpressTarget()
    {
        if(finishRide>0)return Goal;
        if(TaskPending){
            if(Leg!=0)return Hinge(trainStep);
            if(courier==null)return Point(0,15);
            if(courier.Alive)return courier.AimPoint;
            return PassLocation();
        }
        var enemy=Nearest();
        if(enemy!=null&&(CloseOut||enemy==Boss))return enemy.AimPoint;
        return Goal;
    }
    private Vector3 PassLocation(){
        var at=courier.transform.position-Origin;
        return Point(Mathf.Clamp(at.x,-2.45f,2.45f),Mathf.Clamp(at.z,2,Plan.Length-2));
    }
    private string ExpressObjective()
    {
        if(finishRide>0)return Leg==2?"Rear cars released":"Stopping the express";
        if(SignalWarning)return "Duck under the signal";
        if(TaskPending){
            if(Leg==0)return HasPassDrop?"Pick up the keycard":"Find the key carrier";
            if(Leg==1)return "Passengers safe   "+trainStep+" / 3";
            if(Near(Hinge(trainStep),2.15f))return Green?"Release now":"Wait for green";
            return "Release locks   "+trainStep+" / 2";
        }
        if(Boss!=null&&Boss.Alive)return conductorRest>0?"Conductor exposed":bossWarning!=null&&bossWarning.gameObject.activeSelf?
            (slam?"Leave the ring":"Dodge the charge"):"Defeat the Conductor";
        if(CloseOut&&Nearest()!=null)return "Clear the patrol";
        if(Timed&&Boss!=null)return "Pull the emergency brake";
        return Plan.Task;
    }
    private string ExpressAction()
    {
        if(finishRide>0)return "";
        if(SignalWarning)return "DUCK";
        if(TaskPending){
            if(Leg==0)return HasPassDrop&&Near(PassLocation(),2.4f)?"TAKE":"";
            if(!Near(Hinge(trainStep),2.15f))return "";
            return Leg==1?"GUIDE":"RELEASE";
        }
        return Near(Goal)&&!Crowded?Plan.Use:"";
    }
    private void ResetExpress()
    {
        railBed=null;bridgeEnd=null;stopDistance=0;
        trainStep=signalsPassed=0;signalZ=finishRide=evacuation=trainDistance=conductorRest=0;
        signalActive=signalHit=slam=false;trainVelocity=19;
        courier=null;passToken=gantry=rearCars=brakeArm=otherTrain=null;
        System.Array.Clear(passengers,0,passengers.Length);
        System.Array.Clear(lamps,0,lamps.Length);
        System.Array.Clear(needles,0,needles.Length);
    }
    private void ExpressUse(string use)
    {
        if(use=="DUCK"){duck=2.08f;Hero.dodgePose=.32f;return;}
        if(TaskPending){
            if(Leg==0){
                passToken.gameObject.SetActive(false);
                c.Tell("Keycard found. Reach the blue hatch.",1.75f);
            }else{
                if(Leg==2&&!Green){c.Tell("Tap RELEASE when the needle is in green.",1.3f);return;}
                lamps[trainStep].GetComponent<Renderer>().sharedMaterial=Paint(0x31f7a2);
                if(Leg==1)evacuation=.8f;
                else needles[trainStep].gameObject.SetActive(false);
            }
            trainStep++;
            G.fx.Sound(EscapeSound.Pickup,Hero.AimPoint,.58f);
            if(!TaskPending&&Leg==1)c.Tell("Everyone is aboard. Seal the coach.",2);
            if(!TaskPending&&Leg==2)c.Tell("Both locks free. Reach the coupler.",2);
            return;
        }
        if(Leg<2){Next();return;}
        finishRide=Leg==2?1.6f:2.4f;
        // Controls are locked during this short transition. Clear any
        // remaining projectiles from the completed fight before moving cars.
        foreach(var effect in FindObjectsByType<EscapeProjectile>()){
            if(effect.game!=G||effect.airborne)continue;
            effect.gameObject.SetActive(false);effect.Despawn();
        }
        if(Leg==2){
            foreach(var item in G.loot)if(item!=null&&item.transform.position.z<50.5f)item.transform.SetParent(rearCars,true);
            foreach(var e in G.enemies)if(!e.Alive&&e.transform.position.z<50.5f)e.transform.SetParent(rearCars,true);
        }else stopDistance=BridgeDistance;
        c.Controls.ClearInput();G.fx.Sound(EscapeSound.Whoosh,Goal,.65f);
    }
    private void FinishExpress(float dt)
    {
        finishRide=Mathf.Max(0,finishRide-dt);
        float t=1-finishRide/(Leg==2?1.6f:2.4f);
        if(Leg==2)rearCars.localPosition=Vector3.back*(12*t*t);
        else{
            trainVelocity=19*(1-Mathf.SmoothStep(0,1,t));
            brakeArm.localRotation=Quaternion.Euler(Mathf.Lerp(32,-48,Mathf.Min(1,t*3)),0,0);
        }
        time+=dt;AnimateWorld(dt);
        if(finishRide==0)Next();
    }
    private void SignalCrossing(float dt,float previousZ)
    {
        if(signalsPassed>=SignalCount&&!signalActive)return;
        if(!signalActive&&P.z>=TriggerZ+7){signalsPassed++;return;}
        if(SignalDue){
            // Start ahead of the runner, including when entering after a dodge.
            signalZ=P.z+23;signalHit=false;signalActive=true;
            gantry.gameObject.SetActive(true);
            G.fx.Sound(EscapeSound.Alarm,Hero.transform.position,.24f);
        }
        if(!signalActive)return;
        float before=signalZ;
        signalZ-=trainVelocity*dt;
        gantry.localPosition=Vector3.forward*signalZ;
        if(!signalHit&&before>=previousZ-.48f&&signalZ<=P.z+.48f){
            signalHit=true;
            if(duck<=0){c.Run.challengeFailed=true;Impact(22,"Duck when the amber lights flash");}
        }
        if(signalZ<P.z-3){
            signalsPassed++;signalActive=false;
            gantry.gameObject.SetActive(false);
        }
    }
    private float BridgeDistance=>Plan.Length+6+Mathf.Min(24,limit*19);
    private void AnimateExpress(float dt)
    {
        trainDistance+=trainVelocity*dt;
        if(railBed!=null)railBed.SetFloat("_Travel",trainDistance);
        if(bridgeEnd!=null){
            float z=TrainFinishing?Mathf.Lerp(stopDistance,Mathf.Min(stopDistance,Plan.Length+10),1-Mathf.Pow(finishRide/2.4f,2)):BridgeDistance;
            bridgeEnd.localPosition=Vector3.forward*z;
            if(railBed!=null)railBed.SetFloat("_Break",z);
        }
        if(otherTrain!=null)otherTrain.localPosition=new Vector3(10,0,Plan.Length+38-Mathf.Repeat(trainDistance*1.83f+Leg*26,Plan.Length+100));
        if(Leg==0&&courier!=null&&trainStep==0){
            passToken.gameObject.SetActive(true);
            passToken.position=courier.Alive?courier.AimPoint+Vector3.up*1.72f:PassLocation()+Vector3.up*(.14f*Mathf.Sin(4*time));
            passToken.localRotation=Quaternion.Euler(39,Mathf.Sin(time*2)*19,-12);
        }
        if(Leg==1&&evacuation>0){
            int i=trainStep-1;
            evacuation=Mathf.Max(0,evacuation-dt);
            var p=passengers[i];float t=1-evacuation/.8f;
            p.localPosition=seats[i]+Vector3.down*(2.9f*t*t)+Vector3.back*t*.3f;
            if(evacuation==0)p.gameObject.SetActive(false);
        }
        if(Leg==2&&TaskPending){
            var n=needles[trainStep];
            n.localPosition=new Vector3(Gauge*1.25f,.24f,0);
            lamps[trainStep].GetComponent<Renderer>().sharedMaterial=Green?Paint(0x39fa99):Paint(0xffa82e);
        }
    }
}
