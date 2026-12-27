using UnityEngine;
public sealed partial class EclipseCampaign {
    partial void Frost(){
        if(Section<2){
            Stage(Section==0?"Whitewood":"Glacier lake",Section==0?"Follow the heaters. Sidestep the wolves when they crouch.":"Thin ice fractures underfoot. Keep moving and jump at the striped lips.",Section==0?"TO LAKE":"BOARD",94);
            Task(4,24,"Warm up at the cabin","WARM");Task(-5,63,"Light the second stove","WARM");
            Waves(Section==0?9:6);
            used=verb=>fuel=100;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1,z=i==0?24:63;
                Box("Cabin",s*8,1.27f,z,3.45f,2.64f,5,0x974833,true);
                Box("Roof",s*8,2.87f,z,4.23f,.68f,5.5f,Ivory);
                Box("Firelight",s*8,1.33f,z-2.58f,1.9f,1,.12f,Gold);
            }
            if(Section==1){
                Gap(34);Gap(76);
                for(int i=0;i<4;i++)Hazard("ice",i%2==0?5:-5,12+i*15,3.8f,2.2f,0x73c4e0);
                Vector2 slide=default;
                adjust=stick=>{slide=Vector2.Lerp(slide,stick,.29f);return slide;};
            }
            extraStatus=()=>"  HEAT "+Mathf.CeilToInt(fuel);
            animate=dt=>{
                fuel=Mathf.Max(0,fuel-3.75f*dt);
                if(fuel<20)urgent="Cold  /  Reach the heater";
                if(fuel<=0){c.Run.challengeFailed=true;Impact(13,"Find warmth");}
                foreach(var h in zones)if(h.kind=="ice"){
                    if(Mathf.Abs(P.x-h.x)<h.w&&Mathf.Abs(P.z-h.z)<h.depth){
                        h.timer+=dt;urgent="Thin ice  /  Keep moving";
                        if(h.timer>.32f)h.mesh.GetComponent<Renderer>().sharedMaterial=Mat(0x2b669d);
                        if(h.timer>1.32f)Fall("Ice cracked.");
                    }else h.timer=Mathf.Max(0,h.timer-dt*.6f);
                }
            };
        }else{
            Stage(Section==2?"Avalanche pass":"Frost Fang","Steer around the red markers and tap JUMP before the crevasses. Don't let the snow catch up.",Section==2?"TO RELAY":"TRANSMIT",182,Mode.Sled,58);
            Waves(6);Gap(48);Gap(133);
            for(int i=0;i<6;i++){
                float x=i%2==0?-5:5,z=19+i*26;
                Hazard("rock",x,z,2.1f,2.1f);
                Model("rock_largeA",x,0,z,3.6f,2.86f,3.9f,i*42,0xddeaff);
            }
            Hazard("repair",0,95,3,2,Mint);
            var slide=Box("Avalanche",0,1,-15,25,3,8,0xeafaff);
            animate=dt=>{
                float edge=Mathf.Min(159,elapsed*6.8f-13);
                slide.localPosition=new Vector3(0,1,edge-4);
                if(edge>P.z)Loss("Buried in snow.");
            };
            if(Section==3)Duel("Frost Fang");
        }
        for(int i=0;i<Length;i+=8)Box("Snow shelf",0,.015f,i,21,.03f,7.98f,i%16==0?0xbddbea:0xcde8f5);
    }
}
