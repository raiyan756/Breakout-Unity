#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class MobilePolishCheck : MonoBehaviour
{
    private EscapeMission g;private DhakaMissionOne c;private Touchscreen touch;private int checks;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"-mobile-polish-check")>=0)new GameObject("Mobile polish verification").AddComponent<MobilePolishCheck>();}
    private IEnumerator Start()
    {
        Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        yield return new WaitForSeconds(2);Screen.SetResolution(1281,720,false);yield return new WaitForSeconds(.3f);Screen.SetResolution(1280,720,false);yield return new WaitForSeconds(.3f);g=FindAnyObjectByType<EscapeMission>();c=g.campaign;g.Automated=true;
        foreach(var device in InputSystem.devices)if(device is Mouse||device is Touchscreen||device is Keyboard)InputSystem.DisableDevice(device);
        touch=InputSystem.AddDevice<Touchscreen>();
        c.State.activeCampaignMission=1;c.State.campaignStarted=true;c.State.missionCheckpoint=2;c.State.breakoutRevision=1;c.State.breakoutMagazine=0;c.State.breakoutReserve=0;c.StartMission();
        foreach(var e in g.enemies)e.gameObject.SetActive(false);
        yield return null;yield return null;
        Check(g.player.characterVisual!=null&&g.player.GetComponentInChildren<SkinnedMeshRenderer>()!=null,"player uses Kenney skinned model");
        var enemy=g.SpawnEnemy(g.player.transform.position+new Vector3(3,0,2),true);enemy.gameObject.SetActive(false);
        Check(enemy.characterVisual!=null,"enemy uses Kenney skinned model");
        var animation=g.player.model.GetComponentInChildren<Animation>();Check(animation.GetClip("run")!=null&&animation.GetClip("idle")!=null,"authored locomotion clips present");
        Transform knee=null;foreach(var bone in animation.GetComponentsInChildren<Transform>())if(bone.name=="LeftLeg")knee=bone;
        animation.Play("run");animation["run"].time=.05f;animation.Sample();var kneePose=knee.localRotation;animation["run"].time=.3f;animation.Sample();Check(Quaternion.Angle(kneePose,knee.localRotation)>5,"run animation drives actual rig bones");animation.Play("idle");
        Check(c.CanRefillAmmo,"empty earned gun permits refill");yield return Capture("polish-empty-ammo.png");
        yield return Click("refill-ammo");Check(g.Magazine==12&&g.Reserve==48&&!c.CanRefillAmmo,"touch refill restores one magazine and reserve then hides");
        g.Magazine=0;g.Reserve=12;Check(!c.CanRefillAmmo,"normal reload cannot request free refill");g.Magazine=g.Reserve=0;g.HasGun=false;Check(!c.CanRefillAmmo,"unarmed player cannot acquire gun from refill");g.HasGun=true;
        c.SetPaused(true);Check(!c.CanRefillAmmo,"paused refill disabled");c.SetPaused(false);c.RefillAmmo();
        var rotation=g.view.transform.rotation;var position=g.view.transform.position;g.fx.Shake(1);
        yield return new WaitForSeconds(.25f);Check(g.fx.ShakeOffset==Vector3.zero,"campaign damage and firing shake disabled");
        Check(Quaternion.Angle(rotation,g.view.transform.rotation)<.01f,"idle camera angle remains fixed");
        g.Teleport(c.Point(-14,87));yield return new WaitForSeconds(.5f);Check(Quaternion.Angle(rotation,g.view.transform.rotation)<.01f,"camera does not tilt beside containers or walls");
        float z=c.Zoom;var p=ScreenPoint(new Vector2(500,330));var q=ScreenPoint(new Vector2(700,330));
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Began);Touch(2,q,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        for(int i=1;i<=8;i++){Touch(1,p+Vector2.left*i*3,UnityEngine.InputSystem.TouchPhase.Moved);Touch(2,q+Vector2.right*i*3,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();}
        Check(c.Zoom<z-.2f,"two world fingers pinch outward to zoom in");
        for(int i=8;i>=0;i--){Touch(1,p+Vector2.left*i*3,UnityEngine.InputSystem.TouchPhase.Moved);Touch(2,q+Vector2.right*i*3,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();}
        Check(Mathf.Abs(c.Zoom-z)<.15f,"pinch inward zooms back out");End(1,p);End(2,q);yield return Frames();
        var stick=ScreenPoint(c.Controls.Root.Q<VisualElement>("move-stick").worldBound.center);var fire=ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center);
        z=c.Zoom;Touch(3,stick,UnityEngine.InputSystem.TouchPhase.Began);Touch(4,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(3,stick+Vector2.up*35,UnityEngine.InputSystem.TouchPhase.Moved);Touch(4,fire+Vector2.left*10,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();
        Check(c.Controls.Move.sqrMagnitude>.1f&&c.Controls.AttackHeld,"joystick and fire accept simultaneous touches");Check(Mathf.Abs(c.Zoom-z)<.001f,"joystick plus fire never zooms");
        End(3,stick);End(4,fire);yield return Frames();Check(c.Controls.Move==Vector2.zero&&!c.Controls.AttackHeld,"touch release clears controls");
        c.State.missionOneComplete=c.State.missionTwoComplete=true;c.State.missionThreeStarted=true;c.State.missionThreeCheckpoint=3;c.State.legacyFlight=true;c.StartNumber(10);yield return Frames();
        Check(g.Flying&&!c.CanRefillAmmo,"flight keeps missile recharge and hides ground refill");
        rotation=g.view.transform.rotation;g.TestCommand=new EscapeCommand{move=Vector2.right,fire=true};yield return new WaitForSeconds(.6f);
        Check(Quaternion.Angle(rotation,g.view.transform.rotation)<.01f,"flight camera keeps level heading during bank");
        g.TestCommand=default;c.SetPaused(true);z=c.Zoom;Touch(7,p,UnityEngine.InputSystem.TouchPhase.Began);Touch(8,q,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();Touch(8,q+Vector2.right*100,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();Check(Mathf.Abs(c.Zoom-z)<.001f,"menus block pinch");End(7,p);End(8,q);
        c.State.activeCampaignMission=1;c.State.missionCheckpoint=2;c.State.breakoutMagazine=12;c.State.breakoutReserve=48;c.StartMission();foreach(var e in g.enemies)e.gameObject.SetActive(false);
        g.Teleport(c.Point(0,85));var showcase=g.SpawnEnemy(c.Origin+new Vector3(2.8f,0,88),true);showcase.transform.rotation=Quaternion.Euler(0,180,0);showcase.enabled=false;
        c.ChangeZoom(-20);yield return new WaitForSeconds(.5f);yield return Capture("polish-characters.png");
        Debug.Log("MOBILE_POLISH_PASSED checks="+checks);Application.Quit(0);
    }
    private IEnumerator Frames(){yield return null;yield return null;}
    private Vector2 ScreenPoint(Vector2 panel){float scale=Screen.width/c.Controls.Root.worldBound.width;return new Vector2(panel.x*scale,Screen.height-panel.y*scale);}
    private void Touch(int id,Vector2 p,UnityEngine.InputSystem.TouchPhase phase)=>InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=p,phase=phase,pressure=phase==UnityEngine.InputSystem.TouchPhase.Ended?0:1});
    private void End(int id,Vector2 p)=>Touch(id,p,UnityEngine.InputSystem.TouchPhase.Ended);
    private IEnumerator Click(string name){var b=c.Controls.Root.Q<Button>(name);Check(b.resolvedStyle.display!=DisplayStyle.None,"visible "+name);var p=ScreenPoint(b.worldBound.center);Touch(9,p,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();End(9,p);yield return Frames();}
    private IEnumerator Capture(string name){string folder=Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");if(string.IsNullOrEmpty(folder))yield break;Directory.CreateDirectory(folder);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(folder,name));yield return new WaitForSeconds(.2f);}
    private void Check(bool condition,string label){if(!condition){Debug.LogError("MOBILE_POLISH_FAILED "+label);Application.Quit(2);throw new Exception(label);}checks++;Debug.Log("MOBILE_POLISH_CHECK "+label);}
}
#endif
