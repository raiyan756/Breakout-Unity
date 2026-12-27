using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class PolishReleaseCheck
{
    public static void BuildAndroid()
    {
        foreach(string role in new[]{"Player","Enemy"}){
            var prefab=Resources.Load<GameObject>("Characters/"+role);
            if(prefab==null)throw new Exception("Missing Kenney "+role);
            var instance=UnityEngine.Object.Instantiate(prefab);
            try{
                var animation=instance.GetComponentInChildren<Animation>();
                animation.GetClip("idle").SampleAnimation(animation.gameObject,.2f);
                var bones=instance.GetComponentsInChildren<Transform>();
                for(int side=0;side<2;side++){
                    string prefix=side==0?"Left":"Right";
                    var upper=bones.First(t=>t.name==prefix+"Arm");var elbow=bones.First(t=>t.name==prefix+"ForeArm");var hand=bones.First(t=>t.name==prefix+"Hand");
                    var grip=side==0?new Vector3(0,-.05f,.32f):new Vector3(0,-.20f,-.15f);
                    var target=new Vector3(.10f,1.25f,.10f)+grip*.78f;
                    float reach=Vector3.Distance(upper.position,elbow.position)+Vector3.Distance(elbow.position,hand.position);
                    float required=Vector3.Distance(upper.position,target);
                    Debug.Log("WEAPON_GRIP "+role+" "+prefix+" required="+required+" arm="+reach+" shoulder="+upper.position);
                    if(required>reach+.015f)throw new Exception(role+" "+prefix+" grip is outside arm reach");
                }
            }finally{UnityEngine.Object.DestroyImmediate(instance);}
        }
        AndroidBuild.Build();
    }
}
