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

## 静态获取矩阵骨架

实机阶段将每个白名单单件物品和 61 本技能书展开为一行：`白名单名称 | index | DropInfo候选 | 在刷怪Respawn | 地图可达候选 | NPCGood候选 | 230 NPC匹配 | QuestReward/其他合法渠道 | 普通玩家实取证据 | 重登后状态 | 结论`。渠道为零时列“未发现静态渠道”，数据疑点记 `NEEDS_DB_DECISION`，不得自行改库。实机抽样要求低/中/高阶物品与书各 5 件，共 15 件，并保存操作前/后及服务端依据。
