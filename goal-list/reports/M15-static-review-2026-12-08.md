# M15 静态公式审计与测试报告

- **执行日期**：2026-12-08
- **范围**：当前 worktree 的源码、已跟踪静态配置/文本、已有公开代码文档
- **方法状态**：只读源码交叉核对；未启动 ServerCore、Godot 客户端、QA 服务或测试账号；未读取或写入 受保护数据库文件；未访问生产服务
- **实机状态**：本报告不包含战斗、经验、掉落或事件实测；所有 `PASS` 均表示源码链路完整，不表示实机通过
- **本轮结论**：`KNOWN_LIMIT` + `BLOCKED` + `NEEDS_RUNTIME`

## 一、状态口径与方法

本轮先阅读 `goal-list/00-总则.md`、M15 模块卡、既有 M15 计划和 `docs/codebase/combat/`、`docs/codebase/item/drops.md`。随后独立阅读实现文件，使用 `rg`/源码定点读取核对方法入口、调用顺序、公式和边界。已有文档只作导航，不作为唯一证据。

状态含义：

- **PASS**：源码中找到闭合、可追踪的计算链；不代表运行时数据或 UI 已验证。
- **KNOWN_LIMIT**：源码或仓库已知口径、配置边界、文档与源码差异，需在后续验收中明确记录。
- **BLOCKED**：本轮红线禁止读取的数据库/部署状态是结论所必需的，无法静态确认。
- **NEEDS_RUNTIME**：源码路径已知，但随机值、运行时配置、真实角色/怪物数据或持久化效果必须在 M00 隔离门通过后采样。

## 二、结论总表

| 范围 | 静态结论 | 证据 | 仍需确认 |
|---|---|---|---|
| `RefreshStats` 全量聚合 | **PASS** | `ServerLibrary/Models/PlayerObject.cs:2292-2595` | BaseStat、装备、套装、Buff 数据实例与面板一致性：`NEEDS_RUNTIME` |
| 基础属性/等级索引 | **PASS + KNOWN_LIMIT** | `ServerLibrary/Models/PlayerObject.cs:2642-2701`；`ServerLibrary/Envir/Config.cs:104` | 当前部署 BaseStat 内容；封顶后的经验条产品口径：`NEEDS_RUNTIME` |
| 装备词条/宝石/套装 | **PASS** | `ServerLibrary/Models/PlayerObject.cs:2348-2488`；`LibraryCore/Stat.cs:63-90` | 白名单装备与套装逐件增减：`NEEDS_RUNTIME` |
| Buff / Discipline / Fame / Hermit | **PASS（路径）+ BLOCKED（数据）** | `ServerLibrary/Models/PlayerObject.cs:2448-2461, 2665-2697, 2703-2769, 9546-9567, 17559-17647`；`ServerLibrary/Models/MapObject.cs:1403-1528` | 开关、段位和角色持久化：`NEEDS_RUNTIME`；相关数据库实例：`BLOCKED` |
| 物理伤害 | **PASS（公式路径）** | `ServerLibrary/Models/PlayerObject.cs:15425-15586`；`ServerLibrary/Models/MapObject.cs:1732-1850` | 命中率、伤害分布、受击减伤：`NEEDS_RUNTIME` |
| 魔法/道术/七元素 | **PASS（公共路径）+ KNOWN_LIMIT** | `ServerLibrary/Models/PlayerObject.cs:15666-15883`；`ServerLibrary/Models/Magics/Taoist/DarkSoulPrison.cs:83-94`；`LibraryCore/Stat.cs:431-499` | 各技能实际元素、目标抗性、随机采样：`NEEDS_RUNTIME` |
| 经验曲线/令牌/组队 | **PASS（路径）+ KNOWN_LIMIT** | `LibraryCore/Globals.cs:160-263`；`ServerLibrary/Models/PlayerObject.cs:2149-2242, 2644`；`ServerLibrary/Models/MonsterObject.cs:2702-2841` | 自定义经验表覆盖、当前角色/怪物数值、升级边界：`NEEDS_RUNTIME` |
| 掉落/掉率/运势 | **PASS（主链）+ KNOWN_LIMIT** | `LibraryCore/SystemModels/DropInfo.cs:5-121`；`ServerLibrary/Envir/Config.cs:139-165`；`ServerLibrary/Models/MonsterObject.cs:2844-3051` | 实际 DropInfo、地图 DropSet、UserDrop 历史和随机产量：`BLOCKED` / `NEEDS_RUNTIME` |
| EventInfo | **PASS（处理器架构）+ BLOCKED（活跃状态）** | `ServerLibrary/Envir/Events/EventInfoHandler.cs:26-75, 109-213`；`ServerLibrary/Envir/SEnvir.cs:236, 309-310, 522-523`；`ServerLibrary/Models/MonsterObject.cs:2661-2699` | 当前是否有有效触发器、动作和事件日志：`BLOCKED` |

## 三、属性聚合链路

### 3.1 `RefreshStats` 顺序

`PlayerObject.RefreshStats()` 在 `ServerLibrary/Models/PlayerObject.cs:2292-2300` 先刷新装备宝石相关 Buff，清空 `Stats`，再调用 `AddBaseStats()`。随后顺序为：坐骑（`2302-2343`）→ 装备、耐久和宝石（`2346-2385`）→ 魔法戒指自动学习（`2387-2406`）→ 八人四职业组队生命/魔法加成（`2409-2437`）→ 可用魔法被动（`2439-2446`）→ Buff（`2448-2461`）→ 套装（`2463-2488`）→ RagingWind AC/MR 重分配（`2491-2501`）→硬上限和百分比修正（`2504-2565`）→转生/声望/掉率/金币属性（`2566-2571`）→同步包和当前 HP/MP 修正（`2573-2595`）。

`Stats.Add` 在 `LibraryCore/Stat.cs:63-90` 的规则是：普通属性相加；`ItemReviveTime` 取非零值中的最小值；七个元素攻击字段在 `addElements=false` 时跳过。装备循环以 `item.Info.ItemType != ItemType.Weapon` 传参（`ServerLibrary/Models/PlayerObject.cs:2364-2365, 2371-2373`），所以非武器装备的元素攻击不会进入普通聚合。

武器元素走单独分支（`ServerLibrary/Models/PlayerObject.cs:2376-2385`）：实例词条优先取 `GetWeaponElement()`，没有时取模板元素，然后把实例与模板的对应元素值加入一个选中的元素字段。该行为是源码事实，应覆盖旧文档中“所有装备元素攻击直接相加”的泛化说法。

装备还受两个静态门控影响：耐久为 0 且模板有耐久时整件跳过（`ServerLibrary/Models/PlayerObject.cs:2348-2351`）；无坐骑时 HorseArmour 跳过（`2362-2363`）。这些路径完整，装备实例和面板差值仍需 `NEEDS_RUNTIME`。

### 3.2 基础属性、等级表和封顶

`AddBaseStats()`（`ServerLibrary/Models/PlayerObject.cs:2642-2701`）将 `MaxExperience` 设为 `Globals.ExperienceList[Level]`，越过列表长度则设为 0（`2644`）。基础表选择只接受同职业、等级不高于当前等级的记录，并保留最高等级记录；完全等于当前等级时提前结束（`2646-2660`）。基础字段包括 HP/MP、Focus、背包/穿戴/腕力、准确/敏捷、AC/MR/DC/MC/SC 的 Min/Max（`2662-2688`）。没有匹配 BaseStat 时直接返回（`2660`），实际 BaseStat 内容本轮因数据库红线不能核对，标 `NEEDS_RUNTIME`。

Focus 仅在 `Config.EnableDiscipline` 开启时取 `Character.Discipline.Info.FocusPoints`（`2665`）。Hermit 开启时把 `Character.HermitStats` 加入基础属性，并记录 `BaseHealth/BaseMana`（`2694-2701`）。

默认 `Config.MaxLevel=10`（`ServerLibrary/Envir/Config.cs:96-107`），所以运行时封顶默认来自配置，不是经验表的 100 级末项。`GainExperience()` 先应用经验倍率和转生衰减（`ServerLibrary/Models/PlayerObject.cs:2149-2159`），再累加经验（`2175-2178`）；达到 `Config.MaxLevel` 或未达到 `MaxExperience` 就返回（`2209-2213`），否则只执行一次 `Level++`（`2215-2221`）。因此：

- 经验表静态内容覆盖 Lv.0–100，`LibraryCore/Globals.cs:160-263`；同内容也在 `Config/ExperienceList.txt:1-102`。
- 默认 Lv.10 后经验仍会累加，但不会继续升级；是否应固定显示满格必须 `NEEDS_RUNTIME`。
- 一次奖励足以跨多级时，源码只处理一次升级，剩余经验留存；边界行为需 `NEEDS_RUNTIME`。
- `SEnvir.LoadExperienceList()` 在 `ServerLibrary/Envir/SEnvir.cs:400-437` 的 `424-427` 分支为“已有索引时 `Add`，超出时索引赋值”，与通常覆盖/追加语义相反。当前跟踪文本与默认数组一致，不能据此宣称当前数值已错；自定义经验表覆盖属于 **KNOWN_LIMIT**，应在后续配置测试中确认。

### 3.3 装备词条、套装、Buff、Fame、Discipline、Hermit

- 装备模板属性、实例附加词条和 socket 宝石分别并入（`ServerLibrary/Models/PlayerObject.cs:2364-2373`）；套装先按模板去重，再要求已收集数量等于 `SetInfo.Items.Count`，并检查等级与职业掩码（`2463-2488`）。套装卸下一件后的即时回退依赖再次 `RefreshStats()`，源码路径为 `PASS`，实际装备组合为 `NEEDS_RUNTIME`。
- Buff 同类型添加先 `BuffRemove(type)` 再创建（`ServerLibrary/Models/MapObject.cs:1403-1421`），因此同类型不叠加而是替换；移除带属性的 Buff 会再次刷新（`1505-1515`）。玩家属性聚合跳过 `Pause` Buff（`ServerLibrary/Models/PlayerObject.cs:2448-2458`）。
- `ApplyServerBuff()` 把 `Config.ExperienceRate/DropRate/GoldRate` 写入 Base*Rate（`ServerLibrary/Models/PlayerObject.cs:9512-9526`）；`ApplyFameBuff()` 根据 FameInfo 的 BuffStats 创建永久 Fame Buff（`9546-9567`）。实际 FameInfo 和开关状态依赖数据库/配置，标 `BLOCKED` 或 `NEEDS_RUNTIME`。
- Hermit 点数可用条件为 `Level - 39 - SpentPoints > 0`（`ServerLibrary/Models/PlayerObject.cs:2703-2708`）。DC/MC/SC、AC/MR、HP/MP、随机元素的加点公式在 `2711-2760`，完成后 `SpentPoints++` 并刷新（`2768-2769`）。
- Discipline 经验只在开关开启且角色已有 Discipline 时增加（`ServerLibrary/Models/PlayerObject.cs:17559-17568`）；升级检查等级、金币、经验并从 DisciplineInfo 取下一阶，最多学习一个匹配职业技能，最后刷新属性并下发更新（`17570-17647`）。

最终边界：元素抗性、物理抗性、Comfort、AttackSpeed 上限和百分比乘区在 `ServerLibrary/Models/PlayerObject.cs:2504-2565`。元素/物理抗性只执行 `Math.Min(5, value)`（`2506-2513`），没有 `Math.Max(-5, value)`；旧文档“抗性 ±5”与当前源码不一致，记 `KNOWN_LIMIT`。Health/Mana 至少 10，AC/MR/DC/MC/SC 各 Min/Max 至少 0，DC/MC/SC 的 Min 被压到 Max（`2532-2560`）；百分比运算是整数除法，余数截断（`2520-2530`、`2541-2545`）。WeightRate 直接参与 `Weight += Weight * WeightRate`（`2562-2564`），单位需结合实际配置确认，记 `KNOWN_LIMIT`。

Fame 本身在刷新尾部写入 `Stats[Stat.Fame]`（`2566-2568`）；具体属性加成来自 FameInfo BuffStats，而不是这两行直接计算。

## 四、物理、魔法、道术与七元素

### 4.1 公共随机属性取值

`MapObject.GetDC/GetMC/GetSC` 均从对应 Min/Max 闭区间随机，先将负 Min 归零；Min>=Max 时返回 Max。正 Luck 以 `Random.Next(10) < Luck` 偏向 Max，Luck>=10 恒取 Max；负 Luck 有概率取 Min（`ServerLibrary/Models/MapObject.cs:1732-1796`）。`GetSP()` 取 MC 和 SC 两个范围的较小 Min/Max 后按同样 Luck 规则取值（`1798-1819`）；`GetAC()` 还受 DefensiveMastery 影响，`GetMR()` 为普通 Min/Max 随机（`1820-1847`）。

### 4.2 物理攻击

主入口 `PlayerObject.Attack(MapObject, List<MagicType>, bool, int)` 在 `ServerLibrary/Models/PlayerObject.cs:15425-15586`：

1. 初始 `power = GetDC()`（`15433`）。
2. 收集技能的忽略命中/忽略物防等标志（`15435-15451`）。
3. 非忽略时命中判定为 `Random.Next(target.Agility) > attacker.Accuracy`，成立则闪避并返回（`15454-15469`）。源码没有显式命中率上下限，`Agility<=0`、负值或极端 Accuracy 需运行时边界覆盖。
4. 技能按顺序执行 `ModifyPowerAdditionner`（`15472-15479`）。
5. 非 Massacre 时扣目标 AC；Karma/Resolution 可按技能威力降低 AC（`15484-15499`）。
6. 目标物理抗性正值按 `/10` 减伤，负值按 `/5` 放大（`15500-15509`）。
7. 逐个元素加入攻击值，再按目标抗性计算：负抗性 `power -= value * res * 3 / 10`，正抗性 `power -= value * res * 2 / 10`（`15513-15533`）；DarkStone 会叠加 affinity 并消耗石头（`15519-15536`）。
8. `power<=0` 走 `Blocked()`（`15556-15559`），否则进入 `Attacked()`（`15562-15586`），再处理特定技能延迟和命中回调。

七元素枚举是 `None, Fire, Ice, Lightning, Wind, Holy, Dark, Phantom`（`LibraryCore/Enum.cs:618-629`）。元素字段映射见 `LibraryCore/Stat.cs:431-499`；`Element.None` 映射 `PhysicalResistance`。物理链会遍历七元素攻击字段，但非武器装备元素字段已在属性聚合阶段跳过，因此实际输入必须以 `Stats` 最终值为准。

### 4.3 魔法、道术和七元素魔法公式

统一入口 `PlayerObject.MagicAttack()`（`ServerLibrary/Models/PlayerObject.cs:15666-15883`）：

```text
power = 0
第一轮：各 MagicObject.ModifyPowerAdditionner、控制/燃烧/元素参数
第二轮：各 MagicObject.ModifyPowerMultiplier
power -= target.GetMR()
Element.None: power -= power * PhysicalResistance / 10
七元素: power += GetElementPower(race, XxxAttack) * 2
         power -= power * XxxResistance / 10
power <= 0 -> Blocked()；否则 target.Attacked(...)
```

对应源码为 `15681-15717`、`15719-15757`。七元素七个分支在 `15724-15751` 完全展开，均为攻击值乘 2、抗性除 10。负抗性在此路径会使减法转为加法；抗性上限和负值来源需实机与数据核对。

技能实例的 `UserMagic.GetPower()` 为：

```text
min = Info.MinBasePower + Level * Info.MinLevelPower / 3
max = Info.MaxBasePower + Level * Info.MaxLevelPower / 3
power = Random.Next(min, max + 1)
```

见 `ServerLibrary/DBModels/UserMagic.cs:179-188`；耗蓝为 `BaseCost + Level * LevelCost / 3`（`ServerLibrary/DBModels/UserMagic.cs:168`）。道术并非另有一个统一的“道术公式名”，具体 Taoist MagicObject 通过 `GetSP()`/`GetSC()` 或自身公式加入第一轮。例如 `DarkSoulPrison` 在 `ServerLibrary/Models/Magics/Taoist/DarkSoulPrison.cs:83-94` 使用 `Magic.GetPower()+Player.GetSP()` 后乘 `0.40`。因此道术结论为：公共管线 `PASS`，具体技能威力输入必须按技能类逐一抽样，`NEEDS_RUNTIME`。

受击侧 `PlayerObject.Attacked()` 还会执行玩家闪避/格挡、魔法/物理免疫、红毒 `×1.2`、转生增伤、暴击、MagicShield 和最终 HP 扣除（`ServerLibrary/Models/PlayerObject.cs:15927-16021`）。怪物侧 `MonsterObject.Attacked()` 逻辑不同，红毒为 `×1.2`、转生为每级 `×1.5`，并以 `power*10ms` 消耗魔法盾（`ServerLibrary/Models/MonsterObject.cs:2558-2607`）。所以同一攻击者在 PvE/PvP 不能只凭公共公式推断最终飘字，需 `NEEDS_RUNTIME`。

持续效果也在公共魔法链之后处理：Burn 以 `damage * burnLevel / 10`、2 秒 tick、有限次数创建毒（`ServerLibrary/Models/PlayerObject.cs:15774-15783`）；麻痹/减速/沉默按 `Globals.MagicalPoisonRate` 掷骰，目标等级至少 250 时分母乘 10（`15786-15825`）。这部分没有本轮运行时采样。

## 五、经验、经验令牌与组队分配

### 5.1 经验曲线和倍率

静态数组 `Globals.ExperienceList` 位于 `LibraryCore/Globals.cs:160-263`，跟踪文本为 `Config/ExperienceList.txt:1-102`，内容到 Lv.100。`AddBaseStats()` 通过当前等级索引阈值（`ServerLibrary/Models/PlayerObject.cs:2644`）。

`GainExperience()` 的有效输入输出链（`ServerLibrary/Models/PlayerObject.cs:2149-2221`）为：

```text
amount *= 1 + Stats[ExperienceRate] / 100
amount *= 1 + Stats[BaseExperienceRate] / 100
amount *= 0.5 ^ Character.Rebirth
Experience += amount
ExperienceAccumulated += amount
```

服务器默认 `Config.ExperienceRate=0`，`Config.DropRate=0`，`Config.GoldRate=0`（`ServerLibrary/Envir/Config.cs:160-165`）；`ApplyServerBuff()` 将这些配置写入 Base*Rate（`ServerLibrary/Models/PlayerObject.cs:9512-9526`）。Fame、Guild、Castle、Observer 等路径可能继续改变 ExperienceRate（`ServerLibrary/Models/PlayerObject.cs:9546-9634`）。

### 5.2 经验令牌

获得物品时，`ItemEffect.Experience` 分支调用 `GainExperience(item.Count, false)`，随后把物品标记临时并删除（`ServerLibrary/Models/PlayerObject.cs:6454-6459`）。因此源码路径是 **PASS**：令牌数量作为经验输入，沿用玩家经验倍率；`false` 表示不触发 HuntGold，也不走武器经验的 `rateEffected` 分支。当前白名单静态资料/本轮禁止读取的数据库不能确认部署中是否有经验令牌实例、Count 或任务来源，记 `BLOCKED`。

### 5.3 怪物经验和组队

`MonsterObject.Die()` 先执行 `base.Die()`、`YieldReward()`，再执行 `MONSTERDIE` 事件（`ServerLibrary/Models/MonsterObject.cs:2661-2685`）。`YieldReward()` 从 `eRate=1+ExtraExperienceRate` 开始，按四职业组合、地图经验率和 GrowthLevel 调整，最终 `exp=Math.Min(Experience*eRate,500000000)`（`2702-2795`）。

经验成员只收集同地图、在 `Config.MaxViewRange` 内且未死亡的队员（`2717-2759`）。四职业组合经验倍率按至少每职业 1/2/3 人为 `×1.1/×1.25/×1.5`（`2774-2785`）。存活成员数大于 1 时总经验再加 `6% * ePlayers.Count`（`2813-2815`），然后按成员等级占 `totalLevels` 分配（`2816-2823`）：

\[
E_{group}=E_0(1+0.06n),\qquad E_i=E_{group}\frac{Level_i}{\sum_j Level_j}
\]

死亡成员不拿经验，但仍在 `dPlayers` 中参与掉落分母（`2737-2739`、`2832-2840`）。这使经验和掉落的组队成员集合不同，需在 M00 后分别采样。实际怪物 Experience、地图倍率、特殊事件怪和角色转生效果均为 `NEEDS_RUNTIME`。

## 六、掉落、`Config.DropRate`、DropSet 与 UserDrop

### 6.1 配置和掉落行

`DropInfo` 的主键为 Monster/Item，字段为 `Chance`、`Amount`、`DropSet`、`PartOnly`、`EasterEvent`（`LibraryCore/SystemModels/DropInfo.cs:5-114`），默认 `Amount=1`（`116-121`）。`Config.DropRate` 默认 0（`ServerLibrary/Envir/Config.cs:160-165`），但有效运行时配置可能来自 Server.ini，本轮未启动服务也未读取潜在敏感配置，不能宣称当前部署倍率。

### 6.2 掉率和随机分母

`MonsterObject.Drop()`（`ServerLibrary/Models/MonsterObject.cs:2844-3051`）首先把传入 `rate` 连乘：

```text
rate *= 1 + owner.Stats[DropRate] / 100
rate *= 1 + owner.Stats[BaseDropRate] / 100
若非宠物且有地图：rate *= 1 + MapDropRate / 100
若 GrowthLevel>0：rate *= 1 + GrowthLevel*10 / 100
```

见 `2844-2854`。每个 DropInfo 先过滤空物品、Chance=0、DropSet 不匹配和 Easter 行（`2861-2867`）。数量是：

```text
amount = max(1, Amount / 2 + Random.Next(Amount))
```

因此期望约为 `0.75*Amount`，但 `Amount=1` 时固定为 1（`2867`）。

金币行使用 `chance=int.MaxValue/Chance`，金额先按 `players` 整除，再叠 GoldRate、BaseGoldRate、地图金币率和 GrowthLevel（`2870-2888`）。普通物品使用：

```text
boostedChance = int.MaxValue / (Chance * players) * rate
chance = min(int.MaxValue, boostedChance)
```

见 `2891-2894`。随机成功条件是 `roll <= chance`，但失败/挂机标记时还会进入部件分支（`2915-2934`）。因此 `Chance` 是分母，普通物品概率还受玩家数和多层 rate 影响；单次未掉落不能直接判定异常。

### 6.3 DropSet、地图率和特殊怪

刷怪时 `mob.DropSet = Info.DropSet`（`ServerLibrary/Models/Map.cs:466-507`），所以实际 DropSet 来源是刷怪 `SpawnInfo.Info` 的地图/刷新配置，而不是本轮可直接确认的某一条 DropInfo。Drop() 以 `(DropSet & drop.DropSet) != drop.DropSet` 过滤（`ServerLibrary/Models/MonsterObject.cs:2861-2864`）。怪物出生时还从地图 BuffStats 的 MonsterDrop/MaxMonsterDrop 随机生成一次 `MapDropRate`（`ServerLibrary/Models/MonsterObject.cs:671-710`），之后进入掉落 rate。`Drop()` 是 virtual；例如 `VoraciousGhost` 在 `ServerLibrary/Models/Monsters/VoraciousGhost.cs:37-42` 只有 ReviveCount 为 0 才调用基础掉落。

### 6.4 UserDrop 运势和文档差异

`UserDrop` 只有 Account、Item、Progress、DropCount（`ServerLibrary/DBModels/UserDrop.cs:7-68`）。Drop() 找不到记录时新建账号级记录（`ServerLibrary/Models/MonsterObject.cs:2896-2903`）；开启 Fortune 时按 `chance/int.MaxValue * amount` 累积期望产量，PartOnly 不累积（`2905-2913`）。

当前源码在 `2919` 的失败路径中：如果是 PartOnly，或随机失败/ItemBot 且 `Progress <= DropCount`，才尝试 ItemPart；如果 `Progress > DropCount`，会直接绕过该 if，进入真身掉落分支。真身分支从 `2981` 开始增加 `DropCount`，然后生成物品。当前源码没有旧 `docs/codebase/item/drops.md` 所述的“超过本次数量时把 Progress-DropCount 差额改写到 amount”的显式补发代码；`Progress` 会影响是否绕过失败分支，但不直接在本段把历史差额批量加到 `amount`。这属于 **KNOWN_LIMIT / DOC_MISMATCH**，应以后续源码为准并安排运行时运势样本。

PartOnly/非 PartOnly 的部件判定分别使用 `chance` 与 `chance * drop.Item.PartCount`（`2921-2940`），部件通过 `Stat.ItemIndex` 指回原件。真身生成使用 `SEnvir.CreateDropItem`，自动拾取/采集尸体/金币入包路径在 `2984-3051`。金币先计算行会税再 `GainItem`（`3010-3023`）；普通物品生成带账号归属的 `ItemObject`（`3026-3035`）。

因此静态能确认：掉落主链和分母公式 **PASS**；当前 DropInfo、地图 DropSet、地图 MonsterDrop、账号 UserDrop 历史和白名单怪物的实际关联不能在本轮读取数据库内容，标 **BLOCKED/NEEDS_RUNTIME**。

## 七、EventInfo 静态状态

事件模型包含世界事件、玩家事件、怪物事件的触发器/动作关联字段（`LibraryCore/SystemModels/EventInfo.cs:8-60, 63-125`；其他事件类型在同文件后续定义）。`EventInfoHandler` 构造时反射加载触发器与动作（`ServerLibrary/Envir/Events/EventInfoHandler.cs:26-75`），世界事件和玩家事件处理会读取 `SEnvir.WorldEventInfoTriggerList` / `PlayerEventInfoTriggerList`，按类型、MaxTriggers、事件日志和阈值执行动作（`109-213`）。

运行环境声明了这些集合（`ServerLibrary/Envir/SEnvir.cs:236, 309-310`），并在数据库加载阶段取得集合（`522-523`）。怪物死亡会调用 `EventHandler.Process(this, "MONSTERDIE")`，怪物清空会调用 `MONSTERCLEAR`（`ServerLibrary/Models/MonsterObject.cs:2685-2694`）。因此事件处理架构 **PASS**。

当前是否存在有效 EventInfo、触发器、动作和事件日志，必须读取运行时数据库集合；本轮明确禁止读取 受保护数据库文件 内容，故结论为 **BLOCKED**，不能写成“无事件”或“事件已通过”。`ServerLibrary/Envir/Config.cs` 中复活节、万圣节、圣诞节截止日期为默认静态值，但有效 Server.ini 覆盖和数据库事件行仍未确认。

## 八、潜在未覆盖项和可复核风险

| 项目 | 源码证据 | 状态 | 说明 |
|---|---|---|---|
| 负元素/物理抗性下限缺失 | `ServerLibrary/Models/PlayerObject.cs:2506-2513` | `KNOWN_LIMIT` + `NEEDS_RUNTIME` | 只限制上限 +5；负值可进入物理 `/5` 或元素减伤公式，需确认数据是否能产生负抗性 |
| `ExperienceList` 覆盖分支反置 | `ServerLibrary/Envir/SEnvir.cs:400-437`，尤其 `424-427` | `KNOWN_LIMIT` | 当前跟踪表与默认数组相同；自定义经验表值是否生效需隔离配置测试 |
| 达到 MaxLevel 后经验累计 | `ServerLibrary/Models/PlayerObject.cs:2175-2213` | `KNOWN_LIMIT` + `NEEDS_RUNTIME` | 默认 MaxLevel=10；经验不截断，产品预期未由静态代码决定 |
| 单次奖励只升级一级 | `ServerLibrary/Models/PlayerObject.cs:2215-2221` | `KNOWN_LIMIT` + `NEEDS_RUNTIME` | 大额令牌/大额怪物经验的跨级边界未采样 |
| 掉落运势文档过度描述差额补发 | `ServerLibrary/Models/MonsterObject.cs:2905-2934, 2981-2987` | `KNOWN_LIMIT` | 当前源码没有旧文档中显式 `Progress-DropCount` amount 改写 |
| DropSet 文档来源过窄 | `ServerLibrary/Models/Map.cs:466-507`；`ServerLibrary/Models/MonsterObject.cs:2861-2864` | `KNOWN_LIMIT` | 当前实例从 SpawnInfo.Info.DropSet 取得，实际配置仍需数据库/运行时核验 |
| 装备非武器元素攻击被跳过 | `ServerLibrary/Models/PlayerObject.cs:2364-2385`；`LibraryCore/Stat.cs:63-90` | `KNOWN_LIMIT` | 若测试设计预期所有部位相加，需按当前源码修正验收基准 |
| 受击侧 PvE/PvP/怪物分支不同 | `ServerLibrary/Models/PlayerObject.cs:15927-16021`；`ServerLibrary/Models/MonsterObject.cs:2558-2607` | `NEEDS_RUNTIME` | 暴击、转生、魔盾和元素闪避不能用单一公式覆盖 |
| ItemEffect.Experience 当前部署存在性 | `ServerLibrary/Models/PlayerObject.cs:6454-6459` | `BLOCKED` | 消费路径存在，但不能读取数据库确认白名单令牌实例 |
| EventInfo 活跃行 | `ServerLibrary/Envir/SEnvir.cs:309-310, 522-523`；`ServerLibrary/Envir/Events/EventInfoHandler.cs:109-213` | `BLOCKED` | 只能确认处理器，不可静态判定当前库启用状态 |

本轮没有发现足以直接登记为已复现 `BUG` 的运行时缺陷；上述项目均保留源码证据，不擅自修改跨模块实现。

## 九、M00 通过后的未覆盖实机矩阵

| 样本 | 前置与操作 | 必记输入/输出 | 静态依据 | 状态 |
|---|---|---|---|---|
| 三职业裸装 Lv.1/11/22/44/90/>90 | 隔离库中读取角色和 BaseStat，Q 面板对账 | Level、HP/MP、DC/MC/SC、AC/MR、Accuracy/Agility、三种重量；小退重登 | `ServerLibrary/Models/PlayerObject.cs:2642-2701` | `NEEDS_RUNTIME` |
| 装备词条/耐久/套装 | 白名单装备逐件穿脱，含 5 套有效套装 | 模板属性、UserItemStat、socket、套装阈值、卸件回退 | `ServerLibrary/Models/PlayerObject.cs:2348-2488` | `NEEDS_RUNTIME` |
| Buff / Discipline / Fame / Hermit | 仅在开关和隔离数据确认后操作 | 生效、替换/过期、死亡/重登、Focus/SpentPoints | `ServerLibrary/Models/PlayerObject.cs:2448-2461, 2703-2769, 9546-9567, 17559-17647` | `NEEDS_RUNTIME` / `BLOCKED` |
| 物理命中与 DC | 同怪同位置低/高 DC 各至少 10 次 | 每次 roll 结果不可见但记录扣血、未命中、目标 AC/抗性 | `ServerLibrary/Models/PlayerObject.cs:15425-15586` | `NEEDS_RUNTIME` |
| 魔法/道术 | 法师雷电/火球，道士灵魂火符或对应白名单技能，低/高 MC/SC | 技能等级、MC/SC、MR、元素、逐次最终伤害 | `ServerLibrary/Models/PlayerObject.cs:15666-15883`；技能类 | `NEEDS_RUNTIME` |
| 七元素 | 逐元素攻击/抗性配对，含护符/武器元素 | 元素输入、目标抗性、均值/范围、DarkStone 消耗 | `ServerLibrary/Models/PlayerObject.cs:15513-15536, 15719-15751` | `NEEDS_RUNTIME` |
| 药水、毒、火墙、耐久 | 白名单药水和技能，真实玩家路径 | HP/MP、tick、红毒增伤、耐久、重登 | `ServerLibrary/Models/MapObject.cs` 毒处理；`ServerLibrary/Models/PlayerObject.cs:15963-16021` | `NEEDS_RUNTIME` |
| 经验曲线/令牌/单人边界 | 低/同/越级怪，令牌和大额奖励 | 获得前后经验、MaxExperience、跨级、Lv.10 封顶 | `ServerLibrary/Models/PlayerObject.cs:2149-2221` | `NEEDS_RUNTIME` |
| 组队经验/掉落 | 双人及多职业队伍，死亡成员反向样本 | 同地图/范围、存活/死亡、等级加权经验、每人独立掉落 | `ServerLibrary/Models/MonsterObject.cs:2712-2840` | `NEEDS_RUNTIME` |
| 4 档掉落 | 白名单新手/野外/洞穴/BOSS，20–50 次；BOSS 5–10 次 | DropInfo、Chance、Amount、DropSet、金币、类别、UserDrop 前后 | `ServerLibrary/Models/MonsterObject.cs:2844-3051` | `BLOCKED` → `NEEDS_RUNTIME` |
| EventInfo | 先在隔离库确认是否有活跃行，再触发一条 | 触发类型、MaxTriggers、动作、事件日志 | `ServerLibrary/Envir/Events/EventInfoHandler.cs:109-213` | `BLOCKED` → `NEEDS_RUNTIME` |

## 十、下一步

1. 等待 M00 隔离门通过；为每轮建立专用可丢弃数据库副本，只读复制所需静态基线，核对进程工作目录、监听地址和数据库打开路径。
2. 先用隔离数据确认 `Config.MaxLevel`、`EnableDiscipline`、`EnableHermit`、有效 Fame/Set/Drop/Event 行及当前配置倍率，再安排角色面板与服务端权威值对账。
3. 按“公式输入 → 服务器输出 → 客户端显示 → 小退/重登”记录 T-01 至 T-06；不要把本报告的静态 PASS 当作实机 PASS。
4. 对经验表覆盖、负抗性、运势分支和 DropSet 来源优先做边界样本；若确认产品预期与实现不符，先保留证据并单独登记，未经授权不修跨模块代码。

## 十一、脱敏与限制声明

本报告不包含凭据、账号密码、私聊、原始日志、数据库内容、内部连接信息或数据库哈希。报告只引用源码路径、行号、已跟踪经验文本和既有公开文档；未运行任何服务或客户端，未访问生产环境。