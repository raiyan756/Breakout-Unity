# Breakout 1.2.0 • Android playtest

The camera rig, its field of view and the existing art direction are unchanged. The M1 and M2 encounters keep their original tuning. The shared FIRE control now remembers a short tap until a shot is available. Releasing a held button clears the continuous input. One pending tap can wait for the cooldown or reload. Empty reserves still require a refill.

## Campaign checklist

| Mission | What changed | What to try |
| --- | --- | --- |
| 03 River of Fury | 8 guards, 21 patrol boats plus Barracuda. Three active rivals can share the river. Only repair crates restore hull health. | Leave the marked lane, steer around floating timber and stay inside the pier edge on foot. |
| 04 The Lost Jungle | 26 guards, 6 wildlife encounters and the Hunter. The last two guards enter during the fight. | Dodge the tiger or bear rush. Jump both pits. Keep to the bridge while planks disappear behind you. |
| 05 Edge of Death | 12 guards. Missed jumps and stepping off a cliff now end the attempt. | Clear your ledge first. Align with the stripes, jump, rescue the climber and catch the departing train. |
| 06 Midnight Express | 25 guards plus the Conductor. Curves pull a moving player sideways. An adjacent train marks danger zones. | Watch for DUCK, jump the marked couplings and keep clear of the roof edges. A missed jump or lost footing costs the current checkpoint. |
| 07 Dust Storm | 8 guards and 25 hostile vehicles plus Road King. Motorcycles, an oncoming truck, faster volleys and side impacts. | Brake before debris. Pick up repairs on the open shoulder and avoid the marked lane. |
| 08 Underground Zero | 29 guards plus up to two extra guards per monitored section. Security scanners and live gates can trip alarms. | Avoid the orange scan. Disable three marked power consoles before attacking Sentinel between pulses. |
| 09 City Under Siege | 40 guards plus Voss. A patrol helicopter marks a strike zone. The rooftop gives way in the last phase. | Move clear of the square, jump the gaps and advance toward the pilot when the roof starts falling. |
| 10 Wings of Freedom | 27 guards across three sectors. The flight has a canyon, crosswinds, shorter gaps between formations and a three-stage Ace. | Stay above 62 m in the canyon, descend or move west in the radar zone, counter drift, defeat Spectre and land at Haven. |

## Test record

- [x] Saved the 1.1.2 release, scripts, tests, project settings and build scripts before editing.
- [x] 355 campaign checks passed in the Windows Unity test player, including checkpoint loss and restart, console sequence and completion.
- [x] 44 control checks passed with simulated touches. The suite covers a short sprint tap, a second tap during cooldown, simultaneous movement and sustained fire, release, auto-pickup and health recovery.
- [x] Completed M3 through M10 in separate scripted gameplay runs during development. The player used game commands, pickups, refills and retries. Runs were recorded at a simulated 30 Hz. M3 needed three retries in the recorded run. M10 reached Haven with 15 formations and 36 missile launches.
- [x] Verified that ChapterCamera.cs matches the 1.1.2 snapshot.
- [ ] Measure player completion times and tune with human mobile playtests. Automated timings do not establish a 90–120 minute campaign.
- [ ] Check performance and touch response on the target Android devices.

## Scope

New obstacle models and cues use the existing visual style. The patrol count and flight duration depend on player movement and survival. Enemy arrivals are capped to keep the mobile scene manageable. The flight pressure changes by phase. The demo has a short assisted boarding sequence. The lab uses the current lighting with a moving scanner. The animal warning sound is synthesized.
