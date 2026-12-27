using UnityEngine;

// Visual additions are always children of the section that owns their lifetime.
internal static partial class IslandRoutes {
    internal static void Docks(Transform root) {
        var b=new CoastalMesh(root,214);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
            if(r.name=="Concrete cover")r.sharedMaterial=CoastalMesh.Mat("plaster");
            if(r.name!="Corrugated cargo body")continue;
            var t=r.transform;
            Vector3 p=t.parent.localPosition;
            float w=t.localScale.x,d=t.localScale.z;
            for(int s=-1;s<=1;s+=2){
                for(int j=-1;j<=1;j+=2){
                    var hinge=p+new Vector3(j*w*.33f,0,s*(d*.5f+.096f));
                    b.Beam(hinge+Vector3.up*.2f,hinge+Vector3.up*3.09f,.054f,0x303e51);
                    for(int k=0;k<3;k++)b.Box("paint",hinge+Vector3.up*(.45f+k*1.15f),new(.19f,.11f,.155f),0xadbec5);
                }
                b.Box("paint",p+new Vector3(.58f,1.86f,s*(d*.5f+.118f)),new(.67f,.51f,.044f),0xffba21,0,0,45);
                for(float k=-d*.45f;k<d*.46f;k+=.54f)b.Box("paint",p+new Vector3(s*(w*.5f+.025f),1.63f,k),new(.07f,3.13f,.062f),0x355068);
                for(int j=-1;j<=1;j+=2)b.Box("paint",p+new Vector3(w*.37f*j,3.45f,s*d*.42f),new(.49f,.056f,.26f),0xffba21);
            }
        }
        for(int z=5;z<203;z+=12){
            b.Box("wood",new(-19.4f,-.16f,z),new(2.33f,.34f,11.91f));
            b.Beam(new(-20,-.7f,z),new(-20,.87f,z),.21f,0x95613b,"bark");
            b.Beam(new(-20,.64f,z),new(-20,.84f,z),.227f,0xf2c76c);
            b.Palm(23,0,z,b.Rand(6,9),-2.45f);
        }
        for(int s=-1;s<=1;s+=2)foreach(int z in new[]{70,132}){
            for(int k=0;k<7;k++)b.Beam(new(s*15,k+2,z-1),new(s*15,k+3,z+1),.115f,0xf58128);
            for(int k=-1;k<=1;k+=2)b.Beam(new(s*15,.2f,z+k),new(s*15,10,z+k),.133f,0xffc752);
        }
        b.Finish(true);
    }
}
