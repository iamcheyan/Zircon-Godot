# M15 hx90 属性、战斗公式与掉率审计记录

## 当前结果（2026-12-08）

M15 `IN_PROGRESS`。本轮完成当前源码与已跟踪配置/文本的只读交叉审计；未启动 ServerCore、Godot 客户端或 QA 服务，未读取或写入数据库，未进行战斗、经验、掉落或事件实测。静态 `PASS` 仅表示源码链路闭合，不代表运行时数值通过。

| 范围 | 静态结论 | 仍需运行时证据 |
|---|---|---|
| `RefreshStats`、等级索引、装备/套装/Buff 聚合 | `PASS`（路径） | 当前 `BaseStat`、装备实例、词条、套装和面板逐项一致性 |
| 基础属性、封顶、Discipline/Fame/Hermit | `PASS + KNOWN_LIMIT` | 当前开关、角色实例、等级封顶和重登持久化 |
| 物理、魔法、道术与七元素公式 | `PASS`（公共路径）+ `KNOWN_LIMIT` | 命中、伤害分布、抗性、技能实例、元素和受击侧随机采样 |
| 经验曲线、令牌与组队分配 | `PASS`（路径）+ `KNOWN_LIMIT` | 当前配置倍率、怪物经验、升级边界、组队成员和令牌样本 |
| 掉落、掉率、金币和 UserDrop | `PASS`（主链）+ `KNOWN_LIMIT` | 当前 `DropInfo`、地图刷怪、倍率、随机产量和 4 档怪物实测 |
| EventInfo | `PASS`（处理器架构）+ `BLOCKED`（活跃状态） | 当前事件触发器、动作和事件日志 |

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
