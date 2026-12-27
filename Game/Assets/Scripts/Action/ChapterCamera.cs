using UnityEngine;

// All ground views use the same damped rig. Only travel changes focus, never hits or animation bob.
public sealed class ChapterCamera
{
    Vector3 focus,velocity;
    float span,trainBlend;
    int lastMission,lastLeg;
    bool valid;
    public void Follow(DhakaMissionOne chapter,float dt,bool snap){
        var g=chapter.game;
        var cam=g.view;
        var player=g.player;
        Vector3 p=player.transform.position;
        int n=chapter.CurrentMission,leg=chapter.Second?chapter.eclipse.Section:chapter.Inland?chapter.journey.Leg:0;
        bool vehicle=chapter.Inland&&chapter.journey.Driving;
        bool raft=vehicle&&n==3;
        bool train=n==6;
        bool mountain=n==5;
        float steer=vehicle?.53f:mountain?.68f:train?.48f:1;
        bool riding=chapter.Second&&chapter.eclipse.Riding;
        bool high=chapter.Second&&chapter.eclipse.Vertical;
        bool street=n is 1 or 3 or 4;
        float aimYaw=n==2?10:0;
        float normal=n switch {
            1=>35, 2=>40, 3 when raft=>18, 3 or 4=>35, 5=>40, 6=>39,
            7=>vehicle?32:35, 8=>36, 9=>leg==1?40:35, 10=>33,
            11=>riding?33:35, 12=>riding?32:37, 14=>riding?32:36,
            15=>riding?33:37, 16=>37, 17=>high?32:36, 18=>high?34:36,
            19=>leg==2?35:38, 20=>riding?33:36, _=>36
        };
        float targetSpan=chapter.Zoom*(vehicle?1.16f:train?.72f:mountain?.88f:n==2?.742f:.765f);
        targetSpan*=Mathf.Max(1,1.72f/Mathf.Max(1.25f,cam.aspect));
        if(vehicle)targetSpan=Mathf.Max(9.65f,targetSpan);
        // Ease the cinematic lens and anchor together before applying follow damping.
        if(!train||snap||lastLeg!=leg)trainBlend=0;
        if(train)trainBlend=Mathf.MoveTowards(trainBlend,chapter.journey.TrainFinishing?1:0,dt/.74f);
        float pullback=Mathf.SmoothStep(0,1,trainBlend);
        if(train)targetSpan=Mathf.Lerp(targetSpan,Mathf.Max(targetSpan,11.6f),pullback);
        float advance=train?Mathf.Lerp(3.55f,chapter.journey.TrainLookAhead,pullback):vehicle?(raft?6.9f:7.35f):mountain?3.75f:2.65f;
        float anchorX=chapter.Inland?Mathf.Lerp(InlandJourney.Origin.x,p.x,steer):p.x;
        if(street){
            targetSpan=chapter.Zoom*(raft?.79f:.69f)*Mathf.Max(1,1.72f/Mathf.Max(1.25f,cam.aspect));
            advance=(raft?4.25f:1.75f)*Mathf.Lerp(.84f,1,Mathf.InverseLerp(6.5f,8.5f,chapter.Zoom));
        }
        // Leave authored vehicle, train, climbing and elevated traversal views intact.
        if(!street&&!vehicle&&!riding&&!train&&!high&&!mountain){
            targetSpan*=1.10f;
            advance=1.8f;
        }
        if(n==14&&riding)advance=4.55f;
        if(high)targetSpan=Mathf.Max(targetSpan,7.15f);
        Vector3 anchor=new Vector3(anchorX,high?2.52f:.98f,p.z+advance);
        snap|=!valid||lastMission!=n||lastLeg!=leg||(focus-anchor).sqrMagnitude>18*18;
        valid=true;lastMission=n;lastLeg=leg;
        dt=Mathf.Clamp(dt,0,.0667f);
        if(snap){
            velocity=Vector3.zero;focus=anchor;span=targetSpan;
        }else{
            focus=Vector3.SmoothDamp(focus,anchor,ref velocity,vehicle?.115f:.13f,Mathf.Infinity,dt);
            span=Mathf.Lerp(span,targetSpan,1-Mathf.Exp(-dt*8));
        }
        // Limit lag on abrupt reversals without changing camera height or pitch.
        if(street)focus.z=Mathf.Min(focus.z,p.z+advance+Mathf.Min(.84f,span*.17f));
        float field=street?49:n==2?44:vehicle?46:39;
        float range=span/Mathf.Tan(field*.5f*Mathf.Deg2Rad);
        // Keep a constant horizon and height during play. Scenery uses the
        // existing depth silhouette instead of pitching the view up and down.
        var rotation=Quaternion.Euler(normal,aimYaw,0);
        if(n==1||snap){
            Vector3 center=player.AimPoint;
            Shader.SetGlobalVector("_IslandSight",new Vector4(center.x,center.y,center.z,n==1?1:0));
        }
        cam.orthographic=false;
        cam.fieldOfView=field;
        cam.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*range,rotation);
    }
}
