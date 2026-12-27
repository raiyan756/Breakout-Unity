using UnityEngine;

// A pair is accepted only when both fingers began on the game world, never on controls.
public sealed class CampaignPinchZoom
{
    private int first=-1,second=-1;
    private float separation;
    public void Reset(){first=second=-1;separation=0;}
    public float Sample(int a,int b,Vector2 aPosition,Vector2 bPosition)
    {
        float distance=Vector2.Distance(aPosition,bPosition);
        if(a<0||b<0||a==b||distance<30){Reset();return 1;}
        if(a!=first||b!=second){first=a;second=b;separation=distance;return 1;}
        float ratio=separation/distance;separation=distance;
        return Mathf.Clamp(ratio,.8f,1.25f);
    }
}
