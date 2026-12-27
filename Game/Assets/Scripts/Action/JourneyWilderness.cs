using UnityEngine;

public sealed partial class InlandJourney
{
    readonly Transform[] flock=new Transform[4],wings=new Transform[8];
    void BuildFlock(){
        for(int i=0;i<flock.Length;i++){
            var bird=flock[i]=EscapeArt.Pivot(world,"Swallow",Vector3.zero);
            bird.localRotation=Quaternion.Euler(0,66,0);
            Box(bird,"Body",0,0,0,.091f,.11f,.44f,Paint(0xffb152));
            for(int s=0;s<2;s++){
                var wing=wings[2*i+s]=EscapeArt.Pivot(bird,"Wing",Vector3.zero);
                Box(wing,"Flight feathers",s==0?-.194f:.194f,0,-.05f,.43f,.044f,.17f,Paint(0x295075));
            }
        }
        FlyBy();
    }
    void FlyBy(){
        float travel=Mathf.Repeat(time*5.3f+2,88);
        for(int i=0;i<flock.Length;i++){
            flock[i].localPosition=new Vector3(travel-18-i*1.12f,4.38f+Mathf.Sin(time*2+i)*.36f,P.z+travel*.34f+i%2*1.21f);
            float angle=13+Mathf.Sin(time*11+i)*33;
            for(int s=0;s<2;s++)wings[i*2+s].localRotation=Quaternion.Euler(0,0,s==0?-angle:angle);
        }
    }
    private void Rain()
    {
        for(int i=0;i<64;i++)scenery.Add(Block("Rain",(i*37%49-24)*.68f,i%9,0,.025f,.75f,.025f,0xc6e6ee));
    }
    private void SplitTrail(int color,float width)
    {
        float last=-8;
        int count=Leg==3?1:3;
        for(int j=0;j<count;j++){
            float z=count==1?36:14+j*16;
            float d=1.75f+j*.18f;
            Block("Rock shelf",0,-1,(last+z-d)/2,width,2,z-d-last,color);
            var gap=Block("Ravine",0,-2.12f,z,width,.04f,d*2,0x476886);
            Mark(Hazard.Gap,gap,width,d);
            Block("Landing edge",0,.045f,z+d+.26f,width,.07f,.42f,0x6cfce3);
            for(int i=-3;i<=3;i++)Block("Jump stripe",i*width/8,.04f,z-d-.8f,width/14,.04f,1.4f,0xffc850);
            last=z+d;
        }
        Block("Far side",0,-1,(last+Plan.Length+9)/2,width,2,Plan.Length+9-last,color);
    }
}
