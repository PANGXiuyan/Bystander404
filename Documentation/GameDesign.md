# Bystander 404 — Game Design Document

> **Status:** Working document — primary design reference for development.
> **Last updated:** 2026-12-06
> **Engine:** Unity 6 (6000.6.1f1)

This document is the authoritative source for gameplay and design decisions of
Bystander 404. It distinguishes three statuses:

- **Implemented** — present in the current build. Its testing status should be
  stated separately where relevant.
- **Confirmed (not yet implemented)** — an approved design decision that is not
  yet built.
- **TBD** — still under discussion; not an approved feature.

---

## 1. Game Concept

Bystander 404 is a 3D serious game about cyberbullying and bystander behavior.

The player is always the same **bystander**. Through two consecutive
experiences — a choice-making phase and a parkour phase — the player sees how
online behavior affects others and is prompted to reflect on more responsible
ways to respond to cyberbullying.

Core design ideas:

- Every individual can potentially contribute to, or be harmed by, online
  harassment; the game focuses on the bystander's choices and their
  consequences.
- Players should **experience the consequences** of online behaviors rather
  than simply receive moral instructions.
- The player's choices in the first phase **directly influence the difficulty**
  of the second phase.

**Sensitivity note (confirmed):** the game never labels the player as a
"perpetrator", and failure feedback must not shame or moralise at the player.
The first phase is framed as a bystander decision experience, even where the
available choices include harmful online behaviors.

## 2. Target Audience

The intended players are young adults aged **18–25**. This is the current
design target, not a conclusion validated by user research. The theme remains
cyberbullying and bystander behavior in online social contexts.

## 3. Theoretical Framework

The design draws on two psychological frameworks (confirmed):

- **Dual-Process Theory** — used to describe the contrast between fast,
  intuitive reactions and slower, more deliberate reasoning in bystander
  decisions. The choice phase is untimed so players can deliberate; the design
  does **not** claim to force System 1 (intuitive) processing.
- **Cognitive-Behavioural Therapy (CBT)** — used to explain the links between
  behaviour, cognition, and emotion, and to inform the later reflection design.

**Limits (confirmed):** the game does **not** claim to deliver a complete CBT
intervention, and the untimed choice phase is **not** described as forcing
System 1 responses.

## 4. Overall Game Structure

The game has three parts in sequence:

1. **Phase 1 — Bystander Decision-Making** (choice gate running).
2. **Phase 2 — Victim Perspective — Experiencing the Consequences** (dynamic
   parkour, two-round loop).
3. **Peaceful Room** (calm reflection / object-arrangement task).

Phase 1 and Phase 2 currently share one Unity Scene; transitions are done by
spatial layout, object activation, and camera changes. The Peaceful Room is not
yet implemented, and its scene architecture is still to be decided.

### Phase 1: Bystander Decision-Making

> **Implemented.** The player runs forward automatically along a continuous
> runway and chooses between two doors with the A (left) / D (right) keys.
> There is no timer. This supersedes the earlier "run into a door" description.

Auto-runner flow (confirmed, implemented):

1. The player moves forward automatically along the runway centre; no W input
   is needed.
2. Approaching a gate, the player decelerates and stops at a safe position.
3. On-screen options and an A/D prompt are shown, with no timer.
4. A selects the left door; D selects the right door. The choice locks
   immediately.
5. The player automatically moves to the selected door, passes through it, and
   returns to the runway centre.
6. The player resumes running to the next gate.
7. After all five gates, Phase 1 ends and the game transitions to Phase 2.

Phase 1 has no jumping, gaps, or parkour obstacles; those are reserved for
Phase 2 (manual WASD/Space parkour).

Two-Choice Gate rules (confirmed, implemented):

1. Each gate contains two transparent doors placed side by side; each door
   clearly displays the text of its option.
2. The player completes a choice by physically passing through one door.
3. Each gate records its choice at most once; after one door triggers, the other
   door of the same gate is disabled immediately to prevent duplicate records.
4. The player must pass through one of the two doors to continue; the player
   cannot bypass the choice area by going between the doors or around it.
5. A fall during Phase 1 respawns the player at the most recent saved
   checkpoint; completed choices and the accumulated `HarassmentPressure` are
   preserved.
6. After the player successfully passes a choice gate, that position is
   immediately saved as the next checkpoint.

Choice configuration (confirmed, implemented):

The five behaviour labels and their `HarassmentPressure` deltas are:

- 默不作声 (Stay silent): 0
- 加入转发 (Repost the content): +1
- 一起恶意评论 (Join malicious comments): +1
- 维护反驳 (Defend / challenge the attack): -1
- 直接举报 (Report the content): -1

`HarassmentPressure` is updated as `Mathf.Max(0f, currentPressure + delta)`, so
it never goes below zero. The value is accumulated in the background and is
never displayed to the player.

The five gates pair these options left (A) / right (D) as follows (confirmed,
implemented). The number in parentheses is the `HarassmentPressure` delta.

| Gate   | Left (A)         | Right (D)       |
| ------ | ---------------- | --------------- |
| Gate 1 | 默不作声 (0)      | 加入转发 (+1)    |
| Gate 2 | 一起恶意评论 (+1) | 维护反驳 (-1)    |
| Gate 3 | 直接举报 (-1)     | 默不作声 (0)     |
| Gate 4 | 加入转发 (+1)     | 直接举报 (-1)    |
| Gate 5 | 一起恶意评论 (+1) | 维护反驳 (-1)    |

> **TBD:** the final wording of the five situations shown at the gates. The
> current gate texts are initial examples and may be adjusted later.

**Decision reaction time (confirmed as non-timed):** the game may record how
long a player takes to choose, but this is research telemetry only. It must
**not** become a countdown or a timed challenge.

Checkpoint and fall respawn (Phase 1, implemented):

- Each gate has its own child `Checkpoint` object (auto-wired by `ChoiceGate`).
- After a gate is resolved, that gate's `Checkpoint` becomes the current respawn
  point via `FallRespawn.SetCheckpoint` (no order check in Phase 1).
- Before the first gate, the respawn point is the Phase 1 start position.
- A fall in Phase 1 moves the player back to the current respawn point and
  resets vertical velocity. Completed choices and `HarassmentPressure` are
  preserved, and Phase 1 falls are not counted by the two-round failure system.

### Phase 2: Victim Perspective — Experiencing the Consequences

After Phase 1, the game transitions to the victim parkour **without changing
the player character**. The player regains manual WASD + Space control.

The difficulty of this area is determined by `HarassmentPressure` accumulated
in Phase 1.

**Difficulty design (confirmed):**

- Higher pressure increases obstacle speed.
- Difficulty is capped: even at maximum pressure the route must remain
  reasonably completable.
- Difficulty is an experience design, not a punishment.

**Implemented:** difficulty is applied once when each Phase 2 round begins,
using the current round's `HarassmentPressure` and the stored base speeds. It
is never compounded across frames or rounds.

**Design requirement (not yet proven by testing):** the highest pressure level
must still allow the route to be completed. This is a design goal; whether it
holds for every pressure value still needs playtesting evidence.

**Not implemented (design direction only):** changes to obstacle density or
platform width are not part of the current build.

Phase 2 features (implemented):

- An S-shaped platform route with fixed platforms.
- Five obstacles: three moving hurdles (`Hurdle_1`, `Hurdle_2`, `Hurdle_3`),
  one rotating bar (`RotatingBar`), and one static tall block (`TallBlock`).
- Two checkpoints (`Checkpoint_1`, `Checkpoint_2`) along the route.
- A goal trigger (`Phase2Goal`).

**Checkpoints (implemented):** Phase 2 has two checkpoints whose exact world
positions are configured in the scene and must not be changed without approval.
Activating a checkpoint only advances the respawn point; it does **not** reset
the current round's fall count.

**Goal feedback (current build vs final design):** in the current build,
entering `Phase2Goal` logs "Phase 2 Completed" and shows an in-scene
"Phase 2 Completed" text. The confirmed final design is that success in either
round transitions directly into the Peaceful Room, without a separate
"Phase 2 Completed" page or any extra completion screen; this direct transition
is not yet implemented.

### Two-Round Failure & Retry Loop

**Round switching is implemented; the round-2 harm feedback and the Peaceful
Room transition are confirmed but not yet implemented.**

The victim parkour runs as a two-round loop:

1. Phase 1 → Phase 2 Round 1.
2. Round 1 success (the player reaches `Phase2Goal`) → enter Peaceful Room
   directly, with no extra completion screen.
3. Round 1 accumulates 3 falls → return to Phase 1, clear all five choices and
   `HarassmentPressure`, and re-choose.
4. After re-choosing all five gates → Phase 2 Round 2.
5. Round 2 success (the player reaches `Phase2Goal`) → enter Peaceful Room
   directly.
6. Round 2 accumulates 3 falls → show harm feedback, then enter Peaceful Room.

Rules (confirmed):

- Each round's fall count starts at 0 and is independent of the other round.
- Checkpoint respawn does not reset the round's fall count.
- Success in either round leads directly into the Peaceful Room.
- Failure feedback must not shame the player or define them as a perpetrator.

### Peaceful Room

**Confirmed design direction; not yet implemented.**

After Phase 2 (success in either round, or after the round-2 harm feedback),
the player enters a calm virtual room.

- The room is a relatively peaceful environment that contrasts with the tense
  parkour.
- The player chooses objects from a limited thematic pool and places them in
  the room.
- The player may attach short text notes to placed objects.
- The room-building task is positioned as **exploratory qualitative research
  material**.

**Limits (confirmed):** the room-building task is **not** described as a
psychological diagnosis or as a validated projective test. The qualitative
coding method has **not** been decided; the team will later review relevant
literature and coding approaches, then use AI assistance to form the final
coding scheme. Do **not** invent coding dimensions or inference rules now.

## 5. Gameplay Flow

```mermaid
flowchart TD
    A[Start Screen] --> B[Phase 1: Bystander Decision-Making]
    B --> C[Record 5 choices and compute HarassmentPressure]
    C --> D[Phase 2 Round 1: Victim Perspective]
    D --> E{Outcome}
    E -- "Success (reached Phase2Goal)" --> F[Peaceful Room]
    E -- "3 falls" --> H[Return to Phase 1: clear choices and pressure]
    H --> I[Phase 1: re-choose all five gates]
    I --> J[Phase 2 Round 2: Victim Perspective]
    J --> K{Outcome}
    K -- "Success (reached Phase2Goal)" --> F
    K -- "3 falls" --> L[Show harm feedback]
    L --> F
```

## 6. Technical Design Principles

- Phase 1 and Phase 2 are temporarily placed in the **same Unity Scene**; the
  transitions are achieved through spatial layout, object activation, and
  camera changes. The Peaceful Room scene architecture is **TBD**.
- Phase 1 needs a **unified choice-recording mechanism**.
- Choice recording and difficulty calculation must be **decoupled**; do not put
  all logic into a single script.
- `HarassmentPressure` is the core data shared between Phase 1 and Phase 2.
- Difficulty calculation must be **tunable** for easy testing and later
  adjustment.
- Difficulty must be applied **once** when each Phase 2 round begins, never per
  frame, so speeds never compound across rounds.
- Difficulty must have an **upper bound**; maximum pressure must still be
  completable.
- All important gameplay values should have clear **Inspector configuration
  entries**; avoid hardcoding values whenever possible.
- Telemetry and qualitative data collection must be **decoupled** from core
  gameplay logic.
- Prioritize a stable, playable base experience first; add visual effects and
  complex mechanics incrementally.

## 7. Development Scope and Priorities

### Implemented (current build)

- Third-person player movement and camera follow.
- Phase 1 auto-runner and Two-Choice Gate system with A/D selection.
- Player choice recording and `HarassmentPressure` calculation.
- Phase 2 victim parkour (S-shaped route, five obstacles, two checkpoints,
  goal trigger).
- Pressure-based obstacle speed scaling with an upper bound.
- Two-round failure & retry loop (round switching implemented).
- Start Screen, Phase 1 choice HUD, and Phase 2 basic HUD.

### Next priorities

1. Peaceful Room environment and object-arrangement interaction.
2. Round-2 harm feedback and the Peaceful Room transition (M7.4).
3. Research and evaluation integration (scales and telemetry).

### Not implemented for now

- The full Peaceful Room interaction system.
- Formal psychological assessment administration.
- Final endings and complex narrative.
- Online data collection or user account systems.

## 8. Code Transparency and Learning

The team must be able to understand and explain all C# code. Follow these rules
strictly:

1. Do not generate large batches of C# scripts at once. Develop in small,
   functional steps; finish one clear feature module before continuing.
2. Each script must have a clear, single responsibility. Avoid unnecessary
   abstraction, complex design patterns, and over-engineering.
3. After creating or modifying any C# script, explain to the developer: its
   purpose, where it is attached, component dependencies, important variables,
   core methods, when it executes, and its relationships with other scripts.
4. Add XML summary comments to important classes and methods, and comments for
   non-obvious logic. Do not comment for the sake of commenting, and do not
   comment every line.
5. Prefer clear, basic, easy-to-understand Unity C#. Choose implementations the
   developer can learn and explain.
6. Do not use complex syntax or hard-to-understand tricks just to shorten code.
7. Every time a script is added or modified, update
   `Documentation/CodeGuide.md` in the same task.
8. `CodeGuide.md` must record:
   - Script file path and responsibility;
   - Required GameObjects and Unity Components;
   - Important variables and Inspector configuration;
   - Core methods and how they work;
   - Execution flow and call relationships;
   - Dependencies on other scripts;
   - How to test the feature;
   - Common errors and how to troubleshoot them.
9. After each code task, check the Unity Console for compilation errors and
   report the result. Do not claim a feature works without verification.
10. Do not delete, rewrite, or heavily modify existing scripts without
    explaining the reason and impact first.
11. When multiple implementations are possible, prefer the one that is
    simplest, easiest to debug, and easiest to explain to the course instructor,
    and explain that choice.

The goal of this project is not only a playable game, but also a codebase whose
core code the developer can fully understand and explain.

## 9. Research & Evaluation Plan

**This section records the evaluation plan. Nothing here is implemented yet.**

### Psychometric scales under consideration

- Interpersonal Reactivity Index (IRI).
- Positive and Negative Affect Schedule (PANAS).
- A bystander intervention efficacy scale.

**Limits (confirmed):** do **not** invent scale items, scoring rules, or
authorization information. Exact versions, administration timing, scoring, and
licensing must be confirmed from authoritative sources before use.

### Game telemetry (planned)

- Choice reaction time in Phase 1.
- Object preferences in the Peaceful Room.
- Retry counts and round completion.

### Qualitative material

- The Peaceful Room object-arrangement task serves as exploratory qualitative
  research material.
- The qualitative coding method is **TBD**; the team will review relevant
  literature and coding approaches before forming a final scheme (with AI
  assistance).

## 10. Important Instructions

- Use this document as the design basis for subsequent development.
- Distinguish **Implemented**, **Confirmed (not yet implemented)**, and **TBD**.
- Do not change the core gameplay of the Two-Choice Gates without approval.
- Do not turn the Two-Choice Gates into a popup questionnaire, a branching path,
  or ordinary selection buttons.
- Do not design the bystander and the victim as two different player
  characters.
- Do not claim the game delivers a complete CBT intervention.
- Do not describe the untimed choice phase as forcing System 1 processing.
- Do not describe the Peaceful Room task as a diagnosis or a validated
  projective test.
- Do not invent psychological scale items, scoring rules, or authorization.
- Mark any undecided Phase 2 or Peaceful Room content clearly as **TBD**.
- Keep this document in clear English so Codex can read and execute it later.

## 11. Open Questions / Items for Confirmation

- Final set and wording of the five Two-Choice Gate situations and options.
- Whether an independent manual Restart button is still wanted, or whether the
  Start Screen and the two-round loop fully cover restarting.
- Concrete `HarassmentPressure` difficulty thresholds and the exact upper-bound
  speed values to document.
- Peaceful Room object pool contents and placement interaction specification.
- Exact versions, administration, scoring, and authorization of the
  psychometric scales.
- Telemetry data points, storage, consent, and privacy handling.
- The qualitative coding method for the Peaceful Room task.
