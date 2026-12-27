using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    private Transform platformTrain;
    private bool departing;
    private Mesh peakMesh;
    private Material shelf;
    private readonly List<Transform> drifts=new List<Transform>();

    // A single faceted cone serves as both distant summits and spruce branches.
    private Transform Peak(string label,float x,float y,float z,float w,float h,int color)
    {
        if(peakMesh==null){
            var verts=new Vector3[21];var indices=new int[21];
            for(int k=0;k<7;k++){
                float a=k*Mathf.PI*2/7,b=(k+1)*Mathf.PI*2/7;
                verts[k*3]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                verts[k*3+1]=Vector3.up;
                verts[k*3+2]=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            }
            for(int i=0;i<21;i++)indices[i]=i;
            peakMesh=new Mesh{name="Seven sided peak",vertices=verts,triangles=indices};
            peakMesh.RecalculateNormals();
        }
        var obj=EscapeArt.Pivot(world,label,new Vector3(x,y,z));
        obj.localScale=new Vector3(w,h,w);
        obj.gameObject.AddComponent<MeshFilter>().sharedMesh=peakMesh;
        obj.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(color);
        return obj;
    }
    private void Mountain()
    {
        int end=Plan.Length;
        var shader=Resources.Load<Shader>("Breakout/AlpineRock");
        if(shader!=null){
            shelf=new Material(shader);palette[-5]=shelf;shelf.SetFloat("_Snow",Leg==3?1:Leg==2?.54f:.21f);
        }else shelf=Paint(0x989fa7);
        int vista=end+(Leg==2?52:12);
        Block("Glacial valley",0,-8,vista/2,90,.3f,vista+80,0x6399bc);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<=vista/6+3;i++){
                int seed=(i*7+Leg*5+s+11)%11;
                float x=s*(12+seed*.93f),z=i*6-6+s*2;
                float height=7+seed*.93f;
                Peak("Granite",x,-7,z,6.5f,height,seed%2==0?0x52718b:0x7794af);
                Peak("Snow cap",x,-7+height*.58f,z,2.94f,height*.45f,0xe4f5ff);
                Round("Valley fog",s*(9.5f+seed*.5f),-4.55f,z+3,11,2.5f,9,0xc3deed);
                if(Leg==2&&z>end||Leg==3&&z>66)continue;
                if(seed%3!=0){
                    float px=s*(7.25f+seed*.24f);
                    Block("Outcrop",px,-2,z,3.48f,4.4f,4.3f,0x5c7182).localRotation=Quaternion.Euler(seed,seed*11,4);
                    WorldModels.Place(world,seed%2==0?"tree_pineTallA_detailed":"tree_pineRoundC",new Vector3(px,.19f,z),
                        new Vector3(2.84f,seed%2==0?7.15f:4.76f,2.84f),seed*37,0x91bdd3);
                    if(Leg>=2)Peak("Snow cap",px,seed%2==0?5.47f:3.52f,z,.89f,2.12f,0xeaf6ff);
                    WorldModels.Place(world,"stone_tallB",new Vector3(px-s*1.24f,-.3f,z+1),new Vector3(1.4f,1.7f,1.25f),seed*23,0xc3d6e9);
                }
            }
        }
        if(Leg==1)Shelf(-9,end+11);
        else{
            float start=-9;
            for(int i=0;i<(Leg==3?1:3);i++){
                float z=Leg==3?36:14+i*16,d=1.75f+i*.18f;
                float lane=Leg==3?0:Leg==0?(i==0?0:i==1?-2.7f:2.7f):(i==1?2.7f:-2.7f);
                float span=Leg==3?5:1.95f;
                Shelf(start,z-d);
                var gap=EscapeArt.Pivot(world,"Ravine",new Vector3(lane,0,z));
                Mark(Hazard.Gap,gap,span,d);
                Block("Rift",0,-3.86f,z,11,.21f,d*2,0x284965);
                for(int k=-4;k<=4;k++){
                    float depth=.26f+.33f*(1+Mathf.Sin(k*31+z));
                    Block("Fracture",k*1.16f,-depth*.5f,z+d-.13f,1.09f,depth,.52f,0x58738b)
                        .localRotation=Quaternion.Euler(k*3,0,0);
                }
                Block("Jump backing",lane,.024f,z-d-1.04f,span*1.88f,.03f,1.87f,0x203552);
                for(int j=-2;j<=2;j++)
                    Block("Takeoff",lane+j*span*.37f,.052f,z-d-1.04f,span*.22f,.055f,1.64f,0xffba32);
                for(int s=-1;s<=1;s+=2){
                    float x=lane+s*span;
                    Block("Flagstaff",x,.83f,z+d+.55f,.1f,1.71f,.12f,0x394b58);
                    Block("Flag",x+s*.42f,1.47f,z+d+.55f,.86f,.54f,.11f,0x29dd99);
                }
                start=z+d;
            }
            Shelf(start,end+(Leg==2?2:10));
        }
        if(Leg==0){
            for(int j=0;j<4;j++)Block("Climbing rung",0,.35f+j*.62f,end+2,.99f,.13f,.28f,0xffb646);
            for(int s=-1;s<=1;s+=2)Block("Rope",s*.52f,1.4f,end+2,.11f,2.8f,.13f,0x524941);
        }
        if(Leg==1){
            Camp();
            for(int i=0;i<6;i++)Boulder(i,9+i*9+(i>=3?2:0));
        }
        if(Leg==2){
            for(int i=0;i<3;i++)Boulder(i,23+i*15);
            Cable();
        }
        if(Leg==3)Station();
        for(int j=0;j<(Leg==3?80:22);j++)
            drifts.Add(Block("Flurry",0,0,0,.055f,.06f,.11f,0xf9ffff));
        AnimatePeak();
    }

    private void Shelf(float a,float b)
    {
        Box(world,"Alpine shelf",0,-2,(a+b)*.5f,11,4,b-a,shelf);
        for(int s=-1;s<=1;s+=2){
            for(float z=a+1;z<b-1;z+=2.8f){
                float slip=Mathf.Sin(z*23+s);
                Block("Broken face",s*5.29f,-2.58f,z,1.55f,4.38f,2.16f,slip>0?0x697e8c:0x798e9d)
                    .localRotation=Quaternion.Euler(0,slip*12,s*7);
                if(slip>.3f)Block("Drift",s*5.07f,.02f,z,1.09f,.16f,2.1f,0xdff1f8)
                    .localRotation=Quaternion.Euler(3,slip*14,4);
            }
        }
    }
    private void Boulder(int index,float z)
    {
        float x=index%2==0?-2.73f:2.73f;
        var group=EscapeArt.Pivot(world,"Boulder",new Vector3(x,9,z));
        Box(group,"Basalt",0,0,0,1.88f,1.94f,1.91f,Paint(0x625a57)).localRotation=Quaternion.Euler(24,38,21);
        Box(group,"Ridge",0,0,0,1.8f,1.74f,2.19f,Paint(0x836e5f)).localRotation=Quaternion.Euler(-13,24,-25);
        var warning=EscapeArt.Pivot(world,"Impact ring",new Vector3(x,.095f,z));
        for(int j=0;j<12;j++){
            float a=j*Mathf.PI/6;
            Box(warning,"Arc",Mathf.Sin(a)*1.65f,0,Mathf.Cos(a)*1.65f,.78f,.055f,.19f,EscapeArt.Gold)
                .localRotation=Quaternion.Euler(0,j*30,0);
        }
        for(int s=-1;s<=1;s+=2)
            Box(warning,"Roll direction",0,0,s*.31f,1.35f,.05f,.17f,EscapeArt.Gold)
                .localRotation=Quaternion.Euler(0,-Mathf.Sign(x)*s*32,0);
        Mark(Hazard.Rock,group,1.68f,1.55f,warning);
        group.gameObject.SetActive(false);warning.gameObject.SetActive(false);
    }

    private void Camp()
    {
        for(int s=-1;s<=1;s+=2)
            Block("Tent panel",-4+s*.91f,1.03f,35,2.8f,.16f,3.1f,s==1?0xf77936:0xffad42)
                .localRotation=Quaternion.Euler(0,0,-s*48);
        Block("Tent flap",-4,.62f,35,1.3f,1.2f,2.85f,0x7a4133,true);
        climber=Civilian(-3.55f,32);
        climber.localRotation=Quaternion.Euler(0,178,12);
        rescueFlag=EscapeArt.Pivot(world,"Rescue marker",new Vector3(-3.55f,2.7f,32));
        Box(rescueFlag,"Cross",0,0,0,1,.32f,.35f,Paint(0xee4430));
        Box(rescueFlag,"Cross",0,0,0,.34f,1,.35f,Paint(0xee4430));
        for(int s=-1;s<=1;s+=2){
            Block("Flagpole",s*2.2f,1,Plan.Length,.1f,2,.1f,0x3c607a);
            Block("Trail marker",s*2.75f,1.77f,Plan.Length,1.15f,.65f,.13f,0x19a6e5);
        }
    }
    private void Cable()
    {
        float end=Plan.Length;
        Shelf(end+CableLength-3,end+CableLength+12);
        Block("Cable",0,4.8f,end+CableLength*.5f,.096f,.096f,CableLength+4,0x2c404f);
        for(int i=0;i<4;i++){
            float z=end+(i<2?GateAt(i):i==2?0:CableLength);
            for(int s=-1;s<=1;s+=2){
                Block("Tower",s*4.37f,0,z,.36f,10,.42f,0x4b6677);
                Block("Collar",s*4.37f,4.42f,z,.42f,.62f,.5f,0xf8a833);
            }
            Block("Crossbar",0,4.96f,z,9.15f,.32f,.48f,0x405971);
            if(i>=2)continue;
            float blocked=i==0?1:-1;
            Block("Barrier",blocked*1.93f,2.1f,z,4.55f,3.15f,.55f,0xcb4a35);
            for(int k=-1;k<=1;k++)
                Block("White band",blocked*1.93f+k*1.28f,2.1f,z-.31f,.33f,3.15f,.12f,0xffefd2)
                    .localRotation=Quaternion.Euler(0,0,-14);
            Block("Green lane",-blocked*2.31f,4.46f,z,2.85f,.42f,.54f,0x24e490);
        }
        carriage=EscapeArt.Pivot(world,"Cable runner",new Vector3(0,4.72f,end));
        Box(carriage,"Harness",0,-1,0,.09f,2,.09f,Paint(0x253b4b));
        Box(carriage,"Pulley",0,0,0,.67f,.47f,.77f,Paint(0xffaa25));
        carriage.gameObject.SetActive(false);
    }

    private void Station()
    {
        foreach(int z in new[]{18,55}){
            var beam=Block("Broken gantry",0,1.73f,z,11,.76f,.79f,0xcc5238);
            Mark(Hazard.Beam,beam,5.5f,.54f);
            for(int i=-3;i<=3;i++)Block("Warning band",i*1.5f,1.73f,z,.51f,.81f,.86f,0xffdd87);
            for(int s=-1;s<=1;s+=2)Block("Strut",s*5.1f,.9f,z,.25f,1.82f,.37f,0x3b4754);
        }
        for(int s=-1;s<=1;s+=2){
            Block("Refuge",s*4.6f,1.54f,68,.26f,3.08f,.26f,0x4e616c);
            Block("Green flag",s*4.05f,2.67f,68,1.21f,.78f,.14f,0x12cb81);
            Block("Rail",0,.11f,80+s*.98f,44,.17f,.18f,0x354456);
        }
        Block("Platform",0,.09f,73,13,.19f,10,0x8696a1);
        Block("Warning line",0,.19f,77,13,.04f,.33f,0xffc750);
        platformTrain=EscapeArt.Pivot(world,"Last train",Vector3.zero);
        int start=world.childCount;
        for(int i=-1;i<=1;i++){
            float x=i*12.5f;
            for(int k=-1;k<=1;k++)Block("Roof vent",x+k*3.6f,3.58f,80,2,.28f,2.23f,0xaabec4);
            Block("Rail car",x,1.7f,80,12.12f,3.09f,3.84f,0x276781);
            Block("Roof",x,3.34f,80,12.24f,.33f,3.97f,0xe0ecf1);
            Block("Stripe",x,.94f,80,12.15f,.32f,3.89f,0xff9c38);
            for(int k=-2;k<=2;k++)if(k!=0)
                Block("Window",x+2.34f*k,2.22f,78.04f,1.95f,1.19f,.096f,0xacddea);
            Block("Door",x,1.56f,78,1.81f,2.82f,.16f,0x263c53);
            Block("Step",x,.29f,77.75f,2.04f,.26f,.9f,0xffc047);
            for(int s=-1;s<=1;s+=2)Block("Handle",x+s*.86f,1.48f,77.8f,.1f,2.36f,.14f,0x3bffbf);
        }
        while(world.childCount>start)world.GetChild(start).SetParent(platformTrain,false);
    }
    private void AnimatePeak()
    {
        for(int i=0;i<drifts.Count;i++){
            float x=Mathf.Repeat(i*7.27f+time*2.4f,29)-14.5f;
            float y=Mathf.Repeat(i*.82f-time*3.3f,8);
            drifts[i].localPosition=new Vector3(x,y,P.z+(i*13%27)-9);
        }
        if(frontWall!=null){
            for(int j=0;j<frontWall.childCount;j++){
                var snow=frontWall.GetChild(j);
                var p=snow.localPosition;
                p.y=.4f+.28f*Mathf.Sin(j+time*6);
                p.z=.19f*Mathf.Cos(j*7+time*4);
                float r=.98f+.19f*Mathf.Sin(j*17+time*3);
                snow.localScale=new Vector3(.21f*r,1.58f*r,1.2f*r);
                snow.localPosition=p;
            }
        }
    }
}
