# Game design and production plan

**Dream Game · Plan 01 / 07 · Updated 14 December 2026**  
Build an original anime multiplayer action RPG in Red Giraffe’s 3D pixel-art style where a multiverse incursion has **already appeared**, paced and scaled widely like **Wuthering Waves**.

**Sole visual baseline (locked 14 December 2026):** Strictly the **8 local Red Giraffe 3D videos** in `D:\Dream Game\Videos\` (`remote-skills/dream-game-art-direction/SKILL.md` & `references/red-giraffe-3d-pipeline-study.md`). *Sunlit Pixel Bridge* is scrapped.

[Project record](game_concept_design_summary.md) · [Test 02 build brief](dream_game_astra_visual_redesign_handoff.md) · Numerical starting values are trials unless identified as established rules.

> **Test 02 · 14 December 2026** · [START-HERE.md](START-HERE.md)  
> Keep Test 02 to one playable outskirts crossing looking out toward the **already-active Incursion Rift**. The first decision is whether Red Giraffe’s 3D style, framing, motion and collision read cleanly in Unity. The wider Act I region, combat, progression and shared activity each require a later brief.

## What the player does

When the player enters Dream Game, the multiverse incursion is **already tearing into the world**—scarring skylines, colliding alien masonry into inhabited valleys and threatening further collapses. The player’s goal from minute one is to **stop the incursion** before it destroys more worlds and lives.

The personal world holds the campaign, Wuthering-Waves-scale multi-biome exploration (vertical traversal, stabilizer beacons, viewpoints, ruins, supply caches, puzzles, gathering nodes and regional bosses), regional quests and repeatable encounters. Travel outward from a fortified central stronghold (**Lantern Bastion**, working name) across interconnected biomes, read active anomalies, fight with ZZZ-inspired single-character action combat, stabilize beacons and visibly reshape threatened regions. Reserve visits to friends for eligible co-op; keep the social hub optional and arena PvP separate.

## First campaign (psychology-backed 5-Act Wuthering-Waves pacing)

Every arc is designed by Antigravity under the §3 psychology mandate (**In Medias Res + Information Gap**, **Zeigarnik Effect**, **Anticipatory Suspense**, **Autonomy & Competence**, and **Payoff-Driven Hooks**). Keep a continuity ledger for every act recording the active question, observable visual clue, faction knowledge, player action, persistent world change and next hook.

| Act | Playable action and lasting result | Psychological hook carried forward |
| --- | --- | --- |
| **Act I · The Fracture Horizon** | Open *in medias res* in the scarred outskirts overlooking the active Incursion Rift. Cross the elevated ruins/bridge, stabilize the outer beacon, survive the first incursion skirmish and reach the walled central stronghold (**Lantern Bastion**) under alarm. | An emergency distress signal cuts through the stabilized beacon from an **inhabited city inside the colliding world**. |
| **Act II · Echoes Across the Seam** | Deploy into the flooded/collided lowlands where two cities physically intersect. Restore detection beacons, rescue trapped residents and make first face-to-face contact with a scout from across the rift. | The colliding world is also dying—and both worlds share identical ancient stabilizer pylons being **deliberately overloaded**. |
| **Act III · The Siphon Beneath the Gorge** | Push into the vertical canyon/industrial frontier to trace the power surge. Dismantle a desperate human faction’s incursion-energy siphon and forge an uneasy truce. | The siphon blueprints came from neither world—they carry signatures from a **third, unseen colliding world**. |
| **Act IV · Holding the Wall** | Defend Lantern Bastion and surrounding biomes as the rift violently expands. Rally allied factions across vertical defense lines and defeat the first major regional incursion boss. | The boss’s core reveals a live synchronization countdown linking **multiple distant regions** across the continent. |
| **Act V · Sever the Convergence** | Assault the central convergence zone spanning collided sky/ground spaces, synchronize beacons with allies from both worlds and defeat the Convergence Guardian to halt the collapse. | Both communities survive and begin reconstruction—while older pre-incursion architecture beneath the core opens Chapter 2+ (including the candidate floating kingdom). |

**Opening state contract (for Test 03+):** Start *in medias res* on the scarred outskirts with the Incursion Rift already visible on the horizon. Stabilizing the outer beacon persists the fast-travel anchor, unlocks the distress transmission and opens the route into the central stronghold without duplicating rewards on reload. **Test 02** builds the bounded Outskirts Crossing & Active Incursion Sightline vertical slice only (no quest logic or combat yet).

## Character and combat

- Control one permanently unlocked preset at a time. Change outside combat. Keep signature silhouette and moves stable across equipment. Each kit needs one characteristic movement, a repeatable action, a pressure option, a defensive answer and a payoff.
- Teach the loop in a later practice encounter. Read a tell, move or time a defence, answer, build daze, spend the stagger window and reset spacing. Introduce a second rhythm only after one readable cycle. Distinguish a parry opportunity by pose and shape. Give unblockable hazards a clear exit.
- For the first combat trial give Io a three-beat basic chain, Special, enhanced Special, perfect dodge into counter, parry, interrupt and Ultimate. A successful defence should open a choice between a safe reset and a committed follow-up. Use one opponent with a direct lunge and a delayed area pulse. Establish hit timing in Plan 07 before polishing effects. Keep damage tuning and presentation on separate passes.
- Preserve higher rarity’s stronger ceiling and additional acting and effects. Validate a skilled lower-rarity clear of a story encounter and a faster or safer high-investment one. Extra presentation cannot hide warnings or change the shared reaction window.

## Progression and rewards

| System | Working rule | Verification |
| --- | --- | --- |
| Roster | Combine gameplay acquisition and gacha. Permanent unlocks. Keep an eventual route to every character as a design goal. | Trace a first unlock, duplicate and missed limited release before deciding rates, reruns or guarantees. |
| Growth | Level cap **100**. Ascension milestones every **10 levels**, using materials and the player’s own progression. | Show the next requirement and source. At cap show completion without implying level 110. |
| Equipment | Stat and passive weapons are universally equippable. Signature model, combo, attack speed, damage type and animations stay with the character. Build items grant stats or sets. Accessories are stat-only. | Swap each slot mid-loadout preview. Identical action timings and visuals must survive. No capture or transformation system. |
| Specialization | Show the complete irregular tree from the start. One centre and three branches. Unlock all eventually, equip a limited subset. Reset using an item. Upgrade individual abilities separately. | Prototype offence, defence and hybrid paths. Keep branch reconnection configurable pending Kurt’s decision. |
| World stock | One daily stock per host world. Invited guests gather immediately. Host progress opens regions. No personal cross-world gathering ceiling. | Two simultaneous harvests consume the last node once. Ordinary gathering, first clears and story cost no claim energy. |
| Boss claims | Check personal encounter and cleared-tier eligibility. Host gets full value, guest a fraction. Bind claim energy and key materials to the account. Helping remains free. | Test 2 energy for 4 matching materials and 1 for 2 as guest. At 6 regenerated daily and 18 stored, 12 materials take three full or six guest clears. Measure both elapsed times. |
| Hub and PvP | Optional social area, visits by invitation and dedicated arenas. Story is solo. No world PvP. | Reject guest changes to host story. Test progression and normalized arena rules separately before choosing ranked balance. |

For the first shared-world prototype use an authoritative session record for stock, claims and progression. Tie each claim to account, encounter instance and tier. Reissue its recorded result after a disconnect. Save world state independently from the player’s inventory. Keep trading, monetization, final balance, network provider, target hardware and live cadence outside the initial build. Retain the open decisions in §10. A proposed default never becomes a confirmed rule merely by appearing in a prototype.

## Order of work

| Stage | Deliverable | Move forward when |
| --- | --- | --- |
| 02 · outskirts crossing | One moving Unity URP view strictly matching Red Giraffe’s 3D pipeline: Io, elevated stone deck, stairs, beacon post, planar water and active Incursion Rift horizon. | Red Giraffe’s 3D look holds in motion, feet and `T01–T06` boundaries agree and frame costs are recorded. |
| 03 · Act I outskirts slice | Wuthering-Waves-scale vertical outskirts approach, beacon stabilization, first skirmish and sightline into the fortified central stronghold (**Lantern Bastion**). | Fresh players immediately read the active incursion, stabilize the beacon, navigate vertical routes and name the hook pulling them forward. |
| 04 · combat room | One original ZZZ-inspired kit and opponent, dodge/parry/daze and contact replay, optional reduced effects. | A player can explain a hit, a miss and a counter from the same replay. |
| 05 · progression slice | One regional quest, loadout, ascension and repeat boss claim. | A save reloads with exact state, tier and costs. No duplicate claims. |
| 06 · shared activity | Invitation, shared gathering, independent rewards, disconnect and reconnect. | Both participants agree on stock, personal claims and retained world progress. |
| Expansion | Multi-biome region kit (flooded lowlands, canyon gorge, shadowed forest, central hub), full 5-Act campaign, social hub, dedicated arena and endgame trials. | Validate content cost and the remaining economy, arena and platform decisions before scaling. |

Use Plans 02–07 as specialist instructions. Preserve `CanalLab` (Test 01) strictly as historical evidence. Antigravity prepares a separate brief for GPT-6.3 Astra for each major stage. A pass on Test 02 permits review of Test 03’s scope; it does not authorize expanding ahead of review.
