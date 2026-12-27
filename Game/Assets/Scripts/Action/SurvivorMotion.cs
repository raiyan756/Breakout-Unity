using UnityEngine;

public sealed class SurvivorMotion : MonoBehaviour
{
    EscapeMission game;
    Animation clips;
    Vector3 previous;
    string state;
    public void Init(EscapeMission owner){
        game=owner;
        clips=GetComponentInChildren<Animation>();
        if(clips!=null)foreach(AnimationState a in clips)a.wrapMode=WrapMode.Loop;
        previous=transform.position;
    }
    void Update(){
        if(clips==null||game==null)return;
        float pace=Vector3.Distance(previous,transform.position)/Mathf.Max(.001f,Time.deltaTime);
        previous=transform.position;
        var next=pace>3.25f?"run":pace>.15f?"walk":"idle";
        if(next!=state){clips.CrossFade(next,.1f);state=next;}
        if(clips[state]!=null)clips[state].speed=!game.Active?0:state=="idle"?1:Mathf.Clamp(pace/(state=="run"?4.5f:1.8f),.4f,2);
    }
}
