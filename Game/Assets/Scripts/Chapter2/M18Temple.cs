using UnityEngine;

public sealed partial class EclipseCampaign {
    readonly System.Collections.Generic.List<Renderer> arches=new();
    MaterialPropertyBlock veil;
    static readonly int VeilId=Shader.PropertyToID("_Veil");
    internal void UpdateForeground(Vector3 eye,float delta){
        if(rig==null||arches.Count==0)return;
        var toward=rig.position+Vector3.up-eye;
        var ray=new Ray(eye,toward.normalized);
        veil??=new MaterialPropertyBlock();
        foreach(var arch in arches){
            var box=arch.bounds;
            box.Expand(new Vector3(.6f,2.2f,1.3f));
            bool covers=box.IntersectRay(ray,out float d)&&d<toward.magnitude;
            arch.GetPropertyBlock(veil);
            float prior=veil.GetFloat(VeilId);
            float v=Mathf.MoveTowards(prior,covers?.91f:0,delta*10);
            if(v==prior)continue;
            veil.SetFloat(VeilId,v);arch.SetPropertyBlock(veil);
        }
    }
    partial void Temple(){
        switch(Section){
            case 0:
                Stage("Hall of echoes","Read the chimes. Match three bars, then one, then two.","DESCEND",74);
                Cipher(28,3,1,2);Waves(6);
                used=v=>G.fx.Sound(EscapeSound.Pickup,Hero.AimPoint,.55f);
                for(int i=0;i<2;i++){
                    float z=45+i*14;
                    var post=Group("Rotating trap",0,.72f,z);
                    Part(post,"Stone arm",0,0,0,12,.39f,.51f,0x705135);
                    for(int side=-1;side<=1;side+=2)Part(post,"Tip",side*5.65f,0,0,.88f,.67f,.88f,Gold);
                    animate+=dt=>{
                        post.Rotate(0,dt*88,0);
                        Vector3 local=post.InverseTransformPoint(Hero.transform.position);
                        if(Mathf.Abs(local.x)<6.3f&&Mathf.Abs(local.z)<.68f)Impact(18,"Stay wide of the arms");
                        if(P.z<z&&P.z>z-8)urgent="Use the outer paths";
                    };
                }
                break;
            case 1:
                Stage("Run of stone","Outrun the boulder. Tap Swing at each gold edge.","DIVE",114,Mode.Foot,34);
                var stone=Part(world,"Rolling stone",0,3.4f,-10,13,7,7,0x826649,PrimitiveType.Sphere);
                for(int i=0;i<4;i++){
                    float z=21+i*24;
                    Gap(z,"SWING",i%2==0?-3:3,2.45f);
                    var rope=Group("Vine",i%2==0?-3:3,6,z);
                    Part(rope,"Rope",0,-2.65f,0,.17f,5.3f,.17f,Gold);
                    Part(rope,"Grip",0,-5.25f,0,1.4f,.18f,.18f,Ivory);
                    animate+=dt=>rope.localRotation=Quaternion.Euler(32*Mathf.Sin(clock*2.7f),0,0);
                }
                animate+=dt=>{
                    stone.localPosition+=Vector3.forward*dt*4.85f;
                    stone.Rotate(dt*81,0,0);
                    if(stone.localPosition.z+3>P.z)Loss("The boulder caught up.");
                };
                extraStatus=()=>"LEAD "+Mathf.CeilToInt(P.z-stone.localPosition.z)+" m";
                break;
            case 2:
                Stage("Flooded shrine","Dive through the arches. Take air at each ancient spring.","SURFACE",136,Mode.Dive);
                Task(5,29,"Dive to the first spring","BREATHE",.7f);
                Task(-5,69,"Rise into the air pocket","BREATHE",4.3f);
                Task(4,110,"Retrieve the sun disc","TAKE",1);
                Waves(6,2);
                used=v=>fuel=100;extraStatus=()=>"O2 "+Mathf.CeilToInt(fuel);
                animate=dt=>{fuel-=dt*7;drift=2.7f*Mathf.Sin(clock);if(fuel<=0)Loss("Out of air.");};
                break;
            default:
                Stage("Sun chamber","Break all three seals. Escape the Guardian's gold pulse.","TAKE KEY",98);
                Task(5,30,"Open the sun seal","UNSEAL");Task(-5,61,"Break the moon seal","UNSEAL");Task(4,80,"Break the star seal","UNSEAL");
                Waves(6);squads[1]=new Squad{z=27,count=3};
                Duel("Stone Guardian",3);
                Hazard("repair",-2,68,2,2,Mint);
                break;
        }
        for(int i=0;i<Length;i+=14){
            for(int side=-1;side<=1;side+=2){
                float x=side*9.7f;
                Box("Plinth",x,.28f,i,2,.56f,2,0xba9357);
                Box("Obelisk",x,2.25f,i,1.3f,4,1.3f,0x957248);
                Box("Crown",x,4.35f,i,1.9f,.5f,1.9f,Gold);
                Box("Rune",x,2.62f,i-.68f,.48f,1,.1f,Mint);
            }
            if(Section==2)arches.Add(Box("Lintel",0,5.7f,i,21,.78f,2,0x927749).GetComponent<Renderer>());
        }
    }
}
