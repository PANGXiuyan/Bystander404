# Bystander 404 — Game Design Document

> **Status:** Working document — primary design reference for development.
> **Last updated:** 2026-12-05
> **Engine:** Unity 6 (6000.6.1f1)

This document is the authoritative source for gameplay and design decisions of
Bystander 404. It distinguishes **confirmed** design decisions from ideas that
are still **to be discussed (TBD)**. Proposed ideas are not approved features
until they are explicitly confirmed.

---

## 1. Game Concept

Bystander 404 is a 3D serious game about cyberbullying.

The player is always the same **bystander**. By experiencing two perspectives in
sequence — first the **perpetrator** perspective, then the **victim**
perspective — the player understands how online behavior affects others, and is
prompted to make more responsible choices when facing cyberbullying situations.

Core design ideas:

- Every individual can potentially become a perpetrator or a victim of
  cyberbullying.
- Players should **experience the consequences** of online behaviors rather
  than simply receive moral instructions.
- The player's choices in the perpetrator phase **directly influence the
  difficulty** of the victim phase.

---

## 2. Overall Game Structure

The game has two phases.

### Phase 1: Parkour Experience

Phase 1 is the current development priority. It contains two consecutive areas
that take place in the **same Unity Scene**.

#### Part A: Perpetrator Perspective — Choice Gate Running

> **Updated in Milestone 3.1 (confirmed):** Phase 1 no longer uses manual
> running into doors. The player now runs forward automatically and chooses
> with the A (left) / D (right) keys. This supersedes the earlier "run into a
> door" description below.

Phase 1 auto-runner flow (confirmed):

1. The player moves forward automatically along the centre of a continuous
   runway; no W input is needed.
2. Approaching a gate, the player decelerates and stops at a safe position.
3. On-screen options and an A/D prompt are shown, with no timer.
4. A selects the left door; D selects the right door. The choice locks
   immediately.
5. The player automatically moves to the selected door, passes through it, and
   returns to the runway centre.
6. The player resumes running to the next gate.
7. After all five gates, Phase 1 ends.

**Implementation status:** Implemented in Milestone 3.1. The five gates are
functional: A/D choice, full pass-through, return to centre, choice recording,
and HarassmentPressure accumulation are all working.

Phase 1 has no jumping, gaps, or parkour obstacles; those are reserved for
Phase 2 (manual WASD/Space parkour). The five gates, social media panels,
ChoiceRecorder, and HarassmentPressure are unchanged.

The player moves forward along one continuous 3D parkour path.

The path contains multiple **Two-Choice Gates** in sequence. Each gate
represents a cyberbullying-related situation, and its two side-by-side doors
represent two different behavior choices.

The player makes a choice by **running into one of the two doors**.

Requirements (confirmed):

- Each gate contains two transparent doors placed side by side.
- Each door clearly displays the text of its option.
- The player completes a choice by physically running through one door.
- The system automatically records the player's choice.
- Each gate triggers its choice at most once.
- After a choice, the player keeps running forward and reaches the next gate.
- Multiple gates are arranged in sequence on one continuous path.
- Choosing does **not** use a traditional questionnaire popup, and the player
  does not stop to click an answer.

Two-Choice Gate interaction rules (confirmed):

1. When the player enters the trigger area of the left or right transparent
   door, the corresponding choice is recorded immediately.
2. Each gate records its choice at most once. Once one door triggers, the other
   door of the same gate is disabled immediately to prevent duplicate records.
3. The player must pass through one of the two doors to continue; the player
   cannot bypass the choice area by going between the doors or around it.
4. When the player falls during the parkour, the player automatically respawns
   at the most recent saved checkpoint; completed choices and the accumulated
   `HarassmentPressure` are preserved.
5. After the player successfully passes a choice gate, that position is
   immediately saved as the new checkpoint.
6. Manual Restart is a separate, non-parkour action and is defined in the
   "Checkpoint, Respawn, and Restart" section below; it restarts from the
   Phase 1 start, not from a checkpoint.

Checkpoint, Respawn, and Restart (confirmed):

- **Fall Respawn:** When the player falls during the parkour, the player
  automatically returns to the most recently saved checkpoint. Completed choice
  records and the accumulated `HarassmentPressure` must be preserved. The player
  does not need to redo choice gates that were already passed.
- **Checkpoint:** After the player successfully passes a choice gate, that
  position is immediately saved as the new checkpoint. Later falls respawn from
  the most recently saved checkpoint.
- **Manual Restart:** The game UI provides an independent Restart button placed
  in the top-left or top-right corner of the screen. Restart is not part of the
  parkour route interactions. After the player clicks it, a confirmation prompt
  is shown first to prevent accidental triggers. After the player confirms, the
  game restarts from the start of Phase 1, replays all choices, clears the
  previous choice records, and resets `HarassmentPressure` to its initial value.

Choice gate configuration (confirmed):

The five official behavior labels and their `HarassmentPressure` deltas are:

- 默不作声 (Stay silent): 0
- 加入转发 (Repost the content): +1
- 一起恶意评论 (Join malicious comments): +1
- 维护反驳 (Defend / challenge the attack): -1
- 直接举报 (Report the content): -1

`HarassmentPressure` is updated as `Mathf.Max(0f, currentPressure + delta)`,
so it never goes below zero. The value is accumulated in the background and is
never displayed to the player.

Checkpoint positions (world Z, just after each gate on the platform): CP1 = 2,
CP2 = 16, CP3 = 42, CP4 = 56, CP5 = 70. Each checkpoint is saved the moment the
player passes through the corresponding gate.

Preliminary example situations (these are initial examples and may be adjusted
later):

1. Seeing an unverified negative message: **forward the rumor** / **do not
   spread it**.
2. Seeing mocking comments about someone: **join the mockery** / **stop the
   attack**.
3. Seeing someone's private screenshots shared: **spread them further** /
   **report the content**.
4. Seeing a victim ask for help: **dismiss it as overreacting** / **express
   support**.

#### Part B: Victim Perspective — Dynamic Parkour

After the player finishes all choice gates, the game transitions to the victim
perspective **without changing the player character**.

The player still controls the same character, but enters a new parkour
environment. The difficulty of this area is determined by the choices made in
Part A.

Initial variable (confirmed):

- `HarassmentPressure`

The system updates this variable based on the player's choices, and uses its
value to determine difficulty when the player enters the victim parkour area.

Difficulty mainly affects:

- **Obstacle density** — number and density of obstacles.
- **Platform width** — width of platforms and safe areas.
- **Obstacle speed** — movement speed of obstacles.

Behaviors that spread content or attack others **increase** the pressure value;
behaviors that refuse to spread or stop an attack **decrease** it.

Concrete values and difficulty thresholds are **not fixed yet**; they will be
tuned through playtesting.

Core requirement (confirmed): different choice combinations must produce a
**perceivable** difference in parkour difficulty.

### Phase 2: Peaceful Room

After finishing the victim parkour, the player enters a warm, calm room.

The details of Phase 2 are **TBD**. Only the following design directions are
recorded:

- The room should contrast visually with the tense parkour environment before
  it.
- Interactions may be carried by a phone, diary, computer, or other room
  objects.
- A psychological assessment scale may be naturally integrated into the room.
- The player may face cyberbullying-related situations again and respond.

Do **not** design a full story, assessment scale, or interaction system for
Phase 2 yet, and do **not** implement it early.

---

## 3. Gameplay Flow

```mermaid
flowchart LR
    A[Main Menu] --> B["Perpetrator Choice Gate Running"]
    B --> C[Record Player Choices]
    C --> D[Calculate HarassmentPressure]
    D --> E[Transition to Victim Perspective]
    E --> F[Dynamic Victim Parkour]
    F --> G[Peaceful Room]
    G --> H["Phase 2 - To Be Designed"]
```

---

## 4. Technical Design Principles

- The two Phase 1 areas are temporarily placed in the **same Unity Scene**;
  the transition is achieved through spatial layout, environment, and camera
  changes.
- Phase 1 needs a **unified choice-recording mechanism**.
- Choice recording and difficulty calculation must be **decoupled**; do not put
  all logic into a single script.
- `HarassmentPressure` is the core data shared between Phase 1 and Phase 2.
- Difficulty calculation must be **tunable** for easy testing and later
  adjustment.
- All important gameplay values should have clear **Inspector configuration
  entries**; avoid hardcoding values whenever possible.
- Prioritize a stable, playable base experience first; add visual effects and
  complex mechanics incrementally.

---

## 5. Development Scope and Priorities

### Current Development Priority: Phase 1

Implement first, in order of priority:

1. Third-person player movement and camera follow.
2. Continuous parkour path and basic platforms.
3. Two-Choice Gate system.
4. Player choice recording.
5. `HarassmentPressure` calculation.
6. Victim parkour area.
7. Dynamic parkour difficulty based on choices.
8. Phase 1 ending and a reserved entry point for Phase 2.

Not implemented for now:

- Full Phase 2 interactions.
- Formal psychological assessment system.
- Final endings and complex narrative.
- Online data collection or user account systems.

---

## 6. Code Transparency and Learning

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

---

## 7. Important Instructions

- Use this document as the design basis for subsequent Phase 1 development.
- Distinguish **confirmed** design from **TBD** design.
- Do not change the core gameplay of the Two-Choice Gates without approval.
- Do not turn the Two-Choice Gates into a popup questionnaire, a branching path,
  or ordinary selection buttons.
- Do not design the perpetrator and the victim as two different player
  characters.
- Mark any undecided Phase 2 content clearly as **TBD**.
- Keep this document in clear English so Codex can read and execute it later.

---

## 8. Open Questions / Items for Confirmation

- Final set and wording of the Two-Choice Gate situations and options.
- Concrete `HarassmentPressure` values, scoring rules per choice, and difficulty
  thresholds.
- Exact mechanics for the Phase 1 to Phase 2 transition.
- Full design of the Peaceful Room (Phase 2) interactions and any psychological
  assessment content.

