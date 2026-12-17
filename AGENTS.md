# Dream Game

Read [START-HERE.md](docs/START-HERE.md) first, then [the design record](docs/game_concept_design_summary.md) sections 12 and 11. Reconcile the latest saved version with any local changes. Kurt’s latest explicit decisions take precedence. Preserve the distinction between decisions, proposals, historical results and untested work.

## Team Role Contract (Confirmed 14 December 2026)

- **Antigravity (Architect, Planner, Story Author & Skill Maintainer):** Owns game design, psychology-backed narrative & campaign arcs, world/map scaling rules, architectural specs (`DG-01`–`DG-07`), and `remote-skills/dream-game-art-direction/`. Reviews completed builds and evidence against the design rules before advancing stages.
- **GPT-6.3 Astra (Lead Developer / Implementation Engineer):** Owns Unity development, C# gameplay/camera/physics code, URP Render Graph passes, HLSL shaders, scenes, automated verification captures and Windows builds. Must follow `SKILL.md`, `references/red-giraffe-3d-pipeline-study.md` and `DG-01`–`DG-07` strictly without altering confirmed design/story rules, and must return measured evidence before moving to the next stage.

## Visual & Technical Baseline (Confirmed 14 December 2026)

For every visual brief, review, implementation or handoff read [Dream Game Art Direction](remote-skills/dream-game-art-direction/SKILL.md) and [red-giraffe-3d-pipeline-study.md](remote-skills/dream-game-art-direction/references/red-giraffe-3d-pipeline-study.md). The **8 local Red Giraffe videos** in `D:\Dream Game\Videos\` are **strictly the sole visual and 3D rendering baseline**. *Rover Crossing Jinzhou’s Sunlit Pixel Bridge.webp* and all earlier 2D bridge concepts are **scrapped**—never use or cite them as active visual targets.

## Story & World Rules (Confirmed 14 December 2026)

The multiverse incursion has **already appeared** when the player starts; the goal from minute one is to stop it. Story pacing and open-world map scale follow **Wuthering Waves** (vast interconnected multi-biome regions radiating from a fortified central stronghold, vertical traversal, immediate *in medias res* crisis, and psychology-backed narrative arcs). The older delayed-bridge-swap errand premise is retired.

## Build & Workspace Hygiene

For an authorized Test 02 build, use [the current brief](docs/dream_game_astra_visual_redesign_handoff.md) and the seven plans (`docs/specs/DG-01`–`DG-07`). Use Unity `6000.3.30f1` on `D:` via `D:\Dream Game\Launch-Unity-On-D.cmd` so caches and `TEMP`/`TMP` stay on `D:\Dream Game\UnityData\` and `C:` stays clean. Use an isolated project (`D:\Dream Game\DreamGame-Test02`). Keep `CanalLab` as read-only historical evidence and never execute the archived Test 01 brief.

Before handing off, update the owning sections of the design record, open choices in section 10, checkpoint in section 12, entry page and affected files together. Keep original IDs and preserve user edits. Report tested evidence separately from remaining work.
