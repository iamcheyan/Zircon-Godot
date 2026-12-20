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

## hx90 隔离副本获取关系与引用完整性复核 r02（2026-12-09）

对既有探针导出的 `/tmp/m16-isolated-probe.4sutSZ` JSON 与受保护本地资料站数据目录 `/home/tetsuya/.local/state/zircon-m16-inputs/mir3-website/data` 独立重算，输入为非 live 部署备份副本，System.db 版本 `2026.10.18.8`、SHA-256 `511595c3…dda865`。本轮未启动 ServerCore/客户端，未打开 live 数据库，也未修改数据库。

| 关系范围 | 只读结果 | 结论边界 |
|---|---|---|
| 关键非空外键 | DropInfo.Item/Monster、RespawnInfo.Monster/Region、MapRegion.Map、MovementInfo 两端、NPCInfo.Region/EntryPage、NPCGood.Item/Page、QuestReward.Quest/Item、MineInfo.Map/Item、StoreInfo.Item：非空悬空引用均为 0；ItemInfo.Drops 与 DropInfo 反向行差异为 0 | 证明这份副本的表引用闭合，不证明库与 live 等价 |
| 技能书来源 | 61 本 Book 中，49 本有 DropInfo，19 本有 NPCGood，12 本在本次检查的全部配置来源（DropInfo/NPCGood/QuestReward/Mine/Fishing/Store/Bundle/LootBox/Crafting）均无记录；55 个 MagicInfo 名称与书名精确匹配，6 个名称未精确匹配 | 配置关系命中不证明怪物从比奇可达、NPC 商品页可达或普通玩家实取；无来源名单及逐本矩阵保存在受限本机 JSON |
| 资料站已确认物品映射 | alignment 标记为 `source_confirmed` 的 47 项中，11 个 Index 不在此副本 ItemInfo；按已确认索引检查，有配置来源的 33 项，无上述来源的 14 项（其中 11 项同时缺于副本） | 只对已确认映射计数；其余官网候选映射不外推；继续按非 live 数据候选处理 `BUG-004` |
| 活动 NPC / 地图 | 资料站 230 个活动 NPC 索引均存在，且均有有效 Region 与 EntryPage 引用；627 个官网地图代码均能按 FileName 在副本 MapInfo 找到 | 引用存在不证明对话页面整条分支可达或地图可实机穿越 |

该结果补强 T-01/T-02 的非 live 静态关系覆盖，但不构成 15 件普通玩家获取样本，也不构成怪物外观/卡墙和传送连通的实机证据。`BUG-003`–`BUG-007` 保持 `NEEDS_DB_DECISION`；M16 保持 `IN_PROGRESS`，计数不变。

复算脚本与逐本/逐物品结果仅留在权限 0600 的 `/tmp/m16-static-relations-r2/`：`audit.py`、`result.json`、`input-sha256.txt`、`artifact-sha256.txt`。原始行级数据未提交。
## hx90 只读审计工具输入格式边界（2026-12-10）

本轮先核对 QA 分支、PC 中文专项工作树、隔离副本 hash、目标端口和进程；QA HEAD 与远端均为 `a6c4438b5e90b2d8416601d54a18129db4c67fed`，PC 工作树 clean，`System.db` 隔离副本与 `/home/tetsuya/mir2ei/Data/System.db` 均为 `511595c3…dda865`，`17000/17001` 及目标服务端口无监听，无 ServerCore/Godot 目标进程。

对当前受保护资料站的独立列表输入 `items.json`、`skills.json`、`monsters.json` 运行仓库 `tools/audit/items_audit.py`、`skills_audit.py`、`monsters_audit.py`，三者均在读取输入后退出：脚本要求旧的 `wiki_data_v2` 包装对象，而当前文件分别是 JSON 列表，因此发生 `AttributeError`/`TypeError`，未产生审计结论。该工具兼容性缺口不计为资料站或游戏 BUG；本轮不把失败输出当覆盖率证据。

已验证的 M16 r02 关系审计数字保持不变：本轮没有启动 ServerCore/客户端，没有读取或写入 live DB，没有新增 PASS、BUG 或 `NEEDS_DB_DECISION` 条目；T-02 的 15 件普通玩家实取样本、T-03 怪物渲染/卡墙和 T-04 传送连通实机仍未完成。M16 继续 `IN_PROGRESS`。

## 数据所有者审阅清单（未签核）

依据非 live 副本与既有只读导出，以下均保留 `NEEDS_DB_DECISION`；未修改数据库，亦不将差异外推到目标环境。审阅前须先确认资料站输入、alignment 与副本的版本和身份索引是否等价。

| 条目 | 可复核证据 | 待裁决问题 |
|---|---|---|
| BUG-003 | 61 技能中 alignment 59 条 source-confirmed、2 条 candidate-only；55 个技能/书名精确连接中 1 个职业及 3 个首级学习等级不同。 | 确认冲突项权威职业、技能书及等级；未确认候选不得直接写库。 |
| BUG-004 | r01 公布的 47 条 source-confirmed / 10 条未命中来自 2026-09 审计摘要。2026-09 `item-manifest.json` 有 47 条 `confirmed-name` 候选；alignment-browser metadata 的 `alignment_manifest` hash=`55c3663e…` 对应同目录完整 `manifest.json`，workspace ItemInfo hash=`5e871b…` 所指的 1,078 行快照文件未找到。当前可见 2026-10 `_baseline/ItemInfo.json` 为 326 行/hash=`d6c9c9…`，非该 snapshot；用 47 个候选 Index 与它 join 得 11 项缺失，**不能复现或否证 r01 的 10**。r02 使用当前显式 alignment 与另一非 live DB，得 11 项。 | `NEEDS_DB_DECISION` 保持；需 r01 hash-bound workspace ItemInfo 与 predicate/行级清单才能复核 10。替代快照 join 不外推至 r01、当前 DB 或 live。 |
| BUG-005 | r01 网站 Map Ecology 总量为 70,685、workspace 总量 70,664，报告称净差 +21/2 图；同批公开材料未附逐图差值。旧 DBEditor baseline 当前保留版本不等于 meta 所记 hash-bound workspace snapshot；所存 Map Ecology manifest 只有 family 候选，旧地图 audit JSON 只有分类 respawn_cross 汇总。 | `NEEDS_DB_DECISION` 保持；r01 +21 两张图的逐图 totals/delta 与生成逻辑未找到。r02 另代副本的 11 行/−3,051 不能替代或解释 r01；需相同 hash-bound 网站 maps、workspace DB、算法与行级结果后重算。 |
| BUG-006 | 191 条资料站怪物中 3 条无直接索引；其中 1 条有候选，2 条无 alignment 候选且名称未精确命中。 | 审核身份与别名；未确认前不分配索引。 |
| BUG-007 | 230/230 活动 NPC 索引及地图代码命中，227/230 官网坐标与副本 PointRegion 中心一致。 | 确认两个坐标字段是否表达同一位置和目标版本，再裁决 3 条差异。 |

受限行级证据：`/tmp/m16-static-relations-r2/summary.json`、`result.json`、`audit.py`、`input-sha256.txt`、`artifact-sha256.txt` 与 `/tmp/m16-isolated-probe.4sutSZ/` 导出；早期汇总见既有 M16 r01 公开报告。当前仅整理证据，不代替数据所有者签核。

## 2026-12-20 continuous route handoff

- No new full whitelist acquisition or live spawn audit was run after M15. Existing static JSON/System.db coverage, relationship audit and NEEDS_DB_DECISION items remain authoritative; live equivalence and 15-item real acquisition are still unverified.
- No new M16 result is claimed. This is the final module handoff for the current continuous route; unresolved module blockers and data decisions remain explicitly listed in the existing report and BUGS ledger.
