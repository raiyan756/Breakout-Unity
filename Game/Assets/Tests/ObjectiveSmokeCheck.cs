#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public sealed class ObjectiveSmokeCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-objective-smoke-test") >= 0)
        {
            var runner = new GameObject("Objective Smoke Check");
            DontDestroyOnLoad(runner);
            runner.AddComponent<ObjectiveSmokeCheck>();
        }
    }

    private IEnumerator Start()
    {
        yield return null;
        var objective = FindAnyObjectByType<DhakaDeliveryObjective>();
        var player = objective.player;
        var keyboard = InputSystem.AddDevice<Keyboard>();
        player.SetPaused(false);
        yield return new WaitForSeconds(0.2f);
        Require(!objective.CanSubmit && !objective.TrySubmit(), "remote submission rejected");
        Require(objective.ElapsedSeconds > 0, "journey timer advances");
        player.SetPaused(true);
        float elapsed = objective.ElapsedSeconds;
        yield return new WaitForSeconds(0.2f);
        Require(Mathf.Abs(objective.ElapsedSeconds - elapsed) < 0.001f, "pause freezes journey timer");

        var controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = new Vector3(0, 1.05f, 3.9f);
        controller.enabled = true;
        Physics.SyncTransforms();
        Require(!objective.TrySubmit(), "paused submission rejected");
        player.SetPaused(false);
        yield return new WaitForSeconds(0.3f);
        Require(objective.CanSubmit, "entrance proximity enables interaction");
        Require(GameObject.Find("Submit Documents").activeInHierarchy, "touch submit button visible");

        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        Require(objective.IsComplete && player.ControlsLocked, "keyboard interaction completes delivery");
        Require(!objective.TrySubmit(), "repeat submission rejected");
        float finishedTime = objective.ElapsedSeconds;
        Vector3 finishedPosition = player.transform.position;
        player.SetPaused(false);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W, Key.Escape));
        yield return new WaitForSeconds(0.3f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        Require(player.IsPaused && Vector3.Distance(player.transform.position, finishedPosition) < 0.01f,
            "completion cannot be bypassed with resume or escape");
        Require(Mathf.Abs(objective.ElapsedSeconds - finishedTime) < 0.001f, "completion freezes journey time");
        Require(GameObject.Find("Delivery Complete").activeInHierarchy, "completion panel visible");
        yield return Capture("Delivery Complete.png");

        GameObject.Find("Restart").GetComponent<Button>().onClick.Invoke();
        yield return null;
        yield return null;
        objective = FindAnyObjectByType<DhakaDeliveryObjective>();
        player = objective.player;
        Require(!objective.IsComplete && !player.ControlsLocked, "restart clears objective and movement lock");
        Require(!objective.CanSubmit && objective.Distance > 5, "restart restores starting location");
        Require(objective.ElapsedSeconds < 1, "restart resets journey timer");
        player.SetPaused(false);
        yield return new WaitForSeconds(0.4f);
        yield return Capture("Objective Preview.png");

        controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = new Vector3(0, 1.05f, 3.9f);
        controller.enabled = true;
        yield return null;
        yield return null;
        GameObject.Find("Submit Documents").GetComponent<Button>().onClick.Invoke();
        Require(objective.IsComplete, "touch button submits after restart");
        Debug.Log("DHAKA_OBJECTIVE_SMOKE_PASSED");
        InputSystem.RemoveDevice(keyboard);
        Application.Quit(0);
    }

    private static IEnumerator Capture(string name)
    {
        string folder = Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");
        if (!string.IsNullOrEmpty(folder))
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name));
            yield return new WaitForSeconds(0.5f);
        }
    }

    private static void Require(bool condition, string label)
    {
        if (!condition)
        {
            Debug.LogError("DHAKA_OBJECTIVE_SMOKE_FAILED: " + label);
            Application.Quit(1);
            throw new Exception(label);
        }
        Debug.Log("Objective check passed: " + label);
    }
}
#endif
