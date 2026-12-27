using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private VisualElement scope,contacts;
    private float updateAt,damageTime,lastHealth;
    private HudGlyph actionIcon,secondaryIcon,specialIcon;
    private static void Segment(Painter2D p,Vector2 a,Vector2 b,Color color,float width){
        p.lineWidth=width;p.strokeColor=color;p.BeginPath();p.MoveTo(a);p.LineTo(b);p.Stroke();
    }
    private static void Dot(Painter2D p,Vector2 point,float size,Color color,bool fill=true){
        p.BeginPath();p.Arc(point,size,Angle.Degrees(0),Angle.Degrees(360));
        if(fill){p.fillColor=color;p.Fill();}
        else {p.lineWidth=2;p.strokeColor=color;p.Stroke();}
    }
    private void DrawStick(MeshGenerationContext ctx){
        var p=ctx.painter2D;var center=stick.contentRect.center;
        Dot(p,center,65,new Color(1,1,1,.28f),false);
        for(int i=0;i<4;i++){
            var dir=new Vector2(Mathf.Sin(i*Mathf.PI/2),Mathf.Cos(i*Mathf.PI/2));
            var side=new Vector2(dir.y,-dir.x);
            for(int s=-1;s<=1;s+=2)Segment(p,center+dir*81,center+dir*72+side*s*10,Ink,4);
        }
    }
    private void BuildRadar(){
        scope=new VisualElement{pickingMode=PickingMode.Ignore,name="tactical-radar"};
        scope.style.position=Position.Absolute;scope.style.top=18;scope.style.right=166;
        scope.style.width=scope.style.height=126;scope.style.backgroundColor=Paper;Round(scope,63);
        Border(scope,LineColor,2);play.Add(scope);scope.generateVisualContent+=DrawRadar;
        contacts=new VisualElement{pickingMode=PickingMode.Ignore};
        contacts.StretchToParentSize();play.Insert(0,contacts);contacts.generateVisualContent+=DrawContacts;
        actionIcon=context.Q<HudGlyph>();secondaryIcon=reload.Q<HudGlyph>();specialIcon=melee.Q<HudGlyph>();
    }
    private void DrawRadar(MeshGenerationContext ctx){
        var g=mission.game;
        if(!g.Active||g.player==null)return;
        var p=ctx.painter2D;Vector2 center=scope.contentRect.center;
        Dot(p,center,49,LineColor,false);Dot(p,center,25,LineColor,false);
        var yaw=Quaternion.Euler(0,-g.view.transform.eulerAngles.y,0);
        Vector3 origin=g.Flying?g.air.plane.position:g.player.transform.position;
        Vector2 Project(Vector3 point){
            Vector3 diff=yaw*(point-origin);
            return center+Vector2.ClampMagnitude(new Vector2(diff.x,-diff.z)*(g.Flying?.21f:2.6f),53);
        }
        if(g.Flying){
            foreach(var e in g.air.enemies)if(e!=null&&e.Alive&&!e.Retreating)Dot(p,Project(e.transform.position),4,Coral);
        }else{
            foreach(var e in g.enemies)if(e!=null&&e.Alive&&e.gameObject.activeInHierarchy&&(e.transform.position-origin).sqrMagnitude<32*32)
                Dot(p,Project(e.transform.position),3.8f,Coral);
        }
        Vector2 goal=Project(mission.Target);
        Dot(p,goal,6,Gold,false);
        Dot(p,center,5,Teal);
        Segment(p,center+Vector2.left*5,center+Vector2.up*-9,Ink,3);
        Segment(p,center+Vector2.right*5,center+Vector2.up*-9,Ink,3);
    }
    private void DrawContacts(MeshGenerationContext ctx){
        var g=mission.game;if(!g.Active||!g.Flying)return;
        var p=ctx.painter2D;
        foreach(var e in g.air.enemies){
            if(e==null||!e.Alive||e.Retreating)continue;
            var q=g.view.WorldToViewportPoint(e.transform.position);
            if(q.z<=0||q.x<0||q.x>1||q.y<0||q.y>1)continue;
            var center=new Vector2(q.x*Root.worldBound.width,(1-q.y)*Root.worldBound.height)-play.worldBound.position;
            float r=Mathf.Clamp(1500/q.z,11,26);Color color=e==g.air.Target?Gold:Coral;
            for(int s=-1;s<=1;s+=2){
                var tip=center+Vector2.right*r*s;
                Segment(p,tip,center+Vector2.up*r,color,2.4f);
                Segment(p,tip,center+Vector2.down*r,color,2.4f);
            }
        }
    }
    private void AnimateInterface(bool modal,bool end){
        if(studio!=null&&studio.activeSelf){
            if(!modal||mission.MapOpen||BriefingOpen)HideProfile();
            else modelPreview.transform.localRotation=Quaternion.Slerp(modelPreview.transform.localRotation,Quaternion.Euler(0,turn+5*Mathf.Sin(Time.unscaledTime*1.3f),0),Time.unscaledDeltaTime*10);
        }
        if(mission.MapOpen||BriefingOpen)return;
        float now=Time.unscaledTime;
        if(modal){
            float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((now-entered)*4));
            if(now-entered<.35f||menuContent.style.opacity.value<1){
                menuContent.style.opacity=.55f+t*.45f;
                menuContent.style.translate=new Translate(-22*(1-t),0,0);
                resultStars.style.scale=new Scale(Vector3.one*(.6f+.4f*t));
            }
            float reveal=regionReveal?1-Mathf.SmoothStep(0,1,(now-entered)/.75f):0;
            heading.style.translate=new Translate(reveal*24,0,0);
            heading.style.opacity=1-.64f*reveal;
            menuArt.style.scale=new Scale(Vector3.one*(1.032f+.021f*Mathf.Sin(now*.46f)));
            menuArt.style.translate=new Translate(0,4*Mathf.Sin(now*.76f),0);
            return;
        }
        var g=mission.game;
        if(now>=updateAt){scope.MarkDirtyRepaint();updateAt=now+.08f;}
        contacts.style.display=g.Flying?DisplayStyle.Flex:DisplayStyle.None;
        if(g.Flying)contacts.MarkDirtyRepaint();
        secondaryIcon.SetKind(g.Flying?"flight":"reload");
        specialIcon.SetKind(g.Flying?"flare":"fist");
        actionIcon.SetKind(contextLabel.text=="DROP LOAD"?"drop":contextLabel.text=="JUMP"||contextLabel.text=="VAULT"?"jump":"use");
        float health=g.Flying?g.air.Health:g.player.health;
        if(health<lastHealth)damageTime=now+.34f;
        lastHealth=health;
        if(now<damageTime)hp.style.backgroundColor=Color.Lerp(Teal,Coral,(damageTime-now)/.34f);
    }
}
