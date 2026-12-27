# Phase 4 · Replay notes

[View selected frames](Review.html) · [Read the findings](../../GAME_QA_REPORT.md)

## Evidence

- [live](runs/live.txt) used LiveTour.cs.txt, a new save, the normal unlock order and a fixed simulation step of 1/30 s. Unity rendered with Direct3D 11 in a separate Windows development player. Each mission starts through StartNumber. Losses use the ordinary checkpoint restart. The driver looks up route state and visible targets. It sends movement, aiming, actions, sprint, dodge, fire, reload and flight commands through TestCommand. It calls the existing ammo refill action when available. No direct damage, position or victory overrides were used for the sequential run.
- Additional desktop runs used real frame deltas with a 30 FPS target. Several players ran concurrently. They test gameplay timing only. Rendering, image readback and scheduling affect timing. No device performance can be inferred.
- Tour.cs.txt drives [the first M1 attempt](runs/pace1.txt), [M2](runs/edge.txt), [M4–6](runs/pace4.txt), [M7–9](runs/pace7.txt) and [the first M10 attempt](runs/pace10.txt). Alternate.cs.txt adds a moving defense route in [M1](runs/retry1.txt), runs [M3](runs/retry3.txt), adjusts [M10](runs/retry10.txt) and has a dedicated 180-update [container contact test](runs/wall.txt). Resume.cs.txt uses [the saved hangar checkpoint](runs/resume10.txt) with a wider search. Tests starting later than M1 can set prerequisites in their own fresh save. Only the sequential run evaluates the unlock chain.
- Captain, Warden, Hunter, Conductor, Road King, Sentinel, Voss and the flight each ran with ordinary game damage. Static captures sample movement, including the bridge, jumps, moving train, companion and approach. They cannot certify smooth frame delivery or human control comfort.
- Files under runs contain selected telemetry lines. PHOTO entries index the captured frames. The viewer includes a curated subset. All displayed captures come directly from Camera.Render at 1024 × 480, before the HUD. Timing may differ from LateUpdate by one frame. Log timestamps are relative to the mission, including retries within each run.

## Reading the log

STOP flags movement demand above 0.58 with horizontal travel under 0.008 per update for at least 0.88 s. Scripted pauses also trigger this flag. BLOCK means the driver reached its time limit. PAN reports selected angular changes over 4° and SHIFT reports travel over 2.5 units. The camera comparison skips first and checkpoint frames. The ray test checks the first hit between the player's aim point and camera. It cannot see every decorative mesh.

The on-foot test uses an inset capsule and ComputePenetration, ignoring triggers, actors, very low surfaces and steeply vertical separation. The lateral threshold is 0.095 units. Every third update a sphere around each live enemy controller checks for at least 0.1 units of lateral penetration. A separate M9 test checked the companion's torso center every third frame against solid colliders. No FOLLOW event was recorded. Vehicle hulls and visible clothing are outside these measurements.

## Replaying in an isolated copy

1. Copy the Unity project to a test workspace. Use the Adventure scene and a Windows development build with the existing MobileControlCheck test code. Use Unity 6000.6.11f1. The source snapshots are alternatives. Copy just one as Tour.cs beside MobileControlCheck.cs in that copy.
2. In the copied test class before the ten-only branch, dispatch the play-tour argument with `if (Array.IndexOf(Environment.GetCommandLineArgs(), "-play-tour") >= 0) { yield return Tour(); yield break; }`. Keep the existing automated initialization.
3. In the copied DhakaSaveStore redirect SavePath to `Path.Combine(Environment.GetEnvironmentVariable("PHASE_DIR"), "test-save.json")` for the entire process, including startup. Set PHASE_DIR to an empty absolute directory without spaces. Retain that directory for evidence. The dedicated wall probe requires a path ending in wall. For Resume use a copy of the test save earned at the hangar checkpoint.
4. Launch the test executable with `-batchmode -force-d3d11 -screen-fullscreen 0 -screen-width 1024 -screen-height 480 -mobile-control-check -play-tour -from=1 -until=10 -hz=30 -logFile tour.log`. For real-time runs use 640 × 300 for the player window and select the relevant mission range. The rendered captures retain their own size.
5. Check RESULT and FINISH plus the saved campaign flags. Timings, damage and crowd patterns can change between attempts. Keep all instrumentation outside release builds.
