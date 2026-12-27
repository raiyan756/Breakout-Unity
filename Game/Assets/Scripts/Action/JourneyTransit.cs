using UnityEngine;

public sealed partial class InlandJourney
{
    private Transform Truck(Transform parent,bool enemy)
    {
        var root=EscapeArt.Pivot(parent,enemy?"Pursuer":"Trail truck",Vector3.zero);
        var body=WorldModels.Place(root,Number==9?"taxi":enemy?"suv":"truck",Vector3.zero,new Vector3(2.28f,1.93f,4.43f));
        if(body!=null){
            WorldModels.Contact(root,new Vector3(.05f,.095f,0),3.8f,6.3f);
            if(Number==7){
                var accent=Paint(enemy?0xe55439:0x12cabc);
                Box(root,"Trail rack",0,1.91f,.04f,1.47f,.095f,1.28f,accent);
                Box(root,"Trail stripe",0,1.96f,.04f,.23f,.035f,1.23f,Paint(0xffe7a0));
                for(int s=-1;s<=1;s+=2){
                    Box(root,"Rear marker",.78f*s,.87f,-2.19f,.32f,.18f,.095f,Paint(0xff6a48));
                    if(!enemy)for(int j=-1;j<=1;j+=2){
                        var hub=Box(root,"Hub",s*1.14f,.45f,j==1?1.31f:-1.44f,.04f,.36f,.074f,Paint(0xd2b888));
                        wheels.Add(hub);
                    }
                }
            }
            return root;
        }
        Material shell=Paint(enemy?0xc64935:0x168d92);
        Box(root,"Frame",0,.68f,0,2.05f,.78f,4.2f,shell);
        Box(root,"Glazing",0,1.34f,-.25f,1.85f,.68f,2.3f,Paint(0x32526c));
        Box(root,"Roof",0,1.73f,-.26f,2,.18f,2.35f,shell);
        Box(root,"Bumper",0,.52f,2.16f,2.24f,.27f,.26f,Paint(0x425264));
        for(int s=-1;s<=1;s+=2){
            Box(root,"Headlights",s*.76f,.9f,2.11f,.4f,.22f,.12f,Paint(0xffef9e));
            Box(root,"Tail light",s*.8f,.9f,-2.11f,.28f,.25f,.15f,Paint(0xef6747));
            for(int j=-1;j<=1;j+=2){
                var tire=EscapeArt.Part(root,"Tire",new Vector3(1.06f*s,.49f,j*1.32f),new Vector3(1,.24f,1),Paint(0x35485b),PrimitiveType.Cylinder);
                tire.localRotation=Quaternion.Euler(0,0,90);
                Box(tire,"Hub",0,-s*1.02f,0,.54f,.16f,.18f,Paint(0xe5c492));
                if(!enemy)wheels.Add(tire);
            }
        }
        Box(root,"Hood stripe",0,1.13f,1.43f,.69f,.07f,1.35f,Paint(0xffd87a));
        Box(root,"Rear glass",0,1.33f,-1.5f,1.68f,.48f,.14f,Paint(0x42627a));
        for(int j=-1;j<=1;j++)Box(root,"Rack",j*.53f,1.86f,-.27f,.1f,.1f,2.52f,Paint(0x384657));
        return root;
    }
    private void Desert()
    {
        int end=Plan.Length;RoadSet();
        Block("Dune basin",0,-.52f,end/2,76,1,end+50,0xe9b16e);
        WorldModels.Finish(Block("Road",0,-.16f,end/2,24,.33f,end+40,Leg==2?0xbf915f:0x938683),7,Leg==2?0xc09767:0x867777);
        for(int z=0;z<end+10;z+=12){
            Block("Center dash",0,.04f,z,.22f,.02f,5,0xf9e1a5);
            for(int s=-1;s<=1;s+=2){
                Round("Dune",s*20,0,z,15,5+z%5,25,0xf5c477);
                WorldModels.Place(world,z%24==0?"cactus_tall":"cactus_short",new Vector3(s*12.55f,.2f,z+4),
                    new Vector3(1.8f,2.93f,1.65f),z*47,0xffb34e);
                WorldModels.Place(world,"rock_largeA",new Vector3(s*13.44f,.04f,z+6),new Vector3(2.15f,1.75f,3.6f),z*3,0xefa950);
                Block("Road light",s*11.9f,.67f,z,.25f,1.4f,.25f,0xffcf63);
                if(z%48==0){
                    Block("Turbine tower",s*15,3.8f,z,.62f,8,.62f,0xffebc9);
                    var rotor=EscapeArt.Pivot(world,"Windmill",new Vector3(s*15,7.8f,z-.5f));turbines.Add(rotor);
                    for(int i=0;i<3;i++){
                        var blade=EscapeArt.Pivot(rotor,"Blade",Vector3.zero);blade.localRotation=Quaternion.Euler(0,0,i*120+z);
                        Box(blade,"Fin",0,1.94f,0,.31f,3.85f,.15f,Paint(0xfff4dc));
                        Box(blade,"Tip",0,3.8f,0,.33f,.56f,.16f,Paint(0xed6a42));
                    }
                }
            }
        }
        if(!Driving){
            var jeep=Truck(world,false);jeep.localPosition=new Vector3(4,0,end+3);
            for(int i=0;i<4;i++)Block("Depot barrier",i%2==0?4:-4,.9f,16+i*10,4,1.8f,1.2f,0xa96543,true);
            return;
        }
        crossing=Truck(world,true);crossing.localPosition=new Vector3(3.6f,0,62);
        crossing.localRotation=Quaternion.Euler(0,180,0);
        for(int z=24,i=0;z<end-(Leg==3?66:12);z+=Leg==2?17:21,i++){
            float x=(i*11+4*Leg)%17-8;
            var wreck=Truck(world,true);wreck.localPosition=new Vector3(x,0,z);
            wreck.localRotation=Quaternion.Euler(0,i%2==0?62:-57,0);
            Mark(Hazard.Obstacle,wreck,3.2f,2.5f);
            for(int s=-1;s<=1;s+=2){
                Block("Bypass",x,.08f,z-5+s*.65f,2.4f,.06f,.42f,0xffca49).localRotation=Quaternion.Euler(0,-s*Mathf.Sign(x)*35,0);
                Block("Road edge",s*11.5f,.04f,z,.18f,.05f,Leg==2?17:21,0xffdeb4);
            }
        }
        if(Leg==2)for(int i=0;i<47;i++)scenery.Add(Block("Blowing sand",i%30-15,i%8*.28f,0,1+i%3,.07f,.12f,0xffdf9d));
    }
}
