# Zircon 客户端运行资源与体积清单（2026-12-12）

> **环境范围更正：** 本文早期资源缺失统计针对 HX90 M00–M16 工作树的资源根；它不能代表 Debian 本机。Debian EI3.0 HeroKill 原版基线及本机资源状态见 [DEBIAN_HEROKILL_BASELINE_2026-12-12.md](DEBIAN_HEROKILL_BASELINE_2026-12-12.md)。Debian 的 Mon-1.Zl–Mon-60.Zl 当前均为实体文件；HX90 的断链结论不应套用到 Debian。

> 本清单根据 hx90 主试玩源码、客户端资源根、非 live System.db 探针和 mir3-website 映射核对。网站是精简怪物子集；完整怪物范围按更大的 Zircon 数据库和代码图库映射判断。只读统计，没有裁剪游戏内容；原版素材再分发许可尚未核实。

## 当前可复核结论

- mir2ei 当前文件树：5,081,047,283 bytes（十进制约 5.08 GB；目录 `du` 约 4.8G）。
- 按用户确认的目标资源范围，隔离硬链接预览载荷：4,590,364,045 bytes（4.275 GiB / 4.591 GB 十进制）。它选用本地历史 **434 怪物**数据库备份的只读副本，并保留当前已有地图、图库、声音、字体、ClientData 和 legacy UI 文件。
- 该预览**还不能称为完整可玩包**：完整 434 怪物数据库引用 16 个当前缺失的 Monster ZL 图库；其中 4 个也被 mir3-website 的 191 怪物精简列表引用。
- 此前的 3.38 GiB 估算作废：它漏计嵌套 `Data/Map Data/*` ZL、采用错误的精简怪物边界，也没有把缺失图集当作完整性阻塞。

## 游戏运行时如何用资源

| 资源 | 实际调用 | 保留规则 |
|---|---|---|
| 普通/地图主题 `.Zl` | `LibraryCore/Libraries.cs` 映射 `LibraryFile → Data\*.Zl`；`LibraryCache`/`MirSkin`/`ZlReader` 按库帧加载。地图 `.map` 每格 file byte 动态选库 | 保留完整 434 怪物、物品、技能、装备和地图白名单可能调用的整库；不能只抽屏幕上见过的帧，也不能只保留 monster 一类 |
| 怪物动作库 | `GodotClient/Formats/MonsterLookup.cs`：MonsterImage→LibraryFile/Shape；`System.db` MonsterInfo.Image 选怪物 | 以完整数据库图像映射为清单；网站 191 怪物仅为子集 |
| 地图 `.map` | `MapView.cs` 按 MapInfo.FileName 从 `Map/` 读取；MovementInfo 决定连接 | 历史 434 DB MapInfo 627/627 与磁盘文件名匹配，423.1 MiB；实机连通仍单独验收 |
| 音乐/音效 | `ClientData/sounds.json` 的 sounds/magic/monster 映射；`SoundPlayback.cs` 从 `Sound/` 按文件名载入 WAV；MapInfo.Music 选择地图音乐 | Sound 目录 688 文件、717,547,486 bytes（约 684.3 MiB），保留完整目录避免误删低频怪物/技能声 |
| legacy UI WIL/WIX | `MirSkin.GetLegacyWilLibrary()` 按 IsUiLibrary 名称加载；背包/纸娃娃路径也读 WIL/WIX，缺资源可能回退 ZL | 当前保留 5 组：GameInter、Interface1c、ProgUse、Inventory、NPCface |
| 登录/选角 OGV | LoginScene/SelectScene 按名读取 | 保留 ei_Login、wemade、CreateChr、StartGame 四段 |
| 字体/游戏数据 | `MirSkin.GetFont()`、`DataLayer.cs` 和 `DatabaseLoader.cs` | Fonts 约40.6 MiB、ClientData约1.1 MiB；游戏资源预览使用历史434怪物候选 DB 只读复制，不含 Users.db |
| mir3-website JSON/图片 | 网站、白名单和审计工具 | 物品/技能/怪物/NPC/地图 JSON 与 GIF/JPG/WEBP 是资料/对账输入，不是运行时地图、精灵或音频，不整站打包 |

## 完整 MonsterInfo 与网站精简名单

- 当前客户端主 `Data/System.db`：版本 2026.10.18.8，126 条 MonsterInfo、500 ItemInfo、61 MagicInfo。
- 本地历史非 live `System.db.bak-npcmove` 候选：版本 2026.08.13.6，434 MonsterInfo、1,078 ItemInfo、174 MagicInfo、627 MapInfo、294 NPCInfo。它被用于对比，不替代当前服务端或客户端正式数据库。
- mir3-website 主图鉴 191 条、148 个唯一怪物 Zircon Index；历史434快照中147个索引命中，另有3条网站无索引、1个网站索引不在该快照。网站另有扩展怪物列表；网站精简名单外的 DB 怪物不因网站未列出而自动成为冗余。
- 434 MonsterInfo 使用284个 Image 枚举；283个能映射到45个怪物 ZL 库。当前只有29个库文件可读，16个缺失：`Mon-18/21/29/30/31/35/36/37/39/40/41/42/44/45/49/56.Zl`。网站精简图鉴本身也需 `Mon-18/21/29/35.Zl`。

## 当前剩余文件与缺失资源

- 完整 `LibraryList` 有315个 ZL 路径：253个精确路径可读，62个缺失。Data 下可读 ZL 共267个、3,345,201,766 bytes（3.115 GiB），其中14个文件不在 LibraryList 精确映射内，动态使用情况仍需单独审计。
- 32个 `Mon-*.Zl` 软链接目标失效；其中16个由434怪物数据库实际引用。目标归档缺少对应 Data 文件，因此目前不可恢复自该归档。
- 网站列表引用的4个断链库会直接影响网站精简怪物；完整434怪物版本还需要其余12个缺失库。

## 已执行的可逆归档和当前体积

按用户要求，将确认的备份/缓存/未被当前 Godot 加载路径引用的旧地图 WIL/WIX 迁到本机保护归档，未删除：

- Backup、Data/Backup、Database/Backup；Map/.tilecache。
- LegacyEI/Data 中74个旧地图 WIL/WIX 文件；保留5组 UI WIL/WIX 和4个登录/选角 OGV。
- Data 根目录4份旧 System.db 备份及2个 WTL 编辑器文件；保留434怪物数据库候选原件，不随其它旧备份移动。
- 共671个文件，445,749,346 bytes（425.1 MiB）；逐文件 SHA-256 在归档 MOVE-MANIFEST.tsv。源 mir2ei 现为5,081,047,283 bytes，归档可逆还原。
- 隔离 resource preview 使用硬链接及一个只读 DB 副本，payload 4,590,364,045 bytes（4.275 GiB）。硬链接预览不会额外占用等量空间，也不是发布包。

## 交付完整客户端前必须完成

1. 从获得授权、版本匹配的来源恢复16个缺失 Monster ZL；核对 SHA、库头、Image/Shape 帧，并验证怪物站立/行走/攻击/受击/死亡表现。
2. 选定与目标 ServerCore 匹配的 System.db 版本；不要把历史434快照覆盖当前2026.10.18.8主库。
3. 将完整资源复制进独立 staging bundle，不再依赖本机软链接；验证数据库引用怪物、物品、技能、地图、NPC和所有 sounds.json 文件均可解析。
4. 断开工作机资源根后实测登录、进图、怪物/技能/装备/UI/音乐音效，再测压缩包尺寸。
5. 确认原版图库/地图/音频/数据库授权后再公开分发。
