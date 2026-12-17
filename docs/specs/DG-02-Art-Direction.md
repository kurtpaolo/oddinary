# Art direction and rendering

## 18 December 2026 · Test 02M evidence

Sunlit Terrace now uses six material values on the shared 384 × 216 Fixed High and 480 × 270 Free High grids. The outline comparison changed 18,074 of 129,600 native pixels. Without ink the tabletop projects beyond its shadowed pedestal, the eaves shade the windows and the bronze pull casts a separate shadow on the door. Idle actor masks measured 26 pixels at arrival and 25 at the ledge, including the weapon. The earlier two regions retain Lab mapping. Visual acceptance in motion remains open.

[Review](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-Review.md) · [3D proof](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-3D-Proof.png) · [Measurements](../../Test02-Evidence/20261217-BlackShores-02M/Verification.json) · Awaiting Kurt and Antigravity. Test 03 stays on hold.

**Dream Game · Plan 02 / 07 · Updated 17 December 2026**  
Use this plan for environments, characters, props, lighting, shaders, UI integration and visual reviews.

**Sole visual baseline (locked 14 December 2026, upgraded 17 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` + the curated **`remote-skills/dream-game-art-direction/references/visual-benchmarks/`** pack (`red-giraffe-01`–`05` for tactile 3D lighting/overhangs/bevels + `fawndell-01`–`05` & `fawndell-spatial-study-720p.mp4` strictly for 3D terraced spatial & elevation clarity inside our own Red Giraffe pixel-art style). *Rover Crossing Jinzhou’s Sunlit Pixel Bridge.webp* and all earlier 2D concepts are **scrapped**.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

> **Test 02M · 17 December 2026 · Real 3D Volume, Per-Material 4–6 Band Stepped Toon Lighting, Contact AO & Specular Bevels Reset**
> Audit of Test `02L-Relief` against `red-giraffe-01-diner-3d-volume.jpg`, `red-giraffe-05-bevel-outlines.jpg`, and Fawndell confirmed that hard global 32-swatch `Nearest(Lab)` crushing + binary `light > 0.07` switches + 2D `sin()` terrain squiggles flattened true 3D depth and threatened future PvP spatial readability. Lock this upgraded rendering contract for **Test 02M** and all future regions:
> - **Per-Material 4–6 Band Hue-Shifted Stepped Toon Ramps (RETIRE Global 32-Swatch Starvation!):** Every material (limestone, grass, earth road, wood, metal, foliage, water, cloth) owns a clean **4–6 value stepped ramp** driven by **true continuous `dot(N, L)` + cool chromatic shadow shift + warm/crisp specular bevel glint** on the shared low-res pixel grid (`384×216` Fixed / `480×270` Free) — preserving 100% crisp pixel-art color stepping WITHOUT crushing slopes, overhangs, or multi-fighter PvP colors into 2-band MS-Paint blocks!
> - **Real Contact Ambient Occlusion (SSAO / Crevice AO) & Micro-Detail Shadows:** Darken every physical contact seam (under overhanging table tops/eaves/grass cliff lips, around tree trunks/table legs, at wall-floor and cliff-base corners) and tune shadow bias so even small 3D details (door handles, posts, railing rails, overhanging lips) cast sharp readable 1–2 px shadows!
> - **Real 3D Beveled Geometry (Zero Bare Boxes or Painted Slopes):** Every architectural prop, bridge, stair, roof eave, doorway, table, bench, and cliff terrace MUST possess physical 3D thickness, bevels, recesses, and overhangs so the scene reads as unmistakable 3D **even with outlines toggled OFF** (exact `red-giraffe-05-bevel-outlines.jpg` left-vs-right test!).

> **Historical Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Render an original already-incursed outskirts crossing in Unity URP strictly matching Red Giraffe’s 3D pipeline. Compare the frame at 2.25 s across layer toggles (neutral geo → lit → palette → outlines → water/atmosphere) with the same camera, geometry, pose and grid. Leave the final grid choice open until Kurt sees motion.

## The 3D baseline is settled

Use the 8 local Red Giraffe videos (`Map Showcase`, `Riding Horse Animation`, `More Art Reference + Animations`, `More Maps and Animations`, `Outline Tutorial`, `The Secret to Smooth 3D Pixel Cameras`, `Volumetric Lighting`, `Water Tutorial`) as the **sole** visual and rendering standard. Skip 2D replacement concepts. Every visual judgment is made on moving Unity 3D captures against Red Giraffe’s real 3D renders.

Read every frame at normal gameplay viewing size first: dark foreground framing (canopies, arches, cliff shade), a crisp dark moving actor silhouette with 1–2 pale upper accents and grounded cast shadow, calm quantized stone/earth planes, cool chromatic shaded walls, reflective planar water with 1-px shoreline foam, and an unmistakable active incursion landmark ahead.

## From Red Giraffe’s 3D footage to Dream Game

| Observed in Red Giraffe’s 8 videos | Build in Dream Game (Test 02 Outskirts Crossing) | Reject |
| --- | --- | --- |
| Compact dark actor + pale upper accent (`Riding Horse`, `More Maps`) | Io’s tapered dark silhouette, short weather cape, diagonal strap, pale cuff/collar and satchel with crisp directional cast shadow | Separate hair strands, detailed face at distance, or trim-dependent readability |
| Chunky low-poly stone & warm/cool quantized planes (`Map Showcase`, `Water Tutorial 12:06`) | Worn sunlit cream/limestone deck above cooler jade-teal/violet shaded walls, thick fascia/supports and deep indigo shadow over water | Noisy photoreal textures, border lines replacing thickness, or floating feet |
| 5-layer pre-quantization planar water (`Water Tutorial`, `Train Valley`) | Deep petrol shadow, jade-celadon open water, darker upside-down planar reflections, stretched low-alpha highlights and ~1-px depth shore foam | Scattered bright sparkle, unquantized smooth water gradients, or outlined water |
| Dense shadow-cooling grass & dark pine framing (`Riding Horse`, `More Maps`) | Staggered reed/grass clusters shifting cooler under cast shadows + dark pine/ruin foreground framing | Uniformly lit individual blades or outlines drawn on foliage/terrain |
| Active horizon & human anchor (`Volumetric Lighting 10:46`) | Familiar warm amber stabilizer beacon at the crossing + an **already-active Incursion Rift** visibly fracturing the distant vista | Sleepy untouched village with no crisis cues, or bright competing glints on every prop |

Use one clue to age a building, one repair to show current use and one ordinary activity to establish scale. For example, a worn threshold, a new flood gauge and a tied delivery cloth can share one corner. Move them away from the walking silhouette. Add detail by giving a surface a purpose, a lighting change or a clear response to motion.

## Colour script

These sRGB starting colours are authored suggestions. The approved image governs the relationships. Recheck actual output through the display pipeline.

| Material | In light | In shade | Local influence |
| --- | --- | --- | --- |
| Limestone | Honey #FFD184 | Rose violet #86618A | Indigo #344C74 under the arch with restrained reflected teal low down |
| Canal | Celadon #99C678 | Petrol #12445A | Jade #288D78 between shade and sun, pale gold in a few patches |
| Io | Cuff #FFE2AC | Ink #191E40 | A cool blue plane on the lit hair mass |
| Growth | Vermilion #DF4738 or straw #F5BB66 | Wine #67233D | Borrow the bank’s shadow colour at the roots |

Keep the warm key high to screen right for the ordinary crossing. Let cast shadows fall down-left. Separate the foot contact from the long shadow. In overcast places replace honey with cool sky light and let warm reflected clay mark a doorway. At night protect a dark interval between the figure and the fog. During the incursion keep the amber lamp fixed while movement, wetness and the destination change. Preserve the same person and landmark across lighting conditions.

## Make and review the frame

1. **Block first.** Set scale, camera, neutral ground, supports, step heights, landing and anchored post. Overlay colliders before placing trim. Verify the bridge remains three-dimensional in grayscale without water glints or shafts.
2. **Stage a true Red Giraffe humanoid silhouette (ZERO Roblox box-stacking).** Author Io as a **smooth, tapered, skinned low-poly humanoid mesh** (`SkinnedMeshRenderer` or smoothly lofted/welded humanoid anatomy; ~7.5–8 heads tall, head `0.19–0.21 m` wide, slender tapered limbs, narrow boots, sculpted flowing hair and multi-segment tapered cloak—never rigid `Block()` box limbs or oversized pillow collars). At Red Giraffe’s `22–26 m` wide framing, Io spans **`~10–14%` of frame height (`13–19` native pixels)** and reads cleanly via dark outer cloak/hair/legs framing a crisp pale chest/scarf accent + long deep-indigo cast shadow, without heavy black outlines eating the character.
3. **Light with deep Red Giraffe contrast.** Compare neutral geometry, key plus fill, then the quantized grade at fixed exposure. Drive cast shadows into **deep midnight indigo (`#101529`–`#181E38`)** and shaded masonry faces clearly cool (**deep jade-teal `#1B5E54` or muted violet `#594B72`**)—never pale washed-out grey-blue. Keep sunlit stone and sprawling wheat warm and luminous; stage the distant active Incursion Rift with monumental hazy fractured architecture and unmistakable warm diagonal god rays (never a neon cartoon lightning sticker).
4. **Render on a shared grid.** Use Unity URP, C# Render Graph passes, HLSL and point-sampled targets. Pass colour, depth and world normals through the **same** low-res pixelate pass so no mixels appear. Author simple chunky geometry and 2–4 band toon materials so perceptual palette quantization (CIELAB first trial, 24–32 swatches as an experiment) collapses surface noise into calm painterly clusters while shifting shaded walls cool and cast shadows deep indigo. Keep apparent pixel size fixed.
5. **Add only selective, one-sided separation.** Use a 4-neighbor cardinal check on aligned low-res depth and normals with an occlusion-tested Unity Layer mask (`R = Depth` dark outer silhouette on foreground pixels; `G = Normal` bright inner bevel crease yielding to silhouettes). Use **orthographic** linear depth for our orthographic camera. Exclude terrain, grass/reeds, floors, water, cast shadows and cluttered small curved meshes. Composite optional low-res raymarched god rays **after outlines** (`God Rays Apply After Outlines`), and run water **before color quantization**. Keep bloom, blanket outlines, global dithering and sharpening off by default. Present native text, icons and prompts after world processing.
6. **Compare.** Match pose and framing across both trial grids in Plan 04. Lock one before comparing grades. Inspect the roof diagonal, planted boot, bridge edge and reflection at native, enlarged and chat size. Then watch the six-second clip muted and check that the eye still follows Io into the landing.

## Evidence to revisit

| Compare | What to carry into the new scene |
| --- | --- |
| [Ocean ruins from 12:09](https://www.youtube.com/watch?v=RU3EReALbEU&t=729s) | Compare one sunlit cap, the cooler wall, the dark waterline and its broken reflection. Follow the light through these large shapes. Avoid sampling a transition fade as a target exposure. |
| [Rider at 6:42–6:49](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=402s) | Let the rider and mount merge into a readable dark gesture. A few cool marks explain the head and shoulder. Keep the grass behind them broad and quieter. |
| [Coast at 7:23–7:34](https://www.youtube.com/watch?v=Ua2EXkOmrpA&t=443s) | Preserve the separation between a small figure, open warm ground, pale shore and cool water during a turn. Treat the illustrated example as a visual comparison. It does not establish the creator’s own rendering settings. |
| [Renderer Short at 0:16–0:21](https://www.youtube.com/watch?v=5IIyAumi1gU&t=16s) and [supplied frame](https://chatgpt.com/library?file_id=libfile_2088e403d59c8191a8ab62bf2c086333&account_id=f78debd7-2012-40bb-8984-949bb335b8d0) | Keep the overlaps, visible drops and lit and shaded planes. Check what stands above the route and what passes underneath. |

Use [Red Giraffe’s renderer demonstration](https://www.youtube.com/watch?v=Mp7eQsiZ_wA&t=243s) for the sampling comparison, [palette discussion](https://www.youtube.com/watch?v=Mp7eQsiZ_wA&t=587s) for perceptual matching, [TowerKeep](https://www.youtube.com/watch?v=qh2FpSMCKPw&t=328s) for build order and [Rural Town](https://www.youtube.com/watch?v=-aep97ftR44&t=33s) for colour and shadow progression. Exact native grid, palette, rig, physics and camera constants are project trials. Save original source art and provenance with each deliverable.

## Historical Test 02 implementation evidence · 14 December 2026

Frame 135 is recorded in Layers/00–08, with diagnostics in 09–15. All 32 palette test colours were within 1 byte level. The neutral returned #838383. Occlusion uses hardware depth equality against the shared depth attachment. Inspect the hair against the rear rail.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

Io uses 19 bones and 430 blended vertices. The frame-135 comparison records 15, 21, 13 and 18 pixels at 22/240, 22/320, 26/240 and 26/320. Check the pale accent and rear rail in motion. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02E implementation evidence | 17 December 2026

The 24 m view keeps the 384 x 216 grid. Only exposed brows receive the new cliff outline. The bevel is 0.208 m wide. The exposed slopes have dark fluted walls and a cool transition between -1.4 and -0.2 m. All 32 CIELAB reference strips passed.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

Live rendering is locked to 24 m at 384 × 216 with a 386 × 218 guarded grid and 5× presentation at 1080p. A separate depth-tested mask reveals hidden fragments over solid architecture. A 4 × 4 Bayer cutout opens locally in overhead panels. The ribs, eaves and shadow pass remain solid. All 32 Lab patch interiors measured within one byte per channel. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

The 32-swatch palette includes #DF3648, #9A2137 and #482539. All patches measured within one byte per channel. The mask can blend with the sunlit parapet at mid-deck. Check it in motion. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
