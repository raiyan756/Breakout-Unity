# Breakout | Chapter 1 · The Last Escape

Ryan follows a radio message about his missing brother. A rescued pilot guides him inland. The voice on the radio belongs to Black Veil. The rescue ends with a flight to Haven.

## Play a mission in the Editor

1. Open the Unity project in `C:\A Day in Dhaka\Game`. Wait for compilation, then leave Play mode.
2. Choose **Tools → Breakout → Preview → 03 River of Fury** or any of the ten entries. The preview enters the Adventure scene in Play mode and displays the selected mission.
3. Press **PLAY**, read the radio briefing and follow the gold marker. Use **?** to bring back the current hint.
4. Stop Play mode to leave preview. Preview ignores the normal save and discards progress. Use ordinary Play from **Assets/Scenes/Adventure.unity** for the saved campaign.

## Current scope

All ten missions are playable in the Unity project. Missions 03 through 10 now have individual gameplay and visual passes. The 1.0.1 phone release remains the earlier three-mission build. No APK, AAB or iOS release was made for this expansion. The existing fighter flight is now mission 10. Saves started on that flight retain access to it even before the inland route is complete. The other missions still unlock in sequence.

## Visual upgrade · Phases 1–3 · 14 December 2026

[Compare the original and updated scenes](<Visual Upgrade/Review.html>) · [Asset sources and licenses](<Visual Upgrade/Credits.md>)

- [x] Verify 497 files in `Builds/Checkpoints/before-art-camera-20261214-133352` before changing the game.
- [x] Phase 1. Retain the existing Kenney character rig. Add movement-driven clothing, team accents, survivor animation, directional stride, hit reaction, landing compression, jump, cable and ledge poses. Import 37 models in a 456,562-byte mesh library. Add water highlights, softer contact shadows, atmospheric light and reusable impact particles.
- [x] Phase 2. Give each route its own palette, landmarks and surface treatments. The art remains stylized. Reflections use shader effects and the train uses a cutaway tunnel.
- [x] Phase 3. Replace the fixed ground projection with a perspective camera. Dampen movement and zoom, frame the road or channel ahead, raise the viewing angle around solid cover and blend into assisted departure. Preserve the existing touch gesture and button controls.

| Mission | Visual changes |
| --- | --- |
| 01 | Market palms and rooftops, guard stations at the courtyard, updated street lighting |
| 02 | Concrete apron, ribbed cargo roofs, ships, buoys and quay mist |
| 03 | New speedboats, riverside vegetation, moving water highlights and birds |
| 04 | Layered foliage, light shafts, rain, birds and a climb at the ridge |
| 05 | Pine and stone outcrops, snow and an animated ascent after the rescue |
| 06 | Night lighting, moving buildings and trees, illuminated tunnel lining |
| 07 | Pickup, pursuit vehicles, cactus and rock clusters, road wear and windblown sand |
| 08 | Textured metal panels, roof tanks, pipework, mist and water highlights |
| 09 | High-rises, street signals, taxis, rain, wet road highlights and an animated companion |
| 10 | Airfield markings, solar panels, riverside buildings, distant clouds, aircraft livery and departure framing |

### Verification and open work

The desktop player passed 346 campaign and camera assertions and 22 simulated movement checks. The player uses an existing test build with updated scripts. An isolated Unity Editor project separately imported the new resources and rendered 26 staged views with the current shaders. The comparison page includes 11 earlier views. The camera test covers stationary drift, moving framing, zoom, a pinch contact change, a sightline behind a container, and the starting frame at each inland checkpoint. The timed climb checks cover the pause and repeat-tap cases.

The first render showed magenta models. Correcting the shader's color conversion resolved that error. The isolated Editor still reported an indexing exception in UnityEditor.Search.SearchDatabase on startup. It finished the renders and exited successfully. These images exclude the gameplay HUD.

- [x] Phase 4. Completed all ten missions sequentially with automated controls, live damage and a fixed Unity timestep. Reviewed 223 gameplay frames, sampled the container corners separately and checked real-time segments including the flight. [QA report](GAME_QA_REPORT.md) · [Frame viewer](<QA/Phase 4/Review.html>)
- [ ] Human playtest. Review feel, animation continuity, crowd escape and marker visibility with the touch HUD.
- [x] Phase 5. Revised the camera, obstacle cues, contextual actions, touch targets, menu and campaign map. Verified sequential progress, simulated touch, camera and traversal checks on desktop. [Results](<QA/Phase 5/Notes.md>) · [21 preview images](<QA/Phase 5/Review.html>)
- [ ] Phase 6. Measure frame times on Android, test touch input and pinch zoom on a physical device, and verify shader variants, UI safe areas and resource usage before packaging.

## Work order

- [x] Verify the source checkpoint. 391 files match `Builds/Checkpoints/before-ten-missions-20261214-114152`.
- [x] Give each mission an independent checkpoint, best time, score and three stars. Preserve existing airfield progress at slot 10.
- [x] Connect the English mission map, briefing, objective, action button, restart, replay and next mission.
- [x] Implement four playable sections in each new mission, from 03 to 09, and check movement and progression in order.
- [ ] Play on a phone at 30 and 60 FPS. Check simultaneous steering and action, hit feedback, readability, battery use, resume and screen cutouts.
- [ ] Package Android after the gameplay review. Keep iOS work on hold.

## Route checklist

| Order | Mission | Player decisions and obstacles | Encounter and exit |
| --- | --- | --- | --- |
| 01 | Breakout | Take the market or alley route, cross traffic and open the gate. | Captain. Follow the radio lead to the harbor. |
| 02 | Operation Lifeline | Restore bridge power, avoid cargo and free the pilot. | Break both Warden plates. The road is gone, take the river. |
| 03 | River of Fury | Launch the boat, steer around shoals and buoy lanes, find the gap by the freighter. | Pursuit boats and Barracuda. Beach the boat. |
| 04 | The Lost Jungle | Follow the trail, avoid mud and cross the flooded ravine. | Ambush patrols and Hunter. Find the ridge trail. |
| 05 | Edge of Death | Jump at the stripes, rescue the climber and steer past the cable barriers. | Seven guards. Beat the avalanche and board the train. |
| 06 | Midnight Express | Collect the keycard, duck under signals, guide three passengers and time two lock releases. | Sixteen guards and the Conductor. Stop before the broken bridge. |
| 07 | Dust Storm | Take the off-road vehicle, weave through wrecks, survive the sandstorm. | Pursuit convoy and Road King. Reach shelter. |
| 08 | Underground Zero | Restore circuits, evade sensors, cross the flooded lab and free Ryan's brother. | Sentinel. Discover the betrayal. |
| 09 | City Under Siege | Get civilians out, cross rooftops and escort the brother to safety. | Voss changes tactics as his health falls. Reach the airport. |
| 10 | Wings of Freedom | Take the runway, survive interception, clear the radar zone and land. | Ace squadron and Haven landing. Resolve the rescue. |

## Mission 03 · River of Fury · 14 December 2026

- [x] Back up 418 files before the river pass. Checkpoint folder `Builds/Checkpoints/before-river-polish-20261214-121025`.
- [x] **Pier** — Clear four guards, follow the marker and tap **BOARD**.
- [x] **Buoy Run** — Steer past four patrol boats. Push forward to accelerate, pull back to slow down and tap **BOOST** for a 1.35 second burst. A boost normally takes six seconds to recharge. Green crosses restore up to 24 health and reset the cooldown.
- [x] **Freighter** — Face five boats. Follow the green arrows down the left channel. A bow collision deflects the boat toward open water. The ship and rocks block hits from both directions.
- [x] **Delta** — Clear three boats, then face Barracuda. Leave the striped amber lane before the impact. Hold **FIRE** when the shield drops. Below half health, Barracuda turns and attacks faster. Return between the green flags to finish.
- [x] Run 194 automated campaign checks in the desktop player. River checks cover boost, braking, pause, single-use repairs, collision recovery, blocked shots, boss phases, missing and re-entering the landing gate, checkpoint retry and unlocks. The river test uses steering and fire inputs. The pier objective check uses scripted enemy damage.
- [x] Inspect six camera renders in the isolated Unity Editor. The Editor search index logged an exception during startup. All six captures completed. These previews omit the touch controls.
- [ ] Confirm simultaneous steering, boost and fire, warning visibility under the HUD, pinch zoom and performance on Android.

[The pier](<Previews/River of Fury/Pier.png>) · [Buoy Run](<Previews/River of Fury/Buoy Run.png>) · [Approach](<Previews/River of Fury/Freighter.png>) · [Side channel](<Previews/River of Fury/Side Channel.png>) · [Barracuda](<Previews/River of Fury/Barracuda.png>) · [Landing](<Previews/River of Fury/Landing.png>)

## Mission 04 · The Lost Jungle · 14 December 2026

The river escape ends near a logging trail. Ryan needs the Hunter’s map to find a way through the mountains. The pilot guides him to a drawbridge above the falls.

| Section | What to do | What can go wrong |
| --- | --- | --- |
| Tracks | Follow the marker to three sets of footprints. Tap **READ** at each yellow flag, clear four guards and tap **TRACK** at the exit. | Mud slows movement. Following the trail out of order leaves the next clue marked. |
| Winch | Release both marked locks with **FREE**, clear five guards and tap **LOWER** at the wheel. | The bridge stays raised until both locks are clear. Wait for the lowering animation. |
| Falls | Push the stick all the way forward. Tap **DUCK** before the low trunk. Pass the green flags, clear two guards and tap **CLIMB**. | A slip costs health and distance. The flood ends at the high bank. Missing the trunk cue still allows recovery. |
| Ridge | Clear the four guards and defeat the Hunter. Tap **SEARCH** at the map case. | Sidestep the gold outline. Below half health the Hunter alternates marked attacks with a rush. |

- [x] Verify 428 files against `Builds/Checkpoints/before-jungle-polish-20261214-122341`.
- [x] Gate the objectives, keep the action button and waypoint in sync and block repeated interactions during the bridge animation.
- [x] Test checkpoint retry, bridge pause, the trunk, the water boundary, the flood, the Hunter’s two phases and the unlock for **05 Edge of Death**.
- [x] Run 218 campaign checks and 22 separate movement checks in the desktop player. The campaign test uses scripted damage to isolate objectives. The movement tests use simulated inputs and physics. They do not measure human reaction time or simulate every live projectile update.
- [x] Review seven isolated Editor camera captures. They show staged locations without the touch HUD. The Editor logged an indexing exception in UnityEditor.Search.SearchDatabase during startup. All seven renders completed.
- [ ] On a phone, review clue readability, simultaneous steering and ducking, flood timing, live damage, battery usage and frame rate. No mobile build was generated for this pass.

[Tracks](<Previews/The Lost Jungle/Tracks.png>) · [Lock](<Previews/The Lost Jungle/Lock.png>) · [Winch](<Previews/The Lost Jungle/Winch.png>) · [Bridge](<Previews/The Lost Jungle/Bridge.png>) · [Falls](<Previews/The Lost Jungle/Falls.png>) · [Hunter](<Previews/The Lost Jungle/Hunter.png>) · [Map](<Previews/The Lost Jungle/Map.png>)

## Mission 05 · Edge of Death · 14 December 2026

Ryan follows the Hunter’s map across the mountains to the railway. Seven guards patrol the first three sections. The avalanche takes over as the main threat on the last run.

| Section | Goal | How to get through |
| --- | --- | --- |
| Cliff | Clear two guards and cross three ravines. | Line up with the amber stripes, then tap **JUMP**. Clear any guard still on your ledge before leaving. Tap **HOOK IN** at the ladder. |
| Pass | Rescue the stranded climber and clear three guards. | Amber rings warn of an impact. Arrows show which way the boulder will roll. Tap **HELP** near the orange tent for up to 25 health, then **CLIMB** at the blue flags. |
| Cable | Pass three gaps and two guards, then ride the line. | Tap **ZIPLINE**. Steer left through the first green opening and right through the second. Release the stick to hold position. Missing a gate costs 24 health and the line pulls you clear. |
| Station | Get to the train before the avalanche. | Push the stick fully forward. Tap **DUCK** at the first beam, **JUMP** at the ravine and **DUCK** again. The green flags mark safety. Tap **BOARD** at the platform to unlock **06 Midnight Express**. |

- [x] Verify 441 files in `Builds/Checkpoints/before-mountain-polish-20261214-123608`.
- [x] Check marked takeoffs, ledge recovery, safe enemy positions, rock warnings and damage, rescue gating, pause, cable steering, recovery after two missed gates, restart, low beams, the avalanche and station safety.
- [x] Run 235 campaign checks plus 22 simulated movement checks. The campaign suite uses scripted damage to isolate objectives. The movement suite traversed all four sections using gameplay inputs. The two cable routes tested correct steering at 30 simulation steps per second and missed openings at 60.
- [x] Inspect eight staged camera captures in the isolated Unity Editor. They omit the touch HUD. The Editor search index logged a startup exception, but all eight renders completed.
- [ ] Check live projectiles, gesture timing, readability of the jump and duck prompts, HUD placement and sustained frame rate on Android. No APK, AAB or iOS package was created for this change.

[Cliff](<Previews/Edge of Death/Cliff.png>) · [Crossing](<Previews/Edge of Death/Crossing.png>) · [Pass](<Previews/Edge of Death/Pass.png>) · [Rescue](<Previews/Edge of Death/Rescue.png>) · [Summit](<Previews/Edge of Death/Summit.png>) · [Zipline](<Previews/Edge of Death/Zipline.png>) · [Avalanche](<Previews/Edge of Death/Avalanche.png>) · [Station](<Previews/Edge of Death/Station.png>)

## Mission 06 · Midnight Express · 14 December 2026

The driver is missing. Ryan must move three passengers to the rear coach, separate it from the engine and stop the express before a broken bridge. The train stays in local coordinates as the rails, lights, signals and a passing train move past.

| Checkpoint | What to do | What to watch |
| --- | --- | --- |
| Coach 8 | Defeat the key carrier, tap **TAKE** by the dropped card, clear the four guards and tap **UNLOCK** at the blue hatch. | An amber signal approaches even when Ryan stops. Tap **DUCK** when prompted. |
| Sleeper | Tap **GUIDE** at three marked hatches. Clear five guards and tap **SEAL**. | Each hatch turns green when its passenger is safe. The marker leads to the next one. |
| Coupling | Clear four guards. Tap **RELEASE** as each white needle crosses green. Tap **DETACH** at the coupler. | A mistimed tap leaves the same lock available. The camera follows the rear cars as they separate. |
| Engine | Defeat three guards and the Conductor. Tap **BRAKE** at the cab before the 75-second timer expires. | Sidestep the marked charge. Below half health, leave the circular impact zone. The Conductor pauses after each attack. |

- [x] Verify 455 files in `Builds/Checkpoints/before-express-polish-20261214-125917`.
- [x] Check moving signals, the keycard, all three rescues, both timing windows, retrying a lock, both boss phases, timeout, transition input and pause, and the unlock for **07 Dust Storm**.
- [x] Run 264 desktop campaign checks and 22 simulated movement checks. The first suite uses scripted damage for objective checks. The second walks through all four train sections with simulated controls and physics. These checks do not reproduce all real-time projectile updates.
- [x] Inspect eight camera captures in an isolated Unity Editor. They omit the touch HUD. The Editor search index raised a startup exception. Scene rendering completed.
- [ ] Check live damage, thumb reach, signal reaction time, gauge readability and sustained performance on a phone. Android packaging remains deferred.

[Signal](<Previews/Midnight Express/Signal.png>) · [Keycard](<Previews/Midnight Express/Keycard.png>) · [Sleeper](<Previews/Midnight Express/Sleeper.png>) · [Rescue](<Previews/Midnight Express/Rescue.png>) · [Lock](<Previews/Midnight Express/Lock.png>) · [Detachment](<Previews/Midnight Express/Detachment.png>) · [Conductor](<Previews/Midnight Express/Conductor.png>) · [Brake](<Previews/Midnight Express/Brake.png>)

## Mission 07 · Dust Storm · 14 December 2026

Ryan follows a convoy into a crosswind after finding his brother's ID on the train. This mission has 21 opponents including the Road King.

| Section | What to do | What to watch |
| --- | --- | --- |
| Depot | Tap **FUEL** at the yellow can. Clear the depot and use **DRIVE** by the truck. | The truck needs fuel before Ryan can leave. |
| Salt Flats | Steer around wrecks, accelerate on clear stretches and brake for tight turns. | Green crates restore vehicle health and reset boost. |
| Sandstorm | Use the lamps and the wind cue to stay on the road. | Crosswinds increase the challenge between wrecks. |
| Shelter | Move out of the amber lane. Defeat the Road King and drive through the center of the entrance. | The boss speeds up below half health. A missed entrance allows a steering correction. |

- [x] Check fuel gating, repair, convoy progression, minimum separation during the boss charge and the route to the bunker.
- [ ] Review steering sensitivity while holding a second action on a phone.

[Fuel](<Previews/Dust Storm/Fuel.png>) · [Convoy](<Previews/Dust Storm/Convoy.png>) · [Crosswind](<Previews/Dust Storm/Crosswind.png>) · [Road King](<Previews/Dust Storm/Road King.png>) · [Shelter](<Previews/Dust Storm/Shelter.png>)

## Mission 08 · Underground Zero · 14 December 2026

A voice on the radio guides Ryan through the underground complex. He must get his brother out of the ward. There are 16 opponents including the Sentinel.

| Section | What to do | What to watch |
| --- | --- | --- |
| Power | Tap **SWITCH** on both panels and finish at **POWER A**. | Wait for green before crossing a red barrier. |
| Relay | Tap **LINK** at the three consoles in order of increasing bar height. | Check the lit indicators before trying the next console. |
| Pump | Weave between the pipes. Use **VENT** at the blue valve and reach **PUMP** before the air runs out. | The refill is required. The water recedes when the pump starts. |
| Ward | Step outside the warning ring and wait for the Sentinel's shield to drop. Tap **RELEASE** at the cell. | The pulse accelerates below half health. Let the cell open and Ryan's brother walk out. |

- [x] Check the power sequence, relay order, air supply, shield state, cell release and protection against repeated taps.
- [ ] Check readability of the bars, valve and pulse warning at phone resolution.

[Circuit](<Previews/Underground Zero/Circuit.png>) · [Relay](<Previews/Underground Zero/Relay.png>) · [Valve](<Previews/Underground Zero/Valve.png>) · [Sentinel](<Previews/Underground Zero/Sentinel.png>) · [Cell](<Previews/Underground Zero/Cell.png>)

## Mission 09 · City Under Siege · 14 December 2026

With Voss exposed, Ryan and his brother must get the survivors to safety. There are 21 opponents including Voss.

| Section | What to do | What to watch |
| --- | --- | --- |
| Plaza | Tap **GUIDE** for each of the three civilians. Use **RESCUE** at the stairs. | Cross on green. Moving cars alternate direction. |
| Skybridge | Clear each rooftop, **JUMP** the three marked gaps and take the **ZIPLINE**. | The roof collapses behind Ryan. A guard on the current roof must be cleared before the next jump. |
| Garage | Use **DIVERT** at both traffic panels and **OVERRIDE** at the shutter. | Follow the next marker as traffic stops. |
| Helipad | Defeat Commander Voss. Reach the pilot and tap **EXTRACT**. | Voss changes patterns twice. Watch for a marked spot, a circular pulse and a rush. |

- [x] Check all three rescues, the three jumps, both diversions, Voss, the extraction sequence and the flight unlock.
- [ ] Play through with live incoming damage and check companion movement, camera framing and jump timing on a phone.

[Plaza](<Previews/City Under Siege/Plaza.png>) · [Rooftop](<Previews/City Under Siege/Rooftop.png>) · [Crossing](<Previews/City Under Siege/Crossing.png>) · [Voss](<Previews/City Under Siege/Voss.png>) · [Helipad](<Previews/City Under Siege/Helipad.png>)

## Mission 10 · Wings of Freedom · 14 December 2026

The pilot has Ryan's brother. The final flight ends at Haven, where they reunite by radio.

| Section | What to do | What to watch |
| --- | --- | --- |
| East Airfield | Clear the first two groups, use **TAKE CARD**, clear the hangar and tap **OPEN RUNWAY**. | There are 18 defenders in total. Wait for the gate before using **BOARD PLANE**. |
| Departure | Let the automatic climb finish. Steer through the six-kilometre route. | Three optional green rings restore up to 35 hull points, replenish supplies and reset boost. Missing one never blocks progress. |
| Flight | Finish the route and defeat Ace. | A checkpoint saves near halfway. Fresh formations can still arrive after an early Ace defeat. At most six opponents can engage at once. |
| Haven | Follow the alignment cues. Tap **LAND** when prompted. | A missed approach creates another attempt. The assisted rollout ends with a message from Ryan's brother. |

- [x] Check the gate, departure, steering, target lock, flight actions, a successful pickup, missed pickups, midway resume, late waves, a missed approach, landing and the saved chapter result.
- [ ] Verify thumb reach, simultaneous touch controls, full combat pacing and sustained performance on Android.

[Airfield](<Previews/Wings of Freedom/Airfield.png>) · [Takeoff](<Previews/Wings of Freedom/Takeoff.png>) · [Resupply](<Previews/Wings of Freedom/Resupply.png>) · [Runway](<Previews/Wings of Freedom/Runway.png>) · [Haven](<Previews/Wings of Freedom/Haven.png>)

## Acceptance criteria

- [x] A new player sees all ten destinations and can enter only 01. Replays never erase best results.
- [x] An existing campaign retains its Captain, Warden and airfield progress. No free victories for skipped missions.
- [ ] Every checkpoint restores a safe player position and the correct encounter. A death or pause cannot advance the objective.
- [ ] Every objective has an English cue, a reachable target and a clear end condition. Obstacles give advance warning and allow recovery.
- [ ] Stress-test moving hazards, blocking actors, repeated mission changes and route boundaries.
- [ ] Validate full-length pacing, visuals, audio and difficulty with a human playthrough.

## Later polish

- [ ] Character acting, recorded radio dialogue and distinct music for each location.
- [ ] Outfit rewards, collectibles, achievements and optional hard mode.
- [ ] Final art and performance pass on low-end and high-end phones.

## Encounter review

Totals include named rivals. Most patrols spawn in small groups as the player moves. The mountain route prioritizes traversal. Time and star targets are provisional.

| Mission | Opponents | Check the following in Play mode |
| --- | ---: | --- |
| 03 | 17 | Board at the pier. Steer past shoals, brake and pass on the left of the freighter. Keep moving when a lane lights up. |
| 04 | 16 | Read three clues, free both locks, duck on the bridge, outrun the flood and dodge the Hunter’s rush. |
| 05 | 7 | Cross seven gaps, rescue the climber, steer through the green openings and reach the platform. |
| 06 | 17 | Recover the keycard, duck at moving signals, guide three passengers, time two locks and brake before the countdown ends. |
| 07 | 21 | Collect the truck, vary speed in the slalom, follow the lamps and avoid the Road King's charge. |
| 08 | 16 | Cross on green, connect the three relays from shortest to tallest, refill oxygen and wait out the Sentinel's shield. |
| 09 | 21 | Rescue civilians, cross the collapsing roof, avoid traffic and face Voss through his attack changes. |

## Checks on 14 December 2026

- [x] The latest Unity desktop run passed 306 campaign checks and 22 simulated on-foot traversals. The campaign count includes earlier assertions. The final flight uses simulated controls and scripted opponent damage. The traversal run covers the walking sections of missions 03 through 09.
- [x] Reviewed 20 staged camera frames from missions 07 through 10 and stored them under **Design/Previews**. These renders omit the touch HUD. The isolated Unity Editor again logged an indexing exception in UnityEditor.Search.SearchDatabase and exited successfully after rendering all 20 frames.

- [x] Initial pass of 183 campaign checks in a Unity runtime. Covered slot availability, legacy flight migration, record isolation, checkpoint files, retry, objective transitions, input prompts, vehicle runs, encounter counts, runway and flight startup. The objective tests used scripted damage on foot.
- [x] 22 additional on-foot traversal checks using simulated physics and movement, attacks, actions and reloads. These fast tests do not reproduce real-time incoming projectile updates or human reaction time.
- [x] 23 Warden checks and 28 existing control, health, ammo and record checks. The headless tests skip touch interaction.
- [x] Rendered all seven new environments in an isolated Unity Editor project. Opened mission 03 using the Editor menu and verified that stopping Play restored the prior start-scene setting. The isolated Editor logged a startup exception from UnityEditor.Search.SearchDatabase while indexing. It did not prevent scene rendering or the preview check.
- [x] Completed the automated campaign with live enemy fire and reviewed boss fights, jumps, camera transitions, companion movement and obstacle contact. See Phase 4 for measurement limits.
- [ ] Review checkpoint transitions, performance, visibility of vehicle warnings and HUD fit on physical phones before release.

## Scope still to refine

The initial routes use short sections, scripted rescues, stylized scenery and assisted vehicle movement. The train uses scrolling scenery. The rope bridge, weather and collapsing terrain are authored game effects. Full cinematic transitions, advanced vehicle damage, detailed interiors and the longer target durations from the story outline remain open. The finale includes a camera pan and reunion message. A fully animated reunion remains open.
