# PC 经典版 NPC 联机巡检（2026-12-02）

隔离测试服 + 一次性角色 `NpcAudit`，客户端基础提交 `04d8243a`，巡检期间修复见 `172c7754`。正式存档和服务未改动。

## 对话覆盖

- **230 / 230 个清单 NPC** 全部在真实客户端中点击、收到服务器对话页并遍历选项；结果 `ok=230, with_errors=0, incomplete=0`。
- 覆盖 NPC 清单中的 **60 张地图**；`--map-audit` 对这 60 张 NPC 地图全部加载成功（58 张首轮 + `4_003/4_004` 预热后复测 2 张）。
- 走查记录 **1,542 条页面/动作**，平均 6.7 条/NPC；截图来自真实 800×600 经典客户端，不是控件夹具。
- 递归深度上限为 4；全库 2,033 个文本页中仍有 491 页不在已走路径内，不能把本轮 230/230 当成“所有深层条件分支都已验收”。

### 巡检过程中发现的测试数据问题（非 NPC 数据缺陷）

- 地图 `8` 的四次连续超时：清单 NPC 所在 `Frost Village` 最低 **45 级**，QA 角色当时 25 级。只把隔离角色升至 45 级后 `#76–79` 全部通过；没有改地图等级或 NPC 数据。
- `#252/#253/#254/#381` 四个六面神石首轮 `link_failed`：传送费 500–2000，QA 角色金币为 0，服务器返回 `func:nogold` 页面，审计器把“没有钱”误当成链路失败。给一次性角色补 1,000,000 测试金币后四个全部通过，仍走真实收费传送选项。
- `4_003/4_004` 首轮地图审计超时 25 秒，复测 2/2 成功；两张小地图的服务器切换消息晚于首轮阈值到达。

## 发现的真实 UI 缺陷与修复

经典 F250 背包的 64×20 模式按钮（`_legacyActionButton`）在“变卖”模式下：

1. `Index = -1` 后按钮尺寸被重置为 `(0,0)`，实际画面里看似有“出售”文字，但鼠标无法命中；
2. 按钮从未绑定点击处理。

结果：向 NPC 卖掉第一件物品后，玩家无法再打开购买页，表现为“卖完就不能买了”。修复提交 `172c7754`：

- `FixedSize = true` 保住 `176,262 / 64×20` 命中区；
- 模式按钮按当前模式执行：出售 → `SellSelected()`，修理 → NPC 修理面板提交，储存 → 仓库窗口；
- 新增 `ClassicInventoryActionChecks`，先红后绿验证点击确实发送 `NPCSell`；
- 修正巡检汇总：只有真实点击、至少有一页且无错误的记录才算通过；空的/跳过的重试不会覆盖先前有效结果。

## 功能验收（代表性，非每个 NPC 的服务都逐一执行）

| 功能 | 实测结果 | 证据 |
|---|---|---|
| 购买 | `#13 啊康` 商品列表双击木剑：金币 `1098000 → 1097950`，背包木剑 `0 → 1` | `buy2-audit/shots/13_2_p33894.png` |
| 仓库存取 | `#147 赵老头` 真实拖放：背包木剑 `1 → 0`，仓库[0] 出现木剑；`ItemMove Inventory#0 → Storage#0 success=True` | [`11_storage-move.png`](../screenshots/pc-classic-npc-live/11_storage-move.png) |
| 收费传送 | `#39 六面神石`：地图 `1(0) → 616(02)`，金币 `1097950 → 1097450`（-500） | [`12_paid-teleport.png`](../screenshots/pc-classic-npc-live/12_paid-teleport.png) |
| 玩家出售 | 自然拾取的太阳水卖给 `#32 金中医`：金币 `1568 → 1818`，聊天返回“你出售1件商品获得250金币” | [`08_sold-to-npc.png`](../screenshots/pc-classic-npc-live/08_sold-to-npc.png) |

自动 `--npc-func-audit sell` 仍返回 `no_sellable_item`：测试背包里没有候选商店收的物品，且候选商店没有“先买再卖”的匹配货物。这是功能用例的候选选择限制；人工真实出售已经通过，不能据此判定商店缺陷。

## 打怪 → 拾取 → 出售 → 购买

一次性角色、同一隔离服务上的实际流程：

| 步骤 | 结果 | 证据 |
|---|---|---|
| 攻击虎蛇 | 实际战斗；怪物死亡 | [`05_tiger-snake-alive.png`](../screenshots/pc-classic-npc-live/05_tiger-snake-alive.png)、[`06_tiger-snake-dead.png`](../screenshots/pc-classic-npc-live/06_tiger-snake-dead.png) |
| 地面掉落 | 虎蛇自然掉落在地，客户端逐个显示物品对象 | [`07_natural-ground-loot.png`](../screenshots/pc-classic-npc-live/07_natural-ground-loot.png) |
| 拾取 | 背包出现太阳水 | 本地运行记录 `ItemsGained`；背包截图见工作目录 `04-loot-inventory.png` |
| 卖给 NPC | 修复后点击“出售”，金币 `1568 → 1818` | [`08_sold-to-npc.png`](../screenshots/pc-classic-npc-live/08_sold-to-npc.png) |
| 买物品 | GM `@givegold` 补齐测试金币后实际购买木剑：`101818 → 101768`，背包木剑 `0 → 1` | [`09_bought-after-sale.png`](../screenshots/pc-classic-npc-live/09_bought-after-sale.png) |

**范围说明**：击杀、拾取和出售使用自然掉落；购买步骤的测试金币由 GM 命令生成，不能当作自然经济闭环。购买本身走正常商品面板双击和 `S.NPCBuy` 回包。

## GM 巡检台

PC 经典版实际按 `Ctrl+Shift+F8` 打开只读巡检台，选择边境城市并查看 NPC `#147` 的坐标与服务；选择地图没有传送角色。截图：[`10_gm-console-npc.png`](../screenshots/pc-classic-npc-live/10_gm-console-npc.png)。

## 尚未完成

- 递归深度 4 之外的 491 个文本页。
- 每个 NPC 的服务成功/失败/取消/回退分支（修理、仓库、任务、传送、行会、邮件、交易等）尚未全量逐项执行。
- 自动出售用例的候选商店选择需要继续修正。
- 未部署 TG5040 真机。
