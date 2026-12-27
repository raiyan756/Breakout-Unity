using UnityEngine;

public sealed partial class EclipseCampaign {
    partial void Airport(){
        flames.Clear();SkyTerminal();
        if(Section==0){
            Task(5,18,"Find passengers","RESCUE");Task(-5,39,"Open the lounge","RESCUE");Task(4,68,"Evacuate gate C","RESCUE");
            Waves(9);Burn(-5,26);Burn(6,52);Burn(-5,72);
            for(int i=0;i<3;i++)Model("taxi",i*7-7,0,90,2.6f,1.7f,5,120);
        }
        if(Section==1){
            Task(-4,17,"Open baggage hall","RELEASE");Task(5,65,"Start sprinklers","SPRAY");
            Waves(9);Gap(32);Gap(58);
            for(int i=0;i<3;i++){
                float z=23+i*13;
                Box("Conveyor",0,.06f,z,20,.1f,3.15f,Ink);
                for(int j=0;j<4;j++)moving.Add(Box("Suitcase",0,.49f,z,1.3f,.83f,1,Blue+j*0x181409));
            }
            adjust=v=>{for(int i=0;i<3;i++)if(Mathf.Abs(P.z-23-i*13)<1.7f)v.x+=i==1?-.57f:.57f;return v;};
            animate=dt=>{
                for(int j=0;j<moving.Count;j++){
                    var b=moving[j];var p=b.localPosition;
                    p.x=Mathf.Repeat(j*5+clock*(j/4==1?-3.7f:3.7f),20)-10;b.localPosition=p;
                    if(Near(b.position,1.1f))Impact(11,"Avoid baggage on the belts");
                }
            };
        }
        if(Section==2){
            Waves(9);Gap(48,"JUMP",0,2.6f);Gap(126,"JUMP",0,2.6f);
            for(int j=0;j<7;j++)Burn(j%2==0?5:-5,24+19*j);
            Hazard("repair",0,89,3,2,Mint);
            for(int i=0;i<16;i++)Box("Runway",0,.05f,9+10*i,.34f,.045f,4,Ivory);
        }
        if(Section==3){
            Waves(6);Duel("Iron Marshal",2);
            Task(-6,42,"Trip the crane","LIFT");Task(6,55,"Drop the shield","RELEASE");
            var cargo=Group("Evacuation plane",0,1.8f,Length+11);
            EscapeArt.Jet(cargo,false,1.35f);
            for(int i=-1;i<=1;i+=2)Box("Hoist",i*8,3,47,1,6,1,Gold);
            Box("Beam",0,6,47,17,.5f,1,Gold);
        }
    }
    void SkyTerminal(){
        switch(Section){
            case 0:Stage("Haven arrivals","Rescue three passengers. Stay off the burning tiles.","EVACUATE",86,Mode.Foot,180);break;
            case 1:Stage("Baggage claim","Move against the belts. Tap JUMP at the stripes and start the sprinklers.","BOARD",86,Mode.Foot,165);break;
            case 2:Stage("Runway rescue","Steer around fires. Tap JUMP at ramps. Green pads repair your truck.","EXIT",164,Mode.FireTruck);break;
            default:Stage("Cargo apron","Follow both diamonds. Release the cargo crane before attacking the Marshal.","FLY OUT");break;
        }
        for(int side=-1;side<=1;side+=2)for(int j=0;j<Length;j+=12){
            float x=side*11;
            Box("Window",x,1.9f,j,.4f,3.8f,11.6f,Section<2?0x528599:0x8998ad);
            Box("Column",x,2,j+5.5f,1,4.4f,.89f,Ivory);
            Box("Gate",x,4.2f,j,1,.4f,11.6f,Gold);
        }
    }
    readonly System.Collections.Generic.List<Transform> flames=new();
    void Burn(float x,float z){
        var h=Hazard("fire",x,z,2,2,0xff8129);
        for(int i=-3;i<=3;i++){
            var tip=Part(h.mesh,"Flame",i*.115f,5.1f,Mathf.Sin(i*15)*.17f,.18f,14,.22f,i%2==0?Gold:Red,PrimitiveType.Sphere);
            flames.Add(tip);
        }
        animate=dt=>{
            for(int i=0;i<flames.Count;i++){
                var t=flames[i];var size=t.localScale;
                size.y=12+5*Mathf.Sin(clock*8+i*3)+4*Mathf.Sin(clock*12-i);
                t.localScale=size;var p=t.localPosition;p.y=size.y*.46f;t.localPosition=p;
            }
        };
    }
}
