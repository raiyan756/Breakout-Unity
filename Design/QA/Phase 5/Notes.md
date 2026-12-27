# Breakout · Phase 5

14 December 2026 · [Screenshot viewer](Review.html) · [Test results](Checks.txt) · [Art and prompts](Art.md)

Before the changes, 638 files were copied and verified by SHA-256 in `Builds/Checkpoints/before-phase5-20261214-142836`. The release packages and the player's campaign save were kept separate from testing.

## Gameplay

| Area | Change | Desktop evidence |
| --- | --- | --- |
| M1 | Shutter retracts into the ground. Gate piers affect camera pitch. The arch crown activates the player silhouette independently. | Peak rotation per fixed 33 ms update fell from 8.81° to 2.80°. The final silhouette adjustment was checked in an extra M1 run. |
| M2 | Look ahead near cargo. Dodge can move nearby regular guards sideways via their controllers. The extraction pad has beacons and chevrons. | Peak rotation fell from 6.98° to 2.80°. The camera ray reported 0 s blocked on this route. A physical phone test is still needed for crowd escape. |
| M3–5 | Darker shoals, stronger warning bands on the jungle log and backing under the mountain jump stripes. | Boat, bridge, climb, cable and avalanche completed. |
| M6 | Ease the train pullback and suppress actions while the transition owns input. | Peak travel fell from 4.08 to 1.38 units per update. No pickup prompt during release. |
| M7–9 | Higher contrast direction signs, valve and pump guides, colored landing edges. | Truck run, flooded wing, rooftops and evacuation completed. |
| M10 | Contact diamonds and a heading-relative radar, including the final ground search. | 13 formations, 30 missile launches and landing at Haven. The route covered 6,001 m. |

## Interface

- The 720-unit landscape layout uses a 184-unit stick with a 76-unit bottom gap. Fire is 142, contextual action 102, reload and dodge 90 each, and melee 76. The action button changes with the current task. Empty reserve and timed reload states are separate.
- The campaign map reads all ten mission records. Tap a node for the location, difficulty, challenge, best score and replay state. Drag after zooming. FIT restores the whole route. Closing the map restores the previous pause state.
- Home, settings, character preview, radio, pause, retry and completion screens use the same color system. The Hero panel renders the animated player prefab only while open. The full-screen menu uses illustrated artwork. Stars and scores use the existing rewards system.
- The campaign map replaces the previous route diagrams. In play, the radar and objective pointer provide local guidance. A radar marker shows direction and proximity. It does not describe a collision-free walking path.

## Checks and limits

The Windows development player used an isolated Unity project, Direct3D 11, test saves and a test-only input driver. The sequential campaign ran with live damage and a fixed 30 Hz simulation. M1 and M2 required one retry each. All ten finished. No deep lateral scenery intersection was flagged in 19,396 eligible player samples. Short occlusion is still possible. The follow-up M1 ray test recorded 0.07 s.

- 348 chapter and camera checks, 22 simulated traversals and 40 controls and gameplay checks passed.
- Synthetic touchscreen events tested steering while holding fire, cancellation, menu navigation, locked selection, map pinch and pan, closing the map from pause and ammo refill. Screens include 1280 × 720, 1600 × 720 and 960 × 720 examples. Result and preview screens use staged data.
- Desktop checks do not measure real touchscreen comfort, physical cutouts, sustained mobile frame times, battery or device shader support. Keep those for Phase 6. The development watermark in previews belongs to the Windows test player. No APK, AAB or iOS build was generated for this phase.
