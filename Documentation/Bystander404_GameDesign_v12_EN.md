# Bystander 404 — Game Design Document

> **Version:** v12  
> **Status:** Team-confirmed working baseline — intended to become the single authoritative design reference upon repository adoption.  
> **Last updated:** 2026-12-08  
> **Engine:** Unity 6 (6000.6.1f1) / URP 17.6.0 / Input System 1.20.0 / ProBuilder 6.1.4  
> **Replaces:** the previous `Documentation/GameDesign.md` (2026-12-06). Replacement occurs only after formal approval and adoption in the repository; the previous file must be preserved as an archived version before it is replaced.

This document defines the approved gameplay direction and the engineering constraints for Bystander 404. It is intended to be the single design reference used by the team and by Codex during implementation.

## Status vocabulary

- **Implemented** — present in the current Unity project. This status does not automatically mean that the feature has passed playtesting.
- **Pending engineering verification** — described in the project documentation or prior implementation report, but the current code, scene, or runtime behavior must be checked before relying on it.
- **Confirmed (not yet implemented)** — an approved design decision that still needs to be built.
- **TBD** — not yet decided. Do not invent or implement a solution without team approval.

A design statement is not evidence that a feature exists in the build. Implementation status and playtest status must be reported separately.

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

Stage 1 and Stage 2 currently share one Unity Scene, `SampleScene`. Their transition is handled through spatial layout, object activation, and camera changes. Stage 3's scene architecture is still **TBD**: it may be implemented as a separate Canvas within `SampleScene` or as a separate Unity Scene. Do not choose or restructure the scene architecture without first checking the current project and confirming the implementation plan.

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
- The left and right cards must align with the existing left and right route/trigger centres. Use the current `doorX` values and inspect the scene before positioning the cards. The current design target is `x = -1.95` for the left option and `x = +1.95` for the right option; do not move the runner targets or gate triggers merely to fit the artwork.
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
- The current implementation clamps the lower bound but does **not** yet implement an explicit upper-bound clamp. The upper-bound safeguard is **Confirmed (not yet implemented)**.
- Normal gameplay must be constrained to `0–4`; the normal choice-update path should apply an explicit lower and upper bound (equivalent to `Mathf.Clamp(currentPressure + delta, 0f, 4f)`). A separate development-only test path may inject `5` for boundary testing, but that override must not be available in the normal player-facing build. The exact test-injection mechanism is an implementation detail to be proposed and reviewed before use.

#### Decision reaction time

The system may record how long a player takes to make a choice. This is research telemetry only. It must never become a countdown, timer, or timed challenge.

#### Stage 1 checkpoints and fall respawn

- Each gate has its own child `Checkpoint` object, currently auto-wired by `ChoiceGate`.
- After a gate is resolved, its `Checkpoint` becomes the current respawn point through `FallRespawn.SetCheckpoint`.
- Before the first gate, the respawn point is the Stage 1 start position.
- A Stage 1 fall returns the player to the latest checkpoint and resets vertical velocity.
- Stage 1 falls do not count toward the two-round Stage 2 failure system.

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

#### Confirmed difficulty formulas

Let `p` be the `HarassmentPressure` value used for the current Stage 2 run.

| Quantity | Formula | Normal maximum (`p = 4`) | Injected test value (`p = 5`) |
|---|---|---:|---:|
| Moving-obstacle speed multiplier | `1 + 0.10 × p` | 1.40× | 1.50× |
| Hurdle visual-size multiplier | `min(1 + 0.06 × p, 1.30)` | 1.24× | 1.30× |

The same `0.10` speed coefficient applies to `MovingObstacle.speed` (for `Hurdle_1`, `Hurdle_2`, and `Hurdle_3`) and to `RotatingObstacle.rotationSpeed` (for `RotatingBar`).
The speed coefficient for `Hurdle_1`, `Hurdle_2`, and `Hurdle_3` must be consistently **0.10 per pressure point**. The previously reported `Hurdle_3` coefficient of `0.08` is a known implementation/documentation discrepancy and must be checked and unified to `0.10`. Pressure-driven speed scaling may affect the moving hurdles and the rotating bar according to the existing `Phase2Difficulty` setup; the rotating bar's **size must never be scaled**.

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

- **Implemented (with a known coefficient discrepancy):** pressure-based obstacle speed scaling is applied once when a Stage 2 round begins and is recalculated from stored base speeds.
- **Confirmed (not yet implemented):** explicit upper-bound protection for normal gameplay and visual-size scaling on the `Visual` children of the three moving hurdles.
- **Pending engineering verification:** whether the current code applies speed scaling to every intended moving obstacle, including `RotatingBar`, and whether all base values are restored correctly on round changes.
- **Not part of this system:** obstacle density changes, platform-width changes, route-layout changes, or size scaling of `RotatingBar` and `TallBlock`.

#### Current Stage 2 route

The current route is an S-shaped sequence of fixed platforms. The existing route and object positions are protected and must not be changed without approval.

Current documented features:

- Twelve fixed platforms in the S-shaped route.
- Five obstacles: three moving hurdles (`Hurdle_1`, `Hurdle_2`, `Hurdle_3`), one rotating bar (`RotatingBar`, documented as 6 m long at `z = 25`, with a 45°/s base speed), and one static tall block (`TallBlock`, documented as 3 × 4 × 1 m at `z = 64`).
- Two checkpoints: `Checkpoint_1` near `z = 33` and `Checkpoint_2` near `z = 73.5`.
- A goal trigger: `Phase2Goal` near `z = 110`.

These values describe the current design documentation. Before modifying the scene, verify the actual Inspector values and scene transforms. Do not move checkpoints, platforms, obstacles, or the goal merely to make art placement easier.

#### Stage 2 checkpoints and goal

- Stage 2 has two checkpoints whose exact world positions are configured in the scene and must not be changed without approval.
- Activating a checkpoint advances the respawn point only. It does **not** reset the current round's fall count.
- Reaching `Phase2Goal` is a successful Stage 2 completion. In the final flow, success in either round transitions directly to Stage 3. The old in-scene “Phase 2 Completed” text is not a separate final completion page and should not remain as an extra step in the final flow.

### 4.3 Two-Round Failure and Retry Loop

**Round switching is implemented.** The final round-2 failure feedback and the Stage 3 transitions are confirmed but not yet implemented.

The flow is:

1. Stage 1 → Stage 2 Round 1.
2. If Round 1 reaches `Phase2Goal`, transition directly to Stage 3.
3. If Round 1 accumulates **3 falls**, archive the Round 1 choice record, return to Stage 1, reset the current choice set and `HarassmentPressure`, and ask the player to make all five choices again.
4. After the five new choices, enter Stage 2 Round 2.
5. If Round 2 reaches `Phase2Goal`, transition directly to Stage 3.
6. If Round 2 accumulates **3 falls**, show brief, non-judgmental harm/consequence feedback, then enter Stage 3.

Rules:

- Each Stage 2 round begins with a fall count of `0`.
- Fall counts are independent between rounds.
- Checkpoint respawn does not reset the current round's fall count.
- Stage 1 falls do not count toward the Stage 2 round failure limit.
- Success in either round leads directly to Stage 3.
- Round 2 failure also leads to Stage 3 after the harm feedback; it does not create a third parkour round.
- Failure feedback must not shame the player or define the player as a perpetrator.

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
- The Stage 3 Canvas uses a `CanvasScaler` in **Scale With Screen Size** mode with a reference resolution of `1920 × 1080`, so the layout and readable text scale to the available screen.
- The 64 px grid is a logical Canvas-space grid and is not visibly drawn.

#### Object placement rules

1. Twelve paper-cut objects are shown in a tray on the left. The player may drag objects from the tray onto the central board.
2. Each object has one available instance. An object may appear on the board at most once at a time.
3. A placed object may be dragged to a new position on the board.
4. Dragging a placed object back into the tray removes it from the board and makes it available in the tray again.
5. Objects may be left in the tray. Placing all twelve objects is not required.
6. Objects may be arranged freely within the board area. Overlap is allowed as part of the collage-like arrangement unless playtesting reveals a usability problem.
7. On release, compare the object's **centre anchor** with the nearest 64 px grid point, measured in the board's local Canvas coordinate space from the top-left corner of the board's `RectTransform` (its `(0, 1)` anchor). If the centre is within **8 logical px**, snap the centre to that grid point. Otherwise, leave the object at the released position.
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

#### Stage 3 scene architecture

Whether Stage 3 is implemented as an independent Canvas within `SampleScene` or as a separate Unity Scene remains **TBD**. Codex must inspect the existing project structure and present a short implementation comparison before changing scene architecture. Prefer the simplest stable approach that avoids unnecessary scene-loading complexity.

## 5. End Screen and Full Gameplay Flow

The complete gameplay flow is:

```mermaid
flowchart TD
    A[Start Screen] --> B[Stage 1: Bystander Decision-Making]
    B --> C[Archive current five choices and calculate pressure]
    C --> D[Stage 2 Round 1: Experiencing the Consequences of Bystander Choices]
    D --> E{Outcome}
    E -- Success --> F[Stage 3: Digital Sandbox]
    E -- 3 falls --> G[Archive Round 1 choices]
    G --> H[Reset current choices and pressure]
    H --> I[Stage 1: Make five choices again]
    I --> J[Stage 2 Round 2: Experiencing the Consequences of Bystander Choices]
    J --> K{Outcome}
    K -- Success --> F
    K -- 3 falls --> L[Show non-judgmental harm feedback]
    L --> F
    F --> M[Done confirmation]
    M --> N[End Screen]
    N --> O[Return to Start Screen]
```

**Confirmed end flow:** After Stage 3 completion, show a simple End Screen with a brief thank-you/completion message and a **Return to Start Screen** action. Returning to the Start Screen begins a new play session and resets session gameplay state. There is no separate restart prompt inserted between the three stages.

A post-session questionnaire or interview, if approved, is a separate research procedure and must not block or replace the in-game completion flow. Its exact content, link, timing, and consent process remain subject to instructor and ethics approval.

## 6. Technical Design Principles

- Stage 1 and Stage 2 remain in the same Unity Scene unless a later approved architectural change is necessary.
- Stage 3 scene architecture remains TBD until the implementation comparison described in §4.4 is reviewed.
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
6. **Stage 1 gate presentation:** The visible door/glass appearance may be hidden, while its required choice trigger remains active. No invisible solid blocking Collider may remain in the route.

Do not rename, move, delete, or restructure existing gameplay objects or scripts without first explaining the reason and impact and receiving approval.

## 7. Development Scope and Priorities

### 7.1 Implemented or present in the current project (subject to verification)

- Third-person player movement and camera follow.
- Stage 1 auto-runner and two-choice gate system with A/D selection.
- Player choice recording and `HarassmentPressure` lower-bound handling.
- Stage 1 checkpoints and fall respawn.
- Stage 2 S-shaped parkour route, five obstacles, two checkpoints, and goal trigger.
- Pressure-based moving-obstacle speed scaling applied once per Stage 2 round, with stored base speeds.
- Two-round failure and retry loop at the round-switching level.
- Start Screen, Stage 1 choice HUD, and Stage 2 basic HUD.

**Explicit status corrections:**

- Do **not** describe explicit upper-bound clamping as implemented. Normal gameplay is structurally limited to four positive increments, but the explicit upper-bound safeguard is still pending.
- Do **not** describe visual obstacle-size scaling as implemented. It is confirmed but not yet implemented.
- The `Hurdle_3` speed coefficient discrepancy (`0.08` versus the confirmed `0.10`) must be checked and corrected.
- Round 1 choice-history archiving is confirmed but not yet implemented.
- The final Stage 1 option-card presentation, Stage 2 final transitions/feedback, Stage 3 interaction, and End Screen are confirmed but not yet fully implemented.

### 7.2 Development milestones

| ID | Task | Status / notes |
|---|---|---|
| M1 | Cardboard CRT and screen social card | Reported as built; camera and thumbnail still need review. |
| M2 | Replace visible glass-door appearance with two Chinese 2D option cards while preserving gate triggers | Confirmed; high priority. |
| M3 | Stage 1 street dressing (screens, danmaku, floating windows, panels) | Not started / pending art work. |
| M4 | Stage 2 visual reskin (torn-paper islands and flattened popup hurdles) | Not started / pending art work. Preserve the route and collision geometry. |
| M5 | Pressure-driven size scaling for the three hurdle Visual children; align `Hurdle_3` speed coefficient and implement pressure safeguards | Confirmed; not yet implemented. Must follow §4.2 and §6.2. |
| M6 | Stage 3 2D Digital Sandbox, labels, Undo, Done, and End Screen transition | Confirmed; not yet implemented. |
| M7 | Name plate and progress display | Not started / details should be checked against the final HUD design. |
| M8 | Round-history archive before Stage 1 choice reset | Confirmed; not yet implemented. |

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

Nothing in this section is implemented unless explicitly stated otherwise. Research procedures must be reviewed with the course instructor and any applicable ethics process before collecting participant data.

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

- Once adopted in the repository, this v12 document is the **single authoritative design reference** for Bystander 404.
- `AGENTS.md` must point Codex to one active design document only: `Documentation/GameDesign.md`.
- **Formal adoption procedure:** after the team formally approves v12, preserve the previous `Documentation/GameDesign.md` as an archived version before replacing it, replace its content with the approved v12 content, and confirm that `AGENTS.md` still points to that single file. Do not leave multiple active documents that claim authority.
- Updating `AGENTS.md` to point to the single authoritative design document is part of the formal adoption procedure and must **not** be performed now, before the team has approved v12.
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

The following items remain undecided. They do not invalidate the confirmed design above, but must be resolved before implementing the affected feature.

| ID | Open question | Current boundary / owner |
|---|---|---|
| Q1 | Stage 3 scene architecture: Canvas in `SampleScene` or separate Scene | Codex should provide a read-only comparison; team approves the final choice. |
| Q2 | Final wording of the five Stage 1 situational prompts | Team. The five behavior options and pressure deltas are already fixed. |
| Q3 | Concrete visual/text form of the Round 2 harm feedback | Team. Must remain brief and non-judgmental. |
| Q4 | Stage 1/Stage 2 art lighting plan | Team/art. Resolve the earlier conflict between “no new lights” and warm point-light placement. |
| Q5 | Exact psychometric scale versions, administration timing, scoring, and licensing | Team + course instructor; verify against authoritative sources. |
| Q6 | Consent, data storage/export, retention, privacy, and access procedures | Team + course instructor / applicable ethics process. No persistent collection before approval. |
| Q7 | Post-session semi-structured interview protocol and qualitative coding method | Team + course instructor. Do not invent questions or coding dimensions in this document. |

---

## Appendix A. Stage 2 verification checklist

Before considering the Stage 2 difficulty update complete, verify:

- [ ] All three hurdle speed coefficients are `0.10` per pressure point, including correction of the previously reported `Hurdle_3` value of `0.08`.
- [ ] The normal gameplay pressure range is `0–4` and an explicit upper-bound safeguard exists.
- [ ] Pressure `5` can only be used through a controlled development test path, not normal gameplay.
- [ ] Speed and size are calculated from stored base values once per round.
- [ ] `Hurdle_1/2/3` each have a visual-only `Visual` child suitable for scaling.
- [ ] Only those three `Visual` children scale; the hurdle root GameObjects do not scale.
- [ ] No existing Collider or trigger has changed size, shape, centre, position, or layer.
- [ ] `RotatingBar` and `TallBlock` do not receive size scaling.
- [ ] Pressure values `0`, `2`, `4`, and test value `5` have been checked in play mode.
- [ ] Maximum-pressure difficulty remains reasonably completable and the visual/collision boundary mismatch is not misleading.
- [ ] The Unity Console has no compilation errors after the change, and playtest results are reported separately.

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
