using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public sealed class LifelineWorld : MonoBehaviour
{
    public LifelineMission m;public Material Steel,Blue,Coral,Sand,White,Yellow,Water,Warning,Green;
    public Transform Forklift,ForkliftTwo,SwingCargo,BossLoad,BridgeGate,BridgeDeck,RescueGate,ExitGate,MedicalCrate;
    private readonly Transform[] steam=new Transform[2];private readonly Renderer[] steamLamps=new Renderer[2];private float hazardClock;
    public bool VentActive(int i)=>(hazardClock+i*2.7f)%6<3.5f;
    public float VentClearTime(int i){float phase=(hazardClock+i*2.7f)%6;return phase>=3.5f?6-phase:0;}
    public readonly float[] ShutterZ={156,174,189};public readonly float[] OverrideUntil=new float[3];
    private Transform[] shutters=new Transform[3],lights=new Transform[2];private Renderer[] powerLamps=new Renderer[3];private Transform[] doors=new Transform[3];private readonly List<Material> owned=new List<Material>();private Transform belt;
    private Transform scenery,dropWarning;private Material trench;private readonly Renderer[] safetyLights=new Renderer[4];private readonly bool[] shutterHold=new bool[3];
    public void Build(LifelineMission owner)
    {
        m=owner;Steel=Mat(new Color(.48f,.58f,.62f));Blue=Mat(new Color(.16f,.42f,.55f));Coral=Mat(new Color(.86f,.36f,.22f));Sand=Mat(new Color(.75f,.72f,.60f));White=Mat(new Color(.92f,.94f,.88f));Yellow=Mat(new Color(.98f,.69f,.19f));Water=Mat(new Color(.16f,.62f,.73f));Green=Mat(new Color(.24f,.63f,.44f));Warning=new Material(EscapeArt.Light);Warning.color=new Color(1,.5f,.16f);Warning.SetColor("_EmissionColor",new Color(.5f,.12f,.01f));owned.Add(Warning);
        m.World=new GameObject("Operation Lifeline - coastal cargo terminal").transform;m.World.position=m.Origin;scenery=EscapeArt.Pivot(m.World,"Terminal architecture",Vector3.zero);
        WorldModels.Finish(Box(scenery,"Terminal foundation",new Vector3(0,-.3f,103),new Vector3(36,.6f,210),Sand,true),2,0x99a4a7);
        Box(scenery,"Open coastal water",new Vector3(-36,-.5f,103),new Vector3(35,.1f,260),Water);
        for(int side=-1;side<=1;side+=2){Box(scenery,"Harbor perimeter",new Vector3(side*18.4f,1.1f,103),new Vector3(.6f,2.2f,210),Steel,true);for(int z=5;z<204;z+=12){Box(scenery,"Perimeter post",new Vector3(side*18.4f,2.2f,z),new Vector3(.5f,4.4f,.5f),White);Box(scenery,"Harbor bollard",new Vector3(side*17.6f,.45f,z),new Vector3(.5f,.9f,.5f),Yellow);}}
        Box(scenery,"South boundary",new Vector3(0,1.3f,-1),new Vector3(37,2.6f,.5f),Steel,true);Box(scenery,"North boundary",new Vector3(0,1.3f,207),new Vector3(37,2.6f,.5f),Steel,true);
        for(int z=0;z<205;z+=5)Box(scenery,"Concrete expansion joint",new Vector3(0,.015f,z),new Vector3(36,.02f,.035f),Steel);
        for(int x=-15;x<18;x+=5)Box(scenery,"Concrete slab joint",new Vector3(x,.015f,103),new Vector3(.035f,.02f,208),Steel);
        Container(scenery,-5,12,Blue,5,8);Container(scenery,5,23,Coral,5,8);Container(scenery,-7,25,Blue,5,5);Container(scenery,12,11,Coral,5,7);
        Container(scenery,-12,18,Blue,4,12);for(int i=0;i<2;i++)lights[i]=Cone(i);
        for(int i=0;i<3;i++)Console(i==0?-10:i==1?-5:0,33,i==0?"FEED":i==1?"ROUTE":"BRIDGE",i);
        var waterShader=Resources.Load<Shader>("Breakout/HarborWater");
        trench=waterShader!=null?new Material(waterShader):new Material(Water);owned.Add(trench);if(waterShader!=null){trench.SetFloat("_Coastal",1);trench.SetTexture("_Grain",CoastalMesh.Tile("rock_face"));}
        Box(m.World,"Flooded cable trench",new Vector3(0,.025f,42.5f),new Vector3(27,.04f,9),trench);
        for(int edge=0;edge<2;edge++){
            float z=edge==0?37.88f:47.12f;
            for(int side=-1;side<=1;side+=2){
                Box(scenery,"Quay coping",new Vector3(side*8.25f,.045f,z),new Vector3(10.5f,.09f,.32f),Steel);
                for(int k=0;k<12;k++) Box(scenery,"Hazard stripe",new Vector3(side*(3.45f+k*.85f),.1f,z),new Vector3(.42f,.02f,.28f),Yellow).localRotation=Quaternion.Euler(0,22,0);
                safetyLights[edge*2+(side+1)/2]=Box(m.World,"Power indicator",new Vector3(side*3.08f,.15f,z),new Vector3(.26f,.3f,.54f),Warning).GetComponent<Renderer>();
            }
        }
        BridgeDeck=Box(m.World,"Deploying bridge",new Vector3(0,-1,42.5f),new Vector3(6,.3f,10),Steel);for(int i=0;i<6;i++)Box(BridgeDeck,"Bridge tread",new Vector3(0,.6f,-.4f+i*.16f),new Vector3(.95f,.03f,.02f),Yellow);
        BridgeGate=Gate(48,36,"Bridge safety barrier");Sign(scenery,"MAINTENANCE",new Vector3(-15,1.1f,51),.07f);Container(scenery,-11,63,Blue,5,9);
        Forklift=EscapeArt.Pivot(m.World,"Moving forklift",Vector3.zero);Box(Forklift,"Forklift body",new Vector3(0,.65f,0),new Vector3(2.8f,1.1f,1.8f),Yellow);Box(Forklift,"Driver cabin",new Vector3(-.5f,1.6f,0),new Vector3(1.2f,1.1f,1.7f),Steel);Box(Forklift,"Cab glass",new Vector3(-.5f,1.6f,-.87f),new Vector3(.9f,.8f,.03f),Blue);for(int s=-1;s<=1;s+=2){Box(Forklift,"Fork",new Vector3(1.8f,.2f,s*.5f),new Vector3(1.8f,.15f,.15f),Steel);for(int x=-1;x<=1;x+=2)EscapeArt.Part(Forklift,"Rubber tire",new Vector3(x*.8f,.35f,s*.9f),new Vector3(.65f,.65f,.22f),Blue,PrimitiveType.Sphere);}
        StripeLane(61);Crane(70);SwingCargo=Container(m.World,0,70,Coral,4,3);Crane(132);BossLoad=EscapeArt.Pivot(m.World,"Crane impact weight",new Vector3(0,8,132));Box(BossLoad,"Steel impact plate",new Vector3(0,.3f,0),new Vector3(2.7f,.6f,2.7f),Steel);Box(BossLoad,"Hazard rim",new Vector3(0,.65f,0),new Vector3(2.9f,.12f,2.9f),Yellow);Box(BossLoad,"Crane hook",new Vector3(0,1.05f,0),new Vector3(.25f,.8f,.25f),Steel);
        ForkliftTwo=EscapeArt.Pivot(m.World,"Second cross-traffic forklift",Vector3.zero);Box(ForkliftTwo,"Forklift body",new Vector3(0,.65f,0),new Vector3(2.8f,1.1f,1.8f),Blue);Box(ForkliftTwo,"Cab",new Vector3(.5f,1.6f,0),new Vector3(1.2f,1.1f,1.7f),Steel);Box(ForkliftTwo,"Windshield",new Vector3(.5f,1.6f,-.87f),new Vector3(.9f,.8f,.03f),White);for(int side=-1;side<=1;side+=2){Box(ForkliftTwo,"Fork",new Vector3(-1.8f,.2f,side*.5f),new Vector3(1.8f,.15f,.15f),Steel);for(int x=-1;x<=1;x+=2)EscapeArt.Part(ForkliftTwo,"Tire",new Vector3(x*.8f,.35f,side*.9f),new Vector3(.65f,.65f,.22f),Blue,PrimitiveType.Sphere);}StripeLane(81);
        Container(scenery,15.5f,64,Coral,5,8);Container(scenery,15.5f,78,Blue,5,5);
        for(int i=0;i<2;i++){float z=i==0?64:76;Box(scenery,"Pressure vent floor",new Vector3(-17,.06f,z),new Vector3(1.8f,.1f,3.6f),Yellow);Box(scenery,"Steam supply pipe",new Vector3(-16.5f,2.9f,z),new Vector3(4,.2f,.2f),Steel);steamLamps[i]=Box(m.World,"Steam warning light",new Vector3(-17.7f,.9f,z-2),new Vector3(.25f,.45f,.25f),Green).GetComponent<Renderer>();steam[i]=EscapeArt.Pivot(m.World,"Timed steam plume",new Vector3(-17,0,z));for(int puff=0;puff<4;puff++)EscapeArt.Part(steam[i],"Steam",new Vector3(puff%2==0?-.2f:.2f,.6f+puff*.65f,0),Vector3.one*(.9f+puff*.15f),White,PrimitiveType.Sphere);}
        for(int i=0;i<9;i++)Box(scenery,"Loading target stripe",new Vector3(-3+i*.75f,.04f,132),new Vector3(.35f,.025f,6),i%2==0?Yellow:White);
        dropWarning=Box(m.World,"Incoming cargo danger zone",new Vector3(0,.07f,132),new Vector3(6.8f,.025f,6.8f),Warning);dropWarning.gameObject.SetActive(false);
        belt=EscapeArt.Pivot(m.World,"Cargo conveyor rollers",new Vector3(0,.05f,78.5f));Box(belt,"Conveyor base",Vector3.zero,new Vector3(14,.08f,7),Blue);for(int i=0;i<20;i++)EscapeArt.Part(belt,"Roller",new Vector3(-6.7f+i*.7f,.07f,0),new Vector3(.22f,3.2f,.22f),Steel,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
        Container(scenery,12,88,White,7,8);Console(6,86,"MANIFEST",-1);MedicalCrate=Box(m.World,"Optional medical crate",new Vector3(-14,.45f,88),new Vector3(1.2f,.9f,1),Green);Box(MedicalCrate,"Medical cross",new Vector3(0,.56f,0),new Vector3(.7f,.04f,.18f),White);Box(MedicalCrate,"Medical cross vertical",new Vector3(0,.56f,0),new Vector3(.18f,.04f,.65f),White);
        for(int i=0;i<3;i++){float x=(i-1)*10;Container(scenery,x,102,i==1?Blue:Coral,7,8);doors[i]=Box(m.World,"Rescue container door",new Vector3(x,1.5f,97.95f),new Vector3(3,3,.12f),White);Sign(m.World,LifelineMission.ContainerCodes[i],new Vector3(x,3.7f,97.8f),.13f);}
        RescueGate=Gate(108,36,"Pilot sector exit");Console(-6,117,"CRANE REMOTE",-1);ExitGate=Gate(145,36,"Warden security gate");
        Cover(-9,122);Cover(9,137);
        for(int i=0;i<3;i++){float z=ShutterZ[i];shutters[i]=Gate(z,8,"Lockdown shutter "+i);for(int s=-1;s<=1;s+=2)Box(scenery,"Shutter wall",new Vector3(s*11,1.6f,z),new Vector3(14,3.2f,.6f),Blue,true);Console(5,z-2,"OVERRIDE",-1);}
        Container(scenery,-1,150,Coral,7,3);Container(scenery,7,164,Blue,8,5);Container(scenery,-7,182,Coral,8,5);
        Box(scenery,"Extraction pad",new Vector3(0,.035f,200),new Vector3(12,.04f,8),Green);for(int side=-1;side<=1;side+=2){
            Box(scenery,"Evacuation rail",new Vector3(side*5.8f,.09f,200),new Vector3(.3f,.065f,8),White);
            for(int j=0;j<3;j++)Box(scenery,"Evacuation chevron",new Vector3(1.04f*side,.1f,197+j*2),new Vector3(2.6f,.05f,.45f),White).localRotation=Quaternion.Euler(0,side*34,0);
            Box(scenery,"Arrival light",new Vector3(side*5.8f,1.1f,203),new Vector3(.38f,2.2f,.38f),Yellow);
        }
        Sign(scenery,"EXTRACTION",new Vector3(0,2,204),.13f);
        for(int z=35;z<200;z+=50){Container(scenery,26,z,Coral,10,22);CraneDistant(-28,z);}
        var boat=EscapeArt.Pivot(scenery,"Rescue launch",new Vector3(-28,0,196));EscapeArt.Part(boat,"Boat hull",Vector3.zero,new Vector3(6,2,15),White,PrimitiveType.Sphere);Box(boat,"Boat cabin",new Vector3(0,2,0),new Vector3(4,3,6),Blue);
        for(int z=9;z<205;z+=35){
            WorldModels.Place(m.World,"ship-cargo-a",new Vector3(-31,-1,z),new Vector3(8.3f,7.7f,23),-6);
            WorldModels.Place(m.World,"boat-tug-a",new Vector3(23,-.9f,z),new Vector3(4,4.5f,7.84f),12);
            for(int s=-1;s<=1;s+=2){
                WorldModels.Place(m.World,"light-curved",new Vector3(s*18,.1f,z+5),new Vector3(.39f,5.7f,2),s*90);
                WorldModels.Place(m.World,"buoy-flag",new Vector3(s*21,-.6f,z+9),new Vector3(.9f,2.56f,1.29f));
            }
        }
        IslandRoutes.Docks(scenery);StaticBatchingUtility.Combine(scenery.gameObject);
    }
    public void Reset(){for(int i=0;i<3;i++){OverrideUntil[i]=0;shutterHold[i]=false;}}
    public void Apply(){m.campaign.breakout.Art.Apply();RenderSettings.ambientLight=new Color(.72f,.77f,.80f);m.Game.view.backgroundColor=new Color(.52f,.76f,.84f);}
    public void StyleEnemy(EscapeActor actor,int group){m.campaign.breakout.Art.StyleActor(actor);foreach(var r in actor.model.GetComponentsInChildren<Renderer>()){if(r.name.Contains("Jacket")||r.name.Contains("sleeve")||r.name.Contains("shoulder"))r.sharedMaterial=group==1?Blue:Coral;}EscapeArt.Part(actor.model,"Security shoulder badge",new Vector3(-.45f,1.43f,.13f),new Vector3(.08f,.2f,.1f),Yellow);if(group==1)EscapeArt.Part(actor.model,"Officer helmet rim",new Vector3(0,1.97f,0),new Vector3(.49f,.08f,.48f),Steel);}
    public void StylePilot(Transform pilot){foreach(var r in pilot.GetComponentsInChildren<Renderer>()){if(r.sharedMaterial==EscapeArt.Teal)r.sharedMaterial=White;if(r.sharedMaterial==EscapeArt.Dark)r.sharedMaterial=Blue;}var bag=pilot.Find("Shoulder bag");if(bag!=null)bag.gameObject.SetActive(false);}
    public void Armor(Transform model){EscapeArt.Part(model,"Warden chest armor",new Vector3(0,1.25f,.25f),new Vector3(.72f,.65f,.2f),Steel);for(int s=-1;s<=1;s+=2)EscapeArt.Part(model,"Warden shoulder armor",new Vector3(s*.44f,1.53f,0),new Vector3(.35f,.3f,.48f),Yellow,PrimitiveType.Sphere);EscapeArt.Part(model,"Warden riot shield",new Vector3(-.46f,1,.35f),new Vector3(.7f,1.3f,.16f),Blue);EscapeArt.Part(model,"Shield viewing slit",new Vector3(-.46f,1.35f,.45f),new Vector3(.4f,.12f,.03f),Yellow);}
    public Transform MakeKey(Vector3 p){var key=Box(m.World,"Officer keycard",Vector3.zero,new Vector3(.55f,.08f,.35f),Yellow);key.position=p+Vector3.up*.3f;return key;}
    public void Tick(float clock,float dt)
    {
        if(Forklift==null)return;hazardClock=clock;Forklift.localPosition=new Vector3(Mathf.PingPong(clock*4,26)-13,0,61);ForkliftTwo.localPosition=new Vector3(13-Mathf.PingPong(clock*5+7,26),0,81);SwingCargo.localPosition=new Vector3(Mathf.Sin(clock*.65f)*5,2.9f+Mathf.Sin(clock*1.1f)*1.8f,70);
        for(int i=0;i<2;i++){steam[i].gameObject.SetActive(VentActive(i));steam[i].localScale=new Vector3(1,1+Mathf.Sin(clock*9+i)*.12f,1);steamLamps[i].sharedMaterial=VentActive(i)?Warning:VentClearTime(i)<.8f?Yellow:Green;}
        if(trench.HasProperty("_Live")){
            var pos=m.Game.player.transform.position;
            bool wading=m.InWater(pos)&&(!m.BridgePowered||Mathf.Abs(pos.x)>3);
            trench.SetFloat("_Live",m.WaterIsolated?0:1);trench.SetFloat("_Clock",clock);
            trench.SetVector("_Walker",new Vector4(pos.x,pos.z,wading?1:0,0));
        }
        for(int i=0;i<safetyLights.Length;i++)safetyLights[i].sharedMaterial=m.BridgePowered?Green:m.WaterIsolated?Yellow:Warning;
        BridgeDeck.localPosition=new Vector3(0,-1+m.BridgeProgress*1.02f,42.5f);BridgeGate.localPosition=new Vector3(0,1.6f-m.BridgeProgress*5,48);RescueGate.localPosition=new Vector3(0,m.PilotRescued?-4:1.6f,108);ExitGate.localPosition=new Vector3(0,m.Step>=LifelineStep.Escape?-4:1.6f,145);
        for(int i=0;i<3;i++){var player=m.Game.player.transform.position-m.Origin;bool occupied=Mathf.Abs(player.z-ShutterZ[i])<1.3f&&Mathf.Abs(player.x)<4.6f;if(shutters[i].localPosition.y<0&&!BaseShutterOpen(i)&&occupied)shutterHold[i]=true;if(!occupied)shutterHold[i]=false;}
        MedicalCrate.gameObject.SetActive(!m.Medical);for(int i=0;i<3;i++){powerLamps[i].sharedMaterial=(i==0?m.WaterIsolated:i==1?m.RouteBridge:m.BridgePowered)?Green:Warning;doors[i].localPosition=new Vector3((i-1)*10+(m.PilotRescued&&i==m.ContainerIndex?3:0),1.5f,97.95f);shutters[i].localPosition=new Vector3(0,ShutterOpen(i)?-4:1.6f,ShutterZ[i]);}
        float height=m.CraneDrop<0?8:m.CraneDrop<.85f?Mathf.Lerp(8,2.85f,m.CraneDrop/.85f):Mathf.Lerp(2.85f,8,Mathf.Clamp01((m.CraneDrop-.85f)/.8f));BossLoad.localPosition=new Vector3(0,height,132);
        foreach(Transform roller in belt)if(roller.name=="Roller")roller.Rotate(0,dt*90,0,Space.Self);
        foreach(var cone in lights)cone.gameObject.SetActive(m.Step<=LifelineStep.Power&&!m.Alarm);Physics.SyncTransforms();
        dropWarning.gameObject.SetActive(m.CraneDrop>=0&&m.CraneDrop<1.3f);
        if(m.Warden!=null){bool shield=m.Warden.Plates>0&&!m.Warden.Exposed;foreach(Transform part in m.Warden.Actor.model){if(part.name=="Warden riot shield"||part.name=="Shield viewing slit")part.gameObject.SetActive(shield);if(part.name=="Warden shoulder armor")part.gameObject.SetActive(m.Warden.Plates>(part.localPosition.x<0?0:1));}}
    }
    public bool ShutterOpen(int i)=>shutterHold[i]||BaseShutterOpen(i);
    private bool BaseShutterOpen(int i)=>m.Step!=LifelineStep.Escape||m.EscapeRemaining>(i==0?30:i==1?25:20)||OverrideUntil[i]>m.RunSeconds;
    public void SetSearchlight(int i,Vector3 p,Vector3 dir){lights[i].position=new Vector3(p.x,.08f,p.z);lights[i].rotation=Quaternion.LookRotation(dir);}
    private Transform Cone(int i){var go=new GameObject("Searchlight sweep "+i);go.transform.SetParent(m.World,false);var mesh=new Mesh{vertices=new[]{Vector3.zero,new Vector3(-5,0,16),new Vector3(5,0,16)},triangles=new[]{0,1,2}};mesh.RecalculateNormals();go.AddComponent<MeshFilter>().sharedMesh=mesh;var mat=new Material(Resources.Load<Material>("Breakout/Occlusion"));mat.color=new Color(1,.76f,.2f,.25f);owned.Add(mat);go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go.transform;}
    private Material Mat(Color c){var mat=new Material(EscapeArt.Concrete);mat.color=c;mat.DisableKeyword("_EMISSION");mat.SetFloat("_Smoothness",.25f);owned.Add(mat);return mat;}
    private Transform Box(Transform r,string n,Vector3 p,Vector3 scale,Material mat,bool solid=false)=>EscapeArt.Part(r,n,p,scale,mat,PrimitiveType.Cube,solid);
    private Transform Container(Transform root,float x,float z,Material color,float width,float depth){var r=EscapeArt.Pivot(root,"Shipping container",new Vector3(x,0,z));r.gameObject.AddComponent<BreakoutOccluder>();Box(r,"Corrugated cargo body",new Vector3(0,1.65f,0),new Vector3(width,3.3f,depth),color,true);if(root!=scenery){var body=r.gameObject.AddComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;}Box(r,"Container roof rim",new Vector3(0,3.35f,0),new Vector3(width+.1f,.15f,depth+.1f),White);if(root==scenery){
            WorldModels.Contact(m.World,new Vector3(x,.06f,z),width*1.84f,depth*1.61f);
            Box(r,"Roof inset",new Vector3(0,3.44f,0),new Vector3(width-.21f,.06f,depth-.2f),color);
            for(float k=-depth/2+.38f;k<depth/2;k+=.63f)
                Box(r,"Pressed roof",new Vector3(0,3.49f,k),new Vector3(width-.42f,.08f,.17f),color);
            for(int s=-1;s<=1;s+=2){
                Box(r,"Corner marking",new Vector3(s*(width*.5f-.38f),3.56f,depth*.5f-.36f),new Vector3(.46f,.053f,.48f),Yellow);
                Box(r,"Door seam",new Vector3(0,1.66f,s*(depth*.5f+.1f)),new Vector3(.11f,3.26f,.09f),Steel);
            }
        }
        for(float k=-width/2+.2f;k<width/2;k+=.6f)for(int s=-1;s<=1;s+=2)Box(r,"Corrugation rib",new Vector3(k,1.65f,s*(depth/2+.04f)),new Vector3(.08f,3,.08f),White);return r;}
    private Transform Gate(float z,float width,string label){var r=EscapeArt.Pivot(m.World,label,new Vector3(0,1.6f,z));var c=Box(r,"Solid gate",Vector3.zero,new Vector3(width,3.2f,.35f),Steel,true);for(float x=-width/2;x<=width/2;x+=1.2f)Box(r,"Gate safety stripe",new Vector3(x,0,-.19f),new Vector3(.35f,2.8f,.04f),Yellow);return r;}
    private void Console(float x,float z,string label,int index){Box(scenery,label+" terminal",new Vector3(x,.85f,z),new Vector3(.8f,1.7f,.6f),Blue,true);var lamp=Box(m.World,label+" status",new Vector3(x,1.4f,z-.35f),new Vector3(.5f,.4f,.08f),Warning).GetComponent<Renderer>();if(index>=0)powerLamps[index]=lamp;Sign(scenery,label,new Vector3(x,2.2f,z),.065f);}
    private void Cover(float x,float z){Box(scenery,"Concrete cover",new Vector3(x,.65f,z),new Vector3(3,1.3f,1.3f),White,true);Box(scenery,"Cover top stripe",new Vector3(x,1.33f,z),new Vector3(3,.06f,1.3f),Yellow);}
    private void StripeLane(float z){for(int i=-16;i<=16;i+=2)Box(scenery,"Traffic caution lane",new Vector3(i,.04f,z-2),new Vector3(1,.03f,.4f),Yellow);}
    private void Crane(float z){for(int s=-1;s<=1;s+=2){Box(scenery,"Crane tower",new Vector3(s*15,5,z),new Vector3(.7f,10,.7f),Yellow,true);Box(scenery,"Crane foot",new Vector3(s*15,.2f,z),new Vector3(2,.4f,3),Steel,true);}Box(scenery,"Gantry crossbeam",new Vector3(0,10,z),new Vector3(31,.7f,1.2f),Yellow);for(int x=-14;x<15;x+=3)Box(scenery,"Gantry truss",new Vector3(x,10.7f,z),new Vector3(3,.2f,.4f),White).localRotation=Quaternion.Euler(0,0,30);}
    private void CraneDistant(float x,float z){Box(scenery,"Distant dock crane",new Vector3(x,7,z),new Vector3(1,14,1),Coral);Box(scenery,"Distant crane arm",new Vector3(x,14,z),new Vector3(18,.8f,1),Yellow);}
    private void Sign(Transform r,string text,Vector3 p,float size){var t=EscapeArt.Pivot(r,text,p);var label=t.gameObject.AddComponent<TextMesh>();label.text=text;label.fontSize=48;label.characterSize=size;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(.15f,.25f,.3f);t.localRotation=Quaternion.Euler(20,0,0);}
    private void OnDestroy(){foreach(var material in owned)Destroy(material);}
}
