#if UNITY_EDITOR || DEBUG
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
public sealed partial class MobileControlCheck {
    IEnumerator Discovery(){
        var root=c.Controls.Root;
        var dir=System.Environment.GetEnvironmentVariable("PHASE_DIR")??Application.temporaryCachePath;
        IEnumerator Inspect(string title){
            yield return new WaitForSeconds(.45f);
            foreach(var text in root.Query<TextElement>().ToList()){
                if(!text.visible||text.worldBound.width<1||text.worldBound.height<1)continue;
                bool shown=true;
                for(VisualElement parent=text;parent!=null;parent=parent.parent)if(parent.resolvedStyle.display==DisplayStyle.None){shown=false;break;}
                if(shown)Check(!System.Text.RegularExpressions.Regex.IsMatch(text.text??"", @"(?i)chapter|\b(10|20) missions|/\s*(10|30)\s|of 10|hidden war"),title+" label "+text.name);
            }
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,title+".png"));yield return Frames();
        }
        Check(c.Home&&c.CurrentMission==1&&!c.CanStart(11),"fresh game");
        yield return Inspect("home");
        yield return TapAtlas("hero");yield return Inspect("hero");yield return TapAtlas("profile-back");
        yield return TapAtlas("menu-map");yield return Inspect("map");
        Check(c.MapOpen&&root.Q("mission-1").resolvedStyle.display==DisplayStyle.Flex,"first stop");
        for(int i=2;i<=10;i++)Check(root.Q("mission-"+i).resolvedStyle.display==DisplayStyle.None,"undiscovered "+i);
        Check(root.Q("chapter-2").resolvedStyle.display==DisplayStyle.None,"region hidden");
        c.SelectedMission=11;yield return Frames();Check(c.SelectedMission==1&&!c.StartNumber(11),"stale pin blocked");
        c.CloseMap();yield return Frames();c.State.missionOneComplete=true;c.OpenMap();yield return Frames();
        Check(root.Q("mission-2").resolvedStyle.display==DisplayStyle.Flex&&root.Q("mission-3").resolvedStyle.display==DisplayStyle.None,"next stop only");
        Debug.Log("ISLANDS DISCOVERY PASSED "+checks);Application.Quit(0);
    }
}
#endif
