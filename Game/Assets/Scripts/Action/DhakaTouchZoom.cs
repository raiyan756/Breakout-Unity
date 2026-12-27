using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud
{
    private readonly CampaignPinchZoom pinch=new CampaignPinchZoom();
    private readonly HashSet<int> worldFingers=new HashSet<int>();
    private readonly HashSet<int> liveFingers=new HashSet<int>();
    private void ResetPinch(){pinch.Reset();worldFingers.Clear();liveFingers.Clear();}
    private bool TouchStartsOnWorld(Vector2 screenPosition)
    {
        if(Root?.panel==null)return false;
        var panelPosition=RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(screenPosition.x,Screen.height-screenPosition.y));
        var element=Root.panel.Pick(panelPosition);
        for(var current=element;current!=null;current=current.parent)
            if(current is Button||current==stick||current==overlay||current==mapOverlay)return false;
        return true;
    }
    private void UpdatePinchZoom()
    {
        var touchscreen=Touchscreen.current;
        if(touchscreen==null||!mission.game.Active||mission.Home||mission.MapOpen||BriefingOpen){ResetPinch();return;}
        liveFingers.Clear();int a=-1,b=-1,count=0;Vector2 p=default,q=default;
        foreach(var touch in touchscreen.touches){
            if(!touch.press.isPressed)continue;
            int id=touch.touchId.ReadValue();liveFingers.Add(id);
            if(touch.press.wasPressedThisFrame&&TouchStartsOnWorld(touch.position.ReadValue()))worldFingers.Add(id);
            if(!worldFingers.Contains(id))continue;
            count++;if(a<0){a=id;p=touch.position.ReadValue();}else if(b<0){b=id;q=touch.position.ReadValue();}
        }
        worldFingers.RemoveWhere(id=>!liveFingers.Contains(id));
        if(count!=2){pinch.Reset();return;}
        // Stable identity even if Input System touch slots change order.
        if(a>b){(a,b)=(b,a);(p,q)=(q,p);}
        float ratio=pinch.Sample(a,b,p,q);
        mission.ChangeZoom(mission.Zoom*(ratio-1));
    }
}
