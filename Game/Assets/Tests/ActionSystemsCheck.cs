#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class ActionSystemsCheck : MonoBehaviour
{
    private EscapeMission game;private Mouse mouse;private int checks;private static bool running;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if(!running&&Array.IndexOf(Environment.GetCommandLineArgs(),"-integrated-systems-check")>=0)
        {running=true;var go=new GameObject("Action systems verification");DontDestroyOnLoad(go);go.AddComponent<ActionSystemsCheck>();}
    }
    private IEnumerator Start()
    {
        Application.runInBackground=true;
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        yield return new WaitForSeconds(1);game=FindAnyObjectByType<EscapeMission>();game.Automated=true;game.bridge.city.NewRun();game.bridge.Accept();game.bridge.Enter();
        foreach(var device in InputSystem.devices)if(device is Mouse)InputSystem.DisableDevice(device);
        mouse=InputSystem.AddDevice<Mouse>();
        yield return Click("primary");Check(game.Started,"start button starts mission");
        // Isolated interaction checks use fixture placement; the separate mission test walks the whole route.
        game.Teleport(game.AllyPoint+Vector3.up*1.05f);game.Interact();Check(game.AllyTask&&!game.HasGun,"ally offers a task, no free starting gun");
        game.Teleport(game.ParcelPoint+Vector3.up*1.05f);game.Interact();Check(game.MedicalParcel,"medical parcel collected");
        game.Teleport(game.AllyPoint+Vector3.up*1.05f);game.Interact();Check(!game.HasGun&&game.NearestLoot()!=null,"ally places earned weapon in world");
        game.Interact();Check(game.HasGun,"ally weapon explicitly picked up");
        game.Magazine=0;game.Reserve=0;game.Reload();game.Shoot(game.player.transform.position+Vector3.forward*10);Check(game.Magazine==0&&game.ReloadRemaining==0,"no unlimited ground ammunition");
        game.player.health=20;game.Drop(game.player.transform.position,EscapeLootKind.Health);game.Interact();Check(game.player.health==65,"health pickup restores bounded health");
        yield return Click("pause");float clock=game.Elapsed;Vector3 position=game.enemies[0].transform.position;yield return new WaitForSeconds(.4f);
        Debug.Log("PAUSE_DIAGNOSTIC paused="+game.Paused+" clockDelta="+(game.Elapsed-clock)+" enemyDelta="+(game.enemies[0].transform.position-position).magnitude+" stage="+game.Stage);
        Check(game.Paused&&game.Elapsed==clock&&game.enemies[0].transform.position==position,"pause button stops timer and AI");
        bool wasOn=game.fx.MusicOn;yield return Click("music");Check(game.fx.MusicOn!=wasOn,"music control toggles");yield return Click("primary");
        yield return Click("help");Check(game.Help,"help button opens instructions");yield return Click("primary");Check(!game.Help&&!game.Paused,"help closes back into game");
        foreach(var actor in game.enemies)if(actor.Alive)actor.Damage(999,Vector3.zero);
        game.Teleport(game.GatePoint+Vector3.up*1.05f);game.Interact();yield return new WaitForSeconds(3.2f);Check(game.Stage==EscapeStage.Board&&EscapeMission.Checkpoint==1,"terminal unlock establishes ground checkpoint");
        game.DamagePlayer(999);Check(game.Stage==EscapeStage.Lost,"lethal damage opens failure report");yield return null;yield return Click("primary");
        yield return new WaitForSeconds(1);game=FindAnyObjectByType<EscapeMission>();game.Automated=true;
        Check(game.Stage==EscapeStage.Board&&game.HasGun&&game.player.health==100,"retry restores armed ground checkpoint");
        yield return Click("primary");game.Teleport(game.PlanePoint+Vector3.up*1.05f);game.Interact();yield return new WaitForSeconds(5.5f);
        Check(game.Flying&&EscapeMission.Checkpoint==2,"boarding switches to flight checkpoint");
        game.air.Damage(999);Check(game.Stage==EscapeStage.Lost,"aircraft damage can fail mission");yield return null;yield return Click("primary");
        yield return new WaitForSeconds(1);game=FindAnyObjectByType<EscapeMission>();game.Automated=true;yield return Click("primary");yield return new WaitForSeconds(.4f);
        Check(game.Stage==EscapeStage.Dogfight&&game.air.Health==220,"air retry restores fighter and enemy wave");
        Debug.Log("DHAKA_INTEGRATED_SYSTEMS_PASSED count="+checks);Application.Quit(0);
    }
    private IEnumerator Click(string name)
    {
        yield return new WaitForSeconds(.2f);
        var b=game.hud.Root.Q<Button>(name);Check(b!=null&&b.resolvedStyle.display!=DisplayStyle.None,"visible button "+name);
        Vector2 center=b.worldBound.center;float scale=Screen.width/game.hud.Root.worldBound.width;
        Check(!float.IsNaN(center.x)&&!float.IsInfinity(scale),"button layout resolved "+name);
        var point=new Vector2(center.x*scale,Screen.height-center.y*scale);
        InputSystem.QueueStateEvent(mouse,new MouseState{position=point});yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=point}.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));yield return null;yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=point});yield return new WaitForSeconds(.1f);
    }
    private void Check(bool value,string label)
    {if(!value){Debug.LogError("DHAKA_ACTION_SYSTEM_FAILED "+label);Application.Quit(2);throw new Exception(label);}checks++;Debug.Log("ACTION_SYSTEM "+label);}
}
#endif
