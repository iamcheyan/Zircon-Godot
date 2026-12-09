# M15 hx90 属性、战斗公式与掉率审计记录

## 当前结果（2026-12-09）

M15 `IN_PROGRESS`。本地静态源码审计之外，新增专用隔离副本 QaDecA Level 1 legacy 角色/装备页可见性复核，以及独立 System.db BaseStat 的 Warrior/Lv1 单点对账；运行日志提供一组服务端派生属性，截图仅辨认 AC/DC。三职业、多等级、装备/Buff、战斗、经验、掉率等运行时项目继续未验收；当前隔离纯净库没有事件配置，事件范围记 `KNOWN_LIMIT`。静态 `PASS` 仅表示源码链路闭合，不代表运行时数值通过。

| 范围 | 静态结论 | 仍需运行时证据 |
|---|---|---|
| `RefreshStats`、等级索引、装备/套装/Buff 聚合 | `PASS`（路径） | 当前 `BaseStat`、装备实例、词条、套装和面板逐项一致性 |
| 基础属性、封顶、Discipline/Fame/Hermit | `PASS + KNOWN_LIMIT` | 当前开关、角色实例、等级封顶和重登持久化 |
| 物理、魔法、道术与七元素公式 | `PASS`（公共路径）+ `KNOWN_LIMIT` | 命中、伤害分布、抗性、技能实例、元素和受击侧随机采样 |
| 经验曲线、令牌与组队分配 | `PASS`（路径）+ `KNOWN_LIMIT` | 当前配置倍率、怪物经验、升级边界、组队成员和令牌样本 |
| 掉落、掉率、金币和 UserDrop | `PASS`（主链）+ `KNOWN_LIMIT` | 当前 `DropInfo`、地图刷怪、倍率、随机产量和 4 档怪物实测 |
| EventInfo | `PASS`（处理器架构）+ `KNOWN_LIMIT`（当前库无活跃配置） | 若部署库启用事件，仍需触发器、动作和事件日志 |

## 静态证据

- `ServerLibrary/Models/PlayerObject.cs:2292-2595` 的 `RefreshStats()` 按基础属性、坐骑、装备/宝石、被动、Buff、套装、百分比和上限顺序聚合；装备实例、套装组合及面板差值仍需运行时验证。
- `ServerLibrary/Models/PlayerObject.cs:2642-2701` 的 `AddBaseStats()` 选择不高于当前等级的最高基础档；当前 `BaseStat` 数据与 91 级以上封顶行为仍需验证。
- `ServerLibrary/Models/PlayerObject.cs:15425-15586`、`:15666-15883` 覆盖物理和魔法公共攻击链；七元素枚举及字段映射见 `LibraryCore/Enum.cs:618-629`、`LibraryCore/Stat.cs:431-499`。
- `LibraryCore/Globals.cs:160-263`、`ServerLibrary/Models/PlayerObject.cs:2149-2221`、`ServerLibrary/Models/MonsterObject.cs:2702-2841` 构成经验、怪物奖励和组队分配路径；自定义配置、当前角色/怪物数据和升级边界仍未采样。
- `LibraryCore/SystemModels/DropInfo.cs:5-121`、`ServerLibrary/Envir/Config.cs:139-165`、`ServerLibrary/Models/MonsterObject.cs:2844-3051` 构成掉落主链；实际掉率和掉落分类未实测。
- `ServerLibrary/Envir/Events/EventInfoHandler.cs:26-75,109-213` 与 `ServerLibrary/Envir/SEnvir.cs:236,309-310,522-523` 证明处理器架构存在，但本轮未确认活跃事件。

## 边界与后续

M00 隔离登录和普通鸡攻击未闭环的证据不能替代 M15 的公式采样。T-01 三职业面板/负重、T-02 装备与套装/Buff、T-03 物理/魔法/道术/元素和药水耐久、T-04 经验与组队、T-05 四档掉率、T-06 活跃事件均未完成实机验收。M15 不判 BUG，也不将源码路径计入实机 PASS。

静态审计来源：`/home/tetsuya/development/zircon/.artifacts/m15-static-review-20261208/goal-list/reports/M15-static-review-2026-12-08.md`。该 artifact 只读检查源码，未启动服务或客户端，未访问生产环境。
## hx90 QaDecA 单角色属性面板运行态可见性边界（2026-12-09）

在专用隔离副本使用普通 QaDecA 登录，按 `W` 打开 legacy 角色/装备页。客户端日志记录 Level 1、HP `52/52`、MP `17/17`、经验 `0.00%`、包袱负重 `11/51`、装备负重 `0/16`、准确 `+5%`、敏捷 `+15%`；直接截图只能辨认 AC `0–0` 与 DC `1–1`，其余数值字段在当前 legacy 页面不可见。该轮证明角色页入口可达并取得一组服务端派生数据，但没有从隔离 `System.db` 提取对应 BaseStat 定义作独立逐项对账，也没有三职业/多等级样本；M15 T-01 仍 `BLOCKED`，不计公式或属性数值 PASS。

证据：`/tmp/qa-isolated-m15-stats-r1-character.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m15-stats-r1.log`；隔离客户端资源根 `/tmp/zircon-m00-isolated.VguFtc/client-root/Data/`；ServerCore/client 已停止，17000/17001 已释放。
## hx90 隔离 System.db BaseStat 与 QaDecA Lv1 派生属性独立对账（2026-12-09）

只读复用 `/tmp/m16-isolated-probe.4sutSZ/BaseStat.json` 对 `/tmp/zircon-m00-isolated.VguFtc/Database/System.db` 的导出；探针输入 hash 与隔离 System.db 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。导出包含 360 行 BaseStat，四职业 `Warrior/Wizard/Taoist/Assassin` 各覆盖 Lv1–90。没有启动服务、客户端或写入数据库。

| 样本 | Health | Mana | BagWeight | WearWeight | HandWeight | Accuracy | Agility | AC | DC | MC | SC |
|---|---:|---:|---:|---:|---:|---:|---:|---|---|---|---|
| System.db Warrior/Lv1 | 52 | 17 | 51 | 16 | 13 | 5 | 15 | 0–0 | 1–1 | 0–0 | 0–0 |
| QaDecA 运行态/Lv1 | 52/52 | 17/17 | 11/51 | 0/16 | 未显示 | +5% | +15% | 0–0 | 1–1 | 未显示 | 未显示 |

QaDecA 的客户端日志记录 Level 1、HP `52/52`、MP `17/17`、包袱负重上限 `51`、装备负重上限 `16`、准确 `+5%`、敏捷 `+15%`；截图可辨认 AC `0–0` 与 DC `1–1`。可见字段与 Warrior/Lv1 BaseStat 逐项一致；包袱当前值 `11` 和装备当前值 `0` 是实例负重，不是 BaseStat 定义。该轮只形成“一职业、一个等级档位”的直接对账 PASS，不外推三职业、多等级或 Lv90 封顶；M15 T-01 总体验收继续 `BLOCKED`。证据：`/tmp/m16-isolated-probe.4sutSZ/BaseStat.json`、`/tmp/m16-isolated-probe.4sutSZ/meta.json`、`/tmp/m16-isolated-probe.4sutSZ/input-db.sha256`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m15-stats-r1.log`、`/tmp/qa-isolated-m15-stats-r1-character.png`。
## hx90 隔离 System.db 事件配置只读审查（2026-12-09）

对 `/tmp/m16-isolated-probe.4sutSZ` 的非 live System.db 探针导出执行只读集合核对：`WorldEventInfo`、`WorldEventTrigger`、`WorldEventAction`、`WorldEventInfoTriggerStat`、`PlayerEventInfo`、`PlayerEventTrigger`、`PlayerEventAction`、`PlayerEventInfoTriggerStat`、`MonsterEventInfo`、`MonsterEventTrigger`、`MonsterEventAction`、`MonsterEventInfoTriggerStat` 以及 `BaseEventAction` 全部为 0 行。源码 `EventInfoHandler` 的触发器/动作注册与处理路径存在，但当前隔离纯净库没有可执行事件配置；未启动服务或客户端，也没有触发、修改或写回任何数据库。

结论：M15 T-06 按模块卡记 `KNOWN_LIMIT`（当前库无活跃事件），不把空集合当作事件处理器运行 PASS；事件轮询错误和真实触发仍没有实机证据。
