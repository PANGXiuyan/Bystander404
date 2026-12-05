# Bystander 404 — Code Guide

> 本文档记录项目中每个 C# 脚本的职责、挂载位置、组件依赖、重要变量、
> Inspector 配置、核心方法、执行流程、依赖关系与测试方法。
> 任何脚本新增或修改后，必须同步更新本文档。

## 1. PlayerController.cs

- **文件路径：** `Assets/Scripts/PlayerController.cs`
- **职责：** 基础第三人称玩家移动（前后左右）、跳跃和重力，使用
  `CharacterController` 进行位移和碰撞。
- **挂载位置：** 挂到场景中的 `Player` 物体上。
- **需要的 Unity 组件：** `CharacterController`（由 `[RequireComponent]`
  自动保证存在）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `moveSpeed` | float | 5 | 水平移动速度（单位/秒） |
| `jumpForce` | float | 6 | 起跳瞬间的向上速度 |
| `gravity` | float | -20 | 每帧施加的向下加速度 |

### 核心方法与工作原理

- `Awake()`：缓存 `CharacterController` 引用。
- `Update()`：每帧先读取输入，再施加重力、处理跳跃，最后把水平移动和
  垂直速度合并，调用 `controller.Move(...)` 完成位移。
- `ReadMovementInput()`：用 `Keyboard.current` 轮询 WASD 四个键，生成
  水平方向；斜向移动时归一化，保证斜向不会更快。
- `ApplyGravity()`：着地且向下时把垂直速度钳制为 -2，避免持续累积；
  否则累加 `gravity * Time.deltaTime`。
- `HandleJump()`：着地且本帧按下 Space 时，把垂直速度设为 `jumpForce`。
- `ResetVerticalVelocity()`：把累积的垂直速度清零；玩家重生时由
  `FallRespawn` 调用，避免被传送回检查点后继续下坠。

### 执行流程与调用关系

本脚本每帧自驱动。`FallRespawn` 在重生时会调用 `ResetVerticalVelocity()`。
`CameraFollow` 只读取 `Player` 的 `Transform`，与本脚本没有直接调用关系。

### 测试方法

进入 Play Mode：W/A/S/D 四向移动，Space 跳跃，松开后应自然落地。

### 常见错误与排查

- **玩家穿地或陷地：** 检查 `CharacterController` 的 `Center` 是否为
  `(0, 1, 0)`、`Height = 2`、`Radius = 0.5`，并确认 `Player` 初始 Y
  略高于地面。
- **无法移动：** 确认项目 Active Input Handling 为「Input System Package
  (New)」；确认 `PlayerController` 已挂载且启用。
- **斜向移动变快：** 确认 `ReadMovementInput()` 对方向做了归一化。

## 2. CameraFollow.cs

- **文件路径：** `Assets/Scripts/CameraFollow.cs`
- **职责：** 简单的第三人称固定偏移跟随相机。
- **挂载位置：** 挂到场景中的 `Main Camera` 上。
- **需要的 Unity 组件：** 无额外组件（使用相机自带的 `Transform`）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `target` | Transform | 空 | 跟随目标；留空时自动查找名为 `Player` 的物体 |
| `offset` | Vector3 | (0, 5, -8) | 相机相对目标的位置偏移 |
| `followSmooth` | float | 8 | 跟随平滑度，数值越大跟得越紧 |

### 核心方法与工作原理

- `Awake()`：如果 `target` 为空，用 `GameObject.Find("Player")` 自动赋值。
- `LateUpdate()`：目标存在时，用 `Vector3.Lerp` 把相机平滑移动到
  `target.position + offset`，并 `LookAt` 目标。

### 执行流程与调用关系

在 `LateUpdate` 中执行（晚于玩家移动的 `Update`，避免抖动）。依赖
`Player` 的 `Transform`，不依赖 `PlayerController`。

### 测试方法

进入 Play Mode：移动玩家时，相机应保持在其后方上方并始终朝向玩家。

### 常见错误与排查

- **相机不跟随：** 确认 `CameraFollow` 已挂到 `Main Camera`，且场景中有
  名为 `Player` 的物体（或在 Inspector 中已手动指定 `target`）。
- **相机抖动：** 确认本脚本在 `LateUpdate` 中执行。

## 3. FallRespawn.cs

- **文件路径：** `Assets/Scripts/FallRespawn.cs`
- **职责：** 掉落检测与重生。玩家 Y 低于阈值时传送回当前检查点，重置垂直
  速度；检查点由 `ChoiceGate` 在玩家过门时推进。
- **挂载位置：** 挂到场景中的 `RespawnSystem` 空物体上。
- **需要的 Unity 组件：** 无（使用 `Transform` 即可）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `fallYThreshold` | float | -5 | 判定玩家掉落的 Y 阈值 |
| `respawnPoint` | Transform | 空 | 当前重生位置；留空时自动查找 `RespawnPoint` |
| `player` | Transform | 空 | 被监视的玩家；留空时自动查找 `Player` |

### 核心方法与工作原理

- `Instance`：静态单例，`Awake()` 中赋值，供 `ChoiceGate` 访问。
- `Awake()`：`player` 或 `respawnPoint` 为空时，分别用 `GameObject.Find`
  自动查找，并缓存 `PlayerController`。
- `Update()`：每帧判断 `player.position.y < fallYThreshold`；满足时把玩家
  位置设为 `respawnPoint.position`，调用 `Physics.SyncTransforms()` 同步
  物理，再调用 `playerController.ResetVerticalVelocity()`。
- `SetCheckpoint(Transform)`：把 `respawnPoint` 更新为新的检查点。

### 执行流程与调用关系

每帧自驱动。`ChoiceGate` 过门时调用 `SetCheckpoint()` 推进检查点；
`FallRespawn` 重生时调用 `PlayerController.ResetVerticalVelocity()`。

### 测试方法

进入 Play Mode：故意掉进缺口，玩家应回到最近一次过门后的检查点，且不会
继续下坠。

### 常见错误与排查

- **掉落后不重生：** 确认 `FallRespawn` 已挂载且启用；`fallYThreshold`
  高于安全地板顶面；场景中有 `RespawnPoint`。
- **重生后仍下坠：** 确认传送后调用了 `ResetVerticalVelocity()` 和
  `Physics.SyncTransforms()`。

## 4. ChoiceRecorder.cs

- **文件路径：** `Assets/Scripts/ChoiceRecorder.cs`
- **职责：** 存储玩家的选门记录，并在后台累加 `HarassmentPressure`。
- **挂载位置：** 挂到场景中的 `ChoiceSystem` 空物体上。
- **需要的 Unity 组件：** 无。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `harassmentPressure` | float | 0 | 累积压力值，不在 UI 显示 |

### 核心方法与工作原理

- `Instance`：静态单例，`Awake()` 中赋值。
- `RecordChoice(gateIndex, choiceLabel, pressureDelta)`：记录一条选择日志，
  并用 `Mathf.Max(0f, current + pressureDelta)` 更新压力，保证不为负。
- `GetHarassmentPressure()`：返回当前压力值（供后续阶段使用）。

### 执行流程与调用关系

由 `ChoiceGate.Resolve()` 调用。不直接依赖其他脚本。

### 测试方法

Play Mode 下穿过不同门，查看 Console 中 `[ChoiceRecorder]` 日志确认选择与
压力值正确，且界面无任何压力显示。

## 5. ChoiceGate.cs

- **文件路径：** `Assets/Scripts/ChoiceGate.cs`
- **职责：** 一组双选门的逻辑：记录选择、禁用两扇门、推进检查点。
- **挂载位置：** 挂到每个 `Gate_X` 根物体上。
- **需要的 Unity 组件：** 无（子物体提供触发器与检查点）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `gateIndex` | int | 1 | 门组序号，从 1 开始 |
| `leftChoice` / `rightChoice` | string | 默不作声 / 加入转发 | 左右门选项文字 |
| `leftPressureDelta` / `rightPressureDelta` | float | 0 / 1 | 左右门压力增量 |
| `leftDoor` / `rightDoor` / `checkpoint` | 引用 | 空 | 自动从子物体装配 |

### 核心方法与工作原理

- `Awake()`：自动查找子物体中的 `Checkpoint` 和两个 `GateDoor`（按局部
  x 正负区分左右），无需手动拖拽。
- `ChooseLeft()` / `ChooseRight()`：只锁定本次选择方向（pending），不记录、
  不禁用门、不推进检查点。
- `CancelPending()`：清除未完成的待定选择（掉落后重选时调用）。
- `IsResolved`：只读属性，供自动奔跑器确认是否已成功穿门。
- `Resolve(GateDoor door)`：由 `GateDoor` 在玩家真正穿门时调用；只有
  「已锁定选择 + 实际穿过的门与所选一致」时才记录选择、禁用两扇门、推进
  检查点；穿过未选择的门会被拒绝且不记录。

### 执行流程与调用关系

自动奔跑器先调用 `ChooseLeft/ChooseRight`；玩家穿门时 `GateDoor` 触发
`Resolve()`，`Resolve()` 再调用 `ChoiceRecorder.RecordChoice()` 和
`FallRespawn.SetCheckpoint()`。

## 6. GateDoor.cs

- **文件路径：** `Assets/Scripts/GateDoor.cs`
- **职责：** 单扇门的触发器，检测玩家穿过后通知父 `ChoiceGate`。
- **挂载位置：** 挂到每扇门后方的 `LeftTrigger` / `RightTrigger` 物体上。
- **需要的 Unity 组件：** `Collider`（触发器），运行时自动加 `Rigidbody`。

### 核心方法与工作原理

- `Awake()`：自动找到父级 `ChoiceGate`，并确保有 kinematic `Rigidbody`
  （否则 CharacterController 不会派发 `OnTriggerEnter`）。
- `OnTriggerEnter(Collider other)`：`other` 带 `CharacterController` 时，
  调用 `gate.Resolve(this)`。
- `Disable()`：禁用自身 Collider，使已完成的门不再触发。

### 执行流程与调用关系

只依赖父 `ChoiceGate`，不依赖其他脚本。

## 7. Phase1AutoRunner.cs

- **文件路径：** `Assets/Scripts/Phase1AutoRunner.cs`
- **职责：** Phase 1 自动奔跑状态机：自动前进、门前减速停止、等待 A/D
  选择、横向移动穿门、回中、进入下一组门或结束。
- **挂载位置：** 挂到场景中的 `Phase1Runner` 物体上（与 UI 同物体）。
- **需要的 Unity 组件：** 无（使用 `Player` 的 `CharacterController`）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `runSpeed` | float | 6 | 自动奔跑速度 |
| `approachDistance` | float | 4 | 距停止点多远开始减速 |
| `stopDistance` | float | 2.5 | 门前停止距离 |
| `passDistance` | float | 2.5 | 穿门后再前进多远 |
| `lateralSpeed` | float | 3 | 横向移动/回中速度 |
| `gravity` | float | -20 | 垂直重力加速度 |
| `doorX` | float | 1.95 | 左右门横向目标 x |
| `player` | Transform | 空 | 自动找 `Player` |

### 核心方法与工作原理

- `Awake()`：缓存 `CharacterController`、禁用 `PlayerController`、按 z 升序
  收集所有 `ChoiceGate`。
- `Update()`：按状态计算 x/z 速度，施加重力，调用 `controller.Move`。
- `UpdateRunning()`：前进并按剩余距离减速，到达停止点后进入 `Choosing`。
- `UpdateChoosing()`：读取 A/D，调用 `ChooseLeft/ChooseRight` 后进入
  `MovingToDoor`（无倒计时，可无限等待）。
- `UpdateMovingToDoor()`：先横向到目标门，再向前穿门直到
  `player.z >= gate.z + passDistance`；若仍未 `IsResolved` 则记录错误；之后
  回中。
- `UpdateReturningToCenter()`：横向回 x=0，推进 `gateIndex`。
- `ApplyGravity()`：与 PlayerController 相同的接地/重力处理，保证贴地。

### 执行流程与调用关系

驱动 `Player` 的 `CharacterController`；调用 `ChoiceGate.ChooseLeft/Right`、
`ChoiceGate.IsResolved`；通过 `Phase1ChoiceUI` 显示/隐藏提示。

## 8. Phase1ChoiceUI.cs

- **文件路径：** `Assets/Scripts/Phase1ChoiceUI.cs`
- **职责：** 显示/隐藏屏幕上的左右选项、操作提示和完成提示。
- **挂载位置：** 挂到 `Phase1Runner` 上。
- **需要的 Unity 组件：** 同物体下的 Canvas 与 Text 子物体（自动查找）。

### 核心方法与工作原理

- `Awake()`：按名称查找 `PromptRoot/LeftText`、`RightText`、`PromptText`
  和 `CompleteText`，并默认隐藏。
- `ShowOptions(left, right)`：显示左右选项与「按 A / 按 D」提示。
- `HideOptions()`：隐藏选项提示。
- `ShowComplete()`：显示「Phase 1 完成」。

## 9. 场景结构（SampleScene，里程碑 3.1 后）

- `Ground`：安全地板，Position (0,-20,35)、Scale (80,1,120)。
- `Phase1Runway`：连续平地（8,1,87）@(0,-0.5,31.5)，覆盖 z=-12..75。
- `Player`：Position (0,0.1,-10)，挂 `CharacterController`（Center=(0,1,0)、
  Height=2、Radius=0.5）和 `PlayerController`；子物体 `Visual`（无碰撞体）。
- `Main Camera`：挂 `CameraFollow`。
- `RespawnPoint`：起点重生点，Position (0,1,-10)。
- `RespawnSystem`：挂 `FallRespawn`。
- `ChoiceSystem`：挂 `ChoiceRecorder`。
- `Phase1Runner`：挂 `Phase1AutoRunner` + `Phase1ChoiceUI` + Canvas，含
  `PromptRoot`（LeftText/RightText/PromptText）与 `CompleteText`。
- 5 组门 `Gate_1..Gate_5`：每组合 `ChoiceGate` + 左/右透明门板（无碰撞）+
  左/右触发器（`GateDoor` + trigger BoxCollider + kinematic Rigidbody）+
  中央分隔柱 + 两侧挡墙 + `Checkpoint` 子物体 + 左/右 `TextMesh` 标签。
- 8 块浮动面板 `Panel_1..Panel_8`：半透明 Board + 占位文字，位于跑道两侧。
- 已禁用（保留给 Phase 2）：`Platform_Start`、`Platform_2`、`Platform_3`、
  `Platform_4`、`Platform_5`、`Platform_End`、`Platform_7`、`Hurdle_1/2/3`、
  `TallBlock`。

## 10. 测试记录

### 里程碑 1（基础移动与相机）

- 编译 0 错误、0 警告；重力/着地、相机跟随、`CharacterController.Move`
  均正常。

### 里程碑 2（基础跑酷与临时掉落重生）

- 编译 0 错误、0 警告；掉落回起点重生正常。

### 里程碑 3（选门、选择记录、检查点重生）

- 编译 0 错误、0 警告；场景已保存。
- 自动化验证通过：玩家穿过 Gate_1 右门后 Console 记录「Gate 1: 加入转发」
  且压力从 0 变 1；随后把玩家放到 (0,-10,20)，`FallRespawn` 自动回到
  CP1 (0,0.08,2)，证明过门后检查点推进与掉落重生链路正常。
- 压力钳制：`Mathf.Max(0, ...)` 使压力不为负。
- 待手动测试：完整跑完 5 道门、跳过缺口/矮栏、绕过 `TallBlock`、门的
  半透明外观与文字可读性、以及从平台边缘/两门之间无法绕过。

### 里程碑 3.1（自动奔跑 + A/D 选择门）

- 编译 0 错误、0 警告；场景已保存。
- 自动化验证：玩家从 z=-10 自动奔跑并停在 Gate_1 前 z≈-2.5（贴地
  y≈0.08）；`ChooseLeft` 后调用右门 `Resolve` 被拒绝（未记录、未推进），
  调用左门 `Resolve` 成功记录且压力为 0（左门为「默不作声」）。
- 待手动测试：A/D 选择后横向移动、穿门、回中、连续完成 5 组门、UI 文字
  可读性、Phase 1 完成提示。
