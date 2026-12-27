using UnityEngine;

public static class DhakaMissionWorld
{
    public static void Build(DhakaMissionOne mission)
    {
        var root=new GameObject("Mission 1 - Dhaka north block").transform;root.position=mission.Origin;
        mission.missionOneWorld=root;
        var scenery=EscapeArt.Pivot(root,"Static street architecture",Vector3.zero);
        Box(scenery,"Surrounding city ground",new Vector3(0,-.4f,44),new Vector3(70,.5f,110),EscapeArt.Concrete);
        Box(scenery,"Block ground",new Vector3(0,-.3f,44),new Vector3(27,.6f,92),EscapeArt.Concrete,true);
        Box(scenery,"Alley paving",new Vector3(0,.015f,10),new Vector3(8,.03f,20),EscapeArt.Dark);
        Box(scenery,"Cross street",new Vector3(0,.02f,24.5f),new Vector3(27,.04f,11),EscapeArt.Dark);
        Box(scenery,"Courtyard lane",new Vector3(0,.01f,56),new Vector3(9,.02f,58),EscapeArt.Dark);
        // Flat paving, wide gaps and solid boundaries; decoration never blocks movement.
        for(int side=-1;side<=1;side+=2)
        {
            Box(scenery,"Outer boundary",new Vector3(side*12.8f,1.4f,44),new Vector3(.5f,2.8f,90),EscapeArt.Teal,true);
            for(int row=0;row<7;row++)
            {
                float z=4+row*12;float x=side*(row<2?8.4f:10.7f);float height=3.2f+(row%3)*.65f;
                if(row==2)continue;
                Box(scenery,"Building facade",new Vector3(x,height/2,z),new Vector3(row<2?8:3.7f,height,9),row%2==0?EscapeArt.Teal:EscapeArt.Concrete,true);
                for(int window=-1;window<=1;window++)
                    Box(scenery,"Window",new Vector3(x-side*(row<2?4.02f:1.87f),2.4f,z+window*2.5f),new Vector3(.04f,.85f,1.1f),EscapeArt.Gold);
                if(row>=3)
                {
                    Box(scenery,"Shop canopy",new Vector3(side*8.1f,2.6f,z),new Vector3(1.5f,.15f,5.5f),EscapeArt.Red);
                    Box(scenery,"Shutter",new Vector3(side*8.8f,1.1f,z),new Vector3(.08f,2,3.6f),EscapeArt.Dark);
                }
                Box(scenery,"Roof trim",new Vector3(x,height,z),new Vector3(row<2?8.2f:3.9f,.15f,9.2f),EscapeArt.Dark);
            }
            Box(scenery,"Gate wing",new Vector3(side*9,2,72),new Vector3(9,4,.7f),EscapeArt.Teal,true);
            for(int row=0;row<9;row++)
            {
                float height=3+(row%3)*1.2f;float z=row*11;
                Box(scenery,"Neighbourhood backdrop",new Vector3(side*19,height/2,z),new Vector3(9,height,8),row%2==0?EscapeArt.Teal:EscapeArt.Dark);
                for(int pane=0;pane<3;pane++)Box(scenery,"Neighbour window",new Vector3(side*14.45f,2,z-2+pane*2),new Vector3(.06f,.75f,.9f),EscapeArt.Gold);
            }
        }
        for(int z=21;z<=29;z+=2)Box(scenery,"Crosswalk stripe",new Vector3(0,.05f,z),new Vector3(4,.025f,.8f),EscapeArt.Concrete);
        for(int z=34;z<70;z+=5)Box(scenery,"Lane marker",new Vector3(0,.035f,z),new Vector3(.12f,.02f,1.8f),EscapeArt.Gold);
        mission.barrier=Box(scenery,"Vault barrier",new Vector3(-1.5f,.45f,11.5f),new Vector3(5,.9f,.6f),EscapeArt.Teal,true);
        for(int i=-3;i<=0;i++)Box(scenery,"Barrier reflective strip",new Vector3(i,.75f,11.15f),new Vector3(.5f,.15f,.04f),EscapeArt.Gold);
        Box(scenery,"Parked car body",new Vector3(7,.55f,33),new Vector3(2.4f,1.1f,4.5f),EscapeArt.Red,true);
        Box(scenery,"Parked car window",new Vector3(7,1.3f,33),new Vector3(2.1f,.45f,2.1f),EscapeArt.Glass);
        Box(scenery,"Concrete cover west",new Vector3(-2.8f,.85f,51),new Vector3(3.2f,1.7f,1.2f),EscapeArt.Concrete,true);
        Box(scenery,"Concrete cover east",new Vector3(3.2f,.85f,57),new Vector3(3.2f,1.7f,1.2f),EscapeArt.Concrete,true);
        Box(scenery,"Switch post",new Vector3(5,1,68),new Vector3(.6f,2,.6f),EscapeArt.Dark,true);
        Box(scenery,"Switch screen",new Vector3(5,1.55f,67.66f),new Vector3(.47f,.5f,.08f),EscapeArt.Light);
        mission.securityGate=EscapeArt.Pivot(root,"Opening security gate",new Vector3(0,2,72));
        Box(mission.securityGate,"Gate collision",Vector3.zero,new Vector3(9,4,.65f),EscapeArt.Dark,true);
        for(int i=-4;i<=4;i++)Box(mission.securityGate,"Gate warning strip",new Vector3(i,0,-.34f),new Vector3(.3f,3,.04f),EscapeArt.Gold);
        Box(scenery,"North boundary",new Vector3(0,1.4f,89),new Vector3(26,2.8f,.5f),EscapeArt.Teal,true);
        // The existing access road joins this block; no separate scene or second player.
        Box(scenery,"Safe courtyard",new Vector3(0,.04f,83),new Vector3(8,.05f,6),EscapeArt.Green);
        Sign(scenery,"SAFE ZONE",new Vector3(0,2.4f,87),.17f);
        Sign(scenery,"NORTH BLOCK",new Vector3(0,3.2f,17.5f),.15f);
        Sign(scenery,"SECURITY CHECKPOINT",new Vector3(0,4.3f,72),.12f);
        for(int z=36;z<=80;z+=11)
        {
            Box(scenery,"Street light pole",new Vector3(-7.5f,1.9f,z),new Vector3(.12f,3.8f,.12f),EscapeArt.Dark);
            Box(scenery,"Street light",new Vector3(-7.1f,3.8f,z),new Vector3(.9f,.15f,.4f),EscapeArt.Gold);
            Box(scenery,"Planter",new Vector3(7.4f,.25f,z+3),new Vector3(.9f,.5f,.9f),EscapeArt.Teal);
            EscapeArt.Part(scenery,"Plant",new Vector3(7.4f,1,z+3),new Vector3(.8f,1.2f,.8f),EscapeArt.Green,PrimitiveType.Sphere);
        }
        mission.cars=new Transform[2];
        for(int i=0;i<2;i++)
        {
            var car=EscapeArt.Pivot(root,"Moving traffic "+i,new Vector3(i*7,0,22+i*5));mission.cars[i]=car;
            // Swept traffic damage is handled by the mission; no moving collider can trap the player.
            Box(car,"Body",new Vector3(0,.55f,0),new Vector3(4.1f,.9f,1.9f),i==0?EscapeArt.Gold:EscapeArt.Teal);
            Box(car,"Cabin",new Vector3(0,1.25f,0),new Vector3(2,.65f,1.7f),EscapeArt.Glass);
            for(int side=-1;side<=1;side+=2)for(int axle=-1;axle<=1;axle+=2)
                EscapeArt.Part(car,"Wheel",new Vector3(axle*1.3f,.35f,side*.95f),new Vector3(.65f,.65f,.18f),EscapeArt.Dark,PrimitiveType.Sphere);
            Box(car,"Headlights",new Vector3(i==0?2.08f:-2.08f,.6f,0),new Vector3(.04f,.2f,1.5f),EscapeArt.Light);
        }
        mission.targetMarker=EscapeArt.Pivot(null,"Mission waypoint",mission.Point(3,17));
        Box(mission.targetMarker,"Waypoint pad",Vector3.zero,new Vector3(1.8f,.04f,1.8f),EscapeArt.Light);
        Box(mission.targetMarker,"Waypoint diamond",new Vector3(0,2.5f,0),new Vector3(.35f,.35f,.35f),EscapeArt.Light).localRotation=Quaternion.Euler(0,0,45);
        StaticBatchingUtility.Combine(scenery.gameObject);
    }
    private static Transform Box(Transform parent,string name,Vector3 pos,Vector3 size,Material material,bool solid=false)=>EscapeArt.Part(parent,name,pos,size,material,PrimitiveType.Cube,solid);
    private static void Sign(Transform parent,string text,Vector3 pos,float size)
    {
        var t=EscapeArt.Pivot(parent,text,pos);var mesh=t.gameObject.AddComponent<TextMesh>();mesh.text=text;mesh.fontSize=64;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.color=new Color(.9f,1,1);t.localRotation=Quaternion.Euler(15,0,0);
    }
}
