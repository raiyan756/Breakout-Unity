using UnityEngine;

public static class EscapeWorld
{
    public static void Build(EscapeMission game)
    {
        var world=new GameObject("Old Dhaka / airfield").transform;
        Box(world,"Ground",new Vector3(0,-.3f,40),new Vector3(55,.6f,125),EscapeArt.Concrete,true);
        Box(world,"Road",new Vector3(0,.015f,38),new Vector3(16,.03f,122),EscapeArt.Dark);
        for(int z=-10;z<100;z+=5)Box(world,"Road dash",new Vector3(0,.04f,z),new Vector3(.13f,.02f,2),EscapeArt.Gold);
        for(int side=-1;side<=1;side+=2)
        {
            Box(world,"Boundary",new Vector3(side*26,3,40),new Vector3(1,6,126),EscapeArt.Dark,true);
            for(int row=0;row<5;row++)
            {
                float z=-3+row*12;float height=5+(row%3)*1.4f;
                Box(world,"Old city facade",new Vector3(side*22,height/2,z),new Vector3(7,height,10),row%2==0?EscapeArt.Teal:EscapeArt.Concrete,true);
                Box(world,"Shop shutter",new Vector3(side*18.45f,1.5f,z),new Vector3(.12f,2.5f,5),EscapeArt.Dark);
                for(int floor=0;floor<2;floor++)for(int pane=0;pane<3;pane++)Box(world,"Warm window",new Vector3(side*18.4f,3.2f+floor*1.5f,z-3+pane*2.5f),new Vector3(.12f,.7f,1.1f),EscapeArt.Gold);
                for(int stripe=0;stripe<8;stripe++)Box(world,"Striped shop awning",new Vector3(side*17.6f,2.8f,z-3.5f+stripe),new Vector3(2,.12f,.85f),stripe%2==0?EscapeArt.Red:EscapeArt.Concrete);
                Box(world,"Roof water tank",new Vector3(side*22,height+1,z),new Vector3(2,2,2),EscapeArt.Dark);
                var pole=Box(world,"Streetlight",new Vector3(side*11,2.7f,z+4),new Vector3(.12f,5.4f,.12f),EscapeArt.Dark);
                Box(world,"Lamp",new Vector3(side*10.5f,5.4f,z+4),new Vector3(1.1f,.18f,.5f),EscapeArt.Gold);
                Box(world,"Tree trunk",new Vector3(side*15,1,z+4),new Vector3(.25f,2,.25f),EscapeArt.Dark);
                EscapeArt.Part(world,"Tree crown",new Vector3(side*15,3,z+4),new Vector3(2.4f,2.7f,2.2f),EscapeArt.Green,PrimitiveType.Sphere);
            }
        }
        // Low cover leaves the player and approaching enemies visible from the chase camera.
        foreach(var pos in new[]{new Vector3(-5,0,18),new Vector3(5,0,26),new Vector3(-4,0,35),new Vector3(6,0,42)})
        {
            Box(world,"Cargo cover",pos+Vector3.up*.7f,new Vector3(3,1.4f,1.5f),EscapeArt.Teal,true);
            for(int i=-1;i<=1;i++)Box(world,"Cargo rib",pos+new Vector3(i*.9f,.75f,-.78f),new Vector3(.1f,1.2f,.06f),EscapeArt.Gold);
        }
        Box(world,"Abandoned car",new Vector3(10,.6f,21),new Vector3(2.2f,1.2f,4.7f),EscapeArt.Red,true);
        Box(world,"Car glass",new Vector3(10,1.4f,21),new Vector3(1.9f,.5f,2),EscapeArt.Glass);
        Box(world,"Terminal base",game.GatePoint+new Vector3(2,1,0),new Vector3(.7f,2,.7f),EscapeArt.Dark,true);
        Box(world,"Terminal screen",game.GatePoint+new Vector3(2,1.55f,-.38f),new Vector3(.55f,.5f,.1f),EscapeArt.Light);
        game.gate=EscapeArt.Pivot(world,"Retracting airfield gate",new Vector3(0,1.7f,52));
        Box(game.gate,"Gate",Vector3.zero,new Vector3(20,3.4f,.6f),EscapeArt.Dark,true);
        for(int x=-9;x<=9;x+=2)Box(game.gate,"Hazard marking",new Vector3(x,0,-.34f),new Vector3(.7f,2.6f,.04f),EscapeArt.Gold).localRotation=Quaternion.Euler(0,0,-25);
        Box(world,"Gate wall L",new Vector3(-20,2,52),new Vector3(20,4,.6f),EscapeArt.Concrete,true);
        Box(world,"Gate wall R",new Vector3(20,2,52),new Vector3(20,4,.6f),EscapeArt.Concrete,true);
        Box(world,"Hangar left",new Vector3(-9,4,84),new Vector3(1,8,19),EscapeArt.Teal,true);
        Box(world,"Hangar right",new Vector3(9,4,84),new Vector3(1,8,19),EscapeArt.Teal,true);
        Box(world,"Hangar rear",new Vector3(0,4,94),new Vector3(19,8,1),EscapeArt.Teal,true);
        for(int z=65;z<95;z+=5)for(int side=-1;side<=1;side+=2)EscapeArt.Part(world,"Runway beacon",new Vector3(side*7,.15f,z),new Vector3(.3f,.25f,.3f),EscapeArt.Light,PrimitiveType.Sphere);
        game.parkedPlane=EscapeArt.Pivot(world,"Hangar aircraft",game.PlanePoint+Vector3.up*1.1f);EscapeArt.Jet(game.parkedPlane,false);
        if(game.bridge==null){game.player=new GameObject("Player / Rafi").AddComponent<EscapeActor>();game.player.transform.position=new Vector3(0,0,-7);}
        else game.player=game.bridge.city.player.gameObject.AddComponent<EscapeActor>();
        game.player.Initialize(game,false,false,false);
        game.SpawnEnemy(new Vector3(0,0,6),false);
        game.SpawnEnemy(new Vector3(4,0,29),true);
        game.SpawnEnemy(new Vector3(-5,0,45),true,true);
        game.SpawnEnemy(new Vector3(5,0,47),true,true);
        var ally=EscapeArt.Pivot(world,"Ally / mechanic",game.AllyPoint);EscapeArt.Person(ally,false,out var ignored,out var weapon);
        EscapeArt.Marker(game.AllyPoint,EscapeArt.Green,"Ally marker");
        Box(world,"Medical parcel",game.ParcelPoint+Vector3.up*.5f,new Vector3(.9f,1,.7f),EscapeArt.Green,true);
        Box(world,"Medical cross",game.ParcelPoint+new Vector3(0,.55f,-.37f),new Vector3(.55f,.14f,.04f),EscapeArt.Light);
        Box(world,"Medical cross",game.ParcelPoint+new Vector3(0,.55f,-.37f),new Vector3(.14f,.55f,.04f),EscapeArt.Light);
        game.Drop(new Vector3(-8,.25f,23),EscapeLootKind.Health);game.Drop(new Vector3(8,.25f,43),EscapeLootKind.Health);
        game.Drop(new Vector3(-7,.25f,38),EscapeLootKind.Ammo);
        // A continuous skyline provides altitude and speed references during the air battle.
        var city=new GameObject("Flight skyline").transform;
        Box(city,"River",new Vector3(-120,-.2f,1100),new Vector3(95,.3f,2200),EscapeArt.Glass);
        Box(city,"City terrain",new Vector3(40,-1,1100),new Vector3(240,1,2200),EscapeArt.Concrete);
        for(int z=140;z<2200;z+=55)
        {
            Box(city,"Avenue",new Vector3(30,.01f,z),new Vector3(220,.05f,12),EscapeArt.Dark);
            for(int x=-60;x<140;x+=30)
            {
                float h=8+Mathf.Abs((x*17+z*13)%23);
                Box(city,"Skyline tower",new Vector3(x,h/2,z+22),new Vector3(14,h,18),((x+z)%3==0)?EscapeArt.Teal:EscapeArt.Dark);
                for(int floor=4;floor<h;floor+=5)Box(city,"Window ribbon",new Vector3(x,floor,z+12.8f),new Vector3(10,1,.1f),EscapeArt.Gold);
            }
        }
        if(game.bridge!=null)
        {
            Vector3 offset=game.bridge.DistrictOffset;world.position=offset;city.position=offset;
            foreach(var enemy in game.enemies){enemy.transform.position+=offset;enemy.spawn+=offset;}
            foreach(var item in game.loot){item.original+=offset;item.transform.position+=offset;}
            game.GatePoint+=offset;game.PlanePoint+=offset;game.AllyPoint+=offset;game.ParcelPoint+=offset;
            game.view=Camera.main;game.player.model.gameObject.SetActive(false);return;
        }
        var camera=new GameObject("Action camera");game.view=camera.AddComponent<Camera>();camera.tag="MainCamera";camera.AddComponent<AudioListener>();
        game.view.orthographic=true;game.view.orthographicSize=13;game.view.nearClipPlane=.15f;game.view.farClipPlane=450;game.view.backgroundColor=new Color(.24f,.35f,.43f);
        camera.transform.position=game.player.transform.position+new Vector3(0,19,-13);camera.transform.rotation=Quaternion.Euler(55,0,0);
        var sun=new GameObject("Sunset").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.3f;sun.color=new Color(1,.83f,.65f);sun.transform.rotation=Quaternion.Euler(42,-25,0);sun.shadows=LightShadows.Soft;
        RenderSettings.ambientLight=new Color(.55f,.65f,.72f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.24f,.35f,.43f);RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=170;RenderSettings.fogEndDistance=420;
    }
    private static Transform Box(Transform parent,string name,Vector3 position,Vector3 size,Material material,bool solid=false)=>EscapeArt.Part(parent,name,position,size,material,PrimitiveType.Cube,solid);
}
