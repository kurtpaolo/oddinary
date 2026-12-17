# Hitboxes, traversal and collision checks

## 17 December 2026 · Test 02L terrain and camera revision

Before the repair, Io went more than 3 cm below the terrain on 51 of 168 runs and swam under dry land on 14. The same 168 runs now report zero breaches, false swims or resets over 63,840 simulation ticks. The camera stayed at least 0.389 m above the terrain in 1,400 additional samples. Contact with the watershed is independent of normal walking eligibility. Only the continuous ground mesh supplies the lower bound. Overhead decks keep their separate support checks. [Trace and limitations](Test02-Evidence/20261217-BlackShores-02L-Relief/Frontier-Review.md).

**Dream Game · Plan 07 / 07 · Updated 17 December 2026**  
Keep the physical world consistent with the visible world. Test 02 covers traversal and camera visibility. Interaction, beacon stabilization, combat and world changes are contracts for later stages.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

## Test 02K implementation evidence · 17 December 2026

ProbeNear selects walkable hits below the current step ceiling. The moving capsule checks solid masonry, cliffs, trunk and shard layers alongside walls. The 35° walkable slope limit keeps gentle approaches open. Grip and ceiling checks cover vertical travel.

Eight fixed approaches recorded both a sweep and a movement contact at the target pier, east rail, stair support, Threshold stone, Incursion shard, cliff, skerry and trunk. The ninth lane swam 10.181 m with 190 ticks beneath overhead geometry, zero blocks and a highest origin of -2.218 m. All 43 five-lane stair, mouth and ramp groups had support. Glancing high-speed entries and arbitrary overhangs remain exploratory.

Test 02K awaits Kurt and Antigravity’s review. Test 03 remains on hold. [Review](Test02-Evidence/20261217-BlackShores-02K/Test02K-Review.md) · [Showcase](Test02-Evidence/20261217-BlackShores-02K/Test02K-World-Animation-Camera.mp4) · [Measurements](Test02-Evidence/20261217-BlackShores-02K/Verification.json)

### Original Test 02K requirements

> **Test 02K · 17 December 2026 · Systemic Map Pass-Through Fix & Height-Aware Multi-Level Floor Probe (`Walker.cs`, `Tides.cs`, `Valley.cs`, `Coast.cs`)**
> Fix the unintended map pass-through / clipping exposed in Kurt’s 4th Test 02J screenshot (`media_1797490973079_72fd90a9.png`) and full collision audit:
> - **Unify Solid World Collision (`Walker.Sweep` & `Walker.Valid`):** Stop restricting player capsule collision exclusively to manual `1 << Site.Wall` boxes! Include solid architecture (`Site.Solid`), battered cliffs/skerries (`Site.Cliff`), coastal trunks (`1 << 10`), and newly collidable **`Incursion` seabed monoliths** (filtering walkable gentle slopes `normal.y >= cos(35°)` so treads/ramps remain smooth while steep masonry walls, bridge piers, under-stair abutments, `Threshold` boulders, `Portal()` east rails/piers, `RetainingWall` cheeks, and cliff buttresses physically block Io in grounded, airborne, dash, and swimming states!).
> - **Height-Aware `Site.ProbeNear(p, refY, stepUp, out hit)`:** Replace blind single-hit `Y = 16` top-down raycasting during active movement/swimming with height-aware multi-hit probing (`refY + stepUp` ceiling) so walking or swimming beneath elevated bridges (e.g., Portal Causeway), arches, stairs, or overhangs NEVER teleports Io up onto or clips Io inside the upper deck!
> - **Mandatory Anti-Clip Checks (`Checks.cs`):** Verify solid blockage at Portal bridge piers/cheeks, under-stair masonry & `Threshold` boulders, `Incursion` monoliths, battered cliff buttresses/skerries, and clean swimming underneath the Portal Causeway alongside all 67 existing traversal checks.

> **Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Run T01–T06 against Plan 06’s visible boundaries and Plan 03’s timing. Save actual contacts alongside the clean view. Leave L01–L04 for later. No Unity check has passed solely because the earlier Godot prototype worked.

## Separate the questions

| Volume or query | Answers | Must ignore |
| --- | --- | --- |
| Movement body | Can the actor occupy this position and reach the next one? | Hair, cloth, satchel sway, highlights, reeds, effect particles and prompts |
| Support and sole probes | Which surface carries body weight and which tread receives this foot? | Underside, water through a solid deck, triggers and unrelated floors |
| World blockers | Which solid faces, parapets and posts stop travel? | Painted seams, shadow lines, tiny carved recesses and roof-fade visibility |
| Interaction trigger | Is a valid approach close enough to offer an action? | Solid movement response and actions behind a wall or on another floor |
| Camera obstruction | Which roof piece hides the face, torso or feet? | Changes to physical collision, gameplay line of sight and hit eligibility |
| Hurt volume | Which part of a character can receive an incoming game effect? | Cape edges, bag, hair, wind, cosmetic pose exaggeration and equipment skins |
| Active hit volume | Which valid targets overlap during the declared active interval? | Anticipation, fading trails, recovery and duplicate child contacts |
| Area and hazard | Which floor, height range, interval and visible footprint are affected? | Other levels sharing the same projected screen position |
| Water or quest sensor | Has a valid actor crossed a state threshold? | Decorative ripples and unauthorized state transitions |

Assign stable actor, collider, surface and interaction identifiers. Name owners and enabled states. Record a query matrix with a reason for every enabled pair. Default decoration to no gameplay queries. Avoid a single large box around several separated props. Fit solids to the part occupying walkable space at the player’s height. A visual gap needs a matching route or a visible obstruction.

## First traversal fixture

Use the local coordinate system in Plan 06. Start with one upright capsule **1.75 m total height, 0.32 m radius**, centre 0.875 m above the feet. Test 0.02 m clearance for contact tolerance, a 0.18 m maximum unassisted rise and a 35° slope limit. Check the installed mover’s treatment of skin width before applying margins. Test the actual controller and record effective clearances. Avoid counting the same clearance twice.

- **Bridge.** At Z ±1.50 reserve 0.15 m per side for continuous raised stone. Inner faces sit at Z ±1.35. The centre can travel to ±1.03 m before tolerances, approximately ±1.01 m with the trial clearance. Preserve a continuous plane at X 0 and X 6. Use visible, non-vaultable parapets high enough to explain a blocked dodge. Prevent bypass around the end caps.
- **Post.** Base at (−0.30,1.52), half extents 0.20 m. Its lane-facing side is Z 1.32. The same nominal body plus clearance leaves Z 0.98 at the post. Check the inner corner from both directions. Use a fitted box or compound base with a rounded movement response. Exclude the lantern above head clearance. No snagging on bolts, bevels or shadow.
- **Stairs.** Compare true step collision against a single support ramp over the 1.2 m run and 0.45 m rise. Ramp angle is about 20.6°. The midpoint riser positions in Plan 06 keep ideal ramp-to-tread error within 7.5 cm. Use one active support strategy at a time. Sample visible treads separately for feet. Prevent crosswise entry through closed sides. Test a partial stop on every tread, descent, diagonal approach and reversal. Reject jumping, sustained hovering or an unexpected upward pop.
- **Edge and overhead.** Visually cap every protected drop. Expose true gaps with their physical limit. A roof can fade while a solid column stays solid. Use 2.1 m clear headroom as a trial where passage is intended. Verify under low overhangs with the full capsule. The camera, shadow projection and foot probes cannot decide traversal.
- **Movement.** Sweep desired displacement, advance to contact with a small tolerance, discard the component pressing through the surface and slide the remainder. Recheck a second plane at corners. Use a bounded iteration count. Stop on conflicting planes. Handle starting overlap at spawn, loading or state replacement using a verified safe pose. Track last grounded safe surface and facing. Never snap the root to rendered texels.

## Interaction and world changes

Begin an interaction trial at 1.4 m from a reachable anchor with a 0.2 m exit margin. Filter by quest state, same accessible level, facing and an unobstructed path to the actual handle. Prefer the current valid target, then the most centred reachable candidate, then distance and stable ID. Bind the prompt to that same action. Revalidate reach and state before committing. A wall, cancelled reach or departed actor clears the request with no reward.

At delivery or wheel use, reserve the state transition once. Do not disable the mover unless a reachable pose exists. During a bridge swap verify the deck is unseen, unoccupied and clear of in-flight movement. Defer if obstructed. Exchange visuals, support, blockers, navigation, triggers and saved state on one simulation boundary. Never leave a convenient invisible bridge. Verify a dry route back, including after reload. If the swap fails, keep the last complete state.

## Combat contract for the later room

Use simplified pose-following torso and limb hurt volumes inside the readable body. Keep feet aligned with the support. Author a separate shape and active interval for each action. A timed sweep between previous and current poses prevents a fast move skipping a target. Subdivide long turns to follow the intended arc. Reject a crossed wall, incompatible floor, invalid faction or ineligible state. Check target height and obstruction even when two sprites overlap perfectly on screen.

**Illustrative timing fixture at 60 simulation ticks per second.** Use a stylized pressure pulse in a test room. Start at tick 0. Telegraph on ticks 0–17, enable overlap on 18–20 and recover on 21–35. Use half-open windows [18,21) and [21,36). A trial radius of 1.5 m and height band from the floor to 1.2 m must match the visible affected volume. Show the true radius. A target can overlap before its centre crosses the edge. Place cases by nearest hurt surface. Test 2 cm inside and outside and ticks 17, 18, 20 and 21.

Resolve each tick consistently. Apply scheduled state changes and cancels, advance permitted movement, update volumes, collect contacts and sort by time and stable identity. Respect active invulnerability, then valid parry, then normal contact. A perfect dodge requires a genuine incoming overlap in its eligible window. Remove future contacts from an interrupted action. Deduplicate using action instance, pulse index and target actor. Multiple colliders on one target yield one result per pulse. Only an authored next pulse permits another. Record the accepted event once for damage, daze, response, sound and VFX. A trail or late frame cannot extend the window. Keep these timings and ordering configurable until tested.

## Acceptance matrix

| ID | Exercise | Pass evidence |
| --- | --- | --- |
| T01 | Traverse centre and both shoulders at Z 0 and ±0.90, both directions. | All six paths reach the opposite end without unintended stops. Save the actual path. |
| T02 | Push diagonally into both parapets, then slide along the post and back. | No passage through stone, sticking, phantom gap, sideways ejection or movement through the lantern. |
| T03 | Stop at each stair, reverse, descend and strafe across the run. | Correct support level and visible plant. No fall through seams or footing on water. |
| T04 | Run the six-second replay at 30, 60 and 120 display fps. Also test a slow frame. | Same route, accepted contacts and final pose within declared tolerances. No duplicate footsteps. |
| T05 | Fade the roof, swap grids, turn and block the actor at a wall. | Unchanged world collision and picking. No walking loop against a solid stop. |
| T06 | Reset at each legal spawn and deliberately load one invalid position in a test copy. | Recover to a reachable grounded anchor. No repeated fall, stuck capsule or silent progression. |
| L01 | Stand above, behind and beside the wheel, cancel, then interact twice. | One reachable prompt and one transition. No cross-floor or through-wall activation. |
| L02 | Attempt a swap while on the deck, then leave, return by each route and reload. | Occupied swap deferred. Both states have correct support, no ghost deck and a dry return. |
| L03 | Exercise pulse boundaries, multi-collider target, fast pass, wall, second floor and interruption. | One result per valid pulse, none outside. Warning, hit log and reaction agree. |
| L04 | Repeat with dodge, parry, simultaneous contact, missing display frame and reduced effects. | Stable outcome and tick log. No false victim flash or missed cue. |

T01–T06 belong to Test 02. L01–L04 belong to later scopes. Capture solid, support, sensor, hurt and active volumes with distinct outlines, labels and patterns. Include root path, contact point, normal, ground ID, simulation tick, expected result and actual result. Save a clean view beside the overlay. Any reproducible fall-through, phantom barrier, wrong-floor hit or blocked mandatory route fails the affected stage.

## Historical Test 02 implementation evidence · 14 December 2026

Both support strategies passed the six player tests. Rail centre limit 1.0100 m, post 0.9799 m. The ramp stays within 7.50 cm of the visible steps, while true steps cause a 15 cm instantaneous lift. T05 checks static blockage after the final pivot finishes. See Layers/Collision.md, Paths.csv and T04.txt. L01–L04 remain deferred.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

Both supports passed T01–T06 again. The landing and braking demo is separate from the deterministic contact regression. See Layers/Collision.md and Motion/trace.csv. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02E implementation evidence | 17 December 2026

The 0.32 m radius and 1.75 m capsule remain. All 34 checks passed, including diagonal shimmy, inward and neutral mantles, rescue, a second-rim catch, dash range and the 54-tick combo window. Peak leg reach was 97.9984%. These checks cover the archipelago fixture. Earlier crossing tests remain historical.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

The rendered land and stairs now provide support triangles. The 0.32 m radius, 1.75 m capsule sweeps against the solid blockers. All 13 free-roam checks passed, including a ledge stop and jump, dash into the nave, deep-water boundary and west return. The historical T01–T06 fixtures belong to the retired crossing. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

Both supports passed T01–T06. All 16,142 recorded rows match 02B except for the contact counter. The shorter gait produced 22 contacts including pivot replacements at all three caps. The body capsule is unchanged. Review toe clearance separately. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
