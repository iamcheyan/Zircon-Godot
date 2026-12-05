# M16 hx90 白名单与可获取性验收记录

## 当前结果（2026-12-05）

M16 `IN_PROGRESS`。只读导出一份非 live 的一次性 `System.db` 副本，版本 `2026.10.18.8`；文件设为只读，导出前后 hash 相同。未读取或修改 ServerCore 正在使用的数据库。

官方本地 JSON 路径 `/home/tetsuya/development/mir3-website/data/` 不存在于此主机；本轮改用官方公开页面作为可见白名单。页面仅暴露渲染后的候选 Index，未暴露原始 `game.zircon_index`。因此以下是候选核对，不是完整 whitelist join，也不证明副本与 live DB 相同。

| 副本集合 | 记录数/摘要 | 官网可见值 | 本轮判断 |
|---|---:|---:|---|
| ItemInfo | 500 | 371 卡（366 单件 + 5 套装总览） | 302 个唯一渲染候选 Index 中 241 个命中；其他来源未全部 join |
| MagicInfo / ItemType=Book | 61 / 61 | 61 技能，职业 13 / 26 / 22 | 数量相同；副本 RequiredClass 为 14 / 27 / 20；技能书按英文名连接 55 个，54 个职业相同、52 个首级学习等级相同 |
| MonsterInfo / MonsterInfoStat | 126 / 1,391 | 191 种 | 152 个页面条目有候选 Index，114 个候选命中；未据候选差异判漏库 |
| NPCInfo / NPCGood | 294 / 932 | 230 活动 NPC | 230 个官网展示 ID 在副本 NPCInfo 中命中；实机入口/服务未验证 |
| MapInfo / MovementInfo / RespawnInfo | 627 / 1,757 / 2,156 | 627 图、1,757 连接、282 刷怪图、70,664 刷新总量 | MapInfo FileName 627/627 命中；Respawn Count 合计 70,664、282 图，与官网汇总一致；不等于 live 等价或实机可达 |
| DropInfo / QuestInfo / QuestReward | 5,617 / 38 / 38 | 24 份任务攻略 | 候选掉落/任务关系未全部展开；攻略与 QuestInfo 非一对一 |

## NEEDS_DB_DECISION

副本中同名 `Reflect Damage` 技能书与 MagicInfo 的职业字段不同。官网将 `移花接玉`、`阴阳法环` 列为道士技能，但其网页 Index 标为“候选/待复核”，对应副本职业字段不是道士。此项登记 `BUG-003 / NEEDS_DB_DECISION`，不改数据库、不声称已确认产品 BUG。

T-02 候选获取关系：61 本 Book 中 49 本存在 DropInfo 且关联有 RespawnInfo 的怪物，19 本出现在 NPCGood；12 本暂未见这两类来源。对 302 个物品候选索引，241 个命中 ItemInfo，其中 183 个有正 Chance 且关联活动怪物掉落、55 个有 NPCGood，48 个暂未见 DropInfo/NPCGood。任务、采集、箱包等来源和 15 件普通玩家实取抽样未完成，不能据此称为“死物品”。

## 未完成与隐私

T-01/T-02 的全量精确 join 仍受原始网站 JSON 缺失阻塞；副本与 live 文件等价未核实。T-03 怪物渲染/卡墙和 T-04 传送连通实机检查未做。导出 JSON 保存在受限本机目录；没有公开数据库原始行或日志。

公开摘要：[M16 副本快照核查 r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-05-hx90-r03/README.md)。
