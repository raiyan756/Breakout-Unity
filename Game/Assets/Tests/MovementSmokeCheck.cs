#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed class MovementSmokeCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-movement-smoke-test") >= 0)
            new GameObject("Movement Smoke Check").AddComponent<MovementSmokeCheck>();
    }

    private IEnumerator Start()
    {
        yield return null;
        var player = FindAnyObjectByType<DhakaMovement>();
        var follow = Camera.main.GetComponent<DhakaFollowCamera>();
        var keyboard = InputSystem.AddDevice<Keyboard>();
        player.SetPaused(false);
        yield return new WaitForSeconds(0.3f);

        Vector3 start = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
        yield return new WaitForSeconds(0.6f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        float walkDistance = Vector3.Distance(start, player.transform.position);
        Require(walkDistance > 1.2f && walkDistance < 3.2f, "keyboard walking");

        start = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W, Key.LeftShift));
        yield return new WaitForSeconds(0.6f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        Require(Vector3.Distance(start, player.transform.position) > walkDistance * 1.2f, "running");

        player.SetPaused(true);
        start = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
        yield return new WaitForSeconds(0.3f);
        Require(Vector3.Distance(start, player.transform.position) < 0.01f, "pause freezes movement");
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        player.SetPaused(false);
        yield return null;

        var joystick = FindAnyObjectByType<DhakaJoystick>();
        var run = FindAnyObjectByType<DhakaRunButton>();
        var rect = (RectTransform)joystick.transform;
        Vector2 center = RectTransformUtility.WorldToScreenPoint(null, rect.position);
        var touch = new PointerEventData(EventSystem.current) { pointerId = 42, position = center + Vector2.right * 55 };
        joystick.OnPointerDown(touch);
        run.OnPointerDown(new PointerEventData(EventSystem.current) { pointerId = 43 });
        Require(player.TouchMove.x > 0.2f && player.TouchRun, "simultaneous joystick and run");
        start = player.transform.position;
        yield return new WaitForSeconds(0.3f);
        Require(Vector3.Distance(start, player.transform.position) > 0.3f, "touch movement");
        joystick.OnPointerUp(new PointerEventData(EventSystem.current) { pointerId = 99 });
        Require(player.TouchMove.x > 0.2f, "unrelated pointer cannot release joystick");
        player.SetPaused(true);
        Require(player.TouchMove == Vector2.zero && !player.TouchRun, "pause cancels held touch");
        player.SetPaused(false);
        joystick.OnDrag(touch);
        Require(player.TouchMove == Vector2.zero, "stale touch does not resume movement");

        var controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = new Vector3(0, 1.05f, 3.5f);
        controller.enabled = true;
        Physics.SyncTransforms();
        // Convert the world direction toward the office into camera-relative input.
        Vector3 forward = Vector3.ProjectOnPlane(player.view.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(player.view.right, Vector3.up).normalized;
        player.TouchMove = new Vector2(Vector3.Dot(Vector3.forward, right), Vector3.Dot(Vector3.forward, forward));
        yield return new WaitForSeconds(1);
        player.TouchMove = Vector2.zero;
        Require(player.transform.position.z < 5.1f && player.transform.position.z > 4.2f, "office collision");
        yield return new WaitForSeconds(0.6f);
        Require(Vector3.Distance(Camera.main.transform.position, player.transform.position + follow.offset) < 0.15f, "camera follows player");

        controller.enabled = false;
        player.transform.position = new Vector3(0, 1.05f, -4);
        controller.enabled = true;
        yield return new WaitForSeconds(0.7f);
        string screenshot = Environment.GetEnvironmentVariable("DHAKA_TEST_SCREENSHOT");
        if (!string.IsNullOrEmpty(screenshot))
        {
            ScreenCapture.CaptureScreenshot(screenshot);
            yield return new WaitForSeconds(0.5f);
        }
        Debug.Log("DHAKA_MOVEMENT_SMOKE_PASSED");
        InputSystem.RemoveDevice(keyboard);
        Application.Quit(0);
    }

    private static void Require(bool condition, string test)
    {
        if (!condition)
        {
            Debug.LogError("DHAKA_MOVEMENT_SMOKE_FAILED: " + test);
            Application.Quit(1);
            throw new Exception(test);
        }
        Debug.Log("Movement check passed: " + test);
    }
}
#endif

