using UnityEngine;

public sealed partial class EclipseCampaign {
    void Cipher(float z,int first,int second,int third){
        puzzle=true;
        int[] order={first,second,third};
        foreach(int value in order){
            int x=(value-2)*6;
            Task(x,z,"Code   "+first+"  "+second+"  "+third,"MATCH");
            for(int j=0;j<value;j++)
                Part(CurrentModel(),"Code bar",j*.52f-(value-1)*.26f,1.93f,0,.28f,.82f,.28f,Gold);
        }
    }
    Transform CurrentModel()=>stops[stops.Count-1].model;
    void Sweep(float z,int count){
        for(int i=0;i<count;i++){
            var scan=Hazard("scan",0,z+i*18,2.45f,2.1f,0xe7a03d);
            Box("Search lamp",9,2,z+i*18,.8f,4,.8f,Ink);
            Box("Lens",9,4.4f,z+i*18,1.2f,.85f,1,Gold);
        }
        animate+=dt=>{
            foreach(var h in zones)if(h.kind=="scan"){
                h.x=7.35f*Mathf.Sin(clock*1.36f+h.z*.3f);
                h.mesh.localPosition=new Vector3(h.x,.11f,h.z);
                if(Mathf.Abs(h.z-P.z)<6&&!alert)urgent="Avoid the searchlight";
            }
        };
    }
    partial void Prison(){
        switch(Section){
            case 0:
                Stage("Cell block","Count the bars on each panel. Match 2, 3, 1. A wrong panel resets the code.","ESCAPE",52);
                G.HasGun=false;Cipher(21,2,3,1);Sweep(37,1);break;
            case 1:
                Stage("Night patrol","Stay outside the moving searchlights. Free the prisoners at the teal crosses.","ENTER");
                Waves(9);Sweep(16,4);
                Task(-5,24,"Free the inmates","FREE");Task(6,45,"Free the courier","FREE");Task(-5,68,"Open the yard","RELEASE");break;
            case 2:
                Stage("Lockdown","Restore both lifts before the shutters close. Jump the damaged walkways.","LIFT",88,Mode.Foot,120);
                Waves(12);Task(-4,20,"Power the lift","POWER");Task(6,62,"Reset lockdown","RESET");
                Gap(33);Gap(73);break;
            default:
                Stage("Prison roof","Watch the gold ground marks. Escape across the roof after the Executioner falls.","ESCAPE");
                Waves(9);Duel("The Executioner");break;
        }
        for(int i=0;i<Length;i+=5)for(int s=-1;s<=1;s+=2){
            Box("Prison blocks",s*10.6f,1.6f,i,1,3.2f,4.89f,0x405574);
            for(int k=0;k<4;k++)Box("Bar",s*9.93f,1.5f,i+k-1.5f,.15f,3.2f,.14f,0x829ca1);
            Box("Security light",s*9.95f,3.14f,i,.4f,.27f,1.6f,i%10==0?Red:Ivory);
        }
    }
}
