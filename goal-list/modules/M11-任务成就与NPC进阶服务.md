# M11 - 任务、成就里程碑与 NPC 进阶服务

- **所属批次**：Wave 3（前置：M00、M02、M03）
- **参与账号**：`PlayerA`（`QaAlpha` 主测）+ 可选同账号第 2 角色验证账号级任务
- **客户端形态**：PC 桌面默认 EI 复古 UI
- **先读**：[`../00-总则.md`](../00-总则.md)

---

## 模块目标

覆盖成长线、任务系统与各类高级 NPC/宝箱功能：经典任务完整闭环（接取、任务日志 `J` 与追踪器 `L`、杀怪/收集推进、提交领奖含多选奖励、放弃重接）、成就里程碑（`MilestoneDialog`）、NPC 精炼/武器铸造/宝石镶嵌合成（`NPCAdvancedPanels` / `NPCSocketDialogs`）、以及宝箱（`LootBoxDialog`）、礼包（`BundleDialog`）与运势查询（`FortuneCheckerDialog`）。

---

## 测试用例清单

### T-01 经典任务全链路：接取 → 追踪 → 推进 → 领奖与放弃重接
- **选测参考**：对照本地资料站 `mir3-website/data/missions.json`（24 个经典任务攻略：初级 3、中级 9、魔法技能学习 3、万事通随机 9）与当前库 `QuestInfo`（如比奇解毒 9–14 药店老板/啊康、雪人 50 / 狼 61 怡美、残骸 39–40 杂货商等，避开已知 3 条空奖励行）。
- **步骤**：
  1. `QaAlpha` 真实走到任务 NPC 面前点击对话，接取 1 个经典击杀/收集任务。
  2. 按 `J` 打开任务日志（`QuestDialog`）、按 `L` 打开任务追踪器（`QuestTrackerDialog`），测试**勾选/取消追踪**，核对追踪栏实时增减显示。
  3. 走出城外击杀目标怪物/收集目标任务品，核对任务进度计数实时推进（如 `0/5 → 5/5`）且小退重登后进度不丢失。
  4. 回 NPC 提交完成任务：若存在可选奖励则通过 `QuestRewardChoiceDialog` 选定奖励领取；核对经验令牌/金币/物品真实入包、任务移入已完成列表。
  5. **放弃与重接**：再接 1 个其他任务，点击**放弃（Abandon）** → 核对任务消失且可回 NPC 重新接取。
- **验收**：提交任务全程不断线（回归历史上曾修过的空 Reward 断连问题）；重登后任务完成态与奖励持久保留。

### T-02 成就里程碑（`MilestoneDialog`）触发与领奖
- **步骤**：
  1. 结合前面模块已触发的玩法（如发邮件 `MailSend`、建行会 `GuildCreate`、杀怪、升级等），打开任务/里程碑界面（`MilestoneDialog`）查看进度。
  2. 对任一已达成的 Milestone 执行**领取奖励（Claim）**，核对奖励实发、状态变更为已领取；再次尝试重复领取必须被拦截（`EXPECTED_REJECT`）。
  3. 若当前纯净库没有配置有效 Milestone 数据，如实核对库状态并标 `KNOWN_LIMIT`（需验证打开面板不崩不灰块）。
- **验收**：界面正常、不重复发奖、重登状态一致。

### T-03 NPC 进阶服务：装备精炼（Refine）、武器铸造（WeaponCraft）与宝石镶嵌（Socket）
- **前置搭建（可 GM 搭台提供当前库中存在的矿石/精炼材料/宝石与可镶嵌装备，并单列记录）**
- **步骤**：
  1. 找到对应功能 NPC，依次打开精炼面板、武器铸造面板（`NPCAdvancedPanels`）及宝石镶嵌/合成面板（`NPCSocketDialogs` / `NPCSocketPanels`）。
  2. **UI 控件可达性重点核查**：确认镶嵌面板的 `✕` 与「关闭」按钮真实可点不被面板盖住（回归历史已知修过的 Z-order 缺陷）。
  3. **材料不足反向**：缺材料/缺金币时提交精炼或镶嵌 → 必须拦截且原装备不消失（`EXPECTED_REJECT`）。
  4. **正向执行**：材料齐全时执行一次精炼/铸造/宝石镶嵌（取现库配置可用的功能逐项实测），核对材料消耗、金币扣除、装备属性或插槽变化，并小退重登核对持久化。
- **验收**：无吞装备、无按钮点不到、属性持久化一致。

### T-04 宝箱（`LootBox`）、礼包（`Bundle`）与运势查询（`FortuneChecker`）
- **步骤**：
  1. 按 `Ctrl+W` 打开运势查询窗（`FortuneCheckerDialog`），执行一次真实查询并核对界面显示与消耗规则（若无数据/无道具按实际标 `EXPECTED_REJECT` 或 `KNOWN_LIMIT`）。
  2. 核查当前纯净库是否留存有效的 `LootBox`（宝箱）或 `Bundle`（礼包）物品：
     - 若存在：GM 搭台发 1 个给 `QaAlpha`，由玩家双击打开测试 `LootBoxDialog`（开箱/重随 Reroll/确认领取）与 `BundleDialog`（打开/确认领取），核对消耗箱子与奖励入包；
     - 若已被经典纯净清洗移除：记录查询证据并标 `KNOWN_LIMIT`。
- **验收**：窗口打开关闭零异常，可用项完整走通领奖与持久化。

---

## 本关验收交付物

- `goal-list/reports/M11-report.md`
- 核心截图：`T01-quest-track-and-complete.png`、`T02-milestone.png`、`T03-npc-refine-socket.png`、`T04-fortune-lootbox.png`
- 同步更新 `PROGRESS.md` 与 `BUGS.md`
