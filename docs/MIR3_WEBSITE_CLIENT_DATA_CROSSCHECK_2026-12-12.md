# mir3-website 与 Zircon 完整客户端怪物/资源对照（2026-12-12）

> 用户确认网站与游戏实体间的复合映射准确。正确解释是：`mir3-website` 主怪物图鉴是精简/经典子集，Zircon 原版客户端资源和完整数据库范围更大。此处只读对照，不读写 live DB、不裁剪资源、不把网站子集外的怪物当成多余。

## 数据快照和版本

| 来源 | 版本/范围 | 关键数量 |
|---|---|---|
| 当前客户端 `Data/System.db` | 2026.10.18.8，SHA 前缀 `511595c3f5709d21` | MonsterInfo 126、ItemInfo 500、MagicInfo 61、MapInfo 627、NPCInfo 294 |
| fuller 历史 `System.db.bak-npcmove` 候选 | 非 live，只读拷贝探针，版本 2026.08.13.6，SHA 前缀 `c34dd77f3cad21f2` | MonsterInfo 434、ItemInfo 1,078、MagicInfo 174、MapInfo 627、NPCInfo 294 |
| mir3-website 主列表 | 受限快照 | 怪物 191、物品 371、技能 61、活动 NPC 230、地图 627 |

两份数据库不是同版本；历史 434 怪物快照适合审计完整客户端怪物集合，但不能直接替代当前 server/client 配对数据库。所有探针都在副本上运行，源库哈希前后不变。

## 怪物：网站是子集，当前有实际图集缺口

- website 主图鉴有 191 条，188 条带 `zircon_index`，去重 148 个 index；完整历史 DB 有 434 条 MonsterInfo。网站文件另说明有未收录的 Zircon 怪物扩展数据。
- 188 条带索引网站记录中，187 条可在 434 DB 快照命中；唯一候选 index 2006 未出现在该快照；另有 3 条无索引。按用户已确认的映射关系，把网站名单视为精简内容范围，DB 快照未命中项单独保留为版本/记录差异，不改写成资源冗余。
- 434 DB 的 284 个 MonsterImage 值中，283 个映射到 `MonsterLookup`；实际使用 45 个怪物图集库。当前 Data 下 29 个对应 `.Zl` 可读，16 个对应链接失效/文件缺失。也就是说，问题不是网站没有列出它们，而是客户端当前安装目录缺少原本指向归档区的资源目标。
- 16 个缺失库：`Mon-18.Zl`、`Mon-21.Zl`、`Mon-29.Zl`、`Mon-30.Zl`、`Mon-31.Zl`、`Mon-35.Zl`、`Mon-36.Zl`、`Mon-37.Zl`、`Mon-39.Zl`、`Mon-40.Zl`、`Mon-41.Zl`、`Mon-42.Zl`、`Mon-44.Zl`、`Mon-45.Zl`、`Mon-49.Zl`、`Mon-56.Zl`。
- website 191 怪物名单自身引用 24 个库，其中四个缺失：

| 缺失图集 | 网站怪物示例 | 完整 DB 影响 |
|---|---|---|
| Mon-18.Zl | 狂暴深山野猪 | Icy Goddess、Wild Boar |
| Mon-21.Zl | 赤黄猪王、怒龙神、幽灵黑骑士、变异狼人、苍白狼王 | 17 个 DB MonsterInfo |
| Mon-29.Zl | 半兽祭司 | Oma Mage |
| Mon-35.Zl | 林地猛虎、暴雪虎 | 8 个 Tiger 变体 |

其余 12 个缺失库补充覆盖 full DB 中的 Mafa、Taoyuan、Xiuluo、秦陵、神舰、Monastery 等怪物。库缺失会使对应怪物无法正常显示动作/帧；网站 GIF 展示图不能替代运行 ZL。

## 物品与技能

- **物品**：website 371 条，366 条带 `zircon_index`，311 个唯一 Index；完整历史 ItemInfo 1,078 行命中 301 个，10 个唯一候选 Index 不在该快照：`0, 177, 577, 603, 846, 1351, 1353, 1355, 1356, 1357`。Index 0 对应多条消耗品/护符；其余可见候选包括 Guild Return Scroll、Dark Phoenix Pearl、Magic Order Bracelet、Warrior Bracelet 和元素护符。按用户确认的实体映射保留这些网站条目为目标内容；数据库缺行是待修/待确认差异，不是可删资源。
- 当前 500 行瘦身 DB 只命中 241 个唯一 website item Index；不能用它判定完整客户端里没有其余经典物品。
- **技能**：website 61 个；其 source_id/alignment 映射中 59 条能直接连到 full DB MagicInfo，另 2 个候选 Index（18、49）均存在于 DB。网站 61 是技能子集，full DB 有 174 个 MagicInfo。技能实现与视觉还依赖 `magic-effects.json`、Magic/MagicEx/MonMagic/ProgUse 图集，不应仅留下 61 个名称对应的零散帧。

## NPC 和地图

- 网站活动 NPC 230 个 Index，完整历史 DB NPCInfo 294 行，230/230 网站 Index 均存在。
- website maps、full DB MapInfo、磁盘地图均 627 项；MapInfo.FileName 与磁盘 `.map` 文件 627/627 匹配，共约 423.1 MiB。此为文件存在性，不代表 1,757 条连接都已实机通关。
- 网站 maps.json 的 `mapgen` JPG 和其它 GIF/JPG/WEBP 是百科展示/审计素材，不是游戏的 `.map` 或地图 ZL 图层。

## 当前 ZL 文件和已归档资源

- 完整 `LibraryList` 含 315 个 ZL 路径：当前 253 个路径可读、62 个缺失；Data 中另有 14 个未直接列在该映射中的 ZL 文件，不能未经运行引用检查就删除。缺失项包含上面的 16 个怪物库及其它装备/特效库。
- Data 下 32 个 `Mon-*.Zl` 链接指向不存在的归档目标；其中 16 个被 full DB 实际引用。缺少文件意味着完整 434 怪物客户端现在不能直接交付。
- 已将 671 个明确的备份/缓存/旧地图 WIL/WIX/旧 DB 备份及 WTL 编辑器文件移入本机可逆归档，总计 445,749,346 bytes（约 425.1 MiB）；逐文件 SHA-256 清单保存在本机归档目录。完整 434 怪物历史 DB 候选特意保留，未归档/删除。
- 当前完整资源预览从现有文件硬链接生成，采用历史 434 DB 候选只读副本，逻辑载荷约 4.275 GiB；缺 16 个怪物库，故只用于估算/检查，**不属于可直接游玩的完整包**。

## 后续建议

1. 从经许可、版本匹配的原版/备份恢复 16 个 `.Zl` 文件，核对其 SHA、图库头、对应 Image/Shape 帧范围；优先恢复网站精简名单也需要的 Mon-18/21/29/35。
2. 确认要支持的目标 server System.db 版本并使用其对应客户端 DB；不要把 2026.08.13.6 历史候选直接覆盖 2026.10.18.8 当前 DB。
3. 在 staging 包里保留 full DB 434 所需资源与网站白名单，断开本机资源链接，实测登录、完整怪物显示/动作、技能、掉落、NPC、地图、音乐音效。
4. 原版素材的再分发授权仍待确认；未经许可核实，不公开上传完整资源包。

本报告没有写入数据库、修改 QA 主试玩工作树或删除资源；此前明确的备份/缓存归档是可逆移动，并保留 SHA 清单。
