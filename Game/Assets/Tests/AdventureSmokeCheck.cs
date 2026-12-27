#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public sealed class AdventureSmokeCheck : MonoBehaviour
{
    private DhakaAdventure game;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-adventure-smoke-test") >= 0)
            new GameObject("Adventure checks").AddComponent<AdventureSmokeCheck>();
    }

    private IEnumerator Start()
    {
        yield return null;
        game = FindAnyObjectByType<DhakaAdventure>();
        Check(game != null && game.HasDialog, "welcome screen");
        game.NewRun();
        yield return null;
        Check(game.State.cash == 500 && game.State.documents, "new journey resources");
        yield return Visit("stamp");
        Check(game.HasDialog, "nearby interaction opens stamp desk");
        game.State.cash = 0;
        game.Choose(0);
        Check(!game.State.stamped, "insufficient cash cannot purchase stamp");
        yield return Visit("office");
        Check(!game.HasDialog && !game.IsFinished, "office rejects unstamped papers");
        yield return Visit("job");
        game.Choose(0);
        Check(game.State.parcel, "parcel accepted");
        yield return Visit("drop");
        game.Choose(0);
        Check(game.State.cash == 140 && game.State.jobs == 1 && !game.State.parcel, "parcel paid once");
        game.Interact();
        Check(!game.HasDialog && game.State.cash == 140, "repeat delivery cannot duplicate reward");
        yield return Visit("stamp");
        game.Choose(0);
        Check(game.State.stamped && game.State.cash == 20, "stamp costs and mission progression");
        game.State.stamina = 0;
        yield return Visit("tea");
        game.Choose(1);
        Check(game.State.stamina >= 60, "free rest allows recovery");
        game.State.battery = 0;
        game.ToggleMap();
        Check(!game.MapOpen, "empty phone cannot navigate");
        game.State.battery = 40;
        game.ToggleMap();
        yield return new WaitForSeconds(0.3f);
        Check(game.MapOpen && game.State.battery < 40, "map consumes battery");
        game.ToggleMap();
        game.Save(false);
        int cash = game.State.cash;
        game.State.cash = 999;
        game.ContinueRun();
        Check(game.State.cash == cash && game.State.stamped, "save restores resources and mission");
        game.player.SetPaused(true);
        float time = game.State.minutes;
        yield return new WaitForSeconds(0.2f);
        Check(Mathf.Abs(game.State.minutes - time) < 0.001f, "pause freezes clock");
        game.player.SetPaused(false);
        yield return Visit("office");
        game.Choose(0);
        Check(game.IsFinished && game.player.ControlsLocked, "successful ending locks movement");
        game.NewRun();
        Check(!game.IsFinished && !game.player.ControlsLocked && !game.State.stamped, "new day resets completed state");
        game.State.minutes = 1080;
        yield return null;
        yield return null;
        Check(game.IsFinished, "day cutoff ending");
        game.NewRun();
        game.State.seed = 6;
        yield return Visit("bus_terminal");
        game.Choose(0);
        Check(game.HasDialog && game.State.cash == 500, "bus quote before payment");
        game.Choose(0);
        Check(game.State.busTrips == 1 && game.State.cash == 440 && game.player.transform.position.z > -2,
            "bus commits fare and arrival together");
        game.Choose(0);
        yield return Visit("rickshaw_market");
        game.Choose(1);
        Check(game.State.cash == 440, "negotiation does not charge fare");
        game.Choose(0);
        Check(game.State.rickshawTrips == 1 && game.State.cash == 300 && game.player.transform.position.z > 30,
            "negotiated rickshaw journey");
        game.Choose(0);
        DhakaStreetEncounters.Open(game, game.Find("crowd"));
        yield return Capture("Encounter Choice.png");
        game.Choose(1);
        Check(!game.State.documents && game.State.resolved.Contains("crowd"), "risky crowd outcome and event history");
        yield return Visit("tea");
        game.Choose(0);
        Check(game.State.documents, "lost document recovery");
        DhakaStreetEncounters.Open(game, game.Find("rain"));
        game.Choose(1);
        Check(game.State.rainEndMinute > game.State.minutes, "rain has lasting consequence");
        game.Save(false);
        game.ContinueRun();
        Check(game.State.resolved.Contains("rain") && game.State.rainEndMinute > game.State.minutes, "weather and encounters survive save");
        DhakaStreetEncounters.Open(game, game.Find("rain"));
        Check(!game.HasDialog, "resolved event cannot repeat");
        game.NewRun();
        game.State.seed = 6;
        yield return Visit("bus_terminal");
        game.Choose(1);
        Check(game.player.transform.position.z < -20 && game.State.busTrips == 1, "wrong bus creates recoverable detour");
        game.Choose(0);
        game.NewRun();
        game.Save(false);
        game.State.cash = 400;
        game.Save(false);
        File.WriteAllText(DhakaSaveStore.SavePath, "{broken");
        Check(DhakaSaveStore.Read().cash == 500, "damaged save recovers previous backup");
        game.NewRun();
        game.State.minutes = 1030;
        game.State.stamped = true;
        yield return Visit("office");
        game.Choose(0);
        Check(game.State.ending == "Better late than never.", "late arrival ending");
        game.NewRun();
        yield return new WaitForSeconds(0.4f);
        yield return Capture("Adventure Street.png");
        game.ShowWelcome();
        yield return new WaitForSeconds(0.1f);
        yield return Capture("Adventure Welcome.png");
        Debug.Log("DHAKA_ADVENTURE_CORE_CHECKS_PASSED");
        Debug.Log("DHAKA_ADVENTURE_ENCOUNTER_CHECKS_PASSED");
        Application.Quit(0);
    }

    private IEnumerator Visit(string id)
    {
        game.CloseDialog();
        game.player.SetPaused(false);
        var place = game.Find(id);
        game.Warp(new Vector3(place.transform.position.x, 1.05f, place.transform.position.z));
        yield return null;
        yield return null;
        game.Interact();
    }

    private static IEnumerator Capture(string name)
    {
        string output = Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");
        if (!string.IsNullOrEmpty(output))
        {
            yield return new WaitForSeconds(0.2f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output, name));
            yield return new WaitForSeconds(0.4f);
        }
    }

    private static void Check(bool value, string label)
    {
        if (!value)
        {
            Debug.LogError("DHAKA_ADVENTURE_CHECK_FAILED: " + label);
            Application.Quit(1);
            throw new Exception(label);
        }
        Debug.Log("Adventure check passed: " + label);
    }
}
#endif



