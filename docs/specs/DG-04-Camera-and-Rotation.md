# Camera movement, rotation and presentation

## 17 December 2026 · Test 02L terrain and camera revision

The Frontier orbit lifts over rising ground behind Io and checks clearance against the bed under crossings. The 1,400 sampled eye positions retained a minimum of 0.390 m above terrain. Very low downhill views can obscure the boots. [Camera sweep](Test02-Evidence/20261217-BlackShores-02L-Relief/After/eyes.csv).

**Dream Game · Plan 04 / 07 · Updated 17 December 2026**  
Keep the player grounded in a continuous 3D world. Use a stable elevated view with visible pixel steps on moving silhouettes, strictly matching Red Giraffe’s Nested Presentation Pass.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

## Test 02K implementation evidence · 17 December 2026

Fixed High starts at 384×216, 5× and 24 m. Free High uses 480×270, 4× and 42°. Rotation smoothing starts off. Use Esc → Settings → Video → Fixed camera angle → Off for Free. Hold the right mouse button to orbit and scroll to zoom. R returns Io to the pier. The camera now checks roofs and shards, clears the grip pivot, eases stair and edge height changes, and decays held drag through a zero-delta frame. Occlusion uses nine rays from one eye. The true eye-to-pivot fade runs from 1.10 to 2.25 m.

The 4,610-frame showcase requested −55° through +80°, recorded 142 underwater frames and 0 camera contacts. The floor guard limited the downward camera movement over rock. Actual pitch ranged from -49° underwater to +80° overhead. The +80° hold produced zero reveal. A clear-air −55° view remains unverified. The cliff approach included 58 partially faded and 98 hidden frames. The 360° yaw retained a single shadow matrix. Manual slow drag, arbitrary toggle positions and real display changes remain open.

Test 02K awaits Kurt and Antigravity’s review. Test 03 remains on hold. [Review](Test02-Evidence/20261217-BlackShores-02K/Test02K-Review.md) · [Showcase](Test02-Evidence/20261217-BlackShores-02K/Test02K-World-Animation-Camera.mp4) · [Measurements](Test02-Evidence/20261217-BlackShores-02K/Verification.json)

### Original Test 02K requirements

> **Test 02K · 17 December 2026 · Full Player Camera-Scenario Hardening (`Orbit.cs`, `Lens.cs`, `Crossing.cs`, `River.shader`, `Pigment.shader`)**
> Close all seven camera edge cases found in the Test 02J code & footage audit:
> - **Clean Underwater Camera (`eye.y < localWaterY`):** Pass `_EyeUnderwater` & `_LocalWaterY`; apply calm Red Giraffe deep-teal underwater color grading + short visibility haze (`12–28 m`), render the underside of `River.shader` as a soft translucent sky-window / Snell's window (zero inverted depth-fade or upside-down neon foam rings), and keep the camera out of hollow rock beneath the elevated tidepool.
> - **Complete Camera Obstacles (`Orbit.cs` line 18):** Include `1 << Site.Roof` (Summit Glass Conservatory & Portico) and `Incursion` monolith colliders so the lens never slices half-inside glass domes or giant shards (while keeping outside-looking-in `_OcclusionOpen` canopy fade smooth).
> - **Smooth Floor-Pitch Recovery, Stair Vertical Damping & Smooth Slow RMB Drag (`Orbit.cs`, `Crossing.cs`):** Smooth `back.y` pitch recovery (`SmoothDamp`) when orbiting across a ledge edge while pitched `< 0°` (zero 1-frame downward whip); damp tiny stair/stepping-stone vertical hops on Free `focus.y` while tracking jumps/falls instantaneously; softly decay `angularSpeed` across single zero-delta mouse poll frames while `dragging == true`.
> - **Earlier True-Distance Io Proximity Fade (`Orbit.cs`, `Lens.cs` line 90):** Compute `_IoFade` from true `Vector3.Distance(eye, pivot)` over `1.10 → 2.25 m` and clamp `slide` so Io's close-up head never pops into the lens (`0:20` in 02J showcase).
> - **Safe Climb/Hang Pivot Clearance & Overhead `+80°` Occlusion Fix (`Orbit.cs`, `Lens.cs` lines 92–105):** Push `pivot` cleanly clear of overlapping rock buttresses during `WallClimb`/`LedgeHang`; stop mutating the outer `eye` direction inside the 9-ray occlusion loop and raise the lowest ray to `+0.42 m` so steep `+80°` overhead pitch never falsely triggers Io's rose-ivory occluded silhouette on stairs/slopes.
> - **Clean `Fixed ↔ Free` Transition:** Clamp/orient initial Free switch safely clear of immediate wall burial.

## Measured Test 02I results | 17 December 2026

[Play 02I](Test02-Evidence/20261217-BlackShores-02I/Play-BlackShores-02I.cmd) · [Showcase](Test02-Evidence/20261217-BlackShores-02I/FreeCam-Fidelity-Showcase.mp4) · [Proof sheet](Test02-Evidence/20261217-BlackShores-02I/FreeCam-Parity-And-Volumetrics-Proof.png) · [Tour](Test02-Evidence/20261217-BlackShores-02I/Archipelago-Tour.mp4) · [Verification](Test02-Evidence/20261217-BlackShores-02I/Verification.json) · [Review](Test02-Evidence/20261217-BlackShores-02I/Test02I-Review.md)

Free High uses a 42° perspective at 480 × 270 with 4× point sampling. Medium uses 384 × 216 and Low uses 320 × 180. Rotation smoothing defaults to Off. Subtle filters the moving color input before palette mapping. In 30 sampled Free stills, the maximum byte difference from 4× point expansion outside the top 100 HUD rows was 0.

The cliff approach reached a 0.65 m arm. The pivot shifts forward when clearance is shorter than the minimum arm. Io fades with a 4 × 4 Bayer pattern from 1.55 m to 0.95 m, including the hidden silhouette. The recording shows 30 partial frames and 77 fully hidden frames. A scan of three rows per cliff frame found at most 0 red samples out of 480 per row during full fade. The 1.55 m onset follows the latest brief and supersedes the earlier 1.35 m trial.

One bordered 1080p run on the RX 6600 measured 960 intervals per mode after 64 settling frames each. Median times were High 1.615 ms, Medium 1.154 ms, Low 1.112 ms, FreeHigh 1.694 ms. The longest interval was 6.905 ms. None reached 16.7 ms.

Kurt and Antigravity should judge moving foam, shaft contrast, distant detail during fast turns and pull-in near other walls. Manual mouse capture, display and cap switching, fullscreen pacing, other GPUs and every collision route remain unverified. Test 03 requires separate approval.

## Original Test 02I requirements

> **Test 02I · 17 December 2026 · Free-Camera Fidelity & Physics Correction (Fix Inverted Free-Mode Shadows + World-Locked Water + Real Volumetric Raymarch + Distant Silhouette Clarity + No Io-Cloak Clipping)**
> Fix all 5 visual/physics bugs exposed by Kurt's Test 02H Medal recording & side-by-side Fixed-ON vs. Fixed-OFF screenshots:
> - **Fix Inverted Shadows & Meadow Blackout (`Orbit.cs`, `DepthAndSun.hlsl`):** Eliminate the double Y-flip (`GetGPUProjectionMatrix(..., true)` + `sp.y * -.5`) AND non-shadow-caster grass/trim depth pollution in `sunView` that turned sunlit meadows/bridges dark and striped stairs in Free Mode! Free Mode and Fixed Mode MUST produce **identical sunlit brightness, shadow direction, and clean stair surfaces** at the same camera angle!
> - **Fix Camera Clipping Inside Io's Cloak (`Orbit.cs` line 54):** Enforce safe collision clearance and smoothly Bayer-dither fade Io whenever `arm < 1.35 m` so the camera NEVER flashes solid red/black cloak faces across the screen!
> - **Crisp Distant Silhouettes, Smooth Motion & Anti-Breakup (`Lens.cs`, `Surface.hlsl`, `Pigment.shader`, `Preferences.cs`):** Upgrade Free Perspective `High` to **`480×270` (`4×` exact integer @ 1080p, `+56%` pixel density)** + tighter cinematic **`FOV = 42°`** (keep Fixed `ON` at exact `384×216` `5×`); collapse distant *Ashen Bloom* speckles & tiny emissive glints (`> 24–45 m`) into calm painterly base tones; separate distant slate-indigo architectural silhouettes (`#3B486B`/`#546582`) cleanly against a brighter misty horizon sky (`#A3B8CC`/`#D0E0EC`); make `Pigment.shader` inner-crease tie-breaker rotation-invariant (`dot(normal, sunDir)`) and exclude stair treads/risers from noisy crease strobing; default **`Rotation Smoothing` to `Off`** (and run optional `Subtle` strictly pre-quantization so pixels never smear off-palette!) paired with buttery angular damping.
>
> **Historical Test 02H · 17 December 2026 · Dual-Mode Camera (`Fixed Camera Angle: ON / OFF`) + Top-Right Settings Menu (`Video` / `Audio` / `Controls`) & `Low` / `Medium` / `High` Graphics Presets**
> Keep our exact proven fixed-angle Red Giraffe orthographic camera (`30° yaw / 40° pitch`, `384×216`, `<= 0.50 px` residual) as **`Fixed Camera Angle = ON` (default)**, and add a live toggleable **`Fixed Camera Angle = OFF`** mode providing **Wuthering Waves / Roblox-style 360° Right-Click-Hold Free Orbit Camera** inside the same crisp native pixel pipeline:
> - **Top-Right Settings Menu (`Resume` / `Settings` / `Exit`, native display resolution strictly outside world pixelation):** Always-visible top-right button (+ `Esc` toggle) pausing simulation while open, with live preview behind the translucent panel across `Video` (`Low`/`Medium`/`High` graphics presets, `Fixed Camera Angle ON/OFF`, Window Mode, Frame Cap), `Audio` (Master/SFX/BGM sliders + Mute), and `Controls` (interactive key rebinding + Reset Defaults + Free-Camera Sensitivity & Invert Y).
> - **Free Orbit Camera (`Fixed Camera Angle = OFF`, True Roblox / Wuthering Waves 3D Perspective `FOV ~50°`):**
>   - Cursor stays free during normal exploration; **holding Right-Click (`Mouse1`)** temporarily locks/hides the cursor (exact Roblox behavior so you can spin infinitely without hitting screen edges, restoring cursor on release) and orbits smoothly **360° yaw** and **full vertical pitch (`-55°` below character looking UP when jumping, on a cliff, or underwater ↔ `+80°` straight overhead!)** around Io's torso pivot; **Scroll Wheel** smoothly zooms distance (`4.5–16.0 m`, default `~9.5 m`).
>   - **Camera-Relative Movement & Spring Collision:** `WASD` moves strictly relative to live horizontal camera yaw (`Quaternion.Euler(0, lens.LiveYaw, 0)`); `SphereCast` pull-in keeps the camera smoothly outside solid cliffs/ground (sliding along flat ground when standing on land while allowing true upward look-angles beneath Io off cliffs, mid-air, or underwater!).
>   - **4 Red Giraffe Anti-Glitch Stabilizers + Full Pipeline Compatibility (`Pigment.shader`, `River.shader`, `Lens.cs`, `Silk.cs`):**
>     1. **World-texel stabilized directional shadows** (eliminates boiling/crawling shadow static during 360° spin),
>     2. **Universal `EyeDepth(raw)` + distance-scaled anti-strobe outline bias + sky-depth exclusion** (`unity_OrthoParams.w > 0.5 ? LinearDepthToEyeDepth(raw) : LinearEyeDepth(raw, _ZBufferParams)` so outlines, cliff brows, 5-layer water depth/refraction/foam, cloud shadows, and god rays work cleanly in BOTH modes without distant edge strobe or sky outlines!),
>     3. **Smooth angular damping** eliminating raw mouse micro-jitter across texels,
>     4. **Optional `Rotation Smoothing` toggle (`Off` / `Subtle`, default `Subtle`)** in `Video` Settings — motion-gated subtle softening *only* during active rotation velocity, snapping back to 100% razor-crisp pixels the instant rotation stops! Plus perspective-synced `Reflect()` planar reflections, live camera-basis particle billboards, and a CIELAB-quantized Black Shores atmospheric sky gradient + soft distance sea-horizon haze!
>
> **Historical Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Use elevated third-person orthographic follow over real 3D geometry. Compare widths first, grids second (`240×135` @ `8×` vs. `192×108` @ `10×` at 1080p) and layer passes last. Keep yaw fixed for the clean take. Record camera orbit separately.

## Camera contract

<!-- 02H status -->
**Test 02H | 17 December 2026. Ready for Kurt and Antigravity to review. Test 03 remains on hold.**

Double-click [Play-BlackShores-02H.cmd](Test02-Evidence/20261217-BlackShores-02H/Play-BlackShores-02H.cmd) for the Windows x64 Mono player. Esc opens the pause menu. Go to Settings → Video and turn Fixed camera angle off to orbit with right mouse and scroll. Default settings use Fixed and High. The player stores input, video and audio choices in Player/Shoals-02H.json.

[Review](Test02-Evidence/20261217-BlackShores-02H/Test02H-Review.md) · [Verification](Test02-Evidence/20261217-BlackShores-02H/Verification.json) · [Tour](Test02-Evidence/20261217-BlackShores-02H/Archipelago-Tour.mp4) · [Showcase](Test02-Evidence/20261217-BlackShores-02H/Camera-And-Settings-Showcase.mp4) · [Proof](Test02-Evidence/20261217-BlackShores-02H/Camera-And-Quality-Proof.png)

The Unity report recorded zero build errors and warnings. All 67 gameplay checks and 16 menu and camera checks passed. The 54-stop fixed tour measured 0.500 px peak per-axis compensation error, 0 sky gaps and 32/32 palette matches. In the raw world buffers before the native menu overlay, 0 of 5167 guarded world frames differed from 02G (0 pixels).

The showcase measured 360.96° around a stationary pivot with one observed shadow projection matrix hash. Softening measured 0.000 on stop. The lowest camera position was 1.19 m below Io's root. Simulation ticks stayed fixed across 424 paused frames, with zero attacks. The dash reached 4.40 m and six ghost poses.

One bordered 1080p pass used 960 measured intervals per mode after 64 settling frames. Median / worst in milliseconds were High 1.228 / 6.838, Medium 0.827 / 1.318, Low 0.834 / 2.245, FreeHigh 1.435 / 2.755.

Pending review covers manual cursor lock and release, actual fullscreen and cap switching, collision on unsampled routes, and visual crawl during fast turns. The audio controls persist and master volume and mute drive the listener. Authored SFX and music remain future work.

The optional orbit uses a 1.15 m pivot, 50° perspective, 4.5–16 m zoom and requested pitch from −55° to +80°. Ground support can limit the effective pitch. The free-mode light view spans 80 m at 2048 texels, aligned to light-space cells. The fixed path retains guarded orthographic compensation. These are implementation settings.
<!-- /02H status -->

Test 02 uses orthographic follow, fixed yaw, fixed pitch, no automatic zoom and a player who can turn freely. A character turn preserves the screen’s compass. Reserve camera orbit for an isolated experiment. Select the lens by how much approach and landing are visible, the projected leg gap and the readability of the drop to the water.

| Trial | Starting setting | What to inspect |
| --- | --- | --- |
| Orientation | From southwest looking northeast, horizontal forward 30° east of north (or 45° isometric test). Pitch 40° downward. | An eastbound character moves right and upward. Wide open-world road, masonry, river drop and distant atmospheric incursion horizon read together. |
| Framing (Red Giraffe Scale) | **22 m and 26 m** visible horizontal width at 16:9 (keep 14 m as a diagnostic comparison toggle only). Begin 0.8 m above the support under the player. | Matches Red Giraffe’s `Riding Horse Animation.mp4` / `Map Showcase.mp4` scenic sweep: a 1.75 m character spans **~10–14% of frame height** (`13–19` native px), eliminating cramped diorama feel and boxy close-up joints. |
| Grid A | **240 × 135** enlarged **8×** at 1080p | Matches Red Giraffe’s measured *Riding Horse* & *Train Valley* pixel block size. At 24 m width one texel spans 10.0 cm; a 1.75 m character projects to ~13–14 native pixels. |
| Grid B | **320 × 180** enlarged **6×** at 1080p | Matches Red Giraffe’s *Volumetric Lighting* Inspector grid. At 24 m width one texel spans 7.5 cm; a 1.75 m character projects to ~18 native pixels (keep `192×108` as an optional diagnostic). |

Compare widths with one grid first. Fix width and replay across grids next. Pick the coarseness that matches the approved frame. Hold it fixed while grading. These are engineering trials, independent of the source still’s exported dimensions.

## Follow and compensation

1. Resolve gameplay and collision. Interpolate the accepted character root. Use the support height under the character with gentle vertical following on stairs. Discard gait bob, hair, leaning, flinches and cloth from the follow target.
2. Begin with direct horizontal follow. Compare light damping in a separate run if the stop feels abrupt. Keep one stable offset during a reversal. Test a small velocity lead only if the landing remains hidden. Cancel the lead smoothly when blocked. Settle exactly when still.
3. Define the desired continuous camera centre D after framing and bounds. Project D onto camera right and up relative to one stable world origin (build the projection from a rotation-only world basis rather than a previous-frame `worldToCameraMatrix` that carries prior snapped position). With visible width W and native width N, use q = W/N (equivalently `(orthographicSize * 2f) / targetHeight` at matching aspect). Round both projected components to multiples of q, preserving depth along the view axis. Call the snapped position S. Only the render camera moves to S.
4. Render at a shared low resolution with colour, depth, normals and relevant world effects aligned on the Scene Camera (post-processing active). Allocate one guard texel on each side. For nominal N × H render (N+2) × (H+2) at width W × (N+2)/N. Preserve q vertically and horizontally. Never stretch the guard into the view. Present that Render Texture on a perpendicular quad viewed by the high-res `MAIN CAMERA` with post-processing disabled and 0 extra render passes.
5. In output coordinates with positive Y downward, translate the displayed image by the right and negative up components of (S−D) divided by q, multiplied by integer scale and rounded to output pixels. Crop after translation. If offsetting sampling coordinates, reverse that displacement. Verify both signs on a fixed post. Recompute inverse mapping for picking and HUD anchors with letterboxing, crop and offset included.
6. Preserve native-resolution UI. Use integer scale with centred margins where the display permits. Record separate behaviour for smaller displays and fractional fallback. Reset the camera history, lead and residual together on spawn, warp, resolution changes and scene cuts.

**Diagnostic example.** At 10×, a snap 0.3 texel right of the desired centre places the post 3 display pixels left. Move the presented image 3 display pixels right. A stationary marker tests translation. Inspect the rasterized silhouette separately for changing coverage. Never transfer the shift to a collider.

## Rotation, obstruction and comfort

- **Character yaw.** Take input in the camera’s ground basis. Preserve analogue magnitude, clamp diagonal input and remember the last reliable facing at rest. For a sharp reversal blend the weight transfer and pivot. Combat may own facing during a committed interval. Keep movement and hit tests in world space.
- **Camera rotation study.** In a separate duplicate replay compare a fixed view, a deliberate 45° orbit and a return to the start around a stationary foot anchor. Test slow and brisk rotation, then movement during rotation. Rebuild the right/up basis each frame. Check the projected post, distant roof, reeds, diagonal curb and stair noses. Snapping translation alone cannot stabilize changing orientation. Keep the fixed view if rotation adds distracting crawl or loses the route.
- **Occlusion (Updated 17 December 2026 — ZERO Hard-Popping Roofs!):** **STRICTLY FORBIDDEN:** Hard-toggling roofs/walls to `ShadowCastingMode.ShadowsOnly` in 1 frame (looks ugly and breaks 3D solidity). Instead use a **Smooth Dual-Layer Red Giraffe 3D Pixel Occlusion System**:
  1. **Always-Solid Geometry + Smooth Occluded-Character Silhouette (`ZTest Greater`):** Keep walls, arches, pillars, cliffs, and coastal pines 100% solid and visible; render a smoothly eased (`~0.20 s` in / `~0.24 s` out) crisp low-res pixel-aligned see-through character silhouette (`#A8F6FF` / `#EEF5FA` tint + rim) whenever any part of Io is behind geometry.
  2. **Smooth Bayer 4×4 Pixel-Dithered Local Canopy Cutout (`~0.28 s` ease):** For large overhead canopies directly over the player (e.g., Summit Conservatory roof, covered pier portico), smoothly animate a localized screen-space circular **Bayer 4×4 ordered-dither window** locked to the low-res pixel grid centered on Io — keeping the canopy’s outer eaves, structural ribs, pillars, and cast shadows completely intact while revealing Io cleanly underneath!
- **Comfort.** Default to no shake in exploration. Later impacts may use a small decaying presentation offset within the guard budget. Offer a zero-shake setting. Preserve aiming, hit timing, contrast and the next action. Never force an orbit to sell a hit.

## Replay and pass criteria

Use Plan 03’s six-second trace. Capture snap only and compensated versions at the chosen width plus a continuous control if practical. Add a slow diagonal, reverse, wall slide, stair stop, stationary turn and a 10-second idle. For a projected reference marker target at most 0.5 output pixel error **per axis** against the continuous projection under integer enlargement. Record maximum and timestamp. Check separately for exposed borders, persistent drift, stepping on stops, picking offsets and missing feet. Measure frame times without recording. Report warm-up, three runs, median, p95 and worst interval, with optional passes individually toggled.

[Camera translation at 3:55](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=235s) · [Compensation at 5:41](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=341s) · [Rotation example at 7:23](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=443s) · [Rotation trials at 7:43](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=463s). These references motivate the tests. The projection convention, offsets and tolerances above are Dream Game specifications.

## Historical Test 02 implementation evidence · 14 December 2026

The 14 m, 240×135 trial reduced maximum X/Y projection error from 3.9883/3.9751 px to 0.4990/0.4955 px. At 192×108 the compensated result was 0.4990/0.4956 px. No guard excursions. Check Orbit separately for exposed scenery and pixel crawl.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

The four widths and grids stayed within 0.497 output px per axis on the six-second trace. The trial starts at 26 m and 320×180. F preserves 14 m for comparison. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02E implementation evidence | 17 December 2026

Two 1080p60 takes cover 433,782,940 guarded samples with no missing surfaces and a maximum 0.500 px per-axis error. All 30 sampled pre-encode RGB frames matched the direct Unity output byte for byte. The live player retains the canopy cutout and occluded silhouette. No number-key views are exposed.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

Live rendering is locked to 24 m at 384 × 216 with a 386 × 218 guarded grid and 5× presentation at 1080p. A separate depth-tested mask reveals hidden fragments over solid architecture. A 4 × 4 Bayer cutout opens locally in overhead panels. The ribs, eaves and shadow pass remain solid. Peak tracked-point error measured 0.4994 px X and 0.5000 px Y. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

The approved 26 m / 320 × 180 view retained fixed 30° yaw and 40° pitch. Main camera beacon error peaked at 0.49425 px X and 0.49581 px Y. Zero guard failures. The motion inspection uses 5 m only. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
