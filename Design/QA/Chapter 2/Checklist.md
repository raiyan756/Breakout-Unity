# Breakout • Chapter 2 — The Hidden War

## Play and preview

Complete Wings of Freedom (M10) to open the second map. The result button opens the map on M11. Completing each mission unlocks the next one. The last result shows “Chapter 3 coming soon” and offers the main menu or a replay. The earlier map remains accessible.

For a single mission in Unity, choose **Tools → Breakout → Preview** and the mission name. This editor-only route supplies the prerequisite progress and skips normal save writes. Exit Play mode to end preview.

![Second map](Map.png)

## Implementation and individual playthroughs

Each mission passed its own automated run before work continued to the next mission. A section boundary saves progress. There are 42 sections across the chapter.

| Mission | Playthrough | Main challenge | Sections | Target |
|---|---|---|---:|---:|
| 11 Airport Under Siege | Passed | Rescue passengers, dodge moving luggage, jump the runway gaps and release the crane | 4 | 3m 40s |
| 12 Frozen Frontier | Passed | Find heat, avoid wolves, cross thin ice and escape an avalanche on a sled | 4 | 3m 10s |
| 13 Prison Break | Passed | Match the panels, avoid searchlights, free the courier and beat lockdown | 4 | 4m 05s |
| 14 Highway Havoc | Passed | Recover the bike, time the ramps, avoid traffic and pursue Red Rider | 4 | 3m 25s |
| 15 Into the Deep | Passed | Match depth, keep oxygen above the warning threshold and recover the recorder | 4 | 3m 40s |
| 16 The Dead City | Passed | Restore power, escort survivors, defend the platform and seal the vents | 4 | 5m 05s |
| 17 Sky Hunters | Passed | Rescue three rooftop crews, read the wind, climb ridges and reach the helipad | 4 | 4m 55s |
| 18 Temple of Shadows | Passed | Read the seals, dodge rotating arms, swing over gaps and dive into the shrine | 4 | 4m 00s |
| 19 Volcanic Island | Passed | Escape sinking stone, ride the gondola and fight inside a shrinking arena | 4 | 4m 45s |
| 20 The Final Reckoning | Passed | Cross the strait, free Ryan’s brother, escape the core, break the convoy, face Raven and extract | 6 | 8m 30s |

The targets are optional star goals. They use automated clear times as an initial estimate. Timed hazards within individual sections have their own countdowns.

## Evidence and scope

- [x] Windows development player compiled from a separate copy of the Unity project. The original Android build and signing setup were left alone.
- [x] Tested the Chapter 1 campaign suite with 355 checks.
- [x] Tested 47 simulated control and UI checks, including sprinting with quick taps and pressing the M10 result button to open the second map.
- [x] Checked the map image, second chapter pins, mission gate and return to the first chapter map.
- [x] Ran 58 checks covering section loading, vehicle retry, last checkpoint serialization, the final button and return to Chapter 1. This test uses setup fixtures for the final result.
- [x] Completed a continuous run from M11 through M20 with 105 checks. The driver follows movement, action, dodge and firing commands. The run begins with a simulated M10 completion. It advances by winning each new mission and verifies the ten saved results.
- [ ] Android packaging, hardware touch testing, thermal performance, battery use and verification on cutout displays remain for the mobile pass.
- [ ] Human difficulty and pacing review on a touchscreen remains open. The automated driver knows objective positions and can react faster than a person.

## Test entry points

Use a Windows **development** player with `-mobile-control-check` plus one option below. These checks use a test save. Visual checks need a graphics device. The development label in the images comes from that player.

| Option | Coverage |
|---|---|
| `-eclipse=11` through `-eclipse=20` | Play one mission using a fixture with earlier missions cleared |
| `-eclipse=-2` | Sequential full campaign, next mission gates and stored results |
| `-eclipse=-1` | Restore each section and take sample screenshots |
| `-eclipse=0` | Chapter map smoke test |
| `-ten-only` | Chapter 1 campaign regression suite |
| No extra option | Control and UI regression suite |

## Windows captures

[Highway](Highway.png) · [Rescue flight](Flight.png) · [Fortress strait](Strait.png)

## Android follow-up

- [ ] Test a clean install and an update with an existing M10 completion. Confirm stars and scores survive.
- [ ] Switch maps, pinch to zoom, tap locked pins and verify the M10 and M20 result buttons.
- [ ] Try rapid fire while steering, reloading, crossing a checkpoint and resuming after backgrounding.
- [ ] Validate jump response, first-attempt puzzle readability, oxygen and fuel prompts, and simultaneous steering and action taps.
- [ ] Check frame pacing, memory after repeated retries, audio and battery temperature during longer sessions.
- [ ] Verify a release build has no development watermark or console.
