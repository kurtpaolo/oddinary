# Dream Game • Test 02M 3D Volume, Lighting & Spatial Readability Reset (`Sunlit Terrace` Benchmark Slice: Per-Material 4–6 Band Stepped Toon + Real Contact AO & Specular Bevels + Fawndell-Grade 3D Terraces + Red Giraffe Tactile Props + Zero-Spike Pacing)

**Standalone development brief for GPT-6.3 Astra · Updated 17 December 2026**

**Iterate in-place on `D:\Dream Game\DreamGame-Test02`** (save outputs to `D:\Dream Game\Test02-Evidence\20261217-BlackShores-02M`, leaving `CanalLab` and ALL prior `Test02-Evidence\*` folders `02D`–`02L-Relief` untouched). Keep **`Obsidian Shoals` and `Verdant Frontier` accessible in Pause → `Maps`** for direct before/after comparison while making the new focused benchmark slice **`Sunlit Terrace`** the default startup map of Test 02M!

## Mandatory Visual Reference Pack (INSPECT EVERY SINGLE FILE BEFORE CODING!)
All benchmark screenshots and videos are staged directly on `D:` inside **`D:\Dream Game\remote-skills\dream-game-art-direction\references\visual-benchmarks\`** (plus the 8 full Red Giraffe videos in `D:\Dream Game\Videos\`):

1. **Red Giraffe Tactile 3D Lighting, Overhangs, Micro-Shadows & Bevel Outlines (OUR EXACT VISUAL STYLE!):**
   - `red-giraffe-01-diner-3d-volume.jpg` — **STUDY THIS FIRST!** Notice how the red table top unmistakably overhangs its shadowed pedestal leg, how the tiny 3D door handle catches a 1-px highlight AND casts a crisp shadow onto the green door, how the counter lip casts deep overhang shadow, and how the checkered floor grounds 3D perspective.
   - `red-giraffe-05-bevel-outlines.jpg` — **Side-by-side Outlines OFF vs. ON:** Proves the scene ALREADY reads as unmistakable 3D *before* outlines turn on (via real `N · L`, specular bevels, overhang shadow, and Contact AO), and selective 1-px outlines simply sharpen bevel corners!
   - `red-giraffe-02-map-showcase-3d-lighting.jpg` & `D:\Dream Game\Videos\Map Showcase.mp4` — Sunlit stone crenellations, overhanging wooden porches casting deep indigo shade, scattered pebbles anchoring road depth, golden grass cooling into rich emerald-teal in cast shadows.
   - `red-giraffe-03-forest-ruins-depth.jpg` & `D:\Dream Game\Videos\More Maps and Animations.mp4` — Deep 3D forest volume, stone archway thickness, elevated river clearance.
   - `red-giraffe-04-water-masonry-reflections.jpg` & `D:\Dream Game\Videos\Water Tutorial.mp4` — Clean 5-layer planar water, dark reflections, 1-px foam, warm diagonal shafts over crisp masonry.
2. **Fawndell 3D Spatial & Terraced Elevation Reference (3D SPATIAL CLARITY ONLY — KEEP DREAM GAME'S RED GIRAFFE STYLE!):**
   - `fawndell-01-terraced-cliffs-waterfalls.jpg` — Multi-tier stepped 3D cliffs with overhanging grass lips, thick vertical rock skirts, and recessed waterfall basins.
   - `fawndell-02-forest-clearing-scale.jpg` — Towering trees framing a warm clearing with unmistakable ground shadows & character scale.
   - `fawndell-03-terraces-and-river.jpg` — Clean elevation drops separating river level from raised plateaus.
   - `fawndell-04-raised-terrace-rings.jpg` — Proof that a single raised cliff skirt + base shadow immediately reads as solid 3D height even on open grass!
   - `fawndell-05-beveled-cabin-lighting.jpg` — Beveled overhanging roofs, glowing recessed windows, grounded 3D props & warm light pools.
   - `fawndell-spatial-study-720p.mp4` — Compact 720p study clip of Fawndell in motion.

Read **`D:\Dream Game\remote-skills\dream-game-art-direction\SKILL.md`**, **`D:\Dream Game\DG-02-Art-Direction.md`**, **`D:\Dream Game\DG-05-VFX.md`**, and **`D:\Dream Game\DG-06-Maps.md`** before coding.

---

## 0K. Mandatory Test 02M Upgrades (True 3D Volume, Lighting & PvP-Ready Spatial Clarity Reset)

### 1. UPGRADE RENDERING PIPELINE: PER-MATERIAL 4–6 BAND STEPPED TOON + REAL CONTACT AO & SPECULAR BEVELS (`Surface.hlsl`, `Pigment.shader`, `PixelFeature.cs`)
**Why Test `02L-Relief` felt flat & 2D-slapped:** Global 32-swatch `Nearest(Lab)` crushing starved every material down to 2–3 flat MS-Paint blocks, binary `light > 0.07` switches made uphill/flat/downhill slopes look identical, and fake 2D `sin()` squiggles (`Alpine.hlsl`) painted stripes onto smooth rubber-sheet slopes instead of real 3D lighting!
- **Retire Hard Global 32-Color Crushing on the New Benchmark Pipeline (Keep Shared Low-Res Mixel-Free Grid!):**
  * For `Sunlit Terrace` (our new gold-standard rendering path, cleanly toggleable or active on the new slice while keeping legacy Map 1/Map 2 working cleanly!), compute **TRUE continuous 3D surface lighting BEFORE pixel-art stepping**:
    1. **Smooth `N · L` Curvature Lighting + Hue-Shifted 4–6 Band Per-Material Stepped Toon Ramps:** Every material (warm limestone, sandstone cliff rock, sunlit golden-emerald grass, warm packed earth, dark weathered timber, brushed bronze/iron, crystal water, Io's crimson cloak & ivory mask) quantizes cleanly into **4–6 dedicated hue-shifted value steps** (warm sunlit highlight → bright lit → mid-turn → cool-shifted shaded side → deep overhang underside → dark indigo-slate crevice). Uphill, flat, and downhill slopes MUST naturally step across distinct lighting bands via their real 3D normal `N` — **ZERO fake 2D `sin()` elevation stripes!**
    2. **Real Low-Res Depth-Normal Contact Ambient Occlusion (SSAO / Crevice AO):** Sample a fast, stable 8–12 tap low-res hemisphere AO kernel from the aligned `_Fields` (normal + depth) buffer on the native `384×216` / `480×270` grid, darkening contact seams **before** material toon stepping so every cliff base, table overhang, stool leg, tree trunk, stair corner, and doorway jamb sits **visibly grounded in real 3D space**!
    3. **Crisp Stepped Specular & Bevel Rim Glints:** Add subtle quantized Blinn-Phong specular highlights (`pow(max(0, dot(N, H)), shininess)`) on beveled wood, stone edges, metal door handles, lanterns, and water — giving wooden tabletops, door handles, and carved stone the exact tactile 3D sparkle seen in `red-giraffe-01-diner-3d-volume.jpg`!
    4. **Crisp Micro-Detail Directional Shadows:** Keep world-texel-locked shadows with tight bias so even small 3D details (protruding door handle, fence posts, overhanging roof eaves, table tops, railing bars) cast sharp, clean 1–2 px shadows!
    5. **Pass Order (Unchanged Red Giraffe Craft):** `Real 3D Lit + Contact AO + Specular + Cloud Shade → Per-Material 4–6 Band Stepped Toon → Selective 1-px Dark Outer Silhouette & 1-px Bright Convex Bevel Highlight (red-giraffe-05!) → Subtle Warm Translucent Volumetric God Rays → Occluded Silhouette`.
    6. **Mandatory Outlines-OFF 3D Verification:** Capture side-by-side **Outlines OFF vs. Outlines ON** (matching `red-giraffe-05-bevel-outlines.jpg`!) proving the scene ALREADY looks unmistakably 3D even with outlines disabled!

### 2. BUILD FOCUSED `~50×50 m` ULTRA-CRAFTED 3D BENCHMARK SLICE — `Sunlit Terrace` (`Maps` Menu Default!)
Build ONE cohesive, hyper-polished single-biome `~50×50 m` Sunlit Frontier Terraced Courtyard & Forest Clearing (inspired by Huanglong's warm sunlit plains + Red Giraffe's tactile 3D architecture + Fawndell's unmistakable terraced elevation!) proving **100% unmistakable 3D spatial feel & PvP clarity**:
- **3 Discrete Fawndell-Grade 3D Terraces (ZERO Ambiguous Rubber-Sheet Slopes!):**
  * **Tier 0 (`Y = 0.0 m`, Stream Bank & Lower Glade):** Recessed crystal-turquoise 5-layer planar stream (`Y = -1.15 m` water inside sculpted stepped stone/rock banks) fed by a crisp stepped waterfall from Tier 1, crossed by a **beveled arched stone-and-timber bridge** with thick overhanging deck fascia, recessed stone piers casting shadows onto the stream, and waist-high (`0.95 m`) beveled parapets.
  * **Tier 1 (`Y = +2.4 m`, Main Sunlit Courtyard & PvP-Clarity Arena):** Spacious, readable cobblestone & bordered warm-earth courtyard ringed by **thick sculpted vertical sandstone/slate cliff walls topped with a projecting `0.16–0.22 m` overhanging grass/turf lip** casting a real shadow down onto the darker vertical rock below + Contact AO pooling along the cliff base!
  * **Tier 2 (`Y = +5.2 m`, Upper Lookout Terrace & Shrine Deck):** Elevated overlooking plateau with crisp rock cliff skirts, overhanging grass lip, and two unmistakable vertical connections from Tier 1:
    1. **Carved Architectural Stone Staircase** (distinct overhanging tread nosings, darker recessed risers, stepped beveled cheek walls, `0.95 m` balustrades, grounded entry plinths);
    2. **One Clearly Bordered Sloped Ramp (`~15°` grade)** framed by low beveled stone curb walls + rhythmic timber/stone mile-posts so its smooth `N · L` slope shading + parallel side curbs make **uphill vs. downhill 100% readable from BOTH Fixed (`384×216`) and Free (`480×270`) cameras!**
- **Red Giraffe-Level Tactile 3D Architecture & Hero Props (NO Bare C# Boxes!):**
  * **Frontier Waystation Pavilion / Watchhouse (on Tier 1 Courtyard):** Real stone foundation plinth, plastered limestone walls with corner quoins, **thick overhanging dark-timber roof eaves & visible rafters casting deep diagonal shadow onto the walls below**, recessed timber window frames with warm interior glass, AND a **recessed wooden doorway with real jamb depth + a protruding 3D metal bar/ring door handle that catches a 1-px specular highlight AND casts a crisp shadow onto the door behind it** (exact homage to `red-giraffe-01-diner-3d-volume.jpg`!).
  * **Tactile Courtyard Props (Direct 3D Overhang Proof!):** Right beside the pavilion on **perspective-anchoring weathered cobblestone flagstones** (calm 2-value subtle tile rhythm, like the diner floor's spatial grounding without busy noise!), place:
    - **2 Round/Rectangular Beveled Wooden Tables** with **visibly thicker, wider overhanging tabletops (`r = 0.78 m`) casting clear dark shadow & Contact AO onto narrower recessed central pedestal legs (`r = 0.36 m`)**, flanked by low beveled stools (`0.42 m` tall) with clear dark shadow undersides!
    - Grounded **wooden supply crates/barrels with beveled metal bands**, a **2.5 m warm amber waystone lantern**, and a low timber awning over a workbench.
  * **Towering Natural 3D Trees & Grounded Grass:** Surround the clearing perimeter with **towering `9.0–14.5 m` (`5.5×–9×` Io's `1.64 m` height!) sculpted 3-tone leafy broadleaf & cypress trees** (`2.6–4.0 m` clear grounded bark trunks with root flares casting crisp shadows across sunlit earth/grass) + clean swaying meadow grass strictly on soil patches cooling from golden-emerald into deep rich emerald-teal inside cast shadows (zero grass poking through cobblestones, steps, or cliff lips!).
- **PvP Spatial & Combat Readability Proof:** Keep the Tier 1 Courtyard & Tier 2 Overlook cleanly navigable with crisp foot contact shadows, unobstructed sightlines, and instant visual distinction between walkable floor, cover pillars/tables, stair/ramp transitions, and sheer drops — **keeping Io's exact crisp `1.64 m` / `~25 px` silhouette detail & badass WuWa Walk/Sprint/Heavy-Slash animations 100% intact!**

### 3. ELIMINATE `02L-Relief`'s PERFORMANCE SPIKES (`0` Intervals `>= 16.7 ms`!)
- `02L-Relief` regressed to **31 / 7,680 spikes `>= 16.7 ms` (worst `30.549 ms`)**. Profile and eliminate frame-time spikes on `Sunlit Terrace` (batch static modular meshes cleanly, keep low-res Contact AO lightweight, avoid GC allocations during movement/camera/wind ticks) so bordered 1080p stays silky smooth with **`0` spikes `>= 16.7 ms`**.

### 4. MANDATORY SELF-CRITIQUE VISUAL AUDIT (SIDE-BY-SIDE AGAINST BENCHMARK STILLS!)
Before capturing final deliverables, inspect your own preflight stills **directly alongside `red-giraffe-01-diner-3d-volume.jpg`, `red-giraffe-05-bevel-outlines.jpg`, and `fawndell-01`–`05`**:
1. **The "Table & Door Handle" 3D Test:** Zoom in on your courtyard table and watchhouse door — can you *immediately* tell the tabletop is wider than its shadowed pedestal leg, and does the protruding 3D door handle cast a visible shadow onto the door behind it?
2. **The "Outlines OFF" Test:** Turn outlines OFF — does the scene STILL look 100% solid, rounded, overhanging, and unmistakably 3D from lighting + Contact AO + cast shadows alone?
3. **The "Uphill / Downhill / Drop" PvP Test:** Look at all 3 terraces, the bordered ramp, the stairs, and the stream drop in BOTH Fixed (`384×216`) and Free (`480×270`) cameras — is there ZERO spot where you wonder whether terrain goes up, down, or drops off?
4. **The "Belonging Together" Test:** Does every single prop, cliff, tree, shadow, and material feel cohesive and handcrafted from one unified world?
Fix every defect you spot in an internal polish pass and document it under **`## Self-Critique & Fixes Applied Before Handoff`** in `Test02M-Review.md`!

### 5. ONCE-PER-ITERATION CAPTURE CADENCE (KEEP IT CLEAN!)
- **Always launch Unity `6000.3.30f1` via `D:\Dream Game\Launch-Unity-On-D.cmd`** (`D:\Dream Game\UnityData\`, protect `C:`).
- Produce in `D:\Dream Game\Test02-Evidence\20261217-BlackShores-02M\`:
  1. `Play-BlackShores-02M.cmd` (Windows x64 Mono build, `0` errors / `0` warnings, boots into **`Sunlit Terrace`**, with `Obsidian Shoals` & `Verdant Frontier` still switchable in Pause → `Maps`!).
  2. **ONE continuous `Sunlit-Terrace-Showcase.mp4`** (`1920×1080`, `60 fps`):
     - Fixed High (`384×216`) continuous traversal across ALL 3 terraces, bordered ramp, carved stairs, stream bridge, watchhouse doorway/tables, and combat/slash/slam showcase;
     - Free High (`480×270`) close-up 3D inspection orbiting around the watchhouse door handle & eaves, overhanging wooden tables/stools, terraced cliff overhanging grass lips & base AO, waterfall stream, and PvP readability overview from both high and low angles!
  3. **`Test02M-3D-Proof.png`** (high-clarity proof sheet featuring: **Side-by-side Outlines OFF vs. Outlines ON**, close-up of the **Watchhouse Door Handle + Overhanging Table & Stools**, **3-Terrace + Bordered Ramp Elevation Study** in Fixed & Free, and **Contact AO OFF vs. ON** comparison!).
  4. **ONE** clean bordered 1080p timing pass (`High` / `Medium` / `Low` / `FreeHigh` on `Sunlit Terrace`), `Verification.json`, and `Test02M-Review.md`.
- Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-02`, `DG-05`, and `DG-06` with measured results and **stop at Test 02M for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0J. Prior Test 02L Upgrades (Completed & Retained in `Maps`)

0. **FIX HUMAN-TO-WORLD SCALE ACROSS BOTH MAPS — SCALE THE WORLD UP, NEVER SHRINK IO! (`Valley.cs`, new `Frontier.cs`):**
   - **Exact scale mismatch Kurt caught:** Standing beside Test 02K's `2.5–5.0 m` pines made `1.64 m` Io look half as tall as a tree!
   - **NON-NEGOTIABLE CHARACTER QUALITY LOCK:** **DO NOT shrink Io's physical size (`1.64 m`) or her crisp `~24–25` native-pixel screen height (`384×216` / `24 m` Fixed High)!** Never reduce Io's pixel detail budget or weaken her crisp 1-px dark outer silhouette border, bright ivory mask, crimson cloak, or under-foot contact shadow — she MUST remain 100% instantly legible even when standing completely still at idle!
   - **Fix Scale by Scaling the WORLD UP Around Io (Wuthering Waves & Red Giraffe Standard — BOTH Maps!):**
     * **Mature Forest / Coastal / Mountain Trees MUST stand `8.5–15.0 m` tall (`5×–9×` Io's height; younger/sapling accents `6.0–8.0 m`, NEVER `< 6 m` shrub trees!)**, with **`2.4–4.2 m` clear grounded bark trunks + root flares** so Io walks cleanly *underneath* towering overhanging boughs!
     * **Human-Scale Architecture Check:** Porticos/mountain gates/torii stand **`4.5–7.5 m` tall**, stone waystone lanterns **`2.0–2.8 m`**, waist balustrades **`0.85–1.05 m`**, steps **`0.15–0.18 m`**, and cliffs/ridges rise monumentally (`6–14+ m`) so the world feels VAST and epic while Io stays razor-crisp and unmistakable!

1. **WUTHERING-WAVES-INSPIRED WALK & SPRINT + HEAVY EFFORT-DRIVEN SWORD SLASHES (`Io.cs`, `Gesture.cs`, `Walker.cs`, `Silk.cs`):**
   - **Exact bugs diagnosed from Kurt's Test 02K playtest & `Io.cs:281,299-345` / `Gesture.cs:80-81`:**
     * `Io.cs:299` computes `weight = w.feet[0].planted ? -1 : w.feet[1].planted ? 1 : 0` — an **unsmoothed binary square-wave** snapping hips `±4.7 cm`, rolling pelvis `±4.8°`, wiggling spine `±6°`, and twisting `37°` per step!
     * `Gesture.cs:80-81` pushes both hands **`±0.44 m` wide out to the sides** (wider than Io's shoulders!), looking wobbly/robotic instead of sleek and badass!
     * `Io.cs:281` (`Snap(t)`) gives sword slashes only a tiny `14%` (`~0.05 s`) invisible twitch of anticipation — so slashes look weightless and lack real physical exertion and power!
   - **Required 1,000,000× Cooler Overhaul (Wuthering Waves Locomotion + Heavy Martial Swordsmanship!):**
     1. **Composed Warrior Idle:** Calm grounded asymmetric stance (**DELETE** `Sin(clock*1.49)` side-to-side hip wobble!), slow confident breathing (`±0.012 m`), **arms tucked sleekly inside/beside the crimson cloak (`x ≈ ±0.16–0.20 m`)**, sharp confident gaze, lively breezy cloak ripple.
     2. **Poised Wuthering Waves Walk (ZERO Wiggle!):** Replace the binary `weight` snap with a **smoothly low-pass-filtered subtle shift (`<= 0.012 m` hip sway, `<= 2.0°` hip roll)** and tall composed posture (`±4–6°` torso counter-rotation, NOT `37°`!); swing arms smoothly **close to the ribs along the forward-back plane (`x ≈ ±0.18–0.21 m`, tucked elbows)** with a rock-steady hunter's head gaze.
     3. **Sleek Agile Wuthering Waves Sprint:** Athletic `20–26°` forward lean, smooth inward corner banking (`10–14°`), light nimble high-cadence strides, **right hand angled cleanly back/poised near the blade hilt while left arm drives tightly forward-back beside the ribs**, crimson cloak streaming flat like a war banner behind her!
     4. **Athletic Combat Slide-Brake & 180° Pivot:** Low-center-of-gravity combat slide stop (knees bent low, composed straight back, cloak snapping forward from momentum + dust sparks, ZERO flailing!) and crisp head-lead 180° pivot.
     5. **HEAVY, EFFORT-DRIVEN SWORD SLASHES (`attack 1–4` — Fast & Snappy YET Visibly Powerful!):**
        - **Deep Readable Coiled Anticipation (`~22–28%` of clip):** Plant and drop pelvis `6–9 cm` into a committed martial stance, **visibly torque hips & shoulders `-45° to -65°` BACK behind the strike**, pull the silver needle far back across/behind the shoulder (with a crisp bright edge glint!), and brace the off-arm forward so the player *feels* the coiled energy building!
        - **Explosive Full-Body Whip Release (`~14–18%`):** Unleash power from the rear foot → violent hip uncoil → chest snap → full-arm sword extension (`-65° → +115°` in ~4–5 frames!) paired with bold multi-layered slash ribbons & directional spark spray!
        - **Committed Impact Accent Hold + Weighted Follow-Through:** Briefly hold/accent the **full-commitment extended power pose (`~3–4` frames of felt physical impact!)** — needle driven cleanly past the opposite hip/shoulder, cloak whipping wildly from rotational torque, off-arm countering recoil — then smoothly recover (always cancelable by next combo hit, Dash, or Jump!). Hit 3 (*Astral Finisher*) coils deeply, explodes into a lunging thrust with dual shockwave rings + impact pause, and finishes with a stylish back-sheathe flourish!
     6. **Sharp Aerial, Dash & Ground-Slam:** Keep Test 02K's awesome 3-point crouch Ground-Slam and 6-ghost Dash; refine Jump into a sleek athletic anime aerial pose (leading knee driven up, trailing leg angled back, arms purposeful — NOT wide `±0.69 m` T-pose spread!), tighten the Double-Jump Front Flip into a razor-crisp somersault (preserving `<= 98%` bone-length invariant).

2. **CLEAN UP MAP 1 (`Obsidian Shoals`) COLOR BLOBS, GRASS-ON-STONE & BRIDGE-TO-CLIFF TRANSITIONS (`Surface.hlsl`, `Valley.cs`, `Coast.cs`):**
   - **KILL the Random Blue-Green Pac-Man Circles (`Surface.hlsl:101,107`):** **DELETE** `if(folds>1.3&&bed>.1) bright=lerp(bright,float3(77,158,134),.66);` and `if(folds>1.24&&patina<-.21) bright=lerp(bright,float3(77,158,134),detail*.77);`! Keep flat stone terraces/paths strictly within calm, cohesive cool stone swatches (no random cyan/mint blobs painted onto flat concrete!).
   - **Natural Grass Beds (NO Grass Growing Out of Bare Stone Slabs!):** Only plant grass on **dedicated sculpted soil/earth meadow zones** framed cleanly away from bare grey stone paths and bridge thresholds (so grass clearly grows from earth, not slapped onto a stone floor!).
   - **Natural Bridge-to-Cliff Abutments & Calmer 3-Value Cliffs (`Coast.cs`, `Valley.cs`, `Surface.hlsl:137-149`):** Anchor bridge ends and stair mouths into cliffs with **sloped stone retaining wing-walls & nestled rock shoulders** so masonry looks built *into* the cliff rather than colliding with it; remove cluttered thin shader fracture lines (`vein`/`joint`) that make cliffs look chunky/messy and rely on **clean, broad 3-value Red Giraffe faceted rock planes** (sunlit shelf → mid face → deep shadowed recess).

3. **ADD ON-DEMAND SEPARATE `Maps` SWITCHER TO PAUSE / SETTINGS MENU (`ShoalsMenu.cs`, `Crossing.cs`, `Lens.cs`, `Preferences.cs`):**
   - **Clean UI Integration:** Add **`Maps`** right in the **Pause Menu** (`Resume` | `Maps` | `Settings` | `Exit`) — clicking `Maps` opens a clean Black Shores-styled **Maps** panel listing each playable region with a brief biome subtitle and a **`Load & Travel`** action (showing which map is currently active).
   - **Strict Separate-Area On-Demand Architecture (ZERO Multi-Map Bloat!):**
     * Refactor world management behind a clean map interface (`IMap` / `WorldMap` with `Build()`, `Update(float t, Lens lens)`, `WaterLevel(Vector3 p)`, `SpawnPoint`, `SpawnYaw`, `Palette`, `SkyColors`, `SunRotation`, `Dispose()`).
     * **ONLY ONE map is ever instantiated in Unity at a time!** Clicking another map cleanly destroys the active map's root `GameObject` hierarchy, releases dynamic meshes, swaps the **active 32-color CIELAB palette (`Lens.SetPalette(...)`), sun direction, sky/horizon colors, and water parameters**, builds ONLY the selected map, runs `Physics.SyncTransforms()`, resets `Walker`, cloth springs, `Silk`, and camera (`ResetArm()` / `Clear()`), closes the menu, and teleports Io cleanly to the new map's spawn landmark!
   - **Maps Available in Test 02L:**
     1. **`Obsidian Shoals`** *(Coastal Ruin Archipelago — cleaned up Map 1, default on startup so existing 02K tour/tests stay 100% reproducible!)*
     2. **`Verdant Frontier`** *(Huanglong-Inspired Central Plains & Forest → Golden Seashore → Snowy Mt. Firmament Ridge)*

4. **BUILD MAP 2 — `Verdant Frontier` (HUANGLONG CENTRAL PLAINS & FOREST + SEASHORE + SNOWY MT. FIRMAMENT RIDGE IN PURE RED GIRAFFE 3D PIXEL ART):**
   - **100% Original Dream Game IP** translating the breathtaking 3-biome progression of *Wuthering Waves*’ **Huanglong Central Plains → Coast → Mt. Firmament** into **Red Giraffe's authentic 3D pixel pipeline** (`Riding Horse`, `Map Showcase`, `More Maps`, `Water Tutorial`, `Train Valley`) across a sweeping, playable **`~160 m × 140 m`** region with **buttery-smooth natural transitions**:
   - **Dedicated 32-Color Red Giraffe Natural-Biome CIELAB Palette (Active When `Verdant Frontier` Loads!):**
     * Sunlit & shadow-cooling grass/forest greens: `#9CC462`, `#6E9E52`, `#3D754A`, `#1E5245`, `#113232`
     * Warm packed-earth roads, sandy beaches & timber bark: `#EBD9B5`, `#CCA97E`, `#9C7856`, `#694C3C`, `#3D2B2A`
     * Warm sunlit frontier limestone & cool slate-violet cliffs: `#D8D0C5`, `#9EA4B2`, `#69758C`, `#424D66`, `#262F47`, `#141A2E`
     * Crisp alpine snow & luminous glacier-blue snow shadows: `#F7FBFF`, `#DCEAF5`, `#A6C3DE`, `#6D8EB5`
     * 5-layer jade-turquoise ocean, stream & shore foam: `#A8F6FF`, `#4CC7CC`, `#238794`, `#125466`, `#0B2E3D`
     * Io's crimson cloak, ivory mask, red shrine lacquer & warm amber lanterns/incursion: `#FFF6DF`, `#FFDF9E`, `#FFB54C`, `#DF3648`, `#8F1D35`, `#48182C`, `#F06A3E`
   - **Continuous Sculpted Terrain & Smooth Natural Transitions (ZERO Slapped-On Overlapping Disks!):**
     * Build the landscape from a **continuous sculpted height/terrace terrain grid + sculpted mountain cliff facets** (with exact smooth biome elevation/distance blending for materials — earth road, meadow grass, coastal sand, alpine granite, snowfield!) so EVERY transition between forest → road → bridge → beach → snowy foothills → summit cliffs feels **100% physically connected and hand-crafted**!
     * **Zone A — Central Plains & Whispering Forest (`Y = +0.5 → +3.5 m`, Center/West — Spawn Landmark!):**
       - Arrival overlook on a sunlit **warm packed-earth & stepped-limestone frontier road** winding across rolling sunlit **golden-emerald meadows** (shifting to rich cool emerald-teal under shadows!).
       - Open **Whispering Forest glades** with sculpted **3-tone Red Giraffe broadleaf trees & tall coastal pines** (visible warm-brown bark trunks + root flares + 3-value sunlit/mid/shadow crowns casting crisp shadows onto sunlit earth & grass).
       - **Stone creek bridge** with sloped earthen abutments, stone wing-walls, warm amber waystone lanterns, and ruined limestone frontier pillars/arches framing the sightlines.
       - Dense swaying grass meadows strictly on grass/soil zones (NEVER piercing stone roads, bridge decks, or bare cliff rock!).
     * **Zone B — Golden-Sand Seashore & Coastal Cove (`Y = -1.40 → +1.2 m`, South/East):**
       - Smooth gentle terrain slope transitioning naturally from meadow grass → dune grass → **pale sunlit sand → wet darker shoreline sand** → rounded coastal rocks & a weathered **timber-and-stone fishing jetty** descending gently into **5-layer Red Giraffe jade-turquoise planar ocean** (fully wadeable & swimmable with real buoyancy, footprint-filtered waves, upside-down cliff/tree reflections, and organic shore foam!).
     * **Zone C — Ascending Snowy Mt. Firmament Ridge (`Y = +3.5 → +13.5 m`, North/Northwest Ascent):**
       - Seamless climb up from the Central Plains forest:
         1. **Foothill Transition (`Y = 3.5–6.0 m`):** Warm emerald grass cools naturally into **frost-dusted sage & bare slate mountain granite**, joined by **broad carved alpine stone steps, a crimson-lacquer & dark-timber mountain gate/torii, and warm amber shrine lanterns** seated cleanly into stepped rock embankments!
         2. **Snowline Pine Pass (`Y = 6.0–9.5 m`):** Sunlit **white-ivory snowdrifts (`#F7FBFF`/`#DCEAF5`) with luminous glacier-blue shadows (`#6D8EB5`/`#A6C3DE`)**, **snow-laden sculpted 3-tone mountain pines** (dark bark trunks, deep spruce undersides, crisp snow-topped crowns), and an **arched frost-stone bridge** over a steaming turquoise alpine spring!
         3. **Mt. Firmament Summit Overlook (`Y = 9.5–13.5 m`):** Dramatic **3-value sculpted alpine granite cliffs** (snow-capped horizontal ledges, climbable & readable!) crowned by a **circular frost-stone Astral Sundial / Pavilion Terrace** gazing across the ENTIRE 3-biome vista (snowy peaks → emerald plains & forest → sparkling turquoise seashore) with a **monumental distant Active Multiverse Incursion Rift** fracturing the far horizon peaks!
   - **Full Gameplay & Camera Support on BOTH Maps:** Every traversal mechanic (walk, sprint, jump, double-jump flip, dash, 3-hit combo, Silksong ground-slam, ledge hang, wall climb, swimming, water-breach jump), Fixed + Free camera, underwater view, solid collision + `ProbeNear`, and `0` coplanar overlaps (`FacetJoin`) MUST work seamlessly on BOTH `Obsidian Shoals` and `Verdant Frontier`!

5. **MANDATORY ASTRA SELF-CRITIQUE & VISUAL POLISH LOOP (DO NOT HAND OFF WITHOUT JUDGING YOUR OWN PIXELS FIRST!):**
   - **Never treat automated green checks (`67/67`, `0 overlaps`) as visual perfection!** Before recording the final release videos or handing Test 02L back to Kurt & Antigravity, you MUST run an **honest, ruthless visual & animation self-critique** on your own preflight stills and motion clips:
     1. **Scale Audit:** Inspect Io standing directly beside trees, gates, bridges, and cliffs on BOTH maps — confirm mature trees tower `5×–9×` Io's height (`8.5–15 m`) with clear walk-under trunks, never tiny half-tree shrubs!
     2. **Animation Feel Audit:** Watch Idle, Walk, Sprint, Brake, Pivot, and **every single frame of Hit 1, Hit 2, Hit 3, Dash-Strike & Ground-Slam** — catch and fix ANY lingering hip wiggle, wide arm splay, robotic twitch, or weak/missing slash anticipation & power exertion!
     3. **Surface, Color & Transition Audit:** Inspect flat ground, bridge-to-cliff joins, stair abutments, grass edges, cliffs, and ALL biome borders (Plains → Forest → Beach → Snow Foothills → Mt. Firmament Summit) — catch and fix ANY stray off-tone blobs, grass poking through stone/roads, awkward slab collisions, or flat unreadable walls!
     4. **Camera & Water Audit:** Verify grazing water, horizon mist, underwater view, and Free orbit for zero shimmer/clipping.
   - **Fix EVERY issue you discover in a dedicated internal polish pass BEFORE final capture!** Document what you caught and fixed on your own under a dedicated **`## Self-Critique & Fixes Applied Before Handoff`** section in `Test02L-Review.md`!

6. **ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (KEEP IT CLEAN!):**
   - **Always launch Unity `6000.3.30f1` via `D:\Dream Game\Launch-Unity-On-D.cmd`** (`D:\Dream Game\UnityData\`, protect `C:`).
   - Produce in `D:\Dream Game\Test02-Evidence\20261217-BlackShores-02L\`:
     1. `Play-BlackShores-02L.cmd` (Windows x64 Mono build, `0` errors / `0` warnings, own `Shoals-02L.json`).
     2. **ONE continuous `Archipelago-Tour.mp4`** (`1920×1080`, `60 fps`, Fixed High on cleaned-up `Obsidian Shoals` verifying zero regressions & zero blue-green floor blobs!).
     3. **ONE continuous `Verdant-Frontier-Tour.mp4`** (`1920×1080`, `60 fps`, traversing ALL 3 biomes of Map 2 — Central Plains & Forest → Golden Seashore & Swim → Ascending Snowy Mt. Firmament Summit — in Fixed & Free showcase views!).
     4. **ONE compact `Test02L-BadassAnim-And-MapSwitch.mp4`** proving:
        - Live **Pause → `Maps` menu switch** unloading Map 1 (`Obsidian Shoals`) and loading Map 2 (`Verdant Frontier`) + switching back (measuring zero leaked map objects & clean palette swap!);
        - Close-up showcase of the **ZERO-WIGGLE BADASS animations** (composed Idle, confident Walk, predatory Sprint + corner bank, combat slide-brake, crisp 180° pivot, Jump, Double-Jump Flip, Dash, 3-Hit Combo, and Silksong Ground-Slam!).
     5. **`Test02L-Proof.png`** (contact sheet comparing Map 1 cleanup, Map 2's 3 seamless biomes, the Maps menu, and badass animation key poses) + **ONE** bordered 1080p timing pass covering both maps, `Verification.json`, and `Test02L-Review.md`.
   - Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-03`, and `DG-06` with measured results and **stop at Test 02L for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0I. Prior Test 02K Upgrades (Completed & Retained)

0. **ENFORCE THE 5 PERMANENT RED GIRAFFE SPATIAL READABILITY LAWS — KILL FLAT-SOUP ELEVATIONS, FLOATING GRASS & INVISIBLE TREES (`Valley.cs`, `Coast.cs`, `Surface.hlsl`):**
   - **Exact map readability failures diagnosed in Kurt’s 5 new Test 02J Screenshots (`13e64703`, `b52899be`, `479a2eb9`, `a7713784`, `e09caa37`):**
     * **Flat-Soup Elevation Confusion & Stray Scribbly `brow` Lines (Screenshots 2 & 3):** Overlapping `Island()`/`Disk()` ellipses (`Landing()` lines 249–254 & similar junctions) sit `0.11–0.25 m` apart in identical flat mid-slate `#3B486B`, while `FinishCoast()` draws stray `brow` outline lines (`layer 19`) right across flat ground seams — making it impossible to tell what is a floor, a step, a wall, or a drop!
     * **Grass Piercing Curbs & Floating Over Drops (Screenshot 1):** `Blooms()` (`Valley.cs:160-175`) scatters triangles across huge blind ovals at a single flat `p.y` without raycasting `Site.Probe`, growing straight through the `RetainingWall` stone curb and hanging off cliff drops!
     * **Invisible Pitch-Black Tree Stickers (Screenshot 4):** `Pine()` (`Valley.cs:176-182`) stacks pitch-black-green cones (`0x133c3b` / `0x0c2326`) directly on top of an identical pitch-black-green `Blooms()` floor rug (`0x133c3b` / `0x0c2326`) with no visible trunk or sunlit crown — turning entire forests into flat black-green triangular smears!
     * **Flat Vertical Sea-Stack Rectangle & Stray Low-Rock Wireframes (Screenshot 5):** Tall sea stacks (`Crag`) read as flat grey rectangles with white snow caps, while tiny tide rocks get bright stray `brow` outline rings.
   - **Required permanent map fixes (codified in `SKILL.md` §5 & `DG-06` for ALL current & future maps!):**
     1. **Unmistakable Value-by-Plane Elevation Grammar:** Guarantee `>= 2` palette value steps of brightness/hue separation between brighter, calmer walkable top planes and darker, cooler vertical walls/cliffs. Eliminate ambiguous `0.15–0.45 m` overlapping flat-colored disk curbs and **suppress `brow` outlines on buried interior seams & low `< 0.75 m` rocks** so `brow` ONLY accents genuine sheer drop-offs (`depth >= 1.2 m`)! Every elevation change MUST read unmistakably as a smooth walkable slope, explicit contrasting stairs, or a real `>= 1.2 m` sculpted cliff/wall with a cast shadow at its foot.
     2. **Raycast-Grounded Ecological Grass (`Valley.cs:145-175`):** Ground EVERY grass/bloom cluster individually via `Site.Probe` on genuine walkable soil (`normal.y >= 0.85`), strictly rejecting placement on stairs, stone paths, `RetainingWall` curbs, `Site.Wall` blockers, or within **`0.35 m` of any cliff/ledge drop** (leave stone curbing and drop edges crisp and legible!). Remove pitch-black `#0C2326` floor rugs under trees/edges; use natural contrasting earth/stone border transitions so meadow edges make ecological sense.
     3. **Sculpted 3-Tone Readable 3D Trees (`Valley.cs:176-183`):** Rebuild `Pine()` (and coastal cypress/trees) into genuine Red Giraffe 3D landmarks:
        - **Visible grounded bark/driftwood trunk (`~0.8–1.6 m` visible below the lowest bough + flared root base)** on contrasting lighter earth/stone (never buried in a black rug!),
        - **Asymmetric layered overhanging branch tiers shaded in 3 distinct toon values:** bright sunlit coastal-sage/jade upper crown facets (`#4D9E86` catching directional light) → rich mid-emerald mass (`#1E6158`) → deep shadowed underside (`#0C2326` / `#133C3B`), casting crisp directional shadows across the ground for instant POV & scale reference!
     4. **Sculpted Multi-Faceted Sea Stacks (`Valley.cs` `Crag()`, `Coast.cs`):** Replace flat vertical grey pillars with angled, terraced, sunlit-vs-shaded faceted rock formations with layered horizontal basalt strata and natural base boulders (no stray white wireframe outlines on low tide rocks!).

0B. **1,000,000× COOLER CHARACTER ANIMATIONS — REAL HUMAN BIOMECHANICS + DISNEY’S 12 PRINCIPLES + STYLIZED ACTION PHYSICS (`Io.cs`, `Gesture.cs`, `Walker.cs`, `Tides.cs`, `Silk.cs`):**
   - **Exact stiffness root causes diagnosed in `Io.cs` & `Gesture.cs`:**
     * `Gesture.cs:73-96` **FREEZES BOTH ARMS at one static `rest` point** during Idle, Walk, Sprint, Turn, Brake, Jump, Double-Jump Flip, Fall, and Landing Roll!
     * `Io.cs:304` **NEVER shifts, rolls, or twists `pelvis`** (zero lateral weight shift, zero hip drop, zero counter-rotation, zero turn-banking roll, zero heel-strike/toe-off ankle articulation)!
     * Combat attacks (`Gesture.cs:45-52`), Double-Jump Flip (`Io.cs:269`), Dash, and Ground-Slam use flat uniform `SmoothStep` curves lacking real **Anticipation → Explosive Snap → Brief Impact Hold / Squash → Weighted Follow-Through & Overshoot**!
   - **Required full-body animation overhaul (keep `<= 98%` hard bone-length invariant & all 67 traversal checks!):**
     1. **Alive Contrapposto Idle:** Asymmetric relaxed stance (subtle hip shift onto support leg, unlocked off-knee), organic breathing cycle (chest rise, shoulder settle, subtle attentive head glance/micro-turn, relaxed living arm poise, breezy 24-bone cloak ripple).
     2. **Real Human Walk, Sprint, Corner Banking & Weighted Start/Brake/180° Pivot:**
        - **Active Contra-Lateral Arm Swing** (`Gesture.cs`): natural relaxed swing on walk, athletic pumping elbows on sprint (right arm forward with left leg, scaling smoothly with speed!).
        - **True Pelvic & Spine Kinetic Chain:** Lateral hip weight shift over planted foot, subtle swing-leg hip drop/roll, hip-vs-ribcage counter-rotation, **inward corner banking roll (`8–18°`)** when curving at speed, and **real foot roll** (heel-strike toe-up → flat compression → energetic toe-off push)!
        - **Start / Brake / 180° Reversal:** Forward CoM drop anticipation on start; **athletic heel-dug power brake** on sudden stop (torso leans back against momentum, off-hand balances, cloak whips forward past Io from inertia before settling + dust burst); **head-leads → shoulders → hips** crisp 180° pivot turn!
     3. **Dynamic Aerial Physics — Jump, Conservation-of-Momentum Double-Jump Flip, Freefall & Heroic Landing:**
        - **Jump Launch & Freefall:** Crisp squat-to-triple-extension upward launch (arms & needle driving up) → buoyant apex hang pose → accelerating freefall air-resistance pose (arms wide for balance, cloak streaming violently upward, knees coiled for landing, head glancing down).
        - **Double-Jump Front Flip:** Explosive launch stretch + air ring → **tight high-RPM mid-air cannonball tuck** (real conservation of angular momentum — faster mid-spin!) → **dramatic mid-air untuck flare** (limbs & cloak opening wide to arrest spin cleanly into fall!).
        - **Landing & High-Drop Roll:** Impact-velocity-scaled squash & spring rebound on normal drops; athletic tucked shoulder-roll with dust arc & 360° cloak bloom on high drops (`> 2.8 m`)!
     4. **1,000,000× Cooler Stylized Combat & Abilities:**
        - **`Q` Astral Thread Dash:** Deep sprinter-block coil (`0.03 s`) → aerodynamic horizontal spear-launch (needle forward, off-arm swept back, cloak pinned tight like a comet, **6 pose-accurate fading ghost afterimages**) → heel-dug power skid brake with forward cloak whip & dust sparks!
        - **3-Hit Needle Combo & Dash-Strike (`attack 1–4`):** Non-linear **Anticipation Coil → Explosive Whip-Snap (fast-in/slow-out) → Brief Impact Accent Hold → Follow-Through Overshoot & Stylish Needle Recovery**, with full hip→spine→shoulder→wrist torque, dynamic off-hand counter-balance, stepped footwork, and weapon wrist-whip lag!
        - **Silksong Needle Ground-Slam (`attack == 5`):**
          * **Mid-Air Inversion Hang (`~0.10 s`):** Slight apex hang-pop, body arches & flips needle point-down overhead with BOTH hands locked on the haft, cloak blooming inverted, bright needle-eye flash!
          * **Supersonic Spear-Plunge (`-22 m/s`):** Streamlined compressed dive silhouette, violent upward cloak flutter, vertical air-compression ribbons & spiral wind shear!
          * **Heavy 3-Point Superhero Ground-Pierce Impact:** Crisp impact squash/recoil, off-hand slammed into stone for stability, knee-down heroic crouch, cloak exploding radially 360° before settling under gravity, **layered unnatural winding wind-ring shockwave + radial dust burst + spiraling wind arcs**, followed by a **stylish weighted needle-pull recovery**!
        - **WallClimb, LedgeHang, Mantle & Swimming:** Muscular hip weight-shift & reaching shoulder extension on climb/mantle; fluid undulating torso/hip roll on swim & high-energy athletic launch pose on `Water-Breach Jump`!

1. **FIX MAP PASS-THROUGH CLIPPING & MULTI-LEVEL OVERHANG SUPPORT (`Walker.cs` lines 17–20, 43, 211; `Valley.cs` lines 184–194, 308–396, 513–586; `Coast.cs` lines 165–186, 247–266; `Tides.cs`):**
   - **Exact bugs diagnosed in Kurt’s 4th Test 02J Screenshot (`media_1797490973079_72fd90a9.png`) & full collision audit:**
     * **Bug A (`Walker.Sweep` & `Walker.Valid` ignore `Site.Solid`, `Site.Cliff` & `Incursion`!):** `Walker.cs:43` and `Walker.cs:211` ONLY test `1 << Site.Wall` (layer 12)! Every `stonework` mesh (`Site.Solid` layer 11 — under-stair foundations, stair cheek walls below the top rail, Portal Causeway bridge piers & east bridgehead `i >= 11`, `Threshold` boulders, Portal Arch upper stone ring, Portico lintels/roof, Sanctuary conservatory arches, `RetainingWall` spillway cheeks), every `Site.Cliff` battered rock buttress & tidal skerry (`Coast.cs:144,146`), AND all `Incursion` seabed monoliths (`Valley.cs:586`, zero collider at all!) are **100% walk-through / clip-through**!
     * **Bug B (Single-Height `Site.Probe` from `Y = 16`):** `Walker.cs:17-20` ALWAYS raycasts straight down from `Y = 16` against `1 << Site.Tread`. Whenever Io walks, jumps, or swims beneath an elevated bridge, stair overhang, arch deck, or overlapping `Island`/`Threshold` seam (e.g., swimming under the Portal Causeway or hugging a raised stair/bridge abutment), `Site.Probe` hits the **UPPER** deck instead of the floor Io is actually on — causing vertical snap-through, false dry-land stops underwater, or clipping inside the deck!
     * **Bug C (Unblocked Bridge Rails & Vertical `Tread` Side Faces):** `Portal()` (`Valley.cs:312-328`) only builds `Bridgehead cheek` colliders for `i < 11` (leaving `i = 11..39` open on the sides/piers), and `land` vertical cliff skirts are on `Site.Tread` (ignored by horizontal capsule casts).
   - **Required fixes (ZERO accidental blockage of intended climbs/routes!):**
     1. **Unify Solid Horizontal Collision (`Walker.cs`):** Include solid world architecture & obstacles (`(1 << Site.Wall) | (1 << Site.Solid) | (1 << Site.Cliff) | (1 << 10)`) in `Walker.Sweep` / `Walker.Valid` (filtering out harmless shallow floor slopes `normal.y >= cos(35°)` or keeping low-step `<= 0.18 m` treads passable via `Site.Tread` vs. steep faces `normal.y < 0.55` blocking!). Add proper solid colliders to **`Incursion` seabed monoliths (`Valley.cs:586`)**, **`Portal()` bridge piers, east bridgehead rails & under-bridge abutments**, **`Steps()` under-stair masonry & piers**, **`Threshold()` shoulder boulders**, and **`RetainingWall` spillway cheeks** — while keeping **LedgeHang / LedgeClimb / WallClimb** smoothly positioning outside `Site.Cliff` with zero self-snagging!
     2. **Height-Aware `Site.ProbeNear(Vector3 p, float refY, float stepUp, out RaycastHit hit)` (`Walker.cs`):** Stop raycasting blindly from `Y = 16` during active gameplay! Use `Physics.RaycastAll` (or cast down from `refY + stepUp`, e.g., `pos.y + 0.55f` grounded / `pos.y + 0.35f` airborne / `Water(p) + 0.25f` swimming) to select the **highest valid walkable `Site.Tread` (`normal.y >= cos(35°)`) at or below the actor's reachable ceiling (`refY + stepUp`)**, reserving the full-height `Y = 16` cast ONLY for `Reset()` / cliff-rim search! That guarantees Io can swim/walk cleanly *under* bridges and overhangs and NEVER teleports up into or clips through an overhead deck!
     3. **Automated Anti-Clip Regression Suite (`Checks.cs`):** Add explicit checks verifying Io is **physically blocked** (cannot enter/clip through): (a) Portal Causeway under-bridge piers & side cheeks, (b) `Steps()` under-stair solid masonry & flanking `Threshold` boulders, (c) `Incursion` monoliths, (d) `Site.Cliff` battered buttresses & tidal skerries during swim/airborne/dash, and (e) swimming underneath the Portal Causeway without snapping up onto the deck!

2. **UPGRADE FLAT / NEGLECTED SURFACES INTO HAND-CRAFTED RED GIRAFFE ARCHITECTURE & ROCK (`Coast.cs`, `Valley.cs`, `Surface.hlsl`):**
   - **Exact neglected surfaces diagnosed in Kurt’s Images 1, 2 & 3:**
     * **Giant Blank Dark-Navy Retaining Walls & Stair-Cheek Slabs (Images 2 & 3):** `Coast.cs:247-266` (`Steps()`) extrudes 10-meter-long blank single-quad vertical slabs (`kind = 0`, uniform solid `#26314F`/`#3B486B`), and `Valley.cs` bridge aprons, pier tubes, `Threshold` skirts, `Register`, and `Nave` have zero masonry craft!
     * **Huge Flat Pale-White Upper Plaza & Terrace Tops (Images 2 & 3):** `Surface.hlsl:72-74` (mode 6, `Y >= 3.5`) paints massive upper terraces in only 2 nearly identical flat pale swatches (`#EEF5FA` / `#D0E0EC`) with zero carved flagstone joints, weathered rock patches, or moss-edge breakup!
     * **Painted-On Flat Green Rectangular Cliff Moss & Monotonous Cliff Panels (Images 1, 2 & 3):** `Coast.cs:82-83` vertex-colors entire rectangular vertical cliff quads flat `leaf` (`#1E6158`) down half the cliff height — looking like flat green tape stuck onto a flat grey panel — while `Surface.hlsl:95-111` (mode 7) adds zero rock strata, cracks, or lichen detail, and `Coast.cs:90-98` (`fringe`) spawns razor-thin 1-px spiky whisker triangles!
   - **Required surface & geometry upgrades (ALL distance-attenuated so ZERO distant shimmer/Moiré!):**
     1. **Architectural Masonry Craft (`Coast.cs`, `Valley.cs`, `Surface.hlsl`):**
        - Structurally articulate long `Steps()` retaining walls (`Coast.cs:247-266`) and `Portal()` bridge flanks (`Valley.cs:308-328`) with **rhythmic stone pilasters/buttresses every ~2.2–2.8 m, subtle recessed arched bays/spandrels, horizontal stone stringcourses, stepped pier plinth bases, and crisp coping trims** (preserving `0` coplanar overlaps through `FacetJoin`!).
        - Add a dedicated **Architectural Masonry shader mode (`mode = 11` on `stonework`)** in `Surface.hlsl` giving large vertical walls subtle world-space **ashlar stone coursing, staggered weathered block tonal shifts (within the cool slate/basalt/steel palette), subtle top-coping highlight, and damp base darkening** — cleanly distance-faded beyond `22–38 m` in Free mode so walls read rich up close and calm afar!
     2. **Upper Terrace & Plaza Stonework Craft (`Surface.hlsl` mode 6, `Valley.cs` `Plaza()`):**
        - Enrich `Surface.hlsl:67-83` (`Y >= 3.5` and mid terraces) with **multi-scale hand-crafted coastal stonework & weathered geological strata**: subtle carved stone slab seams / radial plaza flagstone joints, weathered darker slate/steel patches (`#788DA8`, `#A3B8CC`, `#D0E0EC`, `#EEF5FA`), and subtle organic mossy/damp stone rims near *Ashen Bloom* beds and cliff edges (distance-attenuated in Free mode!).
     3. **Natural Sculpted Cliff Strata & Organic Moss (DELETE Flat Green Tape! `Coast.cs:82-83`, `Surface.hlsl:95-111`):**
        - **Remove flat vertex-colored green `Course(1)` quads completely!** Keep cliff base geometry in rock tones (`slate`/`steel`/`basalt`).
        - Add **world-space layered basalt strata, irregular vertical columnar fissures, and organic shader-draped moss** in `Surface.hlsl` mode `7`: moss clings naturally ONLY to upward-facing cliff lips/shelves (`normal.y > 0.35`) and irregular noise-eroded tendrils hanging unevenly `0.20–0.85 m` below the upper brow — NEVER a flat rectangular quad boundary!
        - Replace razor-thin spiky `fringe` whisker triangles (`Coast.cs:90-98`) with **fuller, broader leafy overhang clusters (2–3× wider curved leaf/moss clumps hugging the cliff lip)** that read cleanly at close-up Free angles without disintegrating into floating pixel dust!

3. **ELIMINATE DISTANT, WATER, GLASSHOUSE & HORIZON DISTORTION (`River.shader`, `Surface.hlsl`, `Pigment.shader`, `Valley.cs`):**
   - **Exact distortion smoking guns diagnosed in Kurt’s Images 1, 2 & 3 and 02J Showcase:**
     * **Grazing-Angle Water Hash-Scratches & Jagged Neon Foam (`River.shader:69,77-85`):** `axis.y * 7.6` (`film`) has **ZERO derivative/MIP filtering**, aliasing violently into jagged diagonal scratches across dark water at oblique/grazing angles (Image 1 bottom, Showcase `0:10`, `0:28`)! Meanwhile 4-neighbor `contact` foam draws a harsh jittering neon-cyan wireframe outline around every cliff base out to `38 m`!
     * **Glass Conservatory Screen-Door Moiré (`Surface.hlsl:18`, `Valley.cs:508-518`):** `mode = 5` glass ALWAYS runs a permanent **25% Bayer checkerboard cutout (`clip(threshold - 0.25)`)** even when `_OcclusionOpen == 0`, stacked on top of 24 dense `0.11–0.14 m` outlined ribs — creating brutal shimmering Moiré (Image 2 left)!
     * **Ruler-Straight White Horizon Stripe, Cardboard Sea Stacks & Stark Sky Band (`Valley.cs:637`, `Pigment.shader:121-131,150-163`):** Ocean stops at a square `±120 m` box and `farSea = smoothstep(65, 102, max(abs(p.x), abs(p.z)))` draws a sharp bright-white horizontal ruler line behind flat dark-grey sea-stack cutouts (Images 2 & 3), while the sky snaps along ONE razor-straight horizontal band line at the top of Image 3!
     * **Mid-Distance Outline / Trim Confetti (`Pigment.shader:132,168-183`, `Surface.hlsl:113-117`):** Outlines stay active out to `47 m` and blooms/lights don't simplify early enough, turning mid-distance islands (`20–45 m`) into noisy 1-px speckles!
   - **Required anti-distortion fixes:**
     1. **Derivative-Filtered Grazing-Safe Red Giraffe Water (`River.shader`):**
        - Compute screen-space world footprint (`float fp = length(fwidth(p))`) and grazing elevation (`float graze = saturate(abs(normalize(_WorldSpaceCameraPos - v.p).y))`): smoothly **filter out high-frequency `film` (`7.6×`) and `small` (`1.58×`) wave harmonics** as `fp` grows, `graze` drops below `0.42`, or distance exceeds `14–28 m`, leaving calm broad Red Giraffe horizontal water bands with ZERO grazing scratch aliasing! Attenuate planar reflection UV wobble (`shift`) cleanly with distance too.
        - Soften shoreline foam (`contact`) with **world-space animated foam breakup** (replacing harsh continuous 1-px neon wireframes with natural lapping coastal foam streaks), fade smoothly by `16–32 m` in Free mode, and suppress surface foam when viewing from underwater!
     2. **Zero-Moiré Glass Conservatory (`Surface.hlsl:18`, `Valley.cs:508-518`):**
        - Remove the permanent `0.25` Bayer screen-door cutout on `mode = 5` when `_OcclusionOpen == 0`! Render clean translucent-look tinted coastal glass panels (using calm aqua/ice/teal swatches + subtle sunlit sheen; reserve Bayer 4×4 cutout strictly for active `_OcclusionOpen` canopy reveal!).
        - Clean up conservatory rib cadence (wider arch bays / cleaner purlins `i % 6 == 0` instead of dense `0.11 m` overlapping sub-pixel bars) and disable noisy inner normal outlines on thin distant glass ribs.
     3. **Seamless Sea-to-Horizon Mist, Relief-Preserving Sea Stacks & Cloud-Banded Sky (`Valley.cs:637`, `Pigment.shader:121-163`):**
        - Extend the distant sea skirt radially (to `~220 m`, zero square box corners!) and replace square `max(abs(p.x), abs(p.z))` `farSea` with **smooth radial camera-distance sea-to-horizon mist (`_Palette[12] → _Palette[6] → _Palette[7] → horizon`)** so the ocean melts seamlessly into the horizon mist with ZERO bright ruler stripe!
        - Preserve subtle **15–25% sunlit-vs-shaded side tonal relief** on distant sea stacks (`45–110 m`) blended toward matching misty blue-slate (`_Palette[6]` / `_Palette[7]`) so they read as atmospheric 3D islands, never flat cardboard cutouts!
        - Add **soft layered high-altitude pixel-art cloud ribbons / broken horizon haze** in the Free-Mode sky (`Pigment.shader:121-131`, aligned with the drifting world cloud field!) so the stark ruler-straight horizontal sky band line disappears completely!
     4. **Clean Mid-Distance Simplification (`Pigment.shader:132-183`, `Surface.hlsl:113-117`):**
        - In Free Perspective, fade `inner` bright bevel outlines smoothly over `10–26 m` and non-actor `outer` dark outlines over `14–36 m` (keeping foreground & Io 100% razor-crisp while eliminating distant railing/pillar/stair confetti!); simplify distant *Ashen Blooms* (`mode = 1`) over `16–34 m` and small trim/emissive dots (`mode = 2`) over `24–54 m` (keep monumental landmarks like the Portal Arch glow and Incursion fissures readable).

4. **FULL PLAYER CAMERA-SCENARIO HARDENING (`Orbit.cs`, `Lens.cs`, `Crossing.cs`, `River.shader`, `Pigment.shader`):**
   - **Every missed camera edge case caught by code audit (`Orbit.cs`, `Lens.cs`, `Crossing.cs`):**
     1. **Underwater Camera Support (`eye.y < localWaterY`):** When the player tilts upward (`-55°`) near/in the sea (`-1.40 m`) or tidepool (`-0.065 m`) or plunges underwater, pass `_EyeUnderwater` & `_LocalWaterY` to shaders: apply **clean deep-teal Red Giraffe underwater color tint + short underwater visibility fog (`12–28 m`)**, render the underside of `River.shader` cleanly as a calm glowing sky-window / Snell's window looking up (zero broken depth-fade inversion or upside-down neon foam rings!), and prevent the camera from clipping *underneath* the solid rock floor of the elevated tidepool!
     2. **Camera Obstacle Completeness (`Orbit.cs:18`):** Add `1 << Site.Roof` (Summit Glass Conservatory & Portico awnings) and `Incursion` monolith colliders to camera obstruction handling (keeping outside-looking-in occlusion smooth via `_OcclusionOpen`, while preventing the lens from slicing halfway through glass domes or flying inside solid Incursion shards!).
     3. **Smooth Floor-Pitch Recovery & Stair-Step Vertical Damping (`Orbit.cs:48-65`, `Crossing.cs:40`):**
        - Smooth the floor-clamped vertical `back.y` pitch recovery (`SmoothDamp`) when orbiting off a platform edge while pitched below horizontal (`elevation < 0`) so the camera NEVER violently whips down in 1 frame!
        - Apply responsive vertical stair/stepping-stone damping to Free-Mode `focus.y` (smoothing small `<= 0.25 m` step hops while tracking jumps/falls/slams immediately) so running up stairs or across stepping stones feels silky smooth!
        - Softly decay `angularSpeed` across single zero-delta mouse poll frames while `dragging == true` (`Orbit.cs:34`) so slow RMB orbits never micro-stutter on 120+ Hz displays!
     4. **Fix Close-Up Giant-Face Pop-In (`Orbit.cs:56-64`, `Lens.cs:90`):** Compute Io proximity fade from **true `Vector3.Distance(eye, pivot)`** (accounting for `slide`!) and start the smooth fade earlier (`InverseLerp(1.10f, 2.25f, dist)`, clamping `slide` so the lens never slides inside Io's head) — eliminating the jarring giant close-up face pop seen at `0:20–0:22` of the 02J showcase!
     5. **Safe Pivot Clearance on Battered Cliffs (`WallClimb` / `LedgeHang`):** Offset `pivot` slightly away from `obstacles` if a `0.20 m` sphere around `focus + up*1.15f` overlaps a cliff face or tight corner so orbiting while climbing/hanging never clips into protruding rock buttresses!
     6. **Fix `+80°` Overhead False-Positive Occlusion & Loop Bug (`Lens.cs:92-105`):** Do NOT overwrite the outer `eye` vector inside the `for (int i = 0; i < 9; i++)` raycast loop! Start the lowest probe ray at `actor + Vector3.up * 0.42f` (above step risers/slopes) and use a short skin offset (`-0.08f`) so steep `+80°` overhead pitch NEVER falsely triggers Io's rose-ivory occluded silhouette on open stairs or sloped ground!
     7. **Clean `Fixed ↔ Free` Mode Switch (`Orbit.cs:19-28`):** When toggling `Fixed ON → Fixed OFF`, initialize/clamp the Free camera cleanly so it never starts buried inside a wall or pointing blindly into a cliff.

5. **MANDATORY ASTRA SELF-CRITIQUE & VISUAL POLISH LOOP (DO NOT HAND OFF WITHOUT JUDGING YOUR OWN PIXELS FIRST!):**
   - **Never treat automated green checks (`67/67`, `0 overlaps`) as visual perfection!** Before recording the final release videos or handing Test 02L back to Kurt & Antigravity, you MUST run an **honest, ruthless visual & animation self-critique** on your own preflight stills and motion clips:
     1. **Scale Audit:** Inspect Io standing directly beside trees, gates, bridges, and cliffs on BOTH maps — confirm mature trees tower `5×–9×` Io's height (`8.5–15 m`) with clear walk-under trunks, never tiny half-tree shrubs!
     2. **Animation Feel Audit:** Watch Idle, Walk, Sprint, Brake, Pivot, and **every single frame of Hit 1, Hit 2, Hit 3, Dash-Strike & Ground-Slam** — catch and fix ANY lingering hip wiggle, wide arm splay, robotic twitch, or weak/missing slash anticipation & power exertion!
     3. **Surface, Color & Transition Audit:** Inspect flat ground, bridge-to-cliff joins, stair abutments, grass edges, cliffs, and ALL biome borders (Plains → Forest → Beach → Snow Foothills → Mt. Firmament Summit) — catch and fix ANY stray off-tone blobs, grass poking through stone/roads, awkward slab collisions, or flat unreadable walls!
     4. **Camera & Water Audit:** Verify grazing water, horizon mist, underwater view, and Free orbit for zero shimmer/clipping.
   - **Fix EVERY issue you discover in a dedicated internal polish pass BEFORE final capture!** Document what you caught and fixed on your own under a dedicated **`## Self-Critique & Fixes Applied Before Handoff`** section in `Test02L-Review.md`!

6. **ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (KEEP IT CLEAN!):**
   - **Always launch Unity via `D:\Dream Game\Launch-Unity-On-D.cmd`** so caches & `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\` and `C:` stays clean.
   - Capture cleanly:
     1. **ONE continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`)** on default `Fixed ON` + `High` (showing unmistakable elevation readability, sculpted 3-tone trees with visible trunks, grounded ecological grass clear of curbs/drops, upgraded masonry retaining walls, enriched upper plazas, organic rock cliffs, clean conservatory, and zero regressions!).
     2. **ONE compact `Test02K-World-Animation-Camera.mp4`** explicitly proving EVERY fix & upgrade:
        - **Spatial Readability, Trees & Surface Craft:** Before/fixed views of Landing & sea stacks (zero flat-soup overlapping disks or stray `brow` contour scribbles!), visible 3-tone trees with grounded trunks & shadows, grounded grass stopping cleanly before curbs/drops, articulated masonry retaining walls, enriched upper plazas, organic cliffs (zero flat green tape), and zero-Moiré Glass Conservatory;
        - **12-Principles Full-Body Character Animation Showcase:** Close/mid views of alive contrapposto Idle, Walk & Sprint with full contra-lateral arm swing + pelvic shift + corner banking + heel-dug brake skid + 180° head-lead pivot, dynamic Jump & conservation-of-momentum Double-Jump Front Flip, aerodynamic Q-Dash with 6 pose-accurate ghosts, kinetic whipped 3-Hit Combo & Dash-Strike, and the cinematic heavy 3-point crouch **Silksong Needle Ground-Slam**;
        - **Grazing Water, Horizon & All Hardened Camera Scenarios:** Grazing water & seamless horizon/cloud sky, full `360°` yaw + `-55°` upward + `+80°` overhead pitch (zero false occlusion), smooth floor-edge pitch recovery, **underwater camera view** (teal haze + Snell's window), early true-distance Io fade, climb orbit, and conservatory/incursion orbit;
        - **Map Collision Proof:** Blocking on piers, under-stair masonry, `Threshold` boulders, `Incursion` monoliths, and swimming cleanly *underneath* the Portal Causeway (zero clip-through or upward deck teleport!).
     3. **Proof sheet (`Test02K-Proof.png`)** + **ONE** clean bordered 1080p timing pass (`High` / `Medium` / `Low` / `FreeHigh`), `Play-BlackShores-02K.cmd`, `Test02K-Review.md`, and `Verification.json`.
   - Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-03`, `DG-04`, `DG-05`, `DG-06`, and `DG-07` with measured results and **stop at Test 02K for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0H. Prior Test 02J Upgrades (Completed & Retained)

1. **RESTORE LIGHTING, ELIMINATE ALL MURKY GRAY/LAVENDER SLUDGE & KILL THE BLINDING YELLOW SKY BLOB (`Pigment.shader` lines 48–71, 113–122, 160–185):**
   - **Exact root causes diagnosed in Kurt’s Test 02I Screenshots 1, 2 & 3:**
     * **Bug A (Gray/Lavender Sludge Covering Ocean, Pier & Arch — Images 2 & 3):** Test 02I moved `Nearest(c)` (CIELAB palette quantization) to **line 184 AT THE VERY END** after adding `c += beam * float3(.32, .186, .045) * .58` and `lerp(c, _Palette[23], ...)`! Adding warm yellow-amber onto deep cool turquoise water (`#103A4D`) & dark slate (`#26314F`) **before** CIELAB quantization cancelled blue saturation (`Blue + Yellow = NEUTRAL GREY!`), snapping half the ocean, pier, and Portal Arch into **ugly flat murky grey `#707A8C` and dull lavender `#9E95AB`**!
     * **Bug B (Nuclear Banana-Yellow Sky Blob — Image 1):** Line 121 `Nearest(lerp(dusk, _Palette[23], smoothstep(.46, .99, shaft) * .52))` blew out 40% of the sky behind the Portal Arch into solid blinding cream-yellow because clear sky had `Shade(q) = 0`, saturating `shaft`!
     * **Bug C (Lost Crisp Diagonal God Rays):** `Shade(q)` + wide low-contrast `Shaft()` smeared light into a uniform hazy blanket instead of crisp, readable sunlit diagonal rays like Test 02G!
   - **Required fixes (EXACT Red Giraffe `Volumetric Lighting.mp4` Pass Order!):**
     1. **MOVE `if (_Quant > .5) c = Nearest(c);` BACK TO BEFORE OUTLINES & BEFORE VOLUMETRIC GOD RAYS!**
        Exact mandatory pass order: **`Base Lit Scene + Cloud Shade + (Free Distance Haze) → CIELAB Nearest(c) → Selective R/G Outlines → Subtle Warm Translucent Volumetric God Rays → Occluded Silhouette`**.
        *NEVER* run `Nearest(c)` after adding god-ray tint! That single pass-order fix immediately restores rich, vibrant turquoise water, crisp alabaster piers, deep midnight-indigo shadows, and **eliminates 100% of the murky flat grey/lavender sludge!**
     2. **Restore Crisp, Distinct, World-Locked Diagonal Volumetric Shafts (NO Blanket Fog, NO Yellow Sky Nuke!):**
        - Keep volumetric raymarching **100% world-locked** along the true 3D eye ray (`Sun(q) * (1 - Shade(q))`, ZERO camera-following fake stripes!), **but sharpen world-space cloud gap contrast (`Shade(q)`)** so sunlit columns are cleanly separated by darker cloud-shaded air — producing **unmistakable, crisp diagonal golden shafts** streaming across the archipelago in BOTH Fixed and Free camera (matching the beauty & clarity of Test 02G's rays while staying 100% physically world-locked!).
        - Composite shafts cleanly AFTER quantization & outlines as a **translucent golden light add (`c += beam * float3(.18, .13, .062) * veil`, NO `Nearest()` afterward, NO `_Palette[23]` washout!)**.
        - **Fix the Free-Mode Sky (`line 115–122`):** Keep the sky a clean, calm CIELAB-quantized Black Shores twilight-coastal gradient (indigo zenith → steel-blue mid-sky → clean pale misty horizon) with at most a **subtle, tight translucent sun-glow halo** around the actual sun direction (`pow(max(0, dot(ray, sun)), 16) * 0.22`) — **NEVER turning half the sky solid banana-yellow!**
     3. **Audit Free-Mode Distance Fog (`lines 134–142`):** Ensure near/mid-range water and terrain (`< 45 m`) receive **0.00 grey fog**, keeping water vibrant turquoise and stone crisp!

2. **ELIMINATE ALL OVERLAPPING COPLANAR Z-FIGHTING GLITCHES (`Coast.cs` lines 154–164, `Valley.cs` `Portal()`/`Plaza()`/`Threshold()`/`Pillar()`, `Orbit.cs` line 27):**
   - **Exact bugs diagnosed in Kurt’s Test 02I Screenshots 3, 4 & 5:**
     * `Coast.cs` lines 157–161 (`Steps()`) gave every stair cheek-wall/trim/balustrade block length `tread + .004f`, `tread + .003f`, `tread + .009f` — making adjacent blocks share identical coplanar side faces (`±0.000 m`) and **Z-fight violently in dotted checkerboards** whenever moving!
     * `Valley.cs` `Portal()` (`Ring()` stone housing vs. trim collar vs. light strip), `Threshold()`, `Plaza()`, and `Pillar()` placed overlapping `land`, `stonework`, `trim`, and `lights` quads/blocks within `0–0.01 m` on shared planes — causing flickering checkerboard pixels on the top of the Portal Arch (Image 3) and around every stair/pillar junction (Images 4 & 5)!
     * `Orbit.cs` line 27 set `nearClipPlane = 0.055f` with `farClipPlane = 240f` (`4,363×` ratio), crushing depth-buffer precision!
   - **Required fixes:**
     1. **Fix `Steps()` (`Coast.cs` lines 154–164):** Remove `+ .004f` / `+ .003f` / `+ .009f` block overlaps completely! Either extrude **one unified non-overlapping stepped/sloped cheek-wall & balustrade mesh per stair side**, or clamp each segment strictly to non-overlapping exact `tread` boundaries with `0.02 m` lateral separation between `stonework`, `trim`, and `land`!
     2. **Fix `Portal()` Arch, `Threshold()`, `Plaza()`, and `Pillar()` (`Valley.cs`):** Enforce clean non-overlapping geometry (`>= 0.03 m` radial/vertical separation or welded non-overlapping facets) between ALL `land`, `stonework`, `trim`, and `lights` meshes so ZERO two surfaces ever share the same plane!
     3. **Boost Depth Precision (`Orbit.cs` line 27):** Raise Free Perspective `nearClipPlane` from `0.055f` → **`0.25f`** (safe since `arm >= 0.65 m` and Io fades below `0.95 m`), giving **~4.5× better depth-buffer precision** across the entire archipelago!

3. **REBUILD CLIFF SIDES INTO NATURAL SCULPTED MULTI-TIER RED GIRAFFE ROCK FORMATIONS (`Coast.cs` lines 19–69, `Valley.cs`, `Surface.hlsl`):**
   - **Exact bug diagnosed in Kurt’s Test 02I Screenshot 6 (visible in BOTH Fixed & Free camera!):**
     * `Coast.cs` currently builds nearly vertical `90°` pitch-dark cardboard curtain walls (`projection = 0.08–0.29 m` over `2–5 m` height) capped by a flat ruler-straight horizontal grey curb (`brow.Face`) — looking completely flat, boxy, dark-black, and unnatural from both elevated and eye-level angles!
   - **Required sculptural redesign (inspired strictly by Red Giraffe’s `More Art Reference + Animations.mp4` *Train Valley* & `Map Showcase.mp4` broad 2–3 tone sculpted cliffs!):**
     1. **Natural Battered Outward Slope (`~14–22°` wider at base than crest):** Stop dropping cliffs straight 90° down! Flare rock buttresses organically outward as they descend into the sea/lower terrace (`outward flare ~0.45–1.05 m` at base with stepped angular facets — while keeping `LedgeHang` & `WallClimb` cleanly probing/anchoring to the upper climbable rim & face!).
     2. **Broad 2–3 Tone Sculpted Rock Facets & Terraced Ledges (NOT flat black panels!):** Give cliff faces **chunky faceted 3D rock blocks, protruding angular stone shoulders, recessed fissures, and broad stepped horizontal strata shelves** shaded in **3 distinct Red Giraffe cool-basalt rock values** (sunlit weathered slate-steel top bevels/shelves `#546582`/`#788DA8` catching directional sunlight → mid shadowed basalt `#26314F`/`#3B486B` → deep indigo-obsidian crevices & undercuts `#101529`/`#182038` + soft coastal sea mist near water) — clearly darker and steeper than bright walkable upper plateaus so high-ground readability stays 100% unmistakable while looking like REAL sculpted 3D coastal cliffs!
     3. **Break Up the Ruler-Straight Top Lid & Straight Waterline:** Vary brow chamfer width/height slightly with **clustered hanging moss/coastal-grass overhang tufts** spilling organically over parts of the cliff lip, and anchor **varied chunky jagged shoreline boulders & tide rocks** along the cliff base where rock meets water so neither the top rim nor the waterline ever reads like a straight cardboard cutout!
     4. **Verify Traversal Compatibility:** Keep all 67 gameplay checks (`LedgeHang`, `LedgeClimb`, `WallClimb` on all 4 orientations, `LandingRoll`, swim climb-out) passing cleanly on the new sculpted cliffs!

4. **ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (KEEP IT CLEAN!):**
   - **Always launch Unity via `D:\Dream Game\Launch-Unity-On-D.cmd`** so caches & `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\` and `C:` stays clean.
   - Capture cleanly:
     1. **ONE continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`)** on default `Fixed ON` + `High` (showing restored vibrant turquoise water, zero gray sludge, crisp warm diagonal god rays, zero Z-fighting on stairs/arch, and sculpted natural multi-tier cliffs!).
     2. **ONE compact `Test02J-Lighting-Cliffs-ZFix.mp4`** proving: Free Mode crisp sky & golden shafts (zero yellow sky nuke, zero gray sludge!), close-up walk/orbit around the Portal Arch & stair pillars (zero Z-fighting checkerboards!), and close-up Fixed + Free views of the redesigned natural battered multi-tier cliffs (plus climbing/hanging on them!).
     3. **Proof sheet (`Lighting-Cliffs-ZFix-Proof.png`)** + **ONE** clean bordered 1080p timing pass (`High` / `Medium` / `Low` / `FreeHigh`), `Play-BlackShores-02J.cmd`, `Test02J-Review.md`, and `Verification.json`.
   - Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-05`, and `DG-06` with measured results and **stop at Test 02J for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0G. Prior Test 02I Upgrades (Completed & Retained)

1. **FIX INVERTED FREE-MODE SHADOWS, MEADOW BLACKOUT & STAIR SHADOW-ACNE (`Orbit.cs` lines 23, 91–115, `DepthAndSun.hlsl` lines 7–21):**
   - **Exact bugs diagnosed in Kurt’s side-by-side Fixed-ON vs. Fixed-OFF photos:**
     * `Orbit.cs` line 114 (`GL.GetGPUProjectionMatrix(sunView.projectionMatrix, true)`) ALREADY flips Y for D3D12 render textures, AND THEN `DepthAndSun.hlsl` line 13 (`uv = sp.xy * float2(.5, -.5) + .5`) flipped Y a **SECOND TIME upside-down** — sampling shadows from the wrong half of the island!
     * `Orbit.cs` line 96 rendered non-shadow-casting layer-0 meshes (`Blooms` grass triangles, `trim` strips, `lights`!) into `_WorldSun` depth, turning sunlit *Ashen Bloom* meadows pitch dark and causing self-shadow striping across stairs and bridge decks!
     * Zero normal-offset bias in `DepthAndSun.hlsl` line 17 caused stair shadow-acne glitching across treads/risers!
   - **Required fix:**
     * **Use clean, properly aligned directional shadows in Free Mode that match Fixed Mode 100%!** Either:
       - Keep URP's real `MainLightRealtimeShadow` active in Free Mode (`renderShadows = true`, tuned with crisp shadow distance `~95 m`, proper world-space `shadowNormalBias`, and `ShadowCastingMode.Off` on grass/trim/lights) — **OR** if retaining the world-texel-locked `sunView` shadow map for zero shadow-spin crawl, **(a)** fix the D3D12 UV Y-sign (`uv = sp.xy * float2(.5, .5) + .5` when `renderIntoTexture = true`, OR use `GL.GetGPUProjectionMatrix(proj, false)` with `sp.xy * float2(.5, -.5) + .5` — **MUST verify empirically!**), **(b)** put grass/trim/lights on a non-shadow-casting layer excluded from `sunView.cullingMask` so ONLY true solid geometry casts shadows, and **(c)** apply world normal-offset bias (`p + worldNormal * 0.08`) in `Sun(p, n)` so stairs and stone have ZERO acne!
     * **Mandatory Automated Verification Gate:** Capture the **exact same camera viewpoint (`30° yaw, 40° pitch`)** in `Fixed ON` vs. `Fixed OFF` and verify sunlit blooms, bridge deck, stairs, and cast shadow directions match cleanly (no dark inverted blackout, no stair striping!).

2. **FIX WATER REFLECTIONS/STREAKS FOLLOWING THE CAMERA & FLASHING DISTANT FOAM (`River.shader` lines 53–78, `Lens.cs` lines 117–129):**
   - **Exact bugs diagnosed in Kurt’s Medal video:**
     * `River.shader` line 63 (`float2 axis = float2(dot(p, UNITY_MATRIX_V[0].xz), dot(p, UNITY_MATRIX_V[1].xz));`) bound water wave/streak noise directly to the **LIVE CAMERA MATRIX (`UNITY_MATRIX_V`)**, causing the entire ocean pattern to spin unnaturally with every camera rotation!
     * `River.shader` line 77 (`nearZ > surface - 1.58`) used a huge `1.58 m` eye-depth range across 4 cardinal screen pixels, causing broken flashing cyan foam outlines around distant rocks in Perspective!
     * `Lens.cs` `Reflect()` kept rendering planar reflection even when the camera dipped near/below water level and could misalign oblique clipping at steep angles.
   - **Required fix:**
     * **Lock 100% of ocean surface noise/streaks to FIXED WORLD-SPACE axes** (e.g., `float2 axis = float2(dot(p, float2(.866, -.5)), dot(p, float2(.5, .866)));` aligned to fixed world wind/sun direction — **NEVER `UNITY_MATRIX_V`**!) so ocean ripples, highlights, and reflections stay 100% physically anchored to the water when you orbit 360°!
     * **Verify True Planar Reflection Alignment During 360° Orbit:** Verify reflected spires/cliffs stay locked directly beneath their physical 3D objects at 0°, 90°, 180°, and 270° yaw! Cleanly fade/disable planar reflection when `scene.transform.position.y <= level + 0.12f` (underwater / grazing surface).
     * **Fix Shoreline Foam (`River.shader` line 77):** Compute foam strictly from **true vertical/depth surface intersection** (`abs(depth - surface) < 0.16` modulated gently by world ripple, plus smooth distance attenuation beyond `~35 m` in Perspective) so shoreline foam hugs near rocks & Io's swimming body cleanly with **ZERO broken flashing cyan outlines on distant cliffs**!

3. **REPLACE FAKE CAMERA-FOLLOWING SUN RAYS WITH TRUE RED GIRAFFE VOLUMETRIC LIGHTING (`Pigment.shader` lines 53–72 & 136–140):**
   - **Exact bug diagnosed in Kurt’s Medal video (`Volumetric Lighting.mp4` violation!):**
     * `Pigment.shader` lines 53–63 drew 4 hardcoded repeating stripes (`frac(a/22)`) projected along `cross(cameraForward, sunDir)` — literally swinging fake sunbeams across the world glued to your camera! And line 67 marched along `UNITY_MATRIX_V[2]` behind the wall instead of along the real eye ray!
   - **Required fix (strictly per `red-giraffe-3d-pipeline-study.md` §3C / `Volumetric Lighting.mp4`):**
     * **DELETE the fake `frac(a/22)` stripes and `across = cross(dir, sun)` completely!**
     * For every low-res pixel (including sky pixels in Free Mode when looking toward the sun!), compute the **TRUE per-pixel 3D eye ray**:
       - Fixed Ortho: `rayOrigin = p - camForward * rayLen`, `rayDir = camForward`
       - Free Perspective: `rayOrigin = _WorldSpaceCameraPos`, `rayDir = normalize(p - _WorldSpaceCameraPos)`, `rayLen = min(length(p - _WorldSpaceCameraPos), 65.0)`
     * **Raymarch (`N = 32` steps, optional tiny Bayer jitter to prevent banding)** from `t = _NearFade` to `rayLen`:
       - At each 3D point `q = rayOrigin + rayDir * t`, evaluate **REAL physical 3D sunlight visibility**:
         * `float lit3D = Sun(q) * (1.0 - Shade(q));` (real 3D shadow map occlusion from cliffs, Portal Arch, pines, and Incursion Spires **COMBINED** with real drifting world-space cloud openings!).
       - Multiply accumulated volumetric scattering by the **physical Henyey-Greenstein phase function** (`phase(dot(rayDir, _MainLightPosition.xyz), _G)` with forward-scattering `_G ~ 0.65–0.75`) and distance decay, quantize cleanly into crisp subtle bands, and composite **after outlines** (`God Rays Apply After Outlines`).
     * **Result:** Light shafts ONLY appear physically where sunlight streams through real gaps in clouds, arches, cliffs, and spires — **100% locked in 3D world space** regardless of how you spin the camera!

4. **ELIMINATE DISTANT "SLOP / DISTORTED PIXEL" ALIASING, ROTATION BREAKUP & IO-CLOAK CAMERA CLIPPING (`Lens.cs`, `Orbit.cs`, `Surface.hlsl`, `Pigment.shader`, `Display.shader`):**
   - **A. Crisp `480×270` (`4×` Exact Integer @ 1080p) + Cinematic `FOV = 42°` for Free Perspective `High` (`Lens.cs`, `Orbit.cs`):**
     * Keep `Fixed Camera Angle = ON` at our exact locked **`384×216` (`5×`) @ `24 m`** (`High`/`Medium`) and `320×180` (`6×`) on `Low`.
     * When **`Fixed Camera Angle = OFF` (Free Perspective)**: use **`480×270` (`4×` exact integer @ 1080p — +56% pixels, zero mixels!) on `High`**, `384×216` (`5×`) on `Medium`, `320×180` (`6×`) on `Low`, and tighten FOV from wide `50°` → **cinematic `42°`**! This makes distant structures ~45% sharper and dramatically cuts sub-pixel edge breakup during rotation while staying unmistakably chunky Red Giraffe pixel art!
   - **B. Distance Micro-Detail Suppression & Silhouette-Preserving Atmospheric Perspective (`Surface.hlsl`, `Pigment.shader`):**
     * **Eliminate distant white TV-static slop (`Surface.hlsl`):** In Free Perspective mode, smoothly blend distant *Ashen Bloom* blades (`mode == 1`) beyond `24–42 m` toward their calm dark-teal meadow base color (zero chaotic sub-pixel white speckles at 60 m!), and gently dampen distant micro-emissive cyan/gold trim dots (`mode == 2`) beyond `38–70 m` so distant islands read as **clean, monumental Red Giraffe architectural silhouettes** (like *Train Valley* / `Volumetric Lighting 10:46`)!
     * **Silhouette-Preserving Horizon Haze (`Pigment.shader` lines 92–117):** NEVER fog distant structures into the exact same color as the sky (`_Palette[7]`)! Keep distant terrain/buildings (`35–105 m`) separating cleanly in **cool deep mist-slate (`#3B486B` / `#546582` → `#788DA8` at extreme range)** against a **clearly brighter misty horizon sky (`#A3B8CC` / `#D0E0EC`)** so every distant conservatory dome, pillar, and Incursion spire reads crisply!
   - **C. Rotation-Invariant Creases, Clean Stairs & Crisp Default `Rotation Smoothing = Off` (`Pigment.shader` line 131, `Display.shader`, `Preferences.cs`):**
     * Fix `Pigment.shader` line 131 `a.z >= b.z` inner-crease tie-breaker (world-space `Z` flips/breaks randomly during 360° yaw!) to a **world-stable directional tie-breaker (`dot(a.xyz, _MainLightPosition.xyz) >= dot(b.xyz, _MainLightPosition.xyz)`)**, and exclude stairs (`mode == 8`) from noisy normal-crease flicker.
     * **Default `Rotation Smoothing` to `Off`** so pixels stay 100% razor-crisp and palette-exact at all times! When the player optionally enables `Subtle`, run it strictly **pre-quantization** (NEVER muddy off-palette post-quantization blur in `Display.shader`!) paired with silky exponential angular damping (`Orbit.cs`) so camera orbits feel smooth asf!
   - **D. Eliminate Camera Clipping Inside Io’s Cloak (`Orbit.cs` line 54, `Surface.hlsl`):**
     * Fix Kurt's Medal video `0:06`/`0:08` full-screen solid red/black flash! Raise minimum pull-in floor cleanly (`allowed = Max(0.65f, hit.distance - 0.12f)`) AND **smoothly Bayer 4×4 dither-fade Io's mesh (`_IoFade`) whenever `arm < 1.55 m` (fully invisible below `0.95 m`)** — exact Wuthering Waves / Roblox behavior so the camera NEVER flashes inside Io's cloak!

5. **MANDATORY ASTRA SELF-CRITIQUE & VISUAL POLISH LOOP (DO NOT HAND OFF WITHOUT JUDGING YOUR OWN PIXELS FIRST!):**
   - **Never treat automated green checks (`67/67`, `0 overlaps`) as visual perfection!** Before recording the final release videos or handing Test 02L back to Kurt & Antigravity, you MUST run an **honest, ruthless visual & animation self-critique** on your own preflight stills and motion clips:
     1. **Scale Audit:** Inspect Io standing directly beside trees, gates, bridges, and cliffs on BOTH maps — confirm mature trees tower `5×–9×` Io's height (`8.5–15 m`) with clear walk-under trunks, never tiny half-tree shrubs!
     2. **Animation Feel Audit:** Watch Idle, Walk, Sprint, Brake, Pivot, and **every single frame of Hit 1, Hit 2, Hit 3, Dash-Strike & Ground-Slam** — catch and fix ANY lingering hip wiggle, wide arm splay, robotic twitch, or weak/missing slash anticipation & power exertion!
     3. **Surface, Color & Transition Audit:** Inspect flat ground, bridge-to-cliff joins, stair abutments, grass edges, cliffs, and ALL biome borders (Plains → Forest → Beach → Snow Foothills → Mt. Firmament Summit) — catch and fix ANY stray off-tone blobs, grass poking through stone/roads, awkward slab collisions, or flat unreadable walls!
     4. **Camera & Water Audit:** Verify grazing water, horizon mist, underwater view, and Free orbit for zero shimmer/clipping.
   - **Fix EVERY issue you discover in a dedicated internal polish pass BEFORE final capture!** Document what you caught and fixed on your own under a dedicated **`## Self-Critique & Fixes Applied Before Handoff`** section in `Test02L-Review.md`!

6. **ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (KEEP IT CLEAN!):**
   - **Always launch Unity via `D:\Dream Game\Launch-Unity-On-D.cmd`** so caches & `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\` and `C:` stays clean.
   - Capture cleanly:
     1. **ONE continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`)** on default `Fixed ON` + `High` (confirming real volumetric god rays + world-locked water + zero regressions!).
     2. **ONE compact `FreeCam-Fidelity-Showcase.mp4`** proving ALL 5 fixes live:
        - Exact same angle (`30° yaw, 40° pitch`) toggling `Fixed ON` vs. `Fixed OFF` (identical bright sunlit blooms, bridge, stairs, and shadows!),
        - Full 360° orbit showing **water streaks & planar reflections staying 100% world-locked** (zero turntable spin!),
        - **Physically grounded volumetric god rays** streaming through real cloud gaps/Portal Arch/Incursion spires (zero camera-following stripes!),
        - **Crisp distant buildings & Incursion spires** at `480×270` / `42°` FOV with clean silhouettes (zero white bloom static!),
        - Tight cliff-wall pull-in showing smooth Io dither fade (zero red-cloak screen flash!).
     3. **Proof sheet (`FreeCam-Parity-And-Volumetrics-Proof.png`)** showing side-by-side `Fixed ON` vs `Fixed OFF` at the same angle, 360° reflection lock, distant building clarity, and real volumetric shafts, **ONE** clean bordered 1080p timing pass, `Play-BlackShores-02I.cmd`, `Test02I-Review.md`, and `Verification.json`.
   - Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-04`, and `DG-05` with measured results and **stop at Test 02I for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0F. Prior Test 02H Upgrades (Completed & Retained)

1. **TOP-RIGHT MENU BUTTON + CLEAN NATIVE-RESOLUTION PAUSE MENU (`Resume` / `Settings` / `Exit`):**
   - **Strictly Native Display Resolution UI:** Render all HUD/menu panels cleanly at native output resolution (NEVER through the `384×216` pixel grid!) using a refined Black Shores obsidian/alabaster/cyan theme (clean spacing, crisp typography, clear hover/active states — no cluttered debug boxes!).
   - **Always-Visible Top-Right Settings/Menu Button:** Place a clean button in the top-right corner (`Settings` / gear-menu icon). Clicking it MUST consume the mouse event so clicking the button NEVER triggers Io's `Left-Click` attack!
   - **`Esc` Key Behavior:** Pressing `Esc` toggles the Pause Menu (`Resume` | `Settings` | `Exit`) instead of abruptly quitting the game! Clicking **`Resume`** (or pressing `Esc` again) closes the menu and resumes play; clicking **`Exit`** quits cleanly.
   - **Clean Pause & Live Preview:** Freeze simulation ticks (`Walker.Drive`) and camera orbit while the Pause/Settings menu is open; keep the translucent backdrop open so toggling **Graphics Level (`Low`/`Medium`/`High`)** or **Fixed Camera Angle (`ON`/`OFF`)** updates the live 3D scene behind the panel immediately!
   - **Settings Persistence:** Save/load user settings cleanly via a lightweight JSON file beside the player/D:-safe settings path (zero `C:` bloat) and never expose old debug number hotkeys (`0–9`).

2. **TABBED SETTINGS MENU — `Video` | `Audio` | `Controls` (ALL INTERACTIVE & TOGGLEABLE):**
   - **Tab 1 — `Video`:**
     1. **Graphics Quality Preset (`Low` | `Medium` | `High`, default `High`):**
        - **`High` (Flagship Red Giraffe Default):** `384×216` (`5×` @ 1080p), 32-color Black Shores CIELAB quantization ON, selective `R/G` outlines ON, full 5-layer water WITH dual planar reflections (`mirror` + `basinMirror`) ON, world-space stepped cloud shadows ON, diagonal volumetric god rays ON, smooth Bayer 4×4 canopy & rose-ivory occlusion ON, full bloom parting & ambient motes.
        - **`Medium` (Balanced Red Giraffe):** `384×216` (`5×` @ 1080p), 32-color CIELAB quantization ON, selective `R/G` outlines ON, stepped cloud shadows ON, crisp shoreline-foam water with **planar reflection cameras disabled (`_Reflect = 0`, `mirror.enabled = basinMirror.enabled = false`) and volumetric god rays disabled (`_Rays = 0`)**.
        - **`Low` (Performance Red Giraffe):** Crisp **`320×180` (`6×` exact integer scale @ 1080p — zero mixels!)**, CIELAB quantization ON, crisp actor silhouette outline kept, planar reflections OFF, god rays OFF, cloud shadows OFF (`_Cloud = 0`), simplified water & reduced ambient motes.
     2. **Fixed Camera Angle (`ON` | `OFF`, default `ON`):**
        - **`ON`:** Keeps our exact current `30° yaw / 40° pitch` elevated orthographic pixel-snapped camera (`<= 0.50 px` residual, 100% zero-shimmer!).
        - **`OFF`:** Switches live to the **True Roblox / Wuthering Waves Right-Click-Hold Free 3D Perspective Orbit Camera**!
     3. **Rotation Smoothing (`Off` | `Subtle`, default `Subtle`):** Red Giraffe's motion-gated anti-crawl softening active *only* during active Free-Camera rotation velocity, snapping instantly back to 100% razor-crisp pixels the moment rotation stops!
     4. **Window Mode (`Bordered 1080p` | `Fullscreen`)** and **Frame Rate Cap (`60` | `120` | `Uncapped`)** — live toggleable!
   - **Tab 2 — `Audio`:**
     - Interactive sliders & toggles persisted cleanly: **Master Volume** (`0–100%`, wired live to `AudioListener.volume`), **SFX Volume** (`0–100%`), **Music / Ambience Volume** (`0–100%`), and **Mute All** (`ON` / `OFF`). *(Note clearly in `Test02H-Review.md` that audio UI/state is live while authored game SFX/BGM clips are scheduled for a later stage.)*
   - **Tab 3 — `Controls`:**
     - **Interactive Key Rebinding** (click any action → `"Press any key..."` → rebinds cleanly with duplicate conflict handling; `Esc` cancels listen; **`Reset to Defaults`** button):
       * Move Forward (`W`), Move Back (`S`), Move Left (`A`), Move Right (`D`), Sprint (`LeftShift`), Jump (`Space`), Dash (`Q`), Attack / Slam (`Mouse0` / `J`), Return to Pier (`R`), Controls HUD (`F1`).
     - **Free Camera Settings:** **Mouse Sensitivity** slider (`0.2× – 3.0×`, default `1.0×`) and **Invert Camera Y-Axis** (`ON` / `OFF`, default `OFF`).

3. **TRUE ROBLOX / WUTHERING WAVES FREE 3D PERSPECTIVE ORBIT CAMERA (`Fixed Camera Angle = OFF`) + 4 RED GIRAFFE ANTI-GLITCH STABILIZERS (`Lens.cs`, `Pigment.shader`, `River.shader`, `Silk.cs`, `Io.cs`, `Crossing.cs`):**
   - **Exact Roblox / Wuthering Waves Interaction Feel:**
     * Cursor remains visible during free play so the player can click the top-right Settings button anytime.
     * **Hold Right-Click (`Mouse1`) + Drag Mouse:** Temporarily hides & locks cursor (`CursorLockMode.Locked`) while Right-Click is held so the player can spin **infinitely in any direction without hitting monitor edges** (restoring cursor cleanly on release!), orbiting smoothly **360° horizontally (yaw)** and **full vertical pitch (`-55°` below Io looking UP when jumping, at cliff edges, or underwater ↔ `+80°` looking straight down from overhead!)** around Io's torso pivot (`pos + Vector3.up * 1.15f`).
     * **Mouse Scroll Wheel:** Smoothly zooms orbit distance (`4.5 m` close hero action cam ↔ `16.0 m` wide scenic view, default `~9.5 m`).
     * **Spring Collision Pull-In:** `SphereCast` from Io's pivot to desired camera position against `Site.Solid | Site.Tread | Site.Wall` so orbiting into ground or behind cliffs smoothly pulls the camera forward (sliding along flat ground when standing on land while allowing true below-character upward angles off cliffs, mid-air, or underwater!).
     * **Live Camera-Relative Movement (`Crossing.cs`):** Replace hardcoded `Quaternion.Euler(0, 30, 0)` with **`Quaternion.Euler(0, lens.LiveYaw, 0)`** (`30°` when Fixed ON; live orbit yaw when Fixed OFF) so `WASD`, sprint, dash, swim, and wall-relative cliff climbing ALWAYS align intuitively with the direction you rotated the camera!
   - **4 Mandatory Red Giraffe Anti-Glitch Stabilizers + Full Pipeline Support (`FOV ~50°`, `farClipPlane = 240 m` in Free Mode — prevent "HELLA glitchy" crawl!):**
     1. **World-Texel Stabilized Directional Shadows:** Keep main directional shadow-cascade projection stabilized to world-space shadow texels so cast shadows NEVER boil or crawl like TV static when orbiting 360°!
     2. **Universal `EyeDepth(raw)` + Distance-Scaled Anti-Strobe Outline Bias + Sky Exclusion (`Pigment.shader` & `River.shader`):** Replace orthographic-only `LinearDepthToEyeDepth(raw)` with:
        ```hlsl
        float EyeDepth(float raw){
            return unity_OrthoParams.w > 0.5 ? LinearDepthToEyeDepth(raw) : LinearEyeDepth(raw, _ZBufferParams);
        }
        ```
        In Free Perspective mode, scale `_EdgeDepthBias` / `_EdgeNormalBias` smoothly with distance (keeping crisp 1-px outlines on Io & near architecture while stopping distant edges from strobing like disco static!), and **exclude far-plane sky pixels from `_Lines` outlines**!
     3. **Smooth Angular Damping:** Smooth raw mouse orbit deltas (`SmoothDamp`/exponential ease) so mouse micro-steps never jitter harshly across pixel columns.
     4. **Motion-Gated `Rotation Smoothing` (`Off` / `Subtle` toggle in Video Settings):** Per Red Giraffe's `The Secret to Smooth 3D Pixel Cameras.mp4`, when enabled (`Subtle`), apply a light velocity-gated softening filter *strictly while the camera is actively rotating* (fading to `0` immediately upon stopping so standing/moving pixels stay 100% razor-crisp!).
     5. **Planar Reflection Sync, Black Shores Sky Gradient & Camera-Basis Billboards:**
        - Update `Lens.cs` `Reflect()` to copy `scene.orthographic`, `scene.fieldOfView`, `scene.nearClipPlane`, `scene.farClipPlane`, and `scene.orthographicSize` (and disable reflection cameras completely on `Medium`/`Low`).
        - Render a clean **CIELAB-quantized Black Shores vertical sky gradient** (midnight-indigo zenith `#101529` → dusk slate-teal `#182038`/`#26314F` → pale misty horizon `#788DA8`/`#A3B8CC`) + gentle distance horizon haze blending the `±96 m` ocean edge seamlessly into the sky when looking toward/above the horizon!
        - Orient 1-px sparks, pollen motes, and splash flecks (`Silk.cs`, `Io.cs`, `Valley.cs`) to live `scene.transform.right`/`up` instead of hardcoded `40°/30°`!
        - **Presentation Pass (`Lens.cs`):** Keep Fixed (`ON`) 100% identical to Test 02G (`(N+2)×(H+2)` overscanned pixel-snapped compensation, `<= 0.50 px` residual); in Free (`OFF`), present the exact integer-scaled point-sampled RenderTexture (`384×216` @ `5×` on High/Medium; `320×180` @ `6×` on Low) cleanly centered on `MAIN CAMERA` with zero mixels!

4. **ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (KEEP IT CLEAN!):**
   - **Always launch Unity via `D:\Dream Game\Launch-Unity-On-D.cmd`** so caches & `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\` and `C:` stays clean.
   - Capture cleanly:
     1. **ONE continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`)** on default `Fixed Camera Angle = ON` + `High` (proving zero regressions on Test 02G!).
     2. **ONE compact `Camera-And-Settings-Showcase.mp4`** demonstrating: clicking the top-right Settings button → Pause (`Resume`/`Settings`/`Exit`) → cycling `Video` Graphics `High` → `Medium` → `Low` → `High` live → toggling **`Fixed Camera Angle: OFF`** → smooth 360° Right-Click-Hold orbit + low-angle hero pitch + scroll zoom + camera-relative running/jumping/dashing/ground-slam around the Portal Arch & Incursion Spires → toggling **`Fixed Camera Angle: ON`** back cleanly!
     3. **Proof sheet (`Camera-And-Quality-Proof.png`)** comparing `Low` vs `Medium` vs `High` + Fixed vs Free low-angle vista + Settings UI at native resolution, **ONE** clean bordered 1080p timing comparison (`Low` / `Medium` / `High` + Free Cam), `Play-BlackShores-02H.cmd`, `Test02H-Review.md`, and `Verification.json`.
   - Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), and `DG-04` with measured evidence (separating tested vs. untested items) and **stop at Test 02H for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0E. Prior Test 02G Upgrades (Completed & Retained)

1. **FIX CONFUSING WALL-CLIMB DIRECTION REVERSAL (`Crossing.cs` line 66, `Tides.cs`):**
   - **Exact bug diagnosed in Kurt’s Test 02F Screenshot 1 & code:**
     * `Crossing.cs` line 66 (`if (w.OnWall) control = Vector3.Cross(Vector3.up, -w.ledgeNormal)*KeyAxis(D,A) - w.ledgeNormal*KeyAxis(W,S);`) overrode camera-aligned `WASD` while climbing! So when Kurt walked/jumped **South (`S`)** into a north-facing cliff and attached, holding `S` suddenly climbed **DOWN** instead of **UP**, forcing an awkward instant finger reversal to `W`!
     * Meanwhile `Tides.cs` line 72 (`float up = -Vector3.Dot(input, ledgeNormal);`) ALREADY supports intuitive wall-relative climbing when fed clean world-space `input`!
   - **Required fix:**
     * **DELETE the `if (w.OnWall)` keyboard remapping in `Crossing.cs` line 66!** Pass the exact same consistent camera-aligned world `input` (`WASD`) straight to `w.Drive(...)` in ALL states!
     * Pushing **toward the cliff you are facing** (`-dot(input, ledgeNormal) > 0.35`, i.e., keeping the exact key held when jumping into a north, south, east, or west cliff!) climbs **UP** smoothly and auto-mantles at the crest! Pushing **away from the cliff** climbs **DOWN**; pressing **parallel along the cliff** traverses sideways in the screen direction you press!
     * Make `LedgeHang` climb-down consistent across all 360° cliff orientations (`Shift` + pushing **outward away from the ledge** instead of hardcoded `Shift + S`) and update the `F1` Controls HUD text cleanly!

2. **ELIMINATE CONFUSING ELEVATED POND FLOATING ABOVE THE SEA (`Valley.cs` `Landing()`/`Ocean()`, `Tides.cs`):**
   - **Exact bug diagnosed in Kurt’s Test 02F Screenshot 2 & code:**
     * The elevated `Tide basin` (`Y = -0.065 m`) extended almost flush to the sheer cliff lip `1.34 m` above the open sea (`Y = -1.40 m`) with only a razor-thin grey sliver separating identical water planes, making it impossible to read as a perched cliffside pond above the ocean!
   - **Required fix:**
     * **Enclose the elevated tidepool cleanly inside an unmistakable 360° raised basalt & stone retaining berm (`Y = +0.18..+0.42 m`, `0.55–0.90 m` thick solid rock/masonry rim)** around every cliff-facing edge so the basin unmistakably reads as a **carved spring-fed tidepool terrace** high above the ocean (NEVER bleeding to a razor sliver over the cliff!).
     * Sculpt a **clear stepped stone weir notch & cascading turquoise-white pixel waterfall** on the cliff rim visibly pouring from `Y = -0.065 m` down the `1.34 m` dark basalt cliff wall into a foaming plunge pool at sea level (`Y = -1.40 m`)! Keep the shallow tidepool bed legible (warm-pale submerged stepping stones & clear shallow turquoise) contrasting clearly against the deep dark indigo-teal sea below!

3. **FIX DISCONNECTED / SLICED PORTAL WEST STAIRCASE & AUDIT ALL STAIR JOINS (`Valley.cs` lines 212–221, `Coast.cs`):**
   - **Exact bug diagnosed in Kurt’s Test 02F Screenshot 3 & code:**
     * `Portal()` line 212 runs `Steps(P(-13,-11), P(-10,-11,.6f), 6)` due East (`+X`, `90°`), while `Path(0)` starts at `(-10, -11, 0.6)` with tangent `Path'(0) = (12, 24)` (`NNE`, `26.6°`). Because the causeway deck swings `63.4°` off-axis across `Path(0)`, a sharp rectangular corner of the causeway slab juts diagonally right across the upper treads of the staircase, visually slicing the steps in half and disconnecting the stair railings from the causeway parapet!
   - **Required fix:**
     * **Insert a flush, continuous circular/octagonal Stone Bridgehead Landing Apron at `Path(0)` (`Y = 0.60 m`)** (or align the staircase run cleanly collinear with `Path'(0)`) so the west staircase terminates into a flat, unbroken top landing with **continuous joined stone cheek-walls/balustrades and ZERO overhanging deck slabs slicing across treads**!
     * **Audit EVERY `Steps()` and `Threshold()` across all 5 zones** (`Landing`, `Portal`, `Terraces`, `Sanctuary`, `Reef`, `Outcrops`) to verify every single top and bottom stair mouth meets its landing flush with zero angular overhangs or disconnected rails!

4. **FIX SWIMMING JUMP, DELETE RIGID 2-LINE WAKE STICKS & ALIGN WATER STRICTLY TO RED GIRAFFE’S `Water Tutorial.mp4` (`Tides.cs`, `Silk.cs`, `River.shader`):**
   - **A. Real Buoyant Water-Breach Jump (`Tides.cs` line 124–127 & `Walker.cs` line 311):**
     * **Bug:** `vertical = 2.6f` from root depth `waterY - 0.85 m` only rose `0.19 m` (`2.6² / 36`) — Io never even cleared the water surface!
     * **Fix:** Upgrade Swimming Jump (`Space` in `State.Swimming`) to a **snappy, clearly felt Water-Breach Jump (`vertical = +5.2 m/s`, launching from `pos.y = Max(pos.y, top - 0.55f)` so Io clears `~0.75 m` visibly above the water surface!)** with an upward cyan-white pixel splash ring, brief `0.15 s` re-entry grace while ascending, and `airJumpsRemaining = 1` cleanly enabled so players can leap out onto piers/rocks OR chain straight into a **Double-Jump Front Flip**, **Wall-Climb**, or **Needle Ground-Slam**!
   - **B. Delete the Rigid 2-Line V-Sticks Following Io (`Silk.cs` lines 153–160, Screenshot 4):**
     * **Bug:** `Silk.cs` lines 153–160 drew two solid geometric beams glued directly to `w.pos` and `w.yaw`, popping on as rigid ski poles translating with Io!
     * **Fix:** **DELETE `Silk.cs` lines 153–160 completely!** Replace with a **pooled world-space swim-ripple trail** (dropping stationary world-space concentric pixel ripple rings & sparse 1-px foam flecks every `~0.30–0.40 m` of swim movement that **stay anchored in world space** behind Io as they gently expand, break apart, and fade out over `~0.75 s` — ZERO rigid beams translating with the player!).
   - **C. Fix Ocean Shader to Strictly Match Red Giraffe’s `Water Tutorial.mp4` (`River.shader` lines 38–55):**
     * **Bug:** `River.shader` lines 39–40 (`sin(axis.y*6.3 + ...) + sin(axis.x*1.8 + axis.y*2.4 + ...)` + `step(1.26, glint)`) created artificial flat cyan oval polka-dot pancakes scattered across the sea!
     * **Fix:** Follow `red-giraffe-3d-pipeline-study.md` §3D (`Water Tutorial.mp4` `05:50–12:22`) strictly:
       1. Calm standing dual-sine vertex wave swell (`Wave1 * Wave2`),
       2. Clean shallow-to-deep turquoise absorption + depth-weighted refraction (`* depth_fade_raw`),
       3. **Crisp 1-px depth-intersection shore & swimmer-body foam** (so Io's body naturally generates authentic 1-px Red Giraffe foam rings right where she intersects the water plane!),
       4. Calm darker upside-down planar reflections, and
       5. **Horizontally stretched (`Stretch X: ~2.8–3.5, Y: 1.0`), slow counter-scrolling smooth noise surface highlights at subtle low alpha/amount** — ZERO round oval polka-dots!

5. **NEW MECHANIC — JUMP + CLICK & DOUBLE-JUMP + CLICK = SILKSONG NEEDLE GROUND-SLAM + UNNATURAL WINDING WIND-RING IMPACT (`Walker.cs`, `Io.cs`, `Gesture.cs`, `Silk.cs`):**
   - **Trigger:** Pressing **`Left-Click` (`J`)** while `Airborne` — works identically after a **single Jump**, during/after a **Double-Jump Front Flip**, or after a **Water-Breach Jump / Wall Kick-Off** (replaces Test 02E/02F's hovering airborne spin `attack == 5`)!
   - **Choreography (`Walker.cs`, `Io.cs`, `Gesture.cs`):**
     1. **Mid-Air Coil & Needle Invert (`~0.08 s`):** Cleanly cancels flip/upward velocity, flips the articulated silver needle (`weaponPivot`) **straight point-down vertically** gripped firmly below Io, crimson 8-lobe cloak whipping sharply upward above her shoulders like a taut inverted bell!
     2. **Blistering Vertical Plunge Dive (`vertical = -20 m/s` straight down):** Needle-first vertical plunge with subtle thin vertical pixel wind-slipstream lines rising behind Io!
     3. **Ground Impact Pierce (`~0.30 s` landed impact hold + smooth recovery):** The instant Io contacts walkable ground (`Site.Probe`): **drives the silver needle straight vertically into the ground**, Io lands in a dramatic low crouched three-point pierce pose gripping the planted hilt, brief crisp impact punch (`~0.04 s` hold), 8-lobe crimson cloak flaring sharply outward from the shockwave, then stylishly pulls the needle free back to sling/idle (cancellable late in recovery via `Q` dash or movement!).
     4. **Unnatural Winding Wind-Ring Impact VFX (`Silk.cs`, strictly on the `384×216` native pixel grid!):**
        - From the exact needle impact center on the ground, emit a **winding, asymmetrically warped unnatural circular wind shockwave**:
          * Outer warped wind crest ribbon: `r(θ) = R(t) * (1 + 0.16*Sin(3*θ + ω*t) + 0.11*Cos(5*θ - 1.7*ω*t) + 0.07*Sin(8*θ))` — unmistakably organic, jagged/unnatural wind distortion (NOT a sterile uniform geometric compass circle!).
          * Plus **2–3 wispy spiraling wind arcs winding outward from the center** in pale wind-ivory & cool misty cyan (`#EEF5FA` / `#A8F6FF` / `#D0E0EC`), expanding cleanly from `0.25 m → ~3.2 m` while **slowly thinning, breaking apart, and fading out gracefully over `~0.55–0.65 s`**!
     5. **Deep-Water Plunge Synergy:** Performing the Needle Ground-Slam over deep water carries the `-20 m/s` dive velocity straight into `Plunge()` for an **ultra-deep underwater plunge + dramatic splash crown** before buoyancy floats Io back up!

6. **CLEAN ONCE-PER-ITERATION DOCUMENTATION CAPTURE CADENCE (CLARIFIED BY KURT):**
   - **DO NOT** record continuously during live play or spam redundant capture loops!
   - At the end of this build iteration (**Test 02G**), capture cleanly:
     1. **ONE continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`, `5×` upscale)** showing the enclosed tidepool & waterfall, fixed flush Portal west staircase, true Red Giraffe water, and all 5 zones.
     2. **ONE focused `Test02G-Fixes-And-Slam.mp4`** proving: wall-relative climbing (approaching a north-facing cliff holding `S` and climbing straight UP without flipping keys!), buoyant Water-Breach Jump out of the sea + world-space swim ripples, Jump + `LMB` Needle Ground-Slam with the expanding unnatural winding wind-ring shockwave, Double-Jump Front Flip → `LMB` Needle Ground-Slam, and Needle Ground-Slam plunging deep into the sea!
     3. **One clean bordered 1080p timing pass** (not 10 redundant multi-switch trials unless diagnosing a specific regression), plus `Play-BlackShores-02G.cmd`, `Test02G-Review.md`, proof sheet(s), and `Verification.json`.
   - Always launch Unity via `D:\Dream Game\Launch-Unity-On-D.cmd` so caches & `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\`. Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12), `DG-03`, and `DG-06` with measured results and **stop at Test 02G for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0D. Prior Test 02F Upgrades (Completed & Retained)

1. **BREAK REPETITIVE PATTERNS & RESTORE ORGANIC NATURAL RED GIRAFFE LOOK (`Coast.cs`, `Valley.cs`, `Surface.hlsl`):**
   - **Exact bugs diagnosed in Kurt’s Test 02E Screenshot 1 & code:**
     * `Coast.cs` lines 14–46 chop EVERY cliff contour into uniform `0.42 m` segments emitting identical vertical triangular ribs + uniform `1.19 m` horizontal stripes (`Sin(p.x*4.7f + p.z*2.2f)`), creating a repeating "corrugated metal / barcode" pattern on every cliff face!
     * `Valley.cs` lines 77–84 (`Island()`) scatter dozens of tiny identical oval puddle blobs (`Disk(landstone, ..., 7)`) over every slab, and `Terraces()` line 298 (`for(int i=0; i<4; i++) Disk(...)`) stamps 4 identical pill-shaped stepped slabs in a row!
     * `Surface.hlsl` lines 63–68 paint ALL mode-6 terrain tops across the entire island into 3 flat uniform height bands, ignoring organic biome/weathering variation; `Blooms()` dumps bright white speckles directly on bare uniform grey stone with no natural mossy/soil meadow skirt underneath.
   - **Required fixes (strictly inside Red Giraffe’s 32-color Black Shores palette & broad-plane philosophy!):**
     * **Organic Variable-Facet Basalt Cliffs (`Coast.cs`):** Replace uniform `0.42 m` repeating ribs & `1.19 m` stripes with **irregular, variable-width organic rock facets & chunky boulder buttresses** (`0.65–1.85 m` randomized widths, varied bevel angles, asymmetric natural strata breaks, occasional dark-green/teal coastal moss overhangs along the brow, and grounded talus boulders nestled at cliff bases) — keeping 02E’s crisp 2+ value-step dark obsidian drop-off readability while looking genuinely hand-sculpted!
     * **Delete Cookie-Cutter Oval Stamps & Stamped Slabs (`Valley.cs`):** Delete the tiny scattered oval blobs in `Island()` lines 77–84; replace the 4 identical pill slabs (`Terraces()` line 298) with **asymmetric sculpted rock crags / varied multi-point headland terraces**; give each of the 5 zones distinct surface/masonry personality so textures/patterns never feel pasted repeatedly.
     * **Broad Calm Biome & Ground Strata Variation (`Surface.hlsl` lines 63–68):** Replace flat uniform height-only tinting on mode-6 ground with **broad, calm low-frequency world-space organic patching** (damp coastal basalt near water, weathered slate terraces, rich dark mossy-teal earth beds directly beneath *Ashen Bloom* clusters so flowers blend organically instead of reading like static noise on grey concrete, and sunlit carved alabaster on upper sanctuaries). Keep color patches **broad and quiet** so CIELAB quantization forms painterly Red Giraffe clusters with zero high-frequency noise!

2. **FIX SPATIAL PORTAL RING OPTICAL ILLUSION, OCCLUSION CONTRAST & MAP CONSISTENCY (`Valley.cs` lines 228–249, `Pigment.shader` line 126):**
   - **Exact bugs diagnosed in Kurt’s Test 02E Screenshot 2 & code:**
     * `Valley.cs` lines 233–243 place a full 360° ring at `center = basePt + U * 4.39f` with `Ring(a, 4.28f)` + outer trim `4.65` + rotating `Orbit(..., 4.53f)` hovering/clipping right through the walkable floor at waist height, aligned obliquely (`axis = R(45°)`) right above two matching concentric cyan floor rings (`4.92f` / `3.42f`). In orthographic projection, this creates an Escher illusion where you cannot tell if Io is above, below, in front of, or behind the circle!
     * `Pigment.shader` line 126 tints Io’s behind-solid occluded silhouette with `_Palette[15]` (bright cyan) — the **exact same color as the Portal Ring**, making Io visually fuse into the ring whenever behind it!
   - **Required fixes:**
     * **Grounded Open-Bottom Monumental Portal Arch (`Valley.cs` `Portal()`):** Rebuild the Spatial Portal as an unmistakable **open-bottom ~280° monumental Archway** anchored into **two massive stepped stone foundation piers** seated flush on a **2-step raised square/octagonal stone threshold dais** (distinct silhouette from the circular plaza below!). Keep the walkable lane between the piers **100% open and flat at foot level** (ZERO bottom hoop bar or rotating ring slicing across the player’s legs/floor!). Orient the arch cleanly perpendicular to the causeway with a clear **directional cast shadow** falling across the stone dais. Remove the competing concentric cyan floor ring directly mirroring the arch’s ellipse and replace with **straight directional approach flagstones** leading cleanly *through* the gate!
     * **Contrasting Non-Cyan Occluded Silhouette (`Pigment.shader` line 126):** Change Io’s behind-solid occluded silhouette tint from cyan `_Palette[15]` to a **contrasting warm crimson-rose fill (`#8F1D35` / `#DF3648` palette swatch) with crisp warm ivory `#FFF6DF` 1-px rim** so Io behind ANY cyan portal, glass vault, beacon, or dark basalt cliff reads unambiguously as *"behind that solid object"*!
     * **Map Consistency Sweep (`Valley.cs`, `Coast.cs`):** Audit every stair mouth, balustrade lip, causeway junction, and overhanging ledge so visual geometry, brows, and walkable/climbable colliders agree cleanly with zero unexplained elevation snaps or visual/collision mismatches.

3. **OPEN FULL ARCHIPELAGO EXPLORATION (KEEP MODULAR BOUNDARY LOGIC FOR FUTURE USE — `Valley.cs`, `Walker.cs`):**
   - Preserve the `Site.Block` / zone-restriction boundary architecture cleanly behind a toggleable flag (e.g., `public static bool enforceStoryBounds = false;`) so future story chapters/quest gates can restrict areas cleanly when needed.
   - **For Test 02F open exploration:**
     * Remove artificial invisible/balustrade restrictions blocking exploration of cliffs, outer headlands, and coastal rock ledges.
     * Convert **mid-harbor rock stacks, shoreline reefs, and coastal outcrop platforms** into real `Site.Tread` walkable/climbable geometry (instead of non-colliding `trim` props) so players can swim out to sea stacks, scale cliffs, and explore freely!
     * Replace instant `State.Rescue` deep-water teleport (`Walker.cs` line 310) with **full swimmable ocean exploration** up to a generous soft outer sea horizon (`±78 m`, gentle inward current push-back instead of jarring snap-teleport — retain `R` to return to pier anytime).

4. **REAL-PHYSICS SWIMMING & VELOCITY-SCALED HIGH-DROP PLUNGE (`Walker.cs`, `Io.cs`, `Gesture.cs`, `River.shader`, `Silk.cs`):**
   - **Depth-Aware Water States (`waterY = -1.40 m` sea, `-0.065 m` tide basin; seabed `floorY` probed via `Site.Tread` / `-5.5 m` ocean floor):**
     * **Shallow Water (`depth <= 0.65 m`):** Grounded wading with mild drag (~12%) and crisp pixel footstep splash rings/droplets.
     * **Deep Water (`depth > 0.65 m`) → Real-Physics `State.Submerged` & `State.Swimming`:**
       - **High-Drop Plunge Physics (NO instant snap to surface!):** Entering deep water from `Airborne` carries actual downward impact velocity `vy` straight below the surface! Emit a **velocity-scaled splash plume + expanding pixel foam rings** at entry (tiny hop = small ring; jumping from a `4–6 m` cliff = tall cyan/white splash crown + rising underwater bubble stream!).
       - Integrate real **120 Hz buoyancy + hydrodynamic drag**:
         * `submersion = Clamp01((waterY - bodyCenterY) / 1.15f)`
         * Upward Archimedes buoyancy (`+26..30 * submersion m/s²` opposing `-18 m/s²` gravity so equilibrium sits cleanly at chest-level float `waterY - 0.85 m`)
         * Quadratic water drag (`-k_quad * vy * |vy| - k_lin * vy`) so a `1 m` hop dips ~`0.4 m` under while a `5 m` cliff jump plunges **`~2.2–3.0 m` deep underwater**, decelerates realistically, reverses upward, and smoothly bobs back up to surface float!
       - **Submerged Visibility (`River.shader` / `Pigment.shader`):** While below `waterY`, render Io’s underwater body cleanly through the water (cool teal-tinted / pixel-dithered submerged silhouette + rising 1-px air bubbles) so the player clearly sees themselves sink deep and rise back to the surface!
       - **Surface Swimming Animations (`Io.cs`, `Gesture.cs`):**
         * **Idle Tread Water:** Smooth gentle wave-coupled bobbing, rhythmic treading leg kicks, sculling arms, 8-lobe crimson cloak fanning/floating cleanly across the waterline, subtle concentric surface ripple rings.
         * **Directional Swim (`WASD`, `~2.4 m/s`) & Fast Swim (`Shift`, `~3.8 m/s`):** Forward pitched swim posture, alternating arm crawl/breaststroke sweeps, flutter kicks, crimson cloak streaming behind, crisp V-shaped pixel foam wake!
         * **Water Exit:** Swimming onto shallows smoothly stands up into wading (`Grounded`); swimming up to a pier, rock stack, or vertical cliff and pushing forward / pressing `Space` smoothly latches into **`WallClimb` / `LedgeHang`** to climb straight out of the sea! Pressing `Space` in open water performs a small **water hop (`+2.6 m/s`)**.

5. **UPWARD CLIFF CLIMBING (`State.WallClimb`) — INCLUDING DOUBLE-JUMP HUGGING A CLIFF (`Walker.cs`, `Io.cs`, `Gesture.cs`):**
   - **Full Vertical Climbing (Bidirectional Cliff Traversal!):**
     * **Entry Triggers:**
       1. Pressing `Space` (Jump or Double Jump) OR pushing forward while `Airborne` next to any vertical cliff / rock stack face (`height > 1.0 m`, near-vertical climbable rock surface within `~0.55 m` in input/facing direction) → if within `0.45 m` of the top rim, catches straight into `LedgeHang`/`LedgeClimb`; otherwise **latches cleanly onto the cliff wall into `State.WallClimb`**!
       2. Swimming or walking up against a vertical cliff face and pressing `Space` while holding toward the wall.
       3. Holding `Down` from `LedgeHang` on a tall cliff smoothly transitions downward into `WallClimb`.
     * **4-Limb Climbing Physics & Animation:**
       - Lock Io cleanly against the cliff face facing `-wallNormal`, needle stowed cleanly on back, cloak hanging vertically along the rock wall.
       - `WASD` moves smoothly **up (`~1.9 m/s`), down, and laterally** along curved/irregular cliff contours with real **alternating 4-limb hand-and-foot climbing IK** (strictly maintaining `<= 98%` hard bone-length invariant!), rhythmic hip/shoulder shift, and subtle 1-px stone pebble dust puffs on holds!
       - **Crest Auto-Mantle:** Climbing up until hands approach the top walkable rim (`Site.Probe` finds walkable top within `~0.45 m`) transitions seamlessly into **`LedgeClimb`** onto the plateau!
       - **Wall Kick-Off (`Space` away from wall, or `Q` away):** Crisp athletic **Wall-Leap** pushing outward & upward into `Airborne` (restoring 1 air-jump cleanly!). Climbing down to ground or water detaches smoothly into `Grounded` or `Swimming`.

6. **DOUBLE JUMP WITH FREE-SPACE 360° FRONT FLIP (`Walker.cs`, `Io.cs`, `Silk.cs`):**
   - Grant **`airJumpsRemaining = 1`** (resets on `Grounded`, `LedgeHang`, `WallClimb`, and `Swimming`).
   - Pressing **`Space`** while `Airborne` (`airJumpsRemaining > 0`):
     * **If hugging a climbable cliff wall:** Prioritizes grabbing into **`WallClimb` / `LedgeHang`** (per pillar 5 above!).
     * **If in free open space:** Consumes `airJumpsRemaining`, launches cleanly upward (`vertical = +5.4 m/s`, fresh directional air-steering momentum), spawns a **crisp horizontal pixel air-ring / silk wind burst beneath Io’s boots**, and performs a **full `~0.40 s` 360° tucked forward Front Flip** around Io’s local pitch (X) axis (centered on Io’s torso CoM, legs tightly tucked, needle sleekly angled, 8-lobe crimson cloak whipping into a sweeping circular spiral trail!), smoothly untucking into the poised fall pose at completion!

7. **LONGER `Q` DASH (`~4.2–4.6 m`, `0.50 s` CD) + TRUE FADING PREVIOUS-FRAME GHOST AFTERIMAGES (`Walker.cs`, `Silk.cs`, `Surface.hlsl`, `PixelFeature.cs`):**
   - **Make Dash Actually Feel Like a Dash:** Extend unobstructed `Q` Dash travel from Test 02E’s short `1.84 m` to **`~4.2–4.6 m`** (`0.03 s` coil → `0.22 s` high-speed burst with snappy fast-out curve peaking `~23 m/s` → `0.06 s` planted brake skid; retain exact **`0.50 s` cooldown** on `Q`, ground + 1 mid-air dash). Update `Q` → `LMB` Dash-Strike smoothly to match!
   - **True Fading Previous-Frame Ghost Afterimages (NOT 3 solid flat overlapping blobs!):**
     * Capture **5–6 baked posed `SkinnedMeshRenderer` snapshots** spaced evenly along the `4.4 m` dash trajectory (roughly every `0.65–0.80 m` / every `4` ticks) so the player clearly sees **5–6 distinct previous frames of Io’s exact dash pose trailing behind where she came from**!
     * **Preserve Io’s recognizable posed silhouette & colors** (ivory twin-horned mask + crimson cloak + needle) gently shifted toward translucent astral cyan/indigo, and render them with **true smooth/stepped fading opacity (`~75% → 58% → 42% → 27% → 14% → 0%`) over `~0.38–0.42 s`** on the native `384×216` pixel grid (either via a lightweight alpha-blended transparent pass on `Scene Camera` before `Pigment` or smooth multi-step opacity blending — NOT harsh monochrome solid cutouts that obliterate Io’s pose in 0.15 s!).

8. **MANDATORY PER-BUILD DOCUMENTATION TOUR (PERMANENT RULE FOR TEST 02F & EVERY FUTURE BUILD!):**
   - **Confirmed by Kurt (17 Dec 2026):** Every single build from Test 02F onward MUST automatically capture and save a **full continuous `Archipelago-Tour.mp4` (`1920×1080`, `60 fps`, `5×` integer upscale from `384×216`)** touring all 5 zones (clearly showcasing the organic terrain/cliffs, rebuilt grounded Portal Arch, open sea/stacks, and landmarks), **PLUS** a focused **Mechanics & Physics Showcase Reel (`Traversal-And-Physics.mp4`)** proving:
     1. Double Jump `360°` Front Flip in free space,
     2. Double Jump hugging a cliff → `WallClimb` upward → crest `LedgeClimb` mantle,
     3. Extended `~4.4 m` `Q` Dash with clearly visible 5–6 fading previous-frame ghost afterimages,
     4. High cliff drop (`4–5 m`) plunging deep underwater with real splash + buoyancy rise → surface `Swimming` → climbing back onto a rock stack/cliff,
     5. Preserved Test 02E `LedgeHang` / `LandingRoll` & 3-Hit Needle & Silk Combo!
   - Keep `Play-BlackShores-02F.cmd` defaulting to bordered 1080p (`< 16.7 ms`), update the `F1` Controls HUD cleanly, report measured checks/timings in `Test02F-Review.md` & `Verification.json`, sync `START-HERE.md` & `game_concept_design_summary.md` with measured evidence, and **stop at Test 02F for Kurt and Antigravity review** (keep Test 03 on hold).

---

## 0C. Prior Test 02E Upgrades (Completed & Retained)

1. **FIX ALL MAP ELEVATION & CLIFF OPTICAL ILLUSIONS — High Ground vs. Cliff vs. Flat Ground Must Read Instantly (`Valley.cs`, `Surface.hlsl`, `Pigment.shader`):**
   - **Exact bugs diagnosed in Test 02D screenshots & `Valley.cs`:**
     * `Disk()` line 41–42 painted the vertical cliff wall the **EXACT SAME COLOR `(a, b)`** as the flat walkable top, with zero brow lip and zero depth-break outline (`Site.Tread` has `_Ink = 0`), so overlapping plateaus merged into Escher-like flat grey blobs!
     * `Steps()` line 118–119 used the same flat slate color as adjacent ground with thin white zebra lines and NO vertical cheek walls, looking like a flat grate on flat ground!
     * `Island()` extruded bare cylinders with tiny floating edge stumps instead of stratified dark basalt cliff walls + bright cliff brow rims.
   - **Required fixes (100% faithful to Red Giraffe’s 32-color Black Shores style!):**
     * **A. Distinct Bright Cliff-Brow Lip + 2-Step Darker Striated Vertical Cliff Walls (`Disk()` / `Island()`):**
       - Ring every sheer cliff edge / elevated plateau with a crisp `0.18–0.22 m` chamfered **top brow rim** (`#A3B8CC` / `#788DA8` sunlit, `#546582` shaded) placed on an **edge-outline-eligible layer (`_Ink = (1, 0)`)** so a crisp 1-px dark depth-break line slices foreground high ground cleanly away from lower terraces/sea behind it! (Keep flat interior terrain completely outline-free!)
       - Paint ALL **vertical cliff walls** **2+ value steps darker** than their walkable top (`#182038` lit / `#0A0F1F` shaded obsidian basalt) and sculpt **faceted vertical basalt column ribs + horizontal rock strata ledges** down to sea/lower ground so every drop screams *"SHEER VERTICAL CLIFF!"*.
     * **B. Height-Tiered Elevation Contrast & Cliff-Base Sea Mist (`Surface.hlsl` pre-quantization):**
       - Enforce unmistakable vertical value banding across the island: **High ground (`Y ≥ 3.5 m`, Observatory Plazas & Summit Sanctuary)** = bright sunlit alabaster/silver (`#D0E0EC` / `#EEF5FA`); **Mid terraces (`Y 1.0–3.5 m`)** = weathered cool slate-steel (`#546582` / `#788DA8`); **Low basalt shore (`Y ≤ 0.2 m`)** = deep dark wet obsidian (`#182038` / `#26314F`).
       - Add a clean **height-based cool coastal depth-mist** in `Surface.hlsl` (pre-quantization) gently tinting the bottom `1.2 m` of vertical cliff faces near sea level (`Y −1.4 → −0.2 m`) toward `#0B2233` / `#103A4D` so vertical cliff drop height reads immediately in orthographic projection!
     * **C. Real Architectural 3D Staircases (Fix Screenshot 1's "Flat Zebra Ramp"!):**
       - Rebuild `Steps()` with **solid vertical stepped stone cheek-walls / side stringers** visibly dropping to the lower ground, **clearly darker vertical risers (`#26314F` / `#3B486B`) contrasting sharply against brighter flat horizontal treads (`#D0E0EC` / `#A3B8CC`)** (remove thin noisy alternating stripes!), and **flanking entry plinths / beacon bollards at both top and bottom** so UP vs. DOWN reads in 0.1 seconds!
     * **D. Seamless Terrain, Bridge Abutments & Organic Seams (ZERO Slapped-On Slabs or Buried Clipping Lines!):**
       - **Exact Test 02D screenshot bug eliminated:** `Steps()` slabs (`Outcrops()`, `Reef()`, `Landing()`) were slapped directly through round `Disk()` islands, leaving raw rectangular corners hanging over air AND buried glowing yellow/cyan trim lines poking straight up through adjacent rock!
       - **Mandatory fix:**
         1. **NEVER** bury `Steps()` or bridge rails inside island rock (`trim`/`lights` MUST terminate cleanly *before* or *at* the bridgehead entry plinth — zero clipping stripes peeking out of rocks!).
         2. **Natural Headland Links:** Where nearby rock outcrops connect at similar heights, sculpt **continuous organic basalt land isthmuses / sloped natural rock ramps** sharing the same cliff brow rim and striated dark cliff wall, dressed with scattered stepping flagstones & *Ashen Bloom* tufts bleeding organically across the join!
         3. **Anchored Architectural Bridges:** Every bridge spanning water or a gorge MUST have **flared stone bridgehead threshold aprons** seated flush onto both banks, **solid under-deck fascia + thick stone piers dropping visibly all the way into the seabed/water** (zero floating box corners!), cleanly terminated entry plinths/balustrades, and **3–5 half-embedded basalt shoulder boulders + scattered transition flagstones + blooms** hugging every masonry-to-rock seam so every bridge looks physically built *into* the island!
         4. Clearly distinguish **walled safety balustrades** vs. **open bevelled cliff rims** where the player can hang and drop!

2. **REAL LEDGE-HANG, CLIMB-UP, PUSH-OFF FALL, LEDGE-LEAP, & LANDING ROLL PHYSICS + ANIMATIONS (`Walker.cs`, `Io.cs`):**
   - **Exact bug eliminated:** `Walker.cs` lines 169–179 currently block you from walking off any cliff edge like an invisible fence (`!Support(candidate)` stops movement).
   - **Required physical state machine (`Grounded` / `LedgeHang` / `LedgeClimb` / `Airborne` / `LandingRoll`):**
     * **Real Drop-Height Measurement:** When moving across an open walkable edge (`!Support(candidate)`):
       - If lower walkable ground exists within `Δy ≤ 0.65 m`: step/drop smoothly straight down with landing cushion.
       - If the drop is a **real cliff/terrace ledge (`Δy > 0.65 m`, or over water/lower terrace)** and you walk/jog across the edge: automatically catch smoothly into **`LedgeHang`**!
     * **`LedgeHang` Pose & Physics (`Io.cs` + `Walker.cs`):**
       - Lock root cleanly to exact 3D `ledgePoint` & outward cliff normal `ledgeNormal`, character facing INTO the cliff wall, upper arms/hands hooked onto the cliff rim, body suspended `~1.05 m` below the rim, legs dangling naturally below the cloak with gentle idle sway, and the 8-lobe crimson cloak hanging vertically under gravity!
       - **Inward Input (`WASD` toward cliff top) OR `Space` (neutral/inward):** Snappy **`LedgeClimb` mantle (`~0.32 s`)** — elbows heave up, torso pitches over the rim, knee hooks onto the top lip, crimson cloak billows behind, smooth stand-up onto the safe top!
       - **Sustained Outward Input (`WASD` held away from cliff for `~0.28 s`):** Visible **lean-back / push-off anticipation** during the `0.28 s` hold (prevents accidental slips while feeling super tactile!), then **releases cleanly into `Airborne / FreeFall`**!
       - **Outward `Space` (or `Q` Dash away from ledge):** Crisp **Ledge Leap / Kick-Off Jump** (`vertical = +4.2 m/s` + outward kick) straight into Jump → Apex → FreeFall!
       - **Sideways Input along continuous rim:** Smooth **ledge shimmy** along the cliff edge!
     * **Mid-Air Ledge Grab:** Jumping or falling next to a walkable ledge (`0.4–1.5 m` above feet) automatically catches into `LedgeHang`!
     * **Real Gravity Fall, Updraft Cloak Physics, Landing Roll & Deep-Water Rescue:**
       - True `-18 m/s²` gravity fall (`FreeFall`: crimson 8-lobe cloak billows **dramatically upward** from updraft air drag, legs tucked dynamically, silver needle trailing!).
       - Moderate landing (`0.65–2.8 m`): crisp knees-bent landing cushion + 1-px dust/splash burst + outward cloak flare.
       - High drop landing (`> 2.8 m`): dynamic **Acrobatic Forward Landing Roll (`~0.26 s`)** + dust ring + dramatic crimson cloak bloom!
       - Deep sea (`Y < -0.55 m` outside wadeable tidepools): luminous cyan splash burst + brief smooth recovery back onto `lastSafe`!

3. **NEW `Q` ASTRAL THREAD DASH (`0.50 s` EXACT COOLDOWN) + "1000× COOL" `Left-Click` (`J`) 3-HIT SILKSONG NEEDLE & SILK COMBO (`Crossing.cs`, `Walker.cs`, `Io.cs`, VFX Mesh Pool):**
   - **A. `Q` — Astral Thread Dash (`0.50 s` Exact Cooldown, Ground + 1 Mid-Air Dash per Jump!):**
     * Rebind Dash cleanly to **`Q`** (update F1 Controls HUD!). Exact **`0.50 s` cooldown**.
     * **Choreography:** `0.03 s` coiled dart anticipation → `0.16 s` `11.5 m/s` razor-streamlined horizontal torpedo lunge (`42°` forward pitch, trailing leg straight back, leading knee tucked, **silver needle aimed dead-forward like a javelin!**) → `0.08 s` planted brake skid!
     * **Cloak & Pixel VFX:** 8-lobe crimson cloak compresses into a razor comet cone during burst then **blooms open like a rose** on stop; spawn **3 decaying low-res pixel-grid cyan-and-crimson afterimage silhouettes/streak ribbons + 2–3 trailing glowing silk-thread lines (`#A8F6FF` / `#EEF5FA` / `#DF3648`)** + launch/skid 1-px spark bursts + subtle brief cyan/gold glint on the needle eye when the `0.50 s` cooldown finishes!
   - **B. `Left-Click` (`J` fallback) — "1000× Cool" 3-Hit Needle & Astral-Silk Combo + Dash-Strike + Air-Slash:**
     * **CRITICAL RIG UPGRADE (`Io.cs`):** Detach the silver needle (`Spindle`) from static `spine` vertices onto a **dedicated articulated `weaponPivot` / `needleBone`** that smoothly transitions from **Back-Sling Rest Pose** ↔ **Active Hand Combat Grip** on attack and flicks stylishly back onto her back when the combo settles!
     * **3-Hit Ground Combo (`0.45 s` chain window, buffered clicks feel silky smooth, movement-cancelleable via `Q` Dash!):**
       1. **Hit 1 — *Crimson Crescent* (`0.26 s`, `+0.45 m` forward step):** `-55°` wind-up twist → explosive `+155°` horizontal whip slash carving a **wide 3D pixel-quantized crescent slash arc mesh** (luminous ivory `#EEF5FA` core → glowing cyan `#A8F6FF` mid → vivid crimson `#DF3648` outer flame edge) sweeping `170°` + 8 radial 1-px sparks + sharp rotational cloak whip!
       2. **Hit 2 — *Twin-Thread Reverse Uppercut* (`0.28 s`, `+0.55 m` forward lunge):** Inverted rising diagonal slash (`+160°` tilted `35°` upward) carving a **crisscrossing X-shaped dual-ribbon slash arc** with spiraling gossamer silk wisps & dramatic upward cloak flare!
       3. **Hit 3 — *Astral Gossamer Finisher* (`0.42 s`, `+1.15 m` explosive thrust):** Coiled micro-hop (`+0.35 m` lift) + `360°` crimson cloak bloom spin → blistering **`2.6 m` forward Silksong needle-lance thrust** firing a luminous piercing cone + **concentric expanding pixel-art cyan-and-crimson silk shockwave rings** + spiraling silk thread helix + crisp `0.035 s` impact micro-pause feel + radial 1-px spark shower + stylish recovery flourish!
     * **Special `Q` → `LMB` — *Thread-Piercer Dash-Strike*:** Clicking attack during/right after `Q` Dash triggers an instant momentum-carrying crimson-cyan lance thrust with twin spiraling ribbons!
     * **Special Airborne `LMB` — *Aerial Thread-Spin Slash*:** Attacking while jumping/falling performs a tight `360°` mid-air crimson-cyan silk ring slash around Io with brief stylish hang-time before falling!
   - **Keep ALL VFX 100% Native Red Giraffe 3D Pixel Art:** All slash arcs, silk threads, shockwave rings, and dash afterimages MUST be real 3D geometry rendered through the exact same `384×216` low-res Scene Camera + 32-color Black Shores CIELAB palette (zero mismatched high-res blurry overlays!).

---

## 0B. Prior Test 02D Upgrades (Completed & Retained)

1. **BIG FREE-ROAM BLACK SHORES-INSPIRED ARCHIPELAGO (`~120 m × 100 m` Explorable World — `Obsidian Shoals / Astral Sanctuary`):**
   - Replace the confined `15 m × 3.6 m` invisible-walled corridor with a **genuinely big, interconnected, multi-tier coastal archipelago** where Kurt can freely run, sprint, jump, dash, climb stairs, wade shallow luminous tidepools, and explore every landmark (`black-shores-archipelago-study.md` §3):
     1. **Basalt Landing & Bioluminescent Tide Flats** (`X −42..−8, Z −36..−6`, `Y 0.0` beach + wadeable `Y −0.25` glowing cyan shallows, arrival pier, stepping stones, sweeping fields of bleached pale-white/cyan *Ashen Blooms* parting in Io’s wake, dark coastal pines).
     2. **Alabaster Portal Causeway & Coastal Channel** (`X −10..+12, Z −12..+8`, `Y 0.6 → 1.8 m`, wide `6 m` curved alabaster bridge + side stairs spanning planar-reflected turquoise sea, crowned by a **monumental 9 m Spatial Portal Arch Ring** with rotating cyan inner rings and diagonal volumetric god rays).
     3. **Multi-Tier Observatory Plazas & Cliff Terraces** (`X +8..+44, Z −24..+18`, `Y 1.8 → 3.6 → 5.0 m`, 3 broad circular alabaster-and-basalt plazas linked by wide `4 m` staircases and jumpable ledges, recessed glowing cyan floor channels, tall telemetry dish spire, silent hovering caretaker plinths, dramatic sea-cliff overlooks).
     4. **Summit Glass Conservatory & Resonance Piano Pavilion** (`X +18..+46, Z +18..+42`, `Y 5.5 → 6.8 m`, highest walkable peak! White-ribbed arched glass dome with covered portico, lush multi-world glowing blooms, and a central **Grand Resonance Piano / Modulation Altar** with drifting 1-px light motes).
     5. **Fractured Seam & Corrupted Reef Overlook** (`X −42..+12, Z +14..+46`, `Y 1.8 → 4.2 m` cliffside deck overlooking colossal **100% stationary real 3D tilted obsidian-and-alabaster spires** split with **crimson-gold dimensional Incursion fractures**, rooted physically in the ocean floor and casting real shadows + planar reflections!).
     6. **Seamless Real 3D Ocean & Outer Sea Stacks** (`X −95..+95, Z −85..+95`) extending far past all four frustum edges everywhere on the island — zero sky void, zero moving parallax backdrops!
   - Use **real unified terrain/stair/ledge collision queries** across all five zones (walk smoothly across slopes, stairs, jumpable terraced ledges, and wadeable `Y −0.25` tidepools, with natural cliff walls / deep-water drop guards keeping the player safely on the island without ugly invisible mid-path walls!). Keep the historical `Outskirts` `T01–T06` regression runnable via CLI check if desired, while making the Black Shores Archipelago the default playable world!

2. **SMOOTH DUAL-LAYER PIXEL OCCLUSION — BAN UGLY POP-OUT ROOFS FOREVER (`Lens.cs`, `PixelFeature.cs`, `Stone.shader` / `Io.cs`):**
   - **Delete `roof.shadowCastingMode = ShadowCastingMode.ShadowsOnly` completely!** Never pop roofs or walls out of existence in 1 frame.
   - Implement BOTH smooth pixel-art occlusion layers together:
     * **Layer A — Always-Solid Architecture + Smooth Occluded-Character Silhouette (`ZTest Greater`):** Whenever Io walks behind ANY solid wall, cliff, Portal Arch pier, conservatory rib, or dark coastal pine, keep the world 100% solid and smoothly ease in (`0.20 s` in / `0.24 s` out) a **crisp low-res pixel-aligned see-through silhouette of Io** (luminous ice-cyan/ivory fill + rim `#A8F6FF` / `#EEF5FA` at `~55%` blend on the exact same scene pixel grid — zero mixels!).
     * **Layer B — Smooth Bayer 4×4 Pixel-Dithered Local Canopy Cutout (`0.28 s` ease):** For large overhead canopies directly blocking the top-down view (e.g., Summit Conservatory roof canopy, covered pier portico), smoothly animate a localized screen-space circular **Bayer 4×4 ordered-dither window** locked to the low-res pixel grid centered on Io — dissolving only the central patch directly over Io while keeping outer eaves, ribs, columns, and real cast shadows completely intact!

3. **REMOVE ALL DEBUG NUMBER KEYS (`0–9`) & LOCK ON FLAGSHIP BEST RED GIRAFFE GRAPHICS (`Crossing.cs`, `Lens.cs`, `Pigment.shader`, `River.shader`):**
   - **Strip ALL debug graphics hotkeys** (`Alpha1`–`Alpha0`, `V`, `C`, `B`, `T`, `G`, `F`, `P`) from live gameplay! Keep **ONLY clean gameplay controls**: `WASD` Move, `Shift` Sprint, `Space` Jump, `Right-Click` Dash, `R` Return to Landing Pier, `F1` Minimalist Controls HUD, `Esc` Exit. *(Run automated verification/benchmarks purely via CLI arguments.)*
   - **Lock ON 100% of Red Giraffe’s flagship graphics permanently at `384×216` (`5×` exact integer scale @ 1080p) and `24 m` visible width:**
     * Custom **32-color Black Shores CIELAB palette** (`black-shores-archipelago-study.md` §2: obsidian/indigo shadows, alabaster masonry, luminous bioluminescent turquoise/cyan sea, bleached blooms, crimson-gold Incursion fractures, and Hornet’s vibrant `#DF3648` crimson cloak).
     * Selective dual-channel `R/G` 4-neighbor cardinal outlines (subtle architectural depth edges + bright 1-px convex alabaster bevels + crisp **`0.72` 1-px `#101529` outer silhouette border on Io** — zero outlines on water, foliage, terrain, shadows).
     * Full 5-layer pre-quantization planar pixel water (standing dual-sine waves, shallow-to-deep turquoise absorption, depth-weighted refraction, 1-px glowing cyan-white shoreline foam, broad horizontal sunlit bands, real cast shadows on water, and lightweight low-res planar reflections!).
     * World-space stepped cloud shadows (`ApplySteppedBanding`, pre-quantization) + broad warm-astral diagonal volumetric god rays (`God Rays Apply After Outlines`).
     * Smooth world-origin pixel-snapped orthographic camera (`<= 0.50 px` error), *Ashen Bloom* parting in Io’s wake, pooled 1-px stone dust + glowing cyan tidepool splash droplets, and drifting 1-px bioluminescent shore motes around the Portal Arch & Conservatory Piano!

4. **FIX IDLE CAMOUFLAGE & DOUBLE CHARACTER DETAIL (`Pigment.shader` line 102 + `Io.cs`):**
   - Raise character outer depth-jump silhouette border in `Pigment.shader` line 102 from invisible `0.045` → **`0.72`** (`#101529`) strictly along outer depth jumps (`dz > _EdgeDepthBias`) while keeping internal character faces clean!
   - Add a **midnight `#101529` neck/collar shadow band** under the ivory mask chin (**Ivory Mask → Midnight Collar → Vivid Crimson Fluted Cloak → Midnight Agile Legs**).
   - At `384×216` / `24 m`, Io gets **`~26` native px tall (`220+` pixels — >2× Test 02C detail!)**. Replace Test 02C’s sideways curled ram buns with **Hornet’s iconic tall, sleek, upright curved twin crescent horns** (`Y 1.22 → 1.66 m`, deep sharp negative-space V/U notch), bold 3/4-readable dark almond eyes, deeper 8-lobe sculpted fluted crimson cloak (`#DF3648` / `#8F1D35` / `#48182C` + dark `#101529` inner under-lining visible on jump/dash flare), crisp extended silver needle with open oval eye-pommel, **lively idle breathing (`±0.018 m`) + breezy 8-lobe cloak ripple (`±8°–12°`)**, and a grounded dark under-foot contact shadow pad!

5. **SHORTEN LEGS TO TRUE HORNET (*HOLLOW KNIGHT: SILKSONG*) PROPORTIONS (`Io.cs` line 14 + `Walker.cs`):**
   - Shorten legs **~30%** from Test 02C’s `0.853 m` (`57%` of height) to true compact Hornet proportions (`~1.64 m` total visual height inside the `0.32 m` radius / `1.75 m` physics capsule):
     * **`HipY = 0.56 m`**, **`Femur = 0.275 m`**, **`Tibia = 0.265 m`**, **`Ankle = 0.055 m`** (`0.595 m` total leg length = `~36%` of height).
     * **Deeper Sweeping Cloak Hem:** Drape the 8-lobe fluted bell-cloak from a cinched dark collar at **`Y = 1.04 m`** down to **`Y = 0.38–0.44 m`** (`~0.62 m` full sweep), exposing only **`~0.34–0.38 m` (~22% of height) of compact, nimble dark lower legs**!
     * Keep the hard **`<= 98%` zero-stretch bone-length invariant (`maxBone ~ 0`)** and scale stride reach proportionally: **walk touchdown `0.24–0.28 m` ahead** (`2.4 m/s`) and **sprint touchdown `0.34–0.40 m` ahead** (`5.2 m/s`) with crisp knee flexion, inverted-pendulum CoM arc, tucked jump/fall legs, and sharp dash lunge!

---

## 0A. Prior Test 02C Fixes (Completed & Retained)

1. **DELETE the Fake Moving Parallax Background (`Lens.cs` line 84 + `Valley.Horizon()`) — 100% Real Stationary Grounded 3D World:**
   - **Exact bug found:** `Lens.cs` line 84 moves `valley.horizon` every frame relative to the camera (`snapped + forward*15 + up*3.94f - right*(position.x - 3)*.15f`), rendering a giant flat `64×24` billboard wall with leaning cutout spires that slides around in the top-left corner behind the river.
   - **Required fix:**
     - **Delete `valley.horizon` repositioning in `Lens.cs` and delete `Valley.Horizon()`'s camera-facing billboard wall completely.**
     - Everything visible inside the `40°`-pitch orthographic viewport MUST be **100% real, stationary, physically grounded 3D world geometry in real world coordinates** (exactly like `Map Showcase.mp4` and `Riding Horse Animation.mp4`: real 3D world first → pixelate/quantize second!).
     - Extend the actual northern 3D terrain, winding river channel, rising hills, continuous sprawling golden/teal wheat meadows, chunky stone village walls and dense dark pine forest seamlessly past all four corners of the `26 m` frustum so **zero sky void and zero moving backdrop** ever appear in the top-left corner.
     - Ground the **already-active Incursion** physically in real stationary 3D world space (e.g., colossal fractured/tilted ancient monoliths & collided stone arches **physically embedded into the actual northern hillside and riverbed**, casting real shadows onto real terrain/water and remaining 100% world-locked when Io walks/runs).
2. **REPLACE the Enderman Rig with a Hollow Knight: Silksong (Hornet)-Inspired Default Physics & Cloth Sample Character (`Io.cs` + `Walker.cs` + `Lens.cs` palette):**
   - **Why:** Kurt selected **Hornet (*Hollow Knight: Silksong*)** as our default prototype/sample character to nail **3-shape pixel readability, multi-lobe 3D cloth physics, and crisp zero-stretch locomotion** *(final commercial release will adapt the head/costume into original Dream Game IP while keeping this exact silhouette and cloth-physics tech)*.
   - **Exact 02B bugs being eliminated:** `Io.cs` line 211 teleported `foot.position` past physical bone length (`0.84 m`) to chase `1.14–1.24 m` stride targets (rubber-stretching legs like an Enderman), and `0.055 m` calves broke into 1-px wires/dotted shadows.
   - **Required Test 02C Sample Character (`SkinnedMeshRenderer`, ~`1.60 m` compact nimble visual height; keep `0.32 m` radius / `1.75 m` physics capsule so `T01–T06` stay identical):**
     - **Head/Mask:** Crisp bright ivory twin-horned sculpted mask (`#FFF7DF` lit / `#DEDBB6` shaded) with dark tilted almond eye hollows—unbeatable focal lock at `16–18` native pixels.
     - **Sculpted 6–8 Lobe Fluted Crimson Bell-Cloak:** Add 2–3 vibrant crimson-to-wine swatches (`#DF3648`, `#9A2137`, `#482539`) into the 32-color `Lens.ramp` palette so the cloak pops cleanly against the golden wheat and teal stone! Build 6–8 distinct fluted vertical pleats/lobes around the bell skirt, each driven by **2–3 chained damped spring bones** reacting to:
       - gentle ambient wind sway at idle,
       - backward aerodynamic billow on walk/sprint (front pleats parting cleanly for the leading knee),
       - **radial outward flare on jump launch & upward drag/lift while falling**,
       - **delayed rotational whip on sharp 180° turns and horizontal dashes**!
     - **Agile Dark Lower Limbs + Diagonal Silver Needle/Lance:** Sleek dark legs (`#101529`, solid `0.11–0.13 m` lower limb silhouette so shadows stay solid and unbroken) peeking cleanly from under the crimson cloak hem, plus a slim bright silver needle/rapier-lance (`#FFF7DF` / `#B19E94` with eyelet pommel) slung diagonally behind/beside the cloak for instant facing clarity.
     - **Hard Anatomical Bone-Length Invariant (ZERO stretch EVER):** Clamp ankle distance from hip strictly to `<= 0.98f * (femur + tibia)`, solve knee analytically, and set `foot.position = kneePos + (ankleClamped - kneePos).normalized * tibiaLength` — **never** detach the foot bone beyond physical tibia length!
     - **Real Nimble Biomechanical Walk, Sprint, Jump & Dash (`Walker.cs`):**
       - Constrain stride reach to realistic agile proportions: **`0.30–0.36 m` ahead of pelvis** on walk (`2.4 m/s`) and **`0.42–0.52 m` ahead** on sprint (`5.2 m/s`)—NEVER `>0.65 m` ahead.
       - True **inverted-pendulum CoM arc**: pelvis **rises** (`+0.025–0.035 m`) over the planted mid-stance leg and **drops** (`-0.03–0.04 m`) on heel-strike double support.
       - Crisp **knee bend** on swing-through & landing cushion, **tucked agile mid-air jump/fall leg pose** (matching Hornet’s iconic poised silhouette), and **low streamlined forward lunge on dash**!
       - Keep `P` (6-second trace), live WASD/Shift/Space/Right-Click controls, `12/12` `T01–T06`, `<= 0.50 px` camera compensation and `< 16.7 ms` frame times passing cleanly!

---

## 0. Prior Test 02B Revisions (Completed & Retained)

1. **Character Mesh & Anatomy (`Io.cs`) — ZERO Roblox Box-Stacking:**
   - **Root cause found:** `Io.cs` stacked rigid `Forms.Block()` bricks with an oversized `0.46 m` blocky helmet head (`~1:3.8` Roblox ratio), a `0.53 m` pillow collar wider than the shoulders, `0.159 m` thick rectangular limbs and `0.16 m` brick boots.
   - **Required fix:** Replace rigid blocks with a **smooth, tapered, humanoid low-poly skinned mesh** (`SkinnedMeshRenderer` with welded joints or smoothly lofted capsule/tapered humanoid anatomy—matching Red Giraffe’s `rg_char_village_crop.png` & `rg_knight_run_0107.png`):
     - `1.75 m` athletic anime proportions (`~7.5–8` heads): head `0.19–0.21 m` wide × `0.22 m` tall, shoulders `0.38–0.40 m`, narrow waist `0.22 m`, slender tapered thighs (`0.11 → 0.08 m`), calves (`0.08 → 0.055 m`), sleek boots (`0.09 × 0.23 m`).
     - Sculpted asymmetrical hair mass, sleek **multi-segment soft-weighted flowing weather cloak**, slim diagonal strap and hip satchel.
     - High-contrast costume readability at play distance: dark outer hair/cloak/legs framing a **crisp bright pale chest/shirt/scarf accent** + long deep-indigo cast shadow. Do NOT smother Io in heavy dark outlines that eat the 13–18 px silhouette.
2. **Map Scale, Camera Sweep & Monumental Horizon (`Lens.cs`, `Valley.cs`):**
   - **Root cause found:** `14 m` ortho width zoomed Io to ~28 px (~22% frame height—2× Red Giraffe’s scale) so the `6 m` bridge filled the whole screen like a cramped tabletop box; foliage was 4 isolated circular pom-pom tufts; and the Rift (`Valley.cs` lines 211–245) read like a bright cartoon neon-orange zigzag lightning sticker.
   - **Required fix:**
     - Pull camera framing out to Red Giraffe’s scenic open-world sweep: compare **`22 m` and `26 m` visible width** across **`240×135` (`8×` @ 1080p)** and **`320×180` (`6×` @ 1080p)** so Io reads at **`~10–14%` of frame height (`13–19` native pixels)**—matching `Riding Horse Animation.mp4` (`~12–14` px at `240×135`). Keep `14 m` as a comparison toggle only.
     - Keep the exact `T01–T06` crossing core (`X -5..10.2`) inside a **sprawling `~50 m × 40 m` sculpted Red Giraffe valley**: wider organic earth-and-stone road approaches, chunky architectural masonry ruins + open timber shelter (`Map Showcase.mp4` grammar, removing excessive thin matchstick rail posts), **continuous sprawling wind-swept golden grass meadows** covering the banks (shifting to deep emerald-teal in cast shadow), and dense layered near-black pine canopies framing the screen corners (`More Maps and Animations.mp4`).
     - **Replace the neon zigzag Rift** with a **monumental atmospheric Incursion Horizon**: colossal tilted/fractured stone monoliths & collided distant city towers emerging out of pale atmospheric haze (`Volumetric Lighting 10:46` / `More Art Reference`), pierced by warm diagonal god rays and a quiet, eerie high-value sky seam—zero cartoon lightning bolts.
3. **Red Giraffe Lighting Contrast, Subtle Outlines, Calm Water & Unmistakable God Rays (`Surface.hlsl`, `Pigment.shader`, `River.shader`, `Lens.cs`):**
   - **Shadows & palette:** Deepen cast shadows to **rich midnight indigo (`#101529`–`#181E38`)** and shaded masonry faces clearly cool (**deep jade-teal `#1B5E54` / muted violet `#594B72`**) against luminous warm sunlit cream/gold—matching `map_05_final_graded.png` (no pale washed-out grey-blue shadows).
   - **Outlines:** Tone down dark outer silhouette blend (subtle ~30–40% darkening, never thick black ink everywhere) and let crisp 1-px bright inner convex bevel highlights pick out sunlit masonry edges cleanly (`Outline Tutorial 09:40`). Keep foliage, terrain, paving, water and cast shadows 100% outline-free.
   - **Water (`River.shader`):** Replace busy high-frequency horizontal white glint dashes (`axis.y * 31`) and cluttered floating rock blobs with calm darker upside-down planar reflections + sparse low-frequency horizontally stretched low-alpha sunlit bands + clean 1-px shoreline foam hugging piers/banks + deep cast shadows on water (`Water Tutorial 12:06`).
   - **Volumetric god rays (`Pigment.shader`):** Replace the barely visible single-band `0.186` tint with **unmistakable, broad warm diagonal volumetric shafts** streaming across shadow canopies, bridge arch and river (`Volumetric Lighting 10:46`), composited **after outlines** (`God Rays Apply After Outlines`) with crisp pixel-stepped vs. lightly smoothed toggleable.
4. **Weighted Movement Physics, Sprint Feel & Spring Cloth (`Crossing.cs`, `Walker.cs`, `Io.cs`):**
   - **Root cause found:** Live play used instant binary velocity (`Crossing.cs` line 76: zero acceleration/deceleration, zero jump/dash/gravity) and stiff sine-wave cape rotation (`Io.cs` line 77) with a single recycled dust cube.
   - **Required fix:**
     - Add continuous **acceleration (`~0.12 s`)**, weighted **deceleration/braking (`~0.16 s`)**, brisk **sprint (`~5.2 m/s`) with dynamic `15–22°` forward torso lean & energetic stride** (`rg_knight_run_0107.png`), snappy **dash/dodge burst (`Space` or `Right-Click`)**, and real **gravity + short jump/step-down** physics with continuous ground probing—while keeping `P` (the deterministic 6-second trace) and all `12/12` `T01–T06` checks passing!
     - Drive cloak segments, hair tail and satchel with **true damped spring physics** reacting to velocity, turns and wind gusts.
     - Replace the single dust cube with a **pooled 1-px pixel dust emitter** spawning 2–3 tiny warm dust motes on brisk strides, sprints, landings and sharp brakes.

---

Start with `START-HERE.md` and `game_concept_design_summary.md` (§§12, 11, 1, 3, 7, 10). Follow `remote-skills/dream-game-art-direction/SKILL.md` and `remote-skills/dream-game-art-direction/references/red-giraffe-3d-pipeline-study.md` strictly. This brief supersedes both the archived Test 01 Godot brief and all earlier *Sunlit Pixel Bridge* / delayed-bridge-swap drafts.

## 1. Team role boundary & build authority

- **Antigravity (Architect, Planner, Story Author & Skill Maintainer)** owns game design, story/arc psychology, open-world scale, `DG-01`–`DG-07` contracts and `remote-skills/dream-game-art-direction/`.
- **GPT-6.3 Astra (Lead Developer)** is authorized to build **Test 02 only** in an isolated Unity URP project (`D:\Dream Game\DreamGame-Test02`, evidence under `D:\Dream Game\Test02-Evidence\<run>`). Do NOT alter confirmed story/visual rules, do NOT expand into Test 03 (Act I region, beacon quest, skirmish), combat, progression or multiplayer, and do NOT install another engine, buy software or modify `CanalLab` / `Videos`.

## 2. Visual & world baseline (Locked 14 December 2026)

- **Sole visual & technical master:** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`Map Showcase`, `Riding Horse Animation`, `More Art Reference + Animations`, `More Maps and Animations`, `Outline Tutorial`, `The Secret to Smooth 3D Pixel Cameras`, `Volumetric Lighting`, `Water Tutorial`), documented in `SKILL.md` and `references/red-giraffe-3d-pipeline-study.md` (with 28 lossless 1080p/4K reference frames in `D:\Dream Game\visual_reference_scratch\video_analysis\stills\`).
- **Scrapped (do NOT use):** *Rover Crossing Jinzhou’s Sunlit Pixel Bridge.webp*, earlier 2D Rover/Jinzhou bridge studies, the alternate *Courier crossing at Lantern Quay* illustration and Grenzo’s framing are completely retired.
- **World & story context:** The multiverse incursion has **already appeared** when the player enters Dream Game, and the entire goal is to stop it. Map scale and pacing follow **Wuthering Waves** (vast vertical multi-biome regions radiating from a fortified central stronghold). Test 02 proves a single bounded vertical slice of that world—an **Outskirts Crossing** framing an unmistakable **already-active Incursion Rift** vista on the horizon—while keeping original Dream Game characters (**Io**) and assets.

## 3. Verified Unity environment & strict `C:` drive rule

| Check | Verified state (14 December 2026) | Developer requirement |
| --- | --- | --- |
| Unity & URP | `D:\Dream Game\6000.3.30f1\Editor\Unity.exe` / `Unity.com`, bundled URP **`17.3.0`**, active Personal license, Visual Studio Community 2026. | Pin exact resolved versions in `ProjectVersion.txt`, `Packages/manifest.json` and `packages-lock.json`. |
| Smoke test | **Passed (14 Dec 2026)** in `D:\Dream Game\UnitySmokeTest`: Mono Windows x64 build (`0` errors, `75.09 s`), live `SmokeTest.exe` rendered 15 frames on **AMD Radeon RX 6600** (Editor `Direct3D11`, Player `Direct3D12`), `exit 0`. | Use Mono for Test 02 iteration. Log graphics API in both Editor and Player; IL2CPP remains untested. |
| Disk & `C:` protection | `~81.5 GiB` free on `D:`, `~2.15 GiB` free on `C:`. `UPM_CACHE_ROOT`, `ASSETSTORE_CACHE_PATH`, `BEE_CACHE_DIRECTORY` and NTFS junctions (`Local\Unity\cache|Caches|Editor`, `Roaming\Unity\Asset Store-5.x`) point to `D:\Dream Game\UnityData\`. | **Always invoke Unity via `D:\Dream Game\Launch-Unity-On-D.cmd`** (or set `TEMP`/`TMP` to `D:\Dream Game\UnityData\Temp`) so **zero** Unity build/shader temp bloat lands on `C:`. |

## 4. Exact Test 02 Scope & Red Giraffe 3D Pipeline Requirements

Build the **Outskirts Crossing & Active Incursion Sightline** (`DG-06`) and rehearse **Io** along the shared 6-second deterministic trace (`DG-03`), plus live WASD + sprint exploration so Kurt can playtest it directly:

1. **Neutral Geometry & Depth Proof (`DG-06`, `Map Showcase.mp4`):**
   - Origin `(0,0,0)` at west bridgehead deck centre (`+X` east, `+Z` north, `+Y` up, metres).
   - Shaded ruin approach (`X −5..0`, `Z ±1.8`, dark stone arch/canopy framing near-left corner), solid stabilizer beacon post base at `(−0.30, 1.52)` (`0.40 × 0.40 m`, warm amber beacon above head height), `6 m × 3 m` stone crossing (`X 0..6`, `Z ±1.50`, `0.15 m` raised stone parapets leaving `2.70 m` clear, thick visible fascia & supports dropping to water at `Y −1.40`), three `0.15 m` rises at `X 6.20, 6.60, 7.00` (`0.40 m` pitch → landing `Y +0.45`), overlook landing (`X 7.20..10.20`, `Z ±2.00`) closed cleanly with believable masonry/cliff returns, two staggered grass/reed beds (shadow-cooling, non-blocking), dark pine foreground silhouettes, and a distant **already-active Incursion Rift** vista beyond the valley.
   - Author chunky low-poly forms and **2–4 band toon materials** (zero noisy photoreal textures). Verify height separation in grayscale with outlines, reflections and shafts off before grading.
2. **Smooth Pixel-Snapped Orthographic Camera (`DG-04`, `The Secret to Smooth 3D Pixel Cameras.mp4`):**
   - Fixed orthographic `30°` yaw / `40°` pitch in main take (free character yaw; isolated `45°` orbit diagnostic run separately).
   - Compare `14 m` vs `16 m` visible width first, lock width, then compare **`240×135` (`8×` @ 1080p)** vs **`192×108` (`10×` @ 1080p)** (note Red Giraffe’s *Riding Horse* & *Train Valley* measure `240×135` @ `8×`).
   - Compute `q = W / N` (equivalently `(orthographicSize * 2f) / targetHeight`). Snap camera-space `X` and `Y` only against a **globally anchored world-origin rotation basis** (never anchor to previous-frame `worldToCameraMatrix` position). Store `loss = pos - round(pos)`, render overscanned `(N+2) × (H+2)` with 1 guard texel per side on the Scene Camera (`POST-PROCESSING: ACTIVE`), and shift the presentation quad on a clean high-res `MAIN CAMERA` (`POST-PROCESSING: DISABLED`, `RENDER PASSES: 0`). Crop guard texels cleanly and verify stationary marker error ≤ `0.50` output px/axis. Keep simulation/collision continuous in world space.
3. **Shared Low-Res Grid & Perceptual Color Quantization (`DG-02`, `Map Showcase.mp4`, `Outline Tutorial.mp4`):**
   - Render/downsample Color, Depth and World Normals onto the **exact same low-res grid** (zero mixels).
   - Run CIELAB perceptual color quantization (`24–32` trial authored swatches with named ramps; validate a neutral patch and known swatches; check color encoding once; keep native-res UI completely outside world quantization).
4. **Selective Dual-Channel Outlines (`DG-02`, `Outline Tutorial.mp4`):**
   - 4-neighbor cardinal check (up/down/left/right) on aligned low-res Depth and World Normals.
   - **Critical orthographic rule:** Convert raw depth using **orthographic linear depth** accounting for D3D reversed-Z (do NOT apply perspective `LinearEyeDepth`).
   - One-sided dark outer silhouettes (`(neighborDepth - centerDepth) > _EdgeDepthBias` → `R` mask) and one-sided bright inner convex bevel creases (`normalDiff > _EdgeNormalBias && centerNormal.z >= neighborNormal.z`, aborting when `abs(neighborDepth - centerDepth) > _EdgeDepthBias * 0.25` or across mask boundaries → `G` mask), driven by an occlusion-tested (`objectDepth >= sceneDepth + _DepthThreshold`) Unity Layer mask.
   - **Exclude** terrain, grass/reeds, pine canopies, ground paving, water, cast shadows and dense curved small props.
5. **5-Layer Planar Pixel Water (`DG-05`, `Water Tutorial.mp4`):**
   - **Must run before color quantization** so depth gradients and reflections snap cleanly into the palette.
   - Coarse subdivided plane displaced in vertex shader by **two perpendicular multiplied sine waves**, linear `DepthFade`, **depth-weighted refraction** (`noise * amp * depth_fade_raw` so zero tearing at waterline), ~1-px depth shoreline foam (organic breaks preferred over outline pass), horizontally stretched low-alpha surface highlights (never specular glitter), real cast shadows on water, and an independently toggleable **lightweight low-res Planar Reflection Camera** (4×4 plane mirror matrix + oblique clip plane, culled geometry, **no post-processing or outlines**, running before main render, sampled with dual counter-scrolling distortion and flipped X `1.0 - distortedUV.x`).
6. **Optional World-Space Stepped Cloud Shadows & Low-Res God Rays (`DG-05`, `Volumetric Lighting.mp4`):**
   - Project reconstructed world positions via $(VP)^{-1}$ onto cloud ceiling $y = h$ with **stepped banding** (`ApplySteppedBanding`—never soft blur; toggleable `Cloud Shadow Apply Before Quant`).
   - Optional low-res raymarched god ray composited **after outlines** (`God Rays Apply After Outlines`), with crisp pixel-stepped vs. lightly smoothed toggleable for Kurt’s review. Scene must read cleanly with shafts and clouds disabled.
7. **Original Articulated Character & Shared 6-Second Trace (`DG-03`, `DG-07`):**
   - Original articulated **Io** (`1.75 m` height, `0.32 m` capsule radius, dark silhouette + asymmetrical hair mass + short weather cape + satchel + 1–2 pale upper accents + crisp directional cast shadow + optional subtle 1-px dry-stone step dust puffs; mark external rigged-mesh import unproven if authored directly in Unity).
   - Shared 6-second deterministic replay (`360` frames @ `60 fps`):
     - `0.00–1.00 s (0–59)`: `X −2.4 → 0 m` (exit shaded arch, clear beacon post)
     - `1.00–3.50 s (60–209)`: `X 0 → 6 m` (mid-deck at `2.25 s` / frame `135`)
     - `3.50–4.00 s (210–239)`: `X 6 → 7.2 m` (ascend 3 rises; verify planted soles on visible treads)
     - `4.00–4.50 s (240–269)`: `X 7.2 → 7.8 m` (brake smoothly to rest)
     - `4.50–5.25 s (270–314)`: Hold `7.8 m` (planted `135°` turn toward beacon/horizon, fixed camera yaw)
     - `5.25–6.00 s (315–359)`: Hold `7.8 m` (cape/satchel settle)
   - Also allow free player **WASD + Sprint** exploration and runtime toggle keys for grid (`240×135` / `192×108`), snap-only vs. compensated, layer passes (neutral / lit / quantized / outlines / water reflection / clouds / god rays), and collider debug overlay.

## 5. Required Verification, Evidence & Return Handoff

| Check | Required evidence in `D:\Dream Game\Test02-Evidence\<run>` |
| --- | --- |
| **Launch & build** | Date, `DreamGame-Test02` path, Unity `6000.3.30f1` & resolved URP `17.3.0` versions, Editor vs. Player graphics API, exact replay/build commands, verified Mono Windows x64 executable launch, `C:` free space check and any errors. |
| **Layer progression stills** | Identical pose/frame (`frame 135` mid-deck) lossless native + 1080p stills: (1) neutral geo grayscale, (2) ungraded lit, (3) CIELAB quantized, (4) + selective `R/G` outlines, (5) + 5-layer planar water, (6) + stepped clouds & optional god rays (pixel-stepped vs. lightly smoothed). |
| **Motion & camera** | Same 6-second 60 fps replay at `14 m` vs `16 m` width, then `240×135` (`8×`) vs `192×108` (`10×`), `snap-only` vs `compensated` (report max stationary marker error per axis vs. `0.50` output px bound), plus isolated `45°` orbit clip. |
| **Collision (`DG-07` `T01–T06`)** | One explicit Pass/Fail row per `T01–T06` (center + `Z ±0.90` shoulders both directions, parapet/post slides, true steps vs. support ramp comparison, 30/60/120 fps determinism, overhang fade / grid swap invariance, invalid-spawn recovery) with clean view beside collider/contact overlay. |
| **Unrecorded performance** | Warm-up + 3 live runs without recording: hardware, resolution, median, p95, worst frame vs. `16.7 ms` budget, plus isolated per-layer cost (quantization, outlines, planar reflection camera, clouds, god rays). |
| **Record write-back** | Update `START-HERE.md`, `game_concept_design_summary.md` (§§1, 10, 12) and affected `DG-02`–`DG-07` plans with measured results, honest untested items and the review checklist for Kurt & Antigravity. |

**Stop for Kurt’s and Antigravity’s review before Test 03.**
