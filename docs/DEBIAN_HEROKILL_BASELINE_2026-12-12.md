# Debian EI3.0 英雄杀旧版基线与 Zircon 资源对照（2026-12-12）

> **本轮旧版目标采用 Debian 上保存的 EI3.0「英雄杀」客户端/服务端，不采用 hx90 上的资源状态，也不把当前 2026.10.18.8 的 Zircon slim System.db 当旧版。**本报告来自本机只读 7z 清单、GB18030 配置文本、已有游戏模型与数据库探针；没有解压覆盖旧客户端、写数据库或改源资源。

## HeroKill 旧版原始包

| 来源 | 只读盘点结果 |
|---|---:|
| 英雄杀客户端 7z | 压缩 1,087,315,272 bytes（约 1.01 GiB）；归档内文件逻辑大小 2,408,605,479 bytes（约 2.24 GiB） |
| 原客户端 `.wtl` | 238 个，约 1,607.8 MiB；包含 Mon-1.wtl–Mon-45.wtl、Mon-54/55.wtl、MonS 阴影库和 MonMagicEx 特效库 |
| 原客户端 `.wil/.wix` | 各 15 个；WIL 约 342.4 MiB |
| 原客户端地图 | 197 个 `.map`，约 200.8 MiB |
| 原客户端声音 | 1,301 WAV（约 133.7 MiB）及 6 MP3（约 12.1 MiB） |
| HeroKill 服务端 MapInfo.txt | GB18030，125 条记录、124 个唯一地图代码（`d005` 有重复记录） |
| HeroKill 服务端 Map/ | 129 个地图文件，MapInfo 的 124 个唯一代码全部有对应地图文件 |
| HeroKill 服务端 Mongen.txt | 加载 17 个 `.gen`；共 678 条实际刷怪行、186 个唯一怪物名 |

客户端压缩包含 197 张地图，其中 124 张与服务器 MapInfo 注册图对应，另有 73 张不在当前 MapInfo 注册清单。那 73 张先标为 HeroKill 客户端内的未注册地图资产，不自动算当前服务器可进入地图，也不直接删除。

## 三个区域在 HeroKill 配置中的确认

这些对应关系来自 HeroKill 自己的 MapInfo 与 Mongen `.gen`，不是从较新的 Zircon DB 推测：

| 区域 | HeroKill 地图代码 | `.gen` 刷怪项 |
|---|---|---|
| 桃园 | `ID1_001`–`ID1_003`、`ID2_001`–`ID2_003`，6 张 | 桃园步兵/骑兵、冰/火凤凰、冰/火花 |
| 修罗 | `D35041`–`D35044`、`D3505`，5 张 | 修罗战士/法师/道士 |
| 秦王墓穴/兵马俑 | `D3701`–`D3704`，4 张 | 秦王步兵刀手/矛手、骑战刀手/矛手 |

因此三片区域确实属于 Debian 保存的 HeroKill 旧版配置。只看官网 `/mobs/index.html` 看不到这些地图分类是因为该页是 191 条精简图鉴；官网 `/maps/index.html` 及本地站点地图数据另有地图条目。当地 `zircon_remaining.json` 是站点的本地扩展数据，不是公开怪物页本身。

## HeroKill 怪物资源与当前 Debian ZL

- HeroKill 的 Mongen 是**实刷范围**：186 个唯一名字/678 条刷新配置；数据库定义全集大于此数，不能把全 DB 行数当成活跃刷怪种类。
- Debian `EI3.0英雄杀服务端/英雄杀客户端.7z` 内列出 88 个 Mon/MonS WTL（身体库与阴影库）；另有怪物技能/环境特效 WTL。HeroKill 旧格式 WTL 与 Zircon ZL 不是同一种容器，不能只改扩展名。
- Debian 当前 `mir2ei/Data` 中 Mon-1.Zl 至 Mon-60.Zl 均为真实存在的普通文件（60 个、约 2,189.9 MiB）；这与 hx90 的 32 个失效 Mon ZL 软链接不同。此前“怪物图集断链”的结论是 **hx90 专属状态，不能套用到 Debian**。
- Debian 当前 `LibraryCore/Libraries.cs` 中 315 条 ZL 路径有 281 条可读、34 条缺失；缺项主要是 Costumes/高阶 Hum、完整装备特效和部分 MonsterMagic/Magic 特效库，不是 Mon-1..60 的躯干库。是否影响 HeroKill 目标，需按 HeroKill `.gen` 实刷的技能/怪物效果清单再细分。
- 另一个历史 full MonsterInfo 候选（434 行）有 45 个 MonsterImage 图库引用，其中包括 Mon-49、Mon-56；HeroKill 客户端 7z 没有同名 Mon-49/56 WTL。它们不能因为 434 行数据库记录而自动纳入 HeroKill 旧版必需清单；需用 HeroKill Mongen/WTL 逐项确认。当前旧客户端 WTL 与 434 候选 DB 可能不是完全同一快照。

## 与其他数据快照的版本边界

| 数据 | 范围 | 对 HeroKill 基准的用途 |
|---|---:|---|
| Debian HeroKill 服务端 `Mongen`/`MapInfo` | 186 个实际刷怪名 / 124 唯一地图 | 本次旧版运行内容基线 |
| Debian HeroKill 客户端 7z | 2.24 GiB 解压内容、197 maps、WTL/WIL/WIX/WAV | 旧版原始客户端素材基线 |
| 历史 Zircon 导入 System.db 候选（2026.08.13.6） | 434 MonsterInfo、1,078 ItemInfo、174 MagicInfo | 引入完整实体候选的迁移快照，不等同 HeroKill 当前 Mongen 的实际刷怪集合 |
| Debian 当前 `mir2ei/Data/System.db`（2026.10.18.8） | 126 MonsterInfo、500 ItemInfo、61 MagicInfo、627 MapInfo | 后续 Zircon slim 运行库，不作 HeroKill 原版基线 |
| 官网 `mobs/index.html` | 191 条怪物图鉴 | 精简百科/映射参考，不覆盖全部 HeroKill 刷怪记录 |
| 官网/本地网站 `maps` | 627 张 | Zircon/网站更宽地图集，不等于 HeroKill 的 124 个服务端注册地图 |

## 旧版对齐建议

1. 以 HeroKill 17 个 Mongen 文件和 124 个 MapInfo 地图代码为运行白名单；保留 186 个实际刷怪名。
2. 用 7z 内对应 WTL/WIX 原帧核对 Zircon 现有 ZL 的 MonsterImage、Shape、方向/动画帧；不把网站卡片 GIF 当运行 sprite。
3. 只把 HeroKill 实际引用但 Zircon ZL 缺失/帧内容不符的库列为缺项；非 HeroKill 的 434 DB 扩展记录另列，不混入旧版裁剪目标。
4. 现有 `/home/tetsuya/mir2ei` 资源根及 HeroKill 压缩包保持原样；构建/裁剪先在 staging 副本完成，再断开开发机资源路径做离线进图和刷怪验收。
5. HeroKill 原始素材的外部分发许可未核实；这份基线用于个人研究和对照，不构成公开上传许可。
