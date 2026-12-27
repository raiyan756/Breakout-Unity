using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class BreakoutWorld : MonoBehaviour
{
    public Material Cream,Coral,Teal,Sand,Wood,Leaf,Slate,White,Paving,Gold,Skin;
    private BreakoutMission mission;private readonly List<Material> owned=new List<Material>();
    public void Build(BreakoutMission m)
    {
        mission=m;Cream=Mat(new Color(.89f,.83f,.68f));Coral=Mat(new Color(.78f,.36f,.24f));Teal=Mat(new Color(.12f,.49f,.49f));Sand=Mat(new Color(.68f,.55f,.37f));Wood=Mat(new Color(.35f,.24f,.15f));Leaf=Mat(new Color(.27f,.46f,.19f));Slate=Mat(new Color(.31f,.39f,.43f));White=Mat(new Color(.94f,.91f,.82f));Gold=Mat(new Color(.9f,.62f,.23f));Skin=Mat(new Color(.67f,.42f,.25f));
        Paving=Mat(Color.white);Paving.mainTexture=Resources.Load<Texture2D>("Breakout/Paving");if(Paving.mainTexture!=null)Paving.mainTexture.wrapMode=TextureWrapMode.Repeat;
        m.World=new GameObject("Breakout coastal quarter").transform;m.World.position=m.campaign.Origin;m.campaign.missionOneWorld=m.World;
        var r=EscapeArt.Pivot(m.World,"Market architecture",Vector3.zero);
        Box(r,"Coastal quarter foundation",new Vector3(0,-.5f,72),new Vector3(100,.6f,180),Sand);
        Box(r,"Continuous collision paving",new Vector3(0,-.3f,72),new Vector3(40,.6f,148),Cream,true);
        // Quad UVs repeat the hand-painted paving without stretching the stone scale.
        var floor=new GameObject("Limestone paving");floor.transform.SetParent(r,false);var mesh=new Mesh{vertices=new[]{new Vector3(-20,.015f,-2),new Vector3(-20,.015f,146),new Vector3(20,.015f,146),new Vector3(20,.015f,-2)},uv=new[]{Vector2.zero,new Vector2(0,37),new Vector2(10,37),new Vector2(10,0)},triangles=new[]{0,1,2,0,2,3}};mesh.RecalculateNormals();floor.AddComponent<MeshFilter>().sharedMesh=mesh;floor.AddComponent<MeshRenderer>().sharedMaterial=Paving;
        for(int side=-1;side<=1;side+=2){
            Box(r,"Quarter wall",new Vector3(side*20,1.6f,72),new Vector3(.45f,3.2f,148),Cream,true);
            for(int row=0;row<12;row++)Facade(r,side,6+row*12,row);
            for(int row=0;row<8;row++)Tree(r,side*16,10+row*17);
        }
        for(int side=-1;side<=1;side+=2){Facade(r,side,5,0,11);Facade(r,side,17,1,11);Planter(r,side*12,96,4);Planter(r,side*13,112,4);}
        Box(r,"Entry wall",new Vector3(0,1.5f,-1),new Vector3(40,3,.5f),Cream,true);
        Box(r,"North boundary",new Vector3(0,1.5f,145),new Vector3(40,3,.5f),Cream,true);
        // Route choice: middle market building separates traffic from the shutter alley.
        var market=EscapeArt.Pivot(r,"Central market building",Vector3.zero);market.gameObject.AddComponent<BreakoutOccluder>();
        Box(market,"Market block",new Vector3(0,2.3f,39),new Vector3(13,4.6f,23),Cream,true);
        Roof(market,0,4.65f,39,14,24);for(int side=-1;side<=1;side+=2){Awning(market,side*7.4f,2.7f,38,2.5f,7);Window(market,side*6.56f,2.2f,33,side);Window(market,side*6.56f,2.2f,45,side);}
        Box(r,"Traffic lane",new Vector3(12,.035f,39),new Vector3(12,.03f,22),Slate);
        for(int z=31;z<49;z+=3)Box(r,"Crossing mark",new Vector3(12,.06f,z),new Vector3(5,.02f,.7f),White);
        m.Shutter=Box(m.World,"Alley shutter",new Vector3(-12,2,36),new Vector3(15,4,.4f),Teal,true);
        for(int i=-4;i<=4;i++)Box(m.Shutter,"Shutter slat",new Vector3(i*.1f,0,-.55f),new Vector3(.015f,1,.03f),Cream);
        Box(r,"Alley control",new Vector3(-14.4f,.85f,29),new Vector3(.65f,1.7f,.45f),Teal,true);Box(r,"Alley button",new Vector3(-14.4f,1.2f,28.75f),new Vector3(.3f,.3f,.05f),Gold);
        m.campaign.barrier=Box(r,"Low entry barrier",new Vector3(-1.5f,.45f,11.5f),new Vector3(5,.9f,.6f),Coral,true);
        for(int z=18;z<73;z+=18){Stall(r,-16,z);Stall(r,16,z+5);}
        Planter(r,-3,56,3);Planter(r,3,64,3);Planter(r,-4,93,3);Planter(r,5,109,3);
        Box(r,"Gate terminal",new Vector3(6,1,70),new Vector3(.8f,2,.6f),Teal,true);Box(r,"Terminal light",new Vector3(6,1.6f,69.65f),new Vector3(.5f,.5f,.1f),Gold);
        for(int s=-1;s<=1;s+=2){
            float x=16.4f*s;
            Box(r,"Lookout station",new Vector3(x,4.15f,78),new Vector3(4.4f,2.1f,1.62f),Cream);
            Box(r,"Lookout glazing",new Vector3(x,4.38f,77.16f),new Vector3(3.9f,.85f,.09f),Teal);
            Box(r,"Lookout roof",new Vector3(x,5.32f,78),new Vector3(4.88f,.29f,2.38f),Slate);
            for(int k=-1;k<=1;k++)Box(r,"Upright",new Vector3(x+k*1.25f,4.38f,77.08f),new Vector3(.13f,1,.14f),Cream);
            Box(r,"Beacon",new Vector3(x+1,5.82f,78),new Vector3(.29f,.87f,.29f),Gold);
            WorldModels.Place(m.World,"construction-barrier",new Vector3(s*11,0,77.62f),new Vector3(.45f,1.28f,2.42f),90);
        }
        Arch(r,78);m.Gate=Gate(m.World,"Courtyard gate",78,12);m.ExitGate=Gate(m.World,"Exit gate",122,16);Arch(r,122);
        for(int side=-1;side<=1;side+=2){Box(r,"Gate side wall",new Vector3(side*13,1.7f,78),new Vector3(14,3.4f,.8f),Cream,true);Box(r,"Exit side wall",new Vector3(side*14,1.7f,122),new Vector3(12,3.4f,.8f),Cream,true);}
        for(int i=0;i<24;i++){float a=i*Mathf.PI*2/24;Box(r,"Courtyard compass",new Vector3(Mathf.Sin(a)*6,.04f,103+Mathf.Cos(a)*6),new Vector3(.25f,.03f,.85f),i%2==0?Coral:Sand).localRotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0);}
        Box(r,"Exit crossing",new Vector3(0,.03f,131),new Vector3(36,.03f,6),Slate);for(int z=129;z<=133;z+=2)Box(r,"Exit zebra",new Vector3(0,.06f,z),new Vector3(7,.03f,.8f),White);
        for(int z=7;z<143;z+=15){Lamp(r,-9,z);Lamp(r,9,z+4);}
        m.Traffic=new Transform[3];for(int i=0;i<3;i++)m.Traffic[i]=Van(m.World,i);
        m.campaign.cars=m.Traffic;m.campaign.securityGate=m.Gate;
        m.campaign.targetMarker=EscapeArt.Pivot(null,"Objective chevron",m.Point(0,15));for(int i=0;i<2;i++){var arrow=Box(m.campaign.targetMarker,"Chevron",new Vector3(i==0?-.22f:.22f,.12f,0),new Vector3(.55f,.06f,.13f),Gold);arrow.localRotation=Quaternion.Euler(0,i==0?-35:35,0);}
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<8;j++){
                float z=5+j*17;
                WorldModels.Place(m.World,"light-curved",new Vector3(side*19,.05f,z),new Vector3(.36f,4.4f,1.56f),side*90);
                if(j%2==1)WorldModels.Place(m.World,"water-tower",new Vector3(side*27,0,z),new Vector3(4.6f,11,4.6f),27);
            }
            WorldModels.Place(m.World,"detail-parasol-a",new Vector3(16*side,.02f,18+(side>0?5:0)),new Vector3(3.7f,3.55f,3.7f),side*14);
            WorldModels.Place(m.World,"building-p",new Vector3(11*side,0,155),new Vector3(19,9,14),180);
            for(int k=0;k<3;k++)WorldModels.Place(m.World,"solar-panel-landscape",new Vector3(3.2f*side,4.91f,31+k*6),new Vector3(4.3f,1,3.2f),0);
        }
        IslandLook.City(market,r);
        StaticBatchingUtility.Combine(r.gameObject);
    }
    public void Apply(){RenderSettings.fog=false;RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.69f,.73f,.76f);mission.Game.view.backgroundColor=new Color(.55f,.76f,.85f);foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.type==LightType.Directional){RenderSettings.sun=l;l.color=new Color(1,.93f,.81f);l.intensity=1.02f;l.shadows=LightShadows.Soft;l.shadowStrength=.76f;l.transform.rotation=Quaternion.Euler(48,-32,0);}}
    public void StyleActor(EscapeActor actor)
    {
        if(!actor.enemy){var badge=actor.model.Find("Rescue Ace patch");if(badge==null){badge=EscapeArt.Part(actor.model,"Rescue Ace patch",new Vector3(-.28f,1.43f,.23f),new Vector3(.17f,.21f,.06f),Gold);EscapeArt.Part(badge,"Rescue wing",new Vector3(0,0,.6f),new Vector3(.8f,.22f,.3f),White);}badge.gameObject.SetActive(mission.State.lifelineBestRank==3);}
        foreach(var r in actor.model.GetComponentsInChildren<Renderer>(true)){var mat=r.sharedMaterial;if(mat==EscapeArt.Light)r.sharedMaterial=White;else if(mat==EscapeArt.Teal)r.sharedMaterial=Teal;else if(mat==EscapeArt.Red)r.sharedMaterial=Coral;else if(mat==EscapeArt.Dark)r.sharedMaterial=r.name.Contains("Hair")||r.name.Contains("Boot")||r.name.Contains("Beard")?Wood:Slate;else if(mat==EscapeArt.Concrete)r.sharedMaterial=Cream;else if(mat==EscapeArt.Skin)r.sharedMaterial=Skin;}
    }
    public static void Armor(Transform root,BreakoutWorld art){EscapeArt.Part(root,"Captain shoulder plates",new Vector3(0,1.55f,0),new Vector3(.95f,.2f,.5f),art.Slate,PrimitiveType.Capsule);EscapeArt.Part(root,"Captain chest armor",new Vector3(0,1.22f,.24f),new Vector3(.6f,.5f,.14f),art.Gold);}
    private Material Mat(Color c){var m=new Material(EscapeArt.Concrete);m.DisableKeyword("_EMISSION");m.color=c;m.SetFloat("_Smoothness",.18f);owned.Add(m);return m;}
    private Transform Box(Transform r,string n,Vector3 p,Vector3 s,Material mat,bool solid=false)=>EscapeArt.Part(r,n,p,s,mat,PrimitiveType.Cube,solid);
    private void Roof(Transform r,float x,float y,float z,float w,float d){Box(r,"Terracotta roof",new Vector3(x,y,z),new Vector3(w,.25f,d),Coral);for(int i=0;i<Mathf.CeilToInt(w);i++)Box(r,"Roof tile ridge",new Vector3(x-w/2+i,y+.16f,z),new Vector3(.12f,.1f,d),Sand);}
    private void Facade(Transform r,int side,float z,int row,float inset=0){r=EscapeArt.Pivot(r,"Building facade",Vector3.zero);r.gameObject.AddComponent<BreakoutOccluder>();float x=side*(23-inset);float h=4.4f+(row%3)*.45f;Box(r,"Cream stucco facade",new Vector3(x,h/2,z),new Vector3(8,h,10),row%3==0?Coral:Cream,true);Roof(r,x,h,z,8.5f,10.5f);Box(r,"Stone cornice",new Vector3(x,h-.3f,z),new Vector3(8.25f,.2f,10.2f),White);Window(r,side*(18.94f-inset),2.6f,z-2.6f,side);Window(r,side*(18.94f-inset),2.6f,z+2.6f,side);Box(r,"Shop doorway",new Vector3(side*(18.93f-inset),1.25f,z),new Vector3(.12f,2.5f,1.8f),Teal);Awning(r,side*(18-inset),2.7f,z,2,7);}
    private void Window(Transform r,float x,float y,float z,int side){Box(r,"Window frame",new Vector3(x,y,z),new Vector3(.14f,1.6f,1.5f),White);Box(r,"Turquoise shutters",new Vector3(x-side*.1f,y,z),new Vector3(.15f,1.35f,1.25f),Teal);for(int i=0;i<5;i++)Box(r,"Shutter louver",new Vector3(x-side*.19f,y-.5f+i*.25f,z),new Vector3(.04f,.05f,1.2f),Cream);}
    private void Awning(Transform r,float x,float y,float z,float w,float length){for(int i=0;i<7;i++){var t=Box(r,"Striped canvas",new Vector3(x,y,z-length/2+(i+.5f)*length/7),new Vector3(w,.12f,length/7),i%2==0?Coral:White);t.localRotation=Quaternion.Euler(0,0,x>0?-10:10);Box(r,"Canvas scallop",new Vector3(x+(x>0?-1:1)*w/2,y-.2f,z-length/2+(i+.5f)*length/7),new Vector3(.1f,.35f,length/7),i%2==0?Coral:White);}}
    private void Planter(Transform r,float x,float z,float width){WorldModels.Place(mission.World,"grass_leafsLarge",new Vector3(x,1.45f,z),new Vector3(width,1.1f,1.62f),0,0xe2dc8c);Box(r,"Terracotta cover",new Vector3(x,.7f,z),new Vector3(width,1.4f,1.2f),Coral,true);Box(r,"Planter rim",new Vector3(x,1.4f,z),new Vector3(width+.15f,.15f,1.35f),Cream);for(int i=0;i<5;i++){EscapeArt.Part(r,"Planter foliage",new Vector3(x-width*.4f+i*width*.2f,1.55f,z),new Vector3(.65f,.55f,.7f),Leaf,PrimitiveType.Sphere);EscapeArt.Part(r,"Flowers",new Vector3(x-width*.4f+i*width*.2f,1.8f,z+.18f),Vector3.one*.2f,i%2==0?Gold:Coral,PrimitiveType.Sphere);}}
    private void Tree(Transform r,float x,float z){
        WorldModels.Place(mission.World,"tree_palmDetailedTall",new Vector3(x,0,z),new Vector3(4.9f,6.3f,4.9f),z*29,0xffe597);
        WorldModels.Place(mission.World,"plant_bushDetailed",new Vector3(x,.01f,z+1),new Vector3(1.84f,1.05f,1.8f),z*4,0xffde70);
        WorldModels.Contact(mission.World,new Vector3(x,.061f,z),4,3);
    }
    private void Stall(Transform r,float x,float z){Box(r,"Market stall",new Vector3(x,.55f,z),new Vector3(2,1.1f,3.2f),Wood);Awning(r,x,2.7f,z,2.3f,3.6f);for(int side=-1;side<=1;side+=2)Box(r,"Stall pole",new Vector3(x+side*.9f,1.4f,z+1.5f),new Vector3(.1f,2.8f,.1f),Wood);for(int i=0;i<9;i++)EscapeArt.Part(r,"Fruit",new Vector3(x+(i%3-1)*.5f,1.22f,z+(i/3-1)*.65f),Vector3.one*.32f,i%2==0?Gold:Coral,PrimitiveType.Sphere);}
    private void Lamp(Transform r,float x,float z){Box(r,"Lamp post",new Vector3(x,1.65f,z),new Vector3(.1f,3.3f,.1f),Slate);Box(r,"Lantern frame",new Vector3(x,3.3f,z),new Vector3(.45f,.65f,.45f),Wood);Box(r,"Lantern glass",new Vector3(x,3.3f,z),new Vector3(.35f,.48f,.48f),Gold);}
    private void Arch(Transform r,float z){r=EscapeArt.Pivot(r,"Courtyard arch",Vector3.zero);for(int side=-1;side<=1;side+=2)Box(r,"Gate pier",new Vector3(side*6,2.5f,z),new Vector3(1.8f,5,1.8f),Cream).gameObject.AddComponent<BreakoutOccluder>();
        var crown=EscapeArt.Pivot(r,"Arch crown",Vector3.zero);
        crown.gameObject.AddComponent<BreakoutOccluder>();
        for(int i=0;i<12;i++){float a=i*Mathf.PI/11;var t=Box(crown,"Arch voussoir",new Vector3(Mathf.Cos(a)*5.6f,4+Mathf.Sin(a)*2.4f,z),new Vector3(1.6f,.85f,1.7f),Cream);t.localRotation=Quaternion.Euler(0,0,(a-Mathf.PI/2)*Mathf.Rad2Deg);}}
    private Transform Gate(Transform r,string n,float z,float width){var gate=EscapeArt.Pivot(r,n,new Vector3(0,2,z));var collision=Box(gate,"Gate collision",Vector3.zero,new Vector3(width,4,.35f),Teal,true);collision.GetComponent<Renderer>().enabled=false;for(int i=0;i<=width;i++)Box(gate,"Ironwork",new Vector3(i-width/2,0,0),new Vector3(.12f,4,.12f),Teal);Box(gate,"Gate rail",new Vector3(0,1,0),new Vector3(width,.14f,.14f),Teal);return gate;}
    private Transform Van(Transform r,int i){var t=EscapeArt.Pivot(r,"Delivery traffic",Vector3.zero);Box(t,"Van body",new Vector3(0,.85f,0),new Vector3(4.3f,1.5f,1.9f),i%2==0?White:Coral);Box(t,"Cabin",new Vector3(1.25f,1.7f,0),new Vector3(1.4f,.75f,1.8f),i%2==0?White:Coral);Box(t,"Windshield",new Vector3(1.98f,1.7f,0),new Vector3(.04f,.5f,1.5f),Teal);for(int x=-1;x<=1;x+=2)for(int side=-1;side<=1;side+=2)EscapeArt.Part(t,"Wheel",new Vector3(x*1.3f,.4f,side*.95f),new Vector3(.7f,.7f,.2f),Slate,PrimitiveType.Sphere);return t;}
    private void OnDestroy(){foreach(var m in owned)Destroy(m);}
}
