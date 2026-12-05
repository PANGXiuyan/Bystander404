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
  `FallRespawn` 调用，避免被传送回起点后继续下坠。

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
- **职责：** 临时掉落检测。当玩家 Y 坐标低于阈值时，把玩家传送回重生点，
  并重置垂直速度。后续会被正式的检查点系统替换。
- **挂载位置：** 挂到场景中的 `RespawnSystem` 空物体上。
- **需要的 Unity 组件：** 无（使用 `Transform` 即可）。

### 重要变量与 Inspector 配置

| 变量 | 类型 | 默认值 | 作用 |
| --- | --- | --- | --- |
| `fallYThreshold` | float | -5 | 判定玩家掉落的 Y 阈值 |
| `respawnPoint` | Transform | 空 | 重生位置；留空时自动查找 `RespawnPoint` |
| `player` | Transform | 空 | 被监视的玩家；留空时自动查找 `Player` |

### 核心方法与工作原理

- `Awake()`：`player` 或 `respawnPoint` 为空时，分别用
  `GameObject.Find` 自动查找 `Player` 和 `RespawnPoint`，并缓存
  `PlayerController` 引用。
- `Update()`：每帧判断 `player.position.y < fallYThreshold`；满足时把
  玩家位置设为 `respawnPoint.position`，并调用
  `playerController.ResetVerticalVelocity()`。

### 执行流程与调用关系

每帧自驱动。只读取玩家 `Transform`，并调用 `PlayerController` 的
`ResetVerticalVelocity()`。与 `CameraFollow` 无直接关系。

### 测试方法

进入 Play Mode，故意跳进平台间的缺口；玩家掉到 Y < -5 后应被传送回
`RespawnPoint`，且不会继续下坠。

### 常见错误与排查

- **掉落后不重生：** 确认 `FallRespawn` 已挂到场景物体且启用；确认
  `fallYThreshold` 高于安全地板顶面；确认场景中有 `RespawnPoint`（或已在
  Inspector 中指定 `respawnPoint`）。
- **重生后仍继续下坠：** 确认重生时调用了
  `PlayerController.ResetVerticalVelocity()`。

## 4. 场景结构（SampleScene）

当前 `SampleScene` 包含以下内容：

- `Ground`：Cube，Position (0, -20, 20)、Scale (80, 1, 100)，作为路线
  下方的安全地板。
- `Player`：空物体，Position (0, 0.1, 0)，挂载 `CharacterController`
  （Center=(0,1,0)、Height=2、Radius=0.5）和 `PlayerController`。
- `Player/Visual`：Capsule 外观，无碰撞体，Local Position (0, 1, 0)。
- `Main Camera`：复用场景原有相机，挂载 `CameraFollow`。
- `RespawnPoint`：空物体，Position (0, 1, 0)，作为临时重生点。
- `RespawnSystem`：空物体，挂载 `FallRespawn`。
- 跑酷平台（均为 Cube，自带 BoxCollider）：
  - `Platform_Start`：(10,1,10) @ (0,-0.5,0)
  - `Platform_2`：(5,1,6) @ (0,-0.5,10)
  - `Platform_3`：(4,1,5) @ (0,0.3,17.5)
  - `Platform_4`：(3,1,4) @ (0,1.1,24)
  - `Platform_5`：(6,1,7) @ (0,0.3,31.5)
  - `Platform_End`：(8,1,10) @ (0,-0.5,42.5)
- 障碍物：`Hurdle_1` (1,1,1) @ (0,0.5,10)；`Hurdle_2` (1,1,1) @
  (0,1.3,30)；`Hurdle_3` (1,1,1) @ (0,1.3,33)；`TallBlock` (1,3,1) @
  (0,1.5,42.5)，需绕行。

## 5. 测试记录

### 里程碑 1（基础移动与相机）

- 编译 0 错误、0 警告。
- 重力/着地正常，相机跟随正常，`CharacterController.Move` 正常。

### 里程碑 2（基础跑酷路线与临时掉落重生）

- 编译 0 错误、0 警告，场景已保存。
- 掉落重生（自动化验证）：Play Mode 下把玩家位置设为 (0, -10, 20)，
  `FallRespawn` 将其传送回 `RespawnPoint` 并正常落地在 (0, 0.08, 0)，
  未继续下坠。
- 说明：平台跳跃、跨缺口和绕过 `TallBlock` 需要真实键盘输入，建议在
  Game View 聚焦时手动测试 WASD/Space；MCP 合成按键在编辑器 Play Mode
  下无法可靠驱动输入。
