using UnityEngine;

public sealed partial class InlandJourney
{
    // Repeated accents are decorative only. Keep the playable lanes free.
    private void Landmarks()
    {
        int length=Plan.Length;
        if(Number==3){
            for(int z=2;z<length;z+=33){
                float x=z%2==0?-13:13;
                if(Leg==2&&z>90&&z<140||Leg==3&&z>length-18)continue;
                var skiff=Vehicle(world,false);skiff.localPosition=new Vector3(x,0,z);
                skiff.localRotation=Quaternion.Euler(0,x<0?20:-20,0);skiff.localScale=Vector3.one*.78f;
            }
        }
        if(Number==4||Number==5){
            for(int j=0;j<36;j++){
                float x=(j%2==0?1:-1)*(Width-.8f-(j*11%5)*.48f);
                float z=(j*17+4)%length;
                if(Number==4){
                    if(Leg==2&&z>11&&z<39)continue;
                    for(int k=0;k<3;k++)
                        Block("Frond",x+k*.23f,.35f,z,.25f,1.1f,.17f,k==1?0xabc84a:0x387847)
                            .localRotation=Quaternion.Euler(j%30,k*33,30-k*35);
                }
                else{
                    if(Leg!=1&&Mathf.Abs(z-(Leg==3?36:14+Mathf.Clamp(Mathf.RoundToInt((z-14)/16),0,2)*16))<3)continue;
                    Block("Shale",x,.03f,z,1.1f,.16f,.6f,j%2==0?0xd4b390:0x957866).localRotation=Quaternion.Euler(6,j*21,5);
                }
            }
        }
        if(Number==7){
            for(int j=0;j<length/9;j++){
                int x=(j%2==0?1:-1)*10;
                int z=8+j*9;
                Block("Mile post",x,1,z,.15f,2,.15f,0x514658);
                Block("Direction marker",x,1.65f,z,1.62f,1.04f,.15f,0x183450);
                for(int side=-1;side<=1;side+=2)
                    Block("Chevron",x+.02f,1.68f+side*.12f,z-.09f,.94f,.19f,.05f,0xffdd50)
                        .localRotation=Quaternion.Euler(0,0,side*Mathf.Sign(x)*26);
            }
        }
        if(Number==8){
            for(int j=0;j<=length/8;j++){
                int z=j*8;
                Block("Inspection plate",0,.025f,z,5,.04f,6,0x708e9e);
                for(int s=-1;s<=1;s+=2){
                    Block("Conduit",s*9,.21f,z,.26f,.36f,7.8f,0x408598);
                    Block("Power cell",s*9,.68f,z,1.6f,1.48f,2,0x37667c);
                    for(int k=-1;k<=1;k++)Block("Power strip",s*9,1.47f,z+k*.45f,1.13f,.06f,.24f,0x83fff2);
                    Block("Floor guide",s*.42f,.085f,z,1.12f,.06f,.22f,0xbfefde).localRotation=Quaternion.Euler(0,34*s,0);
                }
            }
        }
        if(Number==9){
            for(int j=0;j<length/12;j++){
                int z=Leg==0||Leg==2?13+j*14:j*12+5;
                if(Leg==0||Leg==2){
                    if(j>=4)continue;
                    for(int k=-3;k<=3;k++)Block("Crosswalk",k*1.2f,.084f,z,.73f,.04f,2.5f,0xefdac0);
                }
                for(int s=-1;s<=1;s+=2){
                    Block("Roof rim",s*10.2f,.35f,z,.3f,.74f,11,0x31456d);
                    Block("Rim lamp",s*10.2f,.74f,z,.36f,.09f,9,0x6ce5f3);
                    if(Leg==1)continue;
                    Block("Sign",s*9,1.8f,z,.19f,3.8f,.19f,0x384563);
                    Block("Billboard",s*8.6f,3.1f,z,2.35f,1.15f,.21f,s==1?0xf06494:0x48bace);
                    for(int k=-1;k<=1;k++)Block("Sign mark",s*8.6f+k*.47f,3.14f,z-.13f,.19f,.59f,.05f,0xffefd0).localRotation=Quaternion.Euler(0,0,-22);
                }
            }
        }
    }
    private void Sentinel(EscapeActor e)
    {
        e.model.gameObject.SetActive(false);
        var frame=EscapeArt.Pivot(e.transform,"Sentinel chassis",Vector3.zero);
        shieldRails=EscapeArt.Pivot(frame,"Shield",new Vector3(0,1.36f,0));
        for(int k=0;k<8;k++){
            float a=k*Mathf.PI/4;
            Box(shieldRails,"Segment",Mathf.Sin(a)*1.52f,0,Mathf.Cos(a)*1.52f,.17f,2.54f,.17f,Paint(0x35f1fb));
        }
        shieldRails.gameObject.SetActive(false);
        Box(frame,"Shielded core",0,1.28f,0,1.4f,1.9f,1.25f,Paint(0x36506a));
        Box(frame,"Sensor",0,2.25f,0,1.1f,.66f,.92f,Paint(0x8fcbcf));
        Box(frame,"Optics",0,2.28f,.5f,.83f,.22f,.17f,EscapeArt.Gold);
        for(int s=-1;s<=1;s+=2){
            Box(frame,"Track",s*.66f,.38f,0,.54f,.73f,1.82f,Paint(0x263b50));
            Box(frame,"Capacitor",s*.99f,1.54f,0,.61f,1.12f,.77f,Paint(0xee904d));
        }
    }
}
