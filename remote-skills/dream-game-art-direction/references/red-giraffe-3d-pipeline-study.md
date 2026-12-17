# Red Giraffe 3D Pixel Art Pipeline & Visual Reference Study

**Source corpus:** Complete visual + audio analysis of all 8 Red Giraffe videos provided in `D:\Dream Game\Videos\` (analyzed 13 December 2026), verified with native 1080p/4K lossless frame inspection.

> **Epistemic rule:** Directly observed footage, spoken explanations, on-screen code, and Inspector values are kept strictly separate from Dream Game engineering adaptations and trial settings.

---

## 1. Corpus Overview

| Local File | Type | Duration / Res | Key Visual & Technical Contributions |
| --- | --- | --- | --- |
| `Map Showcase.mp4` | Layer breakdown | 1:24 · 1080p | Exact step-by-step render progression on one locked village frame: untextured low-poly geo → pixelation → ground paint → hard directional shadows → instanced wheat → flat materials → **palette quantization + chromatic shadows + edge separation**. |
| `Riding Horse Animation.mp4` | Gameplay / motion | 0:35 · 1080p | Smooth compensated camera follow; ~8×8 pixel blocks (`240×135` at 1080p); dark actor silhouette with pale upper accent; 1-px dust puffs on hooves/footsteps; wheat colour shift under cast shadows; crisp dark outlines + bright corner bevels. |
| `More Art Reference + Animations.mp4` | Multi-angle showcase | 1:05 · 1080p | *Train Valley*: arched bridge, moving train, planar river reflections (including passing train), low-res quantized god rays, broad 2–3 tone cliff masses, perspective and elevated angles. |
| `More Maps and Animations.mp4` | Forest traversal | 0:38 · 1080p | Deep dark pine-canopy vignette isolating sunlit stone arch, bright mossy trail, vivid sky-reflected river, wooden bridge/dock, 1-px shoreline foam, gliding 1–2 px ambient birds/leaves, zero noisy tree outlines. |
| `Outline Tutorial.mp4` | Technical deep dive | 10:48 · 1080p | Shared low-res Color/Depth/Normal pixelate pass; depth linearization; 4-neighbor cardinal search; verbatim HLSL for one-sided dark silhouettes (`NeighborCreatesSilhouette`) and one-sided bright creases (`NeighborCreatesCrease`); occlusion-tested `R/G` channel-encoded Unity Layer mask. |
| `The Secret to Smooth 3D Pixel Cameras.mp4` | Technical deep dive | 11:40 · 4K | Bucket 1 (Pixel Perfect) vs. Bucket 2 (Sub-Texel); verbatim C# `ApplyPixelSnapTransform()`; `loss = pos - round(pos)`; dual-camera Nested Rendering Pass (`MAIN CAMERA` with post-processing off, 0 passes viewing overscanned RT Plane); spherical rotation math & Blur/Dither/Pixelate comparison; ordered checkerboard shadow dithering in twilight scenes. |
| `Volumetric Lighting.mp4` | Technical deep dive | 11:07 · 4K | Toon-shaded material foundation; world-space horizontal cloud plane ($y=h$) via $(VP)^{-1}$ ray-plane intersection; verbatim C# `ApplySteppedBanding`; low-res raymarched god rays; full 4K Unity Inspector (`PixelArtSettings`) including `Cloud Shadow Apply Before Quant` and `God Rays Apply After Outlines`. |
| `Water Tutorial.mp4` | Technical deep dive | 13:34 · 1080p | 5-layer planar pixel water model; verbatim HLSL for `DepthFade`, depth-weighted `GradientNoise` refraction, and URP `Vert`/`Frag` reflection+refraction+detail shader; 2 perpendicular multiplied sine waves; 1-px depth shore foam; horizontally stretched surface highlights (`TestWater` Inspector); lightweight low-res planar reflection camera with 4×4 mirror matrix and oblique clip plane. |

---

## 2. What Actually Creates Red Giraffe's 3D Look (The Layer Stack)

Directly observed in `Map Showcase.mp4` (`0:15–1:06`) and confirmed across the four technical tutorials:

1. **Chunky, Simple Low-Poly Geometry (`0:15–0:20`):** Buildings, props, cliffs, and bridges use clean silhouettes and simple bevelled volumes—no micro-bevels or high-frequency mesh noise.
2. **Flat / Toon-Shaded Materials (`0:42–0:47`, `Volumetric Lighting 0:35–0:42`):** Materials deliberately output clean stepped tonal bands rather than photoreal PBR gradients so they quantize cleanly into a limited palette. High-res surface textures are avoided or kept quiet; cobblestone roads look noisy before quantization and collapse into calm painterly stone clusters afterward (`Map Showcase 0:44 → 0:54`).
3. **Shared Low-Resolution Pixelate Pass (`Outline Tutorial 3:47–4:01`):** Color, Depth, and World Normals are all downsampled/rendered on the **exact same coarse pixel grid** (e.g., `240×135` observed in *Riding Horse* / *Train Valley*, `320×180` noted in *Volumetric Lighting*, `160×120` in diagrams—resolution is a project setting, never mixed across buffers). This eliminates "mixels."
4. **Directional Sunlight, Hard Cast Shadows & Chromatic Shadow Shifts (`Map Showcase 0:30–0:54`):** One crisp key light defines all cast shadows. Shadows are never neutral grey or crushed black: warm sandstone/cream shifts to **cool jade/teal or violet** on shaded faces, cast shadows shift to **deep indigo/navy**, and golden wheat shifts to **rich dark emerald/teal** in shade.
5. **World-Space Stepped Cloud Shadows (`Volumetric Lighting 2:07–7:15`):** Rolling contrast across open terrain via a mathematical virtual ceiling plane—quantized into discrete steps (`ApplySteppedBanding`), never soft-blurred—optionally applied before color quantization (`Cloud Shadow Apply Before Quant`).
6. **5-Layer Planar Water with Lightweight Reflection Pass (`Water Tutorial`):** Runs *before* color quantization so depth absorption, depth-weighted refraction, planar reflections, stretched highlights, and 1-px shore foam snap cleanly into the scene palette.
7. **Perceptual Color Quantization / Palette Mapping (`Map Showcase 0:47 → 0:48`):** The decisive visual transformation. Collapses smooth gradients and noisy ground textures into cohesive, hand-authored hue ramps while keeping sunlit tops, cool sides, and deep cast shadows clearly separated.
8. **Selective Channel-Encoded Outlines (`Outline Tutorial 6:00–9:46`):** Runs on the aligned low-res Depth, Normal, and occlusion-tested Layer Mask buffers. Applies subtle 1-px dark outer silhouettes (`R`) and 1-px bright inner convex creases (`G`) strictly to opted-in hero/architectural/interactable objects—**never** to terrain, foliage, floors, water, cast shadows, or cluttered small curved meshes.
9. **Low-Res Raymarched Volumetric God Rays (`Volumetric Lighting 7:16–10:46`):** Executed cheaply at the low-res pixel grid and composited **after outlines** (`God Rays Apply After Outlines`) so warm light shafts softly wash over dark edge lines and create layered foreground/midground/background depth.
10. **High-Resolution Sub-Pixel Presentation Pass (`Pixel Cameras 4:41–7:05`):** A clean `MAIN CAMERA` (`POST-PROCESSING: DISABLED`, `RENDER PASSES: 0`) presents the overscanned low-res Render Texture on a perpendicular quad shifted by the sub-pixel rounding residual `loss = pos - round(pos)`, yielding butter-smooth screen-rate motion without grid shimmer.

---

## 3. Verified Technical Blueprints & Caveats

### A. Camera Snapping & Nested Presentation (`The Secret to Smooth 3D Pixel Cameras.mp4`)
- **Texel size:** `unitsPerPixel = (cam.orthographicSize * 2f) / targetHeight` (recomputed when ortho size or RT height changes).
- **Snapping (`03:48`):** Project `highPrecisionPos` into camera space, round `camSpace.x` and `camSpace.y` to multiples of `unitsPerPixel` (leave `camSpace.z` unsnapped), transform back to world space.
  - **Dream Game Engineering Caveat:** Red Giraffe's on-screen snippet uses `cam.worldToCameraMatrix`, which includes the camera's previous-frame `transform.position`. In Dream Game's Unity URP implementation, project `highPrecisionPos` onto the camera's **rotation-only world basis** (around a fixed world origin) so the texel grid stays globally anchored and cannot accumulate frame-to-frame drift.
- **Residual compensation (`05:01–06:20`):** Store `loss = pos - round(pos)` in texel/camera space. Render the 3D scene to an **overscanned Render Texture** (guard texels on all four sides) on the Scene Camera, then shift the presentation quad viewed by `MAIN CAMERA` (`POST-PROCESSING: DISABLED`, `RENDER PASSES: 0`) by the stored residual at display resolution.
- **Rotation reality (`07:13–10:33`):** Uniform grids map non-linearly onto a sphere during rotation (`cos(θ) = (v · f̂) / ||v||`). Standard pivot rotation `M = T(P) · R(θ) · T(-P)` inevitably introduces pixel crawl. All three dynamic mitigations tested (**Blur** → smudgy; **Dither** → washed out; **Pixelate** → stylized/glitchy) carry aesthetic compromises. **Confirms Dream Game's decision:** fixed yaw for core gameplay; isolate orbit as a separate diagnostic.

### B. Selective Dual-Channel Outlines (`Outline Tutorial.mp4`)
- **Aligned low-res buffers (`03:59`):** `_PixelArtDepthTex`, `_PixelArtNormalTex`, and the Layer-filtered `Encoded Mask` (`R` = depth silhouette enable, `G` = normal crease enable) all match the low-res pixel grid.
- **Depth linearization (`04:21–04:28`):** Perspective depth uses `LinearEyeDepth = 1 / (A * d + B)`.
  - **Dream Game Orthographic Caveat:** Red Giraffe's outline video assumes perspective depth. For Dream Game's **orthographic** main camera, raw depth is already linear between near and far planes—convert using orthographic linear depth (`lerp(near, far, rawDepth)` accounting for reversed-Z on D3D11/12/Vulkan), **not** perspective `LinearEyeDepth`.
- **Verbatim 4-Neighbor Cardinal Edge Tests (`06:15`):**
  ```hlsl
  inline bool NeighborCreatesSilhouette(float centerDepth, float2 baseUV, float2 offset)
  {
      float neighborDepth = SAMPLE_TEXTURE2D(_PixelArtDepthTex, sampler_PixelArtDepthTex, baseUV + offset).r;
      return (neighborDepth - centerDepth) > _EdgeDepthBias;
  }

  inline bool NeighborCreatesCrease(float centerMask, float centerDepth, float3 centerNormal, float2 baseUV, float2 offset)
  {
      float2 neighborUV = baseUV + offset;
      float neighborDepth = SAMPLE_TEXTURE2D(_PixelArtDepthTex, sampler_PixelArtDepthTex, neighborUV).r;

      if (abs(neighborDepth - centerDepth) > _EdgeDepthBias * 0.25)
          return false;

      float3 neighborMask = SampleMask(neighborUV);
      float neighborNormalMask = NormalMask(neighborMask);
      if (abs(centerMask - neighborNormalMask) > 0.1)
          return false;

      float3 neighborNormal = DecodeNormal(SAMPLE_TEXTURE2D(_PixelArtNormalTex, sampler_PixelArtNormalTex, neighborUV).rgb);
      float normalDiff = 1.0 - dot(centerNormal, neighborNormal);

      return normalDiff > _EdgeNormalBias && centerNormal.z >= neighborNormal.z;
  }
  ```
  - **Why it stays 1-px clean:** One-sided depth difference puts silhouettes strictly on the foreground object; crease test aborts near silhouettes (`_EdgeDepthBias * 0.25`), aborts across mask boundaries (`> 0.1`), and breaks symmetry with `centerNormal.z >= neighborNormal.z`.
- **Verbatim Occlusion-Aware Mask Fragment (`08:58`):**
  ```hlsl
  half4 frag(Varyings input) : SV_Target
  {
      float sceneDepth = SAMPLE_TEXTURE2D(_PixelArtDepthTex, sampler_PixelArtDepthTex, input.screenUV).r;
      float objectDepth = input.linearDepth;
      if (objectDepth >= sceneDepth + _DepthThreshold)
          return half4(0, 0, 0, 0);
      return _MaskOutput;
  }
  ```

### C. World-Space Cloud Shadows & Volumetric God Rays (`Volumetric Lighting.mp4`)
- **Cloud plane intersection (`04:01–04:20`):** Reconstruct pixel world position $\mathbf{o}$ from depth via $(VP)^{-1}$; intersect sun ray $P(t) = \mathbf{o} + t \cdot \mathbf{d}$ with ceiling $y = h$ via $t = (h - \mathbf{o}_y) / \mathbf{d}_y$; sample Perlin noise at `UV = (P.x, P.z) * CloudScale + CloudOffset + CloudWind * time`.
- **Verbatim Stepped Cloud Banding (`06:34`):**
  ```csharp
  private float ApplySteppedBanding(float noise, float threshold, int stepCount)
  {
      if (noise < threshold) return 0f;
      if (stepCount <= 0) return 1f;
      float normalizedAboveThreshold = Mathf.InverseLerp(threshold, 1f, noise);
      float bandCount = stepCount + 1f;
      return Mathf.Ceil(normalizedAboveThreshold * bandCount) / bandCount;
  }
  ```
- **Verified 4K Unity Inspector Reference (`PixelArtSettings`, `10:25` — creator's demo settings, NOT fixed Dream Game defaults):**
  - Cloud Shadows: `Cloud Shadow Band Count: 3`, `Cloud Shadow Band Tightness: 1.38`, `Cloud Shadow Apply Before Quant: toggle`, `Cloud Height: 100`, `Cloud Scale: (0.0074, 0.0074)`, `Cloud Wind: (0.0005, 0.005)`.
  - God Rays: `God Rays Apply After Outlines: ✓`, `Intensity: 4.57`, `Density: 1`, `Decay: 0.783`, `Weight: 0.933`, `Exposure: 0.816`, `Stylization Power: 0.1`, `Gap Erosion: 0.0434`, `Camera Near Fade Start/Fade/Power: 20 / 20 / 20`, `Max Length: 10000`, `Sample Count: 128`, `Depth Cutoff: 95`.
  - Experimental: `Enable Jitter: off`, `Enable Smoothing: ✓ (Radius 1.304)`, `Enable Phase Function: ✓ (Phase G 0.795)` (Henyey-Greenstein forward scattering).
- **Aesthetic choice to test in Dream Game:** Compare unblurred pixel-stepped god rays vs. lightly smoothed god rays (`09:53`) and keep shafts optional so the crossing always reads cleanly with shafts disabled.

### D. 5-Layer Planar Pixel Water (`Water Tutorial.mp4`)
- **Layer stack (`08:04–08:26`):** `01 Scene Color` (submerged ground) → `02 Water Color` (shallow/deep absorption) → `03 Shore Foam` (~1 px depth intersection) → `04 Detail Map` (scrolling subtle variation) → `05 Surface Foam / Highlights` (horizontally stretched low-alpha noise, e.g. `Stretch X: 2.68, Y: 1`, `Amount: 0.02`, low alpha) + **Planar Reflection**.
- **Macro wave motion (`05:50–06:34`):** Coarse subdivided mesh displaced in the vertex shader by **two perpendicular sine waves multiplied together** (Wave 1 × Wave 2 rotated 90° around Y) for organic standing swell that gently animates the 1-px shoreline ring without noisy micro-geometry.
- **Depth absorption & depth-weighted refraction (`03:10`, `04:36`):**
  ```hlsl
  inline float DepthFade(float2 uv, VertexOutput i)
  {
      float scene_depth, surface_depth;
      SampleDepths(uv, i, scene_depth, surface_depth);
      return saturate((scene_depth - surface_depth - _FadeDistance) / _WaterDepth);
  }
  // Refraction scales distortion by depth_fade_raw -> zero tearing right at the waterline
  float2 displaced_uv = screen_uv + noise1_refr * _RefractionAmplitude * depth_fade_raw;
  ```
- **Lightweight Planar Reflection Camera (`09:50–12:01`):**
  - Runs **before** main scene render on a **separate lightweight pipeline**: culled geometry, **no post-processing**, **no outlines**, **low resolution**.
  - Mirrored across water plane $Ax + By + Cz + D = 0$ ($D = -\mathbf{n}\cdot\mathbf{p}$) using standard 4×4 reflection matrix $R$ + **oblique clip plane** (to exclude underwater geometry).
  - Sampled in water `Frag` with dual counter-scrolling distortion layers (`uvDistortion` and `uvDistortion * 0.8`), `distortedUV = saturate(screenUV + distortion)`, and flipped X: `reflectionUV = float2(1.0 - distortedUV.x, distortedUV.y)`.
  - **Mandatory rule:** Water **must** run *before* the main pipeline's color quantization pass so smooth depth gradients and reflections step cleanly into the scene's palette.

---

## 4. 3D Staging, Motion, Character Proportions & Scale Benchmarks

Observed and measured directly across `Riding Horse Animation.mp4`, `Map Showcase.mp4`, `More Art Reference + Animations.mp4`, `More Maps and Animations.mp4`, `The Secret to Smooth 3D Pixel Cameras.mp4` (`01:07`, `06:53`, `11:08`), `Volumetric Lighting.mp4` (`10:46`), and `Water Tutorial.mp4` (`12:06`, `12:22`):

- **Measured Character & Map Scale (Critical Calibration):**
  - In `Riding Horse Animation.mp4` (`240×135` native @ `8×` on 1080p, `00:25`), the standing/running human character measures **`~12–14` native pixels tall (~9–10% of frame height)** against a wide `~24–28 m` village road, multi-story masonry buildings, and sprawling golden wheat fields.
  - In `The Secret to Smooth 3D Pixel Cameras.mp4` (`01:07`, `rg_knight_run_0107.png`), the running armored knight uses **sleek, smooth, tapered humanoid anatomy (~7.5–8 heads tall, narrow waist/ankles, dynamic `~20°` forward sprint lean, bent trailing knee, bright pale tunic contrast against dark armor/boots, fluttering cloak, and subtle 1-px footstep dust)**—zero rigid box-stacked Roblox limbs.
  - **Lesson from Test 02 (14 Dec 2026):** `14 m` visible width zoomed Io to ~28 px (~22% frame height) and combined with rigid `Block()` box limbs made Io look blocky/Roblox-like and made the map feel like a tiny tabletop diorama. Opening orthographic width to **`22–26 m`** (tested across `240×135` @ `8×` and `320×180` @ `6×`) with a **smooth tapered skinned humanoid mesh** restores Red Giraffe’s exact cinematic 3D pixel scale.
- **Value Framing & Silhouette Discipline:** Dark foreground silhouettes (dense layered pine canopies, awnings, shaded cliffs) frame a sprawling, calm navigable road/meadow or bright planar-reflected water. Small characters read immediately through a dark outer silhouette + crisp bright pale chest/scarf accent + long deep-indigo grounded cast shadow (`#101529`–`#181E38`).
- **Organic World Dressing (No Isolated "Pom-Pom" Props):** Grass/wheat forms continuous sprawling meadows that bleed organically into dirt/cobble roads (`Map Showcase.mp4`) and shift dramatically from luminous gold to deep emerald-teal under building/tree shadows. Rivers stay calm and reflective with low-frequency stretched low-alpha bands and clean 1-px shore foam—never noisy dense white dashes.
- **Monumental Atmospheric Horizons (No Cartoon Lightning Stickers):** Active incursion vistas must use colossal tilted/fractured distant architecture and split mountain silhouettes emerging from pale atmospheric haze, pierced by unmistakable broad warm diagonal god rays (`Volumetric Lighting 10:46`), matching Red Giraffe’s painterly palette.
- **Micro-Feedback & Weighted Physics:** Real acceleration/deceleration, sprint lean, dodge/dash burst, gravity/jump, damped spring cloak/hair/satchel inertia, pooled 1-px warm dust puffs on brisk strides/brakes, grass parting in the actor’s wake, and rare 1–2 px drifting fireflies/motes/gliding birds.
- **Flooded Canal Benchmark (`Water Tutorial 12:06` & `Volumetric Lighting 10:46`):** Stone masonry rising from jade-celadon water with upside-down planar reflections, deep cast shadows across water, 1-px white/mint waterline foam, broad horizontal sunlit water bands, subtle selective 1-px architectural edge accents, and warm diagonal volumetric shafts separating near shadow from far distance.
