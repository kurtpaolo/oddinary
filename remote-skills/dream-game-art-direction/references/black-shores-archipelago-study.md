# Black Shores Archipelago → Dream Game Open-World Study

**Research & Architectural Translation Reference · 17 December 2026**  
**Purpose:** Translate the iconic environmental identity, vertical coastal archipelago layout, melancholic high-tech-meets-nature mood, bioluminescent water, and architectural landmarks of *Wuthering Waves*’ **Black Shores** (Version 1.3: *Black Shores Archipelago* & *Tethys’ Deep*) into **Dream Game’s original, explorable Red Giraffe 3D pixel-art open-world sandbox** (**Obsidian Shoals / Astral Sanctuary**).

> **Original IP & Rendering Rule:** We NEVER copy *Wuthering Waves* logos, text, named characters, or exact copyrighted meshes. We distill **why** the Black Shores feels unforgettable — its spatial rhythm, color contrast, obsidian-basalt-meets-alabaster architecture, bleached flora, bioluminescent tideflats, glass summit conservatory, spatial portal rings, and cosmic error-seam menace — and express it **100% natively in Red Giraffe’s 3D pixel-art pipeline** (chunky 2–4 band toon forms, 32-color CIELAB quantization, selective dual-channel `R/G` outlines, 5-layer planar pixel water, stepped cloud shadows, and low-res volumetric god rays).

---

## 1. Thorough Research Breakdown: What Makes *Wuthering Waves*’ Black Shores Unforgettable

1. **Stark Atmospheric Duality (Sanctuary vs. Corrupted Anomaly):**
   - **Surface Archipelago:** A secluded, fog-wrapped coastal research sanctuary carved directly into dramatic **dark volcanic basalt / obsidian cliffs** jutting out of tempestuous dark seas. Sleek, curved **alabaster-white and pale-silver geometric walkways, observatories, and communication spires** sit directly atop raw sea-weathered dark rock.
   - **Subterranean / Anomaly Edge (*Tethys’ Deep* & *Error Cell*):** Where the clean sanctuary meets computational/dimensional instability, the palette fractures — calm oceanic blues, glowing cyan/mint data channels, and pristine white stone are pierced by **sudden crimson-amber dimensional fractures**, floating shattered geometry, and starlit planar reflections on surreal liquid mirrors.
2. **Signature Flora (*Blake Blooms* & Bioluminescent Shore):**
   - Rather than ordinary farm crops or green grass, the Black Shores’ energy field bleaches coastal foliage into **ethereal pale silver-white and soft ice-cyan swaying blooms & reeds** that glow softly against dark wet basalt and shift deep indigo-teal in cast shadows.
   - At the highest summit (**The Greenhouse**), living botanical specimens from other worlds bloom inside a white-ribbed glass conservatory — creating an emotional contrast of fragile preserved life amidst a fractured multiverse.
3. **Key Iconic Landmarks & Spatial Flow:**
   - **Landing Pier & Tide Flats (*Haven of Sprouts* feel):** Dramatic coastal arrival over dark basalt shores, glowing cyan tidepools, and stepping-stone causeways.
   - **Spatial Portal Arch / Stargate Ring:** Monumental geometric stone-and-alloy circular ring framing sightlines and bridging coastal islets across luminous water.
   - **Stepped White Cliffside Terraces (*Tethys Hub* / *Observatory* feel):** Multi-level curved alabaster plazas, grand stairways, inlaid glowing cyan floor channels, tall dish/beacon spires, and quiet automated caretaker monoliths.
   - **The Summit Glass Conservatory & Resonance Piano Pavilion (*Greenhouse* feel):** Perched at the **highest walkable peak**, a soaring ribbed alabaster-and-glass dome filled with rare glowing blooms and a solitary **Grand Resonance Piano / Modulation Altar** bathed in diagonal sunlit shafts.
   - **The Fractured Reef / Corrupted Error Seam (*Error Cell* + Dream Game’s Active Incursion):** On the north-west outer horizon/overlook, colossal tilted obsidian-and-alabaster spires physically rooted in the dark ocean and cliffs split open with **crimson-gold dimensional seam energy**, grounding Dream Game’s **already-active multiverse incursion** physically in 3D world space!
4. **Why This Biome Is Pure Gold for Our Hornet-Proportioned Sample Character:**
   - Against cool dark obsidian basalt (`#101529`–`#252F4A`), sleek alabaster stone (`#D8E4EE`–`#F2F7FA`), glowing coastal cyan (`#2AA8B8`–`#A6F4FF`), and bleached silver-white blooms, a character with a **tall upright ivory twin-horned mask** (edged with a crisp 1-px dark `#101529` outer silhouette border) and a **vivid crimson 8-lobe fluted bell-cloak (`#DF3648` / `#9A2137`)** has **unbeatable 10/10 focal contrast** in every single zone — standing still or dashing at 10 m/s!

---

## 2. Custom 32-Color Black Shores Red Giraffe CIELAB Palette

All 32 swatches are authored intentionally for the CIELAB perceptual quantizer (`Lens.ramp`) — balancing deep midnight-obsidian shadows, cool alabaster architecture, bioluminescent turquoise/cyan sea, bleached coastal blooms, warm sunlit volumetric highlights, crimson-amber Incursion fractures, and Hornet’s vibrant crimson bell-cloak:

| Ramp Group | Hex Swatches (Dark → Light) | Visual Role |
| --- | --- | --- |
| **1. Obsidian & Deep Shadows (5)** | `#0A0F1F`, `#101529`, `#182038`, `#26314F`, `#3B486B` | Cast shadows, volcanic basalt cliffs, black sand shore, character legs, dark outer silhouette ink |
| **2. Alabaster & Observatory Stone (5)** | `#546582`, `#788DA8`, `#A3B8CC`, `#D0E0EC`, `#EEF5FA` | Sleek white-silver walkways, terraces, observatory walls, Greenhouse ribs, stairs |
| **3. Bioluminescent Sea & Shallows (6)** | `#0B2233`, `#103A4D`, `#175E70`, `#238A9B`, `#4AC6D4`, `#A8F6FF` | Deep ocean, coastal shallows, planar reflections, glowing data inlays, 1-px shore foam, portal ring core |
| **4. Coastal Pines & Conservatory Foliage (4)** | `#0C2326`, `#133C3B`, `#1E6158`, `#4D9E86` | Dark foreground cypress/pines, shadowed coastal moss, Greenhouse living foliage |
| **5. Bleached Blooms & Warm Sunlit Accents (5)** | `#6E637F`, `#9E95AB`, `#DDD8E6`, `#FFDF9E`, `#FFF6DF` | Shadowed & sunlit *Ashen Blooms*, ivory character mask, warm sunlit volumetric shafts, conservatory piano glow |
| **6. Crimson Cloak & Incursion Seam (5)** | `#48182C`, `#8F1D35`, `#DF3648`, `#F06A3E`, `#FFB54C` | Hornet’s 8-lobe fluted crimson bell-cloak (`#DF3648` / `#8F1D35` / `#48182C`) + corrupted reef Incursion fractures & warm beacons |
| **7. Metallic Trim & Silver Needle (2)** | `#707A8C`, `#C2CDD8` | Silver needle/rapier blade, observatory trim, portal ring metalwork |

*Total = `5 + 5 + 6 + 4 + 5 + 5 + 2 = 32` exact swatches (validate all 32 patches within 1 byte/channel).*

---

## 3. Explorable Open-World Map Blueprint (`~120 m × 100 m` Free-Roam Archipelago)

Origin `(0, 0, 0)` sits at the central **Portal Causeway**. East is `+X`, North is `+Z`, Up is `+Y`. **NO cramped corridor walls** — the player can roam freely across the entire interconnected multi-tier archipelago (with natural basalt cliff drops, waist-high alabaster balustrades with wide open walkways, stepped terraces, jumpable stone ledges, and shallow wadeable tideflats!).

| Zone | World Footprint `(X, Z)` | Elevation `Y` | Explorable Features & Red Giraffe Landmarks |
| --- | --- | --- | --- |
| **1. Basalt Landing & Bioluminescent Tide Flats** *(Spawn `(−24, −22)`)* | `X −42..−8`, `Z −36..−6` | `Y 0.0` (beach/pier) & `Y −0.25` (wadeable glowing shallows) | Broad dark volcanic basalt shoreline, weathered alabaster arrival pier, shallow glowing cyan tidepools with stepping stones, sweeping fields of bleached white/cyan *Ashen Blooms* parting in the character’s wake, dark foreground coastal pines. |
| **2. Portal Causeway & Coastal Channel** | `X −10..+12`, `Z −12..+8` | `Y 0.6 → 1.8 m` (wide `6 m` curved alabaster bridge + side stairs) | Sweeping stepped causeway spanning a luminous turquoise sea channel (`Y −1.40 m` planar-reflected water, 1-px cyan-white shore foam, upside-down reflections), framed by a **monumental 9 m-tall Spatial Portal Arch Ring** with rotating inlaid cyan rings and diagonal volumetric god rays. |
| **3. Tethys-Style Observatory Plaza & Terraces** | `X +8..+44`, `Z −24..+18` | `Y 1.8 → 3.6 → 5.0 m` (3 broad terraced circular plazas) | Wide walkable multi-level white-and-basalt plazas linked by sweeping `4 m`-wide staircases and low jumpable ledges, recessed glowing cyan data channels in the paving, tall dish/beacon telemetry spire, quiet hovering caretaker plinths, and open cliff overlooks above the sea. |
| **4. Summit Glass Conservatory & Resonance Pavilion** *(Highest Peak)* | `X +18..+46`, `Z +18..+42` | `Y 5.5 → 6.8 m` | Perched atop the northern-east cliff peak! White-ribbed arched glass conservatory frame with a **covered portico & canopy** (specifically staging our **smooth Bayer-dithered local canopy cutout + smooth occluded-character silhouette**!), lush luminous multi-world flower beds, and a central **Grand Resonance Piano / Modulation Altar** surrounded by drifting 1-px light motes. |
| **5. Fractured Seam & Corrupted Reef Overlook** *(Incursion Horizon)* | `X −42..+12`, `Z +14..+46` | `Y 1.8 → 4.2 m` walkway overlooking sea reef | Walkable cliffside observation deck on the north-west headland looking directly onto **colossal 100% stationary 3D tilted obsidian-and-alabaster spires** split open with **crimson-gold dimensional seam fractures**, rooted physically into the ocean floor and casting real shadows + planar reflections across the northern sea! |
| **6. Seamless Real 3D Ocean & Outer Sea Stacks** | `X −95..+95`, `Z −85..+95` | `Y −1.40 m` sea + outer basalt stacks (`Y 0..22 m`) | 100% stationary real 3D sea surface, jagged basalt reefs, outer islet silhouettes, and dark sea-pine clusters extending far past every walkable edge so **zero sky void and zero moving parallax cards** ever appear anywhere on the island. |

---

## 4. Smooth Dual-Layer Occlusion System (Ban Hard-Popping Roofs Forever!)

Never snap roofs or walls to `ShadowCastingMode.ShadowsOnly`! Whenever the player walks under the Summit Conservatory roof, under the Portal Arch, behind observatory walls, or behind tall coastal pines:

1. **Always-Solid Architecture + Smooth Occluded-Character Silhouette Pass (`ZTest Greater`):**
   - Walls, cliffs, arches, pillars, and trees stay **100% solid and visible at all times**.
   - Render a lightweight secondary character pass on the **same low-res Scene Camera grid** with `ZTest Greater`, `ZWrite Off`, outputting a clean, pixel-snapped **see-through character silhouette** (subtle luminous cyan-ivory fill + crisp rim `#A8F6FF` / `#EEF5FA` at `~55%` blend) whenever any part of Io is occluded by world geometry.
   - Smoothly ease silhouette opacity (`0 → 1` over `~0.20 s`, `1 → 0` over `~0.24 s`) with zero 1-frame flicker!
2. **Smooth Bayer 4×4 Pixel-Dithered Local Canopy Cutout (`~0.28 s` Ease):**
   - For designated overhead roofs/canopies directly blocking the top-down view (e.g., Summit Conservatory roof canopy, covered pier awning), pass Io’s screen-space UV + a smoothly damped `_OcclusionOpen` (`0..1` over `0.28 s` via `MoveTowards`/exponential ease) to the roof shader.
   - Inside a localized radius around Io (`~2.8–3.4 m` projected screen radius), smoothly dissolve pixels using a **pixel-grid-locked Bayer 4×4 ordered dither threshold** (`clip(dither - mask)`) — keeping the roof’s outer eaves, ribs, columns, and **cast shadows (`ShadowCaster` untouched!)** completely intact while smoothly revealing Io underneath in tactile retro pixel style!

---

## 5. Locked Flagship Red Giraffe Graphics & Clean Player Controls

- **ZERO debug number keys (`1–9`, `0`, `V`, `C`, `B`, `T`) in gameplay!** Every Red Giraffe rendering technique we studied is **permanently ON at full flagship quality**:
  1. **`384×216` (`5×` exact integer scale @ 1080p) at `24 m` orthographic width** (`~26` native px tall character / `220+` character pixels — crisp chunky Red Giraffe pixel art with 2× higher character detail + sweeping Black Shores archipelago vistas!).
  2. **Smooth World-Origin Pixel-Snapped Camera** (`<= 0.50 px` compensation, overscanned `(N+2)×(H+2)` guard texels, clean `MAIN CAMERA` presentation pass).
  3. **32-Color Black Shores CIELAB Quantization** (deep obsidian/indigo shadows, alabaster masonry, luminous bioluminescent cyan sea, crimson cloak pop).
  4. **Selective Dual-Channel `R/G` 4-Neighbor Cardinal Outlines:** Subtle architectural depth edges + bright 1-px convex alabaster bevel highlights + **crisp `0.72` 1-px `#101529` outer silhouette border on the character** (internal character faces clean; sea, foliage, terrain, shadows outline-free).
  5. **5-Layer Planar Pixel Water (Pre-Quantization):** Standing dual-sine waves, shallow-to-deep turquoise absorption, depth-weighted refraction, 1-px glowing cyan-white shore foam, broad calm horizontal sunlit bands, real cast shadows on water, and lightweight low-res planar reflections!
  6. **World-Space Stepped Cloud Shadows (`ApplySteppedBanding`, Pre-Quantization) + Broad Diagonal Volumetric God Rays (`God Rays Apply After Outlines`).**
  7. **Living Archipelago Micro-Detail:** Swaying *Ashen Blooms* parting in Io’s wake, pooled 1-px step dust on stone + glowing cyan splash droplets in shallow tidepools, drifting 1-px bioluminescent shore motes around the Portal Arch & Conservatory Piano, and 24-bone spring cloak physics on our true-Hornet-proportioned character!
- **Clean Player Controls Only (Updated 17 Dec 2026 — Test 02G):**
  - `WASD` — Move freely across land, swim in deep water, shimmy along ledges, or climb on vertical cliffs (**wall-relative:** pushing **toward the direction you are facing into the cliff** climbs UP and mantles smoothly; pushing away climbs DOWN; pressing sideways traverses along the cliff—zero key reversal!)
  - `Shift` — Sprint / Fast Swim
  - `Space` — Jump → **Double Jump** (`360°` tucked **Front Flip** in free space; if hugging a vertical cliff, latches into **`WallClimb`** or catches the rim into **`LedgeHang`**!). In `Swimming`: real buoyant **Water-Breach Jump** clearing the water surface cleanly (can chain into Double Jump or WallClimb!). In `LedgeHang`/`WallClimb`: inward or neutral `Space` mantles up; outward + `Space` kicks off.
  - **`Q` — Extended Astral Thread Dash (`~4.4 m`, `0.50 s` exact cooldown; ground + 1 mid-air dash, or kick-off from ledge/wall) with 6 fading previous-frame ghost afterimages!**
  - **`Left-Click` (`J` fallback) — 3-Hit Silksong Needle & Astral-Silk Combo on ground (`Q` → `LMB` Dash-Strike), and Jump / Double-Jump + `LMB` = Silksong Vertical Needle Ground-Slam Pierce with an expanding unnatural winding wind-ring shockwave!**
  - `R` — Return to Basalt Landing Pier
  - `F1` — Toggle minimalist Controls HUD
  - `Esc` — Exit
  *(All automated benchmark/collision/verification tests are driven purely by CLI arguments — never polluting player hotkeys!)*

---

## 6. Unmistakable Elevation & Cliff Readability Law (Test 02E — Zero Optical Illusions!)

In an orthographic `40°`-pitch camera (zero perspective foreshortening), using the same color for flat ground tops and vertical cliff walls creates Escher-like optical illusions where players cannot tell high ground from a drop-off. Enforce ALL FOUR visual separation laws strictly inside Red Giraffe’s 32-color Black Shores style:

1. **Never Use the Same Color for Walkable Tops & Vertical Cliff Walls (`Disk()` / `Island()`):**
   - **Walkable Top Brow Rim:** Ring every elevated cliff/terrace edge with a crisp `0.18–0.22 m` chamfered **top lip / stone brow** (`#A3B8CC` / `#788DA8` lit, `#546582` shaded) that opts into a **subtle 1-px dark outer depth-break silhouette outline** strictly along sheer drop-offs — cleanly slicing foreground high ground away from lower terraces/sea behind it!
   - **Vertical Cliff Face:** Drop walls MUST be **2+ value steps darker** than their walkable top (`#182038` lit / `#0A0F1F` shaded volcanic obsidian basalt) sculpted with **vertical faceted basalt column ribs and horizontal rock strata ledges** so every drop-off unmistakably reads as a sheer vertical cliff face!
2. **Height-Tiered Value Stratification & Cliff-Base Sea Mist (`Surface.hlsl` pre-quantization):**
   - **High Ground (`Y ≥ 3.5 m`, Observatory Plazas & Summit Sanctuary):** Clean luminous **alabaster-ivory & silver-stone** (`#D0E0EC` / `#EEF5FA`) contrasting sharply against dark obsidian cliff underbellies.
   - **Mid Terraces (`Y 1.0–3.5 m`):** Weathered **cool slate-steel** (`#546582` / `#788DA8`) clearly distinguished from bright upper plazas and dark lower basalt shores.
   - **Low Shore & Cliff Bases (`Y < 0.8 m`):** Deep wet **obsidian basalt (`#182038` / `#26314F`)** + subtle **cool coastal depth-mist** hugging the lower `1.2 m` of sheer cliff walls above sea level (`Y −1.4 → −0.2 m`) so vertical cliff height pops instantly!
3. **Real Architectural 3D Staircases (Zero "Flat Zebra Crosswalk" Ramps!):**
   - Give EVERY `Steps()` run **solid vertical stepped stone cheek-walls / side stringers** dropping visibly to the lower terrain, **clearly darker vertical risers (`#26314F` / `#3B486B`) vs. brighter flat horizontal treads (`#D0E0EC` / `#A3B8CC`)** (NO thin noisy alternating stripes!), and **flanking entry plinths/lantern posts at both top and bottom** so UP vs. DOWN reads in 0.1 seconds!
4. **Seamless Terrain, Bridge Abutments & Organic Transitions (ZERO Slapped-On Slabs or Buried Clipping Lines!):**
   - **NEVER** jam a rectangular `Steps()` block straight through two round `Disk()` islands (which leaves floating box corners over air and buried glowing trim lines poking out through adjacent rock!).
   - **Natural Headland Links:** Where two coastal rock outcrops sit near each other, join them with a **continuous sculpted basalt isthmus / smoothly sloped organic land ramp** sharing the same cliff brow rim and striated dark cliff wall, dressed with scattered flagstones and *Ashen Bloom* edges bleeding smoothly across the join (`Map Showcase.mp4` grammar).
   - **Anchored Bridges & Causeways:** Every bridge spanning water or a gorge MUST have: (a) **flared stone bridgehead aprons** seated flush atop both landing banks with **transition flagstones, shoulder boulders, and coastal blooms** hugging the masonry-to-rock seam; (b) **solid arch/beam under-deck fascia + thick stone piers** dropping visibly all the way into the seabed/water (zero paper-thin floating corners!); and (c) **terminated balustrades/entry plinths** stopping cleanly *at* the bridgehead so zero trim/glow strips ever clip inside terrain rock!
   - **Grounded Staircases:** Anchor every staircase between flush top/bottom stone landings with solid vertical retaining cheek-walls embedded cleanly into the cliff — zero overhanging corners and zero Z-fighting trim lines.

---

## 7. Organic Anti-Repetition Look, Spatial Portal Clarity, Open Sandbox & Mandatory Build Tour (Test 02F)

Test 02E proved unmistakable cliff/elevation readability (`25 px` Io, 0 sky gaps, real ledge-hang/mantle/roll & 3-hit combo), while hands-on inspection surfaced **two visual issues** and **five flagship sandbox/physics upgrades** locked for **Test 02F**:

1. **Break Repetitive Stamped Patterns & Restore Organic Red Giraffe Naturalism (`Coast.cs`, `Valley.cs`, `Surface.hlsl`):**
   - **Eliminate "Corrugated Barcode" Cliff Walls (`Coast.cs` lines 14–46):** Stop slicing every cliff into uniform `0.42 m` repeating ribs and uniform `1.19 m` horizontal stripes! Build **irregular, organic variable-width rock facets & chunky boulder buttresses** (`0.65–1.85 m` randomized widths, varied bevel angles, asymmetric strata steps, occasional mossy cliff-brow overhangs, and grounded talus boulders nestled at cliff bases) while preserving 02E's strong 2+ value-step dark basalt contrast!
   - **Eliminate Cookie-Cutter Oval Slabs & Stamped Puddle Blobs (`Valley.cs` lines 77–84 & 298):** Remove the tiny identical oval blobs scattered over `Island()` and replace the 4 identical pill-shaped stepped `Disk()` stamps (`Terraces()` line 298) with **asymmetric, naturally sculpted coastal crags and varied multi-point headland contours**.
   - **Broad Organic Biome & Ground Variation (`Surface.hlsl` lines 63–68):** Stop painting all terrain across the entire island with 3 flat uniform height bands! Blend **broad, calm low-frequency world-space strata patches** (damp dark coastal basalt near tide, weathered cool slate, mossy sage-teal earth skirts underneath *Ashen Bloom* meadows so white flowers grow out of natural dark foliage beds rather than looking like static noise on grey concrete, and sunlit warm-ivory carved stone on upper sanctuaries). Keep patches **broad and quiet** so CIELAB quantization produces rich painterly Red Giraffe clusters—never noisy speckles!
2. **Fix Spatial Portal Ring Escher Illusion & Occluded Silhouette Contrast (`Valley.cs` lines 228–249, `Pigment.shader` line 126):**
   - **Eliminate Floating Hoop Ambiguity:** Rebuild the Portal Ring as a **grounded, open-bottom monumental Archway (`~280°` arch)** seated solidly into **two massive stepped stone foundation piers** atop a **2-step raised square/octagonal threshold dais** (distinct from the circular plaza below), oriented cleanly perpendicular to the causeway with an unmistakable **long directional cast shadow** across the dais. Remove the bottom arc cutting at waist height across the path and remove the competing concentric cyan floor ring directly mirroring the arch's projected ellipse—replace with straight directional paving tiles guiding the eye cleanly *through* the gate!
   - **Fix Occluded Silhouette Camouflage (`Pigment.shader` line 126):** Stop tinting Io's behind-solid occluded silhouette with `_Palette[15]` cyan (which merges into cyan portals, beacons, and water!). Use a **contrasting warm crimson-rose fill (`#8F1D35` / `#DF3648`) with crisp warm-ivory `#FFF6DF` 1-px rim** so Io behind ANY cyan portal, glass dome, or stone pillar reads instantly as *"behind that object"*.
   - **Map Consistency Cleanup:** Audit stair mouths, balustrades, plaza joins, and protruding trims so visual geometry matches walkable/climbable physics cleanly across all 5 zones.
3. **Open Exploration Sandbox (Modular Future Boundary Logic Preserved):**
   - Keep `Site.Block` / zone-restriction logic cleanly encapsulated behind a toggleable flag (e.g. `enforceStoryBounds = false`) for future story/quest gates, **but open the entire archipelago + mid-harbor rock stacks + surrounding sea (`±78 m` soft current boundary)** so players can freely roam, climb any cliff/stack, jump off any height, and swim everywhere!
4. **Once-Per-Iteration Documentation Tour Rule (Clarified by Kurt, 17 Dec 2026):**
   - Record **ONE clean continuous tour (`Archipelago-Tour.mp4`, 1080p 60 fps)** at the end of each authorized build iteration (e.g., once for Test 02G, once for Test 03) plus ONE compact mechanics clip covering that build's new features — **NEVER live/per-second background recording during play or excessive redundant multi-pass benchmark captures**!

---

## 8. Intuitive Wall-Climb Controls, Basin/Stair Map Clarity, True Red Giraffe Water & Silksong Needle Ground-Slam (Test 02G)

Kurt’s hands-on Test 02F screenshots confirmed major gains in organic rock/foliage naturalism, the grounded Portal Arch, open exploration, and 6-pose ghost dash, while surfacing **five surgical fixes + one new combat move** locked for **Test 02G**:

1. **Intuitive Wall-Relative Wall-Climb Controls (`Crossing.cs` line 66, `Tides.cs`):**
   - **Exact bug eliminated:** `Crossing.cs` line 66 overrode `WASD` while `w.OnWall` to remap `W`/`S` directly onto `-ledgeNormal`, forcing players approaching a north-facing cliff while holding `S` to suddenly reverse their finger to `W` to climb up!
   - **Required law:** Delete the `if (w.OnWall)` keyboard remapping in `Crossing.cs` so camera-aligned world `WASD` feeds directly into `Tides.cs`'s wall-relative projection (`up = -dot(input, ledgeNormal)`, `side = dot(input, tangent)`). Pushing **in the exact direction you are facing into the cliff** ALWAYS climbs UP and mantles smoothly over the top; pushing away climbs DOWN; pressing sideways traverses along the cliff! Make `LedgeHang` descend wall-relative (`Shift` + push outward) rather than hardcoded `S`.
2. **Eliminate Phantom Hovering Tidepool Above the Sea (`Valley.cs` `Landing()` / `Ocean()`, `Tides.cs`):**
   - **Exact bug eliminated (Screenshot 2):** The elevated `Tide basin` (`Y = -0.065 m`) bled right up to a razor-thin grey edge directly above the `-1.40 m` sea with the exact same water look, making it impossible to tell it was a perched pond `1.34 m` above the ocean!
   - **Required fix:** Enclose the elevated tidepool cleanly inside an **unmistakable 360° raised carved basalt & stone retaining rim (`Y = +0.18..+0.40 m` berm)** clearly separating the spring-fed cliffside basin from the deep lower ocean outside, AND sculpt a **visible stepped stone weir + cascading turquoise-white pixel waterfall** spilling down the `1.34 m` dark basalt cliff wall into a foaming plunge pool at sea level (`Y = -1.40 m`)!
3. **Fix Disconnected / Sliced Portal West Staircase & Audit All Stair Joins (`Valley.cs` line 212–221):**
   - **Exact bug eliminated (Screenshot 3):** `Steps(P(-13,-11), P(-10,-11,.6f), 6)` ran due East (`90°`) straight into `Path(0)` whose tangent points NNE (`26.6°`), swinging the causeway deck corner `63.4°` diagonally across the upper treads as an overhanging slab cutting the staircase & balustrades in half!
   - **Required fix:** Insert a flush, continuous **stone landing apron at `Path(0)` (`Y = 0.60 m`)** (or align the staircase tangent with the causeway approach) with cleanly joined continuous cheek walls/balustrades and ZERO overhanging deck slabs slicing across treads. Audit every other `Steps()` join across all 5 zones to guarantee flush top/bottom landings!
4. **True Red Giraffe 5-Layer Pixel Water + Real World-Space Swim Ripples + Buoyant Water-Breach Jump (`River.shader`, `Silk.cs`, `Tides.cs`):**
   - **Fix Weak Swim Jump (`Tides.cs` line 125):** `vertical = 2.6f` from `waterY - 0.85 m` only rose `0.19 m` (never even clearing the water!). Upgrade Swimming Jump (`Space`) to a crisp **buoyant Water-Breach Jump (`vertical = +5.2 m/s`, launching from `Max(pos.y, top - 0.55f)` with `~0.75 m` clear height above the surface, upward splash burst, brief `0.15 s` re-entry grace, and `airJumpsRemaining = 1` ready to chain into Double-Jump Front Flip or Wall-Climb!)**.
   - **Delete Rigid 2-Line V-Sticks Glued to Io (`Silk.cs` lines 153–160, Screenshot 4):** Delete the rigid geometric V-bars pinned to `w.pos`! Replace with **true world-space spawned expanding/breaking pixel water ripple rings & sparse 1-px foam flecks** dropped along Io's swim path that **stay anchored in world space** behind Io as they expand and dissolve!
   - **Fix Water Shader to Match Red Giraffe’s `Water Tutorial.mp4` (`River.shader` lines 38–55):** Delete the `sin + sin` + `step(1.26, glint)` formula creating artificial round cyan oval polka-dot pancakes across the ocean! Follow `red-giraffe-3d-pipeline-study.md` §3D strictly: calm standing dual-sine wave swell, shallow-to-deep turquoise absorption, depth-weighted refraction, **crisp 1-px depth-intersection shore & swimmer body foam**, dark upside-down planar reflections, and **horizontally stretched (`Stretch X: ~2.8–3.5, Y: 1.0`) low-alpha slow-scrolling surface highlight streaks** (zero oval polka-dots!).
5. **Jump + Click & Double-Jump + Click = Silksong Needle Ground-Slam + Unnatural Winding Wind-Ring Impact (`Walker.cs`, `Io.cs`, `Gesture.cs`, `Silk.cs`):**
   - Replace the hovering airborne spin (`attack == 5`) with a **Silksong Vertical Needle Plunge / Ground-Slam** triggered by **`Left-Click` (`J`) after either Jump OR Double-Jump (including mid-Front-Flip!)**:
     * `~0.08 s` coiled mid-air needle-invert anticipation (silver needle aimed straight point-down, crimson cloak whipped upward like an inverted bell) → blistering **`-20 m/s` vertical plunge dive** with vertical wind streaks → dramatic **needle-planted crouched ground pierce (`~0.30 s` impact hold + recovery)**!
     * **Impact VFX (`Silk.cs`, native `384×216` pixel grid):** Emit an **expanding, asymmetrically warped unnatural circular wind ring** (`r(θ) = R(t) * (1 + 0.16*sin(3θ + ωt) + 0.11*cos(5θ - 1.7ωt) + 0.07*sin(8θ))`) plus **2–3 wispy spiraling wind arcs winding outward from the exact needle impact center**, expanding from `0.25 m → ~3.2 m` and **slowly thinning/fading out over `~0.55–0.65 s`** in cool wind-ivory & pale cyan (`#EEF5FA` / `#A8F6FF` / `#D0E0EC`).
     * Slamming into deep water carries the `-20 m/s` velocity straight into `Plunge()` for an extra-deep underwater dive & massive splash crown!

---

## 9. Top-Right Settings Menu, `Low`/`Medium`/`High` Graphics Presets & Toggleable Wuthering Waves / Roblox Free Camera (Test 02H)

Building on Test 02G (`67/67` checks, `0.0000 m` stair height error, `1.0155 ms` median / `6.5112 ms` worst bordered), Test 02H adds native-resolution Settings/Pause UI and live toggleable **Fixed vs. Free 360° Right-Click Orbit Camera**:

1. **Top-Right Menu Button + Native-Resolution Pause & Settings UI (ZERO World Pixelation on UI!):**
   - Always-visible sleek top-right **Menu / Settings** button (consuming clicks so it never triggers an attack!) + **`Esc`** opens/closes the Pause Menu (**`Resume`** | **`Settings`** | **`Exit`**).
   - Gameplay pauses cleanly while open, with live world preview behind the translucent Black Shores-styled obsidian/ivory/cyan panel. Persist settings cleanly on `D:` / local prefs.
2. **Settings Tabs — All Live-Interactive & Toggleable:**
   - **`Video`:**
     * **Graphics Level (`Low` | `Medium` | `High`, default `High`):**
       - **`High` (Flagship Red Giraffe):** `384×216` (`5×` @ 1080p), 32-color CIELAB quantization, selective `R/G` outlines, full 5-layer water + dual planar reflections (`mirror` + `basinMirror`), stepped cloud shadows, diagonal volumetric god rays, full occlusion & motes.
       - **`Medium` (Balanced Red Giraffe):** `384×216` (`5×` @ 1080p), 32-color CIELAB quantization, selective outlines, stepped cloud shadows & shoreline-foam water with **planar reflection cameras OFF (`_Reflect = 0`) and volumetric god rays OFF (`_Rays = 0`)**.
       - **`Low` (Performance Red Giraffe):** Crisp **`320×180` (`6×` exact integer scale @ 1080p — zero mixels!)**, CIELAB quantization + crisp actor outline, planar reflections OFF, god rays OFF, cloud shadows OFF, simplified water & reduced ambient motes.
     * **Fixed Camera Angle (`ON` | `OFF`, default `ON`):**
       - **`ON`:** Current locked `30° yaw / 40° pitch` elevated orthographic pixel-snapped camera (`<= 0.50 px` residual, 100% preserved!).
       - **`OFF`:** True Roblox / Wuthering Waves-style **Right-Click-Hold Free 3D Perspective Orbit Camera**!
     * **Rotation Smoothing (`Off` | `Subtle`, default `Subtle`):** Red Giraffe's motion-gated anti-crawl mitigation active *only* while spinning in Free Camera, snapping immediately back to razor-crisp pixels when still.
     * **Display Mode (`Bordered 1080p` | `Fullscreen`)** & **Frame Cap (`60` | `120` | `Uncapped`)**.
   - **`Audio`:** Master Volume (`0–100%`, wired to `AudioListener.volume`), SFX Volume, Music/Ambience Volume, and Mute All toggle (persisted & live-ready for future audio integration).
   - **`Controls`:** Interactive key rebinding for Move (`W`/`A`/`S`/`D`), Sprint (`Shift`), Jump (`Space`), Dash (`Q`), Attack/Slam (`LMB`/`J`), Return to Pier (`R`), Controls HUD (`F1`) with conflict handling + **`Reset Defaults`**, plus Free-Camera **Mouse Sensitivity** slider (`0.2×–3.0×`) and **Invert Y-Axis** toggle.
3. **True Roblox / Wuthering Waves Right-Click Free 3D Orbit Camera (`Fixed Camera Angle = OFF`) + 4 Anti-Glitch Stabilizers:**
   - Cursor stays visible for normal UI interaction; **holding Right-Click (`Mouse1`)** temporarily locks/hides cursor (infinite 360° spin without hitting monitor edges, restoring cursor on release) and smoothly rotates **360° yaw** and **full vertical pitch (`-55°` below character looking UP when jumping, on cliffs, or underwater ↔ `+80°` overhead)** around Io's torso pivot; **Scroll Wheel** smoothly zooms distance (`4.5–16.0 m`, default `~9.5 m`); `SphereCast` collision pull-in prevents clipping inside cliffs/ground.
   - `WASD` movement & wall-relative climbing dynamically track live camera yaw (`Quaternion.Euler(0, lens.LiveYaw, 0)`).
   - **4 Red Giraffe Anti-Glitch Stabilizers & Full Pipeline Compatibility:** Perspective (`FOV ~50°`) on the exact integer-scaled `384×216` (`5×`) / `320×180` (`6×` Low) grid with (1) world-texel stabilized directional shadows (no boiling cast shadows), (2) universal `EyeDepth(raw)` + distance-scaled anti-strobe outline bias + sky-depth exclusion in `Pigment.shader` & `River.shader`, (3) smooth angular damping, and (4) motion-gated `Rotation Smoothing` (`Off`/`Subtle`) — plus perspective-synced `Reflect()` planar reflections, live camera-basis particle billboards, and a CIELAB-quantized Black Shores atmospheric sky gradient + subtle sea-horizon haze!
