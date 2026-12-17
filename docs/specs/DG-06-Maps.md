# Map design and open-world region architecture

## 18 December 2026 · Test 02M evidence

Sunlit Terrace starts at the watchhouse. The lower bank, courtyard and lookout stand at 0, 2.4 and 5.2 m. The stream is at −1.15 m. The ramp rises 2.8 m over 10.45 m and passed its 15° normal check. There are 29 rooted trees and 5,767 grass clusters. The join audit reported zero residual coplanar overlaps across 119,724 output triangles.

A preflight uncovered a false swim below the courtyard. Continuous tread tops above the bevels fixed the missed floor probes. All 100 directional walk and sprint runs stayed grounded across 32,690 ticks. The 22-stop route finished without resets or swimming. The Maps round trip retired every previous mesh. Elevation and cover recognition in under 150 ms remains an untested human target.

[Review](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-Review.md) · [3D proof](../../Test02-Evidence/20261217-BlackShores-02M/Test02M-3D-Proof.png) · [Measurements](../../Test02-Evidence/20261217-BlackShores-02M/Verification.json) · Awaiting Kurt and Antigravity. Test 03 stays on hold.

## 17 December 2026 · Test 02L terrain and camera revision

[Play Test 02L](Test02-Evidence/20261217-BlackShores-02L-Relief/Play-BlackShores-02L.cmd) · [16-second motion study](Test02-Evidence/20261217-BlackShores-02L-Relief/Frontier-Relief.mp4) · [Comparisons](Test02-Evidence/20261217-BlackShores-02L-Relief/Frontier-Comparison.png) · [Review](Test02-Evidence/20261217-BlackShores-02L-Relief/Frontier-Review.md) · [Measurements](Test02-Evidence/20261217-BlackShores-02L-Relief/Verification.json)

Broken snowdrifts, trail markers, dark exposed rims and shaded rock faces show where the ground changes height. Tree crowns move with the wind in both regions. A fractured ring and layered ridges replace the distant spike field on Verdant Frontier. The 99 Frontier tree sites match the prior tree revision. The new materials use the existing palette. Look-ahead samples on the terrain mesh mark sudden losses of support. Cap edges use distance to the outer rim. The marker spacing and color bands remain subject to play review.

## Test 02L tree revision · 17 December 2026

[Play revised Test 02L](Test02-Evidence/20261217-BlackShores-02L-Trees/Play-BlackShores-02L.cmd) · [Before and after](Test02-Evidence/20261217-BlackShores-02L-Trees/Trees-Before-After.png) · [Review](Test02-Evidence/20261217-BlackShores-02L-Trees/Test02L-Trees.md) · [Measurements](Test02-Evidence/20261217-BlackShores-02L-Trees/Verification.json)

Frontier has 64 forked broadleaf trees, 28 green pines and 7 snow-covered pines. Shoals has 49 coastal cypresses. The revised trees retain the existing root sites, map seeds and palette. All 18 paired camera locations matched. The revised static geometry audits reported zero remaining coplanar overlaps in 119,941 Shoals and 218,221 Frontier triangles. The original films below predate the tree revision.

## Test 02L implementation evidence · 17 December 2026

[Shoals tour](Test02-Evidence/20261217-BlackShores-02L/Archipelago-Tour.mp4) · [Frontier tour](Test02-Evidence/20261217-BlackShores-02L/Verdant-Frontier-Tour.mp4) · [Review and fixes](Test02-Evidence/20261217-BlackShores-02L/Test02L-Review.md) · [Measured results](Test02-Evidence/20261217-BlackShores-02L/Verification.json)

Shoals now has 49 rooted cypresses and 9,819 accepted planting clusters. Frontier uses one 160 × 148 m grid including submerged edges, 99 trees and 27,458 accepted clusters. Travel via the pause menu retired 237 and 284 generated meshes with zero surviving retired meshes before each new build. Each region matched the 32 palette swatches to one byte per channel and 82,944 Fixed/Free shadow samples. FacetJoin reported zero remaining overlaps in the two audited static batches.

The Shoals tour reached 54/54 stops. The Frontier tour reached 22/22 with 343 swimming frames, 91 underwater camera frames and a 13.435 m summit. Ten separate Frontier checks covered representative movement, lower floors, a stair barrier and granite traversal. The narrow coastline view, prolonged travel, arbitrary slopes and controller feel remain for review. Test 03 stays on hold.

**Dream Game · Plan 06 / 07 · Updated 17 December 2026**  
Design vast, vertical, Wuthering-Waves-scaled multi-biome regions around an **already-active multiverse incursion**, rendered strictly on Red Giraffe’s 3D pixel baseline.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

> **Test 02M · 17 December 2026 · Focused `~50×50 m` Handcrafted 3D Craft & PvP Spatial Readability Benchmark Slice (`Sunlit Terrace`)**
> Pause sprawling multi-climate procedural expansion and lock our **gold-standard 3D pixel-art look, lighting, and PvP spatial readability** on one ultra-crafted, cohesive single-biome `~50×50 m` benchmark slice (`Sunlit Terrace` — added as the new default startup map in Pause → `Maps`, keeping `Obsidian Shoals` and `Verdant Frontier` accessible in `Maps` for direct before/after comparison!):
> - **Cohesive Single-Biome Palette & World Logic (Everything Belongs Together!):** Warm sunlit Huanglong-inspired frontier courtyard & forest clearing — golden-emerald meadows (shifting cool emerald-teal in cast shadows), calm cobblestone & warm packed-earth lanes, weathered limestone & warm timber architecture, towering `8.5–14 m` 3-tone leafy trees, sculpted warm-ochre/slate terraced cliffs, and a recessed crystal-turquoise stream. Zero clashing snow-next-to-summer patchwork!
> - **Fawndell-Grade 3D Terraced Elevation Grammar (`references/visual-benchmarks/fawndell-01`–`04`):** Build **3 unmistakable discrete elevation tiers** (`Lower Stream Bank Y = 0.0 m` → `Mid Courtyard & Clearing Y = +2.4 m` → `Upper Overlook Terrace Y = +5.2 m`) where every terrace edge has a **thick sculpted faceted rock cliff wall + projecting overhanging grass/stone lip casting a real shadow onto the rock below + dark Contact AO pooling at the cliff base**! Connect tiers with (1) **real carved stone stairs with stepped cheek walls & waist rails** and (2) **one clearly bordered, gently graded sloped dirt-and-curb ramp** whose smooth `N · L` shading + side curb posts make uphill vs. downhill 100% unmistakable!
> - **Red Giraffe-Level Tactile 3D Props & Architecture (`references/visual-benchmarks/red-giraffe-01`–`05`):**
>   * **Frontier Watchhouse / Waystation Pavilion** on the Mid Courtyard: thick overhanging timber roof eaves casting deep shadow onto walls below, **recessed wooden doorway with jamb depth AND a real protruding 3D metal door handle catching a 1-px specular highlight and casting a sharp shadow onto the door**, recessed window frame, and stone foundation plinth!
>   * **Courtyard Outdoor Seating & Waypoint Props:** Round/rectangular **beveled wooden tables with wider overhanging tabletops clearly shadowing their narrower pedestal legs**, matching low stools, wooden barrels/crates, and glowing amber waystone lanterns (`2.4 m`) casting crisp shadows across **perspective-anchoring checkered/cobbled courtyard flagstones**!
>   * **Beveled Arched Stone & Timber Bridge** spanning the recessed turquoise stream (`Y = -1.2 m` water inside sculpted rocky banks with a small stepped waterfall feeding it from the upper terrace!).
> - **PvP Spatial Clarity Proof:** Clean, calm ground surfaces with crisp contact shadows and obvious cover/elevation boundaries so two fighters' exact 3D height, distance, and sightlines read in `< 150 ms` in BOTH Fixed Ortho (`384×216`) and Free Perspective (`480×270`)!

> **Historical Test 02L · 17 December 2026 · On-Demand `Maps` Menu Switcher + Map 2: `Verdant Frontier` (Huanglong-Inspired Central Plains/Forest + Seashore + Snowy Mt. Firmament) + Map 1 Cleanup (`ShoalsMenu.cs`, `Crossing.cs`, `Lens.cs`, `Surface.hlsl`, `Valley.cs`, new `Frontier.cs`)**
> - **Separate On-Demand `Maps` Switcher in Pause / Settings Menu (`ShoalsMenu.cs`, `Crossing.cs`):**
>   * Add **`Maps`** directly in the Pause Menu (`Resume` | `Maps` | `Settings` | `Exit`) and accessible from Settings.
>   * **Strict Single-Map Isolation (Zero Stacked Memory/GPU Bloat):** Selecting a map cleanly **unloads/destroys** the entire active map hierarchy (meshes, colliders, water, grass, trees, particles), swaps to that map’s dedicated **32-color Red Giraffe CIELAB palette + sun/sky lighting**, loads ONLY the chosen map, resets camera/cloth/VFX, and teleports Io cleanly to the new map’s arrival landmark!
> - **True Human-to-World Monumental Scale Audit (BOTH Maps — Fix Giant Character vs. Tiny Trees!):**
>   * Keep Io at true human `1.64 m` scale and **scale the environment properly around a human!** Mature trees on BOTH `Obsidian Shoals` and `Verdant Frontier` MUST stand **`8.5–15.0 m` tall (`5×–9×` Io's height; younger coastal/accent pines `6.0–8.0 m`, NEVER `2.5–4 m` half-tree shrubs!)** with **`2.4–4.2 m` clear trunk height** beneath overhanging boughs so Io walks beneath real towering canopies! Gates/porticos/torii stand `4.5–7.5 m` tall, waystone lanterns `2.0–2.8 m`, waist balustrades `0.85–1.05 m`, and cliffs/ridges rise monumentally (`6–14+ m`).
> - **Map 1 (`Obsidian Shoals`) Visual Cleanup (`Surface.hlsl`, `Valley.cs`, `Coast.cs`):**
>   * **DELETE `Surface.hlsl` lines 101 & 107** (`lerp(bright, float3(77, 158, 134), ...)`), which painted bizarre random cyan/green Pac-Man blobs onto flat stone plazas/paths!
>   * Keep grass strictly on intentional **dark-soil meadow beds** (never sprouting out of bare grey stone slabs!), ground bridge-to-cliff junctions with natural sloped masonry buttresses/embankments, and simplify noisy cliff veins into calmer 3-value sculpted Red Giraffe rock planes.
> - **Map 2 (`Verdant Frontier` — Wuthering Waves Huanglong-Inspired Multi-Biome Showcase, `~160 m × 140 m`, 100% Original Dream Game IP on Red Giraffe 3D Pipeline):**
>   * Built on a **continuous, smoothly sculpted terrain height/terrace surface** (ZERO slapped-together overlapping disks!) with its own dedicated **32-color Red Giraffe Natural-Biome CIELAB Palette** uniting 3 seamlessly transitioning biomes:
>     1. **Zone A — Sunlit Central Plains & Whispering Forest (`Y = +0.5 → +3.5 m`, Center/West):** Rolling warm sunlit olive-emerald meadows shifting cleanly to deep cool emerald-teal under cast shadows (`Riding Horse` / `More Maps` signature!), winding **warm packed-earth & stepped sandstone frontier roads** (clean path contrast, zero grass on roads!), sculpted 3-tone leafy broadleaf & pine groves (visible brown bark trunks + flared roots + crisp ground shadows), weathered warm limestone ruins, arched stone creek bridge seated into real earthen embankments, warm amber waystone lanterns, and a shallow winding stream.
>     2. **Zone B — Golden-Sand Seashore & Coastal Cove (`Y = -1.40 → +1.2 m`, South/East):** Seamless gentle terrain slope from grasslands → coastal dune grass → sunlit pale beach sand & wet dark shoreline sand → smooth coastal boulders & timber/stone jetty into crystal jade-turquoise 5-layer Red Giraffe ocean (wadeable, swimmable, footprint-filtered waves & planar reflections!).
>     3. **Zone C — Ascending Snowy Mt. Firmament Ridge (`Y = +3.5 → +13.5 m`, North/Northwest Peak):** Smooth vertical climate progression: frost-dusted foothill grass & alpine granite → ancient carved stone mountain stairs, crimson-accented dark-timber mountain gate & amber shrine lanterns → sunlit ivory snowdrifts with luminous glacier-blue shadows & snow-laden 3-tone pines → steaming glacial spring & arched alpine cliff bridge → sculpted 3-value granite summit cliffs & circular frost-stone **Astral Sundial Overlook** gazing down across snow peaks → emerald forest plains → turquoise sea, with a distant **Active Multiverse Incursion Rift** fracturing the far horizon!

## Test 02K implementation evidence · 17 December 2026

Landing transitions use slopes, stairs and dark rock courses. The brow is restricted to exposed drops at least 1.2 m deep. The upper courts use broken flags and radial seams. Masonry has pilasters, niches, trim and block shading. Basalt has tapered shelves, fissures, boulders and moss on upward faces. The facet audit reported 82,401 output triangles and 0 residual coplanar overlaps.

Placement accepted 15,248 of 24,051 cluster candidates and built 61 pines with flared trunks and three crown tones. Soil tests use a minimum upward normal of 0.85 and 12 surrounding probes at 0.405 m. Review tree shadow readability, path boundaries and the two-step value separation under changing light. The counts measure generation and geometry, without certifying each final pixel.

Test 02K awaits Kurt and Antigravity’s review. Test 03 remains on hold. [Review](Test02-Evidence/20261217-BlackShores-02K/Test02K-Review.md) · [Showcase](Test02-Evidence/20261217-BlackShores-02K/Test02K-World-Animation-Camera.mp4) · [Measurements](Test02-Evidence/20261217-BlackShores-02K/Verification.json)

### Original Test 02K requirements

> **Test 02K · 17 December 2026 · Permanent Red Giraffe Spatial Readability Laws + Readable 3-Tone Trees + Grounded Ecological Grass + Zero Flat-Soup Overlapping Disks + Hand-Crafted Masonry & Cliffs (`Coast.cs`, `Valley.cs`, `Surface.hlsl`)**
> Establish permanent spatial-readability laws (fixing Kurt’s 5 new Test 02J screenshots AND governing ALL future Dream Game maps so elevation, POV, scale, trees, grass, and walkable vs. blocked zones read instantaneously like Red Giraffe’s videos):
> - **Law 1 & 2 — Eliminate Flat-Soup Overlapping Disks & Stray `brow` Contour Scribbles (`Valley.cs:248-255`, `Coast.cs:43-50`, `Surface.hlsl`):** Never stack multiple near-identical dark-slate ellipses `0.11–0.25 m` apart or run `brow` cliff outlines along buried interior seams (which created bizarre flat floating contour scribbles in Kurt’s screenshots 2 & 3!). Enforce `>= 2` palette value steps between brighter/quieter walkable horizontal tops and darker/cooler vertical cliffs/walls. Every elevation change MUST read unambiguously as (a) a smooth continuous walkable slope, (b) explicit contrasting architectural stairs, or (c) a real `>= 1.2 m` sculpted vertical cliff/wall with a grounded cast shadow at its foot — zero ambiguous `0.15–0.45 m` flat curbs!
> - **Law 4 — Grounded Ecological Grass & Logical Elevation Transitions (`Valley.cs:145-175`):** Stop blind oval-radius scattering of `Blooms()` at one flat `p.y`! Ground EVERY grass/bloom cluster via `Site.Probe` onto genuine walkable earth/meadow (`normal.y >= 0.85`), strictly rejecting placement on stone paths, stairs, `RetainingWall` curbs, `Site.Wall` blockers, or within `0.35 m` of any cliff/ledge drop (no grass piercing stone retaining walls or hovering over cliff air!). Shape meadow transitions logically with clear earth/stone shoulders around paths, stairs, and tree trunks.
> - **Law 5 — Rebuild Trees into Visible Sculpted 3-Tone Landmarks (`Valley.cs:176-183`):** DELETE flat pitch-black-green cones sitting on identical pitch-black-green floor rugs (`0x133c3b` / `0x0c2326`)! Give EVERY tree: (a) a clearly visible grounded bark trunk & root flare (`~0.8–1.6 m` visible under the lowest bough), (b) sculpted asymmetric overhanging branch canopies shaded in **3 crisp Red Giraffe foliage tones** (sunlit coastal sage/jade crown `#4D9E86` → rich mid emerald `#1E6158` → deep shadow underside `#0C2326`/`#133C3B`), and (c) contrasting lighter ground underneath so every tree casts a crisp directional shadow anchoring 3D depth & player scale!
> - **Articulate Blank Retaining Walls & Bridge Flanks:** Replace 10-meter blank single-quad stair cheek walls (`Coast.cs:247-266`) and bare bridge aprons/piers with rhythmic stone pilasters/buttresses, subtle recessed arched bays, horizontal stringcourses, pier plinths, and coping trims (verified `0` coplanar overlaps via `FacetJoin`), paired with a distance-attenuated **Architectural Masonry shader mode (`mode = 11`)** adding subtle ashlar coursing, weathered block tonal variation, and base dampness.
> - **Enrich Flat Upper Plazas & Terraces (`Surface.hlsl` mode 6, `Valley.cs` `Plaza()`):** Replace the flat 2-swatch pale pancake on `Y >= 3.5` plateaus with 3–4 balanced weathered stone swatches, subtle carved flagstone/radial plaza seams, geological cracks, and mossy edge transitions near bloom beds and cliff lips.
> - **Sculpt Sea Stacks & Delete Painted-On Flat Green Cliff Moss & Whisker Grass (`Coast.cs:82-98`, `Surface.hlsl` mode 7):** Give sea stacks (`Crag`) real multi-faceted sunlit-vs-shaded 3D rock volume (no flat vertical grey rectangles with white snow hats, and no stray white outline wireframes around low tide rocks!); remove flat rectangular vertex-colored `Course(1)` green quads completely; add world-space layered basalt strata, vertical columnar cracks, and organic noise-eroded brow/ledge moss in `Surface.hlsl` mode 7; upgrade `fringe` to chunkier readable leafy overhang clusters (no thin 1-px floating whiskers!).
> - **Clean Conservatory Architecture:** Simplify over-dense thin glass ribs (`i % 6 == 0` purlins) and remove permanent `0.25` Bayer screen-door cutouts when `_OcclusionOpen == 0`.

## Measured Test 02J results | 17 December 2026

[Play Test 02J](Test02-Evidence/20261217-BlackShores-02J/Play-BlackShores-02J.cmd) · [Showcase](Test02-Evidence/20261217-BlackShores-02J/Test02J-Lighting-Cliffs-ZFix.mp4) · [Proof sheet](Test02-Evidence/20261217-BlackShores-02J/Lighting-Cliffs-ZFix-Proof.png) · [Fixed tour](Test02-Evidence/20261217-BlackShores-02J/Archipelago-Tour.mp4) · [Verification](Test02-Evidence/20261217-BlackShores-02J/Verification.json) · [Review](Test02-Evidence/20261217-BlackShores-02J/Test02J-Review.md)

Each stair side now has a continuous sloped parapet and coping. The portal uses common radial divisions, pillar collars follow the shaft profile, plaza inlays occupy separate bands and the threshold has a single top surface. The Free camera near plane moved from 0.055 to 0.25 m with a 240 m far plane.

FacetJoin subtracts shared positive-area coverage as the static batches are built. The check reported **0 residual coplanar overlaps** in 73,754 output triangles from 70,788 input triangles. The 29,705 cuts count operations. The plane tolerance is 0.000025 m. The audit covers the land, stonework, trim, lights and landstone batches. Separate cliff meshes, moving objects, foliage, shoreline rocks and water are outside that audit. A clean result cannot rule out every angle-dependent shimmer.

The cliff generator built 3,701 profile strips on drops of at least 1.8 m, with slate shoulders, basalt faces and indigo recesses. It varies the crest bevel, undercuts and shelves, with 452 hanging grass clusters and 1,563 tide rocks. The profile targets were 14.003–21.991° outward and 0.464–1.050 m of flare. The generator limits projection near lower walkable terraces. Individual facets vary.

Climb contact follows the rock profile at hip height and the camera tests against the new rock faces. All 67 gameplay checks passed, including four wall orientations, ledge grip, mantle, roll and swim exit. The showcase recorded 26 frames hanging, 158 wall climbing and 19 mantling, then finished grounded. Five lanes across 12 stair flights, 25 thresholds and six ramps had no missed probes.

The continuous Fixed High tour passed 54/54 route checks over 5,167 frames. It recorded zero sky-gap pixels, guard failures or seam movements and at most 0.500 px of camera residual.

Kurt and Antigravity still need to judge shaft contrast, water color, moving arch and stair edges, cliff depth in both cameras and hand contact during the climb. Test 03 remains on hold.

### Original Test 02J brief

> **Test 02J · 17 December 2026 · Eliminate All Coplanar Z-Fighting Overlaps & Sculpt Natural Battered Multi-Tier Red Giraffe Cliffs**
> - **ZERO Coplanar Z-Fighting (`Coast.cs`, `Valley.cs`, `Orbit.cs`):** Eliminate ALL overlapping coplanar triangles causing glitchy checkerboard flickering during motion (remove `tread + .004/.003/.009` overlapping stair cheek-wall/railing boxes in `Coast.cs` lines 157–161; separate all `Portal()` arch rings/trim/lights, `Threshold()` aprons, `Pillar()` rings, and `Plaza()` strips by clean non-overlapping geometry / `>= 0.03 m` clearance; raise Free Camera `nearClipPlane` from `0.055 m` → `0.25 m` for ~4.5× better depth-buffer precision!).
> - **Natural Sculpted Multi-Tier Red Giraffe Cliffs (Both Fixed & Free Camera — `Coast.cs`, `Valley.cs`, `Surface.hlsl`):** Replace flat 90° dark-black cardboard cylinder walls and ruler-straight uniform grey curb lids with **organic battered/sloped multi-tier 3D basalt rock formations (`~14–22°` natural outward slope toward the sea, wider base than crest)** featuring chunky angular boulder buttresses protruding `0.45–1.05 m`, varied sunlit weathered slate-steel rock shoulders vs. deep cool teal-indigo shaded undercuts (2–3 clean sculpted Red Giraffe toon rock tones like *Train Valley*!), organic undulating mossy/grassy brow patches breaking up the straight top rim, and clustered jagged coastal sea-rocks along the waterline — while keeping `LedgeHang` & `WallClimb` fully functional!
>
> **Historical Test 02G · 17 December 2026 · Enclosed Cliffside Tidepool & Waterfall + Flush Portal Stair Join + True Red Giraffe Water + Once-Per-Iteration Tour Cadence** · [black-shores-archipelago-study.md](remote-skills/dream-game-art-direction/references/black-shores-archipelago-study.md) §8
> Fix the two remaining map-readability bugs exposed in Test 02F screenshots and align water & capture cadence strictly to Red Giraffe & Kurt's workflow:
> - **Enclosed Cliffside Tidepool + Cascading Waterfall (`Valley.cs` `Landing()`/`Ocean()`):** Never let the elevated `Y = -0.065 m` tide basin bleed to a razor-thin edge directly above the `-1.40 m` ocean! Surround the elevated tidepool cleanly with a **360° raised basalt & carved stone retaining rim (`Y = +0.18..+0.40 m` berm)** separating it unmistakably from the lower sea, and sculpt a **stepped stone weir & cascading turquoise-white pixel waterfall** spilling down the `1.34 m` dark basalt cliff into a foaming sea-level plunge pool!
> - **Fix Disconnected/Sliced Portal West Staircase & Full Stair Join Audit (`Valley.cs` lines 212–221):** Eliminate the `63.4°` diagonal causeway overhang slicing across the top of `Steps(P(-13,-11), P(-10,-11,.6f), 6)` by seating a flush, continuous **stone landing apron at `Path(0)` (`Y = 0.60 m`)** (or aligning the stair run tangent to `Path'(0)`) with continuous cheek walls/balustrades and zero overhanging slab cuts. Audit all other `Steps()` joins across all 5 zones.
> - **True Red Giraffe `Water Tutorial.mp4` Water (`River.shader`):** Replace the `sin + sin` + `step(1.26, glint)` polka-dot oval water blobs with calm standing dual-sine waves, crisp 1-px depth-intersection shore & swimmer foam, dark upside-down planar reflections, and horizontally stretched (`Stretch X: ~2.8–3.5`) low-alpha slow-scrolling surface highlights.
> - **Once-Per-Iteration Tour Cadence:** Capture **ONE** clean continuous `Archipelago-Tour.mp4` + **ONE** compact new-mechanics reel per completed build iteration (zero per-second/live background recording and zero excessive redundant benchmark loops).
>
> **Historical Test 02F · 17 December 2026 · Organic Anti-Repetition Naturalism + Spatial Portal Arch Fix + Open Sandbox Exploration + Mandatory Per-Build Documentation Tour** · [black-shores-archipelago-study.md](remote-skills/dream-game-art-direction/references/black-shores-archipelago-study.md) §7
> Building on Test 02E’s unmistakable cliff readability and combat/ledge foundation, restore **natural, non-repetitive Red Giraffe handcrafted terrain**, resolve remaining spatial depth illusions, and unlock full sandbox traversal:
> - **Break Pattern Repetition & Stamped Textures (`Coast.cs`, `Valley.cs`, `Surface.hlsl`):** Replace `Coast.cs`'s uniform `0.42 m` picket-fence cliff ribs & periodic `1.19 m` bands with **irregular variable-width sculpted basalt facets, asymmetric strata, mossy brow overhangs, and cliff-base talus boulders**. Delete `Island()`'s repeating oval puddle blobs and replace the 4 identical pill-shaped stepped `Disk()` stamps (`Terraces()` line 298) with varied natural crags. Replace flat 3-band mode-6 terrain coloring with **broad, calm low-frequency world-space biome/strata patches** (damp coastal stone, weathered slate, dark mossy earth skirts underneath *Ashen Blooms*, warm carved alabaster upper plazas) that quantize cleanly in CIELAB.
> - **Eliminate Spatial Portal Ring Depth Illusion (`Valley.cs`, `Pigment.shader`):** Rebuild the Portal Ring as a **grounded, open-bottom monumental Archway (`~280°`)** seated into **two heavy stepped stone foundation piers** on a **2-step raised square/octagonal threshold dais** (removing the waist-height bottom hoop slicing across the lane and removing the matching concentric cyan floor ring directly mimicking its projection), casting a crisp directional shadow across straight approach flagstones. Switch Io's behind-solid occluded silhouette tint (`Pigment.shader` line 126) from cyan (`_Palette[15]`) to **contrasting warm crimson-rose with ivory rim** so Io behind cyan portals/structures is 100% unmistakable.
> - **Open Exploration Sandbox (Modular Future Bounds Kept):** Preserve `Site.Block` / zone-restriction logic behind a clean toggleable flag (`enforceStoryBounds = false`) for future story locks, while opening the **entire archipelago, mid-harbor rock stacks (`Site.Tread`), climbable cliffs, and full swimmable sea (`±78 m` soft current edge)** for unrestricted exploration and physics testing!
> - **Mandatory Per-Build Documentation Tour:** Every build from Test 02F onward MUST record a continuous **`Archipelago-Tour.mp4` (`1080p 60 fps`)** covering all zones and showcasing that build's changes alongside focused mechanics reels!
>
> **Historical Test 02E · 17 December 2026 · Unmistakable Elevation/Cliff Readability + Ledge-Hang Physics + Q Dash & 3-Hit Combo** · [black-shores-archipelago-study.md](remote-skills/dream-game-art-direction/references/black-shores-archipelago-study.md)  
> Building on Test 02D’s `~120 m × 100 m` **Obsidian Shoals / Astral Sanctuary** Black Shores-inspired archipelago, fix ALL elevation/cliff optical illusions so players instantly distinguish high ground, stairs, sheer cliff drops, and flat ground at a single glance (strictly inside Red Giraffe’s 3D pixel style):
> - **Distinct Cliff Walls vs. Walkable Tops:** NEVER paint vertical cliff faces the same color as the walkable top! Give every elevated plateau/cliff a crisp `0.18–0.22 m` chamfered bright top brow rim (opting into a subtle 1-px dark outer depth-break silhouette outline strictly along sheer drop-offs) over **2+ value steps darker striated obsidian basalt cliff walls (`#182038` / `#0A0F1F`)** with vertical rock ribs/strata ledges.
> - **Height-Tiered Value Contrast & Cliff-Base Mist:** Bright alabaster-silver high ground (`Y ≥ 3.5 m`) → cool weathered slate mid terraces (`Y 1.0–3.5 m`) → deep wet obsidian shore (`Y ≤ 0.2 m`) + subtle cool coastal sea-mist hugging the bottom `1.2 m` of vertical cliff faces (`Surface.hlsl` pre-quantization).
> - **Real Architectural 3D Staircases:** Solid vertical stepped cheek-walls dropping to lower ground, clearly darker vertical risers vs. brighter horizontal treads (remove noisy zebra-stripe lines!), and flanking top/bottom entry plinths.
> - **Seamless Terrain & Bridge Abutment Integration (ZERO Slapped-On Slabs!):** NEVER intersect bare rectangular `Steps()` boxes into round `Disk()` islands (eliminating floating box corners over air and buried glowing trim lines poking through rock!). Join adjacent headlands with **continuous sculpted organic basalt isthmuses / sloped land ramps**, anchor every water-spanning bridge with **flared stone bridgehead aprons, solid under-deck fascia + piers dropping into the seabed, cleanly terminated entry plinths, and shoulder boulders / scattered transition flagstones / *Ashen Blooms*** hugging every masonry-to-rock seam!
- **Real Open Cliff Ledges:** Remove invisible corridor stops at open cliff edges so Io physically catches into **`LedgeHang`**, climbs up, or pushes/leaps off into real **`FreeFall`** onto lower terraces!

## Construct a Wuthering-Waves-scale place in Red Giraffe 3D

Begin with vertical sightlines and fast traversal loops. Walk both directions in neutral geometry. Decide what a player can stand on, climb or cross, what obstructs sight, where planar water sits, how boundaries read visually and where a blocked player recovers. Place the active incursion landmark on the horizon before dressing props. Add local colour and quantization last. Require an unobstructed route at ground level even if an overhang fades.

Give every biome a clear silhouette identity, older inhabited masonry, modern defensive repairs and visible scars of the **already-active incursion**. Group repeating stones, grass, pine canopies and cliffs into broad quiet planes so Red Giraffe’s toon lighting + CIELAB quantization read cleanly at distance. Terrain and route dimensions come from gameplay and fast momentum traversal.

## Test 02 · Outskirts Crossing & Active Incursion Sightline

Use metres. East is `+X`, north is `+Z`, up is `+Y`. Horizontal coordinates use `(X,Z)`. Origin `(0,0,0)` is the centre of the west bridgehead at deck height. These exact trial dimensions give GPT-6.3 Astra a rock-solid shared fixture for Plans 03, 04 and 07 while staging the scene inside Dream Game’s already-incursed open world. Keep historical Godot `CanalLab` untouched.

| Element | Plan extent or anchor | Elevation and player contract |
| --- | --- | --- |
| Shaded ruin approach | `X −5` to `0`, `Z ±1.8`. Rehearsal starts at `(−2.4, 0)`. | `Y 0` on the final flat stretch. Partial dark stone arch/canopy frames the near left corner like *More Maps and Animations* while leaving a quiet strip behind Io. |
| Stabilizer beacon post | Base centred at `(−0.30, 1.52)`, `0.40 × 0.40 m` | Solid base follows visible edges on the north side, carrying a warm amber perimeter beacon above head clearance. Keep post and curb joined cleanly. |
| Elevated stone crossing | `X 0` to `6`, `Z ±1.50`. Both outside parapet bands `0.15 m` wide. | `Y 0` at centreline (`2.70 m` clear between raised stone parapets). Thick visible fascia, piers/supports and an open drop over water. |
| River / canal | Under the crossing, extending upstream and downstream | Trial waterline `Y −1.40`. At least `0.45 m` of side thickness visible. Separate query layers for foundation vs. water. Water is inaccessible in Test 02. |
| Three-step ascent | `X 6` to `7.20`, same width and parapet continuity | Three `0.15 m` rises at `X 6.20`, `6.60` and `7.00` (`0.40 m` pitch), reaching landing `Y +0.45`. |
| Overlook landing | `X 7.20` to `10.20`, `Z ±2.00` | Rehearsal stops at `(7.80, 0)` on `Y +0.45` and turns toward the beacon/horizon. Close temporary limits with believable masonry/cliff returns—never invisible open-air walls. |
| Foliage & active horizon | Staggered shadow-cooling golden grass/reed beds, dark pine silhouettes, and a distant **Active Incursion Rift** (fractured monolith / collided skyline seam beyond the valley). | Roots meet ground; no collision on grass tips or pine shadows. Keep the active incursion landmark clearly visible in the background depth layer without crowding Io’s feet or silhouette. |

Use visible returns at exposed corners and keep centreline and both shoulder paths (`Z ±0.90`) clean. Finish ground and edge collision before dressing banks. Test the cross-section with Plan 07.

## Opening Region Architecture (Wuthering Waves Scale · Test 03+ Expansion)

Radiate distinct vertical biomes outward from one fortified central stronghold hub (mirroring Huanglong / Jinzhou’s open-world structure), keeping the Test 02 crossing as the first outskirts entry landmark:

| Sub-region | Role & Wuthering-Waves-style pacing | Visual & traversal signature (Red Giraffe 3D) |
| --- | --- | --- |
| **Fortified Stronghold Hub (`Lantern Bastion`)** | Central safe zone, faction command, vendors, crafting, quest turn-ins and co-op/hub gateway under active perimeter alert. | Walled stepped masonry + modern defensive towers + warm amber beacons (`Map Showcase` + `Water Tutorial 12:06` masonry grammar). |
| **Fractured Outskirts (Act I)** | *In medias res* starting wilds surrounding Test 02’s crossing, leading downhill/uphill to the stronghold gates with outer stabilizer beacons and first skirmishes. | Rolling sunlit hills, golden shadow-cooling grass fields, stone ruins, pine framing and direct sightlines to the active Incursion Rift (`Riding Horse`, `More Maps`). |
| **Flooded Fracture Lowlands (Act II)** | Waterlogged basin where colliding-world masonry intersects submerged streets and docks. | Broad jade/teal 5-layer planar water, upside-down building reflections, 1-px shoreline foam and stepped docks (`Water Tutorial 12:06`). |
| **Siphon Gorge / Industrial Canyon (Act III)** | Deep vertical cliffs, bridges and mining/energy-siphon infrastructure. | Bold 2–3 tone canyon walls, arched viaduct bridges, diagonal low-res god rays and high-verticality traversal (`Train Valley`). |
| **Shadowed Pine Frontier & Rift Perimeter (Act IV–V)** | Dense high-contrast wilderness edging into collided sky/ground architecture and major regional boss arenas. | Deep pine-black canopy vignettes, pale hazy cliffs, active sky-rift lighting and clear multi-tier combat arenas (`More Maps`, `Volumetric Lighting 10:46`). |

Each sub-region includes stabilizer fast-travel beacons, elevated viewpoints, supply caches, world puzzles, gathering nodes and regional boss arenas. Validate each new biome with neutral-geometry collision checks, two camera sightlines and a Red Giraffe layer-stack capture before scaling.

## Historical Test 02 implementation evidence · 14 December 2026

Both support strategies cleared the centre and both shoulder lanes in both directions. This bounded crossing uses compressed parallax geometry beyond the spillway. It has no onward region or interaction. The active seam remains visible on the main route. The orbit can expose the stage edges.

[Test 02 review](Test02-Evidence/20261214-Crossing/Test02-Review.md) · Engineering accepted. Visual review moved to 02B.

## Test 02B implementation evidence · 14 December 2026

Wheat banks and firs frame the fixed crossing. The collapsed skyline and seam are depth-compressed geometry beyond the playable corridor. [Review evidence](Test02-Evidence/20261214-Crossing-02B/Test02B-Review.md). Pending Kurt and Antigravity.

## Test 02G implementation evidence | 17 December 2026

**17 December 2026 | Test 02G is ready for Kurt and Antigravity to review. Test 03 remains on hold.**

[Play](Test02-Evidence/20261217-BlackShores-02G/Play-BlackShores-02G.cmd) · [Review](Test02-Evidence/20261217-BlackShores-02G/Test02G-Review.md) · [Verification](Test02-Evidence/20261217-BlackShores-02G/Verification.json) · [Five-zone tour](Test02-Evidence/20261217-BlackShores-02G/Archipelago-Tour.mp4) · [Climb, breach and slam](Test02-Evidence/20261217-BlackShores-02G/Test02G-Fixes-And-Slam.mp4) · [Coast proof](Test02-Evidence/20261217-BlackShores-02G/Coast-And-Water-Proof.png) · [Motion proof](Test02-Evidence/20261217-BlackShores-02G/Climb-Breach-And-Slam-Proof.png)

The raised spring spills down a stepped weir to the ocean. The west bridge deck now starts along the stair axis at 0.60 m. Five-lane probes found no missing support and 0.0000 m maximum height discrepancy at recorded precision on 12 stair flights and 25 thresholds. Six curved ramps had continuous sampled support and a maximum adjacent rise of 0.1362 m.

A shared 112-segment outline drives the spring mesh and water lookup. The 0.767 m retaining course rises to +0.18 through +0.384 m except at the spillway. Three curtains carry water from −0.065 m to the −1.40 m sea. Separate reflection planes follow the two heights. Standing waves multiply, refraction scales with depth and two counter-scrolling fields stretch highlights 3.4× across the view. These are geometric and shader settings.

The continuous route reached all 54 stops. Inspect the cascade at 0:03.50, the west stair at 0:12.50 and the paired terrace flights at 0:32.25. The landing uses a tangent-aligned approach and joined cheek walls. Ramp heights include the raised rim and island overlaps. The probe audit samples tread centers and points 66 mm behind the thresholds.

Both 1080p60 videos use the 384 × 216 grid at 24 m and 5× point scaling. Across 6,317 frames, sky and guard failures were zero. Camera compensation peaked at 0.500 px per axis. All 32 palette swatches passed. One bordered 1080p pass on the RX 6600 measured 5,167 intervals after 180 warm-up frames. Median 1.0155 ms, p95 1.4821 ms, worst 6.5112 ms. No interval reached 16.7 ms.

Kurt and Antigravity still need to judge the partly occluded ascent, breach and slam feel, water readability, stair silhouettes and rail joins. Manual keyboard play, every off-route edge, other GPUs and fullscreen pacing remain unverified. Keep one continuous five-zone tour, one compact changes reel and one bordered timing pass per completed iteration. Preflight uses traces and selected stills. Preserve the existing takes.

## Test 02F implementation evidence | 17 December 2026

**17 December 2026 | Test 02F built and captured. Awaiting Kurt and Antigravity review. Test 03 remains on hold.**

[Review](Test02-Evidence/20261217-BlackShores-02F/Test02F-Review.md) · [Verification](Test02-Evidence/20261217-BlackShores-02F/Verification.json) · [Five-zone tour](Test02-Evidence/20261217-BlackShores-02F/Archipelago-Tour.mp4) · [Mechanics reel](Test02-Evidence/20261217-BlackShores-02F/Traversal-And-Physics.mp4)

Basalt sides use variable 0.65–1.85 m facets, offset strata, mossy brows and loose stone at the base. World-space patches break up the rock and soften the ground under Ashen Bloom. Irregular crags replace the oval stamps. The portal opens between two stepped piers on a two-step threshold with straight paving. The approach, terrace stairs, western crossing and outlying stacks are in the controller checks or tour.

The sandbox leaves Site.enforceStoryBounds false. Physical obstacles remain active. Sea stacks have supporting surfaces and the south outpost has a sloped bank. The ocean current ramps up from 75.9 m to ±78 m on each axis. The current function was checked at the edge. Continuous swimming around the entire perimeter and future story gates remain untested.

The 384 × 216 view at 24 m retains the 32-colour CIELAB palette. All 32 swatch tests passed and both Io masks measured 25 px. The glasshouse canopy uses the existing 4 × 4 Bayer fade. Solid occlusion uses rose with an ivory edge. Submersion uses a cool dithered outline. The tour recorded 535 canopy samples and 1180 reveal samples.

The continuous route includes 49 stops. The south bank was tested separately in both directions. The mechanics reel returns to the offshore stack from the sea.

Windows x64 Mono, Unity 6000.3.30f1 and URP 17.3.0. The build report shows 0 errors and 0 warnings. The player passed 52/52 checks and 49/49 route stops. Both 1080p60 takes together cover 6,494 frames, with zero gaps across 546,457,112 guarded pixels, no Incursion transform changes and at most 0.500 native px camera error per axis.

Across ten warmed 1080p runs, 5 of 46,440 frame intervals exceeded 16.7 ms. Bordered had two spikes (worst 37.882 ms) and fullscreen window had three (worst 41.327 ms). Four fell near the western stack swim. The cause and strict pacing target remain open.

Kurt and Antigravity still need to judge the arch depth, terrain repetition, ghost visibility and traversal feel. Automation covers scripted paths. Manual input feel, every off-route junction, other hardware, audio and IL2CPP remain unverified.

For every subsequent build, keep the continuous five-zone tour and the separate traversal reel with that build’s evidence. Use the D-backed launcher. The reviewed player stays separate from timestamped rebuilds.

## Test 02E implementation evidence | 17 December 2026

A 46-stop route links the wadeable pier, portal causeway, observatories, sanctuary, reef and western land bridges. Thresholds flare onto each bank, stepped cheeks enclose the treads and piers descend into the sea. An open west lip on the high plaza faces the lower shelf and catch stack.

[Review and limitations](Test02-Evidence/20261217-BlackShores-02E/Test02E-Review.md). Awaiting Kurt and Antigravity.

## Test 02D implementation evidence · 17 December 2026

Obsidian Shoals links the arrival pier and wadeable tide basin, curved portal causeway, three observatory terraces, Astral Sanctuary and the fractured reef. The western return path and southern headland form alternate routes. Outlying headlands extend the footprint to about 120 by 100 m including water gaps. The sea mesh extends to ±96 m on both axes. All 259,680,728 guarded tour samples were covered. [02D review](Test02-Evidence/20261217-BlackShores-02D/Test02D-Review.md). Hands-on sign-off remains open.

## Test 02C implementation evidence · 14 December 2026

The 26 m, 320 × 180 crossing uses a continuous riverbed, northern banks and two intersecting stone arches. The camera-following skyline was removed. The guarded surface check found zero uncovered pixels or terrain and Incursion transform changes over 360 frames and four boundary poses. The 02B compressed horizon is retired. The crossing remains the sole playable corridor. [Review and limits](Test02-Evidence/20261214-Crossing-02C/Test02C-Review.md) · [Metrics](Test02-Evidence/20261214-Crossing-02C/Verification.json). Sign-off remains with Kurt and Antigravity.
