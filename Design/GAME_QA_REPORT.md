# Breakout · Chapter 1 gameplay QA

**14 December 2026 · Phase 4 · Windows Direct3D 11**

[Open the frame viewer](<QA/Phase 4/Review.html>) · [Campaign telemetry](<QA/Phase 4/runs/live.txt>) · [Test method and replay notes](<QA/Phase 4/README.md>)

All ten missions reached **Won** in sequence from a clean test save. The run used scripted controls in the Unity player with live damage, deaths, retries, animation and physics. Mission 1 and mission 2 each took one retry. The ten rounded mission times sum to 16 min 11 s of game time. These times describe a driver that knows the route. They do not estimate a new player's time.

**Start with the market camera in Phase 5.** The shutter hides most of the player, and two open arches trigger a fast tilt. The train also offers a pickup while input is locked. No mandatory route remained blocked on the completed run. A phone release still needs human touch testing.

## Phase 5 follow-up

The findings below describe the original review. [See the fixes, new measurements and remaining device checks](<QA/Phase 5/Notes.md>) or [browse the updated screens](<QA/Phase 5/Review.html>).

## Findings for Phase 5

### 01 · High · Market and escape camera

- **Reproduce** by opening the side alley and sprinting past the raised shutter. At local x −12.2, z 40.2 the [solid panel fills the view](<QA/Phase 4/frames/01-009-angle.png>). The silhouette blends with a light stripe. The same 6.22° pitch change occurred at 9.2 s and 32.6 s after a retry. [The first of four real-time samples](<QA/Phase 4/frames/retry1-01-010-motion.png>) starts a sequence in the frame viewer.
- **Repeat** down the middle of the [courtyard](<QA/Phase 4/frames/01-029-angle.png>) and [exit](<QA/Phase 4/frames/01-034-angle.png>) arches. At z 77.5 and 121.5 pitch rose from 39° to 47.81° in a single 33 ms update. Camera travel reached 2.97 scene units. The paced pass reached 8.91° near the first arch.
- **Likely cause** — ChapterCamera.Obstructed checks scene colliders and BreakoutOccluder.BlocksView. The latter tests one enclosing box for all the arch pieces in BreakoutWorld.Arch. That box spans the opening. The camera searches in 8° steps up to 73°. The shutter is a separate moving solid.
- **Verify after repair** by walking, sprinting and reversing through both arches at each zoom limit. Keep the hero readable under the shutter and preserve solid scenery. Check that an unobstructed opening no longer produces a sharp rise and return.

### 02 · Medium · Docks camera and crowding

- **Reproduce** by passing the [red container](<QA/Phase 4/frames/02-033-angle.png>) towards the shutter control at x 2.5, z 152.4. At 83.6 s the corner covers part of the character and the camera rises 6.98° in one update. The paced replay also registered a 6.70° peak. Check the [keycard area](<QA/Phase 4/frames/02-022-angle.png>) on the way through.
- **Collision check** — An additional [front](<QA/Phase 4/frames/wall-02-006-edge.png>), [corner](<QA/Phase 4/frames/wall-02-010-edge.png>) and [rear](<QA/Phase 4/frames/wall-02-019-edge.png>) run pressed against the first blue container. Its front is at z 8. The radius 0.5 controller stopped at z 7.465 and came to rest near z 16.5 behind the box. [All 180 samples](<QA/Phase 4/runs/wall.txt>) stayed within tolerance. The earlier report of passing through a container remains unconfirmed on this route.
- **Separate risk** — In the paced run [several opponents surrounded the player](<QA/Phase 4/frames/edge-02-019-blocked.png>) at 39.9 and 43.4 s. A retry cleared the yard. Verify whether a player can turn or dodge out with touch controls before adjusting crowd spacing. Preserve the physical container and test the silhouette from both directions.

### 03 · Medium · Inactive pickup prompt and rapid train pullback

- Release both locks at the coupler with loot nearby. At 35.9 s the game reported **Rear cars released** and **PICK UP** together. [The paced replay](<QA/Phase 4/runs/pace4.txt>) reproduced it at 35.7 s. InlandJourney.Tick returns early during TrainFinishing. DhakaMissionOne.Context falls through to loot and DhakaMissionHud reads that result. This confirms the prompt value in code. The camera captures omit the UI.
- Suppress unusable actions during the lock, then verify that normal prompts resume on the engine. Check the HUD on a device.
- [Camera review](<QA/Phase 4/frames/06-007-blocked.png>) — the scripted pullback moved 4.08, 3.87, 3.29 and 2.63 units on consecutive updates. Braking peaked at 3.31. TrainLookAhead switches from +3.55 to −4.8 while framing widens. Review easing at the start of both shots. No persistent shake or train softlock was observed.

## Route results

Each mission title opens its frame strip. Times, losses and overlap samples come from the single sequential run. The final column distinguishes observed behavior from suggested art changes.

| Mission | Seconds | Deaths | On-foot samples | Observations |
| --- | ---: | ---: | ---: | --- |
| [01 Breakout](<QA/Phase 4/Review.html#m01>) | 84.1 | 1 | 2522 | Guard contact briefly stopped the player. Alley, courtyard, Captain and exit completed. See 01. |
| [02 Operation Lifeline](<QA/Phase 4/Review.html#m02>) | 92.2 | 1 | 2766 | Power, bridge, crane, rescue, Warden and escape cleared. The extraction area looks like a plain green rectangle. Give it a distinct evacuation landmark. See 02. |
| [03 River of Fury](<QA/Phase 4/Review.html#m03>) | 82.7 | 0 | 346 | Boarded, passed the shoals, took the left channel around the freighter and cleared the delta. White foam and pale rocks compete visually. |
| [04 The Lost Jungle](<QA/Phase 4/Review.html#m04>) | 72.6 | 0 | 2178 | The pause at 32.4 s coincided with lowering the bridge. Movement resumed and the bridge, flood and ridge cleared. Check log visibility in rain on a phone. |
| [05 Edge of Death](<QA/Phase 4/Review.html#m05>) | 45.8 | 0 | 1375 | Jump, rescue, cable and avalanche sections completed. Dark gaps are clear. Pale markings lose contrast on snow near the station. |
| [06 Midnight Express](<QA/Phase 4/Review.html#m06>) | 66.8 | 0 | 2005 | Passenger rescue, release and emergency stop completed. The two input pauses ended with their transitions. See 03. |
| [07 Dust Storm](<QA/Phase 4/Review.html#m07>) | 81.6 | 0 | 459 | Truck, slalom, storm and shelter completed. Sand and lamp colors are similar in the wide view. Test the signs at handset scale. |
| [08 Underground Zero](<QA/Phase 4/Review.html#m08>) | 86.8 | 0 | 2603 | Relays, swim, pump and Sentinel completed. The pump and cell pauses released normally. The blue console blends into the water. Give it a distinct shape. |
| [09 City Under Siege](<QA/Phase 4/Review.html#m09>) | 87.4 | 0 | 2622 | The rooftop pause at 26.1 s recurred near z 34. Movement resumed. The companion reached extraction. Check crowd escape and the blue-on-blue roof edge on mobile. |
| [10 Wings of Freedom](<QA/Phase 4/Review.html#m10>) | 270.6 | 0 | 2520 | Runway, departure, battle, Ace, approach and landing completed. Aircraft are small against the horizon. Verify lock and landing indicators with the HUD. |

## Flight and checkpoint evidence

The sequential run reached takeoff at 84.0 s, battle at 90.0 s, approach at 250.4 s and landing assist at 261.7 s. It recorded 6,001 m, 13 formations, 448 cannon shots and 30 missile launches. The player reached the runway with 73 hull points. One sample at 241 s had zero active opponents near the end of the route. Samples are too far apart to establish the duration of any lull.

## Real-time follow-up

The independent timed sessions used real frame deltas. Later starts used separate test saves. These runs reveal where the scripted route was fragile.

- M1 lost six times during a stationary courtyard defense. A moving route passed without a loss. This is a difficulty observation. M2 recovered after two losses. M3 through M8 passed. Voss defeated the M9 driver twice before a successful retry. No companion torso intersection was flagged.
- M10's first path kept pushing sideways into solid cargo at x −5, z 34.9. A revised route got past it. The next path stopped searching at x −9.7, z 74 with one opponent left. These were test navigation failures. Resume used the checkpoint earned at the hangar and a wider search. Review whether the final opponent is easy to find from the left edge on a phone.
- [The resumed run](<QA/Phase 4/runs/resume10.txt>) cleared the hangar, completed 13 formations, fired 31 missiles and landed with 143 hull points. Approach started at 200.8 s, landing assist at 212.0 s and completion at 221.0 s. No further retry was required.

## Interpreting the measurements

- **19,396** eligible on-foot samples yielded zero deep lateral intersections with solid scenery. Enemy sampling also produced zero flags. No sampled player or plane reference point left the viewport. These tests cannot exclude small visual intersections, vehicle contact, companion limbs passing through props or a hidden character.
- The player-to-camera ray intersected scenery for 0.37 s total in M1 and 0.07 s in M2. The longest continuous readings were 0.17 and 0.07 s. A ray hit does not measure how long the whole character was invisible. The shutter sequence shows why the images matter.
- The report covers automatic movement and action inputs. A human still needs to assess joystick feel, reaction time, animation continuity, UI layout, performance and touch zoom on hardware. No game source or player save was changed by this review.
