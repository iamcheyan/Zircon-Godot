# 客户端可运行资源清单（只读盘点，2026-12-12）

> 范围：hx90 的 M00–M16 QA 工作树，以及其当前通过 `Debug/Client` 链接访问的 本机运行资源根目录 资源根。地图和数据库统计复用了匹配版本的**非 live、只读** `System.db` 导出。本文用于说明“别人拿到后能运行”需要的资源，不是裁剪许可，也不是已完成的独立发布包。

## 结论

按完整经典游戏运行能力保守估算，核心游戏内容约 **3.38 GiB（约 3.63 GB 十进制）**，不含 Godot/.NET 运行时、操作系统动态库和最终压缩包开销。它包括数据库引用的地图、源码映射的 ZL 图库、声音目录中由 `sounds.json` 配置的音频、legacy UI 的 WIL/WIX/OGV、字体、ClientData 和 `System.db`。

这是“安全的完整资源基线”，不是最小包实测值。是否每个声明图库的每一帧在当前经典白名单都会用到，尚未形成完整运行时引用闭包；不能仅凭默认角色没触发就删掉怪物、技能、装备、地图环境或稀有 UI 资源。

## 资源如何被客户端调用

| 内容 | 调用/引用入口 | 数据关系与交付要求 |
|---|---|---|
| `.Zl` 图库：界面、人物/装备、怪物、物品、技能、特效、地图图块 | `LibraryCore/Libraries.cs` 中 `LibraryFile → Data\*.Zl`；Godot 由 `GodotClient/Controls/MirSkin.cs`、`Formats/ZlReader.cs` 按需读取。图像索引必须结合所属库、帧号、偏移、动画方向理解 | `MonsterLookup.cs`、`PaperDoll.cs`、对象/技能渲染代码以及 System.db 的怪物图像、物品 Image、技能图标/特效共同决定引用；完整游戏应带齐映射库，不要按文件名猜多余 |
| `.map` 地图 | `GodotClient/Scripts/MapView.cs` 从 `Debug/Client/Map/<MapInfo.FileName>.map` 加载；移动和连接另受 MovementInfo 控制 | 只读 System.db 导出含 627 个唯一 MapInfo 文件名；本机 Map 目录 627/627 命中，合计 423.1 MiB |
| 音乐/音效 WAV | `ClientData/sounds.json` 的 sounds/magic/monster 映射；`SoundPlayback.cs` 按 file 名从 `Debug/Client/Sound` 读取；地图音乐由 `MapInfo.Music` 选择 | 736 个声音 catalog 条目；按配置文件名与资源树匹配 993 个路径（可能含同名副本），合计 725.5 MiB，作为保守上界 |
| Legacy UI WIL/WIX 与 OGV | `MirSkin.GetLegacyWilLibrary()` 对 UI 库按同名读取 `.wil + .wix`；背包/装备旧 UI 另经 `DXItemGrid`/`PaperDoll`；`LoginScene.cs` 播放 `ei_Login.ogv`、`wemade.ogv` | UI 旧图库加动画和调色板，已确认的路径合计约 26.8 MiB；纯 ZL UI 与 legacy UI 模式不能混为一套 |
| 字体、游戏 JSON、数据库 | 字体由 `MirSkin.GetFont()`；`DataLayer.cs` 加载 frame-formulas、magic-effects、sounds JSON；`DatabaseLoader.cs` 加载 System.db 中物品、技能、怪物、NPC、地图等表 | Fonts 约 40.6 MiB；ClientData 约 1.1 MiB；System.db 约 3.2 MiB。单独的 Users.db 属账号/角色数据，不应拿其他用户的副本分发 |

## 只读统计基线

| 类别 | 数量/大小 | 口径 |
|---|---:|---|
| 源码声明的 ZL 库 | 252 个唯一映射；资源目录命中 192 个；命中部分 2.189 GiB | 从 `LibraryCore/Libraries.cs` 提取名称并与 Data 下文件名大小写不敏感匹配；60 个声明库当前未找到，作为完整性风险列出，不当成可删除资产 |
| 地图 | 627 张，423.1 MiB | 对 既有非 live System.db 只读探针导出的 MapInfo.json 的只读导出 FileName 去重并匹配 客户端资源根目录下的 Map/*.map；627/627 命中 |
| 音频 | 配置命中 993 个路径，725.5 MiB | `sounds.json` 引用文件名与客户端资源树音频文件名匹配；可能重复同名资源，按保守估算保留 |
| Legacy UI WIL/WIX、OGV、调色板 | 约 26.8 MiB | 按代码明确 legacy UI 文件名及登录动画路径核实 |
| 字体 | 40.6 MiB | `GodotClient/Fonts` 全部字体文件 |
| ClientData | 约 1.1 MiB | 运行时 JSON、技能文字等表 |
| System.db | 3.2 MiB | 已知匹配版本副本；实际分发前须审查许可与版本，未包含 Users.db |
| **合计** | **约 3.38 GiB / 3.63 GB 十进制** | 未压缩内容估算；不含引擎运行时和 OS 依赖 |

## mir3-website 资源与游戏包的区别

受限的 mir3-website 数据快照约 35.4 MiB，包含 items、skills、monsters、NPCs、missions、maps 及 alignment/entities JSON。它们用于百科展示、白名单、名称/索引对账和审计报告；本次未发现 Godot 客户端把这些 website JSON 当运行时资源加载。游戏运行时读的是 System.db、ClientData JSON、图库、地图和声音资源。因此网站 JSON **不应整体塞进游戏包**；只有被代码明确引用的 JSON 运行表才计入客户端。

## 未确认前不可裁剪的部分

- `LibraryList` 是可引用库的声明全集，不等于每帧都实际使用；但角色后续取得装备、不同职业/怪物施法、任务/NPC UI、地图气候与低频事件都可能触发默认账号未覆盖的库。
- 60 个源码声明的 ZL 库当前资源目录未匹配。需检查归档目录及资源版本/许可，再逐项决定补齐、替换或确认永不引用；不能把缺文件当成“可裁剪”。
- Godot 当前导出预设为 `all_resources`，没有 include/exclude 过滤，且 QA 的 `Debug/Client` 仍链接至机器本地资源根，所以源码导出尚非自包含客户端。
- 原版 `.Zl/.map/WIL/WIX`、音频和数据库的再分发授权本次未核实。公开分享前必须确认授权；不应把整个 mir2ei 目录上传到公开网盘。

## 做成可重建、可分发包的验收步骤

1. 以当前与客户端匹配、许可明确的 System.db 建立只读资源引用基线；结合 MapInfo、Respawn/Monster/Image、ItemInfo、MagicInfo、NPC/任务、LibraryList、声音 catalog 和实际渲染代码生成 manifest。
2. 保留完整白名单游戏闭环会触及的整库资源（不得只抽正在屏幕显示的帧）；每个裁剪项都要有“数据库无引用 + 代码无动态映射 + 无场景/音效引用”的证据。
3. 把引用资源复制到隔离的 staging bundle，复制而非移动/删除源资源；加入 hash manifest、运行时和启动说明。
4. 导出后断开本机资源目录软链接，在干净目录离线启动并验证登录、地图、常见/白名单怪物、物品与装备、各职业技能效果、NPC/任务 UI、音乐/音效、字体及地图连接；任何 missing library/texture/audio 都阻止发布。
5. 只有验收通过且再分发授权明确后，才测最终压缩包大小并选择用户/组织批准的分发渠道。当前 3.38 GiB 不是已经验证的发布包。

本次只读盘点未复制、归档、删除或修改任何游戏资源或数据库。