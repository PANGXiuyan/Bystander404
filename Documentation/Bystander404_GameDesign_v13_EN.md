# Bystander 404 — Game Design Document

> **Version:** v13  
> **Status:** Team-confirmed working baseline — the single authoritative design reference for the parkour project.  
> **Last updated:** 2026-12-08  
> **Engine:** Unity 6 (6000.6.1f1) / URP 17.6.0 / Input System 1.20.0 / ProBuilder 6.1.4  
> **Revises:** `Bystander404_GameDesign_v12_EN.md`. This version records the team decisions made on 2026-12-08, and absorbs verified engineering conventions plus proposed (unconfirmed) engineering constraints from the `docs/gamedesign-v11` work.

This document defines the approved gameplay direction and the engineering constraints for Bystander 404. It is intended to be the single design reference used by the team and by Codex during implementation. Version 13 records the team's 2026-12-08 decisions about the separate Stage 3 Unity project, Round 2 text feedback, Stage 1/Stage 2 lighting, and the current playtested Stage 2 difficulty baselines.

## Status vocabulary

- **Implemented** — present in the current Unity project. This status does not automatically mean that the feature has passed playtesting.
- **Pending engineering verification** — described in the project documentation or prior implementation report, but the current code, scene, or runtime behavior must be checked before relying on it.
- **Confirmed (not yet implemented)** — an approved design decision that still needs to be built.
- **TBD** — not yet decided. Do not invent or implement a solution without team approval.

A design statement is not evidence that a feature exists in the build. Implementation status and playtest status must be reported separately.

Where a feature was directly inspected in the code or scene, the evidence is cited inline as `[verified: file:line]`. A `[verified]` marker means the cited file/line was checked; it does not by itself confirm playtest behaviour.

---

## 1. Game Concept

Bystander 404 is a 3D serious game about cyberbullying and bystander behavior in online social contexts.

The player remains the **same bystander throughout the game**. Across three connected stages, the player makes bystander decisions, experiences the consequences associated with those decisions, and then reorganises and expresses their understanding of the event.

The three stages are narratively connected rather than three unrelated mini-games:

1. **Stage 1 — “What did I do?”** Bystander decision-making.
2. **Stage 2 — “What did my choice cause?”** Experiencing the consequences of bystander choices.
3. **Stage 3 — “How do I understand this?”** Reorganising the event in a 2D digital sandbox.

Core design principles:

- Any individual may contribute to or be harmed by online harassment. The game focuses on the bystander's choices and the consequences associated with them.
- Players should encounter the consequences of online behavior through gameplay rather than receive only direct moral instructions.
- Choices made in Stage 1 directly influence the difficulty of Stage 2.
- The player is not assigned a separate “perpetrator” or “victim” character role. The player remains the same bystander across all stages.

**Sensitivity requirement:** The game must never label the player as a perpetrator. Failure feedback must not shame, blame, or moralise at the player. Harmful options in Stage 1 are presented as possible bystander responses, not as an identity assigned to the player.

## 2. Target Audience

The intended audience is young adults aged **18–25**. This is the current design target, not a conclusion validated by user research. The game addresses cyberbullying and bystander behavior in online social contexts.

## 3. Theoretical Framework and Limits

The design draws on two psychological frameworks:

- **Dual-Process Theory** — used to discuss the contrast between fast, intuitive reactions and slower, more deliberate reasoning in bystander decisions. Stage 1 is untimed so players can deliberate. The game does **not** claim to force System 1 processing.
- **Cognitive-Behavioural Therapy (CBT)** — used as a conceptual reference for the relationships among behavior, cognition, and emotion, and to inform the later reflection design.

The game does **not** claim to deliver a complete CBT intervention. The game is an educational and exploratory experience, not a clinical treatment or diagnostic instrument.

## 4. Overall Game Structure

The game has three stages in sequence:

1. **Stage 1 — Bystander Decision-Making:** an auto-runner with five two-choice gates.
2. **Stage 2 — Experiencing the Consequences of Bystander Choices:** a dynamic parkour route with a two-round failure-and-retry loop.
3. **Stage 3 — Digital Sandbox:** a full-screen 2D scrapbook-style object-arrangement task.

Stage 1 and Stage 2 currently share one Unity Scene, `SampleScene`. Their transition is handled through spatial layout, object activation, and camera changes. **Stage 3 is being developed in a separate Unity project**, independent of the Stage 1/Stage 2 parkour project. The two projects will be integrated later. This separation is intended to let the two development tracks proceed without interfering with one another. The exact integration method (for example, how the projects will be combined into one deliverable) remains **TBD** and must be planned before integration; do not assume a scene-loading or asset-merging approach in advance.

### 4.1 Stage 1 — Bystander Decision-Making

**Current gameplay (implemented; presentation update confirmed but not yet implemented):** The player moves forward automatically along a continuous runway and makes five binary choices using A (left) and D (right). There is no countdown or decision timer.

#### Auto-runner flow

1. The player moves forward automatically along the runway centre. No W input is required.
2. When approaching a gate, the player decelerates and stops at a safe position before it. The current design value is `stopDistance = 2.5`.
3. The two option cards and the A/D prompt are presented. The player has no time limit.
4. A selects the left option; D selects the right option. The selection locks immediately.
5. `Phase1AutoRunner` moves the player laterally to the selected route centre (`doorX = ±1.95`, `lateralSpeed = 3` in the current design), passes the player through the corresponding gate trigger, and returns the player to the runway centre.
6. The player resumes automatic forward movement toward the next gate.
7. After all five gates have been resolved, Stage 1 transitions to Stage 2.

A/D is a binary choice input, not free character steering. The lateral movement is handled by `Phase1AutoRunner`.

#### Two-choice gate: final visual and physical design

**Confirmed design:** The visible glass/door appearance is removed. Each gate should look like **two standalone Chinese-language options**, presented on flat 2D option-card/sign graphics above the left and right choice lanes. The player should not visually perceive a conventional door or doorway.

The physical gate mechanism remains underneath the presentation:

- The hidden gate structure or its trigger logic still provides the physical detection used by the existing choice system.
- The option cards are visual information carriers only. They do not replace the gate trigger or create a third interaction method.
- The left and right cards must align with the existing left and right route/trigger centres. Use the current `doorX` values and inspect the scene before positioning the cards. The current design target is `x = -1.95` for the left option and `x = +1.95` for the right option; do not move the runner targets or gate triggers merely to fit the artwork. `doorX = 1.95` is verified in code `[verified: Phase1AutoRunner.cs:25]`, and the existing door/trigger centres sit at `x = ±1.95`; the 2D option cards themselves are not yet implemented (M2), so this x position is a confirmed design target aligned with the existing geometry, not yet an implemented scene object.
- The text on the cards is the primary display of the two Chinese options. The HUD should retain only supporting information such as the A/D prompt, current gate/progress, and the recorded selection. Do not duplicate the full option wording in the HUD.
- The visible door/glass Renderer may be hidden, but the GameObject or component responsible for the gate's trigger detection must remain active.
- Do not leave an invisible solid wall or blocking Collider in the player's path. If visual and trigger components currently share a GameObject, inspect the hierarchy and separate or selectively disable only the visual/blocking component while preserving the required trigger behavior.
- Each gate must still resolve exactly once. After one side triggers, the other side must be disabled for that gate.

**Important implementation distinction:** “Hide the door” means remove its visible appearance, not remove the underlying choice trigger. Do not disable an entire gate GameObject if doing so would disable its trigger. Do not solve the visual change by leaving an invisible solid Collider that blocks the player.

#### Choice rules

1. Each gate presents exactly two options: a left option (A) and a right option (D).
2. A choice is completed when the player is routed through the corresponding physical trigger area.
3. Each gate records at most one choice. Once one side has triggered, the other side of that gate is disabled immediately to prevent duplicate records.
4. The player cannot bypass the choice area by moving between or around the two options.
5. A fall during Stage 1 respawns the player at the most recently saved checkpoint. Previously completed choices and the current `HarassmentPressure` are preserved.
6. After a gate is successfully resolved, its checkpoint becomes the current Stage 1 respawn point.
7. Stage 1 has no jumping, gaps, or parkour obstacles. Manual WASD/Space parkour is reserved for Stage 2.

#### Choice configuration

The five behavior options and their `HarassmentPressure` deltas are:

| Option | English description | `HarassmentPressure` delta |
|---|---|---:|
| 默不作声 | Stay silent | 0 |
| 加入转发 | Repost the content | +1 |
| 一起恶意评论 | Join malicious comments | +1 |
| 维护反驳 | Defend / challenge the attack | -1 |
| 直接举报 | Report the content | -1 |

`HarassmentPressure` is accumulated in the background and is never displayed as a score to the player. A choice update cannot reduce the value below zero.

The five gates pair the options left (A) and right (D) as follows:

| Gate | Current z position | Left (A) | Right (D) |
|---|---:|---|---|
| Gate 1 | 0 | 默不作声 (0) | 加入转发 (+1) |
| Gate 2 | 14 | 一起恶意评论 (+1) | 维护反驳 (-1) |
| Gate 3 | 40 | 直接举报 (-1) | 默不作声 (0) |
| Gate 4 | 54 | 加入转发 (+1) | 直接举报 (-1) |
| Gate 5 | 68 | 一起恶意评论 (+1) | 维护反驳 (-1) |

The final wording of the five situational prompts remains **TBD**. The behavior options and their deltas above are confirmed; do not change them without approval.

#### `HarassmentPressure` range and implementation status

- The initial value is `0`.
- The normal playable maximum is **4**. There are four gates with a `+1` option, and the fifth gate cannot contribute more than the four positive increments already available.
- A value of **5** is reserved for an injected boundary-test case. It is not reachable through normal player choices.
- `ChoiceRecorder.RecordChoice()` applies an explicit lower and upper clamp, equivalent to `Mathf.Clamp(currentPressure + delta, 0f, 4f)`, so normal gameplay is constrained to `0–4`.
- The boundary value `5` is injected through `ChoiceRecorder.SetPressureForTesting(5)`, which is compiled only under `#if UNITY_EDITOR` and is not part of the normal player-facing flow.

#### Decision reaction time

The system may record how long a player takes to make a choice. This is research telemetry only. It must never become a countdown, timer, or timed challenge.

#### Stage 1 checkpoints and fall respawn

- Each gate has its own child `Checkpoint` object, currently auto-wired by `ChoiceGate`.
- After a gate is resolved, its `Checkpoint` becomes the current respawn point through `FallRespawn.SetCheckpoint`.
- Before the first gate, the respawn point is the Stage 1 start position.
- A Stage 1 fall returns the player to the latest checkpoint and resets vertical velocity.
- Stage 1 falls do not count toward the two-round Stage 2 failure system.

#### Stage 1 lighting and sound design

**Confirmed design (not yet implemented): sensor-activated streetlights.** Each choice location is associated with a streetlight. As the player approaches a choice location, the corresponding light is activated, creating the feeling of a motion-sensor streetlight turning on. The activation is accompanied by a short, distinct light-switch click sound. The light should help draw attention to the upcoming choice location.

The exact trigger distance, light intensity, colour, fade timing, and audio asset are implementation/art details to be tuned during development. Do not add a countdown or timed decision mechanic.

### 4.2 Stage 2 — Experiencing the Consequences of Bystander Choices

**Naming and framing:** This is the official Stage 2 title. Avoid using “Victim Perspective” as the formal stage name. The player does not become a different victim character, and the game does not reproduce the full lived experience of a real cyberbullying victim. Stage 2 lets the same bystander experience gameplay consequences associated with earlier choices.

After Stage 1, the player transitions into the parkour route without changing the player character. The player regains manual WASD + Space control.

The route difficulty is determined by the `HarassmentPressure` accumulated in the current Stage 1 run.

#### Difficulty design

- Higher `HarassmentPressure` increases the speed of pressure-driven moving obstacles.
- Higher `HarassmentPressure` also increases the **visible size of only the three moving hurdles**: `Hurdle_1`, `Hurdle_2`, and `Hurdle_3`.
- The rotating bar and static tall block are **not** included in size scaling.
- No platform width, platform position, route layout, obstacle density, checkpoint position, or goal position may be changed as part of this difficulty system.
- Difficulty is capped and must remain reasonably completable at the maximum supported test value.
- Difficulty is an experience-design mechanism, not a punishment.

#### Stage 2 lighting and sound design

**Confirmed design (not yet implemented): a continuous, limited-area follow spotlight.** During Stage 2, a spotlight follows the player character as the same bystander experiences the consequences of earlier choices. The illuminated area is intentionally limited, like a theatrical follow spot, so only part of the surrounding route is lit at a time. This creates a contrast with the sensor-activated streetlights in Stage 1. No lighting-activation sound effect or other spotlight sound effect is used in Stage 2.

The player character remains the same character; this lighting description does not create a separate victim character or change the formal Stage 2 framing. Exact spotlight range, intensity, movement smoothing, and lighting implementation are art/engineering details to be tuned without changing the protected route or gameplay geometry.

#### Confirmed difficulty formulas

Let `p` be the `HarassmentPressure` value used for the current Stage 2 run.

| Quantity | Formula | Normal maximum (`p = 4`) | Injected test value (`p = 5`) |
|---|---|---:|---:|
| Moving-obstacle speed multiplier | `1 + 0.10 × p` | 1.40× | 1.50× |
| Hurdle visual-size multiplier | `min(1 + 0.06 × p, 1.30)` | 1.24× | 1.30× |

The speed coefficient for `Hurdle_1`, `Hurdle_2`, and `Hurdle_3` is **0.10 per pressure point**. The previously reported `Hurdle_3` coefficient discrepancy has been resolved in the current implementation. Pressure-driven speed scaling affects the three moving hurdles and the rotating bar; the rotating bar's **size must never be scaled**.

**Current approved base values in the parkour project (updated 2026-12-08):**

| Object | Base speed / rotation speed | Visual baseline local scale |
|---|---:|---:|
| `Hurdle_1` | 2.6 | `(1.15, 1.15, 1.15)` |
| `Hurdle_2` | 2.4 | `(1.15, 1.15, 1.15)` |
| `Hurdle_3` | 2.9 | `(1.15, 1.15, 1.15)` |
| `RotatingBar` | 60°/s | Not scaled |
| `TallBlock` | Static | Not scaled |

The three Hurdle base speeds are stored in `Phase2Difficulty.cs` and mirrored in their scene Inspector values. The `RotatingBar` base rotation speed is likewise stored in `Phase2Difficulty.cs` and mirrored in the scene. The Visual baseline scales are stored in `SampleScene` and captured by `Phase2Difficulty.Awake()`. These are the current playtested design baselines; do not change them casually. Any later tuning should be based on observed playtest problems and documented as a deliberate revision.

#### Visual scaling whitelist and Collider protection — Option A

**Confirmed design: Option A — scale only the visual representations of the three moving hurdles.**

1. Only the `Visual` child of each of `Hurdle_1`, `Hurdle_2`, and `Hurdle_3` may receive the visual-size multiplier.
2. `RotatingBar` and `TallBlock` must not be size-scaled.
3. Do not scale the root GameObjects of `Hurdle_1/2/3` to implement this feature.
4. Do not change the size, shape, centre, position, or layer of any existing Collider, trigger, or other gameplay detection component.
5. The `Visual` child used for scaling must be a visual-only hierarchy and must not contain a Collider that would be unintentionally scaled. Inspect the current hierarchy before adding or moving components. If the required `Visual` children do not exist yet, create them only after a read-only hierarchy audit and a scoped implementation plan.
6. Derive the visible scale uniformly on all three local axes from the stored baseline local scale for each round. Do not multiply the already-scaled value repeatedly. Restore the baseline before recalculating a new round.
7. Apply the difficulty update once at the start of each Stage 2 round, never every frame. Recompute all values from their stored base values so difficulty does not compound across frames or rounds.

**Fairness check:** Because the visible hurdle grows while its Collider remains unchanged, the visual boundary and collision boundary may not perfectly match. Test this deliberately at pressure values `0`, `2`, `4`, and injected test value `5`. The enlarged appearance must not mislead players into believing that a non-colliding visual extension is a solid obstacle or that a visible obstacle area is safe to pass through. If the mismatch is confusing, propose a smaller visual-size coefficient for team approval; do not silently resize the Collider.

#### Difficulty implementation status

- **Implemented and manually playtested:** pressure-based speed scaling for `Hurdle_1`, `Hurdle_2`, `Hurdle_3`, and `RotatingBar`, applied once at the start of each Stage 2 round and recalculated from stored base speeds.
- **Implemented and manually playtested:** pressure-based visual-size scaling on the `Visual` children of the three moving hurdles only. `Phase2Difficulty.Awake()` captures the scene baseline scale, and each round calculates from that baseline rather than accumulating scale.
- **Implemented:** normal `HarassmentPressure` is constrained to `0–4`; pressure `5` is a development-only boundary-test value and is not reachable through normal player choices. Routine playtesting does not require a pressure-5 test.
- **Current playtested base values:** `Hurdle_1=2.6`, `Hurdle_2=2.4`, `Hurdle_3=2.9`, `RotatingBar=60°/s`; all three Hurdle Visual baseline scales are `(1.15, 1.15, 1.15)`.
- **Fairness note:** Visual scaling intentionally does not change the existing Colliders. The visual/collision boundary difference must remain part of playtesting; if it causes misleading collisions, propose a design adjustment rather than silently changing Collider geometry.
- **Not part of this system:** obstacle density changes, platform-width changes, route-layout changes, or size scaling of `RotatingBar` and `TallBlock`.

#### Current Stage 2 route

The current route is an S-shaped sequence of fixed platforms. The existing route and object positions are protected and must not be changed without approval.

Current documented features:

- Twelve fixed platforms in the S-shaped route.
- Five obstacles: three moving hurdles (`Hurdle_1`, base speed 2.6; `Hurdle_2`, base speed 2.4; `Hurdle_3`, base speed 2.9), one rotating bar (`RotatingBar`, documented as 6 m long at `z = 25`, with a 60°/s base rotation speed), and one static tall block (`TallBlock`, documented as 3 × 4 × 1 m at `z = 64`). The three Hurdle Visual children each have a baseline local scale of `(1.15, 1.15, 1.15)`.
- Two checkpoints: `Checkpoint_1` near `z = 33` and `Checkpoint_2` near `z = 73.5`.
- A goal trigger: `Phase2Goal` near `z = 110`.

These values describe the current design documentation. Before modifying the scene, verify the actual Inspector values and scene transforms. Do not move checkpoints, platforms, obstacles, or the goal merely to make art placement easier.

#### Stage 2 checkpoints and goal

- Stage 2 has two checkpoints whose exact world positions are configured in the scene and must not be changed without approval.
- Activating a checkpoint advances the respawn point only. It does **not** reset the current round's fall count.
- Reaching `Phase2Goal` is a successful Stage 2 completion. In the final flow, success in either round transitions directly to Stage 3. The old in-scene “Phase 2 Completed” text is not a separate final completion page and should not remain as an extra step in the final flow.

### 4.3 Two-Round Failure and Retry Loop

**Round switching is implemented.** The Round 2 failure feedback and the Stage 3 transitions are confirmed but not yet implemented.

The flow is:

1. Stage 1 → Stage 2 Round 1.
2. If Round 1 reaches `Phase2Goal`, transition directly to Stage 3.
3. If Round 1 accumulates **3 falls**, archive the Round 1 choice record, return to Stage 1, reset the current choice set and `HarassmentPressure`, and ask the player to make all five choices again.
4. After the five new choices, enter Stage 2 Round 2.
5. If Round 2 reaches `Phase2Goal`, transition directly to Stage 3.
6. If Round 2 accumulates **3 falls**, display one short text message as a brief harm/consequence feedback beat, then enter Stage 3. This is a simple in-game text display, not a long narrative, multi-screen sequence, or separate questionnaire.

Rules:

- Each Stage 2 round begins with a fall count of `0`.
- Fall counts are independent between rounds.
- Checkpoint respawn does not reset the current round's fall count.
- Stage 1 falls do not count toward the Stage 2 round failure limit.
- Success in either round leads directly to Stage 3.
- Round 2 failure also leads to Stage 3 after the harm feedback; it does not create a third parkour round.
- Failure feedback must not shame the player or define the player as a perpetrator.
- The feedback format is confirmed as a brief text message. The exact sentence remains **TBD** and requires team wording approval.
- The message should appear after the third Round 2 fall and before the transition to Stage 3; its display duration and transition trigger are implementation details to be specified in the engineering plan.

#### Round 1 choice-history preservation

**Confirmed (not yet implemented):** The first set of choices must not be lost when `ChoiceRecorder.ResetAll()` prepares Stage 1 for Round 2.

- `ChoiceRecorder` may continue to represent the **current** Stage 1 choice set and current `HarassmentPressure`.
- Before clearing the current set after a Round 1 failure, archive a snapshot into a session-level `RoundHistory` record or an equivalent structure. If Round 1 succeeds, archive its choices and successful outcome before transitioning to Stage 3.
- The archived snapshot should preserve the round number, the five gate choices, the resulting `HarassmentPressure`, and the round outcome (for example, Round 1 failure after three falls).
- Resetting the current recorder for Round 2 must not erase the archived Round 1 snapshot.
- Archive Round 2's choices and outcome as well when the session reaches its final outcome.
- Round 2 choices are made immediately after a Round 1 failure. This loop is a **difficulty-relief mechanism**, not a repeated-measures experiment. Round 2 choices must not be analysed as if they were equivalent to Round 1 choices.

**Storage boundary:** The archive is a session-level in-memory record unless and until persistent storage is separately approved. The current project has been documented as using `Debug.Log` only, with no persistent file or JSON export. Do not add `PlayerPrefs`, file writing, cloud upload, or other persistence as part of this task without a separate decision on consent, privacy, retention, and export format.

### 4.4 Stage 3 — Digital Sandbox

**Confirmed (not yet implemented).** Stage 3 replaces the earlier “Peaceful Room” concept. It is a 2D digital scrapbook/sandbox, not a 3D room. The research and ethical limitations in §9 apply.

#### Visual form and input

- Full-screen 2D scrapbook collage.
- Corkboard and kraft-paper visual background.
- No 3D camera, perspective movement, score, or game-like reward system.
- Mouse-only interaction. No keyboard input is required or accepted as part of the Stage 3 interaction design.
- **1920 × 1080 is the Canvas reference resolution**, not a requirement that every player's display must have that exact physical resolution. The Canvas must scale to the available screen while preserving the intended layout and readable text.
- The 64 px grid is a logical Canvas-space grid and is not visibly drawn.

#### Object placement rules

1. Twelve paper-cut objects are shown in a tray on the left. The player may drag objects from the tray onto the central board.
2. Each object has one available instance. An object may appear on the board at most once at a time.
3. A placed object may be dragged to a new position on the board.
4. Dragging a placed object back into the tray removes it from the board and makes it available in the tray again.
5. Objects may be left in the tray. Placing all twelve objects is not required.
6. Objects may be arranged freely within the board area. Overlap is allowed as part of the collage-like arrangement unless playtesting reveals a usability problem.
7. On release, compare the object's **centre anchor** with the nearest 64 px grid point, measured in Canvas reference coordinates from the board's defined top-left origin. If the centre is within **8 logical px**, snap the centre to that grid point. Otherwise, leave the object at the released position.
8. The grid is invisible during play. Snapping must remain consistent across supported display resolutions because it is calculated in Canvas space, not raw physical display pixels.

#### Labels

- Double-clicking a placed object opens a 2 × 5 palette containing ten short labels near/above that object.
- Clicking a label attaches it to the lower-right corner of the selected object.
- Each object may have **zero or one** attached label. A label is optional; players are not required to label every object.
- Double-clicking an object with a label opens the palette again. Selecting a different label replaces the current label. Selecting the currently attached label removes it. A separate close/dismiss action closes the palette without changing the current label.
- No free-text field, on-screen keyboard, or keyboard-based text entry is allowed.

**Object pool (12):**

1. 裂屏手机
2. 聊天气泡
3. 裂开的粉色未读点
4. 空白纸剪头像
5. 相机
6. 话筒
7. 揉皱的照片
8. 空椅子
9. 创可贴
10. 伞
11. 纸鹤
12. 胶带

**Short labels (10; each no longer than 6 Chinese characters):**

`我看见了` / `与我无关` / `想帮但没做` / `这些人太过分` / `我不敢说` / `我也被这样过` / `网络而已` / `该有人管` / `我转发过` / `说不清`

The ambiguous previous wording `我想帮没动` is replaced by `想帮但没做`, which more clearly expresses an intention to help that was not acted upon. The label list remains researcher-provided language, not participant-generated text.

#### Undo, Done, and completion

- **Undo** is located at the top right.
- Undo uses an action-history stack. Each completed player action creates one history entry.
- Undo must reverse the most recent supported action, including: placing an object, moving a placed object, returning an object to the tray, adding a label, replacing a label, and removing a label.
- A drag counts as one action when the mouse is released; it must not create a separate undo entry for every frame of movement.
- Opening or closing the label palette without changing a label does not create an undo entry.
- Undo must restore the object's previous position, tray/board state, and label state as appropriate.
- **Done** is located at the bottom right. Clicking it opens a brief confirmation prompt with options to continue editing or confirm completion. Confirming completion locks Stage 3 and transitions to the End Screen. The player cannot undo or edit the arrangement after confirming Done.

#### Stage 3 project architecture

**Confirmed team decision:** Stage 3 (Peaceful Room / Digital Sandbox) is being developed in a **separate Unity project**, not added to the Stage 1/Stage 2 parkour Unity project during the current development phase. The two projects will be developed independently to avoid blocking or interfering with one another's progress, then integrated later.

The Stage 1/Stage 2 team member responsible for the parkour project is not responsible for building the separate Peaceful Room project. The exact integration method, handoff format, shared state/data contract, and final packaging approach remain **TBD** and must be planned jointly before integration. Do not attempt to merge the projects or assume a specific technical integration method as part of parkour-stage work.

## 5. End Screen and Full Gameplay Flow

The complete gameplay flow is:

```mermaid
flowchart TD
    A[Start Screen] --> B[Stage 1: Bystander Decision-Making]
    B --> C[Archive current five choices and calculate pressure]
    C --> D[Stage 2 Round 1: Experience the Consequences]
    D --> E{Outcome}
    E -- Success --> F[Stage 3: Digital Sandbox]
    E -- 3 falls --> G[Archive Round 1 choices]
    G --> H[Reset current choices and pressure]
    H --> I[Stage 1: Make five choices again]
    I --> J[Stage 2 Round 2: Experience the Consequences]
    J --> K{Outcome}
    K -- Success --> F
    K -- 3 falls --> L[Show brief non-judgmental text feedback]
    L --> F
    F --> M[Done confirmation]
    M --> N[End Screen]
    N --> O[Return to Start Screen]
```

**Confirmed end flow:** After Stage 3 completion, show a simple End Screen with a brief thank-you/completion message and a **Return to Start Screen** action. Returning to the Start Screen begins a new play session and resets session gameplay state. There is no separate restart prompt inserted between the three stages.

A post-session questionnaire or interview, if approved, is a separate research procedure and must not block or replace the in-game completion flow. Its exact content, link, timing, and consent process remain subject to instructor and ethics approval.

## 6. Technical Design Principles

- Stage 1 and Stage 2 remain in the same Unity Scene unless a later approved architectural change is necessary.
- Stage 3 is developed in a separate Unity project. The later integration method is TBD and is outside the current parkour implementation scope.
- Stage 1 uses a unified choice-recording mechanism.
- Choice recording and difficulty calculation must remain decoupled. Do not place the entire system in one script.
- `HarassmentPressure` is the shared data value between Stage 1 and Stage 2.
- Difficulty values must be Inspector-tunable where appropriate.
- Difficulty must be applied once when each Stage 2 round begins, never per frame.
- Difficulty must be recalculated from stored base values and must never compound across rounds.
- Normal gameplay `HarassmentPressure` must stay within `0–4`; the value `5` is only for a controlled development boundary test.
- The only obstacle-size-scaling whitelist is the `Visual` child of `Hurdle_1`, `Hurdle_2`, and `Hurdle_3`. Existing Colliders and gameplay detection must remain unchanged.
- Important gameplay values should have clear Inspector configuration entries. Avoid hardcoding values when a serialized configuration field is more appropriate.
- Research telemetry and qualitative data collection must be decoupled from core gameplay logic.
- Do not add persistent research-data storage or transmission without an approved data and ethics plan.
- Prioritise a stable, playable game before adding visual effects or complex mechanics.

### 6.1 Stage-boundary activation lists

These lists document the current Stage 1/Stage 2 boundary and prevent the Stage 2 player from colliding with inactive or leftover Stage 1 objects. Verify the current hierarchy and code before changing the lists.

**When entering Stage 2, deactivate:**

- `Phase1Runner`
- `Phase1Runway`
- `Gate_1…5`
- `Panel_1…8`

**When entering Stage 2, activate:**

- The twelve `Platform_*` objects
- `Checkpoint_1`
- `Checkpoint_2`
- `Phase2HUD`
- `Hurdle_1`
- `Hurdle_2`
- `Hurdle_3`
- `TallBlock`
- `RotatingBar`

**When returning to Stage 1:** reverse the relevant activation changes.

The invisible Stage 1 trigger mechanism is a deliberate exception to the general rule against hidden gameplay objects: its trigger must remain active during Stage 1, but it must not behave as an invisible solid wall. Stage-boundary deactivation must still disable the Stage 1 gate triggers when Stage 2 begins.

### 6.2 Transform and Collider protection

Keep the following constraints separate:

1. **Structure protection:** Existing gameplay objects retain their positions and structural dimensions, including the runway, gates/triggers, panels, platforms, checkpoints, and goal.
2. **Collision protection:** Do not change the size, shape, centre, position, or layer of existing Colliders or gameplay triggers as part of Stage 2 visual scaling.
3. **Visual whitelist:** Only the `Visual` children of `Hurdle_1`, `Hurdle_2`, and `Hurdle_3` may be scaled by the Stage 2 size multiplier.
4. **Excluded objects:** `RotatingBar` and `TallBlock` must not be size-scaled.
5. **Baseline preservation:** Store and use each visual child's original local scale. Never compound scaling by multiplying an already-scaled value.
6. **Stage 1 gate presentation:** The visible door/glass appearance may be hidden, while its required choice trigger remains active. No invisible solid blocking Collider may remain in the route. Do **not** implement "hide the door" by disabling only the `MeshRenderer`; that leaves the trigger Collider active and produces an invisible wall. Disable the visual-only child/component while preserving the trigger.

Do not rename, move, delete, or restructure existing gameplay objects or scripts without first explaining the reason and impact and receiving approval.

### 6.3 Implementation evidence (verified)

The following principles are implemented in the current parkour project. Each row cites where the behaviour was verified in code.

| Principle | Implementation | Evidence |
|---|---|---|
| Unified choice recording | `ChoiceRecorder` singleton; single `RecordChoice()` entry | `ChoiceRecorder.cs` |
| Recording decoupled from difficulty | `Phase2Difficulty` reads only `GetHarassmentPressure()` | `Phase2Difficulty.cs` |
| Difficulty applied once per round | `applied` flag; `ResetForNewRound()` re-enables | `Phase2Difficulty.cs` |
| Recomputed from stored base values | `hurdle1/2/3BaseSpeed`, `rotatingBarBaseSpeed` | `Phase2Difficulty.cs` |
| Visual scaling from captured baseline | `Awake()` captures each `Visual` localScale | `Phase2Difficulty.cs` |

### 6.4 Proposed engineering constraints (pending team confirmation)

The following constraints were proposed in the `docs/gamedesign-v11` work (PR #1). They are **not yet confirmed** as team-approved design decisions and must be reviewed before being treated as binding.

- **Colour palette:** restrict the palette to the reference art document; avoid teal-green, fluorescent magenta and neon colours. *(Proposed — pending team confirmation.)*
- **Materials:** manage materials as a closed list of six shared materials — `M_Kraft`, `M_Cream`, `M_Screen`, `M_Glass` (transparent, alpha 0.4), `M_Pink`, `M_Ink` — with no albedo textures; material variants are merged into one of these or recorded as a named exception. *(Proposed — pending team confirmation.)*
- **Performance:** ≤150k triangles, ≤120 draw calls, 1080p at 60 fps. *(Proposed — pending team confirmation.)*
- **Input:** Stage 1 and Stage 2 use no mouse input; Stage 3 is mouse-only with no keyboard text entry. *(Partially overlaps existing confirmed Stage 3 input rules; the Stage 1/2 "no mouse" clause is proposed.)*
- **On-screen privacy:** no personal names on screen; `HarassmentPressure` is never displayed to the player. *(The pressure non-display rule is already confirmed; the name rule is proposed.)*

## 7. Development Scope and Priorities

### 7.1 Implemented or present in the current project (subject to verification)

- Third-person player movement and camera follow.
- Stage 1 auto-runner and two-choice gate system with A/D selection.
- Player choice recording and `HarassmentPressure` lower-bound handling.
- Stage 1 checkpoints and fall respawn.
- Stage 2 S-shaped parkour route, five obstacles, two checkpoints, and goal trigger.
- Pressure-based moving-obstacle speed scaling and visual-size scaling applied once per Stage 2 round, with stored base speeds and manually playtested current base values.
- Two-round failure and retry loop at the round-switching level.
- Start Screen, Stage 1 choice HUD, and Stage 2 basic HUD.

**Explicit status corrections:**

- Round 1 choice-history archiving is confirmed but not yet implemented.
- The final Stage 1 option-card presentation, Stage 2 final transitions/feedback, Stage 3 interaction, and End Screen are confirmed but not yet fully implemented.

### 7.2 Development milestones

| ID | Task | Status / notes |
|---|---|---|
| M1 | Cardboard CRT and screen social card | Reported as built; camera and thumbnail still need review. |
| M2 | Replace visible glass-door appearance with two Chinese 2D option cards while preserving gate triggers | Confirmed; high priority. |
| M3 | Stage 1 street dressing (screens, danmaku, floating windows, panels) | Not started / pending art work. |
| M4 | Stage 2 visual reskin (torn-paper islands and flattened popup hurdles) | Not started / pending art work. Preserve the route and collision geometry. |
| M4.1 | Stage 1 sensor streetlights and activation click sound | Confirmed; not yet implemented. See §4.1. |
| M4.2 | Stage 2 limited-area follow spotlight, without lighting sound effects | Confirmed; not yet implemented. See §4.2. |
| M5 | Pressure-driven size scaling for the three hurdle Visual children; align `Hurdle_3` speed coefficient and implement pressure safeguards | Implemented and manually playtested. Current base values and visual baselines are recorded in §4.2. |
| M6 | Parkour-to-Stage-3 handoff and integration contract | TBD; coordinate with the separate Unity project team. Not part of current parkour implementation until the handoff is agreed. |
| M7 | Name plate and progress display | Not started / details should be checked against the final HUD design. |
| M8 | Round-history archive before Stage 1 choice reset | Confirmed; not yet implemented. |
| M9 | Round 2 brief text feedback after the third fall | Confirmed; not yet implemented. Exact wording TBD. See §4.3. |

### 7.3 Not included unless separately approved

- Formal psychological assessment administration inside the game.
- Clinical diagnosis or treatment functionality.
- Final narrative endings beyond the End Screen described in §5.
- Online data collection, user accounts, cloud services, or automatic upload.
- Free-text entry in Stage 3.
- Additional parkour rounds beyond the two-round loop.
- Changes to platform width, route geometry, checkpoint positions, or goal position as a difficulty mechanic.

## 8. Code Transparency, Documentation, and Verification

The team must be able to understand and explain the C# code. Follow these rules strictly:

1. Do not generate large batches of C# scripts at once. Work in small, functional steps and complete one clear feature module before continuing.
2. Each script must have a clear, single responsibility. Avoid unnecessary abstraction, complex design patterns, and over-engineering.
3. After creating or modifying a C# script, explain its purpose, where it is attached, component dependencies, important variables, core methods, execution timing, and relationships with other scripts.
4. Add XML summary comments to important classes and methods, and comments for non-obvious logic. Do not comment every line.
5. Prefer clear, basic Unity C# that the team can understand and explain.
6. Do not use complex syntax or hard-to-understand tricks merely to shorten code.
7. Every time a script is added or modified, update `Documentation/CodeGuide.md` in the same task.
8. `CodeGuide.md` must record:
   - Script file path and responsibility;
   - Required GameObjects and Unity Components;
   - Important variables and Inspector configuration;
   - Core methods and how they work;
   - Execution flow and call relationships;
   - Dependencies on other scripts;
   - How to test the feature;
   - Common errors and troubleshooting steps.
9. After each code task, check the Unity Console for compilation errors and report the result. Report compilation status and actual playtest results separately. Do not claim that a feature works without runtime verification.
10. Do not delete, rewrite, or heavily modify existing scripts without first explaining the reason, scope, and impact.
11. When multiple implementations are possible, prefer the simplest option that is easiest to debug and explain to the course instructor. Explain the choice.
12. Before implementing a feature that affects existing GameObjects, Colliders, scene activation, or serialized references, inspect the current scene and relevant scripts. Do not rely only on this document if the project state may have changed.
13. For each implementation task, state the exact files and GameObjects expected to change. Do not modify unrelated files.

The project goal is not only a playable game, but also a codebase whose core logic the team can understand and explain.

### 8.1 Naming and identifiers

**Conventions stated in `AGENTS.md` (verify that the current file remains consistent):**

- Classes and methods use PascalCase; local variables and parameters use camelCase.
- Serialized and private fields use a consistent naming style.
- Scripts are kept under the established project script directory, currently documented as `Assets/Scripts/`.
- Scenes are kept under the established scene directory, currently documented as `Assets/Scenes/`.
- Do not rename or move existing assets without approval. Preserve `.meta` files and GUIDs.

**Identifiers documented for the current project — preserve spelling and capitalisation:**

| Category | Identifiers |
|---|---|
| Core data | `HarassmentPressure` |
| Scripts | `ChoiceGate`, `ChoiceRecorder`, `FallRespawn`, `RoundManager`, `Phase1AutoRunner`, `Phase1ChoiceUI`, `Phase2Controller`, `Phase2Difficulty`, `Phase2Goal`, `Phase2HUDController`, `PlayerController`, `CameraFollow`, `CheckpointTrigger`, `GateDoor`, `MovingObstacle`, `RotatingObstacle`, `StartScreenController` |
| Scene objects | `Player`, `Phase1Runner`, `Phase1Runway`, `Gate_1…5`, `Panel_1…8`, `Hurdle_1/2/3`, `RotatingBar`, `TallBlock`, `Checkpoint_1/2`, `Phase2Goal`, `Phase2Start`, `Phase2HUD`, `Main Camera`, `Global Volume`, `Directional Light` |
| Art IDs | `B1–B7`, `I1–I4`, `G1–G4`, `C1–C8`, `K1–K8`, `P1–P6`, `V1–V4`, `S1–S8` |
| Materials | `M_Kraft`, `M_Cream`, `M_Screen`, `M_Glass`, `M_Pink`, `M_Ink` |
| Documentation | `Documentation/GameDesign.md`, `Documentation/CodeGuide.md` |

**Known naming issues requiring care:**

1. `Platform_*` numbering in the scene does not match the earlier documentation. The previously inspected scene/code listing contained `Platform_Start`, `Platform_2/3/4/5/7/8/9/10/11/12`, and `Platform_End`, with no `Platform_1` or `Platform_6`. Recheck the current project before relying on this list.
2. `Checkpoint` is used for Stage 1 gate child objects, while Stage 2 uses `Checkpoint_1` and `Checkpoint_2`.
3. An art object was previously written as `B3` in one task list and `G1`/`G2` in a modelling document. Confirm the correct ID before creating or renaming assets.

Do not invent new naming conventions for Prefabs, textures, material suffixes, Stage 3 Canvas names, or art-ID numbering. Propose them for approval if needed.

## 9. Research and Evaluation Plan

This section records separate research-design and evaluation work. These matters are **not gameplay mechanics and do not block the current Game Design decisions or parkour implementation**. They remain subject to discussion with the course instructor and any applicable ethics process before participant data are collected. Nothing in this section is implemented unless explicitly stated otherwise.

### 9.1 Psychometric scales under consideration

- Interpersonal Reactivity Index (IRI).
- Positive and Negative Affect Schedule (PANAS).
- A bystander intervention efficacy scale.

Do not invent scale items, scoring rules, versions, or authorization information. Exact versions, administration timing, scoring, and licensing must be confirmed from authoritative sources and the course instructor before use.

### 9.2 Game telemetry (planned)

Potential gameplay records include:

- Stage 1 gate choices and choice reaction time (telemetry only; never a timer).
- `HarassmentPressure` after each completed set of five choices.
- Stage 2 falls per round, checkpoint arrivals, and round outcome.
- Stage 3 object IDs, final positions, attached label IDs, and completion time.
- Round number and whether the round ended in success or three falls.

**Current documented state:** gameplay records are written to `Debug.Log` only. The project has no approved persistent storage, file writing, JSON export, cloud upload, or user-account system. The session-level `RoundHistory` described in §4.3 is intended to preserve records during the current play session; it does not itself authorize permanent storage.

### 9.3 Stage 3 qualitative material and interpretation limits

- The Stage 3 arrangement and selected labels are **exploratory qualitative material**.
- The task is **not** a psychological diagnosis and is **not** a validated projective test.
- The arrangement and labels must not be used by themselves to infer an individual's psychological state, empathy level, personality, or clinical condition.
- The ten labels are a **researcher-provided vocabulary**. They must be analysed as *prompted expression*, not quoted or reported as the participant's spontaneous words.
- The label choices represent limited options provided by the design. They are not equivalent to free-text self-expression.
- A separate short post-session semi-structured interview may provide an opportunity for free expression. Its protocol, questions, recording, and analysis are TBD and require appropriate approval.
- The qualitative coding method is TBD. The team must review relevant literature and decide the coding approach before analysis. Do not invent coding dimensions or inference rules in advance.

### 9.4 Data, consent, and privacy

Informed consent, data minimisation, privacy protection, retention period, export format, access control, and deletion procedures remain TBD. Confirm them with the course instructor and any applicable ethics review before collecting or storing identifiable or participant-level data.

## 10. Authoritative Document and Implementation Instructions

- Once adopted in the repository, this v13 document is the **single authoritative design reference** for Bystander 404.
- `AGENTS.md` must point Codex to one active design document only: `Documentation/Bystander404_GameDesign_v13_EN.md`.
- `Documentation/GameDesign.md` and `Bystander404_GameDesign_v12_EN.md` are historical references only and must not be used as the current design basis. Do not leave multiple active documents that claim authority.
- Use the status vocabulary in this document: Implemented, Pending engineering verification, Confirmed (not yet implemented), and TBD.
- Do not change the Two-Choice Gate's core gameplay without approval.
- Do not turn the Two-Choice Gates into a popup questionnaire, branching path, or ordinary selection buttons.
- Do not create separate bystander and victim player characters.
- Do not claim that the game delivers a complete CBT intervention.
- Do not claim that Stage 2 reproduces the real victim experience. Describe it as experiencing the consequences of bystander choices.
- Do not describe the untimed choice stage as forcing System 1 processing.
- Do not describe Stage 3 as a diagnosis or validated projective test.
- Do not invent psychological scale items, scoring rules, licensing, or authorization.
- Do not leave invisible solid Colliders that block player movement. The Stage 1 gate trigger is allowed to be visually hidden only when its trigger function remains active and it does not create an invisible wall.
- Do not change protected transforms, Colliders, checkpoints, platform widths, route layout, or goal position without approval.
- Keep this document in clear English so Codex can read and follow it.

## 11. Remaining Open Questions

The following item remains undecided within the gameplay design. It does not invalidate the confirmed design above, but must be resolved before implementing the affected feature.

| ID | Open question | Current boundary / owner |
|---|---|---|
| Q2 | Final wording of the five Stage 1 situational prompts | Team. The five behavior options and pressure deltas are already fixed. |

**Resolved design decisions (2026-12-08):** Q1 (Stage 3 is a separate Unity project, with later integration), Q3 (Round 2 failure feedback is one brief text message before Stage 3), and Q4 (Stage 1 sensor streetlights with a click sound; Stage 2 limited-area follow spotlight without lighting sound effects). These are recorded in §4.1–§4.4.

Psychometric scale versions/scoring/licensing, consent and data procedures, and interview/coding methods remain separate research-design work under §9. They are intentionally not listed as open gameplay-design questions and must not be treated as constraints on the current parkour Game Design work.

---

## Appendix A. Stage 2 verification checklist

The following checklist records the current Stage 2 difficulty implementation and ongoing regression checks. Pressure 5 is a development-only boundary case and is not required for routine playtesting.

- [x] All three Hurdle speed coefficients are `0.10` per pressure point.
- [x] Normal gameplay pressure is constrained to `0–4`; pressure `5` is reserved for a controlled development test path.
- [x] Speed and visual size are calculated from stored base values once per round.
- [x] `Hurdle_1/2/3` each have a visual-only `Visual` child suitable for scaling.
- [x] Only those three `Visual` children scale; the Hurdle root GameObjects do not scale.
- [x] Existing Colliders and triggers remain unchanged by visual scaling.
- [x] `RotatingBar` and `TallBlock` do not receive size scaling.
- [x] Current base values are `2.6`, `2.4`, `2.9`, and `60°/s`; Visual baselines are `(1.15, 1.15, 1.15)`.
- [x] Pressure values `0`, `2`, and `4` have been checked through normal play/implementation verification; current difficulty has been manually playtested.
- [ ] Continue regression testing that maximum normal pressure remains reasonably completable and visual/collision boundary differences are not misleading.
- [x] Unity compilation completed with no errors after the latest parameter update; runtime playtesting is recorded separately from compilation.

## Appendix B. Stage 3 interaction acceptance checklist

- [ ] Twelve objects are available in the left tray, each with one instance.
- [ ] An object can be placed once on the board, moved, and returned to the tray.
- [ ] Leaving objects in the tray is allowed; no object or label is mandatory.
- [ ] The centre-anchor snap uses a 64 logical-pixel grid and an 8 logical-pixel tolerance.
- [ ] The grid is invisible and snapping is resolution-independent in Canvas space.
- [ ] Double-click opens the 2 × 5 label palette.
- [ ] Each object has zero or one label; labels can be added, replaced, or removed.
- [ ] No free-text entry or keyboard interaction is present.
- [ ] Undo reverses the most recent place, move, return-to-tray, add-label, replace-label, or remove-label action.
- [ ] A drag produces one Undo history entry when released, not one entry per frame.
- [ ] Done asks for confirmation; confirmed completion locks editing and opens the End Screen.
- [ ] The End Screen provides a Return to Start Screen action and resets the next session appropriately.
