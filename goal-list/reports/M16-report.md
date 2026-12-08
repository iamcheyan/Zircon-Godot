# M16 hx90 白名单与可获取性验收记录

## 当前结果（2026-12-06）

M16 `IN_PROGRESS`。使用用户提供的本地 `mir3-website/data` JSON，与只读非 live `System.db` 副本（版本 `2026.10.18.8`）对账；导出前后文件哈希一致。未读取或修改 live DB。

| 副本集合 | 官网 JSON | 精确 join 摘要 | 当前判断 |
|---|---:|---|---|
| ItemInfo | 371 卡；366 条有索引 | 311 个唯一索引中 241 命中、70 未命中；47 条 source-confirmed 映射中 10 条未命中，另 60 个缺失索引仍为候选 | `BUG-004 / NEEDS_DB_DECISION`；不推断 live 缺失 |
| MagicInfo / Book | 61 技能 / 61 本书 | alignment 59 条 source-confirmed、2 条 candidate-only；技能职业分布 13/26/22，副本 RequiredClass 14/27/20；55 个英文名精确连接，54 个职业相同、52 个首级学习等级相同 | 技能映射与书/技能职业冲突待决，`BUG-003` |
| MonsterInfo / Stat | 191 种 | 188 条有索引、148 个唯一索引；89 个索引命中 126 行 MonsterInfo。43 种页面刷怪数为 0，其中 17 种与有刷怪的同索引条目共享索引，24 个索引对应活动 RespawnInfo | 3 条无直接索引；不将零刷怪条目判成缺怪，`BUG-006` |
| NPCInfo / NPCGood | 230 活动 NPC | 230/230 索引命中；230/230 地图代码与副本 Region→Map 匹配；227/230 坐标等于 PointRegion 中心 | 3 个坐标差异待决，`BUG-007` |
| MapInfo / MovementInfo / RespawnInfo | 627 图、1,757 连接、282 刷怪图 | 副本 627/627 地图文件名、1,757 条连接；2,156 条 RespawnInfo 的 Count 合计 70,664。官网逐图总和为 70,685，两个地图行合计多 21 | 总量一致，逐图差异待决，`BUG-005` |
| 技能书获取候选 | 61 本 Book | 49 本有关联活动怪物的 DropInfo，19 本出现在 NPCGood，12 本暂未见这两类来源 | 采集、任务、箱包等来源未全查；15 件普通玩家实取样本未做 |
| 任务 | 24 份攻略 | 副本有 38 条 QuestInfo；攻略与 QuestInfo 不是一对一 | 关联清单未全展开 |

## NEEDS_DB_DECISION

`BUG-003`–`BUG-007` 均只描述这份非 live 副本与本地 JSON 对账出的数据候选，不代表 live 服务端缺陷。详细物品索引、地图行和 NPC 坐标留在受限本机摘要；未把原始数据库行或精确 ID 提交到仓库。

## 未完成与边界

T-02 的 15 件普通玩家获取样本、T-03 怪物渲染/卡墙、T-04 传送连通实机检查仍未完成；副本与 live DB 等价未核实。没有修改数据库。

## hx90 静态输入复核（2026-12-06）

对用户提供的 JSON 根目录执行独立只读计数与 SHA-256 前缀复核：`items.json` 371 条（其中 366 条有 `zircon_index`），`skills.json` 61 条且职业分布战士/法师/道士为 13/26/22，`monsters.json` 191 条（188 条有索引、43 条 `totalSpawnCount=0`、3 条无索引），`missions.json` 24 条，`npcs.json` 230 条。alignment 实体复核包含 627 张地图记录及 respawn/store 等关系文件。

本段记录的是 2026-12-06 对当时提供的输入目录扫描结果；未在该输入目录找到副本，不代表后续已证明的掌机部署备份副本不存在。该日未读取 live `Debug/ServerCore/Database`，因此不新增当前数据库对账、可获取性、怪物实机或地图连通结论。
## hx90 静态地图连通审计复核（2026-12-06）

使用仓库实际路径 `tools/audit/maps_connections_audit.py`，显式读取用户资料站 wiki JSON、既有只读导出 workspace 和 `/home/tetsuya/mir2ei/Map`；脚本为纯离线 `.map` 解析，不联网、不读写 System.db。输出计数：磁盘地图 627；MovementInfo 1,039 条、2,078 个端点；端点可站 2,075、不可站 3；有序地图边 553，反向边 500，单向边 53；只进不出地图 34、只出不进地图 13。文件完整性为 588 张 14-byte stride、39 张 13-byte 变体、6 张与资料站尺寸不同。该结果是静态拓扑候选，不替代当前 live 数据等价或实机穿门；T-04 保持未验收。
公开汇总：[M16 本地 JSON 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。
## hx90 专用隔离副本 System.db 只读探针复核（2026-12-08）

使用已证明为非 live 来源的掌机部署备份 `tg5040-deploy-20261123/device-backup/Database/System.db` 与对应 `Users.db` 建立的临时副本 `/tmp/zircon-m00-isolated.VguFtc/Database`，只读运行 `SystemDbProbe --json`，输出到 `/tmp/m16-isolated-probe.4sutSZ`。探针报告版本 `2026.10.18.8`，导出完成且没有写回输入库；关键集合计数为 `ItemInfo=500`、`MagicInfo=61`、`MonsterInfo=126`、`NPCInfo=294`、`MapInfo=627`、`MovementInfo=1757`、`RespawnInfo=2156`、`DropInfo=5617`、`QuestInfo=38`、`QuestReward=38`。输出目录保留 `probe.log`、`meta.json`、JSON 集合文件和 `input-db.sha256`，输入副本未修改。

该轮只加强“可对账的非 live 副本已找到并可读取”的证据；不证明该副本与 live DB 等价，不证明 15 件普通玩家获取样本、卡墙或传送闭环，也不改变 `BUG-003`–`BUG-007` 的 `NEEDS_DB_DECISION` 口径。未启动服务或客户端，未读取或写入 live DB。
