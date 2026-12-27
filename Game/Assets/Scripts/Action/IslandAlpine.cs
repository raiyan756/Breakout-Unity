using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Alpine(Transform root,float end,int leg){
        var b=new CoastalMesh(root,635+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            if(r.name=="Outcrop"||r.name=="Broken face")r.sharedMaterial=CoastalMesh.Mat("stone");
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<end+22;j+=8){
                float x=s*b.Rand(10,15),h=b.Rand(2.2f,6.9f),z=j+s*2;
                b.Boulder(new(x,-2.55f,z),new(3.7f,h,4.52f),0xa6bcda);
                b.Boulder(new(x,-2.55f+h*.75f,z),new(2.44f,h*.24f,3.31f),0xeaf9ff,"paint");
                for(int i=0;i<5;i++){
                    float f=b.Rand(1.3f,2.66f);
                    Vector3 p=new(x-s*f,-2.55f+h*.67f,z+b.Rand(-2,2));
                    b.Beam(p,p+Vector3.down*b.Rand(.38f,2.42f),.188f,0xa4d9f2,"paint",5,.04f);
                }
                if(j%16==0){
                    float y=h*.69f-2.56f;
                    b.Beam(new(x,y,z),new(x,y+4.3f,z),.19f,0xa47862,"bark");
                    for(int i=0;i<4;i++){
                        Vector3 p=new(x,y+i*.86f+.78f,z);
                        b.Beam(p,p+Vector3.up*2,1.72f-i*.28f,0x326472,"paint",9,.03f);
                        b.Beam(p+Vector3.up*.39f,p+Vector3.up*2.12f,1.42f-i*.22f,0xe7f7ff,"paint",9,.02f);
                    }
                }
            }
        }
        b.Finish();
    }
}
