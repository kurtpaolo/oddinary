# Character animation, environment motion and physics

## Test 02L implementation evidence · 17 December 2026

[Movement and Maps](Test02-Evidence/20261217-BlackShores-02L/Test02L-BadassAnim-And-MapSwitch.mp4) · [Review and fixes](Test02-Evidence/20261217-BlackShores-02L/Test02L-Review.md) · [Measured results](Test02-Evidence/20261217-BlackShores-02L/Verification.json)

The 120 Hz gait filters stride and weight continuously. The walk segment peaked at 1.565° hip roll. The action reel recorded 13° bank, 64.872° head lead, six simultaneous echoes, four needle attacks, a tucked flip and ground pierce. Direction-normalized coiling torque reached −60.92°, −61.72°, −61.92° and −60.02° in attack order. These values measure the pose controller. The rig and 24 cloak links retain the same physical dimensions. All sampled arm and leg reach ratios stayed under 0.98.

The 17% release occupies about three 60 Hz frames on the short cuts, about four on the thrust. Kurt and Antigravity should judge whether the shorter snaps and the hand silhouette under the cloak read clearly. Test 03 remains on hold.

**Dream Game · Plan 03 / 07 · Updated 17 December 2026**  
Direct one human-scale character and a responsive open-world environment. Keep physics continuous while the picture remains coarse.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

> **Test 02L · 17 December 2026 · Wuthering-Waves-Inspired Walk/Sprint, Heavy Effort-Driven Sword Slashes & Zero-Wiggle Badass Martial Poise (`Io.cs`, `Gesture.cs`, `Walker.cs`, `Silk.cs`)**
> Fix the robotic/wiggling walk, wide arm-splay, and weightless/anticipation-free sword swings diagnosed in Test 02K (`Io.cs:299` unsmoothed binary `feet[0].planted ? -1 : 1` hip/spine/twist snapping, `Gesture.cs:80` `±0.44 m` wide chicken-arm splay, and `Io.cs:281` tiny `14%` blink-and-you-miss-it slash anticipation):
> - **NEVER Shrink Io's Crisp `1.64 m` / `~25 px` Silhouette Quality:** Keep Io's exact screen detail budget, crisp 1-px dark outer silhouette border, bright ivory twin-horned mask, bold crimson bell-cloak, silver needle, and dark under-foot contact shadow intact so she NEVER blends into the map at idle! Fix human-to-world scale by scaling trees (`8.5–15 m`), gates (`4.5–7.5 m`), and world landmarks UP around her!
> - **Wuthering-Waves-Inspired Walk & Sprint (Sleek, Regal, Predatory — ZERO Goofy Waddling!):**
>   * **Idle (Composed Hunter Stance):** Grounded, calm asymmetric warrior poise (zero side-to-side `Sin(clock*1.49)` hip wobble!), slow confident breathing (`±0.012 m`), **arms held sleekly inside/beside the crimson cloak silhouette (`x ≈ ±0.16–0.20 m`)**, sharp confident gaze, lively breezy cloak ripple.
>   * **Walk (Poised Wuthering Waves Stroll — ZERO Wiggle!):** Smoothly low-pass-filtered tiny hip shift (`<= 0.012 m`, NEVER binary `-1/+1` snaps!), tall composed posture, disciplined `±4–6°` torso counter-rotation (NOT `37°`!), natural close-to-body arm swing (`x ≈ ±0.18–0.21 m`, tucked elbows), rock-steady head looking forward.
>   * **Sprint (Agile Wuthering Waves Resonator Sprint):** Sleek `20–26°` athletic forward lean, smooth inward corner banking (`10–14°`), light nimble high-cadence strides, **right hand angled sleekly back/poised near the blade hilt while the left arm drives tightly forward-back close to the ribs**, crimson cloak streaming flat behind her like a war banner!
>   * **Brake & 180° Reversal:** Low-center-of-gravity athletic **combat slide-stop** (bent knees, composed straight back, cloak snapping forward, dust spark) + crisp head-lead pivot — zero flailing!
> - **Heavy, Effort-Driven Sword Slashes (`attack 1–4` — Real Power & Readable Anticipation While Staying Snappy!):**
>   * **Readable Coiled Wind-Up (`~22–28%` of clip):** Drop pelvis `6–9 cm` into a planted martial lunge, visibly torque hips & shoulders **`-45° to -65°` BACK behind the strike**, draw the silver needle far back across/behind the shoulder with a crisp glint along the edge, and brace the off-arm forward to telegraph power!
>   * **Explosive Full-Body Effort Snap (`~14–18%`):** Drive force from the planted rear foot → violent hip uncoil → chest whip → full-arm sword extension (`-65° → +115°` in ~4–5 frames!) paired with bold multi-layered slash ribbons & directional sparks!
>   * **Committed Power Follow-Through & Micro-Hold:** Briefly accent the **full-commitment extended impact pose** (`3–4` frames of felt weight — sword fully driven past the opposite hip/shoulder, cloak whipping violently from rotational torque, off-arm countering recoil), then smoothly recover (always cancelable into the next combo hit, Dash, or Jump!). Hit 3 (*Astral Finisher*) coils deeply, explodes into a lunging thrust with dual shockwave rings + impact pause, and finishes with a badass back-sheathe flourish!
> - **Aerial, Dash & Ground-Slam:** Keep Test 02K’s awesome 3-point crouch Ground-Slam and 6-ghost Dash, while sharpening Jump into an iconic anime aerial pose (leading knee driven up, trailing leg angled back, arms purposeful — NOT `±0.69 m` T-pose spread!) and tightening the Double-Jump Front Flip (preserving `<= 98%` bone-length invariant).

## Test 02K implementation evidence · 17 December 2026

Io shifts weight during idle, counter-swings the arms, rolls through foot contact and banks into turns. The head leads reversals. Skids carry the cloak forward. The second jump accelerates through the tuck and opens before landing. The attack sequence uses a coil, wrist snap, short hold, overshoot and settle. The slam adds a two-hand draw, dive, low brace, expanding cloth and needle pull.

The showcase reached 15.75° of bank, six dash ghosts, all five attacks and 15 roll frames. The largest sampled limb reach across the movement and showcase traces was 97.999%. The retained tick-10 plunge sample is −20 m/s. The following dry dive reaches −22 m/s. The living idle measured 25 and 24 pixels. The image check now allows 25 ± 1 pixels for pose changes. Review hand contact, heel plants, cloth clearance and perceived impact in motion.

Test 02K awaits Kurt and Antigravity’s review. Test 03 remains on hold. [Review](Test02-Evidence/20261217-BlackShores-02K/Test02K-Review.md) · [Showcase](Test02-Evidence/20261217-BlackShores-02K/Test02K-World-Animation-Camera.mp4) · [Measurements](Test02-Evidence/20261217-BlackShores-02K/Verification.json)

### Original Test 02K requirements

> **Test 02K · 17 December 2026 · 12-Principles Human Biomechanics & High-Impact Stylized Physics Animation Overhaul (`Io.cs`, `Gesture.cs`, `Walker.cs`, `Tides.cs`, `Silk.cs`)**
> Eliminate stiff/robotic statue poses (such as frozen arms during Idle/Walk/Run/Jump/Fall, static unrotated pelvis, flat `SmoothStep` attacks, and stiff jump/fall limbs) by applying **real human biomechanics + Disney’s 12 Principles of Animation** (Anticipation, Squash & Stretch, Arcs, Follow-Through & Overlapping Action, Slow-In/Slow-Out, Secondary Action, Exaggeration, Weight & Balance) across EVERY character state — while preserving the `<= 98%` bone-length invariant and all 67 traversal checks:
> - **Living Full-Body Idle (`Io.cs`, `Gesture.cs`):** Asymmetric contrapposto stance (subtle hip weight shift onto one leg, gentle knee unlock on off-leg), layered breathing rhythm (pelvis/ribcage rise, shoulder settle, subtle head poise & occasional attentive look/scan, breezy 24-bone cloak ripple, live relaxed arm poise instead of frozen stick arms).
> - **Real Human Walk, Sprint, Turn-Banking & Brake (`Io.cs`, `Gesture.cs`, `Walker.cs`):**
>   * **Full Contra-Lateral Arm Swing** scaled to speed (relaxed natural swing on walk, athletic pumping elbows on sprint — driving out of `Gesture.cs` whenever not attacking/climbing/swimming!).
>   * **Pelvic Biomechanics:** Real lateral weight shift over the planted foot, subtle swing-side pelvic drop/roll, hip-vs-ribcage counter-rotation (`pelvis yaw` opposing `spine yaw`), and **inward turn banking (`8–18°` body roll into corners)** when carving arcs at speed!
>   * **Foot Roll Articulation:** Real heel-strike toe-up pitch → mid-stance flat load → energetic toe-off ankle extension.
>   * **Weighted Start, Brake Skid & 180° Pivot:** Brief forward weight-drop anticipation on start; sharp **heel-dug brake skid** on sudden stop (torso leans back against momentum, off-arm counters, cloak whips forward past Io from inertia before settling, dust burst); **head-leads → shoulders → hips** snappy 180° pivot reversal!
> - **Dynamic Aerial Physics — Jump, Double-Jump Front Flip, Freefall & Heroic Landing (`Io.cs`, `Gesture.cs`, `Walker.cs`, `Silk.cs`):**
>   * **Jump Launch & Apex:** Snappy crouch-to-triple-extension launch stretch (arms & needle driving upward, upward cloak drag) → buoyant apex hang pose as `vertical` crosses `0` → dynamic accelerating freefall stance (knees drawn & angled for landing, arms spread for air balance, cloak streaming violently upward, subtle head look down toward landing zone).
>   * **Conservation-of-Momentum Double-Jump Front Flip:** Explosive launch burst + wind ring → rapid **tight mid-air cannonball tuck** (fast peak angular velocity!) → dramatic **mid-air untuck / arm-and-cloak flare** slowing the spin cleanly into the fall pose (far cooler than flat uniform `SmoothStep` spinning!).
>   * **Weighted Landing & High-Drop Roll:** Velocity-scaled knee/hip squash & arm counterbalance on normal drops, smooth spring rebound to idle; high drops (`> 2.8 m`) snap into an athletic tucked shoulder-roll with dust arc and radial cloak bloom!
> - **1,000,000× Cooler Stylized Combat & Ability Animations (`Io.cs`, `Gesture.cs`, `Silk.cs`, `Walker.cs`):**
>   * **`Q` Astral Thread Dash:** Deep sprinter-block coil (`0.03 s`) → razor-streamlined aerodynamic horizontal torpedo stretch (needle aimed dead-forward, off-arm swept cleanly back, cloak pinned tight like a comet) with **6 pose-accurate fading ghost afterimages** → athletic heel-dug power-skid finish with forward cloak whip & spark dust!
>   * **3-Hit Needle Combo & Dash-Strike (`attack 1–4`):** Replace uniform `SmoothStep` swings with **snappy non-linear Anticipation → Whip-Snap Acceleration (fast-in/slow-out) → Brief Impact Accent Hold → Follow-Through Overshoot & Stylish Needle Settle**: full hip-to-shoulder-to-wrist kinetic chain torque, dynamic off-hand counter-balance, dramatic stepped footwork, and crisp weapon wrist-whip lag!
>   * **Silksong Needle Ground-Slam (`attack == 5`):** Make it unforgettable — (1) **Dramatic Mid-Air Inversion Hang (`~0.10 s`)** with slight apex hang-pop, body arching & flipping the needle straight point-down with BOTH hands locked on the haft, cloak blooming inverted, bright needle-eye flash; (2) **Supersonic Aerodynamic Spear-Plunge (`-22 m/s`)** with compressed dive silhouette, violent upward cloak flutter & vertical wind shear streaks; (3) **Heavy 3-Point Heroic Ground-Pierce Impact** with crisp impact squash/recoil, off-hand slammed into stone for stability, cloak exploding radially 360° before settling under gravity, **unnatural winding wind-ring shockwave + radial dust burst + spiraling wind arcs**, and a **weighted stylish needle-pull recovery**!
>   * **WallClimb, LedgeHang, Mantle & Real-Physics Swim:** Weight-bearing hip shifts, reaching shoulder extensions, and muscular pull-over momentum on `WallClimb`/`LedgeClimb`; fluid full-body undulation, real kicking hip roll, and high-arc dolphin/breach launch pose on `Swim` & `Water-Breach Jump`!

> **Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Save the six-second trace and measured contacts. Check frame 135 at mid-deck, frames 210–239 on the steps and frames 270–314 during the planted turn toward the beacon/active incursion vista. Keep the input trace identical across camera and grid trials, and expose live WASD + sprint movement for hands-on review.

## One shared rehearsal

**Test 02** uses a pre-roll and a six-second take. Record 360 presented frames at 60 fps. Start centred on the walking lane. The mapped times are trial targets shared by Plans 04–07. Save the input trace and actual root positions. Never teleport to a mark to hide a collision failure.

| Time at 60 fps | Root position east of the west bridgehead | Action |
| --- | --- | --- |
| 0.00–1.00 s · frames 0–59 | −2.4 to 0 m | Enter already walking from the shade. Pass the post without touching its base. |
| 1.00–3.50 s · 60–209 | 0 to 6 m | Cross in open light. At 2.25 s the root is at the centre, 3 m. Read the stride against the deck. |
| 3.50–4.00 s · 210–239 | 6 to 7.2 m | Ascend three shallow rises over a 1.2 m run. Capture the landing foot. |
| 4.00–4.50 s · 240–269 | 7.2 to 7.8 m | Brake evenly from 2.4 m/s to rest. Let weight catch up over the leading foot. |
| 4.50–5.25 s · 270–314 | Hold 7.8 m | Plant, glance back and turn about 135° toward the bell. Keep camera yaw fixed. |
| 5.25–6.00 s · 315–359 | Hold 7.8 m | Let the bag and cape settle while the head holds the look. |

## Character performance (Test 02D · True Hornet Proportions, Instant Visibility & Zero-Stretch Gait)

**No rigid Roblox box-stacking, NO rubber-stretched "Enderman" legs, and NO overly long stilt legs.** For Test 02D, refine Kurt’s **Hollow Knight: Silksong (Hornet)-inspired default sample character** (retaining the `0.32 m` radius / `1.75 m` capsule for `T01–T06` collision continuity while matching a ~`1.64 m` visual rig with true Hornet proportions — **~40% tall upright twin-horned mask, ~40% deep sweeping 8-lobe crimson bell-cloak, ~20–25% short agile exposed dark legs**):
- **High-Detail 3-Shape Skinned Silhouette (`SkinnedMeshRenderer`):**
  1. **Tall upright twin crescent-horned ivory mask** (`Y 1.08–1.66 m`, `#FFF7DF` lit / `#DEDBB6` shaded, crisp negative-space V/U horn notch, bold deeply recessed dark almond eyes angled for 3/4 views, and a **midnight `#101529` neck/collar shadow band** separating mask from cloak).
  2. **Deeper, fuller 8-lobe fluted crimson bell-cloak** (`Y 1.04 m` collar sweeping down to **`Y 0.38–0.44 m`**, `#DF3648` / `#9A2137` / `#482539` + dark `#101529` under-lining) with 24 damped spring bones (`8 lobes × 3 links`) showing **lively breezy ripple at idle (`±8°–12°`)**, backward walk/sprint billow, **radial jump flare + falling upward lift**, and **delayed rotational whip on sharp turns/dashes**.
  3. **Short, compact agile dark lower limbs (`#101529`):** **`HipY ≈ 0.56 m`**, **`Femur ≈ 0.275 m`**, **`Tibia ≈ 0.265 m`**, **`Ankle ≈ 0.055 m`** (total `~0.595 m` — 30% shorter than Test 02C's `0.853 m`, exposing only `~0.34–0.38 m` beneath the cloak hem) + crisp diagonal silver needle/lance with open oval eye-pommel extending past the cloak silhouette + grounded dark under-foot contact shadow pad.
- **Anti-Camouflage Readability:** Apply a crisp **1-px dark outer silhouette border (`0.68–0.78` blend toward `#101529`) strictly on the character's outer depth jump** (replacing Test 02C's invisible `0.045`), lively idle breathing (`±0.018 m`) + subtle poise sway (`±4°`), and higher character pixel density via **`384×216` (`5×` @ 1080p) at `24 m`** (`~26` native px tall / `220+` character pixels — compared against `26 m / 384×216` and `22 m / 320×180`).
- **Hard bone-length invariant:** The ankle/foot bone MUST stay rigidly within `<= 0.98 * (femur + tibia)` of the hip joint (`kneePos + tibiaDir * tibiaLength`). Never teleport `foot.position` to an out-of-reach stride target.
- **Real Ledge-Hang, Climb-Up, Outward Drop/Jump & Vertical Fall Physics (Test 02E · Confirmed 17 Dec 2026):**
  - **NEVER trap the player behind invisible walls at cliff edges!** Measure actual drop height `Δy` ahead of the player:
    * Small step-downs (`Δy ≤ 0.65 m`): smooth step-down / brief drop onto lower surface with landing cushion.
    * Real cliff/terrace edges (`Δy > 0.65 m`): walking/sprinting off automatically transitions smoothly into **`LedgeHang`** (character faces cliff wall, hands hook cleanly onto the exact 3D `ledgePoint` & outward normal, torso hangs `~1.05 m` below rim, legs dangle gently under gravity, crimson cloak hangs vertically!).
    * **From `LedgeHang`:**
      - Press `WASD` **inward** (or `Space` neutral/inward) → snappy **`LedgeClimb` mantle (`~0.32 s`)** hoisting smoothly back onto the top edge with cloak flare.
      - Keep holding `WASD` **outward away from the ledge (`~0.28 s` deliberate push-off hold with visible lean-back anticipation)** → releases cleanly into real **`FreeFall`** (`-18 m/s²` gravity, 8-lobe crimson cloak billowing sharply upward from air updraft, dynamic leg tuck)!
      - Press **`Space` outward** (or **`Q` Dash** away from ledge) → crisp **Ledge Leap / Kick-Off Jump** (`+4.2 m/s` vertical + outward arc) directly into Jump → Fall!
      - Pressing sideways along a continuous ledge smoothly **shimmies** along the rim.
    * **Mid-Air Ledge Grab:** Jumping or falling next to a ledge rim (`0.4–1.5 m` above feet) automatically catches into `LedgeHang`.
    * **Landing & Deep-Water Rescue:** Moderate drop (`0.65–2.8 m`) = crouched cushion + dust/splash puff; High cliff drop (`> 2.8 m`) = **dynamic acrobatic forward landing roll (`~0.26 s`)** + dust ring + dramatic cloak bloom; Deep ocean (`Y < -0.55 m` outside shallow tidepools) = cyan splash + brief smooth recovery at `lastSafe`.
- **`Q` Astral Thread Dash (`0.50 s` Exact Cooldown) & `Left-Click` (`J`) 3-Hit Needle & Silk Combo (Test 02E · Confirmed 17 Dec 2026):**
  - **`Q` Dash (`0.50 s` cooldown, ground + 1 mid-air charge per jump):** `0.03 s` coiled dart anticipation → `0.16 s` `11.5 m/s` streamlined horizontal torpedo lunge (`42°` pitch, silver needle aimed dead-forward like a javelin, 8-lobe crimson cloak compressed into a razor comet cone behind her) → `0.08 s` skid stop with dramatic rose-bloom cloak whip + **3 decaying pixel-grid cyan/crimson afterimage ghosts & silk-thread streak ribbons** + subtle needle-eye glint when the `0.50 s` cooldown refreshes!
  - **Articulated `weaponPivot` / `needleBone` (`Io.cs`):** Detach the silver needle from static `spine` vertices onto a dedicated articulated weapon bone smoothly blending between **Back-Sling Rest Pose** ↔ **Active Hand Combat Grip**!
  - **`Left-Click` (`J` fallback) 3-Hit Rhythmic Combo (`0.45 s` chain window) + Dash-Strike + Air-Slash:**
    1. **Hit 1 (*Crimson Crescent*, `0.26 s`, `+0.45 m` step):** `-55°` wind-up → explosive `+155°` horizontal whip slash carving a wide 3D pixel-quantized crescent ribbon (`#EEF5FA` bright core → `#A8F6FF` cyan mid → `#DF3648` crimson flame tail) + radial 1-px sparks + rotational cloak whip!
    2. **Hit 2 (*Twin-Thread Reverse Uppercut*, `0.28 s`, `+0.55 m` lunge):** Rising diagonal reverse cross-slash (`+160°` tilted `35°` up) forming a crisscrossing X-ribbon with spiraling gossamer silk wisps & upward cloak flare!
    3. **Hit 3 (*Astral Gossamer Finisher*, `0.42 s`, `+1.15 m` burst):** Coiled micro-hop (`+0.35 m`) + `360°` crimson cloak bloom spin → blistering `2.6 m` forward Silksong needle-lance thrust with luminous piercing cone, concentric expanding cyan/crimson shockwave rings, spiraling silk helix, crisp `0.035 s` impact micro-pause feel, spark shower, and stylish back-sling flourish recovery!
    4. **`Q` → `LMB` (*Thread-Piercer Dash-Strike*):** Instant momentum-carrying crimson-cyan piercing lance thrust with twin spiraling ribbons!
    5. **Airborne `LMB` (*Aerial Thread-Spin Slash*):** Tight `360°` mid-air crimson-cyan silk ring slash with brief stylish fall hang-time!
- **Real-Physics Swimming, Upward Cliff Climbing, Double-Jump Front Flip & Extended Ghost-Afterimage Dash (Test 02F · Confirmed 17 Dec 2026):**
  - **Depth-Aware Real-Physics Swimming & Velocity-Scaled Plunge (`Walker.cs`, `Io.cs`, `River.shader`):**
    1. **Shallow Water (`depth <= 0.65 m`):** Grounded wading with slight drag (~12%) and crisp pixel water ripples/droplets.
    2. **Deep Water (`depth > 0.65 m`):** Replace instant deep-water teleport rescue with real continuous **`State.Submerged` / `State.Swimming`** physics! Entering water from height carries actual downward impact velocity `vy` into the water, triggering a **velocity-scaled pixel splash plume & expanding foam rings**, then integrates real **Archimedes upward buoyancy** + **quadratic hydrodynamic water drag (`-k_d * vy * |vy| - k_l * vy`)** at `120 Hz` so a small hop barely dips under while a 4–6 m cliff jump plunges deep (`~2.2–3.0 m`) underwater (visible as a submerged dithered/tinted silhouette + rising 1-px air bubbles) before smoothly buoying back to chest-level float (`waterY - 0.85 m`) with gentle damped bobbing!
    3. **Surface Swim & Exit:** Treading-water idle bobbing (cloak fanning/floating smoothly across water), `WASD` directional swim + `Shift` fast swim (alternating breaststroke/crawl arms + flutter kicks + V-wake foam), `Space` water hop, smooth wade-out on shallows, and direct **`WallClimb` / `LedgeHang` grab** onto piers, rocks, or vertical cliffs from water!
  - **Upward Cliff Climbing (`State.WallClimb`) — Including Double-Jump Hugging a Cliff:**
    1. Jumping or Double-Jumping while pressing into any vertical cliff / rock stack (`height > 1.0 m`, near-vertical wall normal) latches smoothly onto the cliff face into **`WallClimb`** (or catches the top rim directly into `LedgeHang`/`LedgeClimb` if within crest reach!). Also reachable from water or downward from `LedgeHang`.
    2. **4-Limb Alternating Climb Animation:** `WASD` climbs up, down, or sideways along the rock face with alternating hand/foot IK reaches (preserving `<= 98%` hard bone-length invariant!), rhythmic hip shift, vertical hanging cloak, and tiny 1-px stone dust puffs.
    3. **Crest Mantle & Kick-Off:** Reaching the top crest seamlessly triggers `LedgeClimb` onto the plateau; pressing `Space` away (or `Q` away) performs an athletic **Wall Kick-Off Leap**!
  - **Double Jump with Free-Space 360° Front Flip (`Walker.cs`, `Io.cs`, `Silk.cs`):**
    1. Grant 1 mid-air **Double Jump** (`airJumpsRemaining = 1`, resets on landing, `LedgeHang`, `WallClimb`, or `Swimming`).
    2. Pressing `Space` while airborne in **free space** launches upward (`vertical = +5.4 m/s`) with a crisp horizontal pixel air-ring burst beneath Io's boots and a full **`~0.38–0.42 s` 360° tucked forward front flip** around Io's local X pitch axis (knees tucked, crimson 8-lobe cloak whipping into a circular spiral trail), smoothly untucking into the fall pose at completion!
    3. Pressing `Space` while airborne and **hugging a cliff wall** prioritizes latching into **`WallClimb` / `LedgeHang`** so players can climb cliffs intuitively!
  - **Extended `Q` Dash (`~4.2–4.6 m`, `0.50 s` Exact CD) + True Fading Previous-Frame Ghost Afterimages (`Walker.cs`, `Silk.cs`, `Surface.hlsl`):**
    1. Lengthen unobstructed `Q` Dash from Test 02E's short `1.84 m` to a punchy **`~4.2–4.6 m`** (`~0.22 s` high-speed burst with crisp ease-out + `0.06 s` brake skid; retain exact `0.50 s` cooldown, ground + 1 mid-air dash).
    2. Replace 02E's 3 flat solid-color overlapping echoes with **5–6 distinct previous-frame posed skin snapshots** spaced evenly along the dash path (`~0.65–0.80 m` apart), preserving **Io's actual posed colors/mask/cloak silhouette** tinted subtly toward astral cyan/indigo with **smoothly decaying opacity (`~75% → 58% → 42% → 27% → 14% → 0%`) over `~0.38 s`** rendered natively on the `384×216` Red Giraffe pixel grid!
- **Wall-Relative Climb Controls, Buoyant Water-Breach Jump, World-Space Swim Ripples & Silksong Needle Ground-Slam (Test 02G · Confirmed 17 Dec 2026):**
  - **Wall-Relative `WallClimb` Input (`Crossing.cs` line 66 removed):** Never remap `W`/`S` away from the player's facing direction when grabbing a cliff! Camera-aligned `WASD` passes directly into `up = -dot(input, ledgeNormal)` and `side = dot(input, tangent)` so continuing to push **in the direction you are facing into ANY cliff** (`N`/`S`/`E`/`W`) climbs smoothly UP and mantles without key-reversal confusion; pushing away climbs down; `LedgeHang` descend uses wall-relative `Shift` + outward input.
  - **Real Buoyant Water-Breach Jump & World-Space Swim Ripples (`Tides.cs`, `Silk.cs`, `River.shader`):**
    1. Upgrade Swimming Jump (`Space`) from weak `2.6 m/s` (`0.19 m` rise) to a real **`+5.2 m/s` water-breach launch** (`pos.y = Max(pos.y, top - 0.55f)`, clearing `~0.75 m` above the waterline with splash burst, `0.15 s` re-entry grace, and `airJumpsRemaining = 1` ready to chain into Double-Jump Front Flip or Wall-Climb).
    2. Delete `Silk.cs` lines 153–160 rigid 2-stick V-wake lines glued to Io; spawn **true world-space anchored expanding/dissolving pixel ripple rings & sparse 1-px foam flecks** along Io's swim path, paired with **Red Giraffe `Water Tutorial.mp4`** water shading (no oval polka-dot blobs).
  - **Jump + `LMB` & Double-Jump + `LMB` — Silksong Vertical Needle Ground-Slam (`Walker.cs`, `Io.cs`, `Gesture.cs`, `Silk.cs`):**
    1. Replaces hovering airborne spin (`attack == 5`) on both single Jump and Double-Jump (including mid-Front-Flip): `~0.08 s` coiled mid-air needle-invert anticipation (silver needle aimed vertically point-down, crimson cloak flared upward like an inverted bell) → blistering **`-20 m/s` vertical plunge dive** with vertical wind streaks → crouched **needle-planted ground pierce (`~0.30 s` hold + recovery)**.
    2. **Unnatural Winding Wind-Ring Impact (`Silk.cs`, native `384×216` grid):** From the exact needle impact center, emit an **asymmetrically warped, undulating unnatural circular wind crest** (`r(θ) = R(t) * (1 + 0.16*sin(3θ + ωt) + 0.11*cos(5θ - 1.7ωt) + 0.07*sin(8θ))`) plus 2–3 spiraling wind arcs winding outward from `0.25 m → ~3.2 m` and **slowly fading away over `~0.55–0.65 s`** in wind-ivory/pale cyan (`#EEF5FA` / `#A8F6FF` / `#D0E0EC`). Slamming into deep water carries `-20 m/s` directly into `Plunge()` for an ultra-deep dive + splash crown!
- **Real nimble walk, sprint, jump & dash biomechanics (scaled to Hornet's compact legs):** Leading foot lands **`0.24–0.28 m` ahead of pelvis** on walk (`2.4 m/s`) and **`0.34–0.40 m` ahead** on sprint (`5.2 m/s`)—never `>0.48 m`. Follow a true inverted-pendulum CoM vertical arc, crisp knee flexion on swing-through and landing cushion, tucked acrobatic jump/fall legs, continuous acceleration (`~0.12 s`), weighted braking (`~0.16 s`), gravity + ground probing, and pooled 1-px warm dust/cyan splash puffs.

| State | Performance | Transition and failure check |
| --- | --- | --- |
| Idle and attention | Weight on one leg, subtle breath through ribs, then a deliberate head turn. Keep the cuff and hip readable. | Random sway must never resemble an incoming signal. Idle feet stay planted. |
| Start and walk | Shift centre of mass toward the support leg. Lift the heel, push, swing the opposite arm and let the pelvis pass the support. Track contact, compression, passing and high point. | Match phase to actual distance. On a blocked step shorten the stride and stop the loop. |
| Stair ascent and descent | Aim the toe above the next visible tread. Raise the pelvis with weight transfer. Descend toe first with controlled knee flexion. | Try a longer stride over two shallow rises, then a settling plant. Check each foot against visible treads. Never force three full steps into half a second. |
| Brake and reverse | Head leads, shoulders follow, hips turn over a supporting leg. Release that heel before rotating beyond its comfortable angle. | A 180° reversal needs a replacement step. No spinning planted foot, sliding sole or long input lock. |
| Run and dodge, later | Lean from the ankles, compress before acceleration and widen the silhouette at release. Recover into the actual outgoing direction. | Adapt to walls and interrupted travel. Hide no lost displacement in a trailing pose. |
| Interact, later | Look, step to a reachable stance, reach with the near hand, turn the wheel under load, release and look at the result. | Recheck reach and state at commit. On cancellation release the hands and retain a valid support pose. |

**Cadence.** Start a level brisk walk with 0.8 m per footfall at 2.4 m/s, or 20 frames per footfall at the rehearsal rate. Place alternating footfalls every 20 frames, reuse the same foot after 40 and vary the stair phase deliberately. Author readable key poses. Compare smooth interpolation with selected held accents on upper-body acting. Keep planted feet, collision and camera continuous. The video examples establish visual rhythm. These timings are our own.

## Physical ownership

- Let one gameplay mover own position, facing constraints and grounded state. Advance on a fixed simulation clock, then interpolate for display. Use the movement that survived collision to drive gait phase. For authored displacements, sweep the requested distance once and feed back the result. Prevent double application of root motion.
- Probe the intended support on the same level. Align each planted sole to its supporting tread, constrain pelvis offset to leg reach and ease the lock out before swing. Keep knees bending forward. If a ledge disappears, release the lock and use the new valid ground. Avoid stretching into water or grabbing a floor below the bridge.
- Treat stance intent, actual foot contact and audible step as separate events. Emit a single sound or effect on confirmed contact. Identify foot, surface, time and point. Suppress repeats during stationary blends.
- Drive cloth from the moving body and local wind. Limit excursion near the legs and satchel, damp the return, and reset on spawn, long frame gaps and teleports. Cape, bag and hair cannot displace Io or enlarge a hittable volume.
- Use controlled authored flinches for readable actions. For later knockback, resolve movement against walls and ledges first, then select the appropriate recovery. Protect quest actors from being pushed out of reach.

## The environment has its own tempo

| Layer | Ordinary behaviour | Change or test |
| --- | --- | --- |
| Two reed patches | Anchor roots. A wind pulse reaches the near cluster, then the far bank. Vary stiffness by patch. Shift foliage cooler under cast shadows and allow subtle parting if an actor brushes the edge. | Hold one frame and inspect the feet behind the growth. Keep the route clear at peak bend. |
| Cloth, satchel and step cues | Wind affects loose tips. Inertia lags a turn and settles once. Optional subtle 1-px warm dust puff on confirmed dry-stone footfalls (per Red Giraffe’s stride footage). | At the final hold the bag must stop without jitter. No constant high-frequency flutter or dust during blocked loops. |
| Water and reflections | Slow current breaks the large reflected masses. A shared phase controls coherent drift. | In the later investigation remove ripples first. Keep the reeds moving to make the silence specific. |
| Bell, keeper and caller | The keeper pulls, the bell swings, the clapper reaches contact, then the response arrives across the water. | Time sound and subtitle to contact. Separate the caller’s hand from the bell in silhouette. Hold the answer long enough to find it. |
| Crowd and weather | Stagger occasional vendor actions and broad cloud shade. | Keep the vendor’s recoil unique to the spreading water. Prevent a cloud shadow from hiding the cue. |

Test 02 limits secondary motion to Io, wind and ordinary water. The later story state and combat clips have their own scope. Use the [rider sequence](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=402s) to judge silhouette in motion and [Train Valley](https://www.youtube.com/watch?v=HeOoNCpPrPs) for environmental layering.

## Acceptance

Run the route forward and backward, stop mid-stair, pivot at the edge and push into the post. Review normal speed, half speed and a contact overlay. Trial limits are 3 cm of world drift during a locked foot plant and 2 cm of sustained sole separation on flat ground. Test at 30, 60 and 120 display fps with the same input. Record actual movement, contact events and failed frames. Isolate a camera fault by watching the same animation from a stationary view.

## Historical Test 02 implementation evidence · 14 December 2026

The 720-tick runs had identical 20 contact events including replacements at the three display caps. Final root (7.799991, 0.450000, 0), yaw −45°. Point locks showed zero measured gap and drift. Rigid mesh contacts and the final pivot need visual review. External rig import is untested.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

The scripted live controller reached 5.2 m/s, 19° lean, 10 m/s dash and 0.471 m jump. Motion records the spring response. Keyboard and mouse feel still require review. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02G implementation evidence | 17 December 2026

**17 December 2026 | Test 02G is ready for Kurt and Antigravity to review. Test 03 remains on hold.**

[Play](Test02-Evidence/20261217-BlackShores-02G/Play-BlackShores-02G.cmd) · [Review](Test02-Evidence/20261217-BlackShores-02G/Test02G-Review.md) · [Verification](Test02-Evidence/20261217-BlackShores-02G/Verification.json) · [Five-zone tour](Test02-Evidence/20261217-BlackShores-02G/Archipelago-Tour.mp4) · [Climb, breach and slam](Test02-Evidence/20261217-BlackShores-02G/Test02G-Fixes-And-Slam.mp4) · [Coast proof](Test02-Evidence/20261217-BlackShores-02G/Coast-And-Water-Proof.png) · [Motion proof](Test02-Evidence/20261217-BlackShores-02G/Climb-Breach-And-Slam-Proof.png)

Holding S from frame 15 into the north face produced a grab at 43, mantle at 127 and grounded stance at 146. Four stack orientations also passed. The 5.2 m/s breach cleared the surface by 0.7474 m. Sixteen ripple origins were 0.350 m apart. Both ground slams held the vertical needle for 18 video frames with zero measured horizontal drift. A 20 m/s sea entry reached 3.675 m depth and returned to swimming.

Use camera-aligned WASD in every state. On a wall press inward to climb, outward to descend or sideways to traverse. From a hang, Shift plus outward descends. Space or Q kicks off a wall. Space in water gives a breach with 18 ticks of ascending grace and a second jump. The breach uses 10.25 m/s² on ascent to achieve the clearance target. The normal fall uses 18 m/s².

LMB or J while airborne cancels the outgoing flip into a ten-tick coil. The needle dives at −20 m/s, plants for 36 ticks and recovers over 22. Movement or Q can interrupt recovery. The 72-tick winding crest and three arcs originate at the plant. A sea strike carries the dive speed into buoyancy. The trail uses pooled world anchors with 90-tick lifetimes.

The normal stack plunge reached 2.326 m. The shelf constrained one slam to 1.531 m. A breach slam in open water reached 3.606 m. The dash covered 4.400 m with six posed echoes spaced 0.734 m apart. Tick 59 rejected a repeat and tick 60 accepted it. Both idle masks measured 25 px. Peak leg and arm reach were 97.99885% and 97.99663%. Maximum bone-length error was 0.00000459 m.

Both 1080p60 videos use the 384 × 216 grid at 24 m and 5× point scaling. Across 6,317 frames, sky and guard failures were zero. Camera compensation peaked at 0.500 px per axis. All 32 palette swatches passed. One bordered 1080p pass on the RX 6600 measured 5,167 intervals after 180 warm-up frames. Median 1.0155 ms, p95 1.4821 ms, worst 6.5112 ms. No interval reached 16.7 ms.

Kurt and Antigravity still need to judge the partly occluded ascent, breach and slam feel, water readability, stair silhouettes and rail joins. Manual keyboard play, every off-route edge, other GPUs and fullscreen pacing remain unverified. Keep one continuous five-zone tour, one compact changes reel and one bordered timing pass per completed iteration. Preflight uses traces and selected stills. Preserve the existing takes.

## Test 02F implementation evidence | 17 December 2026

**17 December 2026 | Test 02F built and captured. Awaiting Kurt and Antigravity review. Test 03 remains on hold.**

[Review](Test02-Evidence/20261217-BlackShores-02F/Test02F-Review.md) · [Verification](Test02-Evidence/20261217-BlackShores-02F/Verification.json) · [Five-zone tour](Test02-Evidence/20261217-BlackShores-02F/Archipelago-Tour.mp4) · [Mechanics reel](Test02-Evidence/20261217-BlackShores-02F/Traversal-And-Physics.mp4)

The free second jump adds 5.4 m/s upward and completes a 360° pitch rotation in 48 ticks. The same input against a wall produced a grab at frame 1067 followed by a mantle. Both clear dashes travelled 4.40 m, 0.50 s apart. Tick 59 was rejected and tick 60 accepted. Six skinned poses spaced about 0.734 m apart fade over 0.40 s. The 24 cloak bones remain active. Recorded peak reach was 97.9988% for legs and 97.9967% for arms. Maximum segment error was 0.00414 mm.

The 120 Hz controller wades through 0.65 m depth and floats in deeper water. The south bank passed in both directions. A jump from 4.58 m above the sea reached an apex 5.053 m above it, entered at 13.50 m/s downward and put Io’s root 2.575 m underwater. A separate ledge release reached 2.310 m and a water hop 1.184 m. Displaced volume, quadratic drag and damping brought the root back to a sampled float depth of 0.838 m. The recorded swim ended with a wall climb and mantle onto the starting stack.

The reel also exercises ledge hanging, shimmy, release, a 4.28 m landing roll, a second catch, the three-hit chain, Dash-Strike and Air-Spin. The checks include a wall kick, downward grip, water hop and the single air dash limit.

Windows x64 Mono, Unity 6000.3.30f1 and URP 17.3.0. The build report shows 0 errors and 0 warnings. The player passed 52/52 checks and 49/49 route stops. Both 1080p60 takes together cover 6,494 frames, with zero gaps across 546,457,112 guarded pixels, no Incursion transform changes and at most 0.500 native px camera error per axis.

Across ten warmed 1080p runs, 5 of 46,440 frame intervals exceeded 16.7 ms. Bordered had two spikes (worst 37.882 ms) and fullscreen window had three (worst 41.327 ms). Four fell near the western stack swim. The cause and strict pacing target remain open.

Kurt and Antigravity still need to judge the arch depth, terrain repetition, ghost visibility and traversal feel. Automation covers scripted paths. Manual input feel, every off-route junction, other hardware, audio and IL2CPP remain unverified.

For every subsequent build, keep the continuous five-zone tour and the separate traversal reel with that build’s evidence. Use the D-backed launcher. The reviewed player stays separate from timestamped rebuilds.

## Test 02E implementation evidence | 17 December 2026

Io keeps the split crest, eight spring-driven pleats and compact legs. Arms reach for the rim and the articulated spindle moves from sling to hand. At 120 Hz a sustained outward input releases on tick 34, a mantle takes 38 ticks and the 4.28 m landing triggers a 31-tick roll. One outward leap caught the adjoining stack in the recorded take.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

Io uses an original ivory visor, upright split sail crests, jade hood, midnight collar, silver eyelet spindle and eight flutes on 24 spring bones. Hip height is 0.560 m and the femur, tibia and ankle measure 0.275, 0.265 and 0.055 m. Steady walking and sprint contacts landed 0.260 and 0.360 m ahead. The idle mask covered 270 pixels on basalt and 263 on alabaster at 25 pixels tall. Peak measured hip-to-ankle reach was 97.99842%. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

Io uses an original ivory ram visor, jade hood, diagonal silver spindle and eight crimson flutes with three spring bones each. The motion sample keeps the original collision capsule. At frame 135 Io measures 18 native pixels. Across 2,880 ticks peak hip-to-ankle reach was 97.99874% and maximum segment error was 0.00000069 m. Walking contacts landed 0.330–0.354 m ahead and sprint contacts 0.470 m ahead. The deck hip offset ranged from −0.035 to +0.02999 m. The reversal turned 180°, jump lift peaked at 0.47083 m and the dash reached 10 m/s. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
