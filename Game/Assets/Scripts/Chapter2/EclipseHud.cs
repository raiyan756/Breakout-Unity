using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DhakaMissionHud {
    private void RefreshEclipse(){
        var e=mission.eclipse;
        if(e.Riding){
            melee.style.display=reload.style.display=evade.style.display=DisplayStyle.None;
            boost.style.display=DisplayStyle.Flex;
            boost.style.backgroundColor=e.Boost>0?Paper:Gold;
            boost.style.color=e.Boost>0?Ink:Night;
            boost.text=e.Boost>0?Mathf.CeilToInt(e.Boost)+" s":"BOOST";
            ammo.text=e.Vertical?"ALT  "+e.Height.ToString("0.0")+" m":e.Travel==EclipseCampaign.Mode.FireTruck?"FIRE TRUCK":e.Travel==EclipseCampaign.Mode.Launch?"BOAT":e.Travel.ToString().ToUpperInvariant();
        }
        string status=e.Status;
        if(status.Length>0)ammo.text+="   "+status;
        if(e.Chief==null||!e.Chief.Alive)return;
        boss.style.display=DisplayStyle.Flex;bossName.text=e.Chief.name.ToUpperInvariant();
        bossHp.style.width=Length.Percent(100*e.Chief.health/e.Chief.MaxHealth);
        bossArmor.style.width=Length.Percent(e.Shield?100:0);
    }
}
