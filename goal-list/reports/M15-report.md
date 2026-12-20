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

## hx90 隔离 BaseStat 三职业多等级参考矩阵复核 r02（2026-12-09）

对探针导出的非 live `BaseStat.json` 独立重算：360 行覆盖 Warrior、Wizard、Taoist、Assassin 各 Lv1–90，每职业等级唯一且无缺档。按 M15 样本计划输出三职业 Lv1/11/22/44/90 共 15 个参考点；下表 `负重` 顺序为 Bag/Hand/Wear。

| 职业 | 等级 | HP/MP | DC | MC | SC | AC | MR | 负重 |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| Warrior | 1 | 52/17 | 1–1 | 0–0 | 0–0 | 0–0 | 0–0 | 51/13/16 |
| Warrior | 11 | 244/55 | 1–2 | 0–0 | 0–0 | 0–1 | 0–0 | 91/22/22 |
| Warrior | 22 | 608/97 | 3–4 | 0–0 | 0–0 | 0–3 | 0–0 | 212/50/40 |
| Warrior | 44 | 1812/182 | 7–8 | 0–0 | 0–0 | 0–6 | 0–0 | 696/161/112 |
| Warrior | 90 | 13000/1490 | 16–57 | 0–0 | 0–0 | 0–32 | 0–10 | 2516/581/385 |
| Wizard | 1 | 50/21 | 0–1 | 0–1 | 0–0 | 0–0 | 0–0 | 51/13/16 |
| Wizard | 11 | 126/132 | 0–1 | 0–1 | 0–0 | 0–0 | 0–0 | 75/14/17 |
| Wizard | 22 | 254/371 | 2–3 | 2–3 | 0–0 | 0–0 | 0–0 | 147/18/20 |
| Wizard | 44 | 644/1217 | 5–6 | 5–6 | 0–0 | 0–0 | 0–0 | 438/34/35 |
| Wizard | 90 | 6400/5700 | 11–12 | 11–32 | 0–0 | 0–15 | 0–15 | 1530/95/89 |
| Taoist | 1 | 44/14 | 0–1 | 0–0 | 0–1 | 0–0 | 0–2 | 51/13/16 |
| Taoist | 11 | 150/51 | 0–1 | 0–0 | 0–1 | 0–0 | 1–3 | 81/15/18 |
| Taoist | 22 | 352/161 | 2–3 | 0–0 | 2–3 | 0–0 | 2–5 | 171/24/25 |
| Taoist | 44 | 1020/600 | 5–6 | 0–0 | 5–6 | 0–0 | 4–9 | 534/59/54 |
| Taoist | 90 | 8600/3480 | 11–12 | 0–0 | 11–37 | 0–10 | 7–36 | 1899/189/163 |

`PlayerObject.AddBaseStats()` 选取同职业且 `BaseStat.Level <= Character.Level` 的最高档。对本副本每个目标职业，该静态选择在 Lv90、91、100、255 都命中 Lv90；这只验证源码规则与当前表的组合结果，不证明 91+ 角色的实际面板、升级或服务端限制。QaDecA 的既有普通角色日志值 HP 52、MP 17、BagWeight 51、WearWeight 16、Accuracy 5、Agility 15、AC 0–0、DC 1–1 与 Warrior/Lv1 行一致；客户端日志未输出职业字段，职业归类由该唯一属性组合推断。

本轮未启动服务/客户端，未读取 live DB 或改库。此矩阵只补全隔离库静态参考值，不增加实机 PASS；三职业面板、多等级角色、>90 封顶、装备/Buff、战斗/元素、经验与掉率仍未验收，M15 T-01 继续 `BLOCKED`，模块计数不变。

复算与完整 15 行字段 JSON 仅保存在权限 0600 的 `/tmp/m15-baseline-r2/`（`result.json`、`input.sha256`、`runtime-crosscheck.log.sha256`、`artifact.sha256`）；独立复算脚本为 `/tmp/m15-baseline-r2.py`。

## hx90 普通升到 2 级后的 Warrior/Lv2 属性对账 r32（2026-12-10）

复用 `/tmp/zircon-m03-exp-r32` 的普通游玩升级结果（详见 M03 报告 r32）：`QaDecA` 由 Lv1 击杀 5 只城镇小怪后收到 `LevelChanged`/`ObjectLeveled`，客户端显示血量 `66/66`、包袱总重上限 `52`，装备木剑时 `DC 3-6`。

对账表：隔离 `BaseStat.json`（输入 `System.db` SHA-256 `511595c3…dda865`）中 Warrior/Lv2 为 `Health 66 / Mana 20 / BagWeight 52 / HandWeight 13 / WearWeight 16 / Accuracy 5 / Agility 15 / DC 1–1`。实机 `66` HP 上限与 `52` 包袱上限逐项一致；`MP/命中/敏捷` 因 HUD tooltip 未显示未取到；`DC 3-6` = 基础 `1–1` + 木剑 `2–5`，与 Lv1 时同一差值，未见异常。

结论：M15 新增窄 `PASS 1`——“Warrior Lv2 的 HP 与包袱负重上限实机值与 BaseStat 一致”。仍不覆盖三职业、Lv11/22/44/90、MP/命中/敏捷、装备套装/Buff、七元素伤害、经验组队与掉率；T-01 总体验收继续未完成。未使用 GM 或改库；`System.db` 保持 `511595c3…dda865`。

证据：`/tmp/qa-m03-exp-r32-a-hp.png`（66/66）、`/tmp/qa-m03-exp-r32-a-char.png`（总重 52、DC 3-6）、`/tmp/qa-m03-exp-r32-client-A.log`（`LevelChanged`/`ObjectLeveled`）、`/tmp/m16-isolated-probe.4sutSZ/BaseStat.json`（Warrior/Lv2 行）、`/tmp/qa-m03-exp-r32-hashes.txt`。

## hx90 新建法师同连接进入属性观察 r55（2026-12-11）

在 `/tmp/zircon-class-r55.f4TyLp` 完整隔离副本中，普通 QaDecC 通过角色创建界面选择法师，客户端出现创建成功提示并收到 `NewCharacter`；随后从原角色注销、选择新角色进入，收到 `StartGame=Success`。同连接新角色界面日志仍为 `LEVEL=0, HP=0/0, MP=0/0`，无法与 Wizard/Lv1 基准比较；尚不能排除重登状态缓冲问题，不能判法师属性错误或记 PASS。

运行前核验 CWD、loopback 监听和实际数据库路径；客户端退出码 0、服务及端口清理。System.db `511595c3…dda865`，Users.db `4cdce13c…ace7a8b2`。证据：`/tmp/qa-class-r55-isolation.txt`、`/tmp/qa-class-r55-create2.png`、`/tmp/qa-class-r55-result3.png`、`/tmp/qa-class-r55-wizard-stats.png`、`/tmp/qa-class-r55-client.log`、`/tmp/qa-class-r55-server.strace`、`/tmp/qa-class-r55-hashes.txt`。

## hx90 法师独立进程进入属性观察 r56（2026-12-11）

复制 r55 一次性数据库，在 `/tmp/zircon-wizard-r56.ss8i1t` 使用新客户端进程进入新建法师。客户端日志出现最大 HP 50、MP 21、包袱上限 51，与 canonical Wizard/Lv1 BaseStat 一致；但同轮日志也出现 LEVEL=0、当前 HP/MP=0，尚不能确认完整面板及当前值，不新增 PASS。此前同连接切角显示 0/0 的现象仍需单独诊断。

运行前保存 CWD、loopback 监听与实际数据库打开路径；客户端退出码 0、服务及端口清理。System.db `511595c3…dda865`，Users.db `4cdce13c…ace7a8b2`。证据：`/tmp/qa-wizard-r56-isolation.txt`、`/tmp/qa-wizard-r56-client.log`、`/tmp/qa-wizard-r56-stats.png`、`/tmp/qa-wizard-r56-server.strace`、`/tmp/qa-wizard-r56-hashes.txt`。

## hx90 法师独立进程属性复查 r60（2026-12-11）

从 r56 一次性副本复制数据库，在 `/tmp/zircon-wizard-r60.PxNxxL` 启动普通客户端。实际 CWD、loopback 监听、打开的本轮数据库路径均有记录。`StartGame=Success` 后客户端日志再次出现最大 HP 50、MP 21、包袱上限 51，与 Wizard/Lv1 静态基准一致；但进入游戏后诊断仍为 LEVEL=0、当前 HP/MP=0，因此不将完整角色属性标为通过，未推断服务端当前值。

客户端退出码 0，服务与端口清理；System.db `511595c3…dda865`，Users.db 未变 `4cdce13c…ace7a8b2`。证据：`/tmp/qa-wizard-r60-isolation.txt`、`/tmp/qa-wizard-r60-client.log`、`/tmp/qa-wizard-r60-health.png`、`/tmp/qa-wizard-r60-server.strace`、`/tmp/qa-wizard-r60-hashes.txt`。

## hx90 法师现代界面与周期保存对账 r63（2026-12-11）

复制 r56 一次性数据库，用独立现代界面客户端进入普通法师。截图 HUD 显示法师、等级 0、HP 50/50、MP 21/21；服务端完成周期保存后复制数据库，只读结果为 Wizard、等级 1、CurrentHP 50、CurrentMP 21。当前血蓝与 Wizard/Lv1 的 HP 50、MP 21 基准及保存值一致；等级显示与保存值不一致。截图数字较小，结论限于此次显示与保存值对比，完整职业属性和成因未确认，不新增完整 M15 PASS。

操作前记录 CWD、loopback 监听及实际数据库打开路径；周期保存完成后副本只读前后 SHA-256 不变。客户端退出码 0，服务与端口清理。证据：`/tmp/qa-wizard-r63-isolation.txt`、`/tmp/qa-wizard-r63-stats.png`、`/tmp/qa-wizard-r63-client.log`、`/tmp/qa-wizard-r63-server.strace`、`/tmp/qa-wizard-r63-readback.txt`、`/tmp/qa-wizard-r63-copy-before.sha256`、`/tmp/qa-wizard-r63-hashes.txt`。

## hx90 已保存一级法师新进程重入 r73（2026-12-11）

复制 r63 周期保存后只读确认 Wizard 等级 1 的一次性副本，新服务和现代界面客户端进入同一角色。两次截图识别 HUD 等级均为 1；血蓝数字识别互相矛盾，不据截图判血蓝。与 r63 同角色首次保存前 HUD 等级 0 的观察相比，已保存状态新进程进入后等级显示恢复；截图字体较小，结论限该次对照，不判完整职业属性 PASS。

源码中 `StartGame` 快照与新角色 `LevelChanged` 的处理顺序可能影响首次进入，但本轮未记录包内容，不能确认根因。操作前记录 CWD、loopback 监听及实际数据库打开路径；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-wizard-r63-readback.txt`、`/tmp/qa-wizard-r73-isolation.txt`、`/tmp/qa-wizard-r73-world.png`、`/tmp/qa-wizard-r73-character.png`、`/tmp/qa-wizard-r73-client.log`、`/tmp/qa-wizard-r73-server.strace`、`/tmp/qa-wizard-r73-hashes.txt`。

## 2026-12-20 continuous route handoff

- No new formula, element, growth or drop sampling was run after M14. Existing static RefreshStats/formula audit and the narrow Lv.2 real-client growth evidence remain authoritative; broad three-class, element, experience-sharing and four-tier drop sampling remain unclosed.
- No new M15 result is claimed. Continuing to M16.
