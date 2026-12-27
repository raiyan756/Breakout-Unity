# Breakout · Islands rollout

Windows verification · 14 December 2026

[Campaign review](Islands%20Release/Review.html) · [Run log](Islands%20Release/Run.txt) · [Fifteen findings](Islands%20Release/Cases.txt) · [Test notes](Islands%20Release/Checks.txt) · [Art sources](Islands%20Release/Credits.md)

CP01–CP37 have been implemented. A checked mission means the Windows player reached victory and a separate graphics pass rendered that mission. The acceptance column describes the target. See the logs for the exact scenarios exercised. Device checks and human playtesting remain open.

The final empty-save run reached all twenty wins, passed 115 assertions and read back 52 stars. Simulated time was 44m 08s. The seven losses were in M1 (1), M2 (2) and M3 (4). The M3 pier merits a human difficulty check before release. No scripted run was blocked in the final suite. The pilot knows the objectives, so this result cannot establish how easy the game is for a new player.

## CP00 · Recovery point

- [x] Confirm the production Game tree matches commit `7a85b7b03e1a252a67f4e2367ebe16a94b121e32`. Local tag `checkpoint/pre-islands-rollout-7a85b7b` points to it.
- [x] Preserve the tracked Unity game and the separate Islands prototype as two source ZIPs. Read all 521 game files and 567 prototype files, check the scene, project version and package manifest, and record SHA-256 hashes. Backup stored separately.
- [x] Match the fifteen reports to the [original visual review](Chapter%202/Visual%20review/Review.html) and locate the [existing fixtures](Chapter%202/Checklist.md). Previous test results are historical.
- [x] Keep the earlier visual comparison (kept separately) as a reference. QA saves are separate. Recover by extracting the checkpoint ZIP into a new directory. No matched before-and-after device timing was collected.

## CP01 · First launch and discovery

- [x] Fresh save opens BREAKOUT with Play, Mission Map, Hero and Settings. Use The Last Escape for the first region. Remove numbered chapter labels, mission totals, ten-segment progress, star denominators, second-map tabs, future pins and locked-region teasers. Keep current objectives and earned stars readable. Hide undiscovered routes on the first map and reveal each next stop after a win.
- [x] Fresh-save and map tests checked visible labels on Home, Hero and Map, hidden pins, stale selection and the next reveal. Screenshots also cover gameplay and the ending. A complete screen-reader and startup-frame audit remains open.
- [x] After M10, reveal The Hidden War with a short unlock animation and Open Map. Allow replay of both regions using their names. After M20, offer replay and a story teaser without announcing a mission total. Check fresh, partial, M10 complete, M20 complete and upgraded saves. Keep existing progress intact.

## CP02 · Shared 3D work

- [x] Port the visual components selectively. Exclude preview shortcuts, forced unlocks, test capture hooks, sample menu, preview save path and project identity. Preserve production mobile controls and the release build process.
- [x] Checked the shared visual work in gameplay captures, animation, touch and camera tests. Physical device memory, sustained frame times and thermal testing remain open.

## CP03–CP22 · Art rollout in mission order

Each mission was exercised individually during rollout. The final Windows campaign used sequential unlocks. The separate screenshot gallery covers one representative checkpoint per mission with and without the HUD plus selected foreground tests. Other sections were sampled in the restore suite.

| Done | CP | Mission | Art focus and specific check |
|---|---|---|---|
| [x] | 03 | M01 Breakout | Market paving, shopfronts, awnings and outfit. Check barrier, alley and Captain visibility. |
| [x] | 04 | M02 Operation Lifeline | Docks, water, containers and crane. Keep ladder and Warden readable. |
| [x] | 05 | M03 River of Fury | Pier, pilot, wake, riverside houses and rocks. Check spacing of rival boats around the shoals and clear lanes. |
| [x] | 06 | M04 The Lost Jungle | Layered plants, ground, animals and rope bridge. Check tracks, mud, winch and overhead log. |
| [x] | 07 | M05 Edge of Death | Snow, cliff edges and cable. Keep ledges and avalanche cues distinct. |
| [x] | 08 | M06 Midnight Express | Carriages, rails and passing landscape. Confirm roof gaps and balance cues. |
| [x] | 09 | M07 Dust Storm | Convoy vehicles, terrain and dust layers. Check steering visibility during the storm. |
| [x] | 10 | M08 Underground Zero | Flooded lab, reflections and utility lighting. Keep pumps and exits visible. |
| [x] | 11 | M09 City Under Siege | Tower, skyline and rooftops. Check evacuation and boss sightlines. |
| [x] | 12 | M10 Wings of Freedom | Runway, aircraft and sky. Check target markers, landing and region reveal. Run first campaign suite. |
| [x] | 13 | M11 Airport Under Siege | Terminal, luggage and service vehicles. Check all four sections and rescue markers. |
| [x] | 14 | M12 Frozen Frontier | Snow, cabins and icy surfaces. Check heater visibility and sled route. |
| [x] | 15 | M13 Prison Break | Cells, gates, panels and light cones. Check alarm readability. |
| [x] | 16 | M14 Highway Havoc | Bike, traffic and ramps. Check approach distance and speed display. |
| [x] | 17 | M15 Into the Deep | Wreck, seabed and underwater light. Check depth and scan cues. |
| [x] | 18 | M16 The Dead City | Ruins, survivors and train platform. Check both companions against crowds. |
| [x] | 19 | M17 Sky Hunters | Rooftops, helipads, aircraft and wind. Check altitude and building outlines. |
| [x] | 20 | M18 Temple of Shadows | Stonework, rope and shrine lighting. Check swing, chase and dive views. |
| [x] | 21 | M19 Volcanic Island | Basalt, lava and gondola. Check safe surfaces under motion. |
| [x] | 22 | M20 The Final Reckoning | Strait, fortress, core and extraction. Check all six sections and ending. |

## CP23–CP37 · Resolve all fifteen findings after the art pass

The implementation followed the priority order below. Focused fixtures passed 85 assertions in Windows. [Focused cases](Islands%20Release/Cases.txt) describes the sampled inputs and outcomes. The original review is the before reference.

| Done | CP | Original ID | Mission | Acceptance check |
|---|---|---|---|---|
| [x] | 23 | 01 | M11 | Attempt every one-way jump before the required task. Point to the missing objective and allow crossing immediately after completion. Check retry. |
| [x] | 24 | 03 | M12 | Approach both cabins from all sides and diagonally. Slide along walls without entering them and reach the heater. |
| [x] | 25 | 06 | M15 | Swim around the hull at multiple depths. Remain outside solid parts, keep the diver visible and reach the recorder. Retest shared dive controls. |
| [x] | 26 | 07 | M16 | Both rescued crew keep moving during the platform timer and reach the train after a retry. |
| [x] | 27 | 08 | M17 | Approach all three rooftops too low. Stop clear of walls, retain room to climb, show the required height and land normally. |
| [x] | 28 | 14 | M20 | Try skipping coolant and the core step at both gaps. Show the missing step and open each crossing at the right state, including after reload. |
| [x] | 29 | 04 | M13 | Trigger the alarm with free and saturated enemy slots. Prioritize the response over distant patrols while respecting the active cap. |
| [x] | 30 | 05 | M14 | At low speed show Speed Up. Show Jump only when both position and speed permit a jump. Brake across the threshold and retry. |
| [x] | 31 | 10 | M18 | Fade only the obstructing foreground arch while it masks the diver. Restore it after passing. Keep camera height and collision stable. |
| [x] | 32 | 11 | M18 | Confirm the boulder, rope and lead counter continue throughout a swing, including a retry. |
| [x] | 33 | 13 | M19 | After victory, cool or retract inactive lava in sync with damage. Verify both flows before and after the boss falls. |
| [x] | 34 | 02 | M11 | Distinguish the rescue truck by silhouette, markings and color. Verify identification at gameplay scale without relying on color alone. |
| [x] | 35 | 09 | M17 | Give rivals independent, bounded altitude changes. Avoid exact mirroring. Recheck underwater rivals and the M20 finale for shared behavior. |
| [x] | 36 | 12 | M19 | Show cracks, edge retreat and sinking before loss of support. Align the animation with real fall timing. |
| [x] | 37 | 15 | M20 | Introduce Raven during the moving chase, leave a fair reaction window and preserve the helipad for extraction. Check normal play and checkpoint retry. |

## CP38 · Integrated verification

- [x] The first campaign suite passed 355 checks and simulated mobile controls passed 47. Sprint taps, hold, cancellation, pickup and stable zoom during simultaneous input were exercised. The control fixture allows UI Toolkit to finish its first layout before reading bounds.
- [x] The full run passed the M10 gate and reached M20. Separate fixtures passed map and discovery checks, 42 later section loads, a vehicle retry, a saved ending and returning to M1.
- [x] Replayed all fifteen focused cases. Fixed additional traffic recovery in M1 and separate vehicle slots in M3 and M7. The final run recorded zero proximity conflicts in both pursuits. M1 and M2 still have geometry between the camera and avatar in some frames. The foreground cutaway was inspected in separate renders.
- [ ] Check background and resume on real phones, accessible labels, extreme zoom and varied screen cutouts.
- [ ] Compare frame times and memory during repeated retries on matching hardware. Report Windows results separately from Android. Package and test on Android in the later mobile pass, including cutouts, heat and release UI. No device or zero-bug claim without evidence.
