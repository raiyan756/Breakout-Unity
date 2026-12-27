using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    private readonly Dictionary<int,Material> palette=new Dictionary<int,Material>();
    private readonly List<Transform> scenery=new List<Transform>(),wheels=new List<Transform>();
    private Transform vehicle,companion,frontWall;
    private Material water;
    private Material Paint(int rgb)
    {
        if(!palette.TryGetValue(rgb,out var m)){
            m=new Material(EscapeArt.Concrete);
            m.DisableKeyword("_EMISSION");
            m.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            palette.Add(rgb,m);
        }
        return m;
    }
    private Transform Box(Transform parent,string label,float x,float y,float z,float w,float h,float depth,Material color,bool solid=false)
        =>EscapeArt.Part(parent,label,new Vector3(x,y,z),new Vector3(w,h,depth),color,PrimitiveType.Cube,solid);
    private Transform Block(string label,float x,float y,float z,float w,float h,float depth,int color,bool solid=false)
        =>Box(world,label,x,y,z,w,h,depth,Paint(color),solid);
    private Transform Round(string label,float x,float y,float z,float w,float h,float depth,int color)
        =>EscapeArt.Part(world,label,new Vector3(x,y,z),new Vector3(w,h,depth),Paint(color),PrimitiveType.Sphere);
    private void MakeWorld()
    {
        int length=Plan.Length;
        salvo=0;water=null;duck=0;

        var shader=Resources.Load<Shader>(Number==3?"Breakout/RiverWater":"Breakout/HarborWater");
        if(shader!=null&&(Number==3||Number==4||Number==8&&Leg==2)){
            water=new Material(shader);if(Number==4||Number==8)water.SetFloat("_Coastal",1);water.SetTexture("_Grain",CoastalMesh.Tile("rock_face"));water.SetFloat("_Live",0);palette[-1]=water;
        }
        int baseColor=Number switch {3=>0x2399a7,4=>0x6c9963,5=>0x86abc0,6=>0x384263,7=>0xe8b579,8=>0x418591,_=>0x575a8b};
        if(Number!=5)Block("Horizon",0,-2.6f,length*.5f,110,.5f,length+95,baseColor);
        // Ground movement is continuous. Marked edges start a timed fall in JourneyRisk.
        var floor=Block("Route collision",0,-.25f,length*.5f,42,.5f,length+64,baseColor,true);
        floor.GetComponent<Renderer>().enabled=false;
        for(int s=-1;s<=1;s+=2){
            var rail=Block("Route border",s*(Width+(Number==3&&!Driving?2.45f:1.2f)),1,length*.5f,1,3,length+38,baseColor,true);
            rail.GetComponent<Renderer>().enabled=false;
        }
        switch(Number){
            case 3:River();IslandWild.Dress(world,Leg,length,true);break;
            case 4:Jungle();IslandWild.Dress(world,Leg,length,false);break;
            case 5:Mountain();break;
            case 6:Train();break;
            case 7:Desert();break;
            case 8:Facility();break;
            case 9:City();break;
        }
        if(Number==5)IslandRoutes.Alpine(world,length,Leg);
        if(Number==6)IslandRoutes.Express(world,length,Leg);
        if(Number==7)IslandRoutes.Outlands(world,length,Leg);
        if(Number==8)IslandRoutes.Lab(world,length,Leg);
        if(Number==9)IslandRoutes.Skyline(world,length,Leg);
        Landmarks();
        if(Plan.Use=="CLIMB"){
            Block("Ridge landing",Plan.Lane,.74f,length+2.45f,3.85f,1.48f,2.94f,Number==4?0x707659:0x738398,true);
            for(int j=0;j<4;j++)Block("Climbing hold",Plan.Lane,.21f+j*.365f,length+.88f,1.6f,.098f,.23f,0xf6bd54);
        }
        if(Number==3||Number==4)BuildFlock();
        if(Chased){
            frontWall=Block("Closing edge",0,1,-11,Width*2+2,2,3,Number==4?0x7bdde2:Number==5?0xfafcf6:0xff8145);
            for(int i=0;i<10;i++)EscapeArt.Part(frontWall,"Debris",new Vector3(i*.105f-.46f,.34f,0),new Vector3(.16f,.8f+(i%3)*.28f,1),Paint(Number==4?0xb9f0ee:Number==5?0xd6eaed:0xa65e58),PrimitiveType.Sphere);
        }
        if(Number!=6&&!Boating&&!(Number==5&&Leg==3))for(int j=0;j<4;j++)Block("Exit stripe",Plan.Lane-1.2f+j*.8f,.09f,length,.45f,.04f,2,0xffca59);
        if(Number!=6&&!Boating&&!(Number==5&&Leg==3))for(int s=-1;s<=1;s+=2)Block("Exit beacon",Plan.Lane+s*1.9f,1,length,.15f,2,.15f,0x9dffbc);
        if(Number==8&&Leg==2){
            for(int side=-1;side<=1;side+=2){
                Block("Pump upright",Plan.Lane+side*1.48f,1.36f,length,.23f,2.72f,.26f,0x21324b);
                Block("Pump light",Plan.Lane+side*1.48f,2.72f,length,.45f,.72f,.45f,0xffb52e);
            }
        }
        if(Plan.Use=="ZIPLINE"&&Number!=5){
            for(int s=-1;s<=1;s+=2)Block("Cable post",Plan.Lane+s,2,length,.2f,4,.2f,0xf6ae46);
            Block("Cable",Plan.Lane,3.9f,length+6,.07f,.07f,12,0x253d4d);
        }
        if(Number==9)companion=Civilian(1,2);

    }
    private Transform Civilian(float x,float z)
    {
        var prefab=Resources.Load<GameObject>("Characters/Player");
        if(prefab!=null){
            var survivor=Object.Instantiate(prefab,world,false);
            survivor.name="Survivor";
            survivor.transform.localPosition=new Vector3(x,0,z);
            foreach(var skinned in survivor.GetComponentsInChildren<SkinnedMeshRenderer>())
                if(skinned.name=="Player behind cover")skinned.enabled=false;
            survivor.AddComponent<SurvivorMotion>().Init(G);
            return survivor.transform;
        }
        var person=EscapeArt.Person(world,false,out _,out var gun);
        person.localPosition=new Vector3(x,0,z);gun.gameObject.SetActive(false);
        return person;
    }
    private void AnimateWorld(float dt)
    {
        if(water!=null){
            water.SetFloat("_Clock",time);
            if(Boating)RiverSurface();
            var pos=Hero.transform.position;water.SetVector("_Walker",new Vector4(pos.x,pos.z,Number==3?speed/14:1,bankAngle*.035f));
        }
        if(Number==3||Number==4)FlyBy();
        if(Number==6)AnimateExpress(dt);
        if(Number==5)AnimatePeak();
        foreach(var rotor in turbines)rotor.Rotate(0,0,dt*(Leg==2?110:39));
        if(waterfall!=null){
            for(int j=0;j<waterfall.childCount;j++)
                waterfall.GetChild(j).localPosition=new Vector3(0,.53f+Mathf.Repeat(j*3.66f-time*7,4.24f),j*1.12f);
        }
        if(vehicle!=null){
            vehicle.localPosition=new Vector3(P.x,Number==3?.07f*Mathf.Sin(time*4):0,P.z);
            bankAngle=Mathf.Lerp(bankAngle,sideSpeed,1-Mathf.Exp(-dt*8));
            vehicle.localRotation=Quaternion.Euler(Boating?Mathf.Sin(time*3)*2-speed*.21f:0,bankAngle*1.65f,-bankAngle*.65f);
            foreach(var wheel in wheels)wheel.Rotate(vehicle.right*speed*dt*130,Space.World);
        }
        if(Number==9)CityMotion(dt);
        if(companion!=null&&extraction<=0){
            var delta=Flat(Hero.transform.position-companion.position);
            if(delta.magnitude>1.6f){
                companion.position+=delta.normalized*Mathf.Min(delta.magnitude-1.6f,dt*7.2f);
                companion.rotation=Quaternion.Slerp(companion.rotation,Quaternion.LookRotation(delta),dt*8);
            }
        }
        if(InRapids)foreach(var board in slats){
            float drop=Mathf.Max(0,Front+1.8f-board.localPosition.z);
            if(drop<=0)continue;
            var at=board.localPosition;at.y=.11f-drop*drop*.2f;board.localPosition=at;
            board.localRotation=Quaternion.Euler(drop*18,0,drop*6);
        }
        if(frontWall!=null)frontWall.localPosition=new Vector3(0,.75f,Front-1.5f);
        for(int i=0;i<scenery.Count;i++){
            var t=scenery[i];var p=t.localPosition;
            if(Number==6)p.z=Mathf.Repeat(p.z-dt*trainVelocity+12,Plan.Length+28)-12;
            else if(Number==4||Number==9){p.y=Mathf.Repeat(p.y-dt*12,9);p.z=P.z+(i*13%25)-9;}
            else if(Number==7){p.x=Mathf.Repeat(p.x+dt*18+16,32)-16;p.z=P.z+(i*7%25)-7;}
            t.localPosition=p;
        }
    }
    private void OnDestroy(){Clear();}
}
