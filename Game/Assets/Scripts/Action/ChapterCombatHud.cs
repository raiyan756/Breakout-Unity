using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private Label reloadPrompt;
    private VisualElement reloadArc;
    private float reloadFraction;
    private void BuildCombatFeedback()
    {
        cues=new VisualElement{pickingMode=PickingMode.Ignore};
        cues.StretchToParentSize();play.Insert(0,cues);cues.generateVisualContent+=DrawCues;
        foreach(var button in new[]{attack,reload,context,evade,melee}){
            Border(button,button==context?Gold:Ink,3);
            button.style.marginRight=0;
            // Press feedback must not shrink the outer directional touch target.
            var art=button==attack?(VisualElement)attackGlyph:button;
            button.RegisterCallback<PointerDownEvent>(_=>art.style.scale=new Scale(Vector3.one*.92f),TrickleDown.TrickleDown);
            button.RegisterCallback<PointerUpEvent>(_=>art.style.scale=new Scale(Vector3.one),TrickleDown.TrickleDown);
            button.RegisterCallback<PointerCaptureOutEvent>(_=>art.style.scale=new Scale(Vector3.one));
            button.RegisterCallback<PointerCancelEvent>(_=>art.style.scale=new Scale(Vector3.one));
        }
        context.style.backgroundColor=Gold;
        contextLabel.style.backgroundColor=Night;contextLabel.style.color=Color.white;
        contextLabel.style.height=24;contextLabel.style.whiteSpace=WhiteSpace.NoWrap;
        reloadPrompt=FlightButtonLabel(reload);reloadPrompt.text="RELOAD";reloadPrompt.style.fontSize=14;
        reloadPrompt.style.backgroundColor=Night;reloadPrompt.style.color=Color.white;
        reloadArc=new VisualElement{pickingMode=PickingMode.Ignore};
        reloadArc.StretchToParentSize();reload.Add(reloadArc);
        reloadArc.generateVisualContent+=ctx=>{
            var p=ctx.painter2D;var rect=reloadArc.contentRect;float r=rect.width*.45f;
            p.lineWidth=5;p.strokeColor=Teal;p.BeginPath();
            for(int i=0;i<=40;i++){
                float t=reloadFraction*i*Mathf.PI/20;
                var point=rect.center+new Vector2(Mathf.Sin(t),-Mathf.Cos(t))*r;
                if(i==0)p.MoveTo(point);else p.LineTo(point);
            }
            p.Stroke();
        };
        refillAmmo.style.height=54;Border(refillAmmo,Ink,2);
    }
    VisualElement cues;
    bool cuesVisible;
    void DrawCues(MeshGenerationContext ctx){
        if(!cuesVisible)return;
        var g=mission.game;
        var pen=ctx.painter2D;
        var size=cues.contentRect.size;
        var offset=cues.worldBound.position;
        Vector2 PanelPoint(Vector3 point){
            var v=g.view.WorldToViewportPoint(point);
            return new Vector2(v.x*Root.worldBound.width,(1-v.y)*Root.worldBound.height)-offset;
        }
        // Four short corner marks leave the face, health bar and hit marker clear.
        var target=mission.AssistedTarget;
        if(target!=null&&target.Alive&&target.gameObject.activeInHierarchy){
            var center=PanelPoint(target.AimPoint);
            float radius=Mathf.Clamp((PanelPoint(target.AimPoint+g.view.transform.right*.72f)-center).magnitude,15,32);
            for(int pass=0;pass<2;pass++){
                pen.strokeColor=pass==0?new Color(.02f,.12f,.17f,.75f):new Color(1,.83f,.3f,.98f);
                pen.lineWidth=pass==0?5:2.5f;pen.BeginPath();
                for(int i=0;i<4;i++){
                    Vector2 side=new Vector2(i<2?1:-1,(i&1)==0?1:-1);
                    Vector2 corner=center+side*radius;
                    pen.MoveTo(corner-Vector2.right*side.x*9);pen.LineTo(corner);
                    pen.LineTo(corner-Vector2.up*side.y*9);
                }
                pen.Stroke();
            }
        }
        if(g.hitUntil>Time.time){
            Vector2 at=PanelPoint(g.confirmedHit);
            pen.strokeColor=new Color(1,1,1,Mathf.Clamp01((g.hitUntil-Time.time)*13));pen.lineWidth=3;
            pen.BeginPath();
            for(int i=0;i<4;i++){
                var d=new Vector2(i<2?1:-1,(i&1)==0?1:-1);
                pen.MoveTo(at+5*d);pen.LineTo(at+12*d);
            }
            pen.Stroke();
        }
        if(g.damageUntil<=Time.time)return;
        var red=new Color(1,.19f,.11f,Mathf.Clamp01((g.damageUntil-Time.time)*5)*.84f);
        pen.strokeColor=red;pen.lineWidth=5;
        var p=PanelPoint(g.player.AimPoint);
        var delta=Vector3.ProjectOnPlane(g.damageFrom,Vector3.up);
        var dir=(PanelPoint(g.player.AimPoint+delta)-p).normalized;
        // Never invent a direction for environmental damage.
        if(dir.sqrMagnitude>.5f){
            var tip=p+dir*117;var side=new Vector2(dir.y,-dir.x)*22;
            pen.BeginPath();pen.MoveTo(tip-dir*10+side);pen.LineTo(tip);pen.LineTo(tip-dir*10-side);pen.Stroke();
        }
        pen.lineWidth=6;red.a*=.54f;pen.strokeColor=red;
        for(int i=0;i<4;i++){
            var edge=i<2?Vector2.right:Vector2.up;
            if((i&1)==0)edge=-edge;
            if(Vector2.Dot(edge,dir)<0)continue;
            var center=size*.5f+Vector2.Scale(edge,size*.5f-Vector2.one*5);
            var perpendicular=new Vector2(edge.y,-edge.x)*68;
            pen.BeginPath();pen.MoveTo(center-perpendicular);pen.LineTo(center+perpendicular);pen.Stroke();
        }
    }
    private void UpdateCombatFeedback(EscapeMission game,bool flight)
    {
        bool show=!flight&&game.Active&&(mission.AssistedTarget!=null||game.hitUntil>Time.time||game.damageUntil>Time.time);
        if(show||cuesVisible){cuesVisible=show;cues.MarkDirtyRepaint();}
        bool armed=!flight&&game.HasGun,loading=armed&&game.ReloadRemaining>0;
        bool empty=armed&&!loading&&game.Magazine==0;
        bool low=armed&&!loading&&game.Magazine<=3;
        float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*6);
        ammo.style.color=empty?Coral:low?Gold:Ink;
        if(empty)ammo.text=game.Reserve>0?"0 / "+game.Reserve+"   RELOAD":"OUT OF AMMO";
        hp.style.backgroundColor=!flight&&game.Recovering?Color.Lerp(new Color(.06f,.63f,.34f),new Color(.4f,.93f,.52f),pulse):Teal;
        bool prompt=empty&&game.Reserve>0;
        reloadPrompt.style.display=prompt?DisplayStyle.Flex:DisplayStyle.None;
        reload.style.display=flight||armed&&(!empty||game.Reserve>0)?DisplayStyle.Flex:DisplayStyle.None;
        reload.style.backgroundColor=prompt?Color.Lerp(new Color32(163,45,20,255),new Color32(221,93,14,255),pulse):Paper;
        reloadArc.style.display=loading?DisplayStyle.Flex:DisplayStyle.None;
        if(loading){reloadFraction=1-Mathf.Clamp01(game.ReloadRemaining/EscapeMission.ReloadDuration);reloadArc.MarkDirtyRepaint();}
        if(context.resolvedStyle.display!=DisplayStyle.None)context.style.backgroundColor=Color.Lerp(Gold,new Color(1,.85f,.45f),pulse);
    }
}
