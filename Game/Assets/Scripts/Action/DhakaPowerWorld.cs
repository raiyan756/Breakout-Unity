using UnityEngine;

public static class DhakaPowerWorld
{
    public static void Build(DhakaMissionTwo m)
    {
        m.World=new GameObject("Mission 2 - Flooded power district").transform;m.World.position=m.Origin;
        m.Atmosphere=m.World.gameObject.AddComponent<DhakaPowerAtmosphere>();m.Atmosphere.Initialize(m);
        var scenery=EscapeArt.Pivot(m.World,"Power district architecture",Vector3.zero);
        Box(scenery,"Surrounding streets",new Vector3(0,-.4f,44),new Vector3(68,.5f,110),EscapeArt.Concrete);
        Box(scenery,"Continuous walkable ground",new Vector3(0,-.3f,44),new Vector3(26,.6f,94),EscapeArt.Concrete,true);
        Box(scenery,"Utility lane",new Vector3(0,.015f,44),new Vector3(16,.03f,90),EscapeArt.Dark);
        for(int side=-1;side<=1;side+=2)
        {
            Box(scenery,"District boundary",new Vector3(side*12.8f,1.4f,44),new Vector3(.5f,2.8f,93),EscapeArt.Teal,true);
            for(int row=0;row<8;row++)
            {
                float z=row*12;float h=3.2f+(row%3)*.6f;
                Box(scenery,"Industrial service warehouse",new Vector3(side*11,h/2,z),new Vector3(3,h,8),row%2==0?EscapeArt.Dark:EscapeArt.Teal,true);
                Box(scenery,"Dark roof",new Vector3(side*11,h,z),new Vector3(3.2f,.15f,8.2f),EscapeArt.Dark);
                Box(scenery,"Shutter",new Vector3(side*9.45f,1.1f,z),new Vector3(.05f,2,4),EscapeArt.Dark);
                Box(scenery,"Distant block",new Vector3(side*19,h/2,z),new Vector3(9,h,9),EscapeArt.Teal);
                Box(scenery,"Factory chimney",new Vector3(side*19,h+2,z+2),new Vector3(1,5,1),EscapeArt.Dark);
                for(int rib=-2;rib<=2;rib++)Box(scenery,"Warehouse metal rib",new Vector3(side*9.44f,1.6f,z+rib*1.4f),new Vector3(.06f,3,.09f),EscapeArt.Concrete);
                var light=Box(m.World,"Restorable streetlight",new Vector3(side*8.8f,3.5f,z+3),new Vector3(.9f,.15f,.5f),EscapeArt.Dark).GetComponent<Renderer>();m.Lamps.Add(light);
                Box(scenery,"Lamp pole",new Vector3(side*9.1f,1.75f,z+3),new Vector3(.1f,3.5f,.1f),EscapeArt.Dark);
            }
        }
        Box(scenery,"Entry barrier",new Vector3(0,1,0),new Vector3(26,2,.5f),EscapeArt.Teal,true);
        Box(scenery,"Exit boundary",new Vector3(0,1,90),new Vector3(26,2,.5f),EscapeArt.Teal,true);
        m.Water=Box(m.World,"Flooded live crossing",new Vector3(0,.045f,23.5f),new Vector3(15.2f,.05f,7),EscapeArt.Gold).GetComponent<Renderer>();
        for(int i=0;i<8;i++)Box(scenery,"Dry walkway plank",new Vector3(-8.7f,.07f,19+i*1.3f),new Vector3(2,.1f,1.1f),EscapeArt.Concrete);
        m.ElectricArcs=EscapeArt.Pivot(m.World,"Live electrical warning",new Vector3(0,.15f,23.5f));
        for(int i=-3;i<=3;i++)Box(m.ElectricArcs,"Live spark",new Vector3(i*2,.2f,Mathf.Sin(i)*2),new Vector3(.12f,.6f,.12f),EscapeArt.Light).localRotation=Quaternion.Euler(0,0,i%2==0?30:-30);
        Box(scenery,"Fallen cable",new Vector3(3,.12f,23),new Vector3(9,.12f,.12f),EscapeArt.Dark).localRotation=Quaternion.Euler(0,23,0);
        m.Tripwire=EscapeArt.Pivot(m.World,"Pulsing depot tripwire",new Vector3(0,.5f,31.5f));
        Box(m.Tripwire,"Alarm beam",Vector3.zero,new Vector3(7.4f,.08f,.08f),EscapeArt.Red);
        for(int side=-1;side<=1;side+=2){Box(scenery,"Tripwire post",new Vector3(side*3.8f,.6f,31.5f),new Vector3(.22f,1.2f,.22f),EscapeArt.Dark);Box(m.Tripwire,"Alarm beacon",new Vector3(side*3.8f,.25f,0),new Vector3(.25f,.3f,.25f),EscapeArt.Gold);}
        Sign(scenery,"SECURITY LASER / USE SIDE LANE",new Vector3(0,2.1f,30),.09f);
        Sign(scenery,"DANGER / LIVE WATER",new Vector3(0,2.4f,19),.11f);
        Sign(scenery,"DRY PATH",new Vector3(-8.5f,1.8f,18),.09f);
        Box(scenery,"Feeder cabinet",new Vector3(-7,1.2f,15),new Vector3(1.1f,2.4f,.7f),EscapeArt.Teal,true);
        Box(scenery,"Feeder lever",new Vector3(-7,1.5f,14.58f),new Vector3(.55f,.18f,.1f),EscapeArt.Gold);
        Sign(scenery,"FEEDER",new Vector3(-7,2.8f,15),.09f);
        Cover(scenery,-3,10);Cover(scenery,-3,33);Cover(scenery,3,39);Cover(scenery,-3,54);Cover(scenery,3,67);
        m.FuseCrate=EscapeArt.Pivot(m.World,"Replacement fuse crate",new Vector3(6,0,40));
        Box(m.FuseCrate,"Fuse box",new Vector3(0,.5f,0),new Vector3(1.2f,1,1.2f),EscapeArt.Teal);
        Box(m.FuseCrate,"Replacement fuse",new Vector3(0,1.15f,0),new Vector3(.65f,.25f,.3f),EscapeArt.Light);
        Sign(scenery,"MAINTENANCE / FUSES",new Vector3(4,2.7f,43),.11f);
        Box(scenery,"Generator body",new Vector3(0,1.1f,62),new Vector3(3.3f,2.2f,3.4f),EscapeArt.Teal,true);
        Box(scenery,"Generator service panel",new Vector3(0,1.2f,60.24f),new Vector3(1.4f,1.2f,.1f),EscapeArt.Dark);
        m.PowerIndicator=Box(m.World,"Power status",new Vector3(0,1.5f,60.15f),new Vector3(.6f,.35f,.08f),EscapeArt.Red).GetComponent<Renderer>();
        m.GeneratorRotor=EscapeArt.Pivot(m.World,"Generator fan",new Vector3(0,1.2f,63.75f));
        Box(m.GeneratorRotor,"Fan horizontal",Vector3.zero,new Vector3(1.4f,.16f,.08f),EscapeArt.Gold);Box(m.GeneratorRotor,"Fan vertical",Vector3.zero,new Vector3(.16f,1.4f,.08f),EscapeArt.Gold);
        Sign(scenery,"NORTH GRID / GENERATOR",new Vector3(0,3.2f,63),.12f);
        for(int side=-1;side<=1;side+=2)
        {
            Box(scenery,"Transformer tank",new Vector3(side*6,1.7f,72.5f),new Vector3(2.3f,3.4f,2.5f),EscapeArt.Teal,true);
            for(int coil=0;coil<3;coil++)Box(scenery,"Transformer insulator",new Vector3(side*6+(coil-1)*.6f,3.7f,72.5f),new Vector3(.3f,.9f,.3f),EscapeArt.Gold);
            Box(scenery,"Cable gantry upright",new Vector3(side*8,3.5f,47),new Vector3(.3f,7,.3f),EscapeArt.Dark);
            Box(scenery,"Danger drum",new Vector3(side*7.5f,.6f,10),new Vector3(.8f,1.2f,.8f),EscapeArt.Red);
        }
        Box(scenery,"Overhead service pipe",new Vector3(0,6.7f,47),new Vector3(16,.25f,.3f),EscapeArt.Teal);
        for(int z=4;z<76;z+=9)Box(scenery,"Rain puddle",new Vector3(z%2==0?6:-6,.045f,z),new Vector3(2.1f,.035f,1.2f),EscapeArt.Glass);
        m.Gate=EscapeArt.Pivot(m.World,"Powered exit gate",new Vector3(0,2,77));
        Box(m.Gate,"Powered gate collision",Vector3.zero,new Vector3(9,4,.65f),EscapeArt.Dark,true);
        for(int x=-4;x<=4;x++)Box(m.Gate,"Gate stripe",new Vector3(x,0,-.34f),new Vector3(.3f,3,.04f),EscapeArt.Gold);
        for(int side=-1;side<=1;side+=2)Box(scenery,"Exit fence",new Vector3(side*9,2,77),new Vector3(9,4,.65f),EscapeArt.Teal,true);
        Box(scenery,"Powered safe zone",new Vector3(0,.05f,85),new Vector3(8,.07f,6),EscapeArt.Green);
        Sign(scenery,"DISTRICT EXIT",new Vector3(0,2.4f,88),.13f);
        StaticBatchingUtility.Combine(scenery.gameObject);
    }
    private static void Cover(Transform root,float x,float z)
    {
        Box(root,"Concrete utility cover",new Vector3(x,.85f,z),new Vector3(3,1.7f,1.3f),EscapeArt.Concrete,true);
        Box(root,"Cover safety stripe",new Vector3(x,1.4f,z-.67f),new Vector3(2.7f,.2f,.04f),EscapeArt.Gold);
    }
    private static Transform Box(Transform root,string name,Vector3 position,Vector3 size,Material material,bool solid=false)=>EscapeArt.Part(root,name,position,size,material,PrimitiveType.Cube,solid);
    private static void Sign(Transform root,string text,Vector3 position,float size)
    {
        var t=EscapeArt.Pivot(root,text,position);var mesh=t.gameObject.AddComponent<TextMesh>();mesh.text=text;mesh.fontSize=64;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.color=new Color(.9f,1,1);t.localRotation=Quaternion.Euler(15,0,0);
    }
}
