# 比较以下几个框架 哪个最适合该项目，先不考虑开发周期以终为始，或者给出其他最优解

---

## 结论先行

**推荐方案：Photon Fusion 2 KCC + 自研玩法层（不使用以上任何框架）**

四个候选方案都存在同一个根本矛盾：它们的联机层基于 PUN 2（或纯单机），而项目确定使用 Photon Fusion 2 Shared Mode。将 PUN 2 的框架迁移到 Fusion 2 不是"换个网络库"的工作量——两者的架构模型完全不同（事件驱动 vs Tick-Based 状态同步），需要重写几乎所有网络相关代码。此时框架的"联机开箱即用"价值归零，反而因为黑盒耦合增加了改造阻力。

**最优解是：Fusion 2 官方 KCC（Kinematic Character Controller）Addon + Fusion 2 官方 Sample 项目为骨架，自研项目特有的玩法系统。** 下面先逐一分析四个候选方案，再详述最优解。

---

## 候选方案逐一评估

### 方案 A：MFPS Mobile + PUN/自实现 Fusion 对战
https://assetstore.unity.com/packages/templates/packs/mfps-mobile-245213

| 维度 | 评估 |
|------|------|
| **定位** | 移动端多人 FPS 完整模板，基于 MFPS 2.0 移动优化版 |
| **网络层** | 深度绑定 Photon PUN 2，所有同步逻辑（位置/武器/击杀/计分）都走 PUN 2 API |
| **移动端适配** | ✅ 已针对 iOS/Android 优化，触控输入/性能预设开箱即用 |
| **玩法匹配度** | ❌ 低。MFPS 是竞技 FPS 模板（TDM/FFA/CTF），无非对称阵营、无门禁卡系统、无 SCP 能力、无 914 升级器等 RPG/恐怖元素。核心玩法循环与 SCP 项目几乎无交集 |
| **Fusion 2 迁移成本** | 🔴 极高。MFPS 的网络层与玩法层深度耦合（PhotonView 驱动的武器同步、击杀通知、积分板），迁移到 Fusion 2 等于重写整个框架的网络通信 |
| **价格** | $95-$250（含移动版授权） |
| **结论** | **不推荐。** 买来能复用的只有触控输入 UI 和基础武器动画逻辑，但这些单独买更便宜（Joystick Pack 免费 + Animated FPS Weapons Pack $20）。为了这些复用零件去啃一个 PUN 2 深度绑定的黑盒框架得不偿失 |

### 方案 B：NeoFPS + 自实现 Fusion 对战
https://assetstore.unity.com/packages/tools/game-toolkits/neofps-fps-controller-template-toolkit-150179

| 维度 | 评估 |
|------|------|
| **定位** | FPS 单机控制器 + 工具包，不是多人框架 |
| **网络层** | ⚠️ 无官方联机支持。社区有一个半成品 Mirror 集成（GitHub 上仅 2 把武器可用），无 Fusion 集成 |
| **移动端适配** | ✅ v1.1.31 新增了触控控制支持 |
| **玩法匹配度** | 🟡 中等偏上。NeoFPS 的 Motion Graph FSM 和模块化武器系统（射击/装填/瞄准模块化）设计哲学优秀，物品交互、存档系统也较完整。非 FPS 射击玩法（SCP 能力、门禁、914）仍需自研 |
| **Fusion 2 迁移成本** | 🟡 中等。NeoFPS 本身是单机架构，没有 PUN 2 的包袱要拆，理论上可以在其角色控制器之上叠加 Fusion 2 NetworkBehaviour。但需要将 NeoFPS 的 MotionGraph、武器状态机等全部适配为 Fusion 2 的 [Networked] 属性 + FixedUpdateNetwork 驱动，工作量不小且容易踩坑（NeoFPS 的状态管理是自有 FSM，非 Fusion 原生） |
| **价格** | $70 |
| **结论** | **可选但非最优。** 在四个候选中是最"干净"的选项（无 PUN 包袱），但 Fusion 2 自带的 KCC Addon 已经提供了成熟的第一人称角色控制器（含预测/插值），再叠一层 NeoFPS 的控制器是重复造轮子。NeoFPS 的价值在于其武器系统设计理念，但 MVP 只有 2 把枪，手写更快 |

### 方案 C：MMFPSE + 自实现 Fusion 对战
https://assetstore.unity.com/packages/templates/systems/modular-multiplayer-fps-engine-photon-2-mmfpse-88064

| 维度 | 评估 |
|------|------|
| **定位** | 从零为多人设计的 FPS 引擎，PUN 2 一体化 |
| **网络层** | 深度绑定 PUN 2，且框架自带了一套精简版 PUN 2（不需要手动导入），意味着 PUN 2 嵌入更深，拆除更难 |
| **移动端适配** | 🟡 支持 URP，但未专门针对移动端优化触控输入 |
| **玩法匹配度** | ❌ 低。MMFPSE 面向传统竞技 FPS（DM/TDM/Domination/Gun Game），设计目标是 CoD/CS 式体验。无非对称阵营、无 SCP 能力、无门禁/物品系统 |
| **Fusion 2 迁移成本** | 🔴 极高。MMFPSE 号称"ground-up multiplayer"——意味着 PUN 2 渗透到了武器同步、玩家生成、计分、语音等所有子系统。迁移到 Fusion 2 等于推倒重来 |
| **价格** | $30（折后）-$60 |
| **结论** | **不推荐。** 与 MFPS Mobile 问题相同且更严重——PUN 2 嵌入更深、移动端适配更弱、玩法匹配度同样低 |

### 方案 D：UCC（Ultimate Character Controller）+ 自实现 Fusion 对战
https://assetstore.unity.com/packages/tools/game-toolkits/ultimate-character-controller-233710

| 维度 | 评估 |
|------|------|
| **定位** | 通用角色控制器（第一人称/第三人称），Opsive 出品 |
| **网络层** | 官方提供 PUN 2 Multiplayer Add-on（$25），**无 Fusion 2 支持**。且 PUN Add-on 使用客户端权威模型，不适合竞技/反作弊场景 |
| **移动端适配** | 🟡 通用 Unity 项目，无专门移动端优化 |
| **玩法匹配度** | 🟡 中等。UCC 是通用控制器，射击/近战/物品系统都有，可用于 SCP 项目。但 UCC 的学习曲线陡峭（文档量大、架构深、API 复杂），团队需要投入较多时间理解其内部事件系统和状态管理 |
| **Fusion 2 迁移成本** | 🔴 高。UCC 的 PUN Add-on 是客户端权威的补丁式集成，迁移到 Fusion 2 意味着重写角色同步、物品同步、射击判定的网络层。且 UCC 的内部架构封装度极高（大量抽象层），在其上叠加 Fusion 2 的 Tick-Based 网络逻辑会频繁撞上"UCC 内部状态管理 vs Fusion 2 状态权威"的冲突 |
| **价格** | $249（控制器）+ $25（PUN Add-on）= $274 |
| **结论** | **不推荐。** 最贵，学习曲线最陡，且 Fusion 2 集成阻力最大。UCC 的价值在于复杂单机/轻联机动作游戏，不适合 Fusion 2 Shared Mode 的对等架构 |

---

## 四方案对比总表

| 维度 | MFPS Mobile | NeoFPS | MMFPSE | UCC |
|------|-------------|--------|--------|-----|
| **网络层** | PUN 2 深度绑定 | 无联机 | PUN 2 深度绑定 | PUN 2 Add-on |
| **→ Fusion 2 迁移** | 🔴 重写 | 🟡 需适配 | 🔴 重写 | 🔴 重写 |
| **移动端** | ✅ 专门优化 | ✅ 触控支持 | 🟡 需手动适配 | 🟡 需手动适配 |
| **玩法匹配** | ❌ 竞技 FPS | 🟡 单机 FPS 工具 | ❌ 竞技 FPS | 🟡 通用控制器 |
| **SCP 能力适配** | ❌ 无基础 | 🟡 可扩展 | ❌ 无基础 | 🟡 可扩展 |
| **学习曲线** | 🟡 中 | 🟢 低-中 | 🟡 中 | 🔴 高 |
| **价格** | $95-$250 | $70 | $30-$60 | $274 |
| **可复用度** | 触控 UI + 武器动画 | 武器系统设计理念 | 几乎为零 | 角色状态机设计理念 |

---

## 最优解：Fusion 2 官方生态 + 自研玩法层

### 方案组成

```
┌──────────────────────────────────────────────────────────┐
│                    Photon Fusion 2 (核心)                  │
│  ┌──────────────────┐  ┌──────────────────────────────┐  │
│  │ Fusion KCC Addon │  │ Fusion Shared Mode Session   │  │
│  │ (角色控制器)      │  │ (房间/匹配/状态同步)          │  │
│  └──────────────────┘  └──────────────────────────────┘  │
├──────────────────────────────────────────────────────────┤
│                   自研玩法层（项目特有）                     │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌──────────────┐  │
│  │非对称阵营│ │门禁/914 │ │SCP 能力 │ │武器(2把即够) │  │
│  │分配系统  │ │物品系统 │ │状态机   │ │射击/装填     │  │
│  └─────────┘ └─────────┘ └─────────┘ └──────────────┘  │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌──────────────┐  │
│  │CASSIE   │ │核弹/LCZ │ │Bot AI   │ │增援重生      │  │
│  │广播系统  │ │收束机制 │ │NavMesh  │ │系统          │  │
│  └─────────┘ └─────────┘ └─────────┘ └──────────────┘  │
├──────────────────────────────────────────────────────────┤
│                   辅助工具（第三方资源）                     │
│  Joystick Pack(免费) · DOTween(免费) · Easy Save($17)   │
│  Animated FPS Weapons Pack($20) · 场景美术资源             │
└──────────────────────────────────────────────────────────┘
```

### 为什么这是最优解

**1. 消除架构冲突**

Fusion 2 的 Tick-Based 状态同步模型与 PUN 2 的事件/RPC 模型有本质差异。Fusion 2 中，所有游戏逻辑在 `FixedUpdateNetwork()` 中按 Tick 执行，状态通过 `[Networked]` 属性自动同步，客户端预测和回滚是内置的。在 PUN 2 框架之上叠加 Fusion 2 会导致"双状态管理"冲突——框架自身的状态管理和 Fusion 2 的状态权威打架。自研则从第一行代码就原生使用 Fusion 2 的模型。

**2. Fusion 2 KCC Addon 已覆盖角色控制器需求**

Photon 官方提供的 KCC（Kinematic Character Controller）Addon 是专为 Fusion 2 设计的角色控制器，内置：
- 移动/跳跃/冲刺/碰撞检测
- 客户端预测 + 服务器校正
- 与 `NetworkTransform` 的原生整合
- 可扩展的状态驱动架构

这比 NeoFPS/UCC 的控制器更适合 Fusion 2 项目，因为预测/回滚逻辑天然正确——不需要在第三方控制器上打补丁解决"预测状态不一致"的问题。

**3. 玩法层无论如何都要自研**

SCP 项目的核心系统——非对称阵营分配、SCP-173 注视机制、SCP-096 暴怒追踪、门禁卡梯度、SCP-914 升级器、核弹终局、LCZ 封锁、CASSIE 广播、增援重生——这些在任何现有 FPS 框架中都不存在。四个候选方案能省的只是"角色控制器 + 基础武器"，而 Fusion 2 KCC + 自写 2 把枪已经覆盖了这部分。

**4. 更低的总体风险和成本**

| 对比项 | 候选方案（最佳情况 NeoFPS） | 最优解 |
|--------|---------------------------|--------|
| 框架购买 | $70 (NeoFPS) | $0（Fusion 2 KCC 免费） |
| 辅助工具 | 同 | Joystick Pack(0) + DOTween(0) + FPS Weapons($20) |
| 网络集成 | 需要将 NeoFPS 的 FSM 适配到 Fusion 2 的 Tick 模型（高风险黑盒问题） | 原生 Fusion 2，无适配开销 |
| 武器系统 | NeoFPS 的模块化武器功能过剩（MVP 只有 2 把枪） | 自写 2 把枪：射线/弹道 + 弹匣 + 装填，约 1-2 天 |
| 调试效率 | 出 Bug 需在 NeoFPS 源码 + Fusion 2 交互边界排查 | 全栈自研代码，调试路径清晰 |

### Fusion 2 官方资源利用清单

| 资源 | 用途 | 来源 |
|------|------|------|
| **Fusion KCC Addon** | 第一人称移动/跳跃/冲刺/碰撞 + 网络预测 | Photon 官方免费 Addon |
| **Fusion BR Sample** | 参考其武器系统（射线/弹道射击）、物品拾取同步、角色生成管理 | Photon 官方示例项目 |
| **Fusion Shared Mode Sample** | 参考 Shared Mode 下的 Session 管理、State Authority 请求、玩家生成/退出 | Photon 官方示例项目 |
| **Fusion Tanknarok Sample** | 参考 Shared Mode 下的匹配大厅 UI、玩家就绪/倒计时逻辑 | Photon 官方示例项目 |

### 自研系统按周拆解（对齐开发里程碑）

| 周次 | 自研内容 | Fusion 2 相关 |
|------|----------|--------------|
| **W1** | FPS 角色控制器（KCC Addon）+ 触控输入 + Site-02 灰盒 | Fusion 2 Session + NetworkTransform + KCC 集成 |
| **W2** | 阵营系统 + 门禁/914/物品 + 武器(2把) + SCP 能力 + Bot 基础 | [Networked] 属性同步 + State Authority 管理 + TickTimer |
| **W3** | CASSIE + 核弹/LCZ + Tesla + 快捷指令/Ping + UI | RPC 广播 + 阵营过滤 + OnChanged 回调 |
| **W4** | 匹配系统 + 美术/优化 + 测试 | Fusion Session API + Photon Lobby |

---

## 补充：若执意选一个框架

如果团队对"从零写 FPS 武器系统"有心理门槛，或想用现成框架加速 W1-W2 的角色射击体验验证，**NeoFPS 是四个候选中唯一值得考虑的**。原因：

1. 无 PUN 2 历史包袱（最干净的代码基础）
2. 触控支持已有（v1.1.31+）
3. 武器系统模块化设计可供参考（即使最终重写网络层）
4. $70 价格合理，即使最终只用作设计参考也不亏

但需要清醒认识到：NeoFPS 的角色控制器在接入 Fusion 2 后需要被替换为 Fusion KCC（否则客户端预测会出问题），实际能复用的只有武器 FSM 的设计模式和 UI 布局——这个复用比不值得为此承担"理解 NeoFPS 架构 + 拆分网络层"的时间成本。

**最终建议维持：Fusion 2 KCC + 自研。**

