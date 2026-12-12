# mir3-website 白名单与客户端数据交叉核对（2026-12-12）

> 目的：对照网站列出的技能、怪物、物品、地图、NPC 与 Zircon 客户端资源。使用本机受限 mir3-website 数据快照和既有非 live System.db 探针导出；未读取/修改 live DB、未改资源、未自动判 BUG。
>
> 注意：网站主列表、alignment 实体全集、非 live System.db 副本是不同口径。只有身份映射、版本和索引闭合后才可称“缺失”；网站 GIF/JPG/WEBP 是展示图，不是游戏运行 sprite。

## 数据基线

- mir3-website 快照共 37,127,150 bytes（约 35.4 MiB）；主列表：物品 371、技能 61、怪物 191、NPC 230、任务 24；地图 JSON 含分组/统计结构。
- alignment/entities 是审计映射全集，包含 confirmed、pending_review、conflict 和候选，不能把总行数或候选数当作客户端白名单。
- 对照数据库是既有非 live System.db 探针导出，版本 2026.10.18.8，输入 SHA-256 `511595c3…dda865`：ItemInfo 500、MagicInfo 61、MonsterInfo 126、NPCInfo 294、MapInfo 627、DropInfo 5,617、RespawnInfo 2,156、NPCGood 932、QuestInfo/QuestReward 各 38。此副本与网站/alignment 快照的版本及身份索引未全面证明等价。
- 客户端资源映射来源：QA 源码 `LibraryCore/Libraries.cs`、`GodotClient/Formats/MonsterLookup.cs`、`ClientData/*.json` 及当时本地资源目录。静态映射不等于运行时完整验收。

## 分类型交叉结果

### 地图：闭合

网站地图 groups 展开 627 项；副本 MapInfo 有 627 个唯一 FileName；磁盘有 627 张 `.map`。文件名三方 627/627 匹配，合计 423.1 MiB。没有发现地图文件缺口；这不证明客户端/服务端地图版本 hash 一致、移动连接可达或入口都能实机通过。

### NPC：网站活动名单 Index 均存在

网站主名单 230 个活动 NPC 都带 `npc_index`；副本 NPCInfo 有 294 行，230/230 网站 Index 均存在。未用名称翻译作唯一键。资源帧、坐标和页面服务仍须单独核验；副本不代表 live。

### 物品：有明显映射候选差异，暂不判缺失

网站 371 卡，其中 366 卡有 `game.zircon_index`，5 卡是套装总览等非单件。网站逐行映射中 282 行能命中副本 ItemInfo，合并为 241 个唯一 Index；70 个唯一映射 Index 不在当前副本。alignment item 1,400 条中仅 14 confirmed、355 pending_review，候选 Index 与副本的交集也不是获准发布清单。

含义：可能有副本版本/Index 重排、重复卡映射、实体名映射或数据库缺项。需要用稳定英文名、Index、ItemType/Image、Drop/NPCGood/任务/采矿来源逐项复核；当前不将这 70 个计为确定缺失，也不裁图集。

### 技能：61 对 61 还没有逐项闭合

网站 61 个技能条目与副本 MagicInfo 61 行数量相同，但中文名称与 DB 英文内部 Name 不同。alignment skill 176 条中有 61 pending_review，候选 Index 仅 2 个且都能在 DB 找到；没有完成全部技能的唯一映射。因此现在不能说完全一致，也不能据差异断言缺技能。应先按职业、技能 ID/翻译、Magic 类型、NeedLevel、Icon 人工审阅建立唯一表。

### 怪物：资源文件存在，但数据库身份副本差异显著

网站怪物主图鉴 191 种：188 条有 `zircon_index`、3 条无索引；148 种网站总刷新数非零，43 种为零（零刷新不是缺资源）。网站条目指向 29 种怪物图集库/shape，所有 29 种库名均能映射到 LibraryList 并在资源目录找到文件。

但网站 188 条 Index 中只有 123 个存在于当前 126 怪物副本，65 个不在；alignment monster 483 条 confirmed 中有 336 个 Index 不在此小副本。大量官网/alignment 身份映射与该副本 Index 不一致，故这些是版本/身份差异候选，**不是已确认缺怪或缺图**。先确认 System.db 版本/索引语义，再按稳定英文名、Index、Image、ZL 库/shape 和 Respawn 交叉。不要把 `zircon_remaining.json` 的 236 个扩展怪物并入要求的 191 种经典白名单。

### 音乐音效和图像资源

`ClientData/sounds.json` 含 736 声音配置（sounds/magic/monster）；按配置文件名与资源树匹配 993 个路径、约 725.5 MiB，路径可能包含同名副本，故作为保守估算。627 张地图只有 13 个非空唯一 Music key；怪物/技能/UI 声音仍需按全 catalog 验证存在和可解码。

游戏使用 `.Zl`、地图 `.map`，并有 legacy UI `.wil/.wix`、登录 OGV、PNG 调色板。网站 `images/item`、`images/skill`、`images/mob`、`images/mapgen` 属百科/审计展示素材，不替代游戏 sprite，通常不应打进游戏包。

## 当前差异判定

| 类型 | 证据 | 结论 |
|---|---|---|
| 地图 | 网站 627 / DB 627 / 磁盘 627，文件名全匹配 | 未见静态地图缺失；实机连通另测 |
| NPC | 网站活动 NPC 230/230 Index 在副本存在 | 未见行缺失；帧/坐标/服务另测 |
| 物品 | 241 个映射 Index 命中，70 个候选 Index 不在副本 | NEEDS_DB_DECISION/identity audit；不判缺失 |
| 技能 | 网站 61、DB 61，但无全量唯一名称映射 | 未闭合；不判缺失 |
| 怪物 | 29/29 网站引用库文件存在；65 主列表 Index 不在小副本 | 资源库静态存在，DB 版本/Index 差异待解；不判缺图 |
| 音频 | sounds.json 文件名有目录匹配 | 仍需逐引用文件的格式/播放校验 |

## 后续安全核验步骤（只读盘点，不做裁剪）

1. 先确认用于发布的 System.db 与网站/alignment 的版本及 Index 身份映射。未确认前，当前副本只作为候选基线。
2. 建立网站主列表 → 稳定英文名 → DB Index → 物品/技能/怪物属性 → 资源帧/库 → 掉落、商店、任务、刷新关系的逐项 manifest。
3. 输出 verified-present、confirmed-missing、candidate/ambiguous 三类；只有 confirmed missing 才能报缺。候选资产不删、不补造数据。
4. 将全白名单运行资源复制到 staging bundle（不移动源资源），写 hash manifest；断开开发机资源软链接后做离线登录、地图、各职业/怪物/装备/技能/UI/音乐音效 smoke tests。
5. 只有功能与授权都核实后，才测最终压缩包尺寸或公开分发。

本次未复制、删除、归档资源，未写数据库；只读静态对账，不能替代独立导出包的运行验收。
