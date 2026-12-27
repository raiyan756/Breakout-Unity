using UnityEngine;

// Original low-poly models. Shared materials keep the scene inexpensive to render.
public static class EscapeArt
{
    public static Material Concrete, Dark, Teal, Red, Gold, Skin, Glass, Light, Green;
    public static Transform Part(Transform parent, string name, Vector3 position, Vector3 scale, Material material, PrimitiveType type = PrimitiveType.Cube, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(type); go.name = name;
        go.transform.SetParent(parent, false); go.transform.localPosition = position; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) { var collider=go.GetComponent<Collider>();if(collider!=null){collider.enabled=false;Object.Destroy(collider);} }
        return go.transform;
    }
    public static Transform Pivot(Transform parent, string name, Vector3 position)
    {
        var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = position; return t;
    }
    public static Transform Person(Transform parent, bool enemy, out Transform[] joints, out Transform gun)
    {
        var root = Pivot(parent, "Animated character", Vector3.zero);
        var coat = enemy ? Red : Teal;
        Part(root,"Jacket",new Vector3(0,1.22f,0),new Vector3(.68f,.40f,.44f),coat,PrimitiveType.Capsule);
        Part(root,"Vest",new Vector3(0,1.23f,.19f),new Vector3(.49f,.44f,.12f),Dark);
        for(int i=-1;i<=1;i++) Part(root,"Vest pouch",new Vector3(i*.15f,1.2f,.28f),new Vector3(.12f,.2f,.08f),coat);
        Part(root,"Head",new Vector3(0,1.83f,0),new Vector3(.4f,.46f,.39f),Skin,PrimitiveType.Sphere);
        Part(root,"Hair / helmet",new Vector3(0,2.01f,-.025f),new Vector3(.44f,.23f,.43f),Dark,PrimitiveType.Sphere);
        if(enemy)Part(root,"Visor",new Vector3(0,1.88f,.19f),new Vector3(.32f,.09f,.04f),Glass);
        else {
            for(int side=-1;side<=1;side+=2){Part(root,"Eye white",new Vector3(side*.085f,1.87f,.177f),new Vector3(.075f,.043f,.042f),Light,PrimitiveType.Sphere);Part(root,"Eye",new Vector3(side*.085f,1.87f,.20f),new Vector3(.026f,.031f,.018f),Dark,PrimitiveType.Sphere);Part(root,"Eyebrow",new Vector3(side*.085f,1.92f,.18f),new Vector3(.085f,.022f,.03f),Dark);}
            Part(root,"Hair swept fringe",new Vector3(.05f,2.02f,.13f),new Vector3(.32f,.12f,.20f),Dark,PrimitiveType.Sphere);
        }
        for(int side=-1;side<=1;side+=2)Part(root,"Rounded shoulder",new Vector3(side*.29f,1.48f,0),new Vector3(.28f,.26f,.36f),coat,PrimitiveType.Sphere);
        Part(root,"Nose",new Vector3(0,1.81f,.2f),new Vector3(.08f,.12f,.1f),Skin,PrimitiveType.Sphere);
        for(int side=-1;side<=1;side+=2){Part(root,"Ear",new Vector3(side*.2f,1.82f,0),new Vector3(.1f,.13f,.1f),Skin,PrimitiveType.Sphere);Part(root,"Collar",new Vector3(side*.14f,1.6f,.15f),new Vector3(.14f,.22f,.12f),coat);}
        if(!enemy){Part(root,"Beard",new Vector3(0,1.66f,.09f),new Vector3(.31f,.14f,.25f),Dark,PrimitiveType.Sphere);Part(root,"Shoulder bag",new Vector3(-.34f,1,-.13f),new Vector3(.24f,.4f,.35f),Concrete);var strap=Part(root,"Bag strap",new Vector3(0,1.27f,.25f),new Vector3(.08f,.7f,.045f),Concrete);strap.localRotation=Quaternion.Euler(0,0,-30);}
        joints = new Transform[4];
        for(int i=0;i<4;i++)
        {
            bool arm=i<2; float side=i%2==0?-1:1;
            joints[i]=Pivot(root,arm?"Shoulder":"Hip",new Vector3(side*(arm?.4f:.18f),arm?1.5f:.91f,0));
            Part(joints[i],arm?"Upper sleeve":"Trouser thigh",new Vector3(0,arm?-.17f:-.22f,0),new Vector3(arm?.22f:.25f,arm?.18f:.22f,arm?.24f:.28f),arm?coat:Dark,PrimitiveType.Capsule);
            Part(joints[i],arm?"Forearm sleeve":"Trouser shin",new Vector3(0,arm?-.43f:-.56f,.015f),new Vector3(arm?.18f:.21f,arm?.16f:.18f,arm?.20f:.24f),arm?coat:Dark,PrimitiveType.Capsule);
            Part(joints[i],arm?"Elbow":"Knee",new Vector3(0,arm?-.32f:-.42f,.01f),Vector3.one*(arm?.20f:.23f),arm?coat:Dark,PrimitiveType.Sphere);
            Part(joints[i],arm?"Glove":"Boot",new Vector3(0,arm?-.56f:-.74f,arm?.04f:.08f),new Vector3(.23f,arm?.22f:.22f,arm?.23f:.38f),arm?Skin:Dark,arm?PrimitiveType.Sphere:PrimitiveType.Cube);
        }
        gun=Gun(root,new Vector3(.29f,1.2f,.38f)); gun.gameObject.SetActive(false);
        for(int side=-1;side<=1;side+=2){
            Part(root,"Vest shoulder webbing",new Vector3(side*.21f,1.4f,.22f),new Vector3(.075f,.4f,.055f),Concrete);
            Part(joints[side<0?2:3],"Protective knee pad",new Vector3(0,-.42f,.15f),new Vector3(.21f,.22f,.09f),Concrete,PrimitiveType.Sphere);
            Part(joints[side<0?2:3],"Boot toe",new Vector3(0,-.74f,.18f),new Vector3(.25f,.18f,.32f),Dark,PrimitiveType.Sphere);
        }
        Part(root,"Utility holster",new Vector3(.36f,.78f,0),new Vector3(.15f,.28f,.18f),Dark);
        if(enemy){Part(root,"Helmet back shell",new Vector3(0,1.96f,-.1f),new Vector3(.46f,.3f,.4f),Dark,PrimitiveType.Sphere);Part(root,"Security headset",new Vector3(.23f,1.85f,0),new Vector3(.1f,.16f,.15f),Concrete);Part(root,"Radio antenna",new Vector3(-.26f,1.66f,-.25f),new Vector3(.035f,.3f,.035f),Dark);}
        Part(root,"Belt",new Vector3(0,.92f,0),new Vector3(.64f,.1f,.4f),Dark);
        return root;
    }
    public static Transform Gun(Transform parent,Vector3 position)
    {
        var gun=Pivot(parent,"Tactical carbine",position);
        Part(gun,"Upper receiver",new Vector3(0,.03f,0),new Vector3(.16f,.16f,.5f),Dark);
        Part(gun,"Lower receiver",new Vector3(0,-.09f,-.05f),new Vector3(.14f,.13f,.3f),Concrete);
        Part(gun,"Ventilated handguard",new Vector3(0,.025f,.38f),new Vector3(.17f,.17f,.4f),Teal);
        for(int i=0;i<5;i++){Part(gun,"Rail segment",new Vector3(0,.13f,-.17f+i*.15f),new Vector3(.19f,.035f,.045f),Dark);for(int side=-1;side<=1;side+=2)Part(gun,"Cooling slot",new Vector3(side*.09f,.02f,.24f+i*.055f),new Vector3(.018f,.065f,.027f),Dark);}
        Part(gun,"Rifled barrel",new Vector3(0,.035f,.72f),new Vector3(.07f,.18f,.07f),Dark,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
        Part(gun,"Muzzle brake",new Vector3(0,.035f,.94f),new Vector3(.105f,.09f,.105f),Concrete,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
        Part(gun,"Adjustable stock rail",new Vector3(0,.02f,-.4f),new Vector3(.075f,.075f,.35f),Dark);
        Part(gun,"Shoulder stock",new Vector3(0,-.015f,-.58f),new Vector3(.16f,.24f,.3f),Teal);
        Part(gun,"Stock butt pad",new Vector3(0,-.025f,-.75f),new Vector3(.18f,.28f,.055f),Dark);
        Part(gun,"Pistol grip",new Vector3(0,-.24f,-.15f),new Vector3(.11f,.24f,.13f),Dark).localRotation=Quaternion.Euler(-15,0,0);
        Part(gun,"Curved magazine",new Vector3(0,-.24f,.12f),new Vector3(.12f,.31f,.16f),Concrete).localRotation=Quaternion.Euler(-12,0,0);
        Part(gun,"Magazine base",new Vector3(0,-.4f,.16f),new Vector3(.14f,.04f,.17f),Dark);
        Part(gun,"Optic mount",new Vector3(0,.19f,-.03f),new Vector3(.13f,.09f,.19f),Dark);
        Part(gun,"Reflex sight",new Vector3(0,.27f,-.02f),new Vector3(.16f,.13f,.1f),Teal);
        Part(gun,"Optic glass",new Vector3(0,.28f,.035f),new Vector3(.105f,.075f,.012f),Glass);
        Part(gun,"Charging handle",new Vector3(.13f,.03f,-.08f),new Vector3(.12f,.05f,.055f),Concrete);
        var flash=Part(gun,"Muzzle flash",new Vector3(0,.035f,1.09f),new Vector3(.12f,.12f,.21f),Gold,PrimitiveType.Sphere);flash.gameObject.SetActive(false);
        return gun;
    }
    public static Transform Jet(Transform parent, bool enemy, float scale=1)
    {
        var jet=Pivot(parent,enemy?"Enemy interceptor":"Kestrel fighter",Vector3.zero);
        jet.localScale=Vector3.one*scale;
        var paint=enemy?Red:Teal;
        Part(jet,"Fuselage",Vector3.zero,new Vector3(1.3f,.7f,5.7f),paint,PrimitiveType.Sphere);
        var nose=Part(jet,"Nose",new Vector3(0,0,3.1f),new Vector3(.7f,.45f,2),Dark,PrimitiveType.Sphere);
        Part(jet,"Cockpit canopy",new Vector3(0,.5f,.9f),new Vector3(.85f,.5f,1.9f),Glass,PrimitiveType.Sphere);
        for(int side=-1;side<=1;side+=2)
        {
            Wing(jet,new Vector3[]{new Vector3(side*.4f,0,1.5f),new Vector3(side*4,0,-1.7f),new Vector3(side*.4f,0,-1.2f)},paint,"Swept wing");
            Wing(jet,new Vector3[]{new Vector3(side*.3f,.1f,-1.7f),new Vector3(side*2,.1f,-3.2f),new Vector3(side*.3f,.1f,-2.8f)},paint,"Tailplane");
            var livery=WorldModels.Paint(enemy?0xff9e4c:0x18c4ce);
            Part(jet,"Wing stripe",new Vector3(side*2.57f,.048f,-1.01f),new Vector3(.29f,.051f,.84f),livery).localRotation=Quaternion.Euler(0,side*-9,0);
            Part(jet,"Fin badge",new Vector3(side*.685f,1.16f,-2.07f),new Vector3(.166f,.26f,1.1f),livery).localRotation=Quaternion.Euler(12,0,side*-17);
            var fin=Part(jet,"Tail fin",new Vector3(side*.48f,.7f,-2.15f),new Vector3(.13f,1.6f,1.1f),Dark); fin.localRotation=Quaternion.Euler(12,0,side*-17);
            Part(jet,"Engine",new Vector3(side*.42f,-.03f,-2.25f),new Vector3(.63f,.63f,1.25f),Dark,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
            Part(jet,"Exhaust",new Vector3(side*.42f,0,-3.1f),new Vector3(.4f,.4f,1.5f),Gold,PrimitiveType.Sphere);
            Part(jet,"Missile rail",new Vector3(side*2.3f,-.18f,-.7f),new Vector3(.18f,.18f,1.8f),Concrete,PrimitiveType.Capsule).localRotation=Quaternion.Euler(90,0,0);
            Part(jet,"Navigation light",new Vector3(side*3.8f,.08f,-1.7f),Vector3.one*.18f,side<0?Red:Light,PrimitiveType.Sphere);
            var wheel=Part(jet,"Landing gear",new Vector3(side*.8f,-.8f,-1),new Vector3(.2f,.55f,.55f),Dark,PrimitiveType.Cylinder); wheel.localRotation=Quaternion.Euler(0,0,90);
        }
        return jet;
    }
    private static void Wing(Transform parent,Vector3[] vertices,Material mat,string name)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);
        // Separate front/back vertices: shared opposite faces cancel their normals and render black.
        var mesh=new Mesh{vertices=new[]{vertices[0],vertices[1],vertices[2],vertices[0],vertices[1],vertices[2]},triangles=new[]{0,1,2,5,4,3}};mesh.RecalculateNormals();
        go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    public static Transform Marker(Vector3 position,Material mat,string name)
    {
        var t=Part(null,name,position,new Vector3(1.8f,.06f,1.8f),mat,PrimitiveType.Cylinder);
        return t;
    }
}
