using UnityEngine;

public sealed partial class InlandJourney
{
    private void Jungle()
    {
        int end=Plan.Length;
        var terrain=Resources.Load<Shader>("Breakout/JungleFloor");
        var earth=Paint(0x77a95c);
        if(terrain!=null){
            earth=new Material(terrain);palette[-4]=earth;
            earth.SetFloat("_Region",Leg);earth.SetTexture("_Grain",CoastalMesh.Tile("forest_ground_04"));earth.SetTexture("_Loam",CoastalMesh.Tile("forest_floor"));
        }
        Box(world,"Forest floor",0,-.33f,end/2,66,.64f,end+68,earth);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<16;i++){
                int seed=(i*7+Leg*31+s*4+17)%13;
                float z=i*6+s*2-8;
                if(InRapids&&z>=10&&z<=39)continue;
                float x=s*(12.6f+seed*.24f);
                float height=3+seed*.24f;
                WorldModels.Place(world,seed%2==0?"tree_oak":"tree_detailed_dark",new Vector3(x,0,z),
                    new Vector3(6.35f,height+3.6f,6.35f),seed*17,seed%2==0?0xc8c679:0x92bf94);
                WorldModels.Place(world,"plant_bushDetailed",new Vector3(s*10.7f,0,z+1),
                    new Vector3(3.16f,1.77f,4.3f),seed*13,0xbacc61);
                WorldModels.Place(world,"grass_leafsLarge",new Vector3(s*8.76f,0,z-.76f),
                    new Vector3(1.82f,.7f,1.94f),seed*41,0xf3cf68);
                if(i%2==0){
                    WorldModels.Place(world,"tree_palmDetailedShort",new Vector3(s*10.9f,0,z-1),
                        new Vector3(4.72f,4.9f,4.72f),i*54,0xbbe475);
                    WorldModels.Place(world,"flower_purpleA",new Vector3(s*8.75f,0,z-1.3f),new Vector3(.68f,.94f,.7f),i*43);
                }
                if(Leg==3||Leg==1){
                    Block("Ruins",s*9.9f,1.18f,z,1.4f,2.38f,1.56f,0x72847a);
                    Block("Capstone",s*9.9f,2.44f,z,1.8f,.38f,1.98f,0x9faa85);
                }
            }
        }
        if(InRapids)Falls();
        else{
            for(int j=0;j<3;j++){
                int s=j%2==0?-1:1,z=16+j*15;
                var patch=Round("Mud",s*2.4f,.01f,z,8.8f,.1f,7.5f,0x846146);
                Mark(Hazard.Mud,patch,4.4f,3.75f);
                if(terrain!=null)patch.GetComponent<Renderer>().enabled=false;
                float x=-s*7.55f;
                Block("Timber",x,.79f,z,3.72f,1.6f,1.18f,0x764830,true);
                Block("Moss",x,1.58f,z,3.8f,.18f,1.26f,0x79a235);
                Block("Splinter",x+.6f,.98f,z,.46f,2.35f,.55f,0x875631).localRotation=Quaternion.Euler(0,12,25);
            }
            if(Leg<=1)TrailSigns();
            if(Leg==1)Winch();
            if(Leg==3)Ridge();
        }
        Rain();
    }

    private void TrailSigns()
    {
        for(int i=0;i<(Leg==0?3:2);i++){
            Vector3 p=TrailPoint(i)-Origin;
            float x=p.x,z=p.z;
            var sign=EscapeArt.Pivot(world,"Clue",new Vector3(x,0,z));
            trailSigns[i]=sign;
            float side=Mathf.Sign(x);
            Box(sign,"Pole",side*.96f,1.04f,0,.1f,2.12f,.1f,Paint(0x553b32));
            Box(sign,"Yellow flag",side*.44f,1.75f,0,1.03f,.6f,.14f,EscapeArt.Gold);
            if(Leg==0){
                for(int j=0;j<4;j++){
                    var print=Box(sign,"Boot print",j%2==0?-.24f:.24f,.058f,-1.2f+j*.78f,.34f,.065f,.57f,Paint(0x693f25));
                    print.localRotation=Quaternion.Euler(0,j%2==0?-15:15,0);
                }
            }else{
                Box(sign,"Anchor",0,.48f,0,1.55f,.96f,1.52f,Paint(0x526962),true);
                Box(sign,"Lock",0,1.24f,0,.63f,.64f,.64f,Paint(0xf68d34));
                Box(sign,"Pin",0,1.5f,0,1.21f,.17f,.25f,EscapeArt.Gold);
                Block("Guide cable",side*8,.35f,z,4,.12f,.12f,0xc1b490);
            }
        }
    }

    private void Winch()
    {
        int end=Plan.Length;
        Box(world,"Water below",0,.02f,end+15,48,.04f,24,water??Paint(0x269caf));
        bridgeLeaf=EscapeArt.Pivot(world,"Drawbridge",new Vector3(0,.11f,end+3));
        bridgeLeaf.localRotation=Quaternion.Euler(-75,0,0);
        for(int j=0;j<9;j++)Box(bridgeLeaf,"Slat",0,0,j+.5f,4.8f,.26f,.91f,Paint(j%2==0?0xb77545:0xc89055));
        for(int s=-1;s<=1;s+=2)Box(bridgeLeaf,"Brace",s*1.94f,-.19f,4.5f,.28f,.3f,9,Paint(0x7f5742));
        Block("Winch",5,.79f,end+1.8f,2.32f,1.61f,1.22f,0x476864,true);
        winchWheel=EscapeArt.Pivot(world,"Wheel",new Vector3(5,1.46f,end+1));
        for(int j=0;j<3;j++)Box(winchWheel,"Spoke",0,0,0,1.86f,.17f,.19f,Paint(0xffc145)).localRotation=Quaternion.Euler(0,0,j*60);
        Box(winchWheel,"Handle",.85f,0,-.23f,.21f,.22f,.62f,Paint(0xdb5732));
    }

    private readonly System.Collections.Generic.List<Transform> slats=new System.Collections.Generic.List<Transform>();
    private void Falls()
    {
        Box(world,"Rapids",0,.025f,25,65,.07f,26,water??Paint(0x33aebe));
        for(int j=0;j<29;j++){
            var board=Block("Slat",0,.11f,11+j,4.8f,.13f,.91f,j%3==0?0x99603b:0xc48852);
            slats.Add(board);board.localRotation=Quaternion.Euler(0,Mathf.Sin(j*17)*1.2f,0);
        }
        for(int s=-1;s<=1;s+=2){
            Block("Rope",s*2.4f,.86f,25,.11f,.11f,28,0xe6c87d);
            for(int j=0;j<8;j++)Block("Post",s*2.4f,.42f,11+j*4,.23f,1.26f,.23f,0x61493a);
            Block("High ground",s*3,1.3f,44,.15f,2.6f,.15f,0x6b4b3b);
            Block("Flag",s*3.73f,2.26f,44,1.44f,.68f,.1f,0x50ebaf);
        }
        for(int i=0;i<10;i++){
            float z=15+i*2.2f;
            Block("Cliff",14,2.6f,z,7,5.5f,2.42f,0x557778);
            Block("Moss",14,5.4f,z,6.95f,.24f,2.35f,0x609442);
            Block("Lip",11.2f,5.5f,z,3,.4f,2.25f,0x5abcc5);
            Block("Cascade",9.44f,2.7f,z,1.91f,5.46f,2.26f,i%2==0?0x63c8d9:0x97dae5);
            Round("Foam",8.4f,.34f,z,3+.5f*Mathf.Sin(i),1.34f,3.16f,0xd6fafe);
            int seed=(i*7)%5;
            float x=-8-seed*.84f;
            Block("River rock",x,.25f,z,1.6f+seed*.56f,1.45f+seed*.5f,1.65f+seed*.23f,0x657b78).localRotation=Quaternion.Euler(15,i*31,18);
            Round("Wake",x,.08f,z-.44f,2.9f+seed*.6f,.18f,3.2f,0xaeede4);
            if(i%2==0)Round("Riverbank",-14,1.1f,z,6,3.5f,6.6f,0x469459);
        }
        waterfall=EscapeArt.Pivot(world,"Spray",new Vector3(8.39f,0,15));
        for(int j=0;j<18;j++)Box(waterfall,"Streak",0,0,j*1.12f,.18f,1.37f,.24f,Paint(0xe5ffff));
        var trunk=Block("Low trunk",0,1.68f,26,7,.73f,.83f,0x855039);
        Mark(Hazard.Beam,trunk,3.4f,.63f);
        for(int s=-1;s<=1;s+=2){
            Block("Band",s*1.42f,1.68f,26,.68f,.88f,.96f,0xffcb32);
            Block("Warning",s*.54f,.21f,23,1.47f,.07f,.24f,0xffcf57).localRotation=Quaternion.Euler(0,s*34,0);
        }
    }

    private void Ridge()
    {
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<3;j++){
                float x=s*(7.3f+j*.7f),z=58+j*6;
                Block("Silver birch",x,1.89f,z,.6f,3.78f,.7f,0xc2cbb1,true);
                Round("Silver leaves",x+s*1.1f,4,z,3.85f,2.4f,3.83f,0xa7cda1);
            }
        }
        Block("Map chest",4,.51f,Plan.Length+1,2.24f,1.05f,1.25f,0x7f5032,true);
        Block("Map",4,1.07f,Plan.Length+1,1.72f,.09f,1,0xffdf92);
        Block("Ribbon",4,1.15f,Plan.Length+1,.22f,.1f,1.03f,0xbe4639);
    }
}
