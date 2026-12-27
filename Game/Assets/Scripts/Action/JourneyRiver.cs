using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    // Shared flat-shaded hull sections. Build once per leg, even for the moored boats.
    private readonly Mesh[] hullSections=new Mesh[3];
    private Mesh Section(int layer)
    {
        if(hullSections[layer]!=null)return hullSections[layer];
        var vertices=new List<Vector3>();var triangles=new List<int>();
        float[] z={-1.94f,.5f,1.65f,2.56f},beam={.86f,1,.66f,.075f};
        float[] y={-.16f,.4f,.61f,.72f},scale={.64f,1.06f,1.04f,.91f};
        Vector3 V(int k,int row,int side)=>new Vector3(side*beam[k]*scale[row],y[row]+.034f*k*k,z[k]*scale[row]);
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            int j=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
            triangles.Add(j);triangles.Add(j+1);triangles.Add(j+2);
            triangles.Add(j);triangles.Add(j+2);triangles.Add(j+3);
        }
        int l=layer,u=l+1;
        for(int k=0;k<3;k++){
            Face(V(k,l,1),V(k,u,1),V(k+1,u,1),V(k+1,l,1));
            Face(V(k,l,-1),V(k+1,l,-1),V(k+1,u,-1),V(k,u,-1));
            if(layer==2)Face(V(k,u,-1),V(k+1,u,-1),V(k+1,u,1),V(k,u,1));
        }
        Face(V(0,l,-1),V(0,u,-1),V(0,u,1),V(0,l,1));
        Face(V(3,l,1),V(3,u,1),V(3,u,-1),V(3,l,-1));
        var mesh=new Mesh{name="Skiff section "+layer};
        mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
        hullSections[layer]=mesh;return mesh;
    }
    private Transform Vehicle(Transform parent,bool enemy)
    {
        if(Number==7)return Truck(parent,enemy);
        var boat=EscapeArt.Pivot(parent,enemy?"Racing skiff":"Tide runner",Vector3.zero);
        var skiff=WorldModels.Place(boat,enemy?"boat-speed-d":"boat-speed-a",new Vector3(0,-.19f,0),new Vector3(2.04f,1.52f,4.36f),0,enemy?0xff7850:0xffffff);
        if(skiff!=null){
            if(!enemy){IslandWild.Pilot(boat);return boat;}
            Box(boat,"Driver",0,.89f,-.28f,.51f,.55f,.43f,Paint(enemy?0xd34b36:0x128e8f));
            EscapeArt.Part(boat,"Helmet",new Vector3(0,1.35f,-.27f),new Vector3(.41f,.43f,.44f),Paint(enemy?0xef613b:0xffda73),PrimitiveType.Sphere);
            return boat;
        }
        var paint=Paint(enemy?0xe03732:0x008e9f);
        var trim=Paint(enemy?0xff9954:0xffd04e);
        var dark=Paint(0x1b344a);
        for(int i=0;i<3;i++){
            var shell=EscapeArt.Pivot(boat,"Hull",Vector3.zero).gameObject;
            shell.AddComponent<MeshFilter>().sharedMesh=Section(i);
            shell.AddComponent<MeshRenderer>().sharedMaterial=i==0?dark:i==1?paint:Paint(0xfff2ce);
        }
        Box(boat,"Racing stripe",0,.9f,1.26f,.33f,.05f,1.31f,paint).localRotation=Quaternion.Euler(-9,0,0);
        Box(boat,"Cockpit",0,.78f,-.46f,1.47f,.19f,1.97f,dark);
        Box(boat,"Screen",0,1.1f,.47f,1.47f,.6f,.13f,Paint(0x69d1e1)).localRotation=Quaternion.Euler(-32,0,0);
        Box(boat,"Driver",0,1.09f,-.32f,.57f,.54f,.44f,trim);
        EscapeArt.Part(boat,"Helmet",new Vector3(0,1.51f,-.27f),new Vector3(.45f,.46f,.49f),enemy?dark:Paint(0xf6f8ec),PrimitiveType.Sphere);
        Box(boat,"Seat",0,.96f,-.7f,.72f,.35f,.18f,paint);
        for(int s=-1;s<=1;s+=2){
            Box(boat,"Rail",s*.83f,.81f,-.35f,.15f,.2f,2.12f,paint);
            Box(boat,"Outboard",s*.41f,.55f,-1.99f,.55f,.97f,.64f,dark);
            Box(boat,"Cap",s*.41f,1.04f,-1.99f,.55f,.09f,.64f,trim);
        }
        return boat;
    }
    private Transform Flagship(Transform boat)
    {
        var shield=EscapeArt.Pivot(boat,"Barrier",Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Box(boat,"Pontoon",s*1.2f,.38f,-.42f,.52f,.83f,3.67f,Paint(0xb72e2e));
            Box(boat,"Fin",s*1.16f,1.1f,-1.53f,.16f,1.38f,.72f,Paint(0xff933d)).localRotation=Quaternion.Euler(-22,0,0);
            Box(shield,"Field",s*1.62f,.83f,-.26f,.15f,.45f,4.5f,Paint(0x55efff));
        }
        Box(boat,"Cabin",0,1.28f,-.4f,1.68f,1.1f,1.77f,Paint(0x27384d));
        Box(boat,"Bridge",0,1.85f,-.43f,1.98f,.18f,1.94f,Paint(0xf44932));
        Box(boat,"Mast",0,2.25f,-.6f,.15f,.88f,.14f,Paint(0x243447));
        Box(boat,"Beacon",0,2.7f,-.6f,.76f,.17f,.25f,EscapeArt.Gold);
        return shield;
    }
    private void Repair(float x,float z)
    {
        var kit=EscapeArt.Pivot(world,"Repair",new Vector3(x,.48f,z));kits.Add(kit);
        Box(kit,"Float",0,0,0,1.7f,.85f,1.7f,Paint(0x0dbb68));
        Box(kit,"Cross",0,.45f,0,.4f,.09f,1.31f,EscapeArt.Light);
        Box(kit,"Cross",0,.45f,0,1.31f,.08f,.4f,EscapeArt.Light);
        Box(kit,"Band",0,-.24f,0,1.76f,.12f,1.76f,Paint(0xf9ffd3));
    }
    private void River()
    {
        int length=Plan.Length;
        Box(world,"Tidal water",0,-.11f,length/2,65,.2f,length+64,water??Paint(0x279ca6));
        if(!Driving){
            Block("Timber pier",0,-.16f,length/2,22,.36f,length+18,0xb58456);
            for(int z=-4;z<length+5;z+=2)Block("Plank seam",0,.03f,z,22,.02f,.06f,0x90644b);
            for(int s=-1;s<=1;s+=2){
                for(int z=1;z<length+9;z+=6){
                    Block("Bollard",s*10.8f,.44f,z,.52f,.99f,.52f,0x504444);
                    Block("Cap",s*10.8f,.97f,z,.58f,.13f,.58f,0xf9d783);
                    Block("Safety stripe",s*9.7f,.046f,z,.19f,.04f,4.8f,0xffcd5a);
                    Block("Seam",s*(z%4==1?4.5f:7.9f),.033f,z,.06f,.02f,2,0x90644b);
                }
            }
            for(int i=0;i<4;i++){
                float x=i%2==0?4:-5,z=14+i*9;
                Block("Pier freight",x,.79f,z,3,1.58f,2,i%3==0?0x297e8e:0xce7146,true);
                for(int s=-1;s<=1;s+=2){
                    Block("Binding",x+s*.96f,.81f,z,.16f,1.63f,2.03f,0xf6db9e);
                    Block("Brace",x,1.6f,z+s*.89f,2.94f,.1f,.16f,0x915441);
                }
            }
            var launch=Vehicle(world,false);launch.localPosition=new Vector3(-3,0,length+8);
        }
        for(int s=-1;s<=1;s+=2){
            Block("Reed bank",s*22,.16f,length/2,14,1,length+50,0x94ae62);
            Block("Shallows",s*15,.015f,length/2,1,.3f,length+50,0xe1ce8a);
            for(int z=s==1?0:6;z<=length+12;z+=12){
                int x=s*(17+z/12%3);
                if(Leg==2&&s==1&&z>94&&z<138)continue;
                if(Leg!=3&&z/12%3!=1){
                    Block("Boathouse",x,1.55f,z,4,2.5f,5,0xf6d49b);
                    Block("Shutters",x-s*2.04f,1.85f,z,.15f,1.1f,2,0x355566);
                    for(int j=-1;j<=1;j+=2)Block("Roof",x,3.23f,z+j*1.4f,4.8f,.26f,3.12f,z/12%2==0?0xce6341:0x228998).localRotation=Quaternion.Euler(j*21,0,0);
                    Block("Jetty",s*14,.2f,z,4,.3f,2,0xa07858);
                }
                int tz=z+4+z/12%4;
                int seed=z/12%4;
                WorldModels.Place(world,"tree_palmDetailedTall",new Vector3(s*15.8f,.54f,tz-1),new Vector3(5.3f,5.8f+seed*.63f,5.3f),z*17,0xffe48f);
                WorldModels.Place(world,"tree_detailed_dark",new Vector3(s*19,.56f,tz+2),new Vector3(6.9f,8.7f,6.4f),tz*4,0xffffff);
                WorldModels.Place(world,"plant_bushDetailed",new Vector3(s*15.56f,.42f,tz+3.8f),new Vector3(3.64f,1.92f,4.4f),z*21,0xeecc64);
                if(seed%2==0)WorldModels.Place(world,"rock_largeA",new Vector3(s*14.77f,.04f,tz-3.8f),new Vector3(3,1.23f,4.5f),-20,0xddebce);
                if(Driving){
                    if(Leg==3&&z>=length)continue;
                    Block("Channel buoy",s*11.8f,.48f,z,.55f,.9f,.55f,s==1?0xe9574c:0x29c59a);
                    Block("Buoy light",s*11.8f,1,z,.4f,.26f,.4f,0xffef8b);
                }
            }
        }
        if(!Driving)return;
        VehicleReticle();
        if(Leg!=2){
            crossing=EscapeArt.Pivot(world,"Drifting timber",new Vector3(0,.16f,38));
            var timber=new CoastalMesh(crossing);
            for(int j=-1;j<=1;j++){
                timber.Beam(new(-2.64f,0,j*.55f),new(2.64f,0,j*.55f),.303f,0xffcb81,"bark",11);
                for(int s=-1;s<=1;s+=2)timber.Beam(new(2.636f*s,0,j*.55f),new(2.65f*s,0,j*.55f),.24f,0xe3aa69,"paint",11);
            }
            timber.Finish();
            for(int s=-1;s<=1;s+=2)Box(crossing,"Binding",s*1.8f,0,0,.24f,.72f,1.7f,Paint(0xffbc32));
        }
        for(int i=0,z=23;z<length-14;i++,z+=20){
            if(Leg==2&&Mathf.Abs(z-116)<27||Leg==3&&z>110)continue;
            float x=(i*7+Leg*2)%17-8;
            var rock=Block("Shoal",x,.28f,z,3.45f,1.7f,2.48f,0x394052);
            rock.localRotation=Quaternion.Euler(-12,9,14);
            Mark(Hazard.Obstacle,rock,3,2.3f);
            Block("Rock",x+1,.55f,z-.35f,1.55f,1.97f,1.5f,0x9b5532).localRotation=Quaternion.Euler(10,25,-15);
            Round("Wash",x,.01f,z,4.8f,.15f,3.8f,0xb4e5dc);
        }
        if(Leg==2){
            Freighter();Repair(-7,75);Repair(5,171);
        }else if(Leg==1){Repair(-5,52);Repair(5,153);}
        else{Repair(-5,52);Repair(5,115);}
        for(int s=-1;s<=1;s+=2){
            float x=s*(Leg==3?4.6f:11.25f);
            Block("Gate",x,1.43f,length,.36f,3,.36f,0x356560);
            Box(world,"Light",x,2.7f,length,.62f,.85f,.62f,Paint(0x53ff94));
            Block("Pennant",x+s*1.13f,2.7f,length,1.8f,.73f,.12f,0x23cd8b);
        }
        if(Leg==3){
            Block("Sandbar",0,.02f,length+11,31,.29f,15,0xf6da94);
            Block("Landing",0,.13f,length+6,8,.41f,6,0xc0915d);
            for(int i=-4;i<=4;i++)Round("Mangrove",i*3,1.3f,length+11+Mathf.Abs(i%3),4,4+(i%3)*.38f,5,i%2==0?0x408d49:0x8ebd41);
        }
    }
    private void Freighter()
    {
        var ship=Block("Freighter",5,1.4f,116,18,3,30,0x354d62);
        Mark(Hazard.Obstacle,ship,10,16.5f);
        Block("Waterline",5,.46f,116,18.14f,.63f,30.1f,0xc34c33);
        Block("Gunwale",5,2.98f,116,18.35f,.23f,30.35f,0xf6d697);
        for(int j=0;j<15;j++){
            float x=-.5f+(j%3)*5.6f,z=104+(j/3)*4.4f;
            int color=(j*7+j/3)%5;
            Block("Freight",x,4.15f,z,5.25f,2.15f,4.08f,color switch{0=>0xd95737,1=>0x448db0,2=>0xf4aa48,3=>0x4ba593,_=>0xecdfc7});
            for(int s=-1;s<=1;s+=2)Block("Seam",x,5.24f,z+s*1.6f,5.16f,.08f,.12f,0xd6d6c0);
        }
        Block("Bridge",5,5,127,13,4,5.98f,0xf4edda);
        Block("Windows",5,6,127,13.12f,1,6.16f,0x274e61);
        for(int z=85;z<100;z+=5)
            for(int s=-1;s<=1;s+=2)
                Block("Turn left",-6.9f,.04f,z+s*.68f,2.23f,.04f,.37f,0x9cffa5).localRotation=Quaternion.Euler(0,-s*40,0);
    }
    private void VehicleReticle()
    {
        aimRing=EscapeArt.Pivot(world,"Target",Vector3.zero);
        for(int i=0;i<4;i++){
            var corner=EscapeArt.Pivot(aimRing,"Corner",Vector3.zero);
            corner.localRotation=Quaternion.Euler(0,90*i,0);
            Box(corner,"Mark",1.78f,0,1.48f,.11f,.11f,.64f,EscapeArt.Gold);
            Box(corner,"Mark",1.48f,0,1.78f,.64f,.11f,.11f,EscapeArt.Gold);
        }
        aimRing.gameObject.SetActive(false);
    }
}
