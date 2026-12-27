using UnityEngine;

// Use the same movement controller and health bars as the trail patrol.
public sealed class TrailWildlife : MonoBehaviour
{
    EscapeActor body;
    Transform spine;
    readonly Transform[] hips=new Transform[4];
    float stride,attackDelay,warning,charge;
    Vector3 rush;
    bool bear,hit;
    Renderer[] surfaces;
    Material[] original,screened;
    MaterialPropertyBlock veil;
    float fade;
    static readonly int veilId=Shader.PropertyToID("_Veil");

    // The head and shoulders extend beyond the motor capsule. Compare the actual
    // model to the camera/hero segment, without resizing any gameplay colliders.
    void LateUpdate(){
        if(surfaces==null||body==null||spine==null||body.game==null||body.game.player==null||body.game.view==null)return;
        var hero=body.game.player.AimPoint;
        var camera=body.game.view.transform.position;
        var ray=camera-hero;
        var axis=ray.normalized;
        float target=0;
        if((spine.position-hero).sqrMagnitude<25f){
            var sample=spine.position;
            for(int i=0;i<3;i++){
                var offset=sample-hero;
                float depth=Vector3.Dot(offset,axis);
                if(depth>-.15f&&depth<ray.magnitude){
                    float distance=(offset-axis*depth).magnitude;
                    float cover=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.50f,1.18f,distance));
                    target=Mathf.Max(target,.78f*cover);
                }
                sample=spine.TransformPoint(0,i==0?.28f:0,i==0?1.02f:-.55f);
            }
        }
        float next=Mathf.MoveTowards(fade,target,Time.deltaTime*(target>fade?14:6));
        if(fade==next)return;
        bool swap=(fade==0)!=(next==0);
        fade=next;
        veil.SetFloat(veilId,fade);
        for(int i=0;i<surfaces.Length;i++){
            if(swap)surfaces[i].sharedMaterial=fade>0?screened[i]:original[i];
            surfaces[i].SetPropertyBlock(fade>0?veil:null);
        }
    }
    void Start(){
        if(spine==null){enabled=false;return;}
        surfaces=spine.GetComponentsInChildren<Renderer>();
        original=new Material[surfaces.Length];screened=new Material[surfaces.Length];
        veil=new MaterialPropertyBlock();
        for(int i=0;i<surfaces.Length;i++){
            original[i]=surfaces[i].sharedMaterial;
            screened[i]=CoastalMesh.Solid(original[i].color);
        }
    }

    public void Build(EscapeActor actor,bool heavy,Material coat,Material nose,Material cream){
        body=actor;bear=heavy;body.model.gameObject.SetActive(false);
        spine=EscapeArt.Pivot(transform,heavy?"Bear":"Tiger",Vector3.up*.92f);
        var ratio=heavy?1.21f:1f;spine.localScale=Vector3.one*ratio;
        Transform Fur(Transform parent,Vector3 p,Vector3 size,Material mat)=>
            EscapeArt.Part(parent,"Coat",p,size,mat,PrimitiveType.Sphere);
        Fur(spine,Vector3.zero,new Vector3(heavy?1.16f:.88f,heavy?1.13f:.83f,1.94f),coat);
        Fur(spine,new Vector3(0,.16f,.59f),new Vector3(.97f,1,.98f),coat);
        var head=Fur(spine,new Vector3(0,.31f,1.03f),Vector3.one*.86f,coat);
        Fur(head,new Vector3(0,-.12f,.42f),new Vector3(.62f,.45f,.43f),cream);
        Fur(head,new Vector3(0,-.04f,.62f),new Vector3(.23f,.16f,.12f),nose);
        for(int i=-1;i<=1;i+=2){
            Fur(head,new Vector3(.32f*i,.4f,0),Vector3.one*.32f,nose);
            Fur(head,new Vector3(.21f*i,.1f,.428f),Vector3.one*.12f,nose);
        }
        for(int i=0;i<4;i++){
            hips[i]=EscapeArt.Pivot(spine,"Hip",new Vector3((i%2==0?1:-1)*.29f,0,(i<2?1:-1)*.58f));
            Fur(hips[i],Vector3.down*.41f,new Vector3(.32f,.95f,.38f),coat);
            Fur(hips[i],new Vector3(0,-.81f,.07f),new Vector3(.34f,.24f,.49f),nose);
        }
        if(heavy)return;
        if(actor.name=="Snow wolf"){
            spine.localScale=Vector3.one*.82f;
            for(int side=-1;side<=1;side+=2)Fur(head,new Vector3(side*.31f,.51f,0),new Vector3(.2f,.6f,.19f),coat);
            Fur(spine,new Vector3(0,.05f,-1.2f),new Vector3(.36f,.39f,1.3f),coat).localRotation=Quaternion.Euler(-31,0,0);
            return;
        }
        for(int i=-2;i<=2;i++)Fur(spine,new Vector3(0,.083f,i*.29f),new Vector3(.89f-.052f*i*i,.77f,.103f),nose);
        Fur(spine,new Vector3(0,.2f,-1.3f),new Vector3(.15f,.16f,1.1f),coat).localRotation=Quaternion.Euler(23,0,0);
    }

    public void Advance(float dt){
        if(!body.Alive){spine.localRotation=Quaternion.Slerp(spine.localRotation,Quaternion.Euler(0,0,90),dt*8);return;}
        var g=body.game;
        var delta=g.player.transform.position-transform.position;delta.y=0;
        attackDelay-=dt;
        if(warning>0){
            warning-=dt;
            spine.localPosition=Vector3.up*.7f;
            if(warning<=0){charge=bear?.58f:.42f;hit=false;}
            return;
        }
        Vector3 dir=body.ChaseDirection(g.player.transform.position);
        if(charge>0){
            charge-=dt;dir=rush;
            if(!hit&&delta.magnitude<1.95f&&g.ClearSight(body.AimPoint,g.player.AimPoint,body,g.player)){
                hit=true;g.DamagePlayer(bear?28:19,-delta);
            }
            body.Move(dir*(bear?9:13),dt);
        }else if(attackDelay<=0&&delta.magnitude<5&&g.ClearSight(body.AimPoint,g.player.AimPoint,body,g.player)){
            warning=bear?.86f:.63f;attackDelay=2.65f;rush=delta.normalized;
            g.campaign.Tell(bear?"Bear charge  /  Sidestep!":body.name=="Snow wolf"?"Wolf rush  /  Dodge!":"Tiger pounce  /  Dodge!",1.15f);
            g.fx.Sound(EscapeSound.Growl,transform.position,.63f);
        }else body.Move(dir*(bear?4.8f:6.45f)*(attackDelay>.45f?.4f:1),dt);
        if(dir.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),dt*14);
        stride+=dt*body.velocity.magnitude*2.6f;
        spine.localPosition=Vector3.up*((bear?1.11f:.94f)+.065f*Mathf.Abs(Mathf.Sin(stride)));
        for(int i=0;i<4;i++)hips[i].localRotation=Quaternion.Euler(Mathf.Sin(stride)*(i==0||i==3?31:-31),0,0);
    }
}
