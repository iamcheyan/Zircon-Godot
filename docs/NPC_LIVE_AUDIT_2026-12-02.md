# PC 经典版 NPC 联机巡检（2026-12-02）

隔离测试服 + 一次性角色 `NpcAudit`，客户端基础提交 `04d8243a`，巡检期间修复见 `172c7754`。正式存档和服务未改动。

## 已完成的对话巡检

- **74 / 230 个清单 NPC** 已在 `0, 1, 2, 4, 5, 8, 12` 七张地图上真实打开对话；走查到的 **908 条页面/动作** 均无 `no_response`、`npc_not_found`、`click_missed`、`link_failed` 或 `timeout`。
- 这 74 个 NPC 的结果来自每个选项的分支递归（最多 4 层）和真实页面截图；不能外推为未探索的深层条件分支也已通过。
- 7 张地图的 `--map-audit` 加载检查全部通过：`0, 1, 2, 4, 5, 8, 12`。
- 地图 `8` 最初四次连续进图超时，根因是清单 NPC 所在的地图要求 **45 级**，而 QA 角色只有 25 级。仅把隔离角色升至 45 级后，`#76–79` 全部通过；未改地图门槛或 NPC 数据。
- 已纳入逐页结果的批次：比奇首批 `#13–16`，`#17–37`，`#38–70`，地图 8 补测 `#76–80`，潘夜 `#81–86`，比奇/白日门/蛇谷 `#88–97`，`#98–106`。

## 发现的真实 UI 缺陷与修复

经典 F250 背包的 64×20 模式按钮（`_legacyActionButton`）在“变卖”模式下：

1. `Index = -1` 后按钮尺寸被重置为 `(0,0)`，实际画面里看似有“出售”文字，但鼠标无法命中；
2. 按钮从未绑定点击处理。

结果：向 NPC 卖掉第一件物品后，玩家无法再打开购买页，表现为“卖完就不能买了”。修复提交 `172c7754`：

- `FixedSize = true` 保住 `176,262 / 64×20` 命中区；
- 模式按钮按当前模式执行：出售 → `SellSelected()`，修理 → NPC 修理面板提交，储存 → 仓库窗口；
- 新增 `ClassicInventoryActionChecks`，先红后绿验证点击确实发送 `NPCSend...`/`NPCSell`；
- 修正巡检汇总：只有真实点击、至少有一页且无错误的记录才算通过；空的/跳过的重试不会覆盖先前有效结果。

## 打怪 → 拾取 → 出售 → 购买

一次性角色、同一隔离服务上的实际流程：

| 步骤 | 结果 | 证据 |
|---|---|---|
| 攻击虎蛇 | 实际战斗；怪物死亡 | [`05_tiger-snake-alive.png`](../screenshots/pc-classic-npc-live/05_tiger-snake-alive.png)、[`06_tiger-snake-dead.png`](../screenshots/pc-classic-npc-live/06_tiger-snake-dead.png) |
| 地面掉落 | 虎蛇自然掉落在地，客户端逐个显示物品对象 | [`07_natural-ground-loot.png`](../screenshots/pc-classic-npc-live/07_natural-ground-loot.png) |
| 拾取 | 背包出现太阳水 | 本地运行记录 `ItemsGained`；背包截图见 `04-loot-inventory.png`（工作目录 `.artifacts/npc-classic-chain.L1jmmj`） |
| 卖给 NPC | 修复后点击“出售”，金币 `1568 → 1818`，聊天返回“你出售1件商品获得250金币” | [`08_sold-to-npc.png`](../screenshots/pc-classic-npc-live/08_sold-to-npc.png) |
| 买物品 | 通过 GM `@givegold` 补齐测试金币后（用户已授权），实际购买木剑：金币 `101818 → 101768`，背包木剑 `0 → 1` | [`09_bought-after-sale.png`](../screenshots/pc-classic-npc-live/09_bought-after-sale.png) |

**范围说明**：击杀、拾取和出售使用自然掉落；购买步骤的测试金币由 GM 命令生成，不能当作自然经济闭环。购买本身走的是正常商品面板双击和 `S.NPCBuy` 回包，不是伪造数值。

## 尚未完成

- 剩余 **156 / 230** 个 NPC 尚未走查，主要为其他地图或长任务链；不能标记为通过。
- 还没逐个验证所有服务的成功/失败/取消/回退分支，包括修理、仓库、任务、传送、行会、邮件和交易。
- 尚未把 GM 巡检台的 NPC/传送点页接入这批批量巡检；当前批量通道使用同一测试服的真实 GM 传送与正常 NPC 交互。
- 未部署 TG5040 真机。
