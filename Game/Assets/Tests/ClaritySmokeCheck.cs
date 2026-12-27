#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class ClaritySmokeCheck : MonoBehaviour
{
    private DhakaAdventure game;
    private DhakaAdventureHud hud;
    private Mouse mouse;
    private Keyboard keyboard;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-clarity-smoke-test") >= 0)
            new GameObject("Clarity UI check").AddComponent<ClaritySmokeCheck>();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(.5f);
        game = FindAnyObjectByType<DhakaAdventure>();
        hud = game.GetComponent<DhakaAdventureHud>();
        mouse = InputSystem.AddDevice<Mouse>();
        keyboard = InputSystem.AddDevice<Keyboard>();
        Check(hud.Root.Q<Button>("choice-0").text.Contains("নতুন"), "Bangla start button");
        yield return Click("choice-0");
        Check(game.DialogTitle == "চলুন, প্রথম কাজটি করি", "start button opens step-by-step guide");
        yield return Capture("Bangla Guide.png");
        yield return Click("choice-0");
        Check(!game.HasDialog && game.CanMove, "guide completion enables movement");
        Check(hud.Root.Q<VisualElement>("mobile-controls").resolvedStyle.display == DisplayStyle.None, "desktop hides mobile joystick");
        Vector3 initial = game.player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
        yield return new WaitForSeconds(.4f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        Check(Vector3.Distance(initial, game.player.transform.position) > .5f, "keyboard movement after UI onboarding");
        yield return new WaitForSeconds(.3f);
        Check(GameObject.Find("Blue route").GetComponent<LineRenderer>().positionCount >= 4, "visible route guidance");

        var atmosphere = game.GetComponent<DhakaAtmosphere>();
        bool playing = false;
        foreach (var source in game.GetComponents<AudioSource>())
            if (source.clip == atmosphere.backgroundMusic && source.isPlaying && source.loop) playing = true;
        Check(playing && atmosphere.backgroundMusic.length > 55, "background music loop is playing");
        yield return Click("pause");
        Check(game.player.IsPaused, "pause button");
        yield return Click("music");
        Check(!atmosphere.MusicEnabled, "music toggle off");
        yield return Click("music");
        Check(atmosphere.MusicEnabled, "music toggle on");
        yield return Click("resume");
        Check(!game.player.IsPaused, "resume button");
        yield return Click("help");
        Check(game.HasDialog && game.DialogTitle == "এখন কী করবেন?", "contextual help");
        yield return Click("choice-0");
        yield return Click("map");
        Check(game.MapOpen, "phone button");
        yield return Click("close-map");
        Check(!game.MapOpen, "close phone button");
        yield return Capture("Bangla Street.png");
        Debug.Log("DHAKA_CLARITY_CHECKS_PASSED");
        InputSystem.RemoveDevice(mouse);
        InputSystem.RemoveDevice(keyboard);
        Application.Quit(0);
    }

    private IEnumerator Click(string name)
    {
        yield return new WaitForSeconds(.15f);
        var button = hud.Root.Q<Button>(name);
        Check(button != null && button.resolvedStyle.display != DisplayStyle.None, "button visible " + name);
        Rect bounds = button.worldBound;
        float scale = Screen.width / hud.Root.worldBound.width;
        Vector2 position = new Vector2(bounds.center.x * scale, Screen.height - bounds.center.y * scale);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return new WaitForSeconds(.2f);
    }

    private static IEnumerator Capture(string file)
    {
        string output = Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");
        if (string.IsNullOrEmpty(output)) yield break;
        yield return new WaitForSeconds(.2f);
        ScreenCapture.CaptureScreenshot(Path.Combine(output, file));
        yield return new WaitForSeconds(.4f);
    }

    private static void Check(bool condition, string label)
    {
        if (!condition)
        {
            Debug.LogError("DHAKA_CLARITY_FAILED: " + label);
            Application.Quit(1);
            throw new Exception(label);
        }
        Debug.Log("Clarity check passed: " + label);
    }
}
#endif

