# M15 源码公式对照与采样计划（离线准备）

本文件仅是 M00 前的源码导航与取样计划；没有读取/运行本轮隔离服务，没有战斗实测，不计入任何模块 PASS。

## 公式/字段对照

| 范围 | 权威实现/字段 | 静态核验要点 | 实机采样记录 |
|---|---|---|---|
| 成长与基础属性 | `PlayerObject.RefreshStats()` / `AddBaseStats()`；`BaseStat`；`Stats` | 等级采用不高于角色等级的最高基础档；Hermit 后叠；装备/被动/Buff/套装后统一百分比与上限处理 | 职业、等级、裸装、Q 面板、服务端权威值、重登值 |
| 装备/套装 | `RefreshStats()`、`SetInfo`、`UserItemStat` | 装备静态属性及附加词条合并；装备槽规则；套装件数/等级/职业门槛 | 每件装备前后差值、凑套与卸件差值 |
| 物理伤害 | `PlayerObject.Attack()`；`MapObject.GetDC()`；`Attacked()` | 随机 DC 区间、Accuracy 对目标 Agility 判定、目标 AC、元素与受击侧防御结算 | 同怪同档 10 次伤害、命中/闪避及服务端扣血 |
| 魔法/道术 | `MagicAttack()`；`UserMagic.GetPower()`；`GetMC()/GetSC()/GetSP()` | 技能基础威力随 UserMagic 等级变化；先技能加算/乘算，再 MR、元素、受击结算；道术技能具体采用 SC/SP 由技能实现决定 | 技能、等级、MC/SC、目标 MR、逐次飘字和服务端扣血 |
| 七元素 | `Element`；七系 `XxxAttack`/`XxxResistance` | 魔法路线元素攻击贡献乘 2，抗性按 `/10` 减伤；物理路线分支需按 physical-damage 对应元素公式单独记录 | 固定攻击者/目标，基准与弱/强元素配置配对采样 |
| Buff/毒 | `BuffAdd/Remove`、`ApplyPoison`、`ProcessPoison`、`MagicShield` | 同类型 Buff 替换；7 元素抗性限制；红毒增伤语义、绿毒 tick 与盾吸收按源码分别核对 | 生效/过期/死亡/重登面板和目标 HP 变化 |
| 药水/耐久 | `ItemInfo.Stats/Effect`、`GainItem`/使用物品调用链 | 配置值须与实际恢复、消耗数量、耐久持久化对应；来源文档不替代 UI 验收 | 使用前后 HP/MP、堆叠数、装备耐久、重登值 |
| 经验/组队 | `ExperienceList`、怪物死亡经验分配、`ItemEffect.Experience` | 对照经验阈值、任务令牌效果与组队分配路径 | 击杀前后经验/等级；队伍成员分配；隔离日志 |
| 掉落 | `MonsterObject.YieldReward/Drop()`、`DropInfo`、`Config.DropRate` | Chance 为分母；玩家数、掉率系数、DropSet、UserDrop 运势补偿均可能影响观察 | 逐档击杀数、掉落件数、金币和类别、对应 DropInfo 与倍率 |
| 事件 | `EventInfo`、`EventInfoHandler` | 先只读检查启用事件；无触发配置按已知库口径报告 | 触发条件、服务端日志与效果 |

权威导航：`docs/codebase/combat/physical-damage.md`（攻击链 `PlayerObject.Attack`，伤害计算 §6，受方结算 §7）、`magic-damage.md`（`MagicInfo` 字段表 §数据结构、`UserMagic.GetPower/Cost`、`MagicAttack` §5）、`elements-and-buffs.md`（`RefreshStats` §1、Buff/毒与元素公式）、`docs/codebase/item/drops.md`（`DropInfo`、`MonsterObject.Drop`、UserDrop 运势）。具体源码入口分别为 `ServerLibrary/Models/PlayerObject.cs`、`ServerLibrary/Models/MapObject.cs`、`ServerLibrary/Models/MonsterObject.cs`、`ServerLibrary/DBModels/UserMagic.cs` 与 `LibraryCore/SystemModels/MagicInfo.cs`。其中掉落文档说明期望值、DropSet、组队独立判定及运势补偿，不能把单次未掉落认定为异常。

## 样本矩阵

| 档位 | 低样本 | 中样本 | 高样本 | 观测字段 |
|---|---|---|---|---|
| 等级 | Lv1 / Lv11 | Lv22 / Lv44 | Lv90 / >90 边界（只在目标允许且隔离搭台） | 三职业 HP/MP/DC/MC/SC/AC/MAC/准确/敏捷/重量 |
| 装备 | 白名单新手装备 | 白名单中阶武器/防具/饰品 | 白名单高阶装备与现存套装 | 面板增量、词条、套装阈值、卸装回退 |
| 战斗 | 新手怪 | 洞穴/中阶怪 | 白名单精英/BOSS | DC/MC/SC、目标 AC/MR、元素、伤害/命中 |
| 爆率 | 新手怪 20 次 | 野外/洞穴代表怪各 20 次 | 当前库在刷 BOSS 5–10 次 | DropInfo 理论、实际件数、类别/金币、运势状态 |
| 回复与经验 | 小药、低级怪 | 中药、同级怪/组队 | 大药、越级怪/任务经验物 | HP/MP/经验/库存前后值与持久化 |

执行约束：实机仅在 M00 通过后；优先自然玩家路径，GM 仅做报告单列的测试准备。状态资产前后核对并按模块要求小退重登。每次重复采样记录随机性与配置倍率，样本不足只报告数据，不泛化结论。
