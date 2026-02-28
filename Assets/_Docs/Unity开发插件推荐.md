# 为了快速实现移动端SCP秘密实验室MVP，推荐的Unity商用插件和开源项目

> 对应设计文档：[移动端SCP秘密实验室移植设计.md](移动端SCP秘密实验室移植设计.md)
> 渲染管线：URP（Universal Render Pipeline）
> 目标平台：iOS + Android

---

## 1. 网络与多人联机

| 插件 | 价格 | 用途 |
|------|------|------|
| **Photon Fusion 2** | 免费（按在线人数付费） | 核心网络框架。状态同步、客户端预测、Tick 同步、房间管理、匹配。替代设计文档中的 PUN 2，Fusion 2 是 Photon 当代产品，API 更现代、性能更好，支持 Host/Server 和 Shared 两种拓扑 |
| **Photon Voice 2** | 免费（随 Fusion 授权） | 语音通话。与 Fusion 2 原生集成（FusionVoiceClient + VoiceNetworkObject），支持频道隔离（可实现阵营语音频道）、Push-to-Talk、3D 空间音频。替代设计文档中的 Agora 方案，减少第三方依赖 |

**开源参考：**
- [Photon Fusion Simple FPS Sample](https://github.com/hathora/fusion-simple-fps-hathora) — Fusion 2 官方 FPS 示例，含射击同步、角色控制器、房间管理的完整参考实现

---

## 2. 移动端输入

| 插件 | 价格 | 用途 |
|------|------|------|
| **Joystick Pack** (Fenerax Studios) | 免费 (Asset Store) | 虚拟摇杆。包含 Fixed / Floating / Dynamic 三种模式，开箱即用，覆盖左侧移动摇杆需求 |
| **Ultimate Joystick** | $20 (Asset Store) | 进阶虚拟摇杆（如果 Joystick Pack 不满足需求）。3.0 版本，带 Inspector 可视化配置、场景 Gizmo、一行代码集成 |
| **Unity Input System** | 免费（内置） | 触屏按钮映射、射击/互动/装填/冲刺等按钮的统一输入管理 |

---

## 3. FPS 框架与射击系统

选择 **方案 A**（整合框架）或 **方案 B**（轻量组合），根据团队经验决定：

### 方案 A：整合 FPS 框架

| 插件 | 价格 | 用途 |
|------|------|------|
| **NeoFPS** | $75 (Asset Store) | 完整的 FPS 工具包：第一人称角色控制器、武器系统（射线/物理弹道）、弹药管理、背包系统、交互系统、HUD 模板。支持 Built-in / URP / HDRP。可大幅减少第一二周的开发量（角色控制 + 武器 + 物品栏），但需要适配 Photon Fusion 网络同步 |
| **Ultimate Character Controller（Opsive）** | ~$80 (Asset Store) | 通用角色控制框架（可一套同时覆盖第一/第三人称、移动/跳跃/攀爬等），生态完整、扩展性强；但「FPS 射击与武器」通常需要再叠加其 Shooter/Inventory 等模块并做整合，学习曲线和集成工作量更大，同样需要适配 Photon Fusion 网络同步 |

**NeoFPS vs UCC（Opsive）怎么选（以 FPS + Fusion + 4 周 MVP 为目标）：**
- **更适合纯 FPS、追求最快出结果**：选 **NeoFPS**。它的“第一人称射击闭环”更完整（武器/弹药/HUD/交互/背包都围绕 FPS 设计），你要做的主要是“把这些系统的关键状态接到 Fusion 同步上”。
- **更适合未来要做第一/第三人称切换、或把角色能力系统做成通用框架**：选 **UCC**。但要接受：想达到 NeoFPS 那种开箱即用的 FPS 完整度，通常需要额外模块 + 更强的工程化整合能力，MVP 期更容易超工期。
- **网络适配难度（Fusion）**：两者都不是“原生 Fusion 框架”，都要做网络层改造。实践上，NeoFPS 需要同步的“武器/弹药/开火/命中反馈”比较集中；UCC 体系更通用，牵涉面更广，Fusion 适配往往更像“给一个大框架换骨架”，风险更高。
- **移动端（触控）**：两者都能接 Unity Input System，但 NeoFPS 直接面向 FPS 的按钮布局更顺手；UCC 的通用输入映射会更灵活，但也更需要你自己设计移动端交互层。

### 方案 B：轻量组合

| 插件 | 价格 | 用途 |
|------|------|------|
| **FS Shooter System** | $35 (Asset Store) | 射击系统：含 6 种武器模板（手枪、步枪等）、射线射击、伤害计算、弹药装填。仅提供战斗部分，角色控制器需自行实现 |
| 自定义 CharacterController | 免费 | 基于 Unity CharacterController + Fusion NetworkCharacterController 自行实现移动/冲刺/碰撞 |

**更好的方案（如果你最在意 Fusion 网络质量 / 可控性）：**
- **Fusion Simple FPS Sample（参考实现） + 自研移动/射击**：移动直接沿用/改造示例的预测与回滚思路，射击用射线+服务器判定（或 Host 判定）逐步加功能。这条路开发量更大，但“网络正确性”和“可维护性”通常最好。
- **Kinematic Character Controller（KCC） + Fusion**（可选）：用 KCC 做高质量移动（斜坡/台阶/地面检测手感更稳），再把关键输入/状态接 Fusion。适合你们对移动手感要求高、且愿意投入一些底层整合时间的情况。

**开源参考：**
- [Brackeys MultiplayerFPS](https://github.com/Brackeys/MultiplayerFPS-Tutorial) — 650+ Stars，Unity 多人 FPS 教程项目，适合学习基础架构
- [Unity FPS Microgame](https://learn.unity.com) — Unity 官方 FPS 模板，含角色控制、射击、敌人 AI 的基础实现

---

## 4. AI 系统（SCP-049 僵尸 AI）

| 插件 | 价格 | 用途 |
|------|------|------|
| **Unity NavMesh** | 免费（内置） | 路径导航。为 SCP-049-2 僵尸提供自动寻路，NavMeshAgent 追踪最近人类玩家。静态地图烘焙 NavMesh 即可，MVP 足够 |
| **Behavior Designer** | $80 (Asset Store) | 行为树（可选）。如果僵尸 AI 需要更复杂的行为（巡逻/追踪/攻击状态切换），行为树比手写状态机更易维护。MVP 阶段用简单状态机 + NavMesh 也可以，后续迭代再引入 |

---

## 5. 关卡设计与原型搭建

| 插件 | 价格 | 用途 |
|------|------|------|
| **ProBuilder** | 免费（内置） | 灰盒搭建。直接在 Unity 编辑器内建模，用于快速构建 Site-02 Compact 和 Site-07 Split 两张地图的 15+ 房间几何体。支持挤出、内缩、布尔运算、UV 展开 |
| **ProGrids** | 免费（内置） | 网格对齐。模块化走廊拼接时保证精确对齐，配合 ProBuilder 使用 |

---

## 6. 3D 美术资源（地图/环境）

| 资源 | 价格 | 用途 |
|------|------|------|
| **Modular Sci-Fi Corridor** (Asset Store) | 免费 | 低多边形科幻走廊模块（24 个预制件），支持 URP。用于拼接 SCP 设施走廊、通道 |
| **Sci-Fi Facility** | 免费 | 设施内部环境套件，含墙壁、地板、门框等模块化部件 |
| **Sci-fi Laboratory - Modular Interior and Props** (Mixall Studio) | ~$20 (Asset Store) | 实验室设备、墙壁（10 种）、地板（10 种）、楼梯、控制台等。适合 SCP-914 升级室、收容间的布置 |
| **Modular Horror Corridor** | $10 (Asset Store) | 恐怖风格走廊，含锈蚀管道、悬挂电缆等氛围道具。为设施增加 SCP 恐怖感 |

---

## 7. 角色与武器模型

| 资源 | 价格 | 用途 |
|------|------|------|
| **FPS Handy Hands** | $20 (Asset Store) | 第一人称手臂模型（男/女），5000 三角面，含骨骼绑定，可在编辑器中摆 Pose 或播放动画。用于手枪/步枪持握 |
| Asset Store 免费低多边形武器包 | 免费 | 搜索 "Low Poly Weapons" 可找到多个免费武器模型包，覆盖手枪/步枪基础需求 |

---

## 8. UI / HUD

| 插件 | 价格 | 用途 |
|------|------|------|
| **Easy Minimap System MT** | ~$30 (Asset Store) | 小地图 + 战争迷雾。支持圆形/方形地图、图标标注、迷雾状态存读、移动端优化。对应设计文档中左上角小地图需求 |
| **Mobile FPS Game GUI** | ~$9 (Asset Store) | 移动端 FPS 专用 UI 素材：射击/装填/互动按钮图标、准星、弹药显示等。加速 HUD 搭建 |
| **DOTween Pro** | $15 (Asset Store) | 高性能补间动画引擎。用于 C.A.S.S.I.E. 横幅滑入/滑出动画、阵营分配卡片淡入、UI 过渡效果、物品栏切换动效 |

---

## 9. 开发工具

| 插件 | 价格 | 用途 |
|------|------|------|
| **Odin Inspector & Serializer** | $55 (Asset Store) | 编辑器增强。用 Attribute 快速定义自定义 Inspector（武器数据、SCP 属性、门禁卡等级配置），无需写 Editor 脚本，加速数值调优 |
| **SRDebugger** | $30 (Asset Store) | 真机调试。无需连接编辑器即可在手机上查看日志、修改运行时变量、监控性能。4 周开发周期中的联调阶段非常关键 |
| **Feel** (More Mountains) | $40 (Asset Store) | 游戏手感/打击感。100+ 预设反馈效果（屏幕震动、受击闪烁、粒子爆发、后处理脉冲），用于射击反馈、SCP 技能触发、Tesla 电击、核弹爆炸等场景 |

---

## 10. 性能优化

| 插件 | 价格 | 用途 |
|------|------|------|
| **GPU Instancer** | $50 (Asset Store) | GPU 实例化渲染。重复走廊几何体的批量绘制、LOD 自动切换、视锥/遮挡剔除。对移动端 30fps 目标至关重要 |
| **Unity Profiler** | 免费（内置） | 性能分析。CPU/GPU/内存/网络 Profiler，定位瓶颈 |
| **Frame Debugger** | 免费（内置） | Draw Call 分析。逐帧查看渲染调用，优化批处理策略 |

---

## 11. 音频

| 插件 | 价格 | 用途 |
|------|------|------|
| **FMOD for Unity** | 免费（独立开发者/小团队免费） | 自适应音频引擎（可选）。用于 C.A.S.S.I.E. 广播音效、Tesla 电门音效、SCP 能力触发音效的动态混音。MVP 阶段也可用 Unity 内置 AudioSource 替代 |
| 免费音效资源 | 免费 | freesound.org、itch.io 上可找到 SCP 主题的恐怖音效、设施环境音、警报音效 |

---

## 12. 门禁卡与门系统

| 插件 | 价格 | 用途 |
|------|------|------|
| **Advanced Door & Key System Manager** | ~$15 (Asset Store) | 门控制 + 钥匙/门禁卡机制。含门动画、锁定/解锁逻辑、HUD 反馈、音效。可适配为 3 级门禁卡系统，减少自行实现门交互的工作量 |

---

## 总成本估算

| 类别 | 最低方案 | 推荐方案 |
|------|----------|----------|
| 网络（Fusion 2 + Voice 2） | 免费 | 免费 |
| 输入（Joystick Pack） | 免费 | $20（Ultimate Joystick） |
| FPS 框架 | 免费（自行实现） | $75（NeoFPS） |
| AI | 免费（NavMesh） | 免费 |
| 关卡工具 | 免费（ProBuilder） | 免费 |
| 3D 美术 | 免费 | ~$30 |
| 角色/武器 | 免费 | $20 |
| UI/HUD | $15（DOTween） | ~$54 |
| 开发工具 | 免费 | ~$125 |
| 性能优化 | 免费 | $50 |
| 音频 | 免费 | 免费 |
| 门系统 | 免费（自行实现） | ~$15 |
| **合计** | **~$15** | **~$389** |

> 推荐方案的 $389 投入可节省约 1-2 周开发时间，在 4 周 MVP 工期下投入产出比极高。

---

## 优先级建议

**第一周必装（P0）：**
- Photon Fusion 2 + Photon Voice 2
- Joystick Pack / Ultimate Joystick
- ProBuilder
- NeoFPS 或 FS Shooter System（取决于方案选择）

**第二周引入（P0-P1）：**
- DOTween Pro
- 3D 美术资源包
- FPS Handy Hands
- Advanced Door & Key System Manager

**第三周引入（P1）：**
- Easy Minimap System MT
- Feel
- Mobile FPS Game GUI
- FMOD（可选）

**第四周联调（P1-P2）：**
- SRDebugger
- GPU Instancer
- Odin Inspector（贯穿开发全程也可，越早引入越好）
