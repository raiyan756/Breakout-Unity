using UnityEngine;

public sealed partial class EclipseCampaign {
    Transform wreck;
    Vector3 wreckCenter,wreckHalf;
    float ClearHull(float x,float z){
        if(wreck==null)return x;
        var q=Quaternion.Inverse(wreck.localRotation)* (new Vector3(x,0,z)-wreckCenter);
        float clearance=Mathf.Abs(q.z)-wreckHalf.z;
        if(clearance>7||q.x<=-wreckHalf.x)return x;
        // Project sideways, keeping forward movement and the exit from the channel.
        return x-Mathf.Max(0,(q.x+wreckHalf.x)/wreck.right.x-Mathf.Max(0,clearance)*.68f);
    }
    partial void Ocean(){
        if(Section==2){
            Stage("Sunken research lab","Close the pressure locks, then open the recorder vault before the lab floods.","DIVE",88,Mode.Foot,102);
            Task(-5,18,"Seal the leak","SEAL");Task(5,38,"Equalize pressure","VENT");Task(0,69,"Recover recording","TAKE");
            Waves(9);Gap(51);Sweep(25,2);
            for(int i=0;i<Length;i+=10)for(int side=-1;side<=1;side+=2){
                Box("Glass tank",10*side,1.45f,i,1.6f,3,9,0x157e98);
                Box("Pressure light",10*side,3,i,1.65f,.22f,8,Mint);
            }
            return;
        }
        Stage(Section==0?"Blue trench":Section==1?"Broken hull":"Leviathan",
            "Steer left or right. Push up to rise and pull down to dive. Match the height of each beacon.",
            Section==0?"TO WRECK":Section==1?"ENTER LAB":"SURFACE",148,Mode.Dive);
        Waves(Section==3?3:6);
        Task(-4,30,"Reach the air tank","OXYGEN",4.1f);
        Task(5,69,Section==3?"Disable the first coil":"Search the wreck","SCAN",1);
        Task(-3,109,Section==3?"Break the last coil":"Refill at the vent","VENT",3.7f);
        if(Section==3)Duel("Leviathan",3);
        used=verb=>fuel=100;
        extraStatus=()=>"O2 "+Mathf.CeilToInt(fuel);
        animate=dt=>{
            drift=Mathf.Sin(clock*1.42f)*(Section==1?2.6f:1.36f);
            fuel-=dt*(Section==1?5.2f:4.5f);
            if(fuel<=0){Loss("Oxygen depleted.");return;}
            if(fuel<25){c.Run.challengeFailed=true;urgent="Low oxygen  /  Reach beacon";}
            if(rig!=null)for(int j=4;j<=6;j+=2)rig.GetChild(j).localRotation=Quaternion.Euler(Mathf.Sin(clock*8+j*1.57f)*21,0,0);
        };
        for(int i=0;i<18;i++){
            float x=(i%2==0?-1:1)*(7+i%3);
            for(int j=-1;j<=1;j++)
                Part(world,"Reef",x+j*.69f,.88f,7+i*8,.89f,1.87f+(j+1)*.51f,.88f,j==0?0xed7664:0xfac672,PrimitiveType.Sphere);
        }
        // Leave the beacon approach to port. Use the actual rotated hull rather than a world-axis box.
        wreck=Model("ship-cargo-a",13.8f,-2,65,9,7,33,7);
        if(wreck!=null){
            var bounds=wreck.GetComponent<MeshFilter>().sharedMesh.bounds;
            var scale=wreck.localScale;
            wreckCenter=wreck.TransformPoint(bounds.center)-Origin;
            wreckHalf=Vector3.Scale(bounds.extents,scale)+new Vector3(1.21f,0,1.2f);
        }
        Hazard("repair",0,125,4,2,Mint);
    }
}
