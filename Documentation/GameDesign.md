# Bystander 404 — Game Design Document

> **Status:** Working document — primary design reference for development (v11, merged).
> **Last updated:** 2026-12-08
> **Engine:** Unity 6 (6000.6.1f1) / URP 17.6.0 / Input System 1.20.0 / ProBuilder 6.1.4
> **Supersedes:** the 2026-12-06 revision of this file (preserved in git history) and the v10 design notes.
> **Merge basis:** gameplay, levels, values, coordinates and input rules come from the v10 design notes; engineering constraints, code rules, naming requirements, documentation maintenance and verification process come from the previous revision of this document.

This document is the authoritative source for gameplay and design decisions of Bystander 404.

It distinguishes four statuses:

- **Implemented** — present in the current build. Where the code or scene was actually inspected, the evidence is cited as `[verified: file:line]`.
- **Pending engineering verification** — asserted by a design document but not yet checked against code, scene or a playtest.
- **Confirmed (not yet implemented)** — an approved design decision that is not yet built.
- **TBD** — still under discussion; not an approved feature.

Design text in this document is **not** evidence that anything is implemented. Items marked `[verified]` were checked in the repository; everything else must be treated as a design claim.

**Language note.** The previous version of this document required: *"Keep this document in clear English so Codex can read and execute it later."* This merged version is therefore written in English, with all Unity identifiers preserved verbatim. The team must confirm the final language at sign-off (see §11, Q13).

**Merge note.** Two design documents previously coexisted in the repository, and both claimed authority. This file is the single replacement: it is intended to be committed at `Documentation/GameDesign.md`, overwriting the 2026-12-06 revision, which remains available in git history. No separate "old version" copy needs to be kept. Until that commit is approved, the previous revision is still the one on `main`.

---

## 1. Game Concept

Bystander 404 is a 3D serious game about cyberbullying and bystander behavior.

The player is always the same **bystander**. Across three consecutive experiences the player makes bystander choices, experiences the consequences of those choices, and then re-organises and expresses their own understanding of what happened.

The three stages are narratively connected, not three unrelated mini-games:

1. **Stage 1 — "What did I do?"** Bystander decision-making.
2. **Stage 2 — "What did my choice cause?"** Experiencing the consequences.
3. **Stage 3 — "How do I understand this?"** Re-organising the event.

Core design ideas:

- Every individual can potentially contribute to, or be harmed by, online harassment; the game focuses on the bystander's choices and their consequences.
- Players should **experience the consequences** of online behaviors rather than simply receive moral instructions.
- The player's choices in the first stage **directly influence the difficulty** of the second stage.

**Sensitivity note (confirmed):** the game never labels the player as a "perpetrator", and failure feedback must not shame or moralise at the player. The first stage is framed as a bystander decision experience, even where the available choices include harmful online behaviors.

## 2. Target Audience

The intended players are young adults aged **18–25**. This is the current design target, not a conclusion validated by user research. The theme remains cyberbullying and bystander behavior in online social contexts.

## 3. Theoretical Framework

The design draws on two psychological frameworks (confirmed):

- **Dual-Process Theory** — used to describe the contrast between fast, intuitive reactions and slower, more deliberate reasoning in bystander decisions. The choice stage is untimed so players can deliberate; the design does **not** claim to force System 1 (intuitive) processing.
- **Cognitive-Behavioural Therapy (CBT)** — used to explain the links between behaviour, cognition, and emotion, and to inform the later reflection design.

**Limits (confirmed):** the game does **not** claim to deliver a complete CBT intervention, and the untimed choice stage is **not** described as forcing System 1 responses.

## 4. Overall Game Structure

The game has three stages in sequence:

1. **Stage 1 — Bystander Decision-Making** (choice gate running).
2. **Stage 2 — Victim Perspective — Experiencing the Consequences** (dynamic parkour, two-round loop).
3. **Stage 3 — Digital Sandbox** (2D scrapbook collage).

Stage 1 and Stage 2 currently share one Unity Scene (`SampleScene`); transitions are achieved through spatial layout, object activation and camera changes. Stage 3 scene architecture is **TBD** (see §11, Q4).

### 4.1 Stage 1: Bystander Decision-Making

> **Implemented.** The player runs forward automatically along a continuous runway and chooses between two doors using the A (left) / D (right) keys. There is no timer.

Auto-runner flow (confirmed, implemented `[verified: Phase1AutoRunner.cs]`):

1. The player moves forward automatically along the runway centre; no W input is needed.
2. Approaching a gate, the player decelerates and stops at a safe position before it (`stopDistance = 2.5`).
3. On-screen options and an A/D prompt are shown, with no timer.
4. A selects the left door; D selects the right door. The choice locks immediately.
5. **The system then moves the player laterally to the selected door centre** (`doorX = ±1.95`, `lateralSpeed = 3`), moves the player through the door, and returns them to the runway centre.
6. The player resumes running to the next gate.
7. After all five gates, Stage 1 ends and the game transitions to Stage 2.

> Wording note: A/D is a binary choice, not character steering. Lateral movement is performed by `Phase1AutoRunner`, not by the player.

Two-Choice Gate rules (confirmed, implemented `[verified: ChoiceGate.cs]`):

1. Each gate contains two doors placed side by side; each door displays the text of its option (visual carrier is **TBD**, see §11, Q6).
2. The player completes a choice by physically passing through one door.
3. Each gate records its choice at most once; after one door triggers, the other door of the same gate is disabled immediately to prevent duplicate records.
4. The player must pass through one of the two doors to continue; the player cannot bypass the choice area.
5. A fall during Stage 1 respawns the player at the most recent saved checkpoint; completed choices and the accumulated `HarassmentPressure` are preserved.
6. After the player passes a choice gate, that position immediately becomes the next checkpoint.

**Option card placement (confirmed, Q7 resolved).** The two option cards that replace the glass doors stand at `x = ±1.95`, aligned with the door centres and with the autopilot target `Phase1AutoRunner.doorX`. They must **not** be placed at `x = ±1.0`: the autopilot carries the player to the door centre, so a card at ±1.0 would sit 0.95 m off the path. Moving the cards to any other x requires changing `doorX`, which is a gameplay change and needs approval.

Choice configuration (confirmed, implemented):

The five behaviour labels and their `HarassmentPressure` deltas are:

- 默不作声 (Stay silent): 0
- 加入转发 (Repost the content): +1
- 一起恶意评论 (Join malicious comments): +1
- 维护反驳 (Defend / challenge the attack): -1
- 直接举报 (Report the content): -1

`HarassmentPressure` is updated as `Mathf.Max(0f, currentPressure + delta)`, so it never goes below zero. The value is accumulated in the background and is never displayed to the player. `[verified: ChoiceRecorder.cs:34]`

The five gates pair these options left (A) / right (D) as follows. The number in parentheses is the `HarassmentPressure` delta.

| Gate   | z  | Left (A)         | Right (D)       |
| ------ | -- | ---------------- | --------------- |
| Gate 1 | 0  | 默不作声 (0)      | 加入转发 (+1)    |
| Gate 2 | 14 | 一起恶意评论 (+1) | 维护反驳 (-1)    |
| Gate 3 | 40 | 直接举报 (-1)     | 默不作声 (0)     |
| Gate 4 | 54 | 加入转发 (+1)     | 直接举报 (-1)    |
| Gate 5 | 68 | 一起恶意评论 (+1) | 维护反驳 (-1)    |

**Pressure range.** The normal playable maximum is **4**, because only four of the five gates offer a `+1` option and the initial value is `0` `[verified: ChoiceRecorder.cs:16]`. A value of **5 is an injected boundary-test value**, not a reachable normal-play state. The code currently clamps only the lower bound and has no upper bound; the upper bound is **Confirmed (not yet implemented)**.

> **TBD:** the final wording of the five situations shown at the gates. The current gate texts are initial placeholders.

**Decision reaction time (confirmed as non-timed):** the game may record how long a player takes to choose, but this is research telemetry only. It must **not** become a countdown or a timed challenge.

Checkpoint and fall respawn (Stage 1, implemented):

- Each gate has its own child `Checkpoint` object, auto-wired by `ChoiceGate`.
- After a gate is resolved, that gate's `Checkpoint` becomes the current respawn point via `FallRespawn.SetCheckpoint`.
- Before the first gate, the respawn point is the Stage 1 start position.
- A fall in Stage 1 moves the player back to the current respawn point and resets vertical velocity. Completed choices and `HarassmentPressure` are preserved, and Stage 1 falls are not counted by the two-round failure system.

### 4.2 Stage 2: Victim Perspective — Experiencing the Consequences

After Stage 1, the game transitions to the victim parkour **without changing the player character**. The player regains manual WASD + Space control.

The difficulty of this area is determined by `HarassmentPressure` accumulated in Stage 1.

**Difficulty design (confirmed):**

- Higher pressure increases obstacle speed and obstacle visible size.
- Difficulty is capped: even at maximum pressure the route must remain reasonably completable.
- Difficulty is an experience design, not a punishment.

**Formula (Confirmed):**

| Quantity              | Formula                    | Pressure 4 (normal max) | Pressure 5 (injected) |
| --------------------- | -------------------------- | ----------------------- | --------------------- |
| Obstacle move speed   | `1 + 0.10 × p`             | 1.40×                   | 1.50×                 |
| Obstacle visible size | `1 + 0.06 × p`, capped 1.3 | 1.24×                   | 1.30×                 |

**Implemented `[verified: Phase2Difficulty.cs]`:** difficulty is applied once when each Stage 2 round begins, using the current round's `HarassmentPressure` and the stored base speeds. It is never compounded across frames or rounds. `ResetForNewRound()` re-enables application for the next round.

**Known discrepancy:** the code contains a second speed coefficient for `Hurdle_3` (`hurdle3SpeedPerPressure = 0.08`) that no design document records, and **no size scaling exists at all**. See §11, Q5.

**Design requirement (not yet proven by testing):** the highest pressure level must still allow the route to be completed. This is a design goal; whether it holds for every pressure value still needs playtesting evidence.

**Not implemented (design direction only):** changes to obstacle density or platform width are not part of the current build.

Stage 2 features (implemented `[verified: Phase2Controller.cs:300-314]`):

- An S-shaped platform route with twelve fixed platforms.
- Five obstacles: three moving hurdles (`Hurdle_1`, `Hurdle_2`, `Hurdle_3`), one rotating bar (`RotatingBar`, 6 m, `z = 25`, 45°/s base), and one static tall block (`TallBlock`, 3 × 4 × 1 m, `z = 64`).
- Two checkpoints (`Checkpoint_1` near `z = 33`, `Checkpoint_2` near `z = 73.5`).
- A goal trigger (`Phase2Goal`, `z = 110`).

**Checkpoints (implemented):** Stage 2 has two checkpoints whose exact world positions are configured in the scene and must not be changed without approval. Activating a checkpoint only advances the respawn point; it does **not** reset the current round's fall count.

**Goal feedback:** in the current build, entering `Phase2Goal` logs "Phase 2 Completed" and shows an in-scene text. The confirmed final design is that success in either round transitions directly into Stage 3, without a separate "Phase 2 Completed" page; this direct transition is not yet implemented.

### 4.3 Two-Round Failure & Retry Loop

**Round switching is implemented; the round-2 harm feedback and the Stage 3 transition are confirmed but not yet implemented.**

1. Stage 1 → Stage 2 Round 1.
2. Round 1 success (the player reaches `Phase2Goal`) → enter Stage 3 directly, with no extra completion screen.
3. Round 1 accumulates 3 falls → return to Stage 1, clear all five choices and `HarassmentPressure`, and re-choose.
4. After re-choosing all five gates → Stage 2 Round 2.
5. Round 2 success → enter Stage 3 directly.
6. Round 2 accumulates 3 falls → show harm feedback, then enter Stage 3.

Rules (confirmed):

- Each round's fall count starts at 0 and is independent of the other round.
- Checkpoint respawn does not reset the round's fall count.
- Success in either round leads directly into Stage 3.
- Failure feedback must not shame the player or define them as a perpetrator.

Implementation status `[verified: RoundManager.cs, Phase2Controller.cs:92-95]`:

- Fall counting, round switching and Stage 1 exclusion are implemented.
- The Round 2 failure → Stage 3 transition is **not implemented**; the code currently logs `"Peaceful Room transition reserved for M7.4."`.
- The concrete form of the harm feedback is **TBD**.

> Design characterisation: this is a **difficulty relief mechanism** for players who cannot finish the route, not a repeated-measures experiment. Round 2 choices occur immediately after a failure and must not be analysed as if they were equivalent to Round 1 choices.

### 4.4 Stage 3: Digital Sandbox

> **Confirmed (not yet implemented).** This stage replaces the earlier "Peaceful Room" concept. The ethical and research limitations that applied to the Peaceful Room continue to apply unchanged (see §9).

**Form.** Full-screen 2D scrapbook collage, 1920 × 1080, cork and kraft-paper background. No 3D camera, no perspective, no score. The mouse is the only input device in this stage.

**Interaction (Confirmed):**

1. Twelve paper-cut objects sit in a tray on the left; the player drags them onto the board.
2. On release, an object within 8 px of the 64 px grid snaps to it (no grid is drawn).
3. **Double-clicking an object opens ten short labels (2 × 5) above it; clicking one attaches it to the object's lower-right corner.**
4. Each object holds at most one label; double-clicking again replaces or removes it.
5. Undo (top right) and Done (bottom right).
6. **No free text entry and no keyboard input in this stage.**

**Object pool (12):** 裂屏手机, 聊天气泡, 裂开的粉色未读点, 空白纸剪头像, 相机, 话筒, 揉皱的照片, 空椅子, 创可贴, 伞, 纸鹤, 胶带.

**Short labels (10, each ≤ 6 characters):**
`我看见了` / `与我无关` / `我想帮没动` / `这些人太过分` / `我不敢说` / `我也被这样过` / `网络而已` / `该有人管` / `我转发过` / `说不清`

**Research framing (confirmed).** The label set is a **researcher-provided vocabulary**, not the participant's own words. It must be coded as *prompted expression*, never quoted as spontaneous speech. Free expression is covered separately by a short post-session semi-structured interview.

**Stage 3 scene architecture.** An independent Canvas inside `SampleScene` versus a separate Scene is **TBD** (see §11, Q4).

## 5. Gameplay Flow

```mermaid
flowchart TD
    A[Start Screen] --> B[Stage 1: Bystander Decision-Making]
    B --> C[Record 5 choices and compute HarassmentPressure]
    C --> D[Stage 2 Round 1: Victim Perspective]
    D --> E{Outcome}
    E -- "Success (reached Phase2Goal)" --> F[Stage 3: Digital Sandbox]
    E -- "3 falls" --> H[Return to Stage 1: clear choices and pressure]
    H --> I[Stage 1: re-choose all five gates]
    I --> J[Stage 2 Round 2: Victim Perspective]
    J --> K{Outcome}
    K -- "Success (reached Phase2Goal)" --> F
    K -- "3 falls" --> L[Show harm feedback]
    L --> F
    F --> M[End state: TBD]
```

## 6. Technical Design Principles

- Stage 1 and Stage 2 are placed in the **same Unity Scene**; the transitions are achieved through spatial layout, object activation, and camera changes. Stage 3 scene architecture is **TBD**.
- Stage 1 needs a **unified choice-recording mechanism**.
- Choice recording and difficulty calculation must be **decoupled**; do not put all logic into a single script.
- `HarassmentPressure` is the core data shared between Stage 1 and Stage 2.
- Difficulty calculation must be **tunable** for easy testing and later adjustment.
- Difficulty must be applied **once** when each Stage 2 round begins, never per frame, so speeds never compound across rounds.
- Difficulty must have an **upper bound**; maximum pressure must still be completable.
- All important gameplay values should have clear **Inspector configuration entries**; avoid hardcoding values whenever possible.
- Research telemetry and qualitative data collection must be **decoupled** from core gameplay logic.
- Prioritize a stable, playable base experience first; add visual effects and complex mechanics incrementally.

### 6.1 Current implementation of these principles `[verified]`

| Principle               | Implementation                                                     | Evidence                       |
| ----------------------- | ------------------------------------------------------------------ | ------------------------------ |
| Unified recording       | `ChoiceRecorder` singleton; single entry `RecordChoice()`          | `ChoiceRecorder.cs`            |
| Recording ≠ difficulty  | `Phase2Difficulty` only reads `GetHarassmentPressure()`            | `Phase2Difficulty.cs:42-46`    |
| Applied once per round  | `applied` flag; `ResetForNewRound()` re-enables                    | `Phase2Difficulty.cs:36-71`    |
| Recomputed from base    | `hurdle1/2/3BaseSpeed`, `rotatingBarBaseSpeed`                     | `Phase2Difficulty.cs:17-20`    |
| Inspector-tunable       | All values are `[SerializeField]`                                  | same file                      |

### 6.2 Stage-boundary activation lists

These lists must stay in the document, because they are what prevents the Stage 2 runner from colliding with invisible Stage 1 doors. `[verified: Phase2Controller.cs:286-314]`

**When entering Stage 2, deactivate:** `Phase1Runner`, `Phase1Runway`, `Gate_1…5`, `Panel_1…8`.
**When entering Stage 2, activate:** the twelve `Platform_*` objects, `Checkpoint_1`, `Checkpoint_2`, `Phase2HUD`, `Hurdle_1/2/3`, `TallBlock`, `RotatingBar`.
**Returning to Stage 1:** reverse the two operations.

Do **not** implement "hide the doors" by disabling only their Renderer. Disabling a Renderer leaves the Collider live and produces invisible walls.

### 6.3 Protection scope for transforms and colliders

The previous documents compressed three different constraints into one sentence. They must be kept separate:

1. **Structure unchanged** — existing gameplay objects keep their positions and structural dimensions (runway, gates, panels, platforms, checkpoints, goal).
2. **Collision unchanged** — no changes to the size, shape, position or layer of any existing Collider.
3. **Named exception (whitelist)** — only the `Visual` child objects of `Hurdle_1/2/3` may be scaled by the difficulty formula, and only after approval. This exception is currently **TBD** because no such child objects exist in the scene yet (see §11, Q3).

## 7. Development Scope and Priorities

### 7.1 Implemented (current build)

- Third-person player movement and camera follow.
- Stage 1 auto-runner and Two-Choice Gate system with A/D selection.
- Player choice recording and `HarassmentPressure` calculation.
- Stage 2 victim parkour (S-shaped route, five obstacles, two checkpoints, goal trigger).
- Pressure-based obstacle speed scaling with an upper bound.
- Two-round failure & retry loop (round switching implemented).
- Start Screen, Stage 1 choice HUD, and Stage 2 basic HUD.

### 7.2 Next priorities (milestones)

| ID  | Task                                                | Status                                |
| --- | --------------------------------------------------- | ------------------------------------- |
| M1  | Cardboard CRT + screen social card                  | Built; camera and thumbnail TBD       |
| M2  | Option cards replacing the glass gate doors         | Not started (highest priority)        |
| M3  | Street dressing (screens, danmaku, floating windows, panels) | Not started                  |
| M4  | Stage 2 reskin (torn-paper islands, flattened popup hurdles) | Not started                  |
| M5  | Difficulty-driven size binding                      | Blocked on §11, Q3                    |
| M6  | Stage 3 2D sandbox                                  | Not started                           |
| M7  | Name plate and progress                             | Not started                           |

### 7.3 Not implemented for now

- Formal psychological assessment administration.
- Final endings and complex narrative.
- Online data collection or user account systems.
- The full Stage 3 interaction system.

## 8. Code Transparency and Learning

The team must be able to understand and explain all C# code. Follow these rules strictly:

1. Do not generate large batches of C# scripts at once. Develop in small, functional steps; finish one clear feature module before continuing.
2. Each script must have a clear, single responsibility. Avoid unnecessary abstraction, complex design patterns, and over-engineering.
3. After creating or modifying any C# script, explain to the developer: its purpose, where it is attached, component dependencies, important variables, core methods, when it executes, and its relationships with other scripts.
4. Add XML summary comments to important classes and methods, and comments for non-obvious logic. Do not comment for the sake of commenting, and do not comment every line.
5. Prefer clear, basic, easy-to-understand Unity C#. Choose implementations the developer can learn and explain.
6. Do not use complex syntax or hard-to-understand tricks just to shorten code.
7. Every time a script is added or modified, update `Documentation/CodeGuide.md` in the same task.
8. `CodeGuide.md` must record:
   - Script file path and responsibility;
   - Required GameObjects and Unity Components;
   - Important variables and Inspector configuration;
   - Core methods and how they work;
   - Execution flow and call relationships;
   - Dependencies on other scripts;
   - How to test the feature;
   - Common errors and how to troubleshoot them.
9. After each code task, check the Unity Console for compilation errors and report the result. **Report compilation status and actual playtest result separately.** Do not claim a feature works without verification.
10. Do not delete, rewrite, or heavily modify existing scripts without explaining the reason and impact first.
11. When multiple implementations are possible, prefer the one that is simplest, easiest to debug, and easiest to explain to the course instructor, and explain that choice.

The goal of this project is not only a playable game, but also a codebase whose core code the developer can fully understand and explain.

### 8.1 Naming and identifiers

**Rules that are explicitly stated and may be treated as team conventions:**

- Classes and methods use PascalCase; local variables and parameters use camelCase. *(source: `AGENTS.md`)*
- Serialized and private fields keep a consistent naming style. *(source: `AGENTS.md`)*
- Scripts live in `Assets/Scripts/`, scenes in `Assets/Scenes/`, and so on. *(source: `AGENTS.md`)*
- Do not rename or move existing assets without approval; `.meta` files and GUIDs must be preserved. *(source: `AGENTS.md`)*

**Identifiers confirmed by the existing documents or the codebase (keep spelling and capitalisation):**

| Category        | Identifiers |
| --------------- | ----------- |
| Core data       | `HarassmentPressure` |
| Scripts         | `ChoiceGate`, `ChoiceRecorder`, `FallRespawn`, `RoundManager`, `Phase1AutoRunner`, `Phase1ChoiceUI`, `Phase2Controller`, `Phase2Difficulty`, `Phase2Goal`, `Phase2HUDController`, `PlayerController`, `CameraFollow`, `CheckpointTrigger`, `GateDoor`, `MovingObstacle`, `RotatingObstacle`, `StartScreenController` |
| Scene roots     | `Player`, `Phase1Runner`, `Phase1Runway`, `Gate_1…5`, `Panel_1…8`, `Hurdle_1/2/3`, `RotatingBar`, `TallBlock`, `Checkpoint_1/2`, `Phase2Goal`, `Phase2Start`, `Phase2HUD`, `Main Camera`, `Global Volume`, `Directional Light` |
| Art IDs         | `B1–B7`, `I1–I4`, `G1–G4`, `C1–C8`, `K1–K8`, `P1–P6`, `V1–V4`, `S1–S8` |
| Materials       | `M_Kraft`, `M_Cream`, `M_Screen`, `M_Glass`, `M_Pink`, `M_Ink` |
| Documentation   | `Documentation/GameDesign.md`, `Documentation/CodeGuide.md` |

**Not yet established — source pending, do not invent:**

- Object naming prefixes, Prefab naming, texture and material suffixes, the official name of the Stage 3 scene or Canvas.
- The numbering rule for art IDs (whether numbers may skip).
- Names appearing in earlier documents only as examples of a described object do not constitute a naming rule.

**Known naming problems to resolve:**

1. `Platform_*` numbering does not match the documents. The scene contains `Platform_Start`, `Platform_2/3/4/5/7/8/9/10/11/12` and `Platform_End`; there is no `Platform_1` and no `Platform_6` `[verified: Phase2Controller.cs:304-306]`.
2. `Checkpoint` is overloaded: each Stage 1 gate has a child `Checkpoint`, while Stage 2 uses `Checkpoint_1/2`.
3. The object written as `B3` in the task list is listed as `G1`/`G2` in the modelling document. One object currently has three IDs.

## 9. Research & Evaluation Plan

**This section records the evaluation plan. Nothing here is implemented yet.**

### 9.1 Psychometric scales under consideration

- Interpersonal Reactivity Index (IRI).
- Positive and Negative Affect Schedule (PANAS).
- A bystander intervention efficacy scale.

**Limits (confirmed):** do **not** invent scale items, scoring rules, or authorization information. Exact versions, administration timing, scoring, and licensing must be confirmed from authoritative sources before use.

### 9.2 Game telemetry (planned)

- Choice reaction time in Stage 1 (telemetry only, never a timer).
- Every gate choice and the resulting `HarassmentPressure`.
- Stage 2: falls per round, checkpoint arrivals, round outcome.
- Stage 3: object IDs, coordinates, attached label IDs, completion time.

**Current state:** all of the above are written to `Debug.Log` only. The project has **no persistence** — no `PlayerPrefs`, no file writing, no JSON export. Stage 1 choices are cleared by `ChoiceRecorder.ResetAll()` when the player returns to Stage 1 after a first-round failure. Whether to archive rather than clear the first round's records is **TBD** and belongs to the team.

### 9.3 Qualitative material

- The Stage 3 arrangement and labels are **exploratory qualitative material**.
- The object-arrangement task is **not** a psychological diagnosis and **not** a validated projective test.
- Arrangement data must not be used to infer psychological state or empathy level.
- The qualitative coding method is **TBD**; the team will review relevant literature and coding approaches before forming a final scheme. Do **not** invent coding dimensions or inference rules now.
- The ten labels are a researcher-provided vocabulary and must be coded as *prompted expression*.

### 9.4 Data and ethics

- Informed consent, data privacy and export format are **TBD** and must be confirmed with the course instructor and ethics review.

## 10. Important Instructions

### 10.1 Hard constraints (confirmed)

| Area        | Constraint |
| ----------- | ---------- |
| Coordinates | Existing gameplay-object transforms must not change; the only permitted exception is defined in §6.3 |
| Characters  | No human-shaped models other than the player character |
| Colour      | Only the palette in `01`; no teal-green, fluorescent magenta or neon |
| Materials   | Exactly the six shared materials `M_Kraft`, `M_Cream`, `M_Screen` (emissive), `M_Glass` (transparent, 0.4), `M_Pink` and `M_Ink`; no albedo textures. Variants such as `KraftLight`, `CreamDark` or `Amber` must be merged into one of these six, or approved as a named exception recorded in `01` |
| Performance | ≤150 k triangles, ≤120 draw calls, 1080p at 60 fps |
| Input       | Stage 1 and Stage 2: no mouse. Stage 3: mouse only, no keyboard input |
| Copy        | No personal names on screen; `HarassmentPressure` is never displayed |

### 10.2 Instructions

- Use this document as the design basis for subsequent development.
- Distinguish **Implemented**, **Pending engineering verification**, **Confirmed (not yet implemented)**, and **TBD**.
- Do not change the core gameplay of the Two-Choice Gates without approval.
- Do not turn the Two-Choice Gates into a popup questionnaire, a branching path, or ordinary selection buttons.
- Do not design the bystander and the victim as two different player characters.
- Do not claim the game delivers a complete CBT intervention.
- Do not describe the untimed choice stage as forcing System 1 processing.
- Do not describe the Stage 3 task as a diagnosis or a validated projective test.
- Do not invent psychological scale items, scoring rules, or authorization.
- Do not rely on hidden gameplay objects. If something must be invisible, disable its GameObject, not only its Renderer.
- Mark any undecided Stage 2 or Stage 3 content clearly as **TBD**.
- Keep this document in clear English so Codex can read and execute it later.

## 11. Open Questions / Items for Confirmation

| ID  | Question | Current state | Decision owner |
| --- | -------- | ------------- | -------------- |
| Q1  | Which `GameDesign.md` is authoritative | Two documents claimed authority; this file replaces the older revision | Team lead (approve the replacement commit) |
| Q2  | Approval for replacing Peaceful Room with the Digital Sandbox, and free text notes with labels | Changed in v10; no approval recorded | Team lead |
| Q3  | Whether obstacle size may scale, and whether only `Visual` or also the Collider | Requested by v10; not allowed by this document yet | Team lead + programmer |
| Q4  | Stage 3 implemented as an independent Canvas or a separate Scene | TBD | Team lead + programmer |
| Q5  | Whether the `Hurdle_3` 0.08 speed coefficient is unified to 0.10 | Code and documents disagree | Programmer |
| Q6  | Where option text is displayed (door, paper card, HUD) | Three descriptions disagree | Team lead |
| Q7  | Paper card position: `x = ±1.0` or `x = ±1.95` | **Resolved** — cards stand at `x = ±1.95`, aligned with the door centres and `doorX`; see §4.1 | — |
| Q8  | Lighting: "no new lights" versus "one warm point light every 12–14 m" | Direct contradiction | Team lead |
| Q9  | Final wording of the five gate situations | Placeholders | Team |
| Q10 | Concrete form of the round-2 harm feedback | TBD | Team |
| Q11 | Where the game goes after Stage 3 (end page / questionnaire) | TBD | Team |
| Q12 | Whether an independent manual Restart button is still wanted | TBD | Team |
| Q13 | Final language of this document | English (per the previous requirement) | Team |
| Q14 | Scale versions, administration, scoring, authorization | Undecided | Team + instructor |
| Q15 | Telemetry export format, storage, consent, privacy | Undecided; currently Console only | Team + instructor |
| Q16 | Whether to add a debug entry point for injecting `HarassmentPressure` (for boundary tests) | Not implemented; no upper clamp exists | Programmer |
| Q17 | Palette and material counts are internally inconsistent in the art documents (11 stated vs 13 hex values; six materials declared vs nine used) | **Resolved** — materials are a closed list of six (§10.1), with variants merged or listed as exceptions; the palette is defined only in `01` and no count is restated here | — |
