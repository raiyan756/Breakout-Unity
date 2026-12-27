using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private VisualElement profile;
    private RenderTexture portraitTexture;
    private GameObject studio,modelPreview;
    private Label recordSummary;
    private Image livePortrait;
    private float turn;
    private void BuildProfile(VisualElement tools){
        var entry=Button(tools,"HERO",PreviewHero,"hero");
        entry.style.flexGrow=1;Space(entry,50);entry.style.color=Gold;
        profile=Overlay(overlay);profile.style.backgroundColor=new Color(.016f,.054f,.11f,.84f);
        var card=Panel(SafeLayer(profile));card.style.width=680;card.style.maxWidth=Length.Percent(94);
        Row(card);Border(card,LineColor,1);
        livePortrait=new Image{scaleMode=ScaleMode.ScaleToFit};
        Space(livePortrait,386);livePortrait.style.width=292;card.Add(livePortrait);
        var info=new VisualElement();card.Add(info);info.style.flexGrow=1;
        info.style.paddingLeft=info.style.paddingRight=16;
        Bold(Text(info,"HERO PROFILE",16),Teal);
        Bold(Text(info,"RYAN",48),Ink);
        recordSummary=Text(info,"",19);
        var rotate=new VisualElement();info.Add(rotate);Row(rotate);
        var left=Button(rotate,"<    TURN",()=>turn-=55,"turn-left");
        var right=Button(rotate,"TURN    >",()=>turn+=55,"turn-right");
        left.style.flexGrow=right.style.flexGrow=1;Space(left,52);Space(right,52);
        Accent(Button(info,"BACK",HideProfile,"profile-back"));
        profile.style.display=DisplayStyle.None;
    }
    private void PreviewHero(){
        if(studio==null){
            var prefab=Resources.Load<GameObject>("Characters/Player");
            if(prefab==null)return;
            studio=new GameObject("Hero preview");
            studio.transform.position=new Vector3(4000,0,0);
            modelPreview=Instantiate(prefab,studio.transform,false);
            var animation=modelPreview.GetComponentInChildren<Animation>();
            if(animation!=null&&animation["idle"]!=null){
                animation.cullingType=AnimationCullingType.AlwaysAnimate;
                animation["idle"].wrapMode=WrapMode.Loop;animation.Play("idle");animation.Sample();
            }
            foreach(var renderer in modelPreview.GetComponentsInChildren<SkinnedMeshRenderer>())
                if(renderer.name=="Player behind cover")renderer.enabled=false;
            foreach(var child in modelPreview.GetComponentsInChildren<Transform>(true))child.gameObject.layer=31;
            var cameraObject=new GameObject("Portrait");
            cameraObject.transform.SetParent(studio.transform,false);
            var view=cameraObject.AddComponent<Camera>();
            view.cullingMask=1<<31;view.orthographic=true;view.orthographicSize=1.32f;
            view.nearClipPlane=.05f;view.farClipPlane=10;
            view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color32(18,54,72,255);
            cameraObject.transform.localPosition=new Vector3(0,1.35f,4);
            cameraObject.transform.LookAt(studio.transform.position+Vector3.up*.99f);
            portraitTexture=new RenderTexture(384,512,24,RenderTextureFormat.ARGB32);
            view.targetTexture=portraitTexture;livePortrait.image=portraitTexture;
        }
        int score=0,stars=0;
        for(int i=1;i<=(mission.CanStart(11)?20:10);i++){
            var entry=mission.State.Record(i);
            score+=entry.bestScore;stars+=entry.bestStars;
        }
        recordSummary.text="Campaign score   "+score.ToString("N0")+"\nStars earned   "+stars;
        turn=-22;studio.SetActive(true);profile.style.display=DisplayStyle.Flex;
    }
    private void HideProfile(){
        if(studio!=null)studio.SetActive(false);
        profile.style.display=DisplayStyle.None;
    }
    private void OnDestroy(){
        if(studio!=null)Destroy(studio);
        if(portraitTexture!=null){portraitTexture.Release();Destroy(portraitTexture);}
    }
}
