using UnityEngine;

public sealed partial class EclipseCampaign {
    partial void Volcano(){
        switch(Section){
            case 0:
                Stage("Molten causeway","The stone islands sink after landing. Move off the red stone fast.","CLIMB",105);
                Waves(9);
                for(int i=0;i<3;i++){
                    float z=28+29*i;
                    Gap(z,"LEAP",0,2.32f);
                    var island=Box("Basalt",0,.082f,z+4.7f,18,.12f,4.8f,0x644d5a);
                    var seam=Group("Fracture",0,.168f,z+4.7f);
                    var cracks=new CoastalMesh(seam);
                    for(int k=-8;k<=8;k++){
                        float tilt=(k&1)==0?.67f:-.67f;
                        cracks.Beam(new(k-.51f,0,tilt),new(k+.51f,0,-tilt),.052f,0x48283c);
                        if(k%3==0)cracks.Beam(new(k,0,0),new(k+.34f,0,2.01f),.038f,0xff692d);
                    }
                    cracks.Finish();seam.gameObject.SetActive(false);
                    float life=3.7f;
                    animate+=dt=>{
                        if(P.z<=z+2.32f||P.z>z+7.1f)return;
                        life-=dt;
                        island.GetComponent<Renderer>().sharedMaterial=Mat(life>1.6f?Gold:Red);
                        float t=1-Mathf.Clamp01(life/3.7f);
                        seam.gameObject.SetActive(true);seam.localScale=new Vector3(1,1,.22f+t*.91f);
                        var at=island.localPosition;
                        at.y=.082f-t*.072f;island.localPosition=at;
                        seam.localPosition=at+Vector3.up*.086f;
                        island.localRotation=Quaternion.Euler(0,0,Mathf.Sin(clock*15)*t*.274f);
                        seam.localRotation=island.localRotation;
                        urgent="Stone sinking  /  "+Mathf.CeilToInt(Mathf.Max(0,life))+"s";
                        if(life<=0){island.gameObject.SetActive(false);seam.gameObject.SetActive(false);Fall("The stone sank.");}
                    };
                }
                break;
            case 1:
                Stage("Ashfall","Dodge the orange marks. Restore the cable line before the vent blows.","BOARD",113,Mode.Foot,92);
                Task(5,29,"Open cooling valve","VENT");Task(-5,68,"Start the cable car","POWER");
                Waves(12);Ashfall(4.3f);break;
            case 2:
                Stage("Over the caldera","Slide the gondola sideways. Brake to avoid falling rock.","DISEMBARK",219,Mode.Cable,78);
                for(int i=-1;i<=1;i++)Box("Cable",i*6,4,Length*.5f,.1f,.1f,Length+13,Ink);
                var rail=Box("Cross rail",0,4,0,21,.17f,.19f,Gold);
                animate=dt=>rail.localPosition=new Vector3(0,4,P.z);
                Box("Lava",0,.018f,110,22,.02f,242,0xee6632);
                Waves(9);Ashfall(3.3f);
                Hazard("repair",0,109,5,2,Mint);Hazard("repair",0,196,5,2,Mint);
                break;
            default:
                Stage("Inferno","Release both locks. Stay on the stone as the lava closes in.","LEAVE",102,Mode.Foot,106);
                Waves(6);squads[1]=new Squad{z=27,count=3};
                Task(-4,32,"Disable the west lock","OPEN");Task(4,64,"Disable the east lock","OPEN");
                Duel("Inferno",2);
                var left=Box("West flow",-18,.09f,53,18,.13f,111,0xff6931);
                var right=Box("East flow",18,.09f,53,18,.13f,111,0xff6931);
                animate=dt=>{
                    if(Chief==null)return;
                    if(!Chief.Alive){
                        if(left.gameObject.activeSelf){
                            left.gameObject.SetActive(false);right.gameObject.SetActive(false);
                            foreach(Transform part in world)if(part.name=="Lava flow"||part.name=="Vent")part.GetComponent<Renderer>().sharedMaterial=Mat(0x564651);
                            G.fx.Burst(Hero.AimPoint,Mat(Ivory),9,1.2f);
                            c.Tell("Lava cooled  /  Reach the exit",2.3f);
                        }
                        return;
                    }
                    float safe=3.7f+5.3f*Chief.health/Chief.MaxHealth;
                    left.localPosition=new Vector3(-safe-9,.09f,53);
                    right.localPosition=new Vector3(safe+9,.09f,53);
                    if(Mathf.Abs(P.x)>safe){c.Run.challengeFailed=true;Impact(16,"Leave the lava");}
                };
                Ashfall(6);break;
        }
        for(int i=0;i<Length;i+=11)for(int s=-1;s<=1;s+=2){
            Box("Lava flow",s*10,.05f,i,1.5f,.1f,11,0xff5827);
            Part(world,"Vent",s*10.3f,.55f,i,1.32f,1.3f,1.83f,Gold,PrimitiveType.Sphere);
        }
    }
    void Ashfall(float interval){
        var mark=Box("Impact",0,.16f,0,4.8f,.07f,4.8f,Gold);
        var rock=Part(world,"Cinder",0,9,0,2.3f,2.8f,2.5f,0x814138,PrimitiveType.Sphere);
        rock.gameObject.SetActive(false);mark.gameObject.SetActive(false);
        float timer=2.1f;
        animate+=dt=>{
            timer-=dt;
            if(timer>1.45f)return;
            if(!mark.gameObject.activeSelf){
                mark.gameObject.SetActive(true);rock.gameObject.SetActive(true);
                mark.localPosition=new Vector3(P.x,.16f,P.z+(Riding?9:1.25f));
            }
            rock.localPosition=mark.localPosition+Vector3.up*timer*6;
            rock.Rotate(dt*180,dt*110,0);
            if(timer>0)return;
            if(Near(mark.position,2.45f))Impact(23,"Avoid the orange impact");
            G.fx.Burst(mark.position,EscapeArt.Gold,14,2.4f);
            mark.gameObject.SetActive(false);rock.gameObject.SetActive(false);timer=interval;
        };
    }
}
