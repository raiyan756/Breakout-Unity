using UnityEngine;

// Kenney CC0 skinned characters, using authored locomotion and weapon hand constraints.
public sealed class KenneyActorVisual : MonoBehaviour
{
    public EscapeActor Actor;
    private TrailOutfit outfit;
    private Animation animationPlayer;
    private Transform leftArm,leftElbow,leftHand,rightArm,rightElbow,rightHand;
    private SkinnedMeshRenderer coverSilhouette;
    private string state="";
    private AnimationState run,walk,idle,punch,death;
    private float direction=1;
    public static KenneyActorVisual Create(EscapeActor actor,out Transform model,out Transform gun)
    {
        model=gun=null;
        var prefab=Resources.Load<GameObject>("Characters/"+(actor.enemy?"Enemy":"Player"));
        if(prefab==null)return null;
        model=Instantiate(prefab,actor.transform,false).transform;
        gun=EscapeArt.Gun(model,new Vector3(.10f,1.25f,.10f));
        gun.localScale=Vector3.one*.78f;
        var visual=model.gameObject.AddComponent<KenneyActorVisual>();visual.Actor=actor;
        visual.animationPlayer=model.GetComponentInChildren<Animation>();
        // AnimationState settings are runtime state; explicitly loop locomotion on every
        // spawned rig so a completed clip cannot leave a moving character in a frozen pose.
        if(visual.animationPlayer!=null)foreach(AnimationState clip in visual.animationPlayer)
            clip.wrapMode=clip.name=="death"?WrapMode.ClampForever:clip.name=="punch"?WrapMode.Once:WrapMode.Loop;
        foreach(var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())if(renderer.name=="Player behind cover"){visual.coverSilhouette=renderer;renderer.enabled=false;}
        foreach(var bone in model.GetComponentsInChildren<Transform>())switch(bone.name){
            case "LeftArm":visual.leftArm=bone;break;case "LeftForeArm":visual.leftElbow=bone;break;case "LeftHand":visual.leftHand=bone;break;
            case "RightArm":visual.rightArm=bone;break;case "RightForeArm":visual.rightElbow=bone;break;case "RightHand":visual.rightHand=bone;break;
        }
        if(visual.animationPlayer!=null){
            visual.walk=visual.animationPlayer["walk"];visual.run=visual.animationPlayer["run"];
            visual.idle=visual.animationPlayer["idle"];visual.punch=visual.animationPlayer["punch"];
            visual.death=visual.animationPlayer["death"];
        }
        visual.outfit=new TrailOutfit(actor,model,visual.animationPlayer);
        return visual;
    }
    public void Tick(float dt)
    {
        if(animationPlayer==null)return;
        float speed=new Vector2(Actor.velocity.x,Actor.velocity.z).magnitude;
        string next=!Actor.Alive?"death":!Actor.gun.gameObject.activeSelf&&Actor.attackPose>0?"punch":speed>(state=="run"?2.72f:3.3f)?"run":speed>(state=="idle"?.2f:.085f)?"walk":"idle";
        if(next!=state){
            var old=state=="walk"?walk:state=="run"?run:null;
            var current=next=="walk"?walk:next=="run"?run:null;
            if(current!=null&&old!=null)current.normalizedTime=Mathf.Repeat(old.normalizedTime,1);
            animationPlayer.CrossFade(next,next=="death"?.12f:.083f);state=next;
        }
        UpdatePlayback();
        Actor.model.localRotation=Quaternion.identity;
        Actor.model.localPosition=Vector3.down*(Actor.BaseOffset+(Actor.dodgePose>0?.22f:0));
    }
    private void LateUpdate()
    {
        if(Actor!=null&&animationPlayer!=null){UpdatePlayback();outfit?.Pose(Mathf.Min(Time.deltaTime,.05f),direction);}
        // Activate the depth silhouette only for real scenery between camera and torso.
        // Keeping it on in open space tints self-occluded skin triangles on mobile GPUs.
        if(coverSilhouette!=null){bool covered=Actor!=null&&Actor.Alive&&Actor.game.view!=null&&(BreakoutOccluder.BlocksView(Actor.game.view.transform.position,Actor.AimPoint)||
            Physics.Linecast(Actor.game.view.transform.position,Actor.AimPoint,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<EscapeActor>()!=Actor);coverSilhouette.enabled=covered;}
        if(Actor==null||!Actor.Alive||!Actor.gun.gameObject.activeSelf)return;
        Actor.AlignShotPose();
        var gun=Actor.gun;
        SolveArm(rightArm,rightElbow,rightHand,gun.TransformPoint(new Vector3(0,-.20f,-.15f)),transform.TransformPoint(new Vector3(.7f,.95f,0)));
        SolveArm(leftArm,leftElbow,leftHand,gun.TransformPoint(new Vector3(0,Actor.reloadPose>0?-.25f:-.05f,Actor.reloadPose>0?.12f:.32f)),transform.TransformPoint(new Vector3(-.65f,.95f,.2f)));
    }
    public void ReachForLedge(float amount){
        if(leftArm==null||rightArm==null)return;
        var rotation=Quaternion.AngleAxis(-136*amount,transform.right);
        leftArm.rotation=rotation*leftArm.rotation;
        rightArm.rotation=rotation*rightArm.rotation;
    }
    private void UpdatePlayback()
    {
        float speed=new Vector2(Actor.velocity.x,Actor.velocity.z).magnitude;
        float forward=Vector3.Dot(Actor.transform.forward,Actor.velocity);
        if(speed<.12f||forward>speed*.16f)direction=1;
        else if(forward<-speed*.16f)direction=-1;
        float live=Actor.game.Active?1:0;
        // The clips cover one full stride. Advance by actual controller distance.
        if(run!=null)run.speed=live*direction*Mathf.Clamp(speed*run.length/3f,.05f,2.65f);
        if(walk!=null)walk.speed=live*direction*Mathf.Clamp(speed*walk.length/1.92f,.05f,2);
        if(idle!=null)idle.speed=live;
        if(punch!=null)punch.speed=live;
        if(death!=null)death.speed=live;
    }
    private static void SolveArm(Transform upper,Transform elbow,Transform hand,Vector3 target,Vector3 pole)
    {
        if(upper==null||elbow==null||hand==null)return;
        float a=Vector3.Distance(upper.position,elbow.position),b=Vector3.Distance(elbow.position,hand.position);
        var axis=target-upper.position;if(axis.sqrMagnitude<.0001f)return;
        float d=Mathf.Clamp(axis.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);axis.Normalize();
        var bend=Vector3.ProjectOnPlane(pole-upper.position,axis).normalized;
        float along=(a*a-b*b+d*d)/(2*d);var joint=upper.position+axis*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
        upper.rotation=Quaternion.FromToRotation(elbow.position-upper.position,joint-upper.position)*upper.rotation;
        elbow.rotation=Quaternion.FromToRotation(hand.position-elbow.position,target-elbow.position)*elbow.rotation;
    }
}
