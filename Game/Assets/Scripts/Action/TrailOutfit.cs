using UnityEngine;

// Accessories follow the animated skeleton in model space. No gameplay colliders.
public sealed class TrailOutfit
{
    readonly EscapeActor actor;
    readonly Transform spine,chest,head,pack,collar,contact,thigh,otherThigh,knee;
    readonly Animation animationPlayer;
    bool traveller; Vector3 headSize;float lean,legAngle,hipYaw;
    float stride;
    float landing;
    bool airborne;
    public TrailOutfit(EscapeActor a,Transform root,Animation clips){
        actor=a;animationPlayer=clips;
        foreach(var bone in root.GetComponentsInChildren<Transform>()){
            switch(bone.name){
                case "Spine":spine=bone;break;
                case "Chest":chest=bone;break;
                case "Head":head=bone;break;
                case "LeftUpLeg":thigh=bone;break;
                case "RightUpLeg":otherThigh=bone;break;
                case "LeftLeg":knee=bone;break;
            }
        }
        if(chest==null||head==null)return;
        var enemy=a.enemy;
        int zone=a.game.campaign!=null&&a.game.campaign.State!=null?a.game.campaign.CurrentMission:1;
        int tone=enemy?zone switch{2 or 3=>0x384e70,4=>0x47573e,5=>0x48648a,6 or 9=>0x534164,7=>0x885337,8=>0x236076,_=>0x374459}:0x11656b;
        int bright=enemy?(a.shooter?0xff6039:0xffb347):0x43ffe2;
        pack=EscapeArt.Pivot(root,enemy?"Patrol vest":"Trail pack",Vector3.zero);
        collar=EscapeArt.Pivot(root,"Team collar",Vector3.zero);
        Part(pack,"Vest",0,.094f,0,.44f,.42f,.332f,tone,PrimitiveType.Capsule);
        Part(pack,"Back panel",0,.09f,-.184f,.36f,.405f,.145f,tone);
        Part(pack,"Top flap",0,.218f,-.257f,.368f,.114f,.058f,0x24394d);
        Part(pack,"Team band",0,.157f,-.27f,.345f,.043f,.048f,bright);
        Part(pack,"Side pocket",0,-.021f,-.265f,.28f,.138f,.066f,enemy?0x884540:0xba7437);
        for(int side=-1;side<=1;side+=2){
            Part(pack,"Shoulder strap",.139f*side,.18f,.07f,.07f,.29f,.241f,0x233943);
            Part(pack,"Buckle",.14f*side,.16f,.194f,.063f,.064f,.021f,bright);
        }
        Part(collar,"Scarf",0,-.104f,0,.438f,.136f,.454f,enemy?0xe45232:0xe6a53d,PrimitiveType.Sphere);
        traveller=!enemy;
        if(traveller){
            headSize=head.localScale;
            Part(collar,"Wavy hair",0,.213f,-.168f,.505f,.49f,.538f,0x44231c,PrimitiveType.Sphere);
            var hair=new CoastalMesh(collar,20);
            for(int i=-2;i<=2;i++){
                float x=i*.081f;
                hair.Beam(new(x,.299f,-.361f+.024f*i*i),new(x*.92f-.034f,.086f+.023f*(i%2),-.365f+.027f*i*i),.083f,i%2==0?0x4f261e:0x3d201a,"paint",7,.12f);
                hair.Beam(new(x,.349f,-.116f),new(x-.124f,.509f-.018f*i*i,.087f),.092f,i%2==0?0x54271c:0x68351f,"paint",7,.12f);
            }
            hair.Finish();
            var b=new CoastalMesh(pack);
            b.Box("paint",new(0,.066f,-.262f),new(.365f,.438f,.161f),0x965029);
            b.Box("paint",new(0,.195f,-.351f),new(.372f,.121f,.042f),0xce8544,10);
            b.Box("paint",new(0,-.052f,-.35f),new(.295f,.155f,.069f),0xb76732);
            for(int s=-1;s<=1;s+=2){
                b.Box("paint",new(.12f*s,.095f,-.38f),new(.038f,.301f,.022f),0x593121);
                b.Box("paint",new(.12f*s,.11f,-.398f),new(.051f,.057f,.009f),0xffc378);
                b.Box("paint",new(.184f*s,.037f,-.234f),new(.073f,.174f,.152f),0x724125);
                b.Box("paint",new(.179f*s,.117f,-.226f),new(.086f,.056f,.179f),0xcb883d);
            }
            b.Finish();
            Part(collar,"Silk",0,-.115f,0,.535f,.162f,.52f,0xff5217,PrimitiveType.Sphere);
            Part(collar,"Knot",-.193f,-.121f,-.151f,.153f,.132f,.16f,0xc7340e,PrimitiveType.Sphere);
            Part(collar,"Scarf tail",-.25f,-.209f,-.251f,.083f,.28f,.065f,0xf65618).localRotation=Quaternion.Euler(29,0,-21);
        }
        if(enemy){
            // Faction patches stay legible from the pursuit view.
            for(int side=-1;side<=1;side+=2)
                Part(pack,"Patrol trim",side*.181f,.089f,-.195f,.044f,.32f,.093f,bright);
            Part(collar,"Patrol cap",0,.365f,.005f,.638f,.296f,.672f,tone,PrimitiveType.Sphere);
            Part(collar,"Visor",0,.324f,.246f,.505f,.043f,.368f,tone);
            Part(collar,"Badge",0,.386f,.319f,.131f,.075f,.028f,bright);
        }
        contact=WorldModels.Contact(root,new Vector3(.045f,.079f,-.04f),1.55f,1.22f);
    }
    static Transform Part(Transform t,string name,float x,float y,float z,float w,float h,float d,int color,PrimitiveType type=PrimitiveType.Cube){
        return EscapeArt.Part(t,name,new Vector3(x,y,z),new Vector3(w,h,d),WorldModels.Paint(color),type);
    }
    public void Pose(float dt,float direction){
        if(pack==null||actor==null)return;
        var model=actor.model;
        var mission=actor.game.campaign;
        var route=mission!=null&&mission.Inland&&!actor.enemy?mission.journey:null;
        float reach=route!=null?route.Reach:0;
        float lift=route!=null?route.JumpPose+reach:mission!=null&&!actor.enemy?mission.VaultLift:0;
        bool riding=route!=null&&route.RidingLine;
        bool inAir=lift>0||riding;
        if(airborne&&!inAir)landing=.16f;
        airborne=inAir;
        if(actor.Alive&&actor.game.Active&&animationPlayer!=null){
            float impact=Mathf.Sin(Mathf.Clamp01(actor.hitPose/.30f)*Mathf.PI);
            float weight=Mathf.Sin(Mathf.PI*landing/.16f);
            Vector3 local=actor.transform.InverseTransformDirection(actor.velocity);
            float speed=new Vector2(local.x,local.z).magnitude;
            float turn=Mathf.Clamp(-local.x*1.12f,-9,9);
            lean=Mathf.Lerp(lean,turn,1-Mathf.Exp(-dt*12));
            landing=Mathf.Max(0,landing-dt);
            // Share strafing between the hips and the legs. Counter-rotate the upper body
            // after sampling the authored run, keeping both hands on the same aim line.
            float strideYaw=speed>.17f?Mathf.Atan2(direction*local.x,Mathf.Max(0,direction*local.z))*Mathf.Rad2Deg:0;
            float twist=!actor.enemy&&actor.HasShotPose&&!inAir&&spine!=null?Mathf.Clamp(strideYaw,-44,44):0;
            hipYaw=Mathf.Lerp(hipYaw,twist,1-Mathf.Exp(-dt*22));
            if(!actor.enemy)impact*=.32f;
            model.localRotation=Quaternion.Euler(7*lift-5*impact+weight*7+(riding?-12:0),hipYaw,lean+impact*5);
            if(spine!=null&&Mathf.Abs(hipYaw)>.01f)spine.rotation=Quaternion.AngleAxis(-hipYaw,model.up)*spine.rotation;
            model.localPosition=Vector3.down*(actor.BaseOffset+.105f*weight+(actor.dodgePose>0&&!inAir?.18f:0));
            // Animation rewrites the limb pose each frame. Apply lift after that sample.
            if(reach>0){
                var arms=actor.characterVisual;
                if(arms!=null)arms.ReachForLedge(reach);
            }
            if(inAir&&thigh!=null&&otherThigh!=null&&knee!=null){
                Vector3 right=model.right;
                thigh.rotation=Quaternion.AngleAxis(riding?-43:-54*lift,right)*thigh.rotation;
                otherThigh.rotation=Quaternion.AngleAxis(riding?-30:13*lift,right)*otherThigh.rotation;
                knee.rotation=Quaternion.AngleAxis(riding?28:57*lift,right)*knee.rotation;
            }
            if(!inAir&&thigh!=null&&otherThigh!=null&&dt>0){
                float angle=strideYaw-hipYaw;
                legAngle=Mathf.Lerp(legAngle,Mathf.Clamp(angle,-74,74),1-Mathf.Exp(-dt*15));
                var turnLegs=Quaternion.AngleAxis(legAngle,model.up);
                thigh.rotation=turnLegs*thigh.rotation;otherThigh.rotation=turnLegs*otherThigh.rotation;
            }
            if(!actor.enemy&&!inAir&&speed>.5f&&dt>0){
                stride+=Mathf.Min(speed*dt,.6f);
                if(stride>1.58f){
                    stride=0;
                    if(mission!=null&&mission.Inland&&mission.CurrentMission is 4 or 5 or 7)
                        actor.game.fx.Burst(model.position+Vector3.up*.09f,WorldModels.Paint(mission.CurrentMission==5?0xe1f5f8:0xd9ac72),2,.39f);
                }
            }
        }
        if(traveller)head.localScale=headSize*.77f;
        pack.localPosition=model.InverseTransformPoint(chest.position);
        collar.localPosition=model.InverseTransformPoint(head.position);
        var up=(collar.localPosition-pack.localPosition).normalized;
        var rot=up.sqrMagnitude>.5f?Quaternion.FromToRotation(Vector3.up,up):Quaternion.identity;
        pack.localRotation=collar.localRotation=rot;
        if(contact!=null){
            contact.gameObject.SetActive(actor.Alive&&!inAir);
            contact.rotation=Quaternion.Euler(90,0,0);
            contact.position=actor.transform.position+Vector3.up*(.087f-actor.BaseOffset);
        }
    }
}
