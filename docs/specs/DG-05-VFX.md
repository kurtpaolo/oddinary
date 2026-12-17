# Visual effects and feedback

## 18 December 2026 · Test 02M evidence

On Sunlit Terrace the native composite uses 12 fixed depth-normal taps, directional light, cloud shade and stepped specular response before selecting the material band. Ink precedes shafts and the occluded silhouette. AO darkened 27,354 pixels in the paired 480 × 270 table view. The 2,048-texel sun view spans 48 m. The stream and its oblique reflection share −1.15 m.

One bordered 1080p pass on the RX 6600 recorded 0 of 3,840 intervals at or above 16.7 ms. The longest was 6.1175 ms. Median intervals were 1.3320, 1.2408, 1.1646 and 1.4761 ms for High, Medium, Low and Free High respectively. Each block contained 960 uncapped intervals after warm-up. No generation-zero collections were recorded. Loading and video capture were excluded. The earlier two-region sample covered a different workload.

[Review](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-Review.md) · [3D proof](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-3D-Proof.png) · [Measurements](../../Test02-Evidence/20261217-BlackShores-02M/Verification.json) · Awaiting Kurt and Antigravity. Test 03 stays on hold.

**Dream Game · Plan 05 / 07 · Updated 17 December 2026**  
Use motion, hue and timing to explain active threats, the already-present incursion and what the player can do next, strictly inside Red Giraffe’s 3D pixel pipeline.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

> **Test 02M · 17 December 2026 · Low-Res Contact AO, Specular Bevels, Crisp Micro-Detail Shadows & Zero-Spike Frame Pacing**
> - **Low-Res Depth-Normal Contact Ambient Occlusion (`Pigment.shader` / `PixelFeature.cs`):** Run a lightweight, stable low-res (`384×216` / `480×270`) hemisphere Contact AO pass from the aligned scene depth + world-normal buffers (feeding cleanly into the per-material 4–6 band toon shading!) to ground every cliff base, overhang, table/stool leg, doorway jamb, and tree trunk in unmistakable 3D space.
> - **Specular & Rim Bevel Glints + Crisp Micro-Detail Shadow Bias:** Add stepped Blinn-Phong / GGX specular highlights on beveled wood, stone lips, water, and metal trims (matching `references/visual-benchmarks/red-giraffe-01-diner-3d-volume.jpg`!) and tune world-texel shadow bias so even small 3D details (door handles, railing posts, overhanging eaves) cast sharp shadows without acne.
> - **Eliminate `02L-Relief`'s Frame-Time Spikes (`31 / 7,680 >= 16.7 ms`, worst `30.549 ms`):** Keep the new focused benchmark slice lean, batched, and spike-free (`0` intervals `>= 16.7 ms` in bordered 1080p!).

## Test 02K implementation evidence · 17 December 2026

The pass order stays lit surface, cloud shade and Free haze → CIELAB nearest → selective outlines → warm translucent rays → occluded silhouette. Water now filters fine waves and reflection distortion by footprint, angle and distance. Contact foam breaks up at the shore. Radial mist and high clouds soften the horizon. Submerged views use teal haze and an approximate Snell window. The glasshouse keeps its cutout for active occlusion.

All 32 palette patches passed. The three Fixed and Free lighting comparisons matched at all 82,944 world samples. Seven diagnostic frames contained 77,362 sky pixels with zero yellow flags and 181,653 water pixels with zero gray or lavender flags. Peak cardinal reflection error was 0.00824 native pixels. Check grazing water, distant ribs and the horizon during motion. These samples cannot exclude shimmer everywhere.

Test 02K awaits Kurt and Antigravity’s review. Test 03 remains on hold. [Review](Test02-Evidence/20261217-BlackShores-02K/Test02K-Review.md) · [Showcase](Test02-Evidence/20261217-BlackShores-02K/Test02K-World-Animation-Camera.mp4) · [Measurements](Test02-Evidence/20261217-BlackShores-02K/Verification.json)

### Original Test 02K requirements

> **Test 02K · 17 December 2026 · Grazing-Angle Water Anti-Aliasing, Seamless Horizon Mist, Cloud-Softened Sky & Underwater Atmosphere (`River.shader`, `Pigment.shader`, `Surface.hlsl`, `Valley.cs`)**
> - **Derivative-Filtered Grazing-Safe Water (`River.shader`):** Filter out high-frequency `film` (`axis.y * 7.6`) and `small` (`1.58×`) wave harmonics via screen-space world footprint (`fwidth(p)`), view elevation angle, and distance (`14–28 m`) so oblique/grazing Free views stay calm Red Giraffe horizontal water bands with ZERO jagged diagonal scratch artifacts; break shoreline `contact` foam with animated world-space noise and fade smoothly by `16–32 m`.
> - **Underwater Atmosphere & Snell's Window:** When `_EyeUnderwater > 0`, apply clean deep-teal underwater color grading + `12–28 m` underwater haze and render the water underside smoothly with zero broken foam rings.
> - **Seamless Sea-to-Horizon Mist & Cloud-Banded Sky (`Pigment.shader`, `Valley.cs`):** Extend the ocean skirt radially (`~220 m`), replace square-box `max(abs(p.x), abs(p.z))` `farSea` with smooth radial camera-distance mist (`_Palette[12] → _Palette[6] → _Palette[7] → horizon`) eliminating the bright ruler-straight horizon stripe, retain subtle `15–25%` sunlit/shaded side relief on distant sea stacks, and layer soft high-altitude cloud ribbons into the Free sky to dissolve the single harsh horizontal band line.
> - **Distance Anti-Confetti Simplification:** Fade non-actor `inner` outlines (`10–26 m`) and `outer` outlines (`14–36 m`), simplify distant blooms (`16–34 m`) and small trim lights (`24–54 m`), and remove permanent `0.25` Bayer screen-door cutout on `mode 5` glass when `_OcclusionOpen == 0` so the Glass Conservatory renders cleanly with zero Moiré.

## Measured Test 02J results | 17 December 2026

[Play Test 02J](Test02-Evidence/20261217-BlackShores-02J/Play-BlackShores-02J.cmd) · [Showcase](Test02-Evidence/20261217-BlackShores-02J/Test02J-Lighting-Cliffs-ZFix.mp4) · [Proof sheet](Test02-Evidence/20261217-BlackShores-02J/Lighting-Cliffs-ZFix-Proof.png) · [Fixed tour](Test02-Evidence/20261217-BlackShores-02J/Archipelago-Tour.mp4) · [Verification](Test02-Evidence/20261217-BlackShores-02J/Verification.json) · [Review](Test02-Evidence/20261217-BlackShores-02J/Test02J-Review.md)

The renderer applies cloud shade and Free distance haze, selects the nearest CIELAB base color, draws selective outlines, adds translucent warm shafts and finally draws the occluded silhouette. The blue sky has a narrow sun halo. Free distance haze starts at 45 m. Water uses the first 20 cool entries of the existing 32-color palette to prevent neutral reflections from turning the sea gray. Ink and light can take the final image outside the base palette.

Seven uncompressed views contained **0 yellow flags among 86,124 sky pixels** and **0 matches for #707A8C or #9E95AB among 182,923 water pixels**. The near-fog diagnostic stayed at zero. The sky test flags red above 190 with red minus blue above 20. Water matches allow one byte per channel. These tests cover sampled sky and water only. Judge the warmth of the light and the color of the stone in motion.

The ray marcher integrates 32 world-space samples per eye ray. The cloud field has narrower gaps. The shaft color contribution is (0.18, 0.13, 0.062) scaled by visibility and surface type. The sky uses a power-16 halo capped at 0.22.

All 82,944 meadow, stair and deck lighting samples matched between Fixed and Free. The stationary 360° orbit retained one sun projection. Worst cardinal reflection reprojection error was 0.00824 native px before surface distortion. The camera closes to 0.65 m. Io fades through a Bayer pattern between 1.55 and 0.95 m, with 30 partial and 91 fully hidden frames in the pull-in.

One bordered 1920×1080 run on the Radeon RX 6600 measured **2.007 / 1.433 / 1.376 / 2.195 ms** median frame intervals in High / Medium / Low / Free High order. All four medians increased from 02I. The worst interval was 7.744 ms and none of 3,840 reached 16.7 ms.

Kurt and Antigravity still need to judge shaft contrast, water color, moving arch and stair edges, cliff depth in both cameras and hand contact during the climb. Test 03 remains on hold.

## Measured Test 02I results | 17 December 2026

[Play 02I](Test02-Evidence/20261217-BlackShores-02I/Play-BlackShores-02I.cmd) · [Showcase](Test02-Evidence/20261217-BlackShores-02I/FreeCam-Fidelity-Showcase.mp4) · [Proof sheet](Test02-Evidence/20261217-BlackShores-02I/FreeCam-Parity-And-Volumetrics-Proof.png) · [Tour](Test02-Evidence/20261217-BlackShores-02I/Archipelago-Tour.mp4) · [Verification](Test02-Evidence/20261217-BlackShores-02I/Verification.json) · [Review](Test02-Evidence/20261217-BlackShores-02I/Test02I-Review.md)

At 30° yaw and 40° pitch, Fixed and Free returned identical light visibility and cloud values at 82,944 world positions across the meadow, west stairs and portal deck. The two projections frame these surfaces differently. The comparison measures lighting at shared positions. It does not require identical screen pixels.

Both views use a 2048², 112 m sun map snapped to world texels. A depth-only target produced invalid attachment messages in preflight. The final pass writes reversed device depth into RFloat with a separate depth attachment. The non-RT projection and positive UV Y agreed with 99.26% of 20,736 independent collider rays at 2.1 m elevation, versus 64.47% for the opposite sign. Colliders omit some render geometry. Bias, grazing edges and different sampling footprints can also cause disagreement. Bloom, trim and light batches are excluded and surface receivers use a 0.08 m normal offset.

Ocean detail uses fixed coastal axes. The 360° orbit held one sun projection. At 0°, 90°, 180° and 270°, the largest mirror projection error was 0.00824 native px before ripple distortion. This compares four projected world landmarks to their plane-reflected positions, including points outside the viewport. Ten tests covered the ocean and spring. Reflection cameras switch off at 0.12 m clearance or below, then fade to full weight by 0.55 m. Foam uses a ripple-modulated depth threshold below 0.16 m and fades over 28–38 m in Free.

High integrates 32 midpoint samples per low-resolution eye ray, including the Free sky, using the sun map, drifting cloud gaps, distance decay and Henyey–Greenstein scattering with g = 0.69. Free caps integration at 65 m. Ink precedes scattering and the completed pixel goes through the 32-color Lab lookup. The proof pairs color with the measured scattering buffer. The sun map feathers out near its edges, so distant geometry outside it cannot occlude rays.

Kurt and Antigravity should judge moving foam, shaft contrast, distant detail during fast turns and pull-in near other walls. Manual mouse capture, display and cap switching, fullscreen pacing, other GPUs and every collision route remain unverified. Test 03 requires separate approval.

## Original Test 02I requirements

> **Test 02J · 17 December 2026 · Restore Crisp Red Giraffe Pass Order (`Quantize → Outlines → Translucent God Rays`) & Eliminate Gray Sludge / Sky Blowout**
> - **NON-NEGOTIABLE PASS ORDER (`Pigment.shader`):** Run CIELAB `Nearest(c)` **STRICTLY BEFORE** Outlines and **STRICTLY BEFORE** Volumetric God Rays! NEVER move `Nearest(c)` to the end after adding warm amber god rays (adding warm amber onto deep blue/teal ocean & dark slate and then snapping to CIELAB cancels blue saturation into ugly flat grey/lavender sludge `#707A8C` / `#9E95AB`!).
> - **Crisp World-Locked Volumetric God Rays (No Yellow Sky Nuke!):** Keep world-space volumetric raymarching (`Sun(q) * (1 - Shade(q))`) so beams stay 100% locked in 3D world space, carve **clear distinct sunlit beam openings vs. shaded cloud gaps** (not a uniform blanket wash), add rays strictly as a **subtle warm translucent golden veil (`+s * float3(.17, .125, .062)` AFTER quantization & outlines)** matching 02G's beloved clarity, and **strictly cap sky glow** (no solid cream/yellow sky blob behind the Portal Arch!).
>
> **Historical Test 02I · 17 December 2026 · Physically Grounded World-Space Volumetric God Rays & World-Locked Pixel Water (`Volumetric Lighting.mp4` + `Water Tutorial.mp4`)**
> Eliminate ALL camera-following fake VFX exposed in Test 02H's Free-Camera rotation clip:
> - **Real Volumetric God Rays (`Pigment.shader` `Shaft()` — strictly per `Volumetric Lighting.mp4`):** **BAN** hardcoded `frac(a/22)` stripes projected along `cross(cameraForward, sunDir)` (which rotated beams with the camera!). Raymarch every low-res pixel along the **TRUE per-pixel 3D eye ray** `normalize(p - _WorldSpaceCameraPos)` from `NearFade` to `min(distToSurface, maxRayDist)` sampling **REAL 3D sunlight visibility** (`Sun(q) * (1 - Shade(q))` — actual 3D shadow map + drifting world-space cloud gaps!) weighted by the physical **Henyey-Greenstein phase function** `phase(dot(rayDir, sunDir), _G)` and quantized cleanly after outlines! Shafts MUST physically stream ONLY through real cloud gaps, arches, cliffs, and spires in 3D world space — NEVER sliding or rotating with the camera!
> - **100% World-Locked Water Ripples, Reflections & Shoreline Foam (`River.shader`, `Lens.cs`):** **BAN** `UNITY_MATRIX_V[0/1].xz` for water noise/streak coordinates (which spun the entire ocean like a turntable during camera orbit!). Anchor all wave/streak/detail UVs strictly to fixed **world-space** wind/current axes; fix planar reflection oblique clip & cleanly disable reflection when camera eye drops below water (`eye.y <= level + 0.08`); restrict shoreline `contact` foam to true shallow surface contact (`abs(depth - surface) < 0.14` + near-camera distance attenuation) so distant rocks NEVER flash broken cyan outlines!
>
> **Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Show grounded contact, shadow-cooling wind reeds, 5-layer pre-quantization planar water, the familiar amber beacon and the distant **already-active Incursion Rift** vista in the same six-second replay. Compare stepped cloud shadows, planar reflections and optional low-res god rays independently with those layers disabled. Reserve interactive combat VFX for later stages.

## Priorities on screen

Protect immediate danger and safe space first, then the player’s pose and contact, then the objective, then ambience. If a bright effect hides a higher-priority cue, reduce its contrast, footprint or duration. Keep a shape, gesture or timing cue when colour or sound is unavailable. Never give damage, a friendly action and a decorative glint the same visual language.

**Test 02** includes directional light, contact shadows, two wind patches, a quiet canal and the ordinary lamp. Start with simple water and real cast shadows. Add a reflection or a shaft as a measured optional comparison. Defer the changed world, combat effects and cinematic work.

## Effect sheets

| Effect | Source and motion | Colour and shape | Stop or suppress |
| --- | --- | --- | --- |
| Sunlight | One key drives deep midnight-indigo cast shadows (`#101529`–`#181E38`). Project world-space cloud shadows via $(VP)^{-1}$ onto ceiling $y=h$ with **stepped banding** (`ApplySteppedBanding`, never soft blur). | Luminous honey/cream sunlit surfaces, cool jade-teal/violet shaded walls. Unmistakable broad warm diagonal low-res raymarched god rays (`Volumetric Lighting 10:46`) composited **after outlines** (`God Rays Apply After Outlines`). | Disable shaft if it obscures combat tells; never settle for a barely visible faint tint. |
| Reeds | Continuous sprawling meadows (never tiny isolated pom-pom tufts) with shared wind gusts, offset patch timing and fixed roots. Shift dramatically from luminous gold to deep emerald-teal under cast shadows; part smoothly in the actor’s wake. | Golden straw tips over amber stalks; deep emerald-teal in shade. | Reduce tip movement behind feet and signals; zero outlines on foliage. |
| Canal | 5-layer planar water: coarse plane displaced by 2 perpendicular multiplied sine waves, depth absorption (`DepthFade`), depth-weighted refraction (`* depth_fade_raw`), clean ~1-px depth shoreline foam hugging piers/banks, sparse low-frequency horizontally stretched low-alpha surface highlights (never dense choppy white dashes) and lightweight low-res planar reflection. | Calm petrol to jade with darker upside-down reflections (`Water Tutorial 12:06`); run water **before color quantization**. | Suppress noisy high-frequency sparkle and cluttered floating rock blobs inside reflections. |
| Contact | Receive actual grounded foot events with surface and position. | Dry stone/dirt uses a crisp directional cast shadow plus a **pooled 1-px warm dust puff emitter** (2–3 motes on strides, sprints, landings and sharp brakes). Wet paving gets one short dark ripple. | Never spawn on swing, during a blocked loop or on a surface below a bridge. |
| Beacon & horizon | Warm amber stabilizer beacon stays crisp and grounded. Active Incursion Rift in the background carries slow vertical fracture drift and pale sky contrast. | Familiar warm amber beacon anchors human space; distinct rift contrast signals the active crisis without competing with feet. | Keep horizon FX calm and atmospheric; never let rift bloom wash out foreground silhouettes. |
| Stabilizer activation (Test 03+) | Follows confirmed player interaction and resolved beacon state. | A single upward pulse aligns the amber beacon, clearing local static and opening the distress transmission from inside the rift. | Fire once per state transition; persist stabilized state cleanly on reload without replaying rewards. |

## Later sequence · Act I: The Fracture Horizon (Test 03+)

1. **In medias res arrival.** The Incursion Rift is **already visibly scarring the horizon** with stepped atmospheric haze, drifting sky fragments and low-res diagonal shafts framing the scarred outskirts.
2. **Approach & outer beacon.** Grounded footstep contact shadows, subtle 1-px dry-stone dust puffs and shadow-cooling wind grass guide the player across the bridge toward the flickering amber stabilizer beacon.
3. **First incursion skirmish.** Active threat cues follow Plan 07’s resolved simulation clock—distinct telegraph shapes, crisp 2–3 frame contact accents and clean dodge/parry readability without screen-blinding flashes.
4. **Beacon stabilization & distress hook.** Stabilizing the beacon shifts its amber pulse steady, updates the fast-travel anchor and triggers the subtitled + voiced distress transmission from an inhabited city inside the colliding world.
5. **Stronghold sightline.** Cresting the overlook reveals the walled central hub (**Lantern Bastion**) with perimeter alarm beacons active in the distance, setting up the Wuthering-Waves-style push into the hub.

## Later encounter · one shared clock

Use the resolved event from Plan 07. A warning can predict an area. A confirmed hit effect requires an accepted contact. Record action ID, phase, simulation tick, affected actor, world position, surface, result and cancellation. Consume each event once even when several colliders belong to the same character.

| Event | Read before contact | Response after resolution |
| --- | --- | --- |
| Direct pressure | Torso loads and a narrow directional shape grows toward the limit. | Brief compressed accent on the actual contact plane. A miss follows through with no victim flash. |
| Delayed pulse | Hold a broken perimeter on the affected floor. Close the gaps as the hazard activates. | A low travelling band clears immediately outside the active volume. Clip it at walls and height changes. |
| Perfect dodge | Expose the escape opening and directional body shift. | A short displaced echo follows the successful dodge. No false hit spark. |
| Parry or interrupt | A distinct contracting cue and posture indicate the opportunity. | On a confirmed parry use an inward pinch and brief recoil. On interrupt remove pending danger marks on the same tick. |
| Daze and recovery | Let posture break and the guard open. | A steady low-contrast mark displays the punish interval. A returning stance signals recovery. |
| Ultimate | Preserve hostile warning shapes through the wind-up. | Give one decisive peak and a fast falloff. Keep input, threat timing and accessible cues intact in reduced mode. |

Try a two- to three-frame contact accent and a six- to ten-frame decay at 60 fps. Test separately from gameplay duration. Prefer a localized colour change to a screen flash. Disable shake, full-screen flashes and trailing echoes in reduced mode. Keep the required border, stance and result cue. Never let cosmetic hit pause extend active ticks or delay another player’s input.

## Implementation and review

Render world effects on the same coarse grid as the geometry. Depth-test opaque boundaries. Fit the visible effect to the affected floor and record its lifetime. Reuse bounded effect instances. Clear active ones on cancel, scene change and replay reset. Under load remove distant particles, decorative glints, shafts and high-cost reflections before dropping threat cues. Avoid an unbounded light per particle.

For planar reflection trials run a separate lightweight low-res Reflection Camera **before** the main scene render (culled geometry, **no post-processing, no outlines**), mirrored via the 4×4 water-plane reflection matrix with an **oblique clip plane** to exclude underwater geometry, and sample with dual counter-scrolling distortion and flipped X (`1.0 - distortedUV.x`). Compare static colour, broad reflection and restrained distortion independently. Check occluders, cast shadows on water and the underside while moving. Measure the extra view separately from the display pass.

Review native buffers, final image, grayscale, muted playback, reduced effects and a crowded encounter. Freeze just before contact, at resolution and at the first recovery frame. QA fails if a harmless area reads as dangerous, an active area appears safe, a missed attack celebrates a hit or an occluded player becomes visible through a wall.

[Water sequence](https://www.youtube.com/watch?v=YFPH5yl_DEU&t=9s) · [Ocean ruins](https://www.youtube.com/watch?v=RU3EReALbEU&t=729s) · [Light and water](https://www.youtube.com/watch?v=HeOoNCpPrPs&t=36s). Combat cues and timing are original proposals for playtesting.

## Historical Test 02 implementation evidence · 14 December 2026

The depth copy runs after opaques and before water. Layers/04–08 and 13–15 isolate the water, mirror, cloud and shaft choices. Removing reflection reduced median process intervals by 0.156 ms and 0.107 ms across the two launches. Smaller deltas varied. Keep shafts optional.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

Compare Layers 04–08 for the river, reflection, clouds and post-outline shafts. The Clear replay disables mirror, cloud and shaft contributions. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02E implementation evidence | 17 December 2026

A reusable mesh draws the arcs, helix, rings and sparks in the scene. Three baked skin snapshots leave a fading trail. The launcher uses Q and left click or J. The second Q was accepted exactly 30 video frames after the first. The separate 120 Hz boundary test rejected tick 59 and accepted tick 60.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

The water, cloud and shaft passes run together with the cyan tide splash pool, stone dust and drifting spores. The portal races rotate while the reef spires remain fixed. See the tour and both visibility examples. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

The fixed Incursion stonework uses the existing shadow and mirror passes. See Layers for the matched neutral, light, reflection, cloud and shaft frames. Unity 6000.3.30f1 and URP 17.3.0 produced the Mono x64 player with 0 errors and 0 warnings. T01–T06 passed 12/12. Peak per-axis error reached 0.496 px in the main replay and 0.498 px in the close study. On the RX 6600 the 1,080 full-effects intervals measured 0.789 ms median, 1.103 ms p95 and 2.017 ms worst. The median was 0.079 ms above 02B. No frame exceeded 16.7 ms. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
