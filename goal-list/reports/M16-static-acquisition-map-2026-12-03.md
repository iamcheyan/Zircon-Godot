# M16 白名单获取关系与地图候选分类（离线准备）

- 本文件是 M00 前只读静态准备，不是 M16 验收报告。
- 未读取/导出本轮隔离 System.db，也未进行玩家获取、掉落或地图实走；所有渠道均标为“待数据库关系核实/实机验证”，没有 PASS。
- 白名单来源：本地 `mir3-website/data/items.json`、`skills.json`、`monsters.json`、`maps.json`、`missions.json`、`npcs.json`。

## 静态白名单规模

| 族群 | 条目 | 静态索引概况 | 实机结论 |
|---|---:|---|---|
| 单件物品 | 366 | 311 个独立 `zircon_index`；5 张套装总览卡无游戏索引 | 未核对当前 System.db/背包/商店/掉落 |
| 技能 | 61 | 战士 13、法师 26、道士 22 | 未核对 MagicInfo、技能书、技能窗或学习 |
| 怪物 | 191 | 188 条有 `zircon_index`（148 独立索引）；红蛇、猎鹰、粪虫无映射 | 未核实 MonsterInfo/Stat/Drop/Respawn |
| NPC | 230 | 16 类；115 条静态 `entry_page` 为空 | 空字段待实机点开，不据此判 BUG |
| 地图 | 627 | 1,757 条连接；17 安全区；38 套图；282 刷怪图 | 站点基准，未与隔离库做逐项对账 |
| 任务 | 24 | 静态任务攻略集合 | 未核对任务 NPC/目标/奖励关系 |

## 客户端名称翻译键静态对账

逐条使用资料站 `game.eng_name` 与客户端 `GodotClient/translations/db_names.json` 对应分类的英文键做只读精确查找。详细候选见 [`M16-translation-audit-2026-12-03.json`](M16-translation-audit-2026-12-03.json)。该比较不读取当前运行库、不确认 index 对应名称，也不验证客户端渲染；键缺失/中文值不同只列为待核对候选，不能直接判 BUG。

| 族群 | 站点行数 | 有游戏索引/英文键 | 翻译键命中 | 中文值与站点名称一致 | 待核对 |
|---|---:|---:|---:|---:|---|
| 单件物品 | 366 | 366 | 275 | 239 | 91 缺键 + 36 显示值不同 |
| 套装总览卡 | 5 | 排除 | — | — | 非单件物品，不进入逐项翻译键对账 |
| 怪物 | 191 | 191 条含英文名映射 | 152 | 67 | 39 缺键 + 85 显示值不同 |
| NPC | 230 | 229 条有英文别名 | 229/229 别名键命中 | 不直接比较 `name_zh`（英文别名翻译与本地 NPC 名字段语义不同） | 1 条缺英文别名 |

## 获取链关系图（待 join 当前 System.db）

```mermaid
flowchart LR
  W[白名单单件物品 / 技能书] --> D[DropInfo: Monster + Item + Chance + DropSet]
  D --> M[MonsterInfo / MonsterInfoStat]
  M --> R[RespawnInfo: 活动刷怪配置]
  R --> MAP[MapInfo: 地图与区域]
  MAP --> LINK[MovementInfo / 传送 NPC: 有向可达候选]
  W --> SHOP[NPCGood: NPC 售卖]
  SHOP --> NPC[NPCInfo: 地图、位置、脚本入口]
  NPC --> LINK
  W --> Q[QuestReward / 任务目标与任务链]
  Q --> QNPC[任务可接 NPC 与可达地图]
  Q --> M
  W --> MINE[MineInfo / FishingInfo / LootBoxInfo / BundleInfo / 出生装]
```

静态关系 join 必须分别验证：怪物配置掉落不等于怪物正在刷；RespawnInfo 不等于玩家能到达地图；NPCGood 不等于 NPC 可到达或对话页能打开；QuestReward 不等于目标可完成或奖励可领取。任何单条静态边都不能直接算“可获取”。

## 数据关系待核对字段

| 路径 | 关联键/要点 | 需输出的状态 |
|---|---|---|
| 物品 | 白名单 `game.zircon_index` → ItemInfo；唯一 index 去重但保留 366 条资料站记录 | 命中/缺失/索引复用/名称差异；5 张展示卡单独排除 |
| 技能书 | 61 技能 → MagicInfo 职业/等级/技能索引 → 对应 ItemInfo → DropInfo 或 NPCGood | 书本候选、职业等级约束、可售/可掉候选；最终需 UI 学习验证 |
| 怪物掉落 | ItemInfo → DropInfo（Chance/Amount/DropSet/PartOnly）→ MonsterInfo → RespawnInfo → MapInfo | 无 Drop 行、Chance=0、无 Respawn、地图候选及 DropSet 门槛；Chance 为分母且 UserDrop 运势会改变单次观测 |
| NPC 售卖 | ItemInfo → NPCGood → NPCInfo → MapInfo | NPC 是否在 230 白名单、位置/地图与入口；需点击和实际扣费确认 |
| 任务产出 | ItemInfo → QuestReward → Quest/目标怪 → RespawnInfo/MapInfo → 接任务 NPC | 目标/入口/奖励关系齐全性；原库无 Item 引用的 3 行沿已知口径列明 |
| 采集/箱包 | ItemInfo → MineInfo / FishingInfo / LootBoxInfo / BundleInfo / 出生物品 | 地图/技能/工具/箱包来源和实际取得路径 |

## 地图连接候选分类

候选详情见 [`map-reachability-candidates-2026-12-03.json`](map-reachability-candidates-2026-12-03.json)。快照从地图文件名 `0` 沿 MovementInfo 有向边遍历；只反映拓扑，不含门槛、实例、任务和 NPC 传送入口。

| 分类 | 数量 | 当前解释 | 下一步证据 |
|---|---:|---|---|
| 有入/出边但从 `0` 不可达 | 74 | 可能为等级/副本/任务/实例或拓扑缺失，不能直接归 BUG | 逐张查 MovementInfo 门槛字段、传送 NPC 与副本入口，再由普通玩家实走代表路径 |
| 无入边 | 12 | 可能是入口遗漏、单向脚本/神石入口，或孤立地图 | 检查 NPC/脚本入口、服务端连接及地图边界 |
| 无出边 | 11 | 可能是终点/副本单向门、回城方式或真正陷阱 | 检查反向连接、回城/传送服务和普通玩家脱离路径 |
| 唯一不可站落点候选 | 1 | MovementInfo #4733：D9022 `(172,152)` → d903 `(196,161)` | 核对隔离服务器实际地图版本后实走穿门并验证落点可移动 |

另有准备报告记录 `d1602`、`d2101` 服务端/客户端地图文件 hash 不一致；须先确认隔离服务端实际加载目录与客户端只读资源版本。未证明同一资源版本前，不将离线落点审计推广到实机结论。

## 可用扫描快照的地图 join 结果

已将 `map-reachability-candidates-2026-12-03.json` 的 97 个候选按地图文件 ID 关联到 `mir3-website/data/maps.json`，并从既有只读 `server-scan.json` 补入 movement ID 与明确门槛字段。每行保留资料站中文名、类别、安全区、地图文件标记、刷怪总数/区域数、NPC 数、进/出 movement ID，以及显式门槛字段。97/97 均在资料站地图清单中。

| 拓扑分类 | 资料站类别 | 数量 | 资料站摘要 | 解释 |
|---|---|---:|---|---|
| 有入/出边但从 `0` 不可达 | 地下城/洞窟 | 70 | 26 张有刷怪，4 张有 NPC | 候选多为副本/分层地图；仍需核对入口服务/实例条件，不能据此判故障 |
| 有入/出边但从 `0` 不可达 | 其他 | 3 | 无刷怪摘要 | 需核实脚本入口或清理口径 |
| 有入/出边但从 `0` 不可达 | 城镇主城 | 1 | 有 NPC | 需核实普通地图/传送 NPC 的入口 |
| 无入边 | 地下城/洞窟 | 9 | 4 张有刷怪，1 张有 NPC | 可能为门外脚本入口或孤岛，待核实 |
| 无入边 | 其他 | 1 | 无刷怪/NPC 摘要 | 待查入口来源 |
| 无入边 | 城镇附属 | 2 | 1 张有 NPC | 待查 NPC/脚本入口 |
| 无出边 | 地下城/洞窟 | 9 | 5 张有刷怪 | 待查单向副本终点、回城服务或陷阱 |
| 无出边 | 其他 | 1 | 有 NPC | 待查传送服务或可接受终点 |
| 无出边 | 城镇附属 | 1 | 有 NPC | 待查返回入口 |

候选边字段审查结果：这 97 张地图关联到的 movement 边中，没有发现 `minLevel/maxLevel`、`needItem`、`needHole`、`instance` 或 `skip` 被设置的记录。全快照仅有 2 条显式 `minLevel=45` 连接，均进入地图文件 `8`，不关联这 97 个候选。`needSpawn=-1` 在 1,757 条记录中均出现；本阶段不推断该哨兵值的执行语义。各 movement id 和字段原值见候选 JSON。

地图候选 JSON 同时保留唯一 `destBad`：MovementInfo #4733，D9022 `(172,152)` → d903 `(196,161)`。这是既有离线地图解析结果，仍需在确认隔离服务端实际地图版本后复测落点。

## 当前获取路径数据限制

本轮可读的 `portal-goal-20261202/scan/server-scan.json` 只含地图清单与 MovementInfo；不含 ItemInfo、MagicInfo、DropInfo、NPCGood、NPCInfo、QuestReward、MineInfo 或 FishingInfo，因此不能从该快照计算 366 件物品/61 本技能书的当前获取 join。另有历史 `Mir3-Research/docs/database/views/README.md` 记载 244 张地图、309 种怪物等旧数据，与当前白名单 627 图/191 怪物规模不匹配，未将其旧表导出用于本轮命中率或渠道结论。扫描副本里的 `System.db` 是 MirDB 格式；轻量 SQLite 只读尝试按格式拒绝，本轮没有 build 探针或运行全库导出。

## 后续 System.db JSON 导出路径（尚未执行）

已只读检查 `Mir3-Research/Tools/SystemDbProbe/Program.cs`：`--json` 会按集合导出 `{count, rows}`，行含 `Index`；DBObject 引用输出为 `{Index, Name}`，适合按整数 Index 连接 ItemInfo、MagicInfo、DropInfo、MonsterInfo、RespawnInfo、NPCGood、NPCInfo、QuestReward、MineInfo、FishingInfo、LootBoxInfo 与 BundleInfo。

安全执行顺序：运行门和 UI 专项终态条件全部通过后，以四份已核对哈希之一复制到本轮私有临时副本；对副本再验 SHA，使用最终源 worktree 对应的探测器仅导出到本轮临时目录；对导出输入/输出保留哈希与非敏感摘要；完成 join 后将文件留在隔离 artifacts。绝不让探测器打开四份正式位置，也不把现有旧版 views 文档混入当前 join。探测器尚未构建/运行，任何集合命中数和获取渠道均待导出后计算。

因此以下关系保留为待当前 System.db 只读导出后的 join 方案，而不是已完成渠道结果：

- 白名单 `zircon_index` ↔ ItemInfo / MagicInfo / 技能书；
- ItemInfo ↔ DropInfo ↔ MonsterInfo ↔ RespawnInfo ↔ MapInfo；
- ItemInfo ↔ NPCGood ↔ NPCInfo ↔ 230 位活动 NPC；
- ItemInfo ↔ QuestReward / MineInfo / FishingInfo / LootBoxInfo / BundleInfo / 出生物品。

实机阶段将每个白名单单件物品和 61 本技能书展开为一行：`白名单名称 | index | DropInfo候选 | 在刷怪Respawn | 地图可达候选 | NPCGood候选 | 230 NPC匹配 | QuestReward/其他合法渠道 | 普通玩家实取证据 | 重登后状态 | 结论`。数据疑点记 `NEEDS_DB_DECISION`，不得自行改库。实机抽样要求低/中/高阶物品与书各 5 件，共 15 件，并保存操作前/后及服务端依据。
