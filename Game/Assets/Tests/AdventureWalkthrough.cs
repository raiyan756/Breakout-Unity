#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed class AdventureWalkthrough : MonoBehaviour
{
    private DhakaAdventure game;
    private Gamepad pad;
    private float totalFrameTime;
    private int frames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-adventure-walkthrough") >= 0)
            new GameObject("End to end walkthrough").AddComponent<AdventureWalkthrough>();
    }

    private void Update() { totalFrameTime += Time.unscaledDeltaTime; frames++; }

    private IEnumerator Start()
    {
        yield return null;
        game = FindAnyObjectByType<DhakaAdventure>();
        pad = InputSystem.AddDevice<Gamepad>();
        game.NewRun();
        game.State.seed = 6;
        yield return WalkTo(new Vector3(-8, 1, -39));
        yield return WalkTo(new Vector3(-8, 1, -12));
        yield return WalkTo(new Vector3(8, 1, -12));
        yield return WalkTo(new Vector3(8, 1, 3));
        game.Interact();
        Require(game.HasDialog && game.Nearby.id == "stamp", "walked to stamp desk");
        game.Choose(0);
        Require(game.State.stamped, "purchased stamp through normal interaction");
        yield return WalkTo(new Vector3(8, 1, 45));
        game.Interact();
        Require(game.HasDialog && game.Nearby.id == "office", "walked to office");
        game.Choose(0);
        Require(game.IsFinished && game.State.ending == "Dhaka, handled.", "complete playable route");
        string folder = Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");
        if (!string.IsNullOrEmpty(folder))
        {
            yield return new WaitForSeconds(0.2f);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "Dhaka End Report.png"));
            yield return new WaitForSeconds(0.5f);
        }
        Debug.Log("DHAKA_WALKTHROUGH_PASSED average FPS " + (frames / totalFrameTime).ToString("F1"));
        InputSystem.RemoveDevice(pad);
        Application.Quit(0);
    }

    private IEnumerator WalkTo(Vector3 destination)
    {
        float timeout = Time.realtimeSinceStartup + 55;
        while (Vector2.Distance(new Vector2(game.player.transform.position.x, game.player.transform.position.z),
                   new Vector2(destination.x, destination.z)) > 0.45f)
        {
            Require(Time.realtimeSinceStartup < timeout, "walk path remains traversable");
            if (game.HasDialog)
            {
                InputSystem.QueueStateEvent(pad, new GamepadState());
                // Keep moving in the rain to exercise its live effect.
                game.Choose(game.DialogTitle == "The sky opens" ? 1 : 0);
                yield return null;
                continue;
            }
            Vector3 world = destination - game.player.transform.position;
            world.y = 0; world.Normalize();
            Vector3 forward = Vector3.ProjectOnPlane(game.player.view.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(game.player.view.right, Vector3.up).normalized;
            var state = new GamepadState { leftStick = new Vector2(Vector3.Dot(world, right), Vector3.Dot(world, forward)) };
            InputSystem.QueueStateEvent(pad, state);
            yield return null;
        }
        InputSystem.QueueStateEvent(pad, new GamepadState());
        yield return null;
        yield return null;
    }

    private static void Require(bool condition, string label)
    {
        if (condition) return;
        Debug.LogError("DHAKA_WALKTHROUGH_FAILED: " + label);
        Application.Quit(1);
        throw new Exception(label);
    }
}
#endif
