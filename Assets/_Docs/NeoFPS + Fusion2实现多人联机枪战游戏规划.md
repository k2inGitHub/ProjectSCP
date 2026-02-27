# NeoFPS + Fusion 2 Shared Mode 最小 MVP

## 目标

多人进入同一房间，每人操作一个 NeoFPS 角色，能看到彼此移动、射击、掉血死亡。
不做延迟补偿、不做弹道预测、不做 AOI、不做复杂 UI。

---

## 核心原则

- **Fusion Shared Mode**: 每个客户端对自己的 NetworkObject 有 StateAuthority，直接写 `[Networked]` 状态
- **不修改 NeoFPS 源码**: 全部新代码放 `Assets/Scripts/Multiplayer/`
- **本地角色运行完整 NeoFPS 管线**: 远端玩家只同步位置/朝向/状态

---

## 已创建的脚本

| 文件 | 功能 |
|------|------|
| `Assets/Scripts/Multiplayer/GameManager.cs` | Fusion 启动 (Shared Mode)、IMGUI 房间 UI、OnPlayerJoined/Left 生成销毁角色 |
| `Assets/Scripts/Multiplayer/NetworkCharacterSync.cs` | 位置/朝向 `[Networked]` 同步、本地/远端组件开关 (输入、相机、运动控制器) |
| `Assets/Scripts/Multiplayer/NetworkHealthSync.cs` | 生命值 `[Networked]` 同步 + RPC 扣血 + 死亡检测 + 3 秒自动重生 |
| `Assets/Scripts/Multiplayer/NetworkDamageHandler.cs` | 替换 BasicDamageHandler，伤害走 RPC 路由到 StateAuthority |
| `Assets/Scripts/Multiplayer/NetworkFirearmEvents.cs` | 射击计数 `[Networked]` 同步，远端播放枪口音效 |

---

## 数据流

### 移动同步
- 本地: NeoFPS 输入 → MotionController → NeoCharacterController → transform
- NetworkCharacterSync.FixedUpdateNetwork(): transform → `[Networked] NetPosition/NetRotation`
- 远端: `[Networked]` → Lerp/Slerp 插值 → transform

### 伤害流程
1. 玩家 A 本地射击 (HitscanShooter raycast)
2. 命中玩家 B 的 collider 上的 NetworkDamageHandler
3. NetworkDamageHandler 调用 `B.NetworkHealthSync.RPC_TakeDamage(damage)`
4. RPC 送达 B 的 StateAuthority 客户端
5. B 客户端执行 `healthManager.AddDamage()`
6. B 的 `[Networked] NetHealth` 更新，同步到所有客户端

### 死亡/重生
- 本地检测 `onIsAliveChanged(false)` → 启动 3 秒计时器
- 计时结束 → 重置 health 到最大值 + Teleport 到 SpawnPoint
- `[Networked] NetIsAlive` 变化自动同步到远端

---

## 需要在 Unity Editor 手动完成的配置

### 1. 配置 Photon App ID
- 打开 Fusion Hub 窗口 (Fusion > Fusion Hub)
- 填入从 Photon Dashboard 获取的 App ID

### 2. 创建网络角色预制件
基于现有 NeoFPS 角色预制件 (如 DemoFacility 场景中的角色):
1. 复制现有角色预制件为新的 Variant
2. 在根 GameObject 上添加组件:
   - `NetworkObject`
   - `NetworkCharacterSync`
   - `NetworkHealthSync`
   - `NetworkFirearmEvents`
3. 在每个带有 `BasicDamageHandler` 的子物体 (body/head collider) 上:
   - 禁用或移除 `BasicDamageHandler`
   - 添加 `NetworkDamageHandler`（配置对应的 multiplier 和 critical 设置）
4. 移除 `FpsSoloCharacter` 组件 (或禁用)
5. 将预制件保存到 Resources 或注册为 Fusion NetworkPrefab

### 3. 创建启动场景 (Build Index 0)
1. 创建新场景 `MultiplayerLobby`
2. 添加空 GameObject，挂载 `GameManager` 组件
3. 在 Inspector 中设置:
   - `_playerPrefab`: 指向步骤 2 创建的网络角色预制件
   - `_gameSceneIndex`: 游戏场景的 Build Index (如 DemoFacility = 1)

### 4. 设置游戏场景 (Build Index 1)
- 确保场景中有至少一个 `SpawnPoint` 组件
- 确保 Build Settings 中场景顺序正确:
  - 0: MultiplayerLobby
  - 1: 游戏场景 (如 DemoFacility)

---

## 不做的事（MVP 范围外）

- 延迟补偿 / Lag Compensation
- 弹道预测 / 客户端预测
- AOI (Area of Interest)
- 复杂游戏模式 (记分板、击杀通知等)
- 第三人称模型 (远端玩家使用同样模型)
- 背包/武器切换同步
- 存档系统
- 美观 UI

---

## 工期估算

| 步骤 | 时间 |
|------|------|
| 脚本开发 | 已完成 |
| Unity Editor 配置 (预制件、场景) | 0.5 天 |
| Photon App ID 配置 + 首次联调 | 0.5 天 |
| Bug 修复和微调 | 1 天 |
| **总剩余工作** | **~2 天** |
