using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Own bright palette; never mutates the earlier missions' shared materials.
public sealed class DhakaAirfieldWorld : MonoBehaviour
{
    private DhakaMissionThree mission;
    private readonly List<Material> materials=new List<Material>();
    private readonly Dictionary<Renderer,Material> recolored=new Dictionary<Renderer,Material>();
    public Material Sand,Grass,White,Blue,Orange,Silver;
    public Transform FlightGround,LandingRunway,RadarRoute,SupplyRing;
    private readonly Transform[] canyon=new Transform[44];
    public void CanyonPass(float distance){
        for(int k=0;k<canyon.Length;k++){
            var wall=canyon[k];
            float along=750+(k/2)*38;
            float ahead=along-distance;
            bool visible=ahead<370&&ahead> -28;
            if(wall.gameObject.activeSelf!=visible)wall.gameObject.SetActive(visible);
            if(!visible)continue;
            int side=k%2==0?1:-1;
            wall.localPosition=new Vector3(Mathf.Sin((along-750)*.008f)*28+side*87,-6,ahead);
        }
    }
    private Light sun;private Color sunColor;private float sunIntensity;private bool active;
    private readonly Dictionary<Transform,Vector3> landscapeProps=new Dictionary<Transform,Vector3>();
    public void Build(DhakaMissionThree owner)
    {
        mission=owner;Sand=Mat(new Color(.6f,.58f,.5f));Grass=Mat(new Color(.37f,.63f,.29f));White=Mat(new Color(.95f,.95f,.84f));Blue=Mat(new Color(.28f,.66f,.85f));Orange=Mat(new Color(1,.6f,.19f));Silver=Mat(new Color(.42f,.51f,.6f));
        mission.World=new GameObject("Mission 10 - Daylight airfield").transform;mission.World.position=mission.Origin;
        var root=EscapeArt.Pivot(mission.World,"Sunny airfield scenery",Vector3.zero);
        Box(root,"Meadow",new Vector3(0,-.4f,120),new Vector3(800,.6f,600),Grass);
        WorldModels.Finish(Box(root,"Apron",new Vector3(0,-.3f,55),new Vector3(29,.6f,118),Sand,true),10,0xa39e90);
        Box(root,"Runway",new Vector3(0,-.15f,210),new Vector3(20,.25f,240),Silver);
        for(int z=100;z<330;z+=12)Box(root,"Runway marking",new Vector3(0,.02f,z),new Vector3(.5f,.04f,5),White);
        for(int side=-1;side<=1;side+=2){
            Box(root,"Apron stripe",new Vector3(8*side,.017f,53),new Vector3(.18f,.023f,103),Orange);
            Box(root,"Runway edge",new Vector3(9*side,.017f,214),new Vector3(.21f,.025f,224),White);
            for(int i=0;i<18;i++){
                float z=i*6+3;
                Box(root,"Bay line",new Vector3(side*11,.02f,z),new Vector3(5,.03f,.15f),White);
                Box(root,"Edge lamp",new Vector3(side*12,.55f,109+i*12),new Vector3(.5f,1.1f,.5f),Orange);
            }
            for(int i=0;i<5;i++)
                Box(root,"Runway threshold",new Vector3(side*(i+1)*1.55f,.034f,119),new Vector3(.8f,.03f,9),White);
        }
        for(int side=-1;side<=1;side+=2){
            Box(root,"Apron boundary",new Vector3(side*14.5f,1,55),new Vector3(.3f,2,116),White,true);
            for(int row=0;row<6;row++){
                float z=10+row*18;
                Box(root,"Blue hangar",new Vector3(side*22,3.5f,z),new Vector3(12,7,13),row%2==0?Blue:White);
                Box(root,"Curved hangar roof",new Vector3(side*22,7,z),new Vector3(13,3,14),White,false,PrimitiveType.Sphere);
                Box(root,"Hangar door",new Vector3(side*15.9f,2.5f,z),new Vector3(.1f,5,8),Silver);
                for(int w=-2;w<=2;w++)Box(root,"Window",new Vector3(side*15.8f,5.9f,z+w*2),new Vector3(.12f,.6f,1),Blue);
                Box(root,"Tree trunk",new Vector3(side*34,2,z),new Vector3(.7f,4,.7f),Sand);
                Box(root,"Tree crown",new Vector3(side*34,5,z),new Vector3(5,5,5),Grass,false,PrimitiveType.Sphere);
            }
        }
        Box(root,"Start fence",new Vector3(0,1,0),new Vector3(29,2,.4f),White,true);
        foreach(int z in new[]{12,35,63,77}){Box(root,"Yellow cargo cover",new Vector3(-3,.85f,z),new Vector3(3,1.7f,1.4f),Orange,true);Box(root,"White cargo cover",new Vector3(3,.85f,z+5),new Vector3(3,1.7f,1.4f),White,true);}
        Box(root,"Access card pedestal",new Vector3(6,.5f,55),new Vector3(1,1,1),Blue);
        mission.Card=Box(mission.World,"Hangar access card",new Vector3(6,1.2f,55),new Vector3(.6f,.12f,.4f),Orange);
        Box(root,"Runway terminal",new Vector3(6,1.2f,88),new Vector3(1,2.4f,.6f),Blue,true);
        Sign(root,"HANGAR ACCESS",new Vector3(5,3,56));Sign(root,"RUNWAY CONTROL",new Vector3(5,3,89));Sign(root,"EAST AIRFIELD",new Vector3(0,3,8));
        mission.Gate=Box(mission.World,"Runway gate",new Vector3(0,2,92),new Vector3(29,4,.5f),Orange,true);
        mission.Parked=EscapeArt.Pivot(mission.World,"Earned fighter",new Vector3(0,1.5f,103));EscapeArt.Jet(mission.Parked,false);Brighten(mission.Parked);
        Box(root,"Control tower",new Vector3(30,7,100),new Vector3(6,14,6),White);Box(root,"Tower windows",new Vector3(30,14,100),new Vector3(9,3,9),Blue);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                WorldModels.Place(mission.World,"solar-panel-landscape",new Vector3(22*s,8.47f,10+j*18),new Vector3(6.33f,1.56f,4.7f),0);
                WorldModels.Place(mission.World,"light-curved",new Vector3(s*14.49f,0,11+j*18),new Vector3(.45f,6,1.98f),90*s);
                WorldModels.Place(mission.World,"building-p",new Vector3(s*51,0,130+j*32),new Vector3(24,11+j%3,20),90*s);
                WorldModels.Place(mission.World,"detail-tank",new Vector3(26*s,0,126+j*32),new Vector3(7.66f,4.7f,6.64f),90);
            }
        }
        IslandRoutes.Airport(root,320,0);StaticBatchingUtility.Combine(root.gameObject);
        FlightGround=EscapeArt.Pivot(mission.World,"Air route landscape",Vector3.zero);
        Box(FlightGround,"Green river plain",new Vector3(0,-1,0),new Vector3(1600,1,1800),Grass);
        Box(FlightGround,"River",new Vector3(-230,-.35f,0),new Vector3(120,.1f,1800),Blue);
        var grain=Mat(new Color(.7f,.65f,.26f));
        var orchard=Mat(new Color(.25f,.52f,.22f));
        for(int i=0;i<32;i++){
            float x=i%2==0?128+(i%5)*45:i%4==1?-110:-349;float z=(i/2)*105-800;
            Box(FlightGround,"Fields",new Vector3(x,-.3f,z),new Vector3(70,.1f,80),i%3==0?grain:orchard);
            if(i%4==0){
                WorldModels.Place(FlightGround,"building-p",new Vector3(x,-.2f,z),new Vector3(29,16,22),90);
                WorldModels.Place(FlightGround,"water-tower",new Vector3(x+23,-.2f,z),new Vector3(10,24,10));
            }
            Box(FlightGround,"Riverside house",new Vector3(x+20,3,z+30),new Vector3(12,6,15),White);
            Box(FlightGround,"House roof",new Vector3(x+20,6.2f,z+30),new Vector3(13,.7f,16),Orange);
        }
        for(int j=0;j<24;j++){
            float z=j*64-740;
            WorldModels.Place(FlightGround,"tree_pineRoundC",new Vector3(j%2==0?100:-84,0,z),new Vector3(9,12+j%7,9),33*j,0x9ac579);
            if(j%4==0)WorldModels.Place(FlightGround,"building-d",new Vector3(162,0,z+11),new Vector3(17,17+j%8,14),90);
            if(j%6==0)WorldModels.Place(FlightGround,"ship-cargo-a",new Vector3(-221,0,z+19),new Vector3(21,17,62),8);
        }
        BuildHorizon();
        foreach(Transform part in FlightGround)if(part!=horizon&&part.name!="Green river plain"&&part.name!="River")landscapeProps.Add(part,part.localPosition);
        for(int k=0;k<canyon.Length;k++){
            canyon[k]=Box(FlightGround,"Canyon ridge",Vector3.zero,new Vector3(84,134,61),k%3==0?Sand:Silver,false,PrimitiveType.Sphere);
            canyon[k].GetComponent<Renderer>().sharedMaterial=CoastalMesh.Mat("stone");
            canyon[k].gameObject.SetActive(false);
        }
        FlightGround.gameObject.SetActive(false);
        RadarRoute=EscapeArt.Pivot(mission.World,"Radar west bypass beacons",Vector3.zero);
        for(int i=0;i<6;i++){Box(RadarRoute,"West safe route beacon",new Vector3(0,0,i*45),new Vector3(1.6f,8,1.6f),Blue);Box(RadarRoute,"Low flight ceiling marker",new Vector3(30,0,i*45),new Vector3(4,.5f,.5f),Orange);}
        RadarRoute.gameObject.SetActive(false);
        LandingRunway=EscapeArt.Pivot(mission.World,"Destination runway",Vector3.zero);
        Box(LandingRunway,"Destination apron",new Vector3(0,-.12f,100),new Vector3(35,.2f,360),Sand);
        Box(LandingRunway,"Landing strip",new Vector3(0,.02f,100),new Vector3(20,.05f,320),Silver);
        for(int z=-50;z<250;z+=12){Box(LandingRunway,"Centerline",new Vector3(0,.06f,z),new Vector3(.5f,.04f,5),White);for(int s=-1;s<=1;s+=2)Box(LandingRunway,"Approach beacon",new Vector3(s*11,.7f,z),new Vector3(.5f,1.4f,.5f),Orange);}
        BuildHaven();
    }
    private Mesh ridge;
    private Transform horizon;
    private void BuildHorizon()
    {
        // Two distant layers follow the air route. Closer fields scroll past independently.
        horizon=EscapeArt.Pivot(FlightGround,"Haven ridge",Vector3.zero);
        const int count=28;
        var vertices=new Vector3[(count+1)*2];
        var triangles=new int[count*6];
        for(int i=0;i<=count;i++){
            float x=(i-count*.5f)*72;
            float peak=68+Mathf.Sin(i*1.7f)*36+Mathf.Cos(i*2.8f)*23;
            vertices[i*2]=new Vector3(x,-35,0);
            vertices[i*2+1]=new Vector3(x,peak,35*Mathf.Sin(i));
            if(i==count)continue;
            int a=i*2,b=i*6;
            triangles[b]=a;triangles[b+1]=a+1;triangles[b+2]=a+2;
            triangles[b+3]=a+2;triangles[b+4]=a+1;triangles[b+5]=a+3;
        }
        ridge=new Mesh{name="Haven skyline",vertices=vertices,triangles=triangles};
        ridge.RecalculateNormals();ridge.RecalculateBounds();
        for(int i=0;i<2;i++){
            var layer=EscapeArt.Pivot(horizon,"Foothills",new Vector3(i*56,-1,710-i*126));
            layer.localScale=new Vector3(1,i==0?1.22f:.63f,1);
            layer.gameObject.AddComponent<MeshFilter>().sharedMesh=ridge;
            layer.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat(i==0?new Color(.36f,.59f,.74f):new Color(.18f,.49f,.5f));
        }
        var orchard=Mat(new Color(.24f,.48f,.24f));
        var grain=Mat(new Color(.68f,.67f,.32f));
        for(int i=0;i<16;i++){
            float z=100*i-790;
            Box(FlightGround,"Farmland",new Vector3(i%2==0?-50:50,-.39f,z),new Vector3(55,.09f,86),i%3==0?grain:orchard);
            Box(FlightGround,"River bank",new Vector3(-153,0,z),new Vector3(22,3,83),orchard);
            Box(FlightGround,"Grove",new Vector3(88,1.5f,z+12),new Vector3(12,5,29),orchard);
        }
    }
    private void BuildHaven()
    {
        var green=Mat(new Color(.04f,.88f,.5f));
        var marine=Mat(new Color(.08f,.24f,.38f));
        SupplyRing=EscapeArt.Pivot(mission.World,"Resupply gate",Vector3.zero);
        for(int i=0;i<24;i++){
            var q=Quaternion.AngleAxis(i*15,Vector3.forward);
            var segment=Box(SupplyRing,"Ring",q*Vector3.up*17,new Vector3(4.34f,1.8f,1.5f),i%6==0?White:green);
            segment.localRotation=q;
        }
        SupplyRing.gameObject.SetActive(false);
        var apron=LandingRunway;
        Box(apron,"Terminal apron",new Vector3(0,-.15f,120),new Vector3(118,.25f,80),Silver);
        Box(apron,"Haven terminal",new Vector3(33,3,129),new Vector3(26,6,14),White);
        Box(apron,"Concourse",new Vector3(33,3.4f,121.9f),new Vector3(25,2,1),marine);
        Box(apron,"Canopy",new Vector3(33,6,128),new Vector3(29,1,18),Orange);
        Box(apron,"Tower",new Vector3(26,9,146),new Vector3(7,18,7),White);
        Box(apron,"Tower windows",new Vector3(26,18,146),new Vector3(11,4,11),marine);
        Box(apron,"Tower canopy",new Vector3(26,20,146),new Vector3(12,1,12),Orange);
        for(int i=-4;i<=4;i++)if(i!=0)Box(apron,"Threshold",new Vector3(i*1.95f,.07f,0),new Vector3(1,.06f,12),White);
        for(int s=-1;s<=1;s+=2){
            Box(apron,"Edge",new Vector3(s*9,.07f,100),new Vector3(.3f,.03f,320),White);
            for(int i=0;i<5;i++)Box(apron,"Green lights",new Vector3(s*12,1,-60-i*15),new Vector3(.9f,2,.9f),green);
            Box(apron,"Flag pole",new Vector3(s*14,3,112),new Vector3(.2f,6,.2f),White);
            Box(apron,"Welcome banner",new Vector3(s*15.6f,5,112),new Vector3(3,1.8f,.14f),Orange);
        }
        WorldModels.Place(apron,"suv",new Vector3(18,0,116),new Vector3(2.4f,2,4.7f),-24);
        for(int j=0;j<5;j++)WorldModels.Place(apron,"tree_palmDetailedTall",new Vector3(27+j*6,0,118),new Vector3(4.8f,7,4.8f),j*17,0xdee384);
        Box(apron,"Haven sign",new Vector3(31,8,120),new Vector3(17,3,.3f),White);
        Sign(apron,"HAVEN",new Vector3(31,8,119.4f));
        LandingRunway.gameObject.SetActive(false);
    }
    public void Apply(bool enable)
    {
        if(enable){
            foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type==LightType.Directional){sun=light;break;}
            if(!active&&sun!=null){sunColor=sun.color;sunIntensity=sun.intensity;}
            if(sun!=null){sun.color=new Color(1,.97f,.87f);sun.intensity=1.04f;}
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.62f,.67f,.74f);RenderSettings.fog=false;mission.Game.view.backgroundColor=new Color(.48f,.79f,.98f);
        }else if(active){if(sun!=null){sun.color=sunColor;sun.intensity=sunIntensity;}foreach(var pair in recolored)if(pair.Key!=null)pair.Key.sharedMaterial=pair.Value;recolored.Clear();}
        active=enable;
    }
    public void Brighten(Transform root){foreach(var r in root.GetComponentsInChildren<Renderer>(true))if(r.sharedMaterial==EscapeArt.Dark){if(!recolored.ContainsKey(r))recolored.Add(r,r.sharedMaterial);r.sharedMaterial=Silver;}}
    public void TrackLandscape(Vector3 plane){FlightGround.position=new Vector3(0,0,plane.z);foreach(var pair in landscapeProps){var p=pair.Value;p.z=Mathf.Repeat(p.z-(plane.z-mission.Origin.z)+800,1600)-800;pair.Key.localPosition=p;}}
    private Material Mat(Color color){var m=new Material(EscapeArt.Concrete);m.color=color;materials.Add(m);return m;}
    private static Transform Box(Transform root,string name,Vector3 p,Vector3 size,Material mat,bool solid=false,PrimitiveType type=PrimitiveType.Cube)=>EscapeArt.Part(root,name,p,size,mat,type,solid);
    private void Sign(Transform root,string text,Vector3 p){var t=EscapeArt.Pivot(root,text,p);var mesh=t.gameObject.AddComponent<TextMesh>();mesh.text=text;mesh.fontSize=64;mesh.characterSize=.1f;mesh.anchor=TextAnchor.MiddleCenter;mesh.color=new Color(.12f,.32f,.45f);t.localRotation=Quaternion.Euler(15,0,0);}
    private void OnDestroy(){if(ridge!=null)Destroy(ridge);foreach(var mat in materials)Destroy(mat);}
}
